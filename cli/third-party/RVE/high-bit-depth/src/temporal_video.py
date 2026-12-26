"""提供有界内存的视频时间窗口和 FFmpeg 原始帧写入器。"""

from __future__ import annotations

import re
import subprocess
from dataclasses import dataclass
from typing import Iterator

from .utils.PixelFormat import high_depth_encoder_args, to_uint16
from .utils.VideoInfo import FFMpegInfoWrapper, OpenCVInfo, append_video_filter, color_metadata_filter

import cv2
import numpy as np


@dataclass(frozen=True)
class VideoWindow:
    frames: np.ndarray
    emit_start: int
    emit_end: int
    decoded: int
    expected: int


def split_encoder_args(value: str) -> list[str]:
    # 宿主按参数加双引号，内部的两个双引号表示一个字面引号。Windows 路径的反斜杠原样保留。
    result = []
    for match in re.finditer(r'"((?:[^"]|"")*)"|\'([^\']*)\'|(\S+)', value):
        quoted, single, plain = match.groups()
        if quoted is not None:
            result.append(quoted.replace('""', '"'))
        else:
            result.append(single if single is not None else plain)
    return result


def shot_preview(frame):
    return (cv2.resize(frame, (64, 36)) >> 8).astype(np.uint8)


def hard_cut(previous, current):
    # 既要有大幅画面变化，也要有明显的颜色分布变化，避免把快速平移当作换镜。
    if previous is None or cv2.absdiff(previous, current).mean() < 40:
        return False

    def histogram(frame):
        return np.stack([np.bincount(channel.ravel() >> 4, minlength=16)
                         for channel in cv2.split(frame)])

    # 两组直方图的绝对差同时计算了移出和移入的像素。
    moved = np.abs(histogram(previous) - histogram(current)).sum() / 2
    return moved >= current.size * 0.4


def iter_video_windows(path: str, window_size: int, context: int, ffmpeg_path: str = "ffmpeg") -> tuple[float, Iterator[VideoWindow]]:
    if window_size < 2 or context < 0 or window_size <= 2 * context:
        raise ValueError("时间窗口必须大于两侧上下文之和")
    info = OpenCVInfo(path, ffmpeg_path=ffmpeg_path)
    if not info.is_valid_video():
        raise RuntimeError("无法打开输入视频：" + path)
    fps = info.get_fps()
    expected = info.get_total_frames()
    width, height = info.get_width_x_height()
    frame_size = width * height * 6

    def generate() -> Iterator[VideoWindow]:
        decoder = subprocess.Popen([ffmpeg_path, "-hide_banner", "-loglevel", "error", "-i", path,
                                    "-map", "0:V:0", "-fps_mode", "passthrough", "-f", "rawvideo",
                                    "-pix_fmt", "rgb48le", "pipe:1"], stdout=subprocess.PIPE)
        buffer: list[np.ndarray] = []
        decoded = left = 0
        previous = None
        try:
            while payload := decoder.stdout.read(frame_size):
                if len(payload) != frame_size:
                    raise RuntimeError("FFmpeg 输出的 RGB48 帧不完整")
                frame = np.frombuffer(payload, dtype=np.uint16).reshape(height, width, 3)
                decoded += 1
                preview = shot_preview(frame)
                cut = hard_cut(previous, preview)
                previous = preview
                if cut or len(buffer) == window_size:
                    # 多看一帧决定是否还要保留上下文，切镜时把上一镜头的尾帧全部写出。
                    right = len(buffer) if cut else len(buffer) - context
                    active = np.stack(buffer)
                    buffer = [] if cut else buffer[right - context:]
                    yield VideoWindow(active, left, right, decoded, expected)
                    del active
                    left = 0 if cut else context
                buffer.append(frame)
            if buffer:
                active = np.stack(buffer)
                buffer.clear()
                yield VideoWindow(active, left, len(active), decoded, expected)
            if decoder.wait() != 0:
                raise RuntimeError("FFmpeg video decoding failed")
        finally:
            decoder.stdout.close()
            if decoder.poll() is None:
                decoder.terminate()
            decoder.wait()

    return fps, generate()


class RawVideoWriter:
    def __init__(self, ffmpeg_path: str, input_path: str, output_path: str,
                 custom_encoder: str, fps: float, width: int, height: int,
                 overwrite: bool):
        command = [
            ffmpeg_path, "-hide_banner", "-loglevel", "warning",
            "-f", "rawvideo", "-pix_fmt", "rgb48le", "-s:v", f"{width}x{height}",
            "-r", f"{fps:.8f}", "-i", "pipe:0", "-i", input_path,
            "-map", "0:v:0", "-map", "1:a?", "-map", "1:s?",
        ]
        color_info = FFMpegInfoWrapper(input_path, ffmpeg_path=ffmpeg_path)
        metadata_filter = color_metadata_filter(
            color_space=color_info.get_color_space(),
            color_primaries=color_info.get_color_primaries(),
            color_transfer=color_info.get_color_transfer(),
            color_range=color_info.get_color_range(),
            chroma_location=color_info.get_chroma_location(),
        )
        command.extend(high_depth_encoder_args(split_encoder_args(custom_encoder), ffmpeg_path))
        if metadata_filter:
            command = append_video_filter(command, metadata_filter)
        if overwrite:
            command.append("-y")
        command.append(output_path)
        self.process = subprocess.Popen(command, stdin=subprocess.PIPE)
        if self.process.stdin is None:
            raise RuntimeError("无法打开 FFmpeg 输入管道")

    def write(self, frames: np.ndarray) -> None:
        for frame in frames:
            self.process.stdin.write(memoryview(np.ascontiguousarray(to_uint16(frame))))

    def close(self) -> None:
        if self.process.stdin is not None and not self.process.stdin.closed:
            self.process.stdin.close()
        code = self.process.wait()
        if code != 0:
            raise RuntimeError(f"FFmpeg 输出失败，退出码 {code}")

    def abort(self) -> None:
        try:
            if self.process.stdin is not None and not self.process.stdin.closed:
                self.process.stdin.close()
        except OSError:
            pass
        try:
            self.process.kill()
            self.process.wait(timeout=5)
        except (OSError, subprocess.TimeoutExpired):
            pass
