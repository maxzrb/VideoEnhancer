"""RVE 的 NCNN 视频适配层。图片和视频共用 UpscaleFloat 的高位深推理。"""
from __future__ import annotations

import os
from fractions import Fraction
from pathlib import Path
from threading import Event

from ..utils.Frame import Frame
from .UpscaleFloat import NCNNImageUpscaler


def getNCNNScale(modelPath: str) -> int:
    """独立运行时沿输出图追踪倍率。各分支分别计算，不累乘残差支路的缩放。"""
    declared = os.environ.get("VIDEOENHANCER_NCNN_NATIVE_SCALE")
    if declared:
        return int(declared)

    path = Path(modelPath)
    if path.is_dir():
        path = path / path.name
    param = path.with_suffix(".param") if path.suffix.lower() in (".param", ".bin") else Path(f"{path}.param")
    scales = {}
    scale = None
    with param.open(encoding="utf-8-sig") as stream:
        for line in stream:
            parts = line.split()
            if len(parts) < 5 or parts[0].startswith("#"):
                continue
            op = parts[0]
            inputs, outputs = int(parts[2]), int(parts[3])
            if not outputs:
                continue
            first = 4 + inputs
            last = first + outputs
            params = dict(item.split("=", 1) for item in parts[last:] if "=" in item)
            scale = scales[parts[4]] if inputs else Fraction(1)
            if op == "Interp":
                scale *= Fraction(params.get("1", "1"))
            elif op == "PixelShuffle":
                scale *= int(params["0"])
            elif op in ("Convolution", "ConvolutionDepthWise", "Convolution1D"):
                scale /= int(params.get("3", "1"))
            elif op in ("Deconvolution", "DeconvolutionDepthWise"):
                scale *= int(params.get("3", "1"))
            for name in parts[first:last]:
                scales[name] = scale

    if scale is None or scale < 1 or scale.denominator != 1:
        raise ValueError(f"无法从 NCNN 计算图确定整数倍率：{param}")
    return int(scale)


class UpscaleNCNN:
    # 参数名沿用 RVE 的 RenderVideo 和图片入口。
    def __init__(
        self,
        modelPath: os.PathLike,
        num_threads: int,
        scale: int,
        gpuid: int = 0,
        width: int = 1920,
        height: int = 1080,
        tilesize: int = 0,
        tilePad=10,
        hdr_mode=False,
    ):
        self.modelPath = Path(modelPath)
        self.gpuid = gpuid
        self.scale = scale
        self.tilesize = tilesize
        self.tilePad = tilePad
        self.width = width
        self.height = height
        self.hdr_mode = hdr_mode
        self.backend = "ncnn"
        self.net = None
        self._ready = Event()
        self.hotReload()

    def hotUnload(self):
        self._ready.clear()
        self.net = None

    def hotReload(self):
        if self.net is None:
            self.net = NCNNImageUpscaler(self.modelPath, self.scale, gpu_id=self.gpuid,
                                         tile=self.tilesize, pad=self.tilePad)
        self._ready.set()

    def __call__(self, imageChunk: Frame):
        # 暂停与渲染分属两条线程。当前帧持有本地引用，下一帧等待恢复。
        net = self.net
        while net is None:
            self._ready.wait()
            net = self.net
        img = net(imageChunk.get_frame_np())
        result = Frame(self.backend, self.width * self.scale, self.height * self.scale,
                       imageChunk.device, gpu_id=imageChunk.gpu_id,
                       hdr_mode=self.hdr_mode, dtype=imageChunk.dtype)
        result.set_frame_np(img)
        return result
