from abc import ABC, abstractmethod
from typing import List
import json
import os
from fractions import Fraction
from pathlib import Path
import subprocess
import re
import cv2
from typing import Optional
import sys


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

if not __name__ == "__main__":
    from .Util import log

else:
    from Util import log

class VideoInfo(ABC):
    @abstractmethod
    def get_duration_seconds(self) -> float: ...
    @abstractmethod
    def get_total_frames(self) -> int: ...
    @abstractmethod
    def get_width_x_height(self) -> List[int]: ...
    @abstractmethod
    def get_fps(self) -> float: ...
    @abstractmethod
    def get_color_space(self) -> str: ...
    @abstractmethod
    def get_pixel_format(self) -> str: ...
    @abstractmethod
    def get_color_transfer(self) -> str: ...
    @abstractmethod
    def get_color_primaries(self) -> str: ...
    @abstractmethod
    def get_bitrate(self) -> int: ...
    @abstractmethod
    def get_codec(self) -> str: ...
    @abstractmethod
    def is_hdr(self) -> bool: ...
    @abstractmethod
    def get_bit_depth(self) -> int: ...

class FFMpegInfoWrapper(VideoInfo):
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
        entries = ("stream=width,height,avg_frame_rate,r_frame_rate,nb_frames,duration,"
                   "codec_name,pix_fmt,color_space,color_primaries,color_transfer,bit_rate:"
                   "format=duration,bit_rate")
        try:
            result = subprocess.run(
                [str(probe), "-v", "error", "-select_streams", "V:0", "-show_entries",
                 entries, "-of", "json", self.input_file],
                capture_output=True, timeout=30, check=True,
                creationflags=getattr(subprocess, "CREATE_NO_WINDOW", 0))
            data = json.loads(result.stdout)
            if data.get("streams"):
                self.stream = data["streams"][0]
                self.container = data.get("format", {})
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
        return [self.stream.get("width", 0), self.stream.get("height", 0)]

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
    


class OpenCVInfo(VideoInfo):
    def __init__(self, input_file: str, start_time: Optional[float] = None, end_time: Optional[float] = None, ffmpeg_path: str = "./bin/ffmpeg"):
        log("Getting Input Video Properties")
        self.input_file = input_file
        self.start_time = start_time
        self.end_time = end_time
        self.cap = cv2.VideoCapture(input_file)
        self.ffmpeg_info = FFMpegInfoWrapper(input_file, ffmpeg_path=ffmpeg_path)

    def is_valid_video(self):
        return all(self.get_width_x_height()) and self.get_fps() > 0

    def _frame_count(self):
        count = self.cap.get(cv2.CAP_PROP_FRAME_COUNT)
        return int(count) if count > 0 else self.ffmpeg_info.get_total_frames()

    def get_duration_seconds(self) -> float:
        if self.end_time is not None:
            return self.end_time - (self.start_time or 0)
        fps = self.get_fps()
        if fps <= 0:
            raise ValueError("无法读取输入视频帧率")
        return self._frame_count() / fps - (self.start_time or 0)

    def get_total_frames(self) -> int:
        if self.start_time or self.end_time is not None:
            return int(self.get_duration_seconds() * self.get_fps())
        return self._frame_count()

    def get_width_x_height(self) -> List[int]:
        # 保留 OpenCV 对旋转视频的尺寸处理，无法打开旧格式时才取探测结果。
        size = [int(self.cap.get(cv2.CAP_PROP_FRAME_WIDTH)), int(self.cap.get(cv2.CAP_PROP_FRAME_HEIGHT))]
        return size if all(size) else self.ffmpeg_info.get_width_x_height()

    def get_fps(self) -> float:
        fps = self.cap.get(cv2.CAP_PROP_FPS)
        return fps if fps > 0 else self.ffmpeg_info.get_fps()

    def get_color_space(self) -> str:
        return self.ffmpeg_info.get_color_space()
    
    def get_pixel_format(self) -> str:
        return self.ffmpeg_info.get_pixel_format()
    
    def get_color_transfer(self) -> str:
        return self.ffmpeg_info.get_color_transfer()

    def get_color_primaries(self) -> str:
        return self.ffmpeg_info.get_color_primaries()

    def get_bitrate(self) -> int:
        return self.ffmpeg_info.get_bitrate()
    
    def get_codec(self) -> str:
        return self.ffmpeg_info.get_codec()
    
    def is_hdr(self) -> bool:
        return self.ffmpeg_info.is_hdr()
    
    def get_bit_depth(self) -> int:
        return self.ffmpeg_info.get_bit_depth()
    

    def __del__(self):
        self.cap.release()

def print_video_info(video_info: VideoInfo):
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

if __name__ == "__main__":
    video_path = "/home/pax/Downloads/ffv1_youtube_test2.mkv"
    #video_path = "/home/pax/Documents/test/LG New York HDR UHD 4K Demo.ts"
    #video_path = "/home/pax/Documents/test/out.mkv"
    #video_path = "/home/pax/Videos/TVアニメ「WIND BREAKER Season 2」ノンクレジットオープニング映像「BOYZ」SixTONES [AWlUVr7Du04]_gmfss-pro_deh264-span_janai-v2_72.0fps_3840x2160.mkv"
    """print("Using FFMpeg:")
    video_info = FFMpegInfoWrapper(video_path)
    print(f"Duration: {video_info.get_duration_seconds()} seconds")
    print(f"Total Frames: {video_info.get_total_frames()}")
    print(f"Resolution: {video_info.get_width_x_height()}")
    print(f"FPS: {video_info.get_fps()}")
    print(f"Color Space: {video_info.get_color_space()}")
    print("\nUsing OpenCV:")"""
    video_info = OpenCVInfo(video_path)
    print(f"Duration: {video_info.get_duration_seconds()} seconds")
    print(f"Total Frames: {video_info.get_total_frames()}")
    print(f"Resolution: {video_info.get_width_x_height()}")
    print(f"FPS: {video_info.get_fps()}")
    print(f"Color Space: {video_info.get_color_space()}")
    print(f"Color Transfer: {video_info.get_color_transfer()}")
    print(f"Color Primaries: {video_info.get_color_primaries()}")
    print(f"Pixel Format: {video_info.get_pixel_format()}")
    print(f"Video Codec: {video_info.get_codec()}")
    print(f"Video Bitrate: {video_info.get_bitrate()} kbps")
    print(f"Is HDR: {video_info.is_hdr()}")
    print(f"Bit Depth: {video_info.get_bit_depth()}")