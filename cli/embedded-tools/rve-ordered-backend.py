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

    def __init__(self, inner, keep_loaded=False):
        self._inner = inner
        self.keep_loaded = keep_loaded

    def hotUnload(self):
        if not self.keep_loaded:
            self._inner.hotUnload()

    def hotReload(self):
        if self.keep_loaded:
            self.keep_loaded = False
        else:
            self._inner.hotReload()

    def __getattr__(self, name):
        return getattr(self._inner, name)

    def __call__(self, frame, **neighbors):
        dtype = getattr(self._inner, "dtype", None)
        for key, value in neighbors.items():
            neighbors[key] = _align_frame_dtype(value, dtype)
        return self._inner(_align_frame_dtype(frame, dtype), **neighbors)


def _with_neighbors(frames):
    """只给需要时序上下文的模型预读一帧。首尾重复边缘，转场标志跟随中间帧。"""
    current = next(frames, None)
    if current is None:
        return
    previous = current[0]
    for following in chain(frames, (None,)):
        # 转场标志属于新镜头首帧。两侧各用自己的边缘帧，不能混入另一个镜头的轮廓。
        frame, cut, _ = current
        after = frame if following is None or following[1] else following[0]
        yield frame, cut, {"previous": frame if cut else previous, "following": after}
        previous, current = frame, following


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
        # RVE 会先卸载超分模型给下一模型腾出显存。单独超分时跳过初始化里的这一次往返。
        self._ve_solo_upscale = bool(
            kwargs.get("upscaleModel") and not kwargs.get("interpolateModel")
            and not kwargs.get("extraRestorationModels")
        )
        original_init(self, *args, **kwargs)
        if isinstance(getattr(self, "upscaleOption", None), _PrecisionAlignedUpscaler):
            self.upscaleOption.keep_loaded = False
        self._ve_solo_upscale = False
        if instance_holder is not None:
            instance_holder["render"] = self

    def setup_upscale_with_precision(self):
        previous_precision = getattr(self, "precision", "auto")
        self.precision = upscale_precision
        try:
            if original_setup_upscale is None:
                return
            original_setup_upscale(self)
            self.upscaleOption = _PrecisionAlignedUpscaler(self.upscaleOption, self._ve_solo_upscale)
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

    def source_frames(self, output):
        detect_shots = self.upscaleModel and getattr(self.upscaleOption, "uses_temporal_window", False)
        if detect_shots and not self.interpolateModel:
            from src.temporal_video import hard_cut, shot_preview
            previous = None
        while True:
            if self.informationHandler.get_is_paused():
                output.flush()
                from time import sleep
                sleep(1)
                continue
            frame = self.readBuffer.get()
            if frame is None:
                return
            for restoration in self.extraRestorationModels:
                frame = restoration(frame)

            # 两种顺序都按原图尺寸检测转场，避免模型缓存与帧尺寸错配。
            if self.interpolateModel:
                transition = self.sceneDetect.detect(frame)
            elif detect_shots:
                preview = shot_preview(frame.get_frame_np())
                transition = hard_cut(previous, preview)
                previous = preview
            else:
                transition = False
            if process_order == "upscale-first":
                yield frame, transition, {}
                continue

            generated = ()
            if self.interpolateModel:
                frame = _align_frame_dtype(frame, getattr(self.interpolateOption, "dtype", None))
                generated = self.interpolateOption(img1=frame, transition=transition) or ()
            for value in chain(generated, (frame,)):
                if isinstance(value, bytes):
                    value = frame.get_dummy_frame().set_frame_bytes(value)
                # 转场可能复用同一帧，不能原地修改补帧缓存或已交给时序模型的邻帧。
                yield value.clone() if self.upscaleModel else value, transition, {}

    def render(self):
        frames_rendered = 0
        output = _FrameOutput(self)
        self._videoenhancer_render_error = None
        try:
            frames = source_frames(self, output)
            if self.upscaleModel and getattr(self.upscaleOption, "uses_temporal_window", False):
                frames = _with_neighbors(frames)
            for frame, transition, neighbors in frames:
                if self.upscaleModel:
                    result = self.upscaleOption(frame, **neighbors)
                    frame = _normalise_upscaled_frame(self, frame, result)
                    if self.override_upscale_scale:
                        frame = resize_frame(frame, self.width * self.override_upscale_scale,
                                             self.height * self.override_upscale_scale)
                if process_order == "upscale-first" and self.interpolateModel:
                    frame = _align_frame_dtype(frame, getattr(self.interpolateOption, "dtype", None))
                    generated = self.interpolateOption(img1=frame, transition=transition)
                    if generated is not None:
                        for interpolated in generated:
                            output.submit(interpolated, frames_rendered)
                            frames_rendered += 1
                output.submit(frame, frames_rendered)
                frames_rendered += 1
            output.flush()
            self.informationHandler.stopWriting()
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
    Render.render = render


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
