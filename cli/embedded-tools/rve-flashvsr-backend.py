# SPDX-License-Identifier: AGPL-3.0-only
# Copyright (c) 2026 VideoEnhancer contributors
# 本脚本与 RVE 结合运行；完整许可见 ../third-party/RVE/AGPL-3.0.txt。
"""Dedicated temporal FlashVSR runner used by rve-backend.

FlashVSR consumes a sequence of frames (at least 21 after padding), so it cannot
be represented by RVE's ordinary one-frame PyTorch upscaler wrapper.
"""

from __future__ import annotations

import argparse
import hashlib
import os
import sys
from pathlib import Path

import numpy as np
import torch

if backend := os.environ.get("VIDEOENHANCER_BACKEND_DIR"):
    sys.path.insert(0, backend)

from src.temporal_video import RawVideoWriter, iter_video_windows
from rve_output_scale import resize_tensor, temporal_target

# Triton defaults to the user profile.  Portable/sandboxed deployments may not
# have write access there, so keep all generated kernels beside the backend.
_triton_cache = Path(__file__).resolve().parent / "cache" / "triton"
_triton_cache.mkdir(parents=True, exist_ok=True)
os.environ.setdefault("TRITON_CACHE_DIR", str(_triton_cache))


REQUIRED_WEIGHTS = (
    "diffusion_pytorch_model_streaming_dmd.safetensors",
    "LQ_proj_in.ckpt",
    "TCDecoder.ckpt",
    "Wan2.1_VAE.pth",
)


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description="FlashVSR temporal backend for RVE")
    parser.add_argument("--input", required=True)
    parser.add_argument("--output", required=True)
    parser.add_argument("--model-dir", required=True)
    parser.add_argument("--ffmpeg-path", required=True)
    parser.add_argument("--custom-encoder", default="-c:v libx264 -crf 18")
    parser.add_argument("--scale", type=int, choices=(2, 4), default=4)
    parser.add_argument("--mode", choices=("tiny", "tiny-long", "full"), default="tiny-long")
    parser.add_argument("--precision", choices=("auto", "fp16", "fp32"), default="auto")
    parser.add_argument("--gpu", type=int, default=0)
    parser.add_argument("--window-length", type=int, default=29)
    parser.add_argument("--window-context", type=int, default=4)
    parser.add_argument("--overwrite", action="store_true")
    parser.add_argument("--probe", action="store_true")
    return parser.parse_args()


def validate_model_dir(model_dir: Path) -> None:
    if not model_dir.is_dir():
        raise FileNotFoundError(f"FlashVSR 模型目录不存在：{model_dir}")
    missing = [name for name in REQUIRED_WEIGHTS if not (model_dir / name).is_file()]
    if missing:
        raise FileNotFoundError("FlashVSR 模型不完整，缺少：" + "、".join(missing))


class CausalProjection(torch.nn.Module):
    """FlashVSR 1.1 的输入投影，卷积沿时间轴读取上一组帧的末尾。"""

    def __init__(self, layers):
        super().__init__()
        self.layers = layers
        self.clear_cache()

    def clear_cache(self):
        self.previous_input = None
        self.previous_features = None

    def stream_forward(self, frames):
        # 长视频管线先送一帧预热，之后每次送四帧。每个卷积都需要两帧历史。
        if self.previous_input is None:
            prefix = frames[:, :, :1].expand(-1, -1, 3, -1, -1)
            frames = torch.cat((prefix, frames), dim=2)
        layers = self.layers
        pixels = layers.pixel_shuffle(frames)
        features = layers.act1(layers.norm1(layers.conv1(pixels, self.previous_input)))
        self.previous_input = pixels[:, :, -2:].clone()
        history, self.previous_features = self.previous_features, features[:, :, -2:].clone()
        if history is None:
            return None
        encoded = layers.act2(layers.norm2(layers.conv2(features, history)))
        tokens = encoded.flatten(2).transpose(1, 2)
        return [head(tokens) for head in layers.linear_layers]


def configure_projection(pipe, model_dir):
    # 两版参数形状完全相同。只对官方 1.1 投影权重启用跨组缓存，目录名可任意修改。
    path = model_dir / "LQ_proj_in.ckpt"
    if path.stat().st_size != 575694948:
        return
    with path.open("rb") as stream:
        digest = hashlib.file_digest(stream, "sha256").hexdigest()
    if digest == "d6d011cdaaba6a52645086caa08fa04124e746f6ca568140a24007591142bfd2":
        model = pipe.denoising_model()
        model.LQ_proj_in = CausalProjection(model.LQ_proj_in)
        print("FLASHVSR_PROJECTION|1.1|causal", flush=True)


@torch.no_grad()
def create_pipeline(nodes, model_dir, mode, device, dtype):
    # 全量权重先搬到显卡会在启用显存管理之前耗尽显存。低显存时先在 CPU 包装 DiT。
    free, _ = torch.cuda.mem_get_info(device)
    element = torch.empty((), dtype=dtype).element_size()
    checkpoint = model_dir / REQUIRED_WEIGHTS[0]
    weights = checkpoint.stat().st_size * element // 2
    if mode != "tiny-long" or free >= weights + 4 * 1024**3:
        pipe = nodes.init_pipeline(mode, device, dtype)
        configure_projection(pipe, model_dir)
        return pipe, 256

    manager = nodes.ModelManager(torch_dtype=dtype, device="cpu")
    manager.load_models([str(checkpoint)])
    pipe = nodes.FlashVSRTinyLongPipeline.from_model_manager(manager, device=device)
    pipe.TCDecoder = nodes.build_tcdecoder(new_channels=[512, 256, 128, 128], device=device,
                                           dtype=dtype, new_latent_channels=16 + 768)
    pipe.TCDecoder.load_state_dict(torch.load(model_dir / "TCDecoder.ckpt", map_location="cpu",
                                               weights_only=True), strict=False)
    pipe.TCDecoder.clean_mem()
    projection = nodes.Buffer_LQ4x_Proj(in_dim=3, out_dim=1536, layer_num=1)
    projection.load_state_dict(torch.load(model_dir / "LQ_proj_in.ckpt", map_location="cpu",
                                          weights_only=True))
    pipe.denoising_model().LQ_proj_in = projection.to(device, dtype=dtype)
    configure_projection(pipe, model_dir)
    # 余量给注意力、前馈层和解码器。超出常驻预算的参数由原生包装器按层载入。
    budget = max(0, torch.cuda.mem_get_info(device)[0] - 3 * 1024**3)
    pipe.enable_vram_management(num_persistent_param_in_dit=budget // element)
    pipe.init_cross_kv(prompt_path=str(Path(nodes.__file__).with_name("posi_prompt.pth")))
    # 初始化提示词后原生管线会卸载 DiT，首块推理前重新载入常驻层。
    pipe.load_models_to_device(["dit"])
    print(f"FLASHVSR_OFFLOAD|{budget}|{element}", flush=True)
    return pipe, 160 if dtype == torch.float16 else 128


def tile_starts(length, size, overlap):
    if length <= size:
        return [0]
    steps = (length - overlap - 1) // (size - overlap)
    return [i * (length - size) // steps for i in range(steps + 1)]


def tile_spans(length, size, overlap, scale):
    """根据相邻块实际的重叠宽度淡入淡出，短边不用重复运算整块。"""
    starts = tile_starts(length, size, overlap)
    extent = min(length, size)
    for i, start in enumerate(starts):
        weight = torch.ones(extent * scale)
        if i:
            n = (starts[i - 1] + extent - start) * scale
            weight[:n] *= torch.hann_window(2 * n + 2, periodic=False)[1:n + 1]
        if i + 1 < len(starts):
            n = (start + extent - starts[i + 1]) * scale
            weight[-n:] *= torch.hann_window(2 * n + 2, periodic=False)[n + 1:-1]
        yield start, weight


def tile_shape(h, w, size, overlap, multiple):
    # 用相同的像素预算覆盖窄画面，减少不必要的分块和接缝。
    candidates = []
    for th in range(multiple, min(size * 2, h + multiple - 1) + 1, multiple):
        tw = min(size * 2, size * size // th) // multiple * multiple
        if min(th, tw) <= overlap:
            continue
        count = len(tile_starts(h, th, overlap)) * len(tile_starts(w, tw, overlap))
        candidates.append((count, abs(th - tw), th, tw))
    return min(candidates)[-2:]


def render_window(window, node, pipeline, args, size):
    scale, overlap = args.scale, 24
    count, h, w, _ = window.frames.shape
    # 原生节点按 8n+5 帧、输出 128 像素倍数向下截取。先补足末帧和边缘，推理后再裁回。
    time_pad = max(21, count + (5 - count) % 8) - count
    multiple = 128 // scale
    size = size * 4 // scale
    tile_h, tile_w = tile_shape(h, w, size, overlap, multiple)
    columns = list(tile_spans(w, tile_w, overlap, scale))
    output = weights = None
    for y, wy in tile_spans(h, tile_h, overlap, scale):
        for x, wx in columns:
            tile = window.frames[:, y:y + tile_h, x:x + tile_w]
            th, tw = tile.shape[1:3]
            if time_pad or th % multiple or tw % multiple:
                tile = np.pad(tile, ((0, time_pad), (0, -th % multiple), (0, -tw % multiple), (0, 0)), mode="edge")
            frames = torch.from_numpy(tile).float().div_(65535)
            block = node.main(
                frames=frames, mode=args.mode, scale=scale, color_fix=True,
                tiled_vae=True, tiled_dit=False, tile_size=size, tile_overlap=overlap,
                unload_dit=True, sparse_ratio=2.0, kv_ratio=3.0, local_range=11,
                seed=0, device=f"cuda:{args.gpu}", precision=args.precision,
                attention_mode="sparse_sage_attention", pipeline=pipeline,
            )[0][window.emit_start:window.emit_end, :th * scale, :tw * scale].float()
            if block.shape != (window.emit_end - window.emit_start, th * scale, tw * scale, 3):
                raise RuntimeError(f"FlashVSR 输出尺寸或帧数错误 {tuple(block.shape)}")
            if th == h and tw == w:
                return block
            if output is None:
                output = torch.zeros((block.shape[0], h * scale, w * scale, 3))
                weights = torch.zeros((h * scale, w * scale, 1))
            mask = (wy[:, None] * wx[None, :]).unsqueeze(2)
            ys, xs = slice(y * scale, (y + th) * scale), slice(x * scale, (x + tw) * scale)
            output[:, ys, xs].addcmul_(block, mask)
            weights[ys, xs].add_(mask)
            del block
    # 权重只和位置有关，整个窗口和三个通道共用一张二维权重图。
    return output.div_(weights)


@torch.inference_mode()
def main() -> int:
    args = parse_args()
    model_dir = Path(args.model_dir).resolve()
    validate_model_dir(model_dir)
    if args.window_length < 21:
        raise ValueError("FlashVSR 时间窗口不能小于 21 帧")
    if args.window_context < 0 or 2 * args.window_context >= args.window_length:
        raise ValueError("FlashVSR 时间窗口必须大于两侧上下文之和")
    if not torch.cuda.is_available():
        raise RuntimeError("FlashVSR 需要 NVIDIA CUDA GPU")
    torch.cuda.set_device(args.gpu)
    os.environ["RVE_FLASHVSR_MODEL_DIR"] = str(model_dir)

    from src.flashvsr import nodes

    print(f"FLASHVSR_READY|{torch.cuda.get_device_name(args.gpu)}|{model_dir}", flush=True)
    # 支持 Tensor Core 的设备可以用半精度保留更多常驻层，也能减少分块次数。
    if args.precision == "auto":
        args.precision = "fp16" if torch.cuda.get_device_capability(args.gpu)[0] >= 7 else "fp32"
    print(f"FLASHVSR_PRECISION|{args.precision}", flush=True)
    dtype = torch.float32 if args.precision == "fp32" else torch.float16
    pipeline, tile_size = create_pipeline(nodes, model_dir, args.mode, f"cuda:{args.gpu}", dtype)
    if args.probe:
        del pipeline
        torch.cuda.empty_cache()
        print("FLASHVSR_MODEL_VALID", flush=True)
        return 0

    fps, windows = iter_video_windows(args.input, args.window_length, args.window_context, args.ffmpeg_path)
    node = nodes.FlashVSRNode()
    writer = None
    encoded = 0
    try:
        for window in windows:
            print(f"FLASHVSR_DECODE|{window.decoded}|{window.expected}", flush=True)
            output = render_window(window, node, pipeline, args, tile_size)
            target = temporal_target(window.frames)
            if target == (output.shape[2], output.shape[1]):
                target = None
            if writer is None:
                width, height = target or (output.shape[2], output.shape[1])
                writer = RawVideoWriter(args.ffmpeg_path, args.input, args.output, args.custom_encoder,
                                        fps, width, height, args.overwrite)
            for frame in output:
                # 只为当前编码帧分配 16 位缓冲区。
                if target:
                    frame = resize_tensor(frame.permute(2, 0, 1)[None], *target)[0].permute(1, 2, 0)
                codes = frame.clamp_(0, 1).mul_(65535).add_(0.5)
                writer.write(codes.numpy().astype(np.uint16)[None])
            encoded += output.shape[0]
            print(f"FLASHVSR_PROCESS|{encoded}|{window.expected}|{args.scale}|{args.mode}", flush=True)
            del frame, codes, output
            torch.cuda.empty_cache()
        if writer is None:
            raise RuntimeError("输入视频没有可解码的视频帧")
        writer.close()
    except Exception:
        if writer is not None:
            writer.abort()
        raise
    del pipeline
    print(f"FLASHVSR_PEAK_VRAM|{torch.cuda.max_memory_allocated(args.gpu)}", flush=True)
    torch.cuda.empty_cache()
    print("FLASHVSR_COMPLETE|" + args.output, flush=True)
    return 0


if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except Exception as exc:
        print("FLASHVSR_ERROR|" + str(exc), file=sys.stderr, flush=True)
        raise
