from contextlib import nullcontext
from functools import cache

import numpy as np
import torch
import torch.nn.functional as F

from ..utils.Util import log


def _device_type(device):
    if device != "auto":
        return torch.device(device).type
    if torch.cuda.is_available():
        return "cuda"
    if torch.backends.mps.is_available():
        return "mps"
    return "xpu" if torch.xpu.is_available() else "cpu"


def _ieee_precision():
    # 外部 RVE 的部分模型在导入时启用 medium。模型初始化完成之前恢复 IEEE 精度，
    # 避免在每次切换流时反复修改进程设置。PyTorch 2.9 起应使用同一套新接口。
    if hasattr(torch.backends.cuda.matmul, "fp32_precision"):
        torch.backends.cuda.matmul.fp32_precision = "ieee"
        torch.backends.cudnn.fp32_precision = "ieee"
        torch.backends.cudnn.conv.fp32_precision = "ieee"
        torch.backends.cudnn.rnn.fp32_precision = "ieee"
    else:
        torch.set_float32_matmul_precision("highest")
        torch.backends.cudnn.allow_tf32 = False


class TorchUtils:
    def __init__(self, width, height, device_type: str, hdr_mode=False, padding=None, gpu_id=0):
        self.width = width
        self.height = height
        self.hdr_mode = hdr_mode
        self.gpu_id = gpu_id
        self.device_type = _device_type(device_type)
        if self.device_type == "cuda":
            _ieee_precision()
        self._accelerator = getattr(torch, self.device_type) if self.device_type in ("cuda", "xpu") else None
        self._stream_context = self._accelerator.stream if self._accelerator else nullcontext
        try:
            torch.empty(0).numpy()
            self.use_numpy = True
        except RuntimeError as exc:
            log(f"PyTorch 无法直接转为 NumPy，将逐元素传递：{exc}")
            self.use_numpy = False

    def init_stream(self, gpu_id=0):
        if self._accelerator is None:
            return None
        return self._accelerator.Stream(device=self.handle_device(self.device_type, gpu_id))

    def run_stream(self, stream):
        return self._stream_context(stream)

    def sync_stream(self, stream):
        if self._accelerator:
            stream.synchronize()
        elif self.device_type == "mps":
            torch.mps.synchronize()

    def sync_all_streams(self):
        if self._accelerator:
            self._accelerator.synchronize()
        elif self.device_type == "mps":
            torch.mps.synchronize()

    @staticmethod
    @cache
    def handle_device(device, gpu_id: int = 0) -> torch.device:
        # 只查询请求的设备，纯 CPU 路径也能独立工作。
        kind = _device_type(device)
        if kind in ("cuda", "xpu"):
            selected = torch.device(kind, gpu_id)
            log(f"Using Device: {getattr(torch, kind).get_device_name(selected)}")
            return selected
        return torch.device(kind)

    @staticmethod
    def handle_precision(precision) -> torch.dtype:
        log(f"Handling precision: {precision}")
        if precision == "auto":
            return torch.float32
        if precision == "float32":
            return torch.float32
        if precision == "float16":
            return torch.float16
        if precision == "bfloat16":
            raise ValueError("bfloat16 cannot meet the minimum 10-bit processing precision; use float16 or float32")
        return torch.float32

    @torch.inference_mode()
    def copy_tensor(self, tensorToCopy: torch.Tensor, tensorCopiedTo: torch.Tensor, stream: torch.Stream): # stream might be None
        with self.run_stream(stream):  # type: ignore
            tensorToCopy.copy_(tensorCopiedTo, non_blocking=True)
        
            self.sync_stream(stream)

    @torch.inference_mode()
    def frame_to_tensor(self, frame, stream: torch.Stream, device: torch.device, dtype: torch.dtype) -> torch.Tensor: # stream might be None
        with self.run_stream(stream):  # type: ignore
            if isinstance(frame, bytes):
                frame = bytearray(frame)
            # uint16 本身就在 0..65535。先转为连续的 NCHW 浮点缓冲，再就地归一化。
            pixels = torch.frombuffer(frame, dtype=torch.uint16).to(device=device, non_blocking=True)
            frame = (pixels.reshape(self.height, self.width, 3).permute(2, 0, 1).unsqueeze(0)
                     .to(dtype=torch.float32, memory_format=torch.contiguous_format))
            del pixels
            frame.div_(65535.0)
            frame = frame.to(dtype=dtype, non_blocking=True)
            self.sync_stream(stream)

        # No explicit sync for CPU here.
        return frame
    
    @staticmethod
    def clear_cache():
        if torch.cuda.is_available():
            torch.cuda.empty_cache()

    @staticmethod
    @torch.inference_mode()
    def pack_rgb48(frame: torch.Tensor):
        # 限幅会创建独立副本。后续运算复用该缓冲，原张量还要交给时序模型。
        pixels = frame.squeeze(0).permute(1, 2, 0).clamp(0., 1.).float()
        return pixels.mul_(65535.).round_().to(dtype=torch.uint16, memory_format=torch.contiguous_format)

    @torch.inference_mode()
    def tensor_to_frame(self, frame: torch.Tensor):
        tensor = self.pack_rgb48(frame).cpu()
        if self.use_numpy:
            # Convert to numpy array if possible
            return tensor.numpy()
        else:
            np_dtype = np.uint16
            return np.array(tensor.tolist(), dtype=np_dtype)
    
    @staticmethod
    @torch.inference_mode()
    def np_to_tensor(arr: np.ndarray, device, dtype):
        value = torch.from_numpy(arr).to(device=device, dtype=torch.float32)
        if np.issubdtype(arr.dtype, np.integer):
            value = value / np.iinfo(arr.dtype).max
        return value.to(dtype=dtype).permute(2, 0, 1).unsqueeze(0)

    
    @staticmethod
    @torch.inference_mode()
    def tensor_to_np(tensor: torch.Tensor) -> np.ndarray:
        return tensor.squeeze(0).permute(1, 2, 0).cpu().numpy()

    @staticmethod
    @torch.inference_mode()
    def resize_tensor(
        tensor: torch.Tensor,
        new_width: int,
        new_height: int,
        mode: str = "bilinear",
    ) -> torch.Tensor:
        return F.interpolate(
            tensor,
            size=(new_height, new_width),
            mode=mode,
            align_corners=False if mode in ["linear", "bilinear", "bicubic", "trilinear"] else None,
        )
