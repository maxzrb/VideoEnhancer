from typing import Any, Optional
from functools import lru_cache
try:
    import numpy as np
except ImportError:
    pass
from .Util import resize_image_np
from .PixelFormat import to_uint16, to_uint8_compat
_torch = None

@lru_cache(maxsize=32)
def _init_pytorch(device, gpu_id, dtype, width, height, hdr_mode):
    global _torch
    import torch
    from ..pytorch.TorchUtils import TorchUtils
    _torch = torch
    utility = TorchUtils(width=width, height=height, device_type=device,
                         hdr_mode=hdr_mode, gpu_id=gpu_id)
    return (utility, utility.init_stream(gpu_id=gpu_id),
            utility.handle_device(device, gpu_id), utility.handle_precision(dtype))


class Frame:
    def __init__(self, backend: str, width: int, height: int, device, gpu_id, hdr_mode, dtype):
        self.backend = backend
        self.width = width
        self.height = height
        self.gpu_id = gpu_id
        self.device = device
        self.hdr_mode = hdr_mode
        self.dtype = dtype
        
        self.tensor_conversions = 0
        self._tensor: Optional[Any] = None
        self._np: Optional[np.ndarray] = None
        self._bytes: Optional[bytes | bytearray] = None
        
        if backend in ("pytorch", "tensorrt"):
            self._torch_utils, self._pytorch_stream, self._pytorch_device, self._pytorch_dtype = _init_pytorch(device, gpu_id, dtype, width, height, hdr_mode)

    def _invalidate_cache(self, keep: str):
        """Clear cached representations except the one being set."""
        if keep != "tensor":
            self._tensor = None
        if keep != "np":
            self._np = None
        if keep != "bytes":
            self._bytes = None

    def set_frame_bytes(self, frame: bytes | bytearray) -> "Frame":
        if not isinstance(frame, (bytes, bytearray)):
            raise TypeError(f"需要 bytes 或 bytearray，收到 {type(frame).__name__}")
        self._invalidate_cache("bytes")
        self._bytes = frame
        return self
    
    def set_frame_tensor(self, frame: Any, *, producer_stream=None) -> "Frame":
        if _torch is not None and not isinstance(frame, _torch.Tensor):
            raise TypeError(f"Expected torch.Tensor, got {type(frame).__name__}")
        self._invalidate_cache("tensor")
        self._tensor = frame.clone()
        if producer_stream is None:
            self._torch_utils.sync_all_streams()
        else:
            # 调用方在该流内生成输出并复制，交付前只等待该流。
            self._torch_utils.sync_stream(producer_stream)
        return self

    def set_frame_np(self, frame: Any) -> "Frame":
        if not isinstance(frame, np.ndarray):
            raise TypeError(f"Expected np.ndarray, got {type(frame).__name__}")
        self._invalidate_cache("np")
        self._np = to_uint16(frame)
        return self
    # --- Lazy Getters ---
    
    def get_frame_tensor(self, clear_cache:bool =False) -> Any:
        """
        Get the frame as a torch tensor in format (1, C, H, W).
        """
        
        self._torch_utils, self._pytorch_stream, self._pytorch_device, self._pytorch_dtype = _init_pytorch(
            self.device, self.gpu_id, self.dtype, self.width, self.height, self.hdr_mode)
        if self._tensor is None:
            if self._bytes is not None:
                self._tensor = self._torch_utils.frame_to_tensor(
                    self._bytes, self._pytorch_stream, self._pytorch_device, self._pytorch_dtype, 
                )
            elif self._np is not None:
                self._tensor = self._torch_utils.np_to_tensor(
                    self._np, self._pytorch_device, self._pytorch_dtype
                )
        if clear_cache:
            self._invalidate_cache("tensor")
            
        return self._tensor.clone()

    def get_frame_bytes(self, clear_cache: bool = False) -> bytes:
        if self._bytes is None:
            if self._tensor is not None:
                self._bytes = self._torch_utils.tensor_to_frame(self._tensor).tobytes()
            elif self._np is not None:
                self._bytes = self._np_to_bytes(self._np)

        if clear_cache:
            self._invalidate_cache("bytes")

        return bytes(self._bytes)

    def get_frame_np(self, clear_cache: bool = False) -> Any:
        """
        Get the frame as a numpy array in format (H, W, C).
        """
        if self._np is None:
            if self._tensor is not None:
                self._np = self._torch_utils.tensor_to_frame(self._tensor)
                
            elif self._bytes is not None:
                self._np = self._bytes_to_np(self._bytes)

        if clear_cache:
            self._invalidate_cache("np")
        return self._np

    # --- Conversion helpers ---
    def _bytes_to_np(self, data: bytes | bytearray) -> Any:
        # Assuming raw RGB/BGR bytes
        channels = 3
        
        return np.frombuffer(data, dtype=np.uint16).reshape(
            self.height, self.width, int(channels)
        )

    def _np_to_bytes(self, arr: Any) -> bytes:
        return arr.tobytes()

    def resize_frame(self, new_width: int, new_height: int) -> "Frame":
        
        if self._tensor is not None:
            self._tensor = self._torch_utils.resize_tensor(
                self._tensor, new_width, new_height
            )
        if self._np is not None:
            self._np = resize_image_np(
                self._np, new_width, new_height
            )
        if self._bytes is not None:
            np_frame = self._bytes_to_np(self._bytes)
            resized_np = resize_image_np(
                np_frame, new_width, new_height
            )
            self._bytes = self._np_to_bytes(resized_np)
        self.width = new_width
        self.height = new_height
        return self
    
    def get_np_sdr(self):
        """
        Get the frame as a numpy array in SDR format (H, W, C) with dtype uint8.
        """
        return to_uint8_compat(self.get_frame_np())

    def clone(self) -> "Frame":
        new_frame = Frame(
            backend=self.backend,
            width=self.width,
            height=self.height,
            device=self.device,
            gpu_id=self.gpu_id,
            hdr_mode=self.hdr_mode,
            dtype=self.dtype,
        )
        # 各种表示共享同一帧。优先复用不可变的原始字节，避免复制后立即丢弃其他缓存。
        if self._bytes is not None:
            new_frame.set_frame_bytes(bytes(self._bytes))
        elif self._np is not None:
            new_frame.set_frame_np(self._np.copy())
        elif self._tensor is not None:
            new_frame.set_frame_tensor(self._tensor)
        return new_frame
    
    def get_dummy_frame(self) -> "Frame":
        return Frame(
            backend=self.backend,
            width=self.width,
            height=self.height,
            device=self.device,
            gpu_id=self.gpu_id,
            hdr_mode=self.hdr_mode,
            dtype=self.dtype,
        )
