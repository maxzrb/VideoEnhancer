# SPDX-License-Identifier: AGPL-3.0-only
"""对接独立后端的 GIMM 帧合成器。每对输入只估计一次双向光流。"""

import torch
from torch import nn
from torch.nn import functional as F

from .InterpolateGIMM import InterpolateGIMMTorch
from .InterpolateArchs.GIMM import gimmvfi_r as gimm
from .FlowFormer import FlowFormer


def _feature_layers(inputs, channels, depth):
    return nn.Sequential(
        nn.Conv2d(inputs, channels // 2, 3, padding=1),
        nn.Conv2d(channels // 2, channels, 3, padding=1),
        nn.LeakyReLU(0.1, inplace=True),
        *(gimm.LateralBlock(channels) for _ in range(depth)),
        nn.LeakyReLU(0.1, inplace=True),
        nn.Conv2d(channels, channels // 2, 3, padding=1, padding_mode="reflect"),
    )


class _FlowFormerGimm(gimm.GIMMVFI_R):
    """F 权重已输出合成器所需的 128/256 通道特征，不经过 R 版的投影层。"""

    def __init__(self):
        nn.Module.__init__(self)
        self.flow_estimator = FlowFormer()
        self.coord_sampler = gimm.CoordSampler3D([-1.0, 1.0])
        self.fwarp_type = "linear"
        self.g_filter = nn.Parameter(torch.empty(1, 1, 1, 3, 3))
        self.alpha_v = nn.Parameter(torch.empty(1))
        self.alpha_fe = nn.Parameter(torch.empty(1))
        self.cnn_encoder = _feature_layers(2, 32, 3)
        self.res_conv = _feature_layers(64, 64, 1)
        self.hyponet = gimm.HypoNet(add_coord_dim=32)
        self.num_flows = 3
        self.amt_init_decoder = gimm.NewInitDecoder(256, 64)
        self.amt_update4_low = self._get_updateblock(128, 2.0)
        self.amt_update4_high = self._get_updateblock(128, None)
        self.amt_final_decoder = gimm.NewMultiFlowDecoder(128, 64)
        self.amt_comb_block = nn.Sequential(
            nn.Conv2d(9, 18, 7, padding=3), nn.PReLU(18), nn.Conv2d(18, 3, 7, padding=3)
        )

    def cal_bidirection_flow(self, first, second):
        (forward, backward), features, matching = self.flow_estimator(first, second)
        corr = gimm.BidirCorrBlock(matching[:1], matching[1:], radius=4)
        flows = torch.stack((forward, backward), dim=2)
        normalized, scale = gimm.normalize_flow(torch.stack((forward, -backward), dim=2))
        a = [level[:1] for level in features]
        b = [level[1:] for level in features]
        return normalized, flows, scale, a, b, corr, flows


def _decode_strips(head, features, fa, fb, flow, mask, a, b):
    """先在整张特征图上按位移取样，再沿行拼接卷积输入，省去整幅 273 通道副本。"""
    left, right = (4 * gimm.resize(flow, 4)).chunk(2, dim=1)
    alpha = gimm.resize(mask, 4)
    parts = (
        gimm.resize(features, 4),
        gimm.warp(head.upsample(fa), left), gimm.warp(head.upsample(fb), right),
        left, right, alpha, a, b, gimm.warp(a, left), gimm.warp(b, right),
    )
    # 三个残差块各含五层 3×3 卷积，首尾各一层。每条取 17 行上下文后只写回中心。
    h, w = a.shape[-2:]
    halo = 17
    step = max(1, (128 * 1024) // w)
    count = head.num_flows
    output = a.new_empty(1, 8 * count, h, w)
    for start in range(0, h, step):
        stop = min(h, start + step)
        top = max(0, start - halo)
        strip = torch.cat([part[:, :, top:stop + halo] for part in parts], dim=1)
        pred = head.convblock(strip)
        output[:, :, start:stop] = pred[:, :, start - top:stop - top]
    dl, dr, dm, residual = output.split((count * 2, count * 2, count, count * 3), dim=1)
    return (dl + left.repeat(1, count, 1, 1), dr + right.repeat(1, count, 1, 1),
            (dm + alpha).sigmoid(), residual)


def _decode_motion(model, pair, motion, fa, fb, corr, t):
    """通过后端的 AMT 各层取得位移、混合权重和残差，跳过仅用于训练的图像输出。"""
    a, b = (2 * frame - 1 for frame in pair)
    left, right = (gimm.resize(motion * dt, 0.25) * 0.25 for dt in (-t, 1 - t))
    left, right, initial = model.amt_init_decoder(fa[-1], fb[-1], left, right, img0=a, img1=b)
    mask, features = initial.split((1, initial.size(1) - 1), dim=1)
    coords = gimm.build_coord(a).to(a.device)
    costs, coarse = model._amt_corr_scale_lookup(corr, coords, left, right, t, downsample=2)
    flow = torch.cat((left, right), dim=1)
    df, dv = model.amt_update4_low(features, coarse, costs)
    features = features + df
    flow = flow + dv
    df, dv = model.amt_update4_high(features, flow, gimm.resize(costs, 2))
    if a.size(-2) * a.size(-1) > 256 * 1024:
        return _decode_strips(model.amt_final_decoder, features + df, fa[0], fb[0], flow + dv, mask, a, b)
    return model.amt_final_decoder(
        features + df, fa[0], fb[0], *(flow + dv).chunk(2, dim=1), mask=mask, img0=a, img1=b
    )


def _combine(model, full, fields):
    """分条合成原尺寸图像，光流仍可从整帧采样，避免在显存中复制三份 4K 输入。"""
    height, width = full[0].shape[-2:]
    ratio = height // fields[0].shape[-2]
    count = model.num_flows
    a, b = ((2 * frame - 1).expand(count, -1, -1, -1) for frame in full)
    x = torch.linspace(-1, 1, width, device=a.device)
    y = torch.linspace(-1, 1, height, device=a.device)
    result = a.new_empty(1, 3, height, width)

    def sample(image, displacement, top):
        u, v = displacement.view(count, 2, -1, width).unbind(1)
        gx = x + u / ((width - 1) * 0.5)
        gy = y[top:top + v.size(1), None] + v / ((height - 1) * 0.5)
        grid = torch.stack((gx, gy), dim=-1)
        return F.grid_sample(image, grid, align_corners=True, padding_mode="border")

    # 两层 7×7 卷积需要六行上下文，双线性上采样再多取一行低分辨率数据。
    step = max(1, (512 * 1024) // width)
    for start in range(0, height, step):
        stop = min(start + step, height)
        top = max(0, (start - 6) // ratio - 1)
        bottom = (stop + 6 + ratio - 1) // ratio + 1
        va, vb, mask, residual = (gimm.resize(field[:, :, top:bottom], ratio) for field in fields)
        offset = top * ratio
        alpha = mask.view(count, 1, -1, width)
        blends = sample(a, va * ratio, offset) * alpha + sample(b, vb * ratio, offset) * (1 - alpha)
        blends += residual.view_as(blends)
        correction = model.amt_comb_block(blends.flatten(0, 1).unsqueeze(0))
        rgb = (blends.mean(0, keepdim=True) + correction + 1) * 0.5
        result[:, :, start:stop] = rgb[:, :, start - offset:stop - offset]
    return result.clamp_(0, 1)


class InterpolateGimmVideo(InterpolateGIMMTorch):
    @torch.inference_mode()
    def _load(self):
        self.dtype = torch.float32
        # 双向相关矩阵的显存随光流像素数的平方增长。限制为 1080p 补齐后的半分辨率。
        while self.ph * self.pw * self.scale ** 2 > 960 * 576:
            self.scale /= 2
            unit = int(64 / self.scale)
            self.pw = (self.width + unit - 1) // unit * unit
            self.ph = (self.height + unit - 1) // unit * unit
            self.padding = (0, self.pw - self.width, 0, self.ph - self.height)
        bundle = torch.load(self.interpolateModel, map_location="cpu", weights_only=True)
        state = bundle.get("gimmvfi", bundle.get("gimmvfi_r"))
        if state is None:
            raise ValueError("GIMM 权重缺少帧合成网络")
        if "flow_estimator.memory_decoder.flow_token_encoder.0.weight" in state:
            # 按上游完整模型的加载方式使用合成权重内的光流网络，外层另附的一份参数不同。
            with torch.device("meta"):
                model = _FlowFormerGimm()
        else:
            model = gimm.GIMMVFI_R(self.interpolateModel, self.width, self.height)
        model.load_state_dict(state, strict=True, assign=True)
        self.flownet = model.eval().to(device=self.device, dtype=self.dtype)
        self.steps = []
        for index in range(1, self.ceilInterpolateFactor):
            t = index / self.ceilInterpolateFactor
            time = torch.full((1, 1, 1, 1), t, device=self.device)
            coords = model.sample_coord_input(
                1, (self.ph, self.pw), [t], device=self.device, upsample_ratio=self.scale
            )
            self.steps.append(((coords, None), time))

    @torch.inference_mode()
    def __call__(self, img1, transition=False):
        first = self.frame0
        self.frame0 = F.pad(img1.get_frame_tensor(), self.padding)
        if first is None:
            return
        if transition:
            for _ in self.steps:
                yield img1
            return

        model = self.flownet
        full = (first.to(self.device, self.dtype), self.frame0.to(self.device, self.dtype))
        a, b = (gimm.resize(x, self.scale) for x in full)
        normal, flows, scale, fa, fb, corr, _ = model.cal_bidirection_flow(a * 255, b * 255)
        for coord, t in self.steps:
            prediction = model.predict_flow(normal, coord, t, flows)
            motion = gimm.unnormalize_flow(prediction, scale).squeeze(2)
            fields = _decode_motion(model, (a, b), motion, fa, fb, corr, t)
            output = _combine(model, full, fields)
            del fields
            frame = output[:, :, :self.height, :self.width]
            if not torch.isfinite(frame).all():
                raise ValueError("GIMM 输出包含非有限像素")
            yield img1.get_dummy_frame().set_frame_tensor(frame)
