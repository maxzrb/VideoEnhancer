from importlib import import_module, util
from time import sleep

import hashlib
import os
import pathlib
import sys
from ..utils.Util import suppress_stdout_stderr
from ..utils.Frame import Frame
from ..utils.PixelFormat import to_uint16, to_uint8_compat

import numpy as np


def _load_rife_binding():
    # 包入口会为未用到的张量接口加载 PyTorch。SWIG 同时支持直接从包目录导入原生绑定。
    spec = util.find_spec("rife_ncnn_vulkan_python")
    if spec is None or not spec.submodule_search_locations:
        raise ImportError("未找到 rife_ncnn_vulkan_python")
    sys.path.insert(0, spec.submodule_search_locations[0])
    try:
        return import_module("rife_ncnn_vulkan_wrapper")
    finally:
        sys.path.pop(0)


# 以已验证的计算图来选择补边倍数。目录可重命名，不对同名的第三方模型套用不同的节点约定。
_CPU_GRAPH_SHA256 = "0136bc753bb4d358cdba0e14f9855061fdc0c21708a6b3fbc07ef225cec6084c"
_RIFE_V4_PADDING = {
    "6ba231fb00e4ae82b120f938d9b2df91db32fbf322bd110f29450efaf61848d6": 64,  # 4.25
    "79f16c28903f93f8308f0c4c947f8c7e0c17d99a57b85473e5f298dd578d137b": 64,  # 4.26
    "5b26d92a5d67f95f8d95dc2d3360c30ec4576128dc7505a5475127a022234e86": 64,  # 4.26-heavy
    "724569596bcd1e7b9fa50455c604777ebed99746d2ef40aa86e31b5725f1053c": 32,  # 4.6
    _CPU_GRAPH_SHA256: 32,  # 4.7
}


def _flow_graph(source: str) -> str:
    """把位移场转成 GridSample 的归一化坐标，保留原有网络节点和权重顺序。"""
    lines = source.splitlines()
    layers, blobs = map(int, lines[1].split())
    warps = sum(line.split()[:1] == ["rife.Warp"] for line in lines[2:])
    if not warps:
        raise ValueError("未找到 RIFE 位移采样节点")
    result = [lines[0], f"{layers + 4 + 2 * warps} {blobs + 2 + 4 * warps}"]
    for name in ("ve_step", "ve_grid"):
        outputs = " ".join(f"{name}_{i}" for i in range(warps))
        result.extend((f"Input {name} 0 1 {name}", f"Split {name}_split 1 {warps} {name} {outputs}"))
    i = 0
    for line in lines[2:]:
        fields = line.split()
        if fields[:1] != ["rife.Warp"]:
            result.append(line)
            continue
        _, name, _, _, image, flow, out = fields[:7]
        # 位移量以像素计。采样方式与 rife.Warp 一致，双线性插值、边缘复制、对齐角点。
        result.extend((
            f"BinaryOp ve_mul_{i} 2 1 {flow} ve_step_{i} ve_shift_{i} 0=2",
            f"BinaryOp ve_add_{i} 2 1 ve_shift_{i} ve_grid_{i} ve_coord_{i} 0=0",
            f"GridSample {name} 2 1 {image} ve_coord_{i} {out} 0=1 1=2 2=1 3=1",
        ))
        i += 1
    return "\n".join(result) + "\n"


class _RifeFloat:
    """沿用原版 RIFE v4 的权重，在同一套 NCNN 运行库内传递浮点平面。"""

    def __init__(self, graph, weights, padding, gpuid, threads, width, height):
        from .UpscaleFloat import load_ncnn

        self.ncnn = load_ncnn()
        self.net = net = self.ncnn.Net()
        net.opt.num_threads = threads
        net.opt.use_vulkan_compute = gpuid >= 0
        net.opt.use_fp16_storage = net.opt.use_fp16_arithmetic = net.opt.use_fp16_packed = False
        if gpuid >= 0:
            net.set_vulkan_device(gpuid)
        status = net.load_param_mem(_flow_graph(graph))
        if status != 0:
            raise RuntimeError(f"NCNN RIFE 加载计算图失败，错误码 {status}")
        status = net.load_model(str(weights))
        if status != 0:
            raise RuntimeError(f"NCNN RIFE 加载 {weights} 失败，错误码 {status}")

        self.width, self.height = width, height
        w = (width + padding - 1) // padding * padding
        h = (height + padding - 1) // padding * padding
        # 一维数组按通道广播。当前 Vulkan 对 2×1×1 的广播在非方形画面上错用了位移系数。
        self.step = np.array([2 / (w - 1), 2 / (h - 1)], np.float32)
        self.grid = np.empty((2, h, w), np.float32)
        self.grid[0] = np.linspace(-1, 1, w, dtype=np.float32)
        self.grid[1] = np.linspace(-1, 1, h, dtype=np.float32)[:, None]
        self.time = np.empty((1, h, w), np.float32)

    def wrap(self, rgb48):
        # Windows 版 RIFE 的原始像素入口在内部交换红蓝通道。保留训练时的顺序。
        planar = np.zeros((3, *self.time.shape[1:]), np.float32)
        np.divide(rgb48[:, :, ::-1].transpose(2, 0, 1), 65535, dtype=np.float32,
                  out=planar[:, :self.height, :self.width])
        return planar

    def interpolate(self, first, second, timestep):
        ex = self.net.create_extractor()
        self.time.fill(timestep)
        for key, value in (("ve_grid", self.grid), ("ve_step", self.step),
                           ("in0", first), ("in1", second), ("in2", self.time)):
            status = ex.input(key, self.ncnn.Mat(value))
            if status != 0:
                raise RuntimeError(f"NCNN RIFE 输入 {key} 失败，错误码 {status}")
        status, data = ex.extract("out0")
        if status != 0:
            raise RuntimeError(f"NCNN RIFE 补帧失败，错误码 {status}")
        result = np.asarray(data)
        if result.shape != (3, *self.time.shape[1:]):
            raise RuntimeError(f"NCNN RIFE 输出尺寸异常：{result.shape}")
        return to_uint16(result[::-1, :self.height, :self.width].transpose(1, 2, 0))


class _LegacyRife:
    """旧目录中的其他 RIFE 计算图沿用原生 RGB24 接口。"""

    def __init__(self, model_dir, gpuid, threads, width, height):
        self.wrapped = wrapped = _load_rife_binding()
        self.width, self.height = width, height
        self.output_bytes = bytearray(width * height * 3)
        self.raw_out_image = wrapped.Image(self.output_bytes, width, height, 3)
        model = model_dir.name.lower()
        rife_v2 = "rife-v2" in model or "rife-v3" in model
        rife_v4 = any(name in model for name in ("rife-v4", "rife4", "rife-4"))
        padding = 64 if "rife-v4.25" in model or "rife-v4.26" in model else 32
        self._rife_object = wrapped.RifeWrapped(
            gpuid, False, False, False, threads, rife_v2, rife_v4, padding
        )

        # SWIG 的路径指针由调用方分配，load 返回后底层已读完路径。
        modeldir_str = wrapped.StringType()
        if sys.platform in ("win32", "cygwin"):
            modeldir_str.wstr = wrapped.new_wstr_p()
            try:
                wrapped.wstr_p_assign(modeldir_str.wstr, str(model_dir))
                status = self._rife_object.load(modeldir_str)
            finally:
                wrapped.delete_wstr_p(modeldir_str.wstr)
        else:
            modeldir_str.str = wrapped.new_str_p()
            try:
                wrapped.str_p_assign(modeldir_str.str, str(model_dir))
                status = self._rife_object.load(modeldir_str)
            finally:
                wrapped.delete_str_p(modeldir_str.str)
        if status != 0:
            raise RuntimeError(f"NCNN RIFE 加载 {model_dir} 失败，错误码 {status}")

    def wrap(self, rgb48):
        # SWIG 的 Image 借用输入内存，强引用保留到相邻两个原帧的所有时间点算完。
        data = bytearray(to_uint8_compat(rgb48))
        return data, self.wrapped.Image(data, self.width, self.height, 3)

    def interpolate(self, first, second, timestep):
        status = self._rife_object.process(first[1], second[1], timestep, self.raw_out_image)
        if status != 0:
            raise RuntimeError(f"NCNN RIFE 补帧失败，错误码 {status}")
        rgb24 = np.frombuffer(self.output_bytes, np.uint8).reshape(self.height, self.width, 3)
        return to_uint16(rgb24)


class InterpolateRIFENCNN:
    def __init__(
        self,
        interpolateModelPath: str,
        width: int = 1920,
        height: int = 1080,
        threads: int = 1,
        gpuid: int = 0,
        max_timestep: int = 1,
        interpolateFactor: int = 2,
        hdr_mode: bool = False,
    ):
        self.interpolateFactor = interpolateFactor
        self.interpolateModelPath = interpolateModelPath
        self.width = width
        self.height = height
        path = pathlib.Path(interpolateModelPath)
        graph = (path / "flownet.param").read_bytes()
        signature = hashlib.sha256(graph).hexdigest()
        padding = _RIFE_V4_PADDING.get(signature)
        self.paused = False
        self.backend = "ncnn"
        self.frame0 = None
        self.hdr_mode = hdr_mode
        if padding:
            # 4.7 的这份计算图在配套 Vulkan 运行库上曾导致设备丢失。
            if signature == _CPU_GRAPH_SHA256:
                gpuid = -1
            threads = max(threads, min(os.cpu_count() or 1, 8 if gpuid < 0 else 4))
            self.render = _RifeFloat(graph.decode("utf-8"), path / "flownet.bin",
                                     padding, gpuid, threads, width, height)
            device = (f"CPU，{threads} 线程" if gpuid < 0 else
                      self.render.ncnn.get_gpu_info(gpuid).device_name())
            print(f"NCNN RIFE FP32，RGB48，{device}", flush=True)
        else:
            print("NCNN RIFE 旧模型兼容模式：插帧计算使用 8bit RGB，结果扩展回 RGB48。", flush=True)
            with suppress_stdout_stderr():
                self.render = _LegacyRife(path, gpuid, threads, width, height)
        self.gpuid = gpuid
        self.threads = threads

    def hotUnload(self):
        self.paused = True

    def hotReload(self):
        self.paused = False

    def __call__(self, img1: Frame, transition=False):
        first = self.frame0
        current = self.frame0 = self.render.wrap(img1.get_frame_np())
        if first is None:
            return
        for n in range(1, self.interpolateFactor):
            if transition:
                # 切镜后直接以新画面为起点。
                yield img1
                continue
            while self.paused:
                sleep(1)
            timestep = n / self.interpolateFactor
            # 同一 Vulkan 网络并发提取会在驱动上产生错误帧。按时间戳顺序计算并独立量化。
            rgb = self.render.interpolate(first, current, timestep)
            yield Frame(self.backend, self.width, self.height, img1.device,
                        gpu_id=img1.gpu_id, hdr_mode=self.hdr_mode, dtype=img1.dtype).set_frame_np(rgb)
