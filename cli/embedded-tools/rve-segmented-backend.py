# SPDX-License-Identifier: AGPL-3.0-only
# Copyright (c) 2026 VideoEnhancer contributors
# 本脚本与 RVE 结合运行；完整许可见 ../third-party/RVE/AGPL-3.0.txt。
"""Frame-segmented single-frame super-resolution backend."""

from __future__ import annotations

import argparse
import base64
import gc
import importlib.util
import json
import mmap
import os
import subprocess
import sys
import time
from fractions import Fraction
from pathlib import Path


def decode_json(value: str):
    return json.loads(base64.b64decode(value.encode("ascii")).decode("utf-8"))


MODEL_BACKENDS = {"ncnn", "cuda", "tensorrt", "onnx"}


def validate_segments(segments: list[dict], total_frames: int) -> tuple[int, int]:
    if not segments:
        raise ValueError("分段配置为空")
    expected_start = 1
    output_width = 0
    output_height = 0
    for index, segment in enumerate(segments, 1):
        start = int(segment.get("start", 0))
        end = int(segment.get("end", 0))
        backend = str(segment.get("backend", "")).strip().lower()
        model = str(segment.get("model", "")).strip()
        scale = int(segment.get("scale", 0))
        current_width = int(segment.get("outputWidth", 0))
        current_height = int(segment.get("outputHeight", 0))
        if start != expected_start or end < start:
            raise ValueError(
                f"第 {index} 段必须从第 {expected_start} 帧开始，当前为 {start}-{end}"
            )
        if backend not in MODEL_BACKENDS:
            raise ValueError(f"Python 分段模型后端不支持：{backend}")
        if not model:
            raise ValueError(f"第 {index} 段没有处理方式")
        if scale < 1:
            raise ValueError(f"第 {index} 段模型倍率无效")
        if current_width <= 0 or current_height <= 0:
            raise ValueError(f"第 {index} 段输出分辨率无效")
        if output_width == 0:
            output_width, output_height = current_width, current_height
        elif current_width != output_width or current_height != output_height:
            raise ValueError(
                f"第 {index} 段输出分辨率 {current_width}x{current_height} "
                f"与全片 {output_width}x{output_height} 不一致"
            )
        expected_start = end + 1
    if int(segments[-1]["end"]) != total_frames:
        raise ValueError(
            f"分段必须覆盖全部 {total_frames} 帧，当前最后一帧为 {segments[-1]['end']}"
        )
    return output_width, output_height


def source_geometry(info) -> tuple[int, int, str]:
    # 与主渲染共用非封面流和旋转后的显示尺寸，保留原始帧率分数。
    width, height = info.get_width_x_height()
    for name in ("avg_frame_rate", "r_frame_rate"):
        rate = info.stream.get(name)
        if rate and rate != "0/0" and Fraction(rate) > 0 and width > 0 and height > 0:
            return width, height, rate
    raise RuntimeError("无法取得有效的视频尺寸或帧率")


def read_exact(stream, size: int) -> bytes:
    chunks = bytearray()
    while len(chunks) < size:
        value = stream.read(size - len(chunks))
        if not value:
            break
        chunks.extend(value)
    return bytes(chunks)


def load_image_backend(backend_root: Path):
    path = backend_root / "rve-image-backend.py"
    spec = importlib.util.spec_from_file_location("videoenhancer_image_backend", path)
    if spec is None or spec.loader is None:
        raise RuntimeError(f"无法加载图片后端：{path}")
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module.ImageUpscaler


def open_pause_map(name: str):
    if not name or os.name != "nt":
        return None
    try:
        return mmap.mmap(-1, 1, tagname=name)
    except (OSError, ValueError):
        return None


def wait_while_paused(mapping) -> None:
    while mapping is not None:
        mapping.seek(0)
        if mapping.read_byte() != 1:
            return
        time.sleep(0.1)


def release_model_cache() -> None:
    gc.collect()
    try:
        import torch
        if torch.cuda.is_available():
            torch.cuda.empty_cache()
    except ImportError:
        pass


def main() -> int:
    parser = argparse.ArgumentParser(description="Segmented single-frame video super-resolution")
    parser.add_argument("--input", required=True)
    parser.add_argument("--output", required=True)
    parser.add_argument("--segments-base64", required=True)
    parser.add_argument("--encoder-args-base64", required=True)
    parser.add_argument("--ffmpeg-path", required=True)
    parser.add_argument("--tile-size", type=int, default=0)
    parser.add_argument("--pause-shm", default="")
    parser.add_argument("--overwrite", action="store_true")
    args = parser.parse_args()

    source, output = Path(args.input).resolve(), Path(args.output).resolve()
    ffmpeg = Path(args.ffmpeg_path).resolve()
    backend_root = Path(os.environ.get("VIDEOENHANCER_BACKEND_DIR", Path(__file__).resolve().parent)).resolve()
    sys.path.insert(0, str(backend_root))
    from src.utils.PixelFormat import high_depth_encoder_args
    from src.utils.VideoInfo import FFMpegInfoWrapper, append_video_filter, color_metadata_filter
    segments = decode_json(args.segments_base64)
    encoder_args = high_depth_encoder_args([str(value) for value in decode_json(args.encoder_args_base64)], str(ffmpeg))
    color_info = FFMpegInfoWrapper(str(source), ffmpeg_path=str(ffmpeg))
    width, height, frame_rate = source_geometry(color_info)
    # CLI 已逐帧探测并要求末段覆盖全片。解码时校验截断和多余帧，省去第二次全片解码。
    total_frames = int(segments[-1]["end"]) if segments else 0
    output_width, output_height = validate_segments(segments, total_frames)
    ImageUpscaler = None

    reader_command = [
        str(ffmpeg), "-hide_banner", "-loglevel", "error", "-i", str(source),
        "-map", "0:V:0", "-fps_mode", "passthrough", "-f", "rawvideo", "-pix_fmt", "rgb48le", "pipe:1",
    ]
    writer_command = [
        str(ffmpeg), "-hide_banner", "-loglevel", "error", "-y" if args.overwrite else "-n",
        "-f", "rawvideo", "-pix_fmt", "rgb48le", "-s:v", f"{output_width}x{output_height}",
        "-r", frame_rate, "-i", "pipe:0", "-i", str(source),
        "-map", "0:v:0", "-map", "1:a?", "-map", "1:s?",
        *encoder_args,
    ]
    metadata_filter = color_metadata_filter(
        color_space=color_info.get_color_space(),
        color_primaries=color_info.get_color_primaries(),
        color_transfer=color_info.get_color_transfer(),
        color_range=color_info.get_color_range(),
        chroma_location=color_info.get_chroma_location(),
    )
    if metadata_filter:
        writer_command = append_video_filter(writer_command, metadata_filter)
    writer_command.append(str(output))
    print(f"Total Output Frames: {total_frames}", flush=True)
    print(
        f"SEGMENTED_INFO|mixed|{len(segments)}|"
        f"{width}x{height}|{output_width}x{output_height}",
        flush=True,
    )

    reader = writer = pause_map = None
    current_model = None
    current_processor_key = None
    current_processor_started_at = None
    current_processor_start_frame = 0
    current_processor_backend = ""
    segment_index = 0
    input_size = width * height * 6
    previous = following = None

    def read_frame(number):
        data = read_exact(reader.stdout, input_size)
        if len(data) != input_size:
            raise RuntimeError(f"读取第 {number} 帧失败：收到 {len(data)} / {input_size} 字节")
        return data

    def report_processor_done(last_frame: int) -> None:
        nonlocal current_processor_started_at
        if current_processor_started_at is None or current_processor_start_frame <= 0:
            return
        elapsed = max(0.000001, time.perf_counter() - current_processor_started_at)
        frame_count = max(0, last_frame - current_processor_start_frame + 1)
        print(
            f"SEGMENTED_PROCESSOR_DONE|{current_processor_backend}|"
            f"{current_processor_start_frame}|{last_frame}|{frame_count}|"
            f"{elapsed:.3f}|{frame_count / elapsed:.2f}",
            flush=True,
        )
        current_processor_started_at = None
    try:
        # CLI 正在消费标准错误。直接继承它，避免等进程退出后才读取已满的错误管道。
        reader = subprocess.Popen(reader_command, stdout=subprocess.PIPE, cwd=backend_root)
        writer = subprocess.Popen(writer_command, stdin=subprocess.PIPE, cwd=backend_root)
        pause_map = open_pause_map(args.pause_shm)
        assert reader.stdout is not None and writer.stdin is not None
        for frame_number in range(1, total_frames + 1):
            wait_while_paused(pause_map)
            payload = following if following is not None else read_frame(frame_number)
            following = None
            while frame_number > int(segments[segment_index]["end"]):
                segment_index += 1
                # 即使两段沿用同一组权重，下一段的首帧也从本段重新建立时序状态。
                previous = None
            segment = segments[segment_index]
            backend = str(segment["backend"]).strip().lower()
            model_path = str(segment["model"])
            multiple = max(1, int(segment.get("inputMultiple", 1)))
            minimum = max(0, int(segment.get("minimumSize", 0)))
            processor_key = (backend, model_path, multiple, minimum)
            if processor_key != current_processor_key:
                if current_model is not None:
                    report_processor_done(frame_number - 1)
                    # 先在持有引用的作用域释放模型，再清空分配器缓存。
                    current_model = previous = None
                    release_model_cache()
                print(
                    f"SEGMENTED_MODEL|{segment_index + 1}|{segment['start']}|"
                    f"{segment['end']}|{backend}|{model_path}",
                    flush=True,
                )
                os.environ["VIDEOENHANCER_UPSCALE_INPUT_MULTIPLE"] = str(multiple)
                os.environ["VIDEOENHANCER_ONNX_INPUT_MULTIPLE"] = str(multiple)
                os.environ["VIDEOENHANCER_ONNX_MINIMUM_SIZE"] = str(minimum)
                if ImageUpscaler is None:
                    ImageUpscaler = load_image_backend(Path(__file__).resolve().parent)
                current_model = ImageUpscaler(
                    backend, Path(model_path), width, height,
                    native_scale=int(segment["scale"]),
                    tile_size=max(0, args.tile_size),
                    use_rve_ncnn=backend == "ncnn",
                )
                current_processor_key = processor_key
                current_processor_started_at = time.perf_counter()
                current_processor_start_frame = frame_number
                current_processor_backend = backend
            if current_model is None:
                raise RuntimeError(f"第 {frame_number} 帧没有可用的模型处理器")
            if current_model.uses_temporal_window:
                # 不跨处理段预读，单帧段首尾都使用当前帧。
                if frame_number < int(segment["end"]):
                    following = read_frame(frame_number + 1)
                output_payload = current_model.process_bytes(
                    payload, previous or payload, following or payload)
                previous = payload
            else:
                output_payload = current_model.process_bytes(payload)
            expected_size = output_width * output_height * 6
            if len(output_payload) != expected_size:
                raise RuntimeError(
                    f"第 {frame_number} 帧 {backend} 输出字节数异常："
                    f"{len(output_payload)}，预期 {expected_size}"
                )
            writer.stdin.write(output_payload)
            print(f"FPS: 0 Current Frame: {frame_number} ETA: 0:00:00", flush=True)
        if current_model is not None:
            report_processor_done(total_frames)
        if reader.stdout.read(1):
            raise RuntimeError(f"实际解码帧数超过分段末帧 {total_frames}")
        writer.stdin.close()
        reader_code = reader.wait()
        writer_code = writer.wait()
        if reader_code != 0:
            raise RuntimeError(f"FFmpeg 解码失败（退出码 {reader_code}）")
        if writer_code != 0:
            raise RuntimeError(f"FFmpeg 编码失败（退出码 {writer_code}）")
        print("SEGMENTED_COMPLETE", flush=True)
        return 0
    finally:
        for process in (reader, writer):
            if process is not None and process.poll() is None:
                process.kill()
                process.wait()
        if current_model is not None:
            current_model = None
            release_model_cache()
        if pause_map is not None:
            pause_map.close()


if __name__ == "__main__":
    raise SystemExit(main())
