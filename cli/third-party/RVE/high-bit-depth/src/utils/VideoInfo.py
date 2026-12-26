from functools import lru_cache
from typing import List
import json
import os
from fractions import Fraction
from pathlib import Path
import subprocess
import re
import cv2
from typing import Optional


FFMPEG_COLORSPACES = [
    "rgb",
    "bt709",
    "unknown",
    "reserved",
    "fcc",
    "bt470bg",
    "smpte170m",
    "smpte240m",
    "ycgco",
    "bt2020nc",
    "bt2020c",
    "smpte2085",
    "chroma-derived-nc",
    "chroma-derived-c",
    "ictcp"
]

FFMPEG_COLOR_PRIMARIES = [
    "reserved0",
    "bt709",
    "unknown",
    "reserved",
    "bt470m",
    "bt470bg",
    "smpte170m",
    "smpte240m",
    "film",
    "bt2020",
    "smpte428",
    "smpte431",
    "smpte432",
    "jedec-p22"
]
FFMPEG_COLOR_TRC = [
    "reserved0",
    "bt709",
    "unknown",
    "reserved",
    "bt470m",
    "bt470bg",
    "smpte170m",
    "smpte240m",
    "linear",
    "log100",
    "log316",
    "iec61966-2-4",
    "bt1361e",
    "iec61966-2-1",
    "bt2020-10",
    "bt2020-12",
    "smpte2084",
    "smpte428",
    "arib-std-b67"
]


def color_metadata_filter(color_space=None, color_primaries=None,
                          color_transfer=None, color_range=None,
                          chroma_location=None) -> str | None:
    """构造 setparams 滤镜，把输入色彩语义写入输出帧。"""
    values = []
    if color_primaries:
        values.append("color_primaries=" + color_primaries)
    if color_transfer:
        values.append("color_trc=" + color_transfer)
    if color_space and color_space != "rgb":
        values.append("colorspace=" + color_space)
    if color_range in ("tv", "pc"):
        values.append("range=" + color_range)
    if chroma_location in ("left", "center", "topleft", "top", "bottomleft", "bottom"):
        values.append("chroma_location=" + chroma_location)
    return "setparams=" + ":".join(values) if values else None


def append_video_filter(args: list[str], expression: str) -> list[str]:
    """把滤镜并入输出端的视频滤镜链，保留宿主已有的滤镜选项。"""
    result = list(args)
    input_start = max((i + 2 for i, token in enumerate(result[:-1]) if token == "-i"), default=0)
    filter_indices = []
    for index, token in enumerate(result[:-1]):
        if index < input_start:
            continue
        name, _, stream = token.partition(":")
        if name in ("-vf", "-filter") and stream in ("", "0", "v", "v:0"):
            filter_indices.append(index + 1)
    if filter_indices:
        value_index = filter_indices[-1]
        result[value_index] = expression + ("," + result[value_index] if result[value_index] else "")
    else:
        result.extend(["-vf", expression])
    return result


@lru_cache(maxsize=1)
def _probe_video(probe, source, revision):
    # 同一任务会先打印输入信息，再创建渲染器。两处共用探测结果，同名文件更换后重新读取。
    entries = ("stream=width,height,avg_frame_rate,r_frame_rate,nb_frames,duration,"
               "codec_name,pix_fmt,color_range,color_space,color_primaries,color_transfer,"
               "chroma_location,bit_rate:stream_side_data=rotation:"
               "format=duration,bit_rate")
    result = subprocess.run(
        [probe, "-v", "error", "-select_streams", "V:0", "-show_entries",
         entries, "-of", "json", source], capture_output=True, timeout=30, check=True,
        creationflags=getattr(subprocess, "CREATE_NO_WINDOW", 0))
    return json.loads(result.stdout)


class FFMpegInfoWrapper:
    def __init__(self, input_file: str, ffmpeg_path: str = "./bin/ffmpeg"):
        self.input_file = input_file
        self.ffmpeg_path = ffmpeg_path
        self.stream_line = None
        self.stream = {}
        self.container = {}
        self._get_ffmpeg_info()

    def _get_ffmpeg_info(self):
        # 与 CLI 一致，只取非封面主视频流。标题、路径和其他轨道均不参与颜色判断。
        ffmpeg = Path(self.ffmpeg_path)
        probe = os.environ.get("VIDEOENHANCER_FFPROBE") or ffmpeg.with_name("ffprobe" + ffmpeg.suffix)
        try:
            stat = os.stat(self.input_file)
            revision = (stat.st_size, stat.st_mtime_ns)
        except OSError:
            revision = None
        try:
            data = _probe_video(str(probe), str(self.input_file), revision)
            if data.get("streams"):
                self.stream = data["streams"][0].copy()
                self.container = data.get("format", {}).copy()
                return
        except (OSError, subprocess.SubprocessError, ValueError):
            pass

        # 兼容只有 FFmpeg 的安装，读取输入描述即可，无需再启动一次转码。
        result = subprocess.run(
            [str(self.ffmpeg_path), "-hide_banner", "-i", self.input_file],
            capture_output=True, encoding="utf-8", errors="replace",
            creationflags=getattr(subprocess, "CREATE_NO_WINDOW", 0))
        description = result.stderr.lower()
        self.stream_line = next((line for line in result.stderr.splitlines()
                                 if re.match(r"^\s*Stream #\d+:\d+[^:]*: Video:", line)
                                 and "(attached pic)" not in line), None)
        if self.stream_line:
            video = self.stream_line.split("Video:", 1)[1].strip()
            self.stream["codec_name"] = video.split()[0].rstrip(",")
            size = re.search(r"\b(\d+)x(\d+)\b", video)
            if size:
                self.stream["width"], self.stream["height"] = map(int, size.groups())
            fps = re.search(r"([\d.]+) fps", video)
            if fps:
                self.stream["avg_frame_rate"] = fps[1]
            colors = re.search(r"\b([\w-]+)/([\w-]+)/([\w-]+)\b", video)
            if colors:
                self.stream.update(zip(("color_space", "color_primaries", "color_transfer"), colors.groups()))
            elif transfer := re.search(r"\b(smpte2084|arib-std-b67)\b", video):
                self.stream["color_transfer"] = transfer[1]
            color_range = re.search(r"\((tv|pc),", video)
            if color_range:
                self.stream["color_range"] = color_range[1]
        duration = re.search(r"duration: (\d+):(\d+):([\d.]+)", description)
        if duration:
            self.container["duration"] = int(duration[1]) * 3600 + int(duration[2]) * 60 + float(duration[3])
        bitrate = re.search(r"bitrate: (\d+)", description)
        if bitrate:
            self.container["bit_rate"] = int(bitrate[1]) * 1000

    def get_duration_seconds(self) -> float:
        return float(self.stream.get("duration") or self.container.get("duration") or 0)

    def get_total_frames(self) -> int:
        return int(self.stream.get("nb_frames") or round(self.get_duration_seconds() * self.get_fps()))

    def get_width_x_height(self) -> List[int]:
        size = [self.stream.get("width", 0), self.stream.get("height", 0)]
        # FFmpeg 输出裸帧前默认按显示矩阵旋转，竖拍的宽高要与解码结果一致。
        for side in self.stream.get("side_data_list", ()):
            if side.get("rotation", 0) % 180 == 90:
                return size[::-1]
        return size

    def get_fps(self) -> float:
        for key in ("avg_frame_rate", "r_frame_rate"):
            rate = self.stream.get(key)
            if rate and rate not in ("0/0", "0/1", "0"):
                return float(Fraction(rate))
        return 0.0

    def get_color_space(self) -> str:
        value = self.stream.get("color_space")
        return value if value in FFMPEG_COLORSPACES and value != "unknown" else None

    def get_color_primaries(self) -> str:
        value = self.stream.get("color_primaries")
        return value if value in FFMPEG_COLOR_PRIMARIES and value != "unknown" else None

    def get_color_transfer(self) -> str:
        value = self.stream.get("color_transfer")
        return value if value in FFMPEG_COLOR_TRC and value != "unknown" else None

    def get_color_range(self) -> str:
        value = self.stream.get("color_range")
        return value if value in ("tv", "pc") else None

    def get_chroma_location(self) -> str:
        value = self.stream.get("chroma_location")
        return value if value in ("left", "center", "topleft", "top", "bottomleft", "bottom") else None

    def get_pixel_format(self) -> str:
        if self.stream_line:
            video = self.stream_line.split("Video:", 1)[1]
            fields = re.sub(r"\([^)]*\)", "", video).split(",")
            return fields[1].strip() if len(fields) > 1 else None
        return self.stream.get("pix_fmt")

    def is_hdr(self) -> bool:
        return self.get_color_transfer() in ("smpte2084", "arib-std-b67")

    def get_bitrate(self) -> int:
        return int(self.stream.get("bit_rate") or self.container.get("bit_rate") or 0) // 1000

    def get_codec(self) -> str:
        return self.stream.get("codec_name", "unknown")

    def get_bit_depth(self) -> int:
        # 使用实际像素格式的通道位深，避免把 RGB48、12bit 等输入误报为 8bit。
        from .PixelFormat import _pixel_depths
        return _pixel_depths(str(self.ffmpeg_path)).get(self.get_pixel_format(), 8)
    


class OpenCVInfo(FFMpegInfoWrapper):
    def __init__(self, input_file: str, start_time: Optional[float] = None, end_time: Optional[float] = None,
                 ffmpeg_path: str = "./bin/ffmpeg"):
        super().__init__(input_file, ffmpeg_path)
        self.start_time = start_time
        self.end_time = end_time
        self._size = super().get_width_x_height()
        self._fps = super().get_fps()
        self._count = int(self.stream.get("nb_frames") or round(super().get_duration_seconds() * self._fps))

        # ffprobe 能给出完整信息时无须再开一个解码器。纯 FFmpeg 文本缺少显示矩阵。
        if self.stream_line or not all(self._size) or not self._fps or not self._count:
            cap = cv2.VideoCapture(str(input_file))
            try:
                if self.stream_line or not all(self._size):
                    size = [int(cap.get(cv2.CAP_PROP_FRAME_WIDTH)), int(cap.get(cv2.CAP_PROP_FRAME_HEIGHT))]
                    if all(size):
                        self._size = size
                if self._fps <= 0:
                    self._fps = cap.get(cv2.CAP_PROP_FPS)
                if self._count <= 0:
                    self._count = max(0, int(cap.get(cv2.CAP_PROP_FRAME_COUNT)))
            finally:
                cap.release()

    def is_valid_video(self):
        return all(self._size) and self._fps > 0

    def get_duration_seconds(self) -> float:
        if self.end_time is not None:
            return self.end_time - (self.start_time or 0)
        fps = self.get_fps()
        if fps <= 0:
            raise ValueError("无法读取输入视频帧率")
        return self._count / fps - (self.start_time or 0)

    def get_total_frames(self) -> int:
        if self.start_time or self.end_time is not None:
            # 与整段时长的帧数估算一致，避免 0.3 - 0.1 的浮点误差把 6 帧截为 5 帧。
            return round(self.get_duration_seconds() * self.get_fps())
        return self._count

    def get_width_x_height(self) -> List[int]:
        return self._size

    def get_fps(self) -> float:
        return self._fps


def print_video_info(video_info: FFMpegInfoWrapper):
    print(f"Duration: {video_info.get_duration_seconds()} seconds")
    print(f"Total Frames: {video_info.get_total_frames()}")
    print(f"Resolution: {video_info.get_width_x_height()[0]}x{video_info.get_width_x_height()[1]}")
    print(f"FPS: {video_info.get_fps()}")
    print(f"Color Space: {video_info.get_color_space()}")
    print(f"Color Transfer: {video_info.get_color_transfer()}")
    print(f"Color Primaries: {video_info.get_color_primaries()}")
    print(f"Pixel Format: {video_info.get_pixel_format()}")
    print(f"Video Codec: {video_info.get_codec()}")
    print(f"Video Bitrate: {video_info.get_bitrate()} kbps")
    print(f"Is HDR: {video_info.is_hdr()}")
    print(f"Bit Depth: {video_info.get_bit_depth()}")

__all__ = ["FFMpegInfoWrapper", "OpenCVInfo", "print_video_info"]
