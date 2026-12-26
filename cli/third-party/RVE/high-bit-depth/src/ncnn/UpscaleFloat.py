"""通过浮点 NCNN Mat 处理高位深 RGB，避开原生包装器的 8bit 像素接口。"""
import atexit
import gc
from functools import cache
from pathlib import Path
import numpy as np
from ..utils.PixelFormat import to_uint16


def tiled_rgb(run_block, image: np.ndarray, scale: int, tile: int, pad: int) -> np.ndarray:
    height, width = image.shape[:2]
    # NCNN 的输入窗口包含镜像边缘，写回时只分配实际画幅，避免放大后再复制整张图。
    mode = "reflect" if height > 1 and width > 1 else "edge"
    padded = np.pad(image, ((pad, pad + (-height % tile)), (pad, pad + (-width % tile)), (0, 0)), mode=mode)
    output = np.empty((height * scale, width * scale, 3), dtype=np.uint16)
    window = tile + 2 * pad
    for y in range(0, height, tile):
        for x in range(0, width, tile):
            block = run_block(padded[y:y + window, x:x + window])
            # Waifu2x 等网络的无填充卷积会缩小有效范围，按实际输出居中截取。
            top = pad * scale - max(0, (window * scale - block.shape[0]) // 2)
            left = pad * scale - max(0, (window * scale - block.shape[1]) // 2)
            target = output[y*scale:(y+tile)*scale, x*scale:(x+tile)*scale]
            h, w = target.shape[:2]
            target[:] = block[top:top+h, left:left+w]
    return output


@cache
def load_ncnn():
    import ncnn

    # 等渲染线程结束、释放模型后再销毁 Vulkan，避免 Windows 卸载驱动时访问已释放的设备。
    @atexit.register
    def release_vulkan():
        gc.collect()
        ncnn.destroy_gpu_instance()

    return ncnn


class NCNNImageUpscaler:
    def __init__(self, model_base: Path, scale: int, gpu_id: int | None = None, tile: int = 256, pad: int = 10):
        ncnn = load_ncnn()
        if gpu_id is None:
            gpu_id = ncnn.get_default_gpu_index()
        self.ncnn = ncnn
        self.scale = scale
        self.tile = tile or 256
        self.pad = pad
        self.net = ncnn.Net()
        self.net.opt.use_vulkan_compute = True
        self.net.opt.use_fp16_packed = False
        self.net.opt.use_fp16_storage = False
        self.net.opt.use_fp16_arithmetic = False
        self.net.set_vulkan_device(gpu_id)
        # 模型基名本身可含小数点，例如 anime.v2.1。
        for extension, loader in ((".param", self.net.load_param), (".bin", self.net.load_model)):
            path = str(model_base) + extension
            result = loader(path)
            if result != 0:
                raise RuntimeError(f"NCNN 加载 {path} 失败，错误码 {result}")
        inputs, outputs = self.net.input_names(), self.net.output_names()
        if len(inputs) != 1 or len(outputs) != 1:
            raise ValueError(f"NCNN 超分要求单输入和单输出，实际为 {inputs} → {outputs}")
        self.input_name, self.output_name = inputs[0], outputs[0]
        print(f"Using GPU: {ncnn.get_gpu_device(gpu_id).info().device_name()}; NCNN blobs {self.input_name} -> {self.output_name}", flush=True)

    def _run(self, rgb: np.ndarray) -> np.ndarray:
        height, width = rgb.shape[:2]
        # 分块已经是 RGB48。按通道一次写入连续的浮点数组，Mat 借用它直到提取完毕。
        planar = np.empty((3, height, width), dtype=np.float32)
        np.divide(rgb.transpose(2, 0, 1), 65535., out=planar, dtype=np.float32)
        mat = self.ncnn.Mat(planar)
        extractor = self.net.create_extractor()
        input_result = extractor.input(self.input_name, mat)
        if input_result != 0:
            raise RuntimeError(f"NCNN 输入节点 {self.input_name} 返回错误码 {input_result}")
        result, output = extractor.extract(self.output_name)
        if result != 0:
            raise RuntimeError(f"NCNN 输出节点 {self.output_name} 返回错误码 {result}")
        value = np.asarray(output)
        if value.ndim != 3:
            raise RuntimeError(f"NCNN 输出形状异常：{value.shape}")
        return to_uint16(value.transpose(1, 2, 0))

    def __call__(self, rgb: np.ndarray) -> np.ndarray:
        return tiled_rgb(self._run, to_uint16(rgb), self.scale, tile=self.tile, pad=self.pad)

