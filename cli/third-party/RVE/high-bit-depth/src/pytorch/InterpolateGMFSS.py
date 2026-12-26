# SPDX-License-Identifier: AGPL-3.0-only
"""GMFSS-Fortuna 推理入口。网络层由独立 RVE 组件提供，来源见 licenses/RVE。"""

import torch
from torch import nn
from torch.nn import functional as F

from .BaseInterpolate import BaseInterpolate, DynamicScale
from .InterpolateArchs.DetectInterpolateArch import ArchDetect
from .InterpolateArchs.GMFSS.FeatureNet import FeatureNet
from .InterpolateArchs.GMFSS.FusionNet_b import GridNet as BaseGridNet
from .InterpolateArchs.GMFSS.FusionNet_u import GridNet as UnionGridNet
from .InterpolateArchs.GMFSS.MetricNet import MetricNet
from .InterpolateArchs.GMFSS.gmflow.gmflow import GMFlow
from .TorchUtils import TorchUtils
from ..utils.Util import log


def _load_networks(path, ensemble, device, dtype):
    weights = torch.load(path, map_location="cpu", weights_only=True, mmap=True)
    kind = str(weights.get("metadata", {}).get("model_type", "")).lower()
    if kind not in ("base", "union"):
        kind = "union" if "rife" in weights else "base"
    layers = nn.ModuleDict({
        "flownet": GMFlow(),
        "feat_ext": FeatureNet(),
        "metricnet": MetricNet(),
        "fusionnet": BaseGridNet() if kind == "base" else UnionGridNet(),
    })
    if kind == "union":
        if "rife" not in weights:
            raise ValueError("GMFSS Union 权重缺少 RIFE 分支")
        if ArchDetect(weights["rife"]).getArchName().lower() == "rife46":
            from .InterpolateArchs.GMFSS.IFNet_HDv3 import IFNet
        else:
            from .InterpolateArchs.GMFSS.IFNet_HDv3_422 import IFNet
        layers["rife"] = IFNet(ensemble=ensemble)
    for name, layer in layers.items():
        layer.load_state_dict(weights[name])
    return layers.eval().to(device=device, dtype=dtype)


def _resize(value, scale):
    return F.interpolate(value, scale_factor=scale, mode="bilinear", align_corners=False)


def _match_bytes(h, w, itemsize):
    # 光流网络先在 1/8 尺寸做全局匹配，再在 1/4 尺寸做局部匹配。
    # 对应的峰值为相关矩阵和 softmax，或 9×9×128 窗口和矩阵乘法缓冲。
    global_size = ((h // 8) * (w // 8)) ** 2
    local_size = (h // 4) * (w // 4) * 9 * 9 * 128
    return max(global_size, local_size) * 2 * itemsize


def _warp(value, flow, metric):
    # 双线性前向投影。逐个邻点累加，避免同时复制四份整帧特征。
    # 半精度大画面的亚像素位置、遮挡权重和累加器都保留 FP32。
    n, channels, height, width = value.shape
    x = flow[:, 0:1].float() + torch.arange(width, device=value.device)
    y = flow[:, 1:2].float() + torch.arange(height, device=value.device)[:, None]
    x0, y0 = x.floor(), y.floor()
    dx, dy = x - x0, y - y0
    confidence = metric.float().exp()
    corners = []
    total = confidence.new_zeros(n, 1, height * width)
    for row, fy in ((y0, 1 - dy), (y0 + 1, dy)):
        for col, fx in ((x0, 1 - dx), (x0 + 1, dx)):
            valid = (col >= 0) & (col < width) & (row >= 0) & (row < height)
            index = (row.long() * width + col.long()).clamp_(0, height * width - 1).flatten(2)
            weight = (confidence * fx * fy).masked_fill_(~valid, 0).flatten(2)
            total.scatter_add_(2, index, weight)
            corners.append((index, weight))
    total.add_(1e-7)
    # 每次至多展开约 64 MiB，按通道切分不会改变运动范围。
    block = max(1, (64 * 1024**2) // (4 * n * height * width))
    result = value.new_empty(n, channels, height * width)
    for start in range(0, channels, block):
        src = value[:, start:start + block].flatten(2)
        acc = total.new_zeros(src.shape)
        for index, weight in corners:
            acc.scatter_add_(2, index.expand_as(src), src * weight)
        result[:, start:start + block] = acc.div_(total)
    return result.view_as(value)


def _fuse(network, images, left, right, tile):
    # 光流、遮挡、各层投影都用整幅图。只有末端卷积网络分块。
    # 两次下采样要求边界对齐 4 像素，向外保留 64 像素覆盖最深路径的感受野。
    h, w = images.shape[-2:]
    if max(h, w) <= tile:
        return network(images, *(torch.cat(pair, dim=1) for pair in zip(left, right)))
    output = images.new_empty(1, 3, h * 2, w * 2)
    for y in range(0, h, tile):
        y0, y1 = max(0, y - 64), min(h, y + tile + 64)
        end_y = min(h, y + tile)
        for x in range(0, w, tile):
            x0, x1 = max(0, x - 64), min(w, x + tile + 64)
            end_x = min(w, x + tile)
            levels = [torch.cat([v[:, :, y0 // d:y1 // d, x0 // d:x1 // d] for v in (a, b)], dim=1)
                      for d, a, b in zip((1, 2, 4), left, right)]
            patch = network(images[:, :, y0:y1, x0:x1], *levels)
            output[:, :, 2*y:2*end_y, 2*x:2*end_x] = patch[
                :, :, 2*(y-y0):2*(end_y-y0), 2*(x-x0):2*(end_x-x0)]
    return output


class InterpolateGMFSSTorch(BaseInterpolate):
    def __init__(self, modelPath, ceilInterpolateFactor=2, width=1920, height=1080,
                 device="default", dtype="auto", UHDMode=False, ensemble=False,
                 dynamicScaledOpticalFlow=False, gpu_id=0, hdr_mode=False, **kwargs):
        self.width, self.height = width, height
        self.interpolateModel = modelPath
        self.ensemble = ensemble
        self.ceilInterpolateFactor = ceilInterpolateFactor
        self.scale = 0.5 if UHDMode else 1.0
        self.HAS_PYTORCH_CUDA = torch.cuda.is_available()
        self.torchUtils = TorchUtils(width, height, hdr_mode=hdr_mode, device_type=device)
        self.device = self.torchUtils.handle_device(device, gpu_id=gpu_id)
        self.dtype = self.torchUtils.handle_precision(dtype)
        self.dynamicScale = None
        if dynamicScaledOpticalFlow:
            from ..utils.SSIM import SSIM
            similarity = SSIM().to(device=self.device, dtype=self.dtype)
            self.dynamicScale = DynamicScale({0.25: 0.25, 0.5: 0.5, 0.75: 1.0}, similarity)
        # 为特征、融合、CUDA 工作区留出一半显存。若单向匹配仍过大，只缩小估算光流的图像。
        gpu = torch.device(self.device).type == "cuda"
        self.match_budget = torch.cuda.get_device_properties(self.device).total_memory // 2 if gpu else float("inf")
        while True:
            multiple = 256 if dynamicScaledOpticalFlow else int(64 / self.scale)
            self.padding = (0, -width % multiple, 0, -height % multiple)
            h, w = height + self.padding[3], width + self.padding[1]
            if (self.scale <= 0.25 or
                    _match_bytes(int(h * self.scale / 2), int(w * self.scale / 2), self.dtype.itemsize) <= self.match_budget):
                break
            self.scale *= 0.5
            log(f"GMFSS 使用光流倍率 {self.scale}，按原尺寸合成。")
        # 两组原画特征及其投影，各含三层。大画幅只在用到对应层时上传缓存。
        feature_bytes = (64 // 4 + 128 // 16 + 192 // 64) * h * w * self.dtype.itemsize
        self.offload = feature_bytes * 4 > self.match_budget
        self.tile = 320 if self.offload else 448
        self.frame0 = None
        self._load()

    @torch.inference_mode()
    def _load(self):
        self.flownet = _load_networks(self.interpolateModel, self.ensemble, self.device, self.dtype)
        self.steps = [torch.tensor([i / self.ceilInterpolateFactor], device=self.device, dtype=self.dtype)
                      for i in range(1, self.ceilInterpolateFactor)]
        self.features = None
        log("GMFSS loaded")

    def _features(self, image):
        features = self.flownet["feat_ext"](image)
        if self.offload:
            return tuple(feature.cpu() for feature in features)
        return features

    def _warp_levels(self, flow, metric, features, weight):
        displacement, mask = flow * weight, metric * weight
        levels = [_warp(features[0].to(self.device), displacement, mask)]
        for feature, scale in zip(features[1:], (0.5, 0.25)):
            levels.append(_warp(feature.to(self.device), _resize(displacement, scale) * scale,
                                _resize(mask, scale)))
        return levels

    @torch.inference_mode()
    def __call__(self, img1, transition=False):
        first = self.frame0
        self.frame0 = F.pad(img1.get_frame_tensor(), self.padding)
        if first is None:
            return
        if transition:
            self.features = None
            for _ in self.steps:
                yield img1
            return

        second, nets = self.frame0, self.flownet
        scale = self.scale
        if self.dynamicScale:
            scale = min(scale, self.dynamicScale.dynamicScaleCalculation(first, second))
        a, b = _resize(first, 0.5), _resize(second, 0.5)
        # 只在估算阶段改变光流分辨率。恢复坐标后，各补间时刻共用同一对位移和置信度。
        x, y = (_resize(a, scale), _resize(b, scale)) if scale != 1 else (a, b)
        motion = nets["flownet"]
        if 2 * _match_bytes(*x.shape[-2:], x.element_size()) <= self.match_budget:
            flow = motion(x, y, pred_bidir_flow=True)
        else:
            flow = torch.cat((motion(x, y), motion(y, x)))
        if scale != 1:
            flow = _resize(flow, 1 / scale) / scale
        ab, ba = flow.chunk(2)
        m0, m1 = nets["metricnet"](a, b, ab, ba)
        # 第二幅的特征传给下一对原画，切镜时重新计算。
        fa = self._features(first) if self.features is None else self.features
        fb = self.features = self._features(second)
        for t in self.steps:
            complement = 1 - t
            left = _warp(a, ab * t, m0 * t)
            right = _warp(b, ba * complement, m1 * complement)
            images = [left, nets["rife"](a, b, t), right] if "rife" in nets else [a, left, right, b]
            f0 = self._warp_levels(ab, m0, fa, t)
            f1 = self._warp_levels(ba, m1, fb, complement)
            output = _fuse(nets["fusionnet"], torch.cat(images, dim=1), f0, f1, self.tile)
            del f0, f1
            frame = output[:, :, :self.height, :self.width].clamp_(0, 1)
            yield img1.get_dummy_frame().set_frame_tensor(frame)
