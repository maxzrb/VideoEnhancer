import os
import math
import base64
import hashlib
import re

import gc
from .TorchUtils import TorchUtils
from .UpscaleModelWrapper import UpscaleModelWrapper
import torch
import torch.nn.functional as F
from time import sleep

from ..utils.Util import log
from ..utils.Frame import Frame
from ..utils.TiledInference import stitch, tile_axis

_FP32_ONLY_FOR_FP16 = {
    "pytorch": re.compile(r"SwinIR|GRL|DAT2|AniToon-RPLKSRL", re.IGNORECASE),
    "tensorrt": re.compile(r"GRL|DAT2|AniToon-RPLKSRL", re.IGNORECASE),
}


def _resolve_upscale_precision(model_path, backend, precision):
    """对已知会在 FP16 产生 NaN 的模型回退 FP32。"""
    pattern = _FP32_ONLY_FOR_FP16.get(backend)
    if precision == "float16" and pattern and pattern.search(os.path.basename(model_path or "")):
        log(f"{os.path.basename(model_path)} 的 FP16 数值不稳定，自动改用 FP32")
        return "float32"
    return precision


def configure_ditn_attention(model, checkpoint):
    """按训练框架恢复 AniScale2 的注意力缩放，不改变原权重或其他 DITN 模型。"""
    if type(model).__name__ != "DITN_Real":
        return
    with open(checkpoint, "rb") as source:
        digest = hashlib.file_digest(source, "sha256").hexdigest()
    if digest != "783d332ee5049c5a60fedd6f20573838751cca9d3476b9de55a061a7358b145a":
        return
    # neoSR 训练时实际走 scaled_dot_product_attention，缩放为 1/sqrt(H*W)。
    # Spandrel 读取的是训练时未参与计算的 temperature，原值 1 会让颜色失真。
    with torch.no_grad():
        for module in model.modules():
            if type(module).__name__ == "ISA":
                module.temperature.fill_(1.0 / model.patch_size)


class _PrebuiltTensorRTEngine:
    """Adapter for a prebuilt Torch-TensorRT TorchScript ``.engine`` file."""

    def __init__(self, path, device, precision):
        if device.type != "cuda":
            raise ValueError("A prebuilt TensorRT engine can only run on a CUDA device.")

        # Importing torch_tensorrt registers the custom TensorRT operators used
        # by the serialized TorchScript module before torch.jit.load sees them.
        try:
            import torch_tensorrt  # noqa: F401
        except ImportError as exc:
            raise RuntimeError(
                "Loading a prebuilt .engine model requires torch_tensorrt."
            ) from exc

        try:
            self.__model = torch.jit.load(path, map_location=device).eval()
        except Exception as exc:
            raise RuntimeError(
                f"Failed to load TensorRT engine '{path}'. The backend expects a "
                "Torch-TensorRT TorchScript .engine file. "
                "该 engine 可能来自不同 GPU/架构，需要在当前 GPU 上重新编译。"
            ) from exc

        self.__device = device
        metadata = self.__inspect_engine()
        self.__input_min_shape = metadata["input_min_shape"]
        self.__input_opt_shape = metadata["input_opt_shape"]
        self.__input_max_shape = metadata["input_max_shape"]
        self.__precision = metadata["input_dtype"]

        if self.__precision == torch.float16 and _resolve_upscale_precision(
            path, "tensorrt", "float16"
        ) == "float32":
            raise ValueError(
                "已知该模型的 FP16 TensorRT Engine 会输出 NaN，请删除该 Engine 并以 FP32 重新构建"
            )

        if precision in (torch.float16, torch.float32) and precision != self.__precision:
            log(
                f"TensorRT engine input precision is {self.__precision}; "
                f"overriding requested precision {precision}."
            )

        input_shape = self.__input_opt_shape
        output_shape = metadata["output_shape"]
        scale_h = output_shape[-2] / input_shape[-2]
        scale_w = output_shape[-1] / input_shape[-1]
        if scale_h == scale_w and scale_h.is_integer():
            self.__scale = int(scale_h)
        else:
            name = os.path.basename(path).lower()
            match = re.search(r"(?:^|[-_])x([1-8])(?:[-_.]|$)", name)
            if not match:
                raise ValueError(
                    "Could not determine the upscale factor from TensorRT engine I/O shapes "
                    f"{input_shape} -> {output_shape}."
                )
            self.__scale = int(match.group(1))

        if input_shape[0] != 1 or input_shape[1] != 3:
            raise ValueError(
                "Only single-image, three-channel NCHW TensorRT upscale engines are supported; "
                f"engine input is {input_shape}."
            )

        log(
            f"Loaded prebuilt TensorRT engine: input profile "
            f"{self.__input_min_shape} / {self.__input_opt_shape} / "
            f"{self.__input_max_shape}, precision {self.__precision}, scale {self.__scale}x"
        )

    def __inspect_engine(self):
        """Read TensorRT I/O metadata embedded in the TorchScript module."""
        try:
            import tensorrt as trt

            runtime_module = next(
                module
                for _, module in self.__model.named_modules()
                if hasattr(module, "engine")
            )
            engine_state = runtime_module.engine.__getstate__()[0]
            serialized_engine = engine_state[3]
            if isinstance(serialized_engine, str):
                serialized_engine = base64.b64decode(serialized_engine)

            logger = trt.Logger(trt.Logger.ERROR)
            runtime = trt.Runtime(logger)
            engine = runtime.deserialize_cuda_engine(serialized_engine)
            if engine is None:
                raise RuntimeError("TensorRT rejected the serialized engine data.")

            input_names = []
            output_names = []
            for index in range(engine.num_io_tensors):
                name = engine.get_tensor_name(index)
                if engine.get_tensor_mode(name) == trt.TensorIOMode.INPUT:
                    input_names.append(name)
                else:
                    output_names.append(name)
            if len(input_names) != 1 or len(output_names) != 1:
                raise ValueError(
                    "TensorRT upscale engines must have exactly one input and one output; "
                    f"found {len(input_names)} input(s) and {len(output_names)} output(s)."
                )

            input_name = input_names[0]
            output_name = output_names[0]
            input_shape = tuple(engine.get_tensor_shape(input_name))
            if any(dimension < 0 for dimension in input_shape):
                minimum, optimum, maximum = engine.get_tensor_profile_shape(input_name, 0)
                input_min_shape = tuple(minimum)
                input_opt_shape = tuple(optimum)
                input_max_shape = tuple(maximum)
            else:
                input_min_shape = input_opt_shape = input_max_shape = input_shape

            # CLI 编译的静态引擎可以直接读输出尺寸，无需再为探测分配一份执行上下文。
            output_shape = tuple(engine.get_tensor_shape(output_name))
            if any(dimension < 0 for dimension in output_shape):
                context = engine.create_execution_context()
                if context is None or not context.set_input_shape(input_name, input_opt_shape):
                    raise RuntimeError(f"TensorRT 无法使用输入尺寸 {input_opt_shape}")
                output_shape = tuple(context.get_tensor_shape(output_name))
            if any(dimension < 1 for dimension in output_shape):
                raise RuntimeError(
                    f"TensorRT returned an invalid output shape {output_shape}."
                )

            dtype_map = {
                trt.DataType.HALF: torch.float16,
                trt.DataType.FLOAT: torch.float32,
            }
            input_trt_dtype = engine.get_tensor_dtype(input_name)
            if input_trt_dtype not in dtype_map:
                raise ValueError(
                    f"Unsupported TensorRT engine input precision: {input_trt_dtype}."
                )

            return {
                "input_min_shape": input_min_shape,
                "input_opt_shape": input_opt_shape,
                "input_max_shape": input_max_shape,
                "input_dtype": dtype_map[input_trt_dtype],
                "output_shape": output_shape,
            }
        except (ValueError, RuntimeError):
            raise
        except Exception as exc:
            raise RuntimeError(
                "Failed to inspect the TensorRT engine metadata. The .engine file may be "
                "incompatible with the installed TensorRT/Torch-TensorRT runtime. "
                "该 engine 需要在当前 GPU 上重新编译。"
            ) from exc

    def get_scale(self):
        return self.__scale

    def get_input_profile(self):
        return (
            self.__input_min_shape,
            self.__input_opt_shape,
            self.__input_max_shape,
        )

    def get_input_dtype(self):
        return self.__precision

    def supports_shape(self, width, height):
        shape = (1, 3, height, width)
        return all(
            minimum <= actual <= maximum
            for actual, minimum, maximum in zip(
                shape, self.__input_min_shape, self.__input_max_shape
            )
        )

    def select_input_shape(self, width, height):
        """Choose a valid engine shape for padding or tiled inference."""
        selected = []
        requested = (1, 3, height, width)
        for actual, minimum, maximum in zip(
            requested, self.__input_min_shape, self.__input_max_shape
        ):
            selected.append(max(minimum, min(actual, maximum)))
        return tuple(selected)

    def get_model(self):
        return self.__model

    def __call__(self, image):
        height, width = image.shape[-2:]
        if not self.supports_shape(width, height):
            raise ValueError(
                f"Input tensor shape {tuple(image.shape)} is outside the TensorRT engine "
                f"profile {self.__input_min_shape} .. {self.__input_max_shape}."
            )
        image = image.to(
            device=self.__device,
            dtype=self.__precision,
            non_blocking=True,
        ).contiguous()
        return self.__model(image)


class UpscalePytorch:
    """处理单帧或按位置维护时序状态，支持 PyTorch 权重和 TensorRT 引擎。"""

    @torch.inference_mode()
    def __init__(
        self,
        modelPath: str,
        device="default",
        tile_pad: int = 10,
        precision: str = "auto",
        width: int = 1920,
        height: int = 1080,
        tilesize: int = 0,
        backend: str = "pytorch",
        gpu_id: int = 0,
        hdr_mode: bool = False,
        override_upscale_scale: int | None = None,
        # trt options
        trt_workspace_size: int = 0,
        trt_optimization_level: int = 3,
        trt_max_aux_streams: int | None = None,
        trt_debug: bool = False,
        trt_static_shape: bool = False,

    ):
        self.torchUtils = TorchUtils(width=width, height=height,hdr_mode=hdr_mode,device_type=device)  
        device = self.torchUtils.handle_device(device, gpu_id=gpu_id)
        self.backend = backend
        precision = _resolve_upscale_precision(modelPath, backend, precision)
        self.dtype = self.torchUtils.handle_precision(precision)
        self.tile_pad = tile_pad
        self.device = device
        self.videoWidth = width
        self.videoHeight = height
        self.tilesize = tilesize
        # CLI 的本地能力清单为已知模型声明真实的输入尺寸倍数。
        self.input_multiple = max(1, int(os.environ.get("VIDEOENHANCER_UPSCALE_INPUT_MULTIPLE", "1")))
        self.tile = [self.tilesize, self.tilesize]
        self.use_tiling = self.tilesize > 0
        self.modelPath = modelPath
      
        self.trt_workspace_size = trt_workspace_size
        self.trt_optimization_level = trt_optimization_level
        self.trt_aux_streams = trt_max_aux_streams
        self.trt_debug = trt_debug
        
        self.hdr_mode = hdr_mode         

        self.trt_static_shape = trt_static_shape

        # streams
        self.stream = self.torchUtils.init_stream(gpu_id=gpu_id)
        self.f2tstream = self.torchUtils.init_stream(gpu_id=gpu_id)
        self.prepareStream = self.torchUtils.init_stream(gpu_id=gpu_id)
        self._load()

    @torch.inference_mode()
    def _load(self):
        self.uses_temporal_window = False
        self._anime_states = {}
        with self.torchUtils.run_stream(self.prepareStream):
            if self.backend == "tensorrt" and os.path.splitext(self.modelPath)[1].lower() == ".engine":
                self._load_prebuilt_engine()
            else:
                self._load_weights()
        self.torchUtils.clear_cache()
        self.torchUtils.sync_all_streams()

    def _load_prebuilt_engine(self):
        self.upscale_model_wrapper = _PrebuiltTensorRTEngine(self.modelPath, self.device, self.dtype)
        self.scale = self.upscale_model_wrapper.get_scale()
        self.dtype = self.upscale_model_wrapper.get_input_dtype()

        if self.tilesize == 0 and self.upscale_model_wrapper.supports_shape(
            self.videoWidth, self.videoHeight
        ):
            self.pad_w = self.videoWidth
            self.pad_h = self.videoHeight
            self.use_tiling = False
        else:
            selected_shape = self.upscale_model_wrapper.select_input_shape(
                self.videoWidth if self.tilesize == 0 else self.tilesize + 2 * self.tile_pad,
                self.videoHeight if self.tilesize == 0 else self.tilesize + 2 * self.tile_pad,
            )
            self.pad_h, self.pad_w = selected_shape[-2:]
            # 固定引擎的有效范围由 tile_axis 统一计算。整幅能放入窗口时无需为留边再切一块。
            self.use_tiling = True
            log(f"Using TensorRT tiled inference with engine input {self.pad_w}x{self.pad_h}.")

    def _load_weights(self):
        self.upscale_model_wrapper = UpscaleModelWrapper(
            model_path=self.modelPath,
            device=self.device,
            precision=self.dtype
        )
        self.scale = self.upscale_model_wrapper.get_scale()

        configure_ditn_attention(self.upscale_model_wrapper.get_model(), self.modelPath)
        self.uses_temporal_window = type(self.upscale_model_wrapper.inference_helper).__name__ == "AnimeSRInferenceHelper"
        modulo = {1: 4, 2: 2}.get(self.scale, 1)
        self.tile_multiple = math.lcm(modulo, self.input_multiple)
        if self.backend == "tensorrt":
            self._compile_source_engine()

    def _compile_source_engine(self):
        """直接运行 RVE 源权重时才编译。插件的普通任务由 CLI 先构建，再走预编译入口。"""
        from .TensorRTHandler import TorchTensorRTHandler

        def aligned(side):
            return math.ceil(side / self.tile_multiple) * self.tile_multiple

        def extent(side):
            if self.tilesize:
                return aligned(min(self.tilesize + 2 * self.tile_pad, side))
            return math.ceil(side / self.input_multiple) * self.input_multiple

        self.pad_w, self.pad_h = extent(self.videoWidth), extent(self.videoHeight)
        directory = os.environ.get("VIDEOENHANCER_WORK_DIR") or os.path.dirname(self.modelPath)
        handler = TorchTensorRTHandler(
            model_parent_path=directory,
            trt_optimization_level=self.trt_optimization_level,
            trt_workspace_size=self.trt_workspace_size,
            max_aux_streams=self.trt_aux_streams,
            debug=self.trt_debug,
        )
        precision = "fp16" if self.dtype == torch.float16 else "fp32"
        name = (f"{os.path.basename(self.modelPath)}_{precision}_{torch.cuda.get_device_name(self.device)}"
                f"_trt-{handler.tensorrt_version}_torch_tensorrt-{handler.torch_tensorrt_version}"
                f"_opt-{self.trt_optimization_level}")
        if self.trt_workspace_size > 0:
            name += f"_workspace-{self.trt_workspace_size}"
        example = (self.upscale_model_wrapper.get_dummy_input(self.pad_w, self.pad_h),)

        def build(key, shapes=None):
            if not handler.check_engine_exists(key):
                engine = handler.build_engine(self.upscale_model_wrapper.get_model(), self.dtype, self.device,
                                              example_inputs=example, trt_engine_name=key, dynamic_shapes=shapes)
                handler.save_engine(engine, key, example_inputs=example)
            return key

        size = (self.videoWidth, self.videoHeight)
        key = None
        if not self.trt_static_shape and min(size) >= 128 and max(size) <= 1920:
            low, high = aligned(128), aligned(1920)
            dynamic = f"{name}_min-{low}x{low}_opt-{high}x{aligned(1080)}_max-{high}x{high}.engine"
            multiple = self.tile_multiple
            try:
                dims = {i: torch.export.Dim(axis, min=low // multiple, max=high // multiple) * multiple
                        for i, axis in ((2, "height"), (3, "width"))}
                key = build(dynamic, {"x": dims})
            except Exception as error:
                log(f"动态 TensorRT 构建失败，转为固定尺寸：{error}")
        if key is None:
            key = build(f"{name}_{self.pad_w}x{self.pad_h}.engine")
        self.upscale_model_wrapper.load_model(handler.load_engine(trt_engine_name=key))

    @torch.inference_mode()
    def hotUnload(self):
        self.upscale_model_wrapper = None
        self._anime_states.clear()
        gc.collect()
        self.torchUtils.clear_cache()

    @torch.inference_mode()
    def hotReload(self):
        self._load()
    
    @torch.inference_mode()
    def __call__(self, image: Frame, *, previous=None, following=None) -> Frame:
        dtype = image.dtype
        gpu_id = image.gpu_id
        device = image.device
        with self.torchUtils.run_stream(self.f2tstream):  # type: ignore
            image_tensor = image.get_frame_tensor()
            if self.uses_temporal_window:
                # 普通图片独立推理，视频由入口补齐首尾邻帧，中心帧始终是本次输出。
                if previous is None:
                    previous = following = image
                if previous is image:
                    self._anime_states.clear()
                before = image_tensor if previous is image else previous.get_frame_tensor()
                after = image_tensor if following is image else following.get_frame_tensor()
                image_tensor = torch.cat((before, image_tensor, after), dim=1)
                del before, after
        del image
        self.torchUtils.sync_stream(self.f2tstream)

        with self.torchUtils.run_stream(self.stream):
            while self.upscale_model_wrapper is None:
                sleep(1)
            if not self.use_tiling:
                original_h, original_w = image_tensor.shape[-2:]
                pad_h = (-original_h) % self.input_multiple
                pad_w = (-original_w) % self.input_multiple
                if pad_h or pad_w:
                    image_tensor = F.pad(image_tensor, (0, pad_w, 0, pad_h), "replicate")
                output = self._infer(image_tensor, (0, 0))
                output = output[:, :, : original_h * self.scale, : original_w * self.scale]
            else:
                output = self.renderTiledImage(image_tensor)
            
            height, width = output.shape[-2:]
            retFrame = Frame(self.backend, width, height, device=device, gpu_id=gpu_id, hdr_mode=self.hdr_mode, dtype=dtype)
            
            retFrame.set_frame_tensor(output, producer_stream=self.stream)
        return retFrame
 
    def _infer(self, tensor, tile):
        if not self.uses_temporal_window:
            return self.upscale_model_wrapper(tensor)

        # 递归状态只沿时间轴传递，邻接分块不能接收彼此的上一帧。
        if tile in self._anime_states:
            previous, state = self._anime_states[tile]
        else:
            h, w = tensor.shape[-2:]
            previous = tensor.new_zeros(1, 3, h * self.scale, w * self.scale)
            state = tensor.new_zeros(1, 64, h, w)
        output, state = self.upscale_model_wrapper.get_model()(tensor, previous, state)
        self._anime_states[tile] = output, state
        return output

    def getScale(self):
        return self.upscale_model_wrapper.get_scale()

    @torch.inference_mode()
    def renderTiledImage(self, img: torch.Tensor) -> torch.Tensor:
        batch, _, height, width = img.shape
        scale = self.scale
        fixed = self.backend == "tensorrt"
        multiple = 1 if fixed else self.tile_multiple
        rows = tile_axis(height, self.tile[1], self.tile_pad, multiple, window=self.pad_h if fixed else None)
        columns = tile_axis(width, self.tile[0], self.tile_pad, multiple, window=self.pad_w if fixed else None)

        def infer(x, y, x0, y0, x1, y1):
            tile = img[:, :, y0:y1, x0:x1].to(device=self.device, dtype=self.dtype)
            h, w = tile.shape[-2:]
            # 只有固定引擎要求完整窗口。动态网络尾块只补足对齐，避免重复计算大块边缘像素。
            pad_h = self.pad_h - h if fixed else -h % multiple
            pad_w = self.pad_w - w if fixed else -w % multiple
            if pad_h or pad_w:
                tile = F.pad(tile, (0, pad_w, 0, pad_h), "replicate")
            return self._infer(tile, (x, y)).to(dtype=self.dtype)

        if len(rows) == len(columns) == 1:
            return infer(0, 0, 0, 0, width, height)[:, :, :height * scale, :width * scale]
        output = img.new_empty((batch, 3, height * scale, width * scale), device=self.device, dtype=self.dtype)
        return stitch(output, rows, columns, scale, infer)
