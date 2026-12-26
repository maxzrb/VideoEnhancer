# SPDX-License-Identifier: Apache-2.0
# Twins: Copyright (c) 2021 Meituan. Written by Xinjie Li, Xiangxiang Chu.
# 根据 FlowFormer-Official 6ba7ea82 与 timm 0.9.16 的 Twins-SVT 推理结构改写。
# 改动包括双向共享特征、分批编码代价图和只对最终光流上采样，来源及许可见 licenses/RVE。
"""GIMM-VFI-F 使用的 FlowFormer 推理网络。只依赖 PyTorch。"""

import torch
from torch import nn
from torch.nn import functional as F


def _grid(h, w, ref):
    y, x = torch.meshgrid(
        torch.arange(h, device=ref.device), torch.arange(w, device=ref.device), indexing="ij"
    )
    return torch.stack((x, y), dim=-1).to(ref.dtype)


def _position(xy, channels):
    # 训练时使用 3.14 和 1/200，不能用标准 Transformer 的指数频带替代。
    freq = torch.arange(channels // 4, device=xy.device, dtype=torch.float32)
    x, y = (3.14 * xy.float().unsqueeze(-1) * freq * 0.005).unbind(-2)
    return torch.cat((x.sin(), x.cos(), y.sin(), y.cos()), dim=-1).to(xy.dtype)


def _attention(q, k, v, heads=8):
    def split(tensor):
        return tensor.unflatten(-1, (heads, -1)).transpose(1, 2)

    out = F.scaled_dot_product_attention(split(q), split(k), split(v))
    return out.transpose(1, 2).flatten(2)


def _tokens(image):
    return image.flatten(2).transpose(1, 2)


def _image(tokens, h, w):
    return tokens.transpose(1, 2).unflatten(2, (h, w))


class _SpatialAttention(nn.Module):
    """Twins 的局部和全局注意力。代价编码阶段的查询和键还需拼入上下文。"""

    def __init__(self, channels, heads, reduction, context):
        super().__init__()
        self.heads = heads
        self.reduction = reduction
        self.proj = nn.Linear(channels, channels)
        if context:
            self.context_proj = nn.Linear(256, 64)
            self.q = nn.Linear(channels + 64, channels)
            self.k = nn.Linear(channels if reduction else channels + 64, channels)
            self.v = nn.Linear(channels, channels)
            if reduction:
                self.sr_key = nn.Conv2d(channels + 64, channels, reduction, reduction)
                self.sr_value = nn.Conv2d(channels, channels, reduction, reduction)
        elif reduction:
            self.q = nn.Linear(channels, channels)
            self.kv = nn.Linear(channels, channels * 2)
            self.sr = nn.Conv2d(channels, channels, reduction, reduction)
        else:
            self.qkv = nn.Linear(channels, channels * 3)
        if reduction:
            self.norm = nn.LayerNorm(channels)

    def _local(self, x, context):
        batch, h, w, channels = x.shape
        rows, cols = (h + 6) // 7, (w + 6) // 7

        def windows(data):
            data = F.pad(data, (0, 0, 0, cols * 7 - w, 0, rows * 7 - h))
            data = data.view(batch, rows, 7, cols, 7, -1).transpose(2, 3)
            return data.reshape(-1, 49, data.shape[-1])

        data = windows(x)
        if context is None:
            q, k, v = self.qkv(data).chunk(3, dim=-1)
        else:
            source = torch.cat((data, windows(context)), dim=-1)
            source = source + _position(_grid(7, 7, x).view(1, 49, 2), source.shape[-1])
            q, k, v = self.q(source), self.k(source), self.v(data)
        out = _attention(q, k, v, self.heads).view(batch, rows, cols, 7, 7, channels)
        return out.transpose(2, 3).reshape(batch, rows * 7, cols * 7, channels)[:, :h, :w]

    def _global(self, x, context):
        batch, h, w, channels = x.shape
        if context is None:
            q = self.q(x.flatten(1, 2))
            reduced = self.sr(x.permute(0, 3, 1, 2))
            k, v = self.kv(self.norm(_tokens(reduced))).chunk(2, -1)
        else:
            stride = self.reduction
            pad = (0, 0, 0, -w % stride, 0, -h % stride)
            data = F.pad(x, pad)
            source = F.pad(torch.cat((x, context), dim=-1), pad)
            height, width = source.shape[1:3]
            coords = _grid(height, width, x)
            q = self.q(source + _position(coords, source.shape[-1])).flatten(1, 2)
            key = self.sr_key(source.permute(0, 3, 1, 2))
            value = self.sr_value(data.permute(0, 3, 1, 2))
            pos = _position(coords[::stride, ::stride].flatten(0, 1), channels)
            k = self.k(self.norm(_tokens(key)) + pos)
            v = self.v(self.norm(_tokens(value)))
            w = width
        out = _attention(q, k, v, self.heads)
        return out.view(batch, -1, w, channels)

    def forward(self, tokens, h, w, context=None):
        x = tokens.unflatten(1, (h, w))
        if context is not None:
            feature = self.context_proj(context.permute(0, 2, 3, 1))
            context = feature.expand(x.shape[0], -1, -1, -1)
        fn = self._global if self.reduction else self._local
        out = fn(x, context)[:, :h, :w]
        return self.proj(out.flatten(1, 2))


class _SpatialBlock(nn.Module):
    def __init__(self, channels, heads, reduction=0, context=False):
        super().__init__()
        eps = 1e-5 if context else 1e-6
        self.norm1 = nn.LayerNorm(channels, eps=eps)
        self.attn = _SpatialAttention(channels, heads, reduction, context)
        self.norm2 = nn.LayerNorm(channels, eps=eps)
        self.mlp = nn.Module()
        self.mlp.fc1 = nn.Linear(channels, 4 * channels)
        self.mlp.fc2 = nn.Linear(4 * channels, channels)

    def forward(self, x, h, w, context=None):
        x = x + self.attn(self.norm1(x), h, w, context)
        return x + self.mlp.fc2(F.gelu(self.mlp.fc1(self.norm2(x))))


class _Twins(nn.Module):
    """只保留 Twins-SVT-Large 的 1/4 和 1/8 特征层。"""

    def __init__(self):
        super().__init__()
        self.svt = nn.Module()
        self.svt.patch_embeds = nn.ModuleList()
        self.svt.blocks = nn.ModuleList()
        self.svt.pos_block = nn.ModuleList()
        for cin, cout, stride, heads in ((3, 128, 4, 4), (128, 256, 2, 8)):
            patch = nn.Module()
            patch.proj = nn.Conv2d(cin, cout, stride, stride)
            patch.norm = nn.LayerNorm(cout)
            self.svt.patch_embeds.append(patch)
            self.svt.blocks.append(nn.ModuleList((
                _SpatialBlock(cout, heads), _SpatialBlock(cout, heads, 2 * stride),
            )))
            pos = nn.Module()
            pos.proj = nn.Sequential(nn.Conv2d(cout, cout, 3, padding=1, groups=cout))
            self.svt.pos_block.append(pos)
        # 权重保留了分类网络末端的归一化参数。保留结构以便严格校验整包。
        self.svt.norm = nn.LayerNorm(1024, eps=1e-6)

    def forward(self, image):
        features = []
        for patch, (local, reduced), pos in zip(
            self.svt.patch_embeds, self.svt.blocks, self.svt.pos_block
        ):
            x = patch.proj(image)
            h, w = x.shape[-2:]
            x = local(patch.norm(_tokens(x)), h, w)
            x = x + _tokens(pos.proj(_image(x, h, w)))
            image = _image(reduced(x, h, w), h, w).contiguous()
            features.append(image)
        return features


class _TokenBlock(nn.Module):
    """每个源像素有 8 个代价向量。解码时每次查询只取对应像素的 8 个向量。"""

    def __init__(self, channels=128):
        super().__init__()
        self.norm1 = nn.LayerNorm(channels)
        self.norm2 = nn.LayerNorm(channels)
        self.q = nn.Linear(channels, channels)
        self.k = nn.Linear(128, channels)
        self.v = nn.Linear(128, channels)
        self.proj = nn.Linear(128, channels)
        self.ffn = nn.Sequential(
            nn.Linear(channels, channels), nn.GELU(), nn.Identity(), nn.Linear(channels, channels)
        )

    def forward(self, x, memory=None, *, kv=None, position=None):
        query = self.norm1(x)
        if kv is None:
            source = query if memory is None else memory
            kv = self.k(source), self.v(source)
        if position is not None:
            query = query + position
        out = _attention(self.q(query), *kv)
        if position is not None:
            out = torch.cat((out, x), dim=-1)
        x = x + self.proj(out)
        return x + self.ffn(self.norm2(x))


class _CostPatches(nn.Module):
    def __init__(self):
        super().__init__()
        self.proj = nn.Sequential(
            nn.Conv2d(1, 16, 6, 2, 2), nn.ReLU(),
            nn.Conv2d(16, 32, 6, 2, 2), nn.ReLU(), nn.Conv2d(32, 64, 6, 2, 2),
        )
        self.ffn_with_coord = nn.Sequential(
            nn.Conv2d(128, 128, 1), nn.ReLU(), nn.Conv2d(128, 128, 1)
        )
        self.norm = nn.LayerNorm(128)

    def forward(self, maps, pos):
        out = self.proj(maps)
        features = torch.cat((out, pos.expand(out.shape[0], -1, -1, -1)), dim=1)
        return self.norm(_tokens(self.ffn_with_coord(features)))


class _CostEncoder(nn.Module):
    def __init__(self):
        super().__init__()
        self.latent_tokens = nn.Parameter(torch.empty(1, 8, 128))
        self.patch_embed = _CostPatches()
        self.input_layer = _TokenBlock()
        self.encoder_layers = nn.ModuleList(_TokenBlock() for _ in range(3))
        self.vertical_encoder_layers = nn.ModuleList()
        for _ in self.encoder_layers:
            layers = nn.Module()
            layers.local_block = _SpatialBlock(128, 8, context=True)
            layers.global_block = _SpatialBlock(128, 8, 4, context=True)
            self.vertical_encoder_layers.append(layers)

    def forward(self, maps, context):
        h, w = context.shape[-2:]
        # GIMM 传入的帧已补齐到 64 的倍数。按源像素分批，不切开匹配范围。
        coords = _grid(h // 8, w // 8, maps) * 8 + 4
        pos = _position(coords, 64).permute(2, 0, 1).unsqueeze(0)
        batch = max(1, (2 * 1024 * 1024) // (h * w))
        start = torch.cat([
            self.input_layer(self.latent_tokens, self.patch_embed(chunk, pos))
            for chunk in maps.split(batch)
        ])
        x = start
        for block, spatial in zip(self.encoder_layers, self.vertical_encoder_layers):
            x = block(x).transpose(0, 1)
            x = spatial.local_block(x, h, w, context)
            x = spatial.global_block(x, h, w, context).transpose(0, 1)
        return start + x


class _MotionFeatures(nn.Module):
    def __init__(self):
        super().__init__()
        self.convc1 = nn.Conv2d(145, 256, 1)
        self.convc2 = nn.Conv2d(256, 192, 3, padding=1)
        self.convf1 = nn.Conv2d(2, 128, 7, padding=3)
        self.convf2 = nn.Conv2d(128, 64, 3, padding=1)
        self.conv = nn.Conv2d(256, 126, 3, padding=1)

    def forward(self, corr, flow):
        c = F.relu(self.convc2(F.relu(self.convc1(corr))))
        f = F.relu(self.convf2(F.relu(self.convf1(flow))))
        encoded = F.relu(self.conv(torch.cat((c, f), dim=1)))
        return torch.cat((encoded, flow), dim=1)


class _MotionUpdate(nn.Module):
    def __init__(self):
        super().__init__()
        self.encoder = _MotionFeatures()
        self.aggregator = nn.Module()
        self.aggregator.to_v = nn.Conv2d(128, 128, 1, bias=False)
        self.aggregator.gamma = nn.Parameter(torch.empty(1))
        self.gru = nn.Module()
        for axis, kernel in enumerate(((1, 5), (5, 1)), 1):
            for gate in "zrq":
                layer = nn.Conv2d(512, 128, kernel, padding="same")
                self.gru.add_module(f"conv{gate}{axis}", layer)
        self.flow_head = nn.Module()
        self.flow_head.conv1 = nn.Conv2d(128, 256, 3, padding=1)
        self.flow_head.conv2 = nn.Conv2d(256, 2, 3, padding=1)
        self.mask = nn.Sequential(
            nn.Conv2d(128, 256, 3, padding=1), nn.ReLU(), nn.Conv2d(256, 576, 1)
        )

    def forward(self, x, context, corr, flow, attn):
        motion = self.encoder(corr, flow)
        values = _tokens(self.aggregator.to_v(motion))
        global_motion = motion + self.aggregator.gamma * _image(attn @ values, *x.shape[-2:])
        features = torch.cat((context, motion, global_motion), dim=1)
        for axis in (1, 2):
            joined = torch.cat((x, features), dim=1)
            z = getattr(self.gru, f"convz{axis}")(joined).sigmoid()
            r = getattr(self.gru, f"convr{axis}")(joined).sigmoid()
            candidate = getattr(self.gru, f"convq{axis}")(torch.cat((r * x, features), dim=1))
            x = (1 - z) * x + z * candidate.tanh()
        delta = self.flow_head.conv2(F.relu(self.flow_head.conv1(x)))
        return x, delta


class _Decoder(nn.Module):
    def __init__(self):
        super().__init__()
        self.flow_token_encoder = nn.Sequential(
            nn.Conv2d(81, 64, 1), nn.GELU(), nn.Conv2d(64, 64, 1)
        )
        self.proj = nn.Conv2d(256, 256, 1)
        self.decoder_layer = nn.Module()
        self.decoder_layer.cross_attend = _TokenBlock(64)
        self.update_block = _MotionUpdate()
        self.att = nn.Module()
        self.att.to_qk = nn.Conv2d(128, 256, 1, bias=False)
        # 发布的 GMA 权重包含位置表，实际匹配使用内容注意力。
        self.att.pos_emb = nn.Module()
        self.att.pos_emb.register_buffer("rel_ind", torch.empty(160, 160, dtype=torch.long))
        self.att.pos_emb.rel_height = nn.Embedding(319, 128)
        self.att.pos_emb.rel_width = nn.Embedding(319, 128)

    def forward(self, maps, memory, context):
        h, w = maps.shape[-2:]
        hidden, inp = self.proj(context).chunk(2, dim=1)
        hidden, inp = hidden.tanh(), inp.relu()
        q, k = _tokens(self.att.to_qk(inp)).chunk(2, dim=-1)
        attn = ((q * (128 ** -0.5)) @ k.transpose(1, 2)).softmax(dim=-1)
        cross = self.decoder_layer.cross_attend
        kv = cross.k(memory), cross.v(memory)
        origin = _grid(h, w, maps).view(-1, 1, 2)
        coords = origin
        # 训练时邻域第一维为横向位移，和 grid_sample 的坐标顺序相反。
        window = _grid(9, 9, maps).transpose(0, 1) - 4
        size = maps.new_tensor([w - 1, h - 1])
        for _ in range(32):
            grid = 2 * (coords.unsqueeze(1) + window) / size - 1
            local = F.grid_sample(maps, grid, align_corners=True).view(h, w, 81)
            local = local.permute(2, 0, 1).unsqueeze(0)
            query = _tokens(self.flow_token_encoder(local)).transpose(0, 1)
            tokens = cross(query, kv=kv, position=_position(coords, 64))
            corr = torch.cat((_image(tokens.transpose(0, 1), h, w), local), dim=1)
            flow = _image((coords - origin).transpose(0, 1), h, w)
            hidden, delta = self.update_block(hidden, inp, corr, flow, attn)
            coords = coords + _tokens(delta).transpose(0, 1)

        # 前 31 次解码的全分辨率预测不参与后续计算。
        mask = self.update_block.mask(hidden) * 0.25
        mask = mask.view(1, 1, 9, 8, 8, h, w).softmax(dim=2)
        flow = _image((coords - origin).transpose(0, 1), h, w)
        patches = F.unfold(8 * flow, 3, padding=1).view(1, 2, 9, 1, 1, h, w)
        out = (mask * patches).sum(dim=2).permute(0, 1, 4, 2, 5, 3)
        return out.reshape(1, 2, 8 * h, 8 * w)


class FlowFormer(nn.Module):
    """两帧共享特征和相关矩阵。一次只解码一个方向，控制显存峰值。"""

    def __init__(self):
        super().__init__()
        self.context_encoder = _Twins()
        self.memory_encoder = nn.Module()
        self.memory_encoder.feat_encoder = _Twins()
        self.memory_encoder.channel_convertor = nn.Conv2d(256, 256, 1, bias=False)
        self.memory_encoder.cost_perceiver_encoder = _CostEncoder()
        self.memory_decoder = _Decoder()

    def forward(self, first, second):
        pair = 2 * (torch.cat((first, second)) / 255.0) - 1.0
        features = self.context_encoder(pair)
        encoder = self.memory_encoder
        matching = encoder.channel_convertor(encoder.feat_encoder(pair)[-1])
        h, w = matching.shape[-2:]
        a, b = matching.flatten(2).unbind(0)
        costs = a.t() @ b
        flows = []
        for index, matrix in enumerate((costs, costs.t())):
            maps = matrix.contiguous().view(h * w, 1, h, w)
            context = features[-1][index:index + 1]
            memory = encoder.cost_perceiver_encoder(maps, context)
            flows.append(self.memory_decoder(maps, memory, context))
            del maps, memory
        return flows, features, matching
