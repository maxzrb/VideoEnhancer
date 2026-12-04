# SPDX-License-Identifier: AGPL-3.0-only
# Copyright (c) 2026 VideoEnhancer contributors
# 本脚本与 RVE 结合运行；完整许可见 ../third-party/RVE/AGPL-3.0.txt。
"""在同一 rve-backend 进程内执行两种顺序，并及时落实目标尺寸。"""

import os
import queue
import runpy
import sys
import traceback
from itertools import chain

sys.path.insert(0, os.path.dirname(__file__))
from rve_output_scale import Rgb48Download, resize_frame

SUPPORTS_INTERPOLATION_ONLY_OUTPUT = True


def _normalise_upscaled_frame(render, source_frame, frame):
    """把各超分后端的返回值统一为尺寸正确的 Frame。"""
    width = render.width * render.modelScale
    height = render.height * render.modelScale

    if isinstance(frame, bytes):
        frame_object = source_frame.get_dummy_frame()
        frame_object.width = width
        frame_object.height = height
        frame_object.set_frame_bytes(frame)
        frame = frame_object
    else:
        frame.width = width
        frame.height = height

    payload = getattr(frame, "_bytes", None)
    if payload is not None:
        bytes_per_pixel = 6
        expected = width * height * bytes_per_pixel
        if len(payload) != expected:
            raise ValueError(
                f"Upscaler returned {len(payload)} bytes, expected {expected} "
                f"for {width}x{height} ({bytes_per_pixel} bytes per pixel)"
            )
    return frame


def _align_frame_dtype(frame, target_dtype):
    """只在跨模型精度不同时转换，避免为读取 dtype 复制整帧。"""
    if target_dtype is None or not hasattr(frame, "get_frame_tensor"):
        return frame
    cached = getattr(frame, "_tensor", None)
    if cached is not None and cached.dtype == target_dtype:
        return frame
    if cached is None and getattr(frame, "dtype", None) == str(target_dtype).removeprefix("torch."):
        return frame
    tensor = frame.get_frame_tensor()
    if getattr(tensor, "dtype", None) == target_dtype:
        return frame
    frame.dtype = str(target_dtype).replace("torch.", "")
    return frame.set_frame_tensor(tensor.to(dtype=target_dtype))


class _PrecisionAlignedUpscaler:
    """在进入超分模型前按模型实际 dtype 转换，避免组合阶段共享精度。"""

    def __init__(self, inner):
        self._inner = inner

    def __getattr__(self, name):
        return getattr(self._inner, name)

    def __call__(self, frame):
        target_dtype = getattr(self._inner, "dtype", None)
        return self._inner(_align_frame_dtype(frame, target_dtype))


def _stop_after_render_error(render):
    """解除 RVE 三条工作线程的阻塞，让主线程能够报告失败。"""
    try:
        render.informationHandler.stopWriting()
    except Exception:
        pass
    try:
        render.readBuffer.close()
    except Exception:
        pass
    try:
        while True:
            render.readBuffer.readQueue.get_nowait()
    except (AttributeError, queue.Empty):
        pass
    try:
        while True:
            render.writeBuffer.writeQueue.get_nowait()
    except (AttributeError, queue.Empty):
        pass


class _FrameOutput:
    """最多暂存一帧回传，按提交顺序交给预览和编码。"""

    def __init__(self, render):
        self.render = render
        self.download = Rgb48Download()
        self.pending_index = None

    def publish(self, payload, index):
        self.render.informationHandler.setPreviewFrame(payload)
        self.render.informationHandler.setFramesRendered(index)
        self.render.writeBuffer.writeQueue.put(payload)

    def flush(self):
        if self.pending_index is not None:
            self.publish(self.download.result().tobytes(), self.pending_index)
            self.pending_index = None

    def submit(self, frame, index):
        self.flush()
        tensor = getattr(frame, "_tensor", None)
        pack = getattr(getattr(frame, "_torch_utils", None), "pack_rgb48", None)
        if (tensor is None or not tensor.is_cuda or pack is None
                or not frame._torch_utils.use_numpy or getattr(frame, "_bytes", None) is not None):
            self.publish(frame if isinstance(frame, bytes) else frame.get_frame_bytes(), index)
            return

        import torch
        packed = pack(tensor)
        tensor.record_stream(torch.cuda.current_stream(tensor.device))
        self.download.start(packed)
        self.pending_index = index


def _patch_render(render_module, instance_holder=None):
    Render = render_module.Render
    original_init = Render.__init__
    original_setup_upscale = getattr(Render, "setupUpscale", None)
    original_setup_interpolate = Render.setupInterpolate
    process_order = os.environ.get("VIDEOENHANCER_PROCESS_ORDER", "upscale-first")
    upscale_precision = os.environ.get("VIDEOENHANCER_UPSCALE_PRECISION", "auto")
    interp_precision = os.environ.get("VIDEOENHANCER_INTERP_PRECISION", "auto")

    def capture_instance(self, *args, **kwargs):
        if "precision" in kwargs:
            if "upscaleModel" in kwargs and not kwargs["upscaleModel"]:
                kwargs["precision"] = interp_precision
            else:
                kwargs["precision"] = upscale_precision if process_order == "upscale-first" else interp_precision
        original_init(self, *args, **kwargs)
        if instance_holder is not None:
            instance_holder["render"] = self

    def setup_upscale_with_precision(self):
        previous_precision = getattr(self, "precision", "auto")
        self.precision = upscale_precision
        try:
            if original_setup_upscale is None:
                return
            original_setup_upscale(self)
            self.upscaleOption = _PrecisionAlignedUpscaler(self.upscaleOption)
        finally:
            self.precision = previous_precision

    def setup_interpolate_at_upscaled_size(self):
        # 先超后补时 RIFE 按超分后的最终尺寸分配缓存；先补后超保持源尺寸。
        original_width, original_height = self.width, self.height
        original_scene_detect = getattr(render_module, "SceneDetect", None)

        if process_order == "upscale-first" and original_scene_detect is not None:
            def source_sized_scene_detect(*args, **kwargs):
                kwargs["width"] = original_width
                kwargs["height"] = original_height
                return original_scene_detect(*args, **kwargs)

            render_module.SceneDetect = source_sized_scene_detect

        if process_order == "upscale-first":
            self.width = original_width * self.upscaleTimes
            self.height = original_height * self.upscaleTimes
        previous_precision = getattr(self, "precision", "auto")
        self.precision = interp_precision
        try:
            original_setup_interpolate(self)
        finally:
            self.precision = previous_precision
            self.width, self.height = original_width, original_height
            if process_order == "upscale-first" and original_scene_detect is not None:
                render_module.SceneDetect = original_scene_detect

    def render_upscale_first(self):
        frames_rendered = 0
        output = _FrameOutput(self)
        self._videoenhancer_render_error = None
        try:
            while True:
                if self.informationHandler.get_is_paused():
                    output.flush()
                    from time import sleep
                    sleep(1)
                    continue

                frame = self.readBuffer.get()
                if frame is None:
                    output.flush()
                    self.informationHandler.stopWriting()
                    break

                for extra_restoration in self.extraRestorationModels:
                    frame = extra_restoration(frame)

                # 与 RVE 原生顺序一致：转场检测使用源尺寸帧，避免超分后尺寸和模型缓存错配。
                scene_detect = False
                if self.interpolateModel:
                    scene_detect = self.sceneDetect.detect(frame)

                if self.upscaleModel:
                    source_frame = frame
                    frame = self.upscaleOption(frame)
                    frame = _normalise_upscaled_frame(self, source_frame, frame)
                    if self.override_upscale_scale:
                        frame = resize_frame(frame,
                            self.width * self.override_upscale_scale,
                            self.height * self.override_upscale_scale,
                        )

                if self.interpolateModel:
                    frame = _align_frame_dtype(frame, getattr(self.interpolateOption, "dtype", None))
                    interpolated_frames = self.interpolateOption(
                        img1=frame,
                        transition=scene_detect,
                    )
                    if interpolated_frames is not None:
                        for interpolated_frame in interpolated_frames:
                            output.submit(interpolated_frame, frames_rendered)

                output.submit(frame, frames_rendered)
                frames_rendered += int(self.ceilInterpolateFactor)
        except BaseException as exc:
            self._videoenhancer_render_error = exc
            traceback.print_exc()
            _stop_after_render_error(self)
        finally:
            self.writeBuffer.writeQueue.put(None)

    def render_interp_first(self):
        frames_rendered = 0
        output = _FrameOutput(self)
        self._videoenhancer_render_error = None
        try:
            while True:
                if self.informationHandler.get_is_paused():
                    output.flush()
                    from time import sleep
                    sleep(1)
                    continue
                frame = self.readBuffer.get()
                if frame is None:
                    output.flush()
                    self.informationHandler.stopWriting()
                    break
                for restoration in self.extraRestorationModels:
                    frame = restoration(frame)
                generated = []
                if self.interpolateModel:
                    transition = self.sceneDetect.detect(frame)
                    frame = _align_frame_dtype(frame, getattr(self.interpolateOption, "dtype", None))
                    generated = self.interpolateOption(img1=frame, transition=transition) or []
                # 先补后超时，每个补帧结果都先落实目标尺寸，再进入输出队列。
                for value in chain(generated, (frame,)):
                    if isinstance(value, bytes):
                        value = frame.get_dummy_frame().set_frame_bytes(value)
                    if self.upscaleModel:
                        # 转场补帧可能重复返回源 Frame；超分会原地改写，先复制以免重复超分或污染补帧缓存。
                        value = value.clone()
                        source = value
                        value = _normalise_upscaled_frame(self, source, self.upscaleOption(value))
                        if self.override_upscale_scale:
                            value = resize_frame(value, self.width * self.override_upscale_scale,
                                                 self.height * self.override_upscale_scale)
                    output.submit(value, frames_rendered)
                    frames_rendered += 1
        except BaseException as exc:
            self._videoenhancer_render_error = exc
            traceback.print_exc()
            _stop_after_render_error(self)
        finally:
            self.writeBuffer.writeQueue.put(None)

    Render.__init__ = capture_instance
    if original_setup_upscale is not None:
        Render.setupUpscale = setup_upscale_with_precision
    Render.setupInterpolate = setup_interpolate_at_upscaled_size
    Render.render = render_upscale_first if process_order == "upscale-first" else render_interp_first


def main():
    backend_dir = os.environ.get("VIDEOENHANCER_BACKEND_DIR", "")
    if not backend_dir:
        raise RuntimeError("VIDEOENHANCER_BACKEND_DIR 未设置")
    backend_dir = os.path.abspath(backend_dir)
    if backend_dir not in sys.path:
        sys.path.insert(0, backend_dir)

    from src import RenderVideo

    instance_holder = {}
    _patch_render(RenderVideo, instance_holder)
    backend_script = os.path.join(backend_dir, "rve-backend.py")
    runpy.run_path(backend_script, run_name="__main__")

    render = instance_holder.get("render")
    if render is not None:
        render.renderThread.join()
        if getattr(render, "_videoenhancer_render_error", None) is not None:
            try:
                render.ffmpegWriteThread.join(timeout=15)
            except Exception:
                pass
            print("VIDEOENHANCER_FATAL: render thread failed", file=sys.stderr)
            sys.stdout.flush()
            sys.stderr.flush()
            os._exit(1)


if __name__ == "__main__":
    main()
