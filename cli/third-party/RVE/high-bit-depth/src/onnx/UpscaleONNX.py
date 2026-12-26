import os
import re
import sys
import time

import numpy as np

# The portable build already ships CUDA/cuDNN beside PyTorch. Register that
# DLL directory before ONNX Runtime creates its CUDA execution provider.
_DLL_HANDLES = []
_TORCH_LIB = os.path.join(sys.prefix, "Lib", "site-packages", "torch", "lib")
if os.name == "nt" and hasattr(os, "add_dll_directory"):
    if os.path.isdir(_TORCH_LIB):
        _DLL_HANDLES.append(os.add_dll_directory(_TORCH_LIB))

import onnxruntime as ort

if os.name == "nt" and os.path.isdir(_TORCH_LIB) and hasattr(ort, "preload_dlls"):
    ort.preload_dlls(directory=_TORCH_LIB)
ort.set_default_logger_severity(3)

from ..utils.Util import log
from ..utils.Frame import Frame
from ..utils.TiledInference import stitch, tile_axis
from ..utils.PixelFormat import to_uint16


def getONNXScale(modelPath: str = "") -> int:
    # 导入的模型可以任意命名。CLI 已从模型图确认原生倍率，输出倍率由后续缩放处理。
    native_scale = os.environ.get("VIDEOENHANCER_ONNX_NATIVE_SCALE")
    if native_scale:
        return int(native_scale)
    name = os.path.splitext(os.path.basename(modelPath))[0].lower()
    match = re.search(r"(?:^|[_-])(\d+)x(?:[_-]|$)|(?:^|[_-])x(\d+)(?:[_-]|$)", name)
    if match:
        return int(match.group(1) or match.group(2))
    raise ValueError(
        "Scale not found in ONNX model name. Include a scale such as '2x_' or '-x2-' in the filename."
    )


def _static_dimension(value):
    return int(value) if isinstance(value, int) and value > 0 else None


class UpscaleONNX:
    """ONNX Runtime upscaler with CUDA/DirectML/CPU provider fallback.

    Dynamic models run on the complete frame. Static-shape models are applied
    tile by tile, so fixed 240x320-style exports can process arbitrary videos.
    """

    @classmethod
    def getModelScale(cls, modelPath: str) -> int:
        return getONNXScale(modelPath)

    def __init__(
        self,
        modelPath: str,
        device="default",
        tile_pad: int = 10,
        precision: str = "auto",
        width: int = 1920,
        height: int = 1080,
        scale: int | None = None,
        tilesize: int = 0,
        gpu_id: int = 0,
        hdr_mode: bool = False,
    ):
        if not os.path.isfile(modelPath):
            raise FileNotFoundError(modelPath)

        self.width = width
        self.height = height
        self.scale = scale or self.getModelScale(modelPath)
        self.modelPath = modelPath
        self.device = device
        self.tile_pad = max(0, int(tile_pad))
        self.tilesize = max(0, int(tilesize or 0))
        # 已知窗口注意力模型通过环境变量声明输入尺寸约束和安全分块大小。
        self.input_multiple = max(1, int(os.environ.get("VIDEOENHANCER_ONNX_INPUT_MULTIPLE", "1")))
        self.minimum_size = max(0, int(os.environ.get("VIDEOENHANCER_ONNX_MINIMUM_SIZE", "0")))
        self.gpu_id = gpu_id
        self.hdr_mode = hdr_mode
        self.paused = False

        options = ort.SessionOptions()
        options.graph_optimization_level = ort.GraphOptimizationLevel.ORT_ENABLE_ALL
        options.log_severity_level = 3
        self.inference_session = self._create_session(options)
        self.input_info = self.inference_session.get_inputs()[0]
        self.output_info = self.inference_session.get_outputs()[0]
        self.input_name = self.input_info.name

        shape = list(self.input_info.shape)
        if len(shape) != 4:
            raise ValueError(f"ONNX SR model must have one 4D image input, got {shape}")
        if shape[1] == 3 or shape[1] in (None, "channels", "C"):
            self.layout = "NCHW"
            self.model_height = _static_dimension(shape[2])
            self.model_width = _static_dimension(shape[3])
        elif shape[3] == 3:
            self.layout = "NHWC"
            self.model_height = _static_dimension(shape[1])
            self.model_width = _static_dimension(shape[2])
        else:
            raise ValueError(f"Unable to identify RGB channel dimension in ONNX input {shape}")

        type_map = {
            "tensor(float16)": np.float16,
            "tensor(float)": np.float32,
            "tensor(double)": np.float64,

        }
        if self.input_info.type not in type_map:
            raise ValueError(f"Unsupported ONNX input type: {self.input_info.type}")
        self.input_dtype = type_map[self.input_info.type]
        requested = precision.lower() if isinstance(precision, str) else "auto"
        if requested not in ("auto", "float16", "float32"):
            raise ValueError(f"Unsupported ONNX precision request: {precision}")
        if requested != "auto" and np.dtype(self.input_dtype).name != requested:
            log(
                f"ONNX model input is {np.dtype(self.input_dtype).name}; "
                f"using the model's stored precision instead of requested {requested}."
            )

        provider = self.inference_session.get_providers()[0]
        shape_text = "dynamic" if self.model_width is None else f"{self.model_width}x{self.model_height}"
        log(
            f"Loaded ONNX model with {provider}: input {shape_text} {self.layout} "
            f"{np.dtype(self.input_dtype).name}, scale {self.scale}x"
        )

    def _create_session(self, options):
        available = ort.get_available_providers()
        requested_cpu = str(self.device).lower() == "cpu"
        candidates = []
        if not requested_cpu and "CUDAExecutionProvider" in available:
            candidates.append(
                [("CUDAExecutionProvider", {"device_id": self.gpu_id, "use_tf32": 0}), "CPUExecutionProvider"]
            )
        if not requested_cpu and "DmlExecutionProvider" in available:
            candidates.append(
                [("DmlExecutionProvider", {"device_id": self.gpu_id}), "CPUExecutionProvider"]
            )
        candidates.append(["CPUExecutionProvider"])

        errors = []
        for providers in candidates:
            try:
                session = ort.InferenceSession(self.modelPath, options, providers=providers)
                if session.get_providers():
                    return session
            except Exception as exc:
                errors.append(f"{providers[0]}: {exc}")
        raise RuntimeError("Unable to create ONNX Runtime session: " + " | ".join(errors))

    def _prepare_input(self, image: np.ndarray) -> np.ndarray:
        # 先用视图排列通道，按原精度除以 65535，直接写进 ONNX 要求的连续缓冲区。
        value = image if image.dtype == np.uint16 else to_uint16(image)
        if self.layout == "NCHW":
            value = value.transpose(2, 0, 1)
        result = np.empty((1, *value.shape), self.input_dtype)
        np.divide(value, 65535., out=result[0], dtype=np.float32)
        return result

    def _normalise_output(self, output: np.ndarray) -> np.ndarray:
        value = output[0]
        if value.ndim != 3:
            raise ValueError(f"ONNX SR output must be a 4D image tensor, got {output.shape}")
        if value.shape[0] in (1, 3, 4):
            value = np.transpose(value, (1, 2, 0))
        if value.shape[2] > 3:
            value = value[:, :, :3]
        if not np.issubdtype(value.dtype, np.floating):
            raise ValueError("ONNX output must use floating point to retain at least 10 bits")
        return to_uint16(value)

    def _run(self, image: np.ndarray) -> np.ndarray:
        output = self.inference_session.run(None, {self.input_name: self._prepare_input(image)})[0]
        return self._normalise_output(output)

    def _axis_padding(self, length, window):
        if window:
            return window - length
        size = max(length, self.minimum_size)
        return size + (-size % self.input_multiple) - length

    def _run_padded(self, image: np.ndarray) -> np.ndarray:
        height, width = image.shape[:2]
        # 固定窗两侧均摊补边。动态轴只在右下补到模型要求的最小尺寸和倍数。
        pad_h = self._axis_padding(height, self.model_height)
        pad_w = self._axis_padding(width, self.model_width)
        if not (pad_h or pad_w):
            return self._run(image)
        top = pad_h // 2 if self.model_height else 0
        left = pad_w // 2 if self.model_width else 0
        mode = "reflect" if height > 1 and width > 1 else "edge"
        tile = np.pad(image, ((top, pad_h - top), (left, pad_w - left), (0, 0)), mode=mode)
        s = self.scale
        return self._run(tile)[top*s:(top+height)*s, left*s:(left+width)*s]

    def _run_tiled(self, image: np.ndarray) -> np.ndarray:
        height, width = image.shape[:2]
        rows = tile_axis(height, self.tilesize, self.tile_pad, self.input_multiple,
                         window=self.model_height, minimum=self.minimum_size)
        columns = tile_axis(width, self.tilesize, self.tile_pad, self.input_multiple,
                            window=self.model_width, minimum=self.minimum_size)
        if len(rows) == len(columns) == 1:
            return self._run_padded(image)

        def infer(x, y, x0, y0, x1, y1):
            return self._run_padded(image[y0:y1, x0:x1]).transpose(2, 0, 1)

        result = np.empty((height * self.scale, width * self.scale, 3), dtype=np.uint16)
        stitch(result.transpose(2, 0, 1), rows, columns, self.scale, infer)
        return result

    def hotUnload(self):
        self.paused = True

    def hotReload(self):
        self.paused = False

    def __call__(self, frame) -> bytes:
        while self.paused:
            time.sleep(0.1)
        if hasattr(frame, "get_frame_np"):
            image = frame.get_frame_np()
        elif isinstance(frame, (bytes, bytearray, memoryview)):
            image = np.frombuffer(frame, dtype=np.uint16).reshape(self.height, self.width, 3)
        else:
            image = np.asarray(frame)

        output = self._run_tiled(image)
        if hasattr(frame, "get_frame_np"):
            return Frame("onnx", output.shape[1], output.shape[0], frame.device,
                         frame.gpu_id, frame.hdr_mode, frame.dtype).set_frame_np(output)
        return output.tobytes()
