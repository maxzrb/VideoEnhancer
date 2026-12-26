"""内部统一使用 RGB48；HDR 仅控制色彩语义，不决定传输位深。"""

import re
import subprocess
from functools import lru_cache

import numpy as np

FRAME_PROTOCOL = "rgb48-v1"


def to_uint16(image):
    image = np.asarray(image)
    if image.dtype == np.uint16:
        return np.ascontiguousarray(image)
    if image.dtype == np.uint8:
        return np.multiply(image, 257, dtype=np.uint16, order="C")
    # 先按模型原有的通道布局计算，量化时再交织成 RGB，避免跨通道反复读写。
    work = np.clip(image, 0, 1, dtype=np.float32, order="K")
    work *= 65535
    np.rint(work, out=work)
    return work.astype(np.uint16, order="C")


def to_uint8_compat(image):
    """只用于转场检测的预览与旧 NCNN RIFE 字节接口。"""
    image = np.asarray(image)
    if image.dtype == np.uint8:
        return np.ascontiguousarray(image)
    if image.dtype == np.uint16:
        import cv2
        # 无符号输入无需整帧浮点中间量。257 为奇数，不会出现恰好半个码值的舍入歧义。
        return cv2.convertScaleAbs(image, alpha=1 / 257).reshape(image.shape)
    return np.ascontiguousarray(
        np.rint(np.clip(image.astype(np.float32), 0, 1) * 255).astype(np.uint8)
    )


def _ffmpeg_help(ffmpeg_path, *args):
    result = subprocess.run([str(ffmpeg_path), "-hide_banner", *args],
                            capture_output=True, text=True, encoding="utf-8", errors="replace",
                            creationflags=getattr(subprocess, "CREATE_NO_WINDOW", 0))
    return result.stdout + result.stderr


@lru_cache(maxsize=8)
def _pixel_depths(ffmpeg_path):
    # 从 FFmpeg 描述符读取通道位深，兼容 RGB48、XYZ12 和浮点等命名。
    formats = {}
    for line in _ffmpeg_help(ffmpeg_path, "-pix_fmts").splitlines():
        match = re.match(r"^[IO.HPB.]{5}\s+(\S+)\s+\d+\s+\d+\s+([\d-]+)\s*$", line)
        if match:
            formats[match[1]] = min(int(part) for part in match[2].split("-"))
    return formats


def _video_option(token, names):
    # 所有入口均将视频映射到输出第 0 路，音频和其他视频流不参与本次决策。
    name, _, stream = token.partition(":")
    return name in names and stream in ("", "0", "v", "v:0")


def _rgb48_filter_format(args, start):
    # RVE 编码端接收软件 RGB48 帧。宿主预设中仅用于选像素格式的 CUDA 滤镜改用软件格式协商。
    if not any(args[i:i + 2] == ["-pix_fmt", "rgb48le"] for i in range(start)):
        return None
    filters = [i + 1 for i, token in enumerate(args[:-1])
               if i >= start and (token == "-vf" or _video_option(token, ("-filter",)))]
    if not filters:
        return None
    index = filters[-1]
    match = re.match(r"^scale_cuda=format=(p0(?:10|12|16)le)(?=,|$)", args[index])
    if match is None:
        return None
    pixel_format = match[1]
    args[index] = f"format={pixel_format}" + args[index][match.end():]
    return pixel_format


def high_depth_encoder_args(args, ffmpeg_path, default_format="yuv420p10le"):
    args = list(args)
    start = max((i + 2 for i, token in enumerate(args[:-1]) if token == "-i"), default=0)
    formats = [i + 1 for i, token in enumerate(args[:-1])
               if i >= start and _video_option(token, ("-pix_fmt",))]
    filter_format = _rgb48_filter_format(args, start)
    requested = args[formats[-1]] if formats else (filter_format or default_format)
    strict = requested.startswith("+")
    value = requested.lstrip("+")
    promoted = {"yuv420p": "yuv420p10le", "yuvj420p": "yuv420p10le",
                "yuv422p": "yuv422p10le", "yuv422": "yuv422p10le", "yuvj422p": "yuv422p10le",
                "yuv444p": "yuv444p10le", "yuv444": "yuv444p10le", "yuvj444p": "yuv444p10le",
                "rgb24": "gbrp16le", "bgr24": "gbrp16le", "gbrp": "gbrp10le",
                "gray": "gray16le", "nv12": "p010le"}
    value = promoted.get(value, value)
    if _pixel_depths(str(ffmpeg_path)).get(value, 0) < 10:
        raise ValueError(f"输出像素格式必须至少为 10bit：{value}")
    # 不再按编码器支持列表做白名单校验：等价格式（如 NVENC 的 yuv444p10msble）交给
    # FFmpeg 自动转换，编码器做不了的格式由 FFmpeg 自行降级——这都是 FFmpeg 的既有行为。
    # 白名单既难维护，又会误伤能被等价转换的标准格式；此函数只保留 8bit→10bit 名称提升
    # （高画质优先）、scale_cuda→format 改写，以及上面的 ≥10bit 下限校验（与像素格式挂钩）。
    if formats:
        args[formats[-1]] = ("+" if strict else "") + value
    else:
        args.extend(["-pix_fmt", value])
    return args
