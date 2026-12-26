"""验证 RGB48 协议、编码选项和中文图片；使用项目内的隔离后端运行。"""

import importlib.util
import os
from pathlib import Path
import sys
import tempfile
import unittest

BACKEND = os.environ.get("VIDEOENHANCER_TEST_RVE_BACKEND")
FFMPEG = os.environ.get("VIDEOENHANCER_TEST_FFMPEG")
if BACKEND:
    sys.path.insert(0, BACKEND)


@unittest.skipUnless(BACKEND and FFMPEG, "需要隔离后端和 FFmpeg 路径")
class HighBitDepthRegressions(unittest.TestCase):
    def test_encoder_options_keep_quoted_windows_arguments(self):
        from src.temporal_video import split_encoder_args

        args = split_encoder_args(
            ' -metadata "title=动漫 混合片段" -metadata "comment=第 ""3"" 镜" '
            '-vf "eq=contrast=1.0, drawbox=w=1:h=1" -passlogfile "C:\\片 段\\路径" -an "" '
        )
        self.assertEqual(args, [
            "-metadata", "title=动漫 混合片段", "-metadata", 'comment=第 "3" 镜',
            "-vf", "eq=contrast=1.0, drawbox=w=1:h=1", "-passlogfile", r"C:\片 段\路径", "-an", "",
        ])
        self.assertEqual(split_encoder_args("-vf 'hflip, vflip'"), ["-vf", "hflip, vflip"])

    @classmethod
    def setUpClass(cls):
        import numpy as np
        from src.utils import PixelFormat
        cls.np, cls.pixel = np, PixelFormat
        spec = importlib.util.spec_from_file_location("image_backend_rgb48", Path(BACKEND) / "rve-image-backend.py")
        cls.image = importlib.util.module_from_spec(spec)
        spec.loader.exec_module(cls.image)

    @unittest.skipUnless(os.environ.get("VIDEOENHANCER_TEST_QUALITY_ROOT"), "需提供动漫样例和 GMFSS 权重")
    def test_gmfss_threefold_with_dynamic_flow(self):
        from unittest.mock import patch
        import torch
        from model_quality_audit import clip
        from src.pytorch.InterpolateTorch import InterpolateFactory
        from src.utils.Frame import Frame

        root = Path(os.environ["VIDEOENHANCER_TEST_QUALITY_ROOT"])
        frames = clip(root / "inputs", "sample3.mp4", 256, 256, 9)[::4]
        # 98mxr/GMFSS_Fortuna 0fb7ac1d 的 reuse、inference 在 CPU FP32 下计算。
        # 两对原画依次采用 0.5、1.0 光流倍率，每对取 1/3 和 2/3 时刻、中央四块 64×64 区域。
        references = {
            "Base": [[150.188, 140.937, 113.047, 136.190], [149.401, 141.918, 103.330, 131.822],
                     [150.260, 134.460, 88.060, 148.029], [148.630, 130.810, 90.278, 148.304]],
            "Union": [[148.881, 137.709, 100.999, 129.270], [152.619, 139.389, 96.364, 131.507],
                      [152.232, 133.497, 86.435, 145.663], [146.315, 130.378, 89.418, 149.460]],
            "Union-AnimeRun": [[149.548, 142.482, 98.225, 134.820], [152.498, 142.371, 94.749, 136.028],
                               [152.495, 135.903, 86.519, 146.589], [148.073, 131.997, 86.636, 149.860]],
        }

        def video_frame(image):
            tensor = torch.from_numpy(image[:, :, ::-1].copy()).permute(2, 0, 1)[None].cuda() / 255
            return Frame("pytorch", 256, 256, "cuda", 0, False, "float32").set_frame_tensor(tensor)

        directory = root / "runtime/models/Frame-Interpolation/GMFSS"
        # 保持与作者推理相同的精度；测试只检查，不替插件修改初始化结果。
        operators = (torch.backends.cuda.matmul, torch.backends.cudnn,
                     torch.backends.cudnn.conv, torch.backends.cudnn.rnn)
        for operator in operators:
            self.addCleanup(setattr, operator, "fp32_precision", operator.fp32_precision)
        for name, reference in references.items():
            with self.subTest(name=name):
                path = str(directory / f"GMFSS-Fortuna-{name}.pth")
                factory = InterpolateFactory.build_interpolation_method(path, "pytorch")
                net = factory(modelPath=path, ceilInterpolateFactor=3, width=256, height=256,
                              device="cuda", dtype="float32", dynamicScaledOpticalFlow=True)
                self.assertEqual([op.fp32_precision for op in operators], ["ieee"] * len(operators))
                flow = net.flownet["flownet"]
                with patch.object(flow, "forward", wraps=flow.forward) as calculate:
                    self.assertEqual(list(net(video_frame(frames[0]))), [])
                    actual = torch.cat([out.get_frame_tensor() for f in frames[1:] for out in net(video_frame(f))])
                    self.assertEqual(actual.shape, (4, 3, 256, 256))
                    means = actual[:, :, 96:160].reshape(4, 3, 64, 4, 64).mean((1, 2, 4)) * 255
                    self.np.testing.assert_allclose(means.cpu().numpy(), reference, atol=0.25, rtol=0)
                    cut = video_frame(frames[0])
                    self.assertEqual(list(net(cut, transition=True)), [cut, cut])
                    self.assertEqual(calculate.call_count, 2)
                    # 同一帧对切换为分块融合和主存缓存，检查边界与切镜后的输出。
                    net.tile = 32
                    net.offload = True
                    again = torch.cat([out.get_frame_tensor() for out in net(video_frame(frames[1]))])
                    self.assertLess((again - actual[:2]).abs().mean().item(), 1e-4)
                    self.assertEqual(calculate.call_count, 3)

    @unittest.skipUnless(os.environ.get("VIDEOENHANCER_TEST_QUALITY_ROOT"), "需提供动漫样例和 GIMM 权重")
    def test_gimm_f_quarter_frames(self):
        from unittest.mock import patch
        import torch
        from model_quality_audit import clip
        from src.pytorch.InterpolateTorch import InterpolateFactory
        from src.utils.Frame import Frame

        root = Path(os.environ["VIDEOENHANCER_TEST_QUALITY_ROOT"])
        frames = clip(root / "inputs", "sample3.mp4", 320, 192, 3)
        # 来自 GSeanCDAT/GIMM-VFI dbc56449 的 1/4、1/2、3/4 时刻。
        # 取画面中间 64 行的四个 80 像素宽区域，比较三通道平均码值。
        references = {
            "F": [[135.439, 130.831, 97.498, 141.545],
                  [137.709, 131.030, 98.867, 143.764],
                  [140.480, 131.397, 100.318, 145.736]],
            "F-LPIPS": [[134.910, 131.356, 97.723, 141.868],
                        [137.470, 131.519, 99.136, 143.781],
                        [140.627, 131.662, 100.315, 145.497]],
        }

        def video_frame(image):
            tensor = torch.from_numpy(image[:, :, ::-1].copy()).permute(2, 0, 1)[None].cuda() / 255
            return Frame("pytorch", 320, 192, "cuda", 0, False, "float32").set_frame_tensor(tensor)

        directory = root / "runtime/models/Frame-Interpolation/GIMM-VFI"
        for name, reference in references.items():
            with self.subTest(name=name):
                path = str(directory / f"GIMM-VFI-{name}.pth")
                factory = InterpolateFactory.build_interpolation_method(path, "pytorch")
                net = factory(modelPath=path, ceilInterpolateFactor=4, width=320, height=192,
                              device="cuda", dtype="float32")
                with patch.object(net.flownet, "cal_bidirection_flow",
                                  wraps=net.flownet.cal_bidirection_flow) as calculate:
                    self.assertEqual(list(net(video_frame(frames[0]))), [])
                    actual = torch.cat([frame.get_frame_tensor() for frame in net(video_frame(frames[2]))])
                    self.assertEqual(actual.shape, (3, 3, 192, 320))
                    regions = actual[:, :, 64:128].reshape(3, 3, 64, 4, 80).mean((1, 2, 4)) * 255
                    self.np.testing.assert_allclose(regions.cpu().numpy(), reference, atol=0.25, rtol=0)
                    cut = video_frame(frames[0])
                    self.assertEqual(list(net(cut, transition=True)), [cut] * 3)
                    self.assertEqual(calculate.call_count, 1)

    @staticmethod
    def flash_runner():
        script = Path(__file__).parents[1] / "embedded-tools" / "rve-flashvsr-backend.py"
        spec = importlib.util.spec_from_file_location("flashvsr_runner", script)
        runner = importlib.util.module_from_spec(spec)
        spec.loader.exec_module(runner)
        return runner

    @unittest.skipUnless(os.environ.get("VIDEOENHANCER_TEST_FLASH11") and
                         os.environ.get("VIDEOENHANCER_TEST_QUALITY_ROOT"), "需提供 FlashVSR 1.1 和动漫样例")
    def test_flashvsr_11_previous_clip_projection(self):
        from types import SimpleNamespace
        import torch
        from src.flashvsr.src.models.utils import Buffer_LQ4x_Proj
        from model_quality_audit import clip
        runner = self.flash_runner()
        directory = Path(os.environ["VIDEOENHANCER_TEST_FLASH11"])
        root = Path(os.environ["VIDEOENHANCER_TEST_QUALITY_ROOT"])
        frames = self.np.stack(clip(root / "inputs", "sample3.mp4", 64, 48, 9))
        video = torch.from_numpy(frames[..., ::-1].copy()).permute(3, 0, 1, 2)[None].float() / 127.5 - 1
        # OpenImagingLab/FlashVSR 0d403ee3 的 Causal_LQ4x_Proj 离线和流式输出一致。
        # 两组帧各取两个空间位置和前四个通道，同时验证再次开始推理会清空上一段的历史。
        reference = [[0.07552306, 0.01530938, 0.04503301, -0.00776707],
                     [-0.02681126, -0.07563732, -0.02775021, 0.06335244],
                     [0.05333246, 0.08896931, 0.04832955, 0.00136763],
                     [-0.07493733, -0.06313933, 0.00668383, 0.18434604]]
        with torch.device("meta"):
            layers = Buffer_LQ4x_Proj(3, 1536, 1)
        layers.load_state_dict(torch.load(directory / "LQ_proj_in.ckpt", map_location="cpu",
                                          weights_only=True), assign=True)
        model = SimpleNamespace(LQ_proj_in=layers.float())
        pipe = SimpleNamespace(denoising_model=lambda: model)
        runner.configure_projection(pipe, directory)
        with torch.inference_mode():
            for _ in range(2):
                model.LQ_proj_in.clear_cache()
                self.assertIsNone(model.LQ_proj_in.stream_forward(video[:, :, :1]))
                actual = torch.cat([model.LQ_proj_in.stream_forward(video[:, :, i:i + 4])[0]
                                    for i in (1, 5)], dim=1)
                self.assertEqual(tuple(actual.shape), (1, 24, 1536))
                self.np.testing.assert_allclose(actual[0, ::6, :4].numpy(), reference, atol=1e-5, rtol=0)

    def test_flashvsr_uses_all_frames_and_every_tile_border(self):
        from types import SimpleNamespace
        import torch
        runner = self.flash_runner()
        np = self.np

        def nearest(frames, scale, **kwargs):
            # 代替网络的整数倍最近邻输出。窗口必须已补齐到网络能完整读取的尺寸。
            self.assertGreaterEqual(len(frames), 21)
            self.assertEqual(len(frames) % 8, 5)
            self.assertEqual(frames.shape[1] * scale % 128, 0)
            self.assertEqual(frames.shape[2] * scale % 128, 0)
            return [frames.repeat_interleave(scale, 1).repeat_interleave(scale, 2)]

        for count, start, end, scale, h, w in ((1, 0, 1, 2, 7, 9), (22, 2, 22, 4, 67, 83),
                                               (23, 0, 20, 4, 35, 37), (29, 4, 25, 2, 73, 159)):
            with self.subTest(count=count, scale=scale):
                frames = np.full((count, h, w, 3), 30000, dtype=np.uint16)
                frames[:, 0, :, 0] = 65535
                frames[:, :, -1, 1] = 1234
                frames[:, :, :, 2] = np.arange(1, count + 1, dtype=np.uint16)[:, None, None] * 1000
                window = SimpleNamespace(frames=frames, emit_start=start, emit_end=end)
                args = SimpleNamespace(scale=scale, mode="tiny-long", gpu=0, precision="fp16")
                out = runner.render_window(window, SimpleNamespace(main=nearest), None, args, 64)
                expected = np.repeat(np.repeat(frames[start:end], scale, 1), scale, 2)
                np.testing.assert_array_equal(torch.round(out * 65535).numpy(), expected)

    def test_preview_progress_and_pause_without_a_consumer(self):
        from unittest.mock import patch
        from src.FFmpeg import InformationWriteOut
        writer = InformationWriteOut(None, 3, None, 1, 1, 1, 1, 5)
        with patch("src.FFmpeg.np.frombuffer", side_effect=AssertionError("无预览时不应转换帧")):
            writer.setPreviewFrame(bytes(6))
            writer.setFramesRendered(2)
            with patch.object(writer, "realTimePrint") as progress, \
                 patch("src.FFmpeg.time.sleep", side_effect=lambda _: writer.stopWriting()):
                writer.writeOutInformation()
        self.assertIsNone(writer.previewFrame)
        self.assertIn("Current Frame: 2", progress.call_args.args[0])

    def test_pause_before_first_frame_and_repeated_pauses(self):
        from unittest.mock import patch
        from src.FFmpeg import InformationWriteOut
        writer = InformationWriteOut(None, 3, None, 1, 1, 1, 1, 100)
        writer.startTime = 0
        messages = []
        # 首帧前暂停 20 秒，渲染中再暂停 30 秒，恢复后累计运行 10 秒。
        samples = iter([(0, True, 0), (20, False, 0), (25, False, 10),
                        (28, True, 14), (45, True, 14), (58, False, 14), (60, False, 20)])

        def advance():
            sample = next(samples, None)
            if sample is None:
                writer.stopWriting()
                return
            clock.return_value, signal.return_value, frames = sample
            writer.setFramesRendered(frames)

        def tick(_):
            self.assertEqual(writer.get_is_paused(), signal.return_value)
            advance()

        with patch("src.FFmpeg.time.monotonic") as clock, \
             patch.object(writer.pausedManager, "pause_manager") as signal, \
             patch.object(writer, "realTimePrint", messages.append), \
             patch("src.FFmpeg.time.sleep", tick):
            advance()
            writer.writeOutInformation()
        self.assertEqual(messages, ["FPS: 2 Current Frame: 10 ETA: 0:00:45",
                                    "FPS: 2 Current Frame: 14 ETA: 0:00:49",
                                    "FPS: 2 Current Frame: 20 ETA: 0:00:40"])

    def test_cuda_output_matches_sync_rgb48_and_flushes_last_frame(self):
        import queue
        from types import SimpleNamespace
        from unittest.mock import Mock
        import torch
        from src.utils.Frame import Frame
        if not torch.cuda.is_available():
            self.skipTest("需要 CUDA")
        path = Path(BACKEND) / 'rve-ordered-backend.py'
        spec = importlib.util.spec_from_file_location('ordered_output', path)
        module = importlib.util.module_from_spec(spec)
        spec.loader.exec_module(module)
        sink = queue.Queue()
        info = Mock()
        output = module._FrameOutput(SimpleNamespace(informationHandler=info,
                                  writeBuffer=SimpleNamespace(writeQueue=sink)))
        expected = []
        for i, (width, dtype) in enumerate(((32, torch.float32), (32, torch.float16), (64, torch.float32))):
            frame = Frame('pytorch', width, 16, 'cuda', 0, False, str(dtype).split('.')[-1])
            tensor = torch.linspace(-0.1, 1.1, 3 * width * 16, device='cuda', dtype=dtype).reshape(1, 3, 16, width)
            frame.set_frame_tensor(tensor.roll(i, -1))
            expected.append(frame._torch_utils.tensor_to_frame(frame._tensor).tobytes())
            output.submit(frame, i)
            self.assertEqual(sink.qsize(), i)
        output.flush()
        output.flush()
        self.assertEqual([sink.get_nowait() for _ in expected], expected)
        self.assertTrue(sink.empty())
        self.assertEqual([c.args[0] for c in info.setPreviewFrame.call_args_list], expected)
        self.assertEqual([c.args[0] for c in info.setFramesRendered.call_args_list], [0, 1, 2])

    def test_rgb48_pipe_distinguishes_end_truncation_and_decoder_failure(self):
        import contextlib
        import io
        from unittest.mock import patch
        from src import FFmpegBuffers as buffers

        class Pipe(io.BytesIO):
            def readinto(self, b):
                return super().readinto(b[:5])

        first = bytes(range(12))
        for tail, code, error in ((b"", 0, ""), (b"123456", 0, "6/12"), (b"", 7, "退出码 7")):
            with self.subTest(tail=tail, code=code), patch.object(buffers, "log"), \
                    patch.object(buffers, "subprocess_popen_without_terminal") as popen:
                popen.return_value.stdout = Pipe(first + tail)
                popen.return_value.wait.return_value = code
                reader = buffers.FFmpegRead("anime.mp4", 2, 1, 0, 1, 0, 0, False, backend="ncnn")
                stderr = io.StringIO()
                with contextlib.redirect_stderr(stderr):
                    reader.read_frames_into_queue()
                frame = reader.readQueue.get_nowait()
                self.assertEqual(frame.get_frame_bytes(), first)
                self.assertIsNone(reader.readQueue.get_nowait())
                if error:
                    self.assertIn("VIDEOENHANCER_FATAL:", stderr.getvalue())
                    self.assertIn(error, stderr.getvalue())
                else:
                    self.assertEqual(stderr.getvalue(), "")

    def test_rgb48_buffer_preserves_all_codes_and_clone(self):
        import warnings
        import torch
        from src.utils.Frame import Frame
        from src.pytorch.TorchUtils import TorchUtils

        table = self.np.arange(65536, dtype=self.np.uint16).repeat(3).tobytes()
        utils = TorchUtils(256, 256, "cpu")
        for payload in (table, bytearray(table)):
            with warnings.catch_warnings():
                warnings.simplefilter("error")
                tensor = utils.frame_to_tensor(payload, utils.init_stream(), torch.device("cpu"), torch.float32)
            self.assertEqual(utils.tensor_to_frame(tensor).tobytes(), table)
        frame = Frame("ncnn", 256, 256, "cpu", 0, False, "float32").set_frame_bytes(payload)
        clone = frame.clone()
        payload[0] = 255
        self.assertEqual(clone.get_frame_bytes(), table)

    def test_rgb48_read_ahead_and_command(self):
        import queue
        from unittest.mock import patch
        from src import FFmpegBuffers as buffers
        # 每帧按六字节像素计，读写两个队列各自最多缓存 128 MiB，单帧过大时只保留一帧。
        for w, h, depth in ((320, 180, 25), (1920, 1080, 10), (3840, 2160, 2), (7680, 4320, 1)):
            with self.subTest(size=(w, h)), patch.object(buffers, 'log') as log, \
                    patch.object(buffers, 'subprocess_popen_without_terminal') as popen:
                reader = buffers.FFmpegRead("source.mp4", w, h, 0, 1, 0, 0, False)
                for index in range(depth):
                    reader.readQueue.put_nowait(index)
                with self.assertRaises(queue.Full):
                    reader.readQueue.put_nowait(depth)
                self.assertEqual([reader.get() for _ in range(depth)], list(range(depth)))
                log.assert_called_once_with("FFMPEG READ COMMAND: " + str(popen.call_args.args[0]))

    def test_onnx_layout_and_normalisation(self):
        from src.onnx.UpscaleONNX import UpscaleONNX
        model = object.__new__(UpscaleONNX)
        np = self.np
        # 逆序列使切片不连续。逐通道穷举 RGB48 码值和两端截断，确认不改输入。
        codes = np.arange(65536, dtype=np.uint16).reshape(256, 256)
        rgb = np.stack((codes, codes.T, 65535 - codes), axis=2)[:, ::-1]
        original = rgb.copy()
        unit = rgb.astype(np.float32) / 65535.
        for dtype in (np.float16, np.float32, np.float64):
            for layout in ("NCHW", "NHWC"):
                with self.subTest(dtype=dtype, layout=layout):
                    model.layout, model.input_dtype = layout, dtype
                    expected = unit.transpose(2, 0, 1) if layout == "NCHW" else unit
                    actual = model._prepare_input(rgb)
                    self.assertEqual(actual.dtype, dtype)
                    self.assertTrue(actual.flags.c_contiguous)
                    np.testing.assert_array_equal(actual, expected.astype(dtype)[None])
                    before = actual.copy()
                    image = model._normalise_output(actual)
                    np.testing.assert_array_equal(actual, before)
                    if dtype != np.float16:
                        np.testing.assert_array_equal(image, original)
                    self.assertTrue(image.flags.c_contiguous)
        np.testing.assert_array_equal(rgb, original)
        values = np.array([[-1., 0., .5, 1., 2.]], np.float32)
        np.testing.assert_array_equal(self.pixel.to_uint16(values), [[0, 0, 32768, 65535, 65535]])
        np.testing.assert_array_equal(self.pixel.to_uint8_compat(codes),
                                      (codes.astype(np.uint32) + 128) // 257)

    def test_onnx_image_and_segment_use_same_rectangular_tiles(self):
        from src.onnx.UpscaleONNX import UpscaleONNX
        from unittest.mock import patch

        np = self.np
        model = object.__new__(UpscaleONNX)
        model.paused = False
        model.scale, model.tile_pad, model.tilesize = 2, 2, 8
        model.model_height, model.model_width, model.input_multiple, model.minimum_size = 8, 12, 4, 0
        # 每个通道和位置都不同，复制像素的二倍结果可直接核对边缘、接缝和通道顺序。
        rgb = np.arange(9 * 19 * 3, dtype=np.uint16).reshape(9, 19, 3) * 113
        reference = np.repeat(np.repeat(rgb, 2, axis=0), 2, axis=1)
        with patch.object(self.image.ImageUpscaler, "_create", return_value=model):
            processor = self.image.ImageUpscaler("onnx", Path("test.onnx"), 19, 9, native_scale=2)

        def infer(pixels):
            if model.model_width:
                self.assertEqual(pixels.shape, (8, 12, 3))
            else:
                self.assertEqual(tuple(n % 4 for n in pixels.shape[:2]), (0, 0))
            return np.repeat(np.repeat(pixels, 2, axis=0), 2, axis=1)

        model._run = infer
        for shape in ((8, 12), (None, None)):
            with self.subTest(shape=shape):
                model.model_height, model.model_width = shape
                np.testing.assert_array_equal(processor(rgb), reference)
                segment = processor.process_bytes(rgb.tobytes())
                self.assertEqual(bytes(segment), reference.tobytes())

    def test_tile_seams_use_linear_weights_in_both_directions(self):
        import torch
        from src.utils.TiledInference import stitch, tile_axis

        # 16×16 分成四块，每块有 4 列或 4 行的混合区。横纵坡度均以五分之一为步长。
        np = self.np
        plan = tile_axis(16, 8, 4)
        self.assertEqual(plan, [(0, 12, 0, 10), (4, 16, 6, 16)])
        compact = tile_axis(32, 0, 8, window=21)
        self.assertTrue(all(a[3] <= b[2] for a, b in zip(compact, compact[2:])))
        ramp = np.array([0] * 6 + [1, 2, 3, 4] + [5] * 6)
        expected = 60000 - 3000 * ramp[None, :] - 1000 * ramp[:, None]
        for value in (np.empty((1, 16, 16), np.uint16), torch.empty(1, 16, 16)):
            def infer(x, y, x0, y0, x1, y1):
                shape = (1, y1 - y0, x1 - x0)
                code = 60000 - x * 15000 - y * 5000
                return value.new_full(shape, code) if torch.is_tensor(value) else np.full(shape, code, value.dtype)

            actual = stitch(value, plan, plan, 1, infer)
            np.testing.assert_array_equal(actual[0], expected)

    def test_torch_dynamic_tail_and_fixed_engine_preserve_edges(self):
        import torch
        from src.pytorch.UpscaleTorch import UpscalePytorch

        # 末块只有两列，动态网络应只计算真实邻域，固定引擎则始终收到 48×48。
        image = torch.arange(3 * 65 * 66, dtype=torch.float32).view(1, 3, 65, 66)
        expected = image.repeat_interleave(2, -1).repeat_interleave(2, -2)
        for backend in ("pytorch", "tensorrt"):
            model = object.__new__(UpscalePytorch)
            model.backend = backend
            model.device, model.dtype = image.device, image.dtype
            model.tile, model.tile_pad, model.tile_multiple = (32, 32), 8, 4
            model.pad_h = model.pad_w = 48
            model.scale = 2
            sizes = {}

            def infer(tile, index):
                sizes[index] = tile.shape[-2:]
                return tile.repeat_interleave(2, -1).repeat_interleave(2, -2)

            model._infer = infer
            torch.testing.assert_close(model.renderTiledImage(image), expected, rtol=0, atol=0)
            if backend == "tensorrt":
                self.assertEqual(list(sizes.values()), [(48, 48)] * 4)
            else:
                self.assertEqual(sizes[(2, 2)], (12, 12))
                self.assertTrue(all(w % 4 == h % 4 == 0 for h, w in sizes.values()))

    def test_onnx_dynamic_minimum_and_alignment(self):
        from src.onnx.UpscaleONNX import UpscaleONNX

        np = self.np
        model = object.__new__(UpscaleONNX)
        model.scale, model.tile_pad, model.tilesize = 2, 10, 64
        model.model_height = model.model_width = None
        model.paused = False
        # UpCunet 的最后一列和极小图都必须满足反射补边的最小尺寸，HAT 按 16 对齐。
        for width, height, multiple, minimum in (
            (129, 65, 4, 40), (1, 39, 4, 40), (37, 35, 4, 40), (65, 47, 16, 0),
        ):
            with self.subTest(width=width, height=height):
                model.input_multiple, model.minimum_size = multiple, minimum
                rgb = np.arange(height * width * 3, dtype=np.uint16).reshape(height, width, 3)
                calls = []

                def infer(tile):
                    calls.append(tile.shape[:2])
                    for n in tile.shape[:2]:
                        self.assertGreaterEqual(n, minimum)
                        self.assertEqual(n % multiple, 0)
                    return tile.repeat(2, axis=0).repeat(2, axis=1)

                model._run = infer
                expected = rgb.repeat(2, axis=0).repeat(2, axis=1)
                self.assertEqual(model(rgb), expected.tobytes())
                if width == 129:
                    self.assertEqual(calls[-1], (44, 44))
                if width < 40:
                    self.assertEqual(calls, [(40, 40)])

    def test_static_attention_windows_keep_the_same_pixel_grid(self):
        from src.onnx.UpscaleONNX import UpscaleONNX

        np = self.np
        model = object.__new__(UpscaleONNX)
        model.scale, model.tile_pad, model.tilesize = 1, 10, 0
        model.minimum_size, model.paused = 0, False
        # SwinIR 和 HAT 从每块起点划分 8×8、16×16 注意力窗口。整幅和分块应得到同一格点。
        for side, window, grid, count in ((960, 320, 8, 4), (720, 192, 16, 5)):
            model.input_multiple = grid
            for vertical in (False, True):
                with self.subTest(grid=grid, vertical=vertical):
                    height, width = (side, 64) if vertical else (64, side)
                    model.model_height, model.model_width = (window, 64) if vertical else (64, window)
                    calls = []

                    def phase(h, w):
                        y, x = np.indices((h, w), dtype=np.uint16)
                        return np.stack((x % grid, y % grid, (x + y) % grid), axis=-1) * 1024

                    def infer(tile):
                        calls.append(tile.shape[:2])
                        return phase(*tile.shape[:2])

                    model._run = infer
                    pixels = np.zeros((height, width, 3), dtype=np.uint16)
                    np.testing.assert_array_equal(model._run_tiled(pixels), phase(height, width))
                    self.assertEqual(calls, [(model.model_height, model.model_width)] * count)

    def test_onnx_static_border_tiles(self):
        from src.onnx.UpscaleONNX import UpscaleONNX

        # 固定 12×8 的窗口，接缝两侧各留 2 像素。恰好 20×12 应只算 2×2 块。
        np = self.np
        model = object.__new__(UpscaleONNX)
        model.scale, model.tile_pad, model.tilesize = 2, 2, 0
        model.input_multiple, model.minimum_size, model.paused = 1, 0, False
        for size, shape, count in (
            ((12, 7), (8, 12), 1), ((20, 12), (8, 12), 4),
            ((21, 13), (8, 12), 9), ((1, 9), (8, 12), 2),
            ((20, 11), (None, 12), 2), ((14, 12), (8, None), 2),
        ):
            with self.subTest(size=size, shape=shape):
                w, h = size
                model.model_height, model.model_width = shape
                rgb = np.arange(h * w * 3, dtype=np.uint16).reshape(h, w, 3) * 31
                calls = []

                def infer(tile):
                    calls.append(tile.shape)
                    self.assertEqual(tile.shape, (shape[0] or h, shape[1] or w, 3))
                    return tile.repeat(2, axis=0).repeat(2, axis=1)

                model._run = infer
                expected = rgb.repeat(2, axis=0).repeat(2, axis=1)
                self.assertEqual(model(rgb), expected.tobytes())
                self.assertEqual(len(calls), count)

    @unittest.skipUnless(os.environ.get("VIDEOENHANCER_TEST_QUALITY_ROOT"), "需提供四个动漫镜头")
    def test_temporal_shot_boundaries_preserve_rgb48(self):
        import subprocess
        from model_quality_audit import clip
        from src.temporal_video import iter_video_windows

        inputs = Path(os.environ["VIDEOENHANCER_TEST_QUALITY_ROOT"]) / "inputs"
        np = self.np
        shots = [clip(inputs, f"sample{n}.mp4", 128, 72, length)
                 for n, length in ((1, 14), (3, 14), (2, 4), (4, 1))]
        original = np.concatenate(shots)[..., ::-1].astype(np.uint16) * 257
        with tempfile.TemporaryDirectory(dir=Path(BACKEND).parent) as folder:
            path = Path(folder) / "切镜.mkv"
            subprocess.run([FFMPEG, "-v", "error", "-f", "rawvideo", "-pix_fmt", "rgb48le",
                            "-s", "128x72", "-r", "24000/1001", "-i", "pipe:0",
                            "-c:v", "ffv1", "-level", "3", "-pix_fmt", "gbrp16le", path],
                           input=original.tobytes(), check=True)
            for size, context in ((7, 2), (14, 0), (29, 4)):
                with self.subTest(size=size, context=context):
                    fps, windows = iter_video_windows(str(path), size, context, FFMPEG)
                    self.assertAlmostEqual(fps, 24000 / 1001, places=4)
                    offset = 0
                    items = list(windows)
                    self.assertEqual(len(items), 10 if size == 7 else 4)
                    for item in items:
                        first = offset - item.emit_start
                        last = first + len(item.frames)
                        # 任一窗口，包括前后上下文，都不能读到其他镜头。
                        self.assertFalse(any(first < cut < last for cut in (14, 28, 32)), (first, last))
                        np.testing.assert_array_equal(item.frames, original[first:last])
                        self.assertGreater(item.emit_end, item.emit_start)
                        offset += item.emit_end - item.emit_start
                    self.assertEqual(offset, len(original))

    @unittest.skipUnless(os.environ.get("VIDEOENHANCER_TEST_QUALITY_ROOT"), "需提供动漫镜头")
    def test_decoders_use_first_video_stream(self):
        import subprocess
        from src.FFmpegBuffers import FFmpegRead
        from src.temporal_video import iter_video_windows
        from src.utils.VideoInfo import FFMpegInfoWrapper

        inputs = Path(os.environ["VIDEOENHANCER_TEST_QUALITY_ROOT"]) / "inputs"
        with tempfile.TemporaryDirectory(dir=Path(BACKEND).parent) as folder:
            source = Path(folder) / "多视频轨.mkv"
            # 第二轨设为默认且尺寸更大，两轨内容不同。探测和解码必须一致地使用首轨。
            subprocess.run([FFMPEG, "-v", "error", "-i", inputs / "sample1.mp4", "-i", inputs / "sample3.mp4",
                            "-map", "0:V:0", "-map", "1:V:0", "-filter:v:0", "scale=128:72",
                            "-filter:v:1", "scale=256:144", "-disposition:v:0", "0", "-disposition:v:1", "default",
                            "-c:v", "ffv1", source], check=True)
            info = FFMpegInfoWrapper(str(source), ffmpeg_path=FFMPEG)
            self.assertEqual(info.get_width_x_height(), [128, 72])
            reference = subprocess.check_output([FFMPEG, "-v", "error", "-i", source, "-map", "0:V:0",
                                                "-pix_fmt", "rgb48le", "-f", "rawvideo", "pipe:1"])
            with self.subTest(path="temporal"):
                _, windows = iter_video_windows(str(source), 7, 2, FFMPEG)
                value = b"".join(w.frames[w.emit_start:w.emit_end].tobytes() for w in windows)
                self.assertTrue(value == reference, "时序推理读取了错误的轨道或帧尺寸")
            with self.subTest(path="frame"):
                reader = FFmpegRead(str(source), 128, 72, 0, 1, 0, 0, False, ffmpeg_path=FFMPEG)
                data, _ = reader.readProcess.communicate(timeout=30)
                self.assertEqual(reader.readProcess.returncode, 0)
                self.assertTrue(data == reference, "逐帧推理读取了错误的视频轨道")

    @unittest.skipUnless(os.environ.get("VIDEOENHANCER_TEST_QUALITY_ROOT"), "需提供动漫镜头")
    def test_display_rotation_without_second_decoder(self):
        import subprocess
        from unittest.mock import patch
        from src.utils.VideoInfo import OpenCVInfo
        source = Path(os.environ["VIDEOENHANCER_TEST_QUALITY_ROOT"]) / "inputs/sample1.mp4"
        with tempfile.TemporaryDirectory(dir=Path(BACKEND).parent) as folder:
            path = Path(folder) / "竖拍.mp4"
            subprocess.run([FFMPEG, "-v", "error", "-display_rotation:v:0", "90", "-i", source,
                            "-c:v", "copy", path], check=True)
            with patch("src.utils.VideoInfo.cv2.VideoCapture") as capture, \
                    patch("src.utils.VideoInfo.subprocess.run", wraps=subprocess.run) as probe:
                info = OpenCVInfo(str(path), ffmpeg_path=FFMPEG)
                subset = OpenCVInfo(str(path), start_time=0.1, end_time=0.3, ffmpeg_path=FFMPEG)
                self.assertAlmostEqual(subset.get_duration_seconds(), 0.2)
                self.assertEqual(subset.get_total_frames(), 6)
                self.assertEqual(probe.call_count, 1)
                # 同一路径改为横屏原片，不能复用旧的显示矩阵。
                path.write_bytes(source.read_bytes())
                updated = OpenCVInfo(str(path), ffmpeg_path=FFMPEG)
                self.assertEqual(updated.get_width_x_height(), [1920, 1080])
                self.assertEqual(probe.call_count, 2)
            capture.assert_not_called()
            self.assertEqual(info.get_width_x_height(), [1080, 1920])
            self.assertEqual((info.get_fps(), info.get_total_frames()), (30, 14))
            self.assertAlmostEqual(info.get_duration_seconds(), 14 / 30)
            spec = importlib.util.spec_from_file_location(
                "segment_rotation", Path(__file__).parents[1] / "embedded-tools/rve-segmented-backend.py")
            segmented = importlib.util.module_from_spec(spec)
            spec.loader.exec_module(segmented)
            self.assertEqual(segmented.source_geometry(info), (1080, 1920, "30/1"))

    def test_rgb48_queue_capacity_at_output_size(self):
        import queue
        from unittest.mock import patch
        from src import FFmpegBuffers as buffers
        for w, h, scale, expected in ((320, 180, 2, 25), (1920, 1080, 1, 10),
                                      (1920, 1080, 2, 2), (1920, 1080, 4, 1)):
            with self.subTest(output=(w * scale, h * scale)), \
                 patch.object(buffers.FFmpegWrite, 'command', return_value=[]), \
                 patch.object(buffers, 'subprocess_popen_without_terminal'):
                writer = buffers.FFmpegWrite('in', 'out.mkv', w, h, 0, 1, 24, '18', '128k',
                                            'gbrp16le', True, '', False, False, scale, 1, 1,
                                            None, None, None, False, False, False,
                                            ffmpeg_log_file=os.devnull)
                self.addCleanup(writer.ffmpeg_log.close)
                for index in range(expected):
                    writer.writeQueue.put_nowait(index)
                with self.assertRaises(queue.Full):
                    writer.writeQueue.put_nowait(expected)
                self.assertEqual(list(range(expected)), [writer.writeQueue.get_nowait() for _ in range(expected)])

    def test_fractional_frame_timestamps(self):
        from src.FFmpegBuffers import _output_frames
        # 七幅原画。按 2.5 倍播放时每 5 帧跨越原网格的 6 格，1.5 倍时每 3 帧跨 4 格。
        self.assertEqual(list(_output_frames(range(19), 2.5, 3)),
                         [0, 1, 2, 4, 5, 6, 7, 8, 10, 11, 12, 13, 14, 16, 17, 18])
        self.assertEqual(list(_output_frames(range(13), 1.5, 2)), [0, 1, 3, 4, 5, 7, 8, 9, 11, 12])
        self.assertEqual(list(_output_frames(range(13), 2.0, 2)), list(range(13)))
        self.assertEqual(list(_output_frames([], 2.5, 3)), [])
        # 100000 个间隔在 2.4 倍时应落在第 240000 帧上，恰好居中的格点向后取。
        output = _output_frames(range(300001), 2.4, 3)
        self.assertEqual([next(output) for _ in range(5)], [0, 1, 3, 4, 5])
        from collections import deque
        self.assertEqual(deque(enumerate(output, 5), maxlen=1).pop(), (240000, 300000))

    def test_ffmpeg_log_lifetime(self):
        from unittest.mock import Mock, patch
        from src import FFmpegBuffers as buffers
        args = ('in', 'out.mkv', 320, 180, 0, 1, 24, '18', '128k', 'gbrp16le', True,
                '', False, False, 1, 1, 1, Mock(), None, None, False, False, False)
        with tempfile.TemporaryDirectory() as work, \
             patch.dict(os.environ, VIDEOENHANCER_WORK_DIR=work), \
             patch.object(buffers.FFmpegWrite, 'command', return_value=[]), \
             patch.object(buffers, 'subprocess_popen_without_terminal') as launch, \
             patch.object(buffers, 'log') as log, patch.object(buffers.time, 'sleep'), \
             patch.object(buffers.os, '_exit', side_effect=SystemExit):
            first = buffers.FFmpegWrite(*args)
            second = buffers.FFmpegWrite(*args, ffmpeg_log_file=os.path.join(work, "ffmpeg_log.txt"))
            self.assertNotEqual(first.ffmpeg_log_file, second.ffmpeg_log_file)
            self.assertEqual(Path(first.ffmpeg_log_file).parent, Path(work))
            launch.return_value.returncode = 0
            first.writeQueue.put(None)
            first.write_out_frames()
            self.assertTrue(first.ffmpeg_log.closed)
            self.assertFalse(Path(first.ffmpeg_log_file).exists())
            self.assertTrue(Path(second.ffmpeg_log_file).exists())
            second.ffmpeg_log.write("编码错误")
            launch.return_value.returncode = 1
            second.writeQueue.put(None)
            with self.assertRaises(SystemExit):
                second.write_out_frames()
            log.assert_any_call("编码错误")
            self.assertTrue(second.ffmpeg_log.closed)
            launch.side_effect = OSError("启动失败")
            with self.assertRaises(SystemExit):
                buffers.FFmpegWrite(*args)
            self.assertEqual(list(Path(work).iterdir()), [])

    def test_preview_shared_memory_pixels(self):
        from multiprocessing.shared_memory import SharedMemory
        from unittest.mock import patch
        from src.FFmpeg import InformationWriteOut
        from src.utils.Util import padFrame
        np = self.np
        pixels = np.array([0, 128, 129, 32768, 65407, 65535], dtype=np.uint16)
        for hdr, border in ((False, False), (False, True), (True, False)):
            with self.subTest(hdr=hdr, border=border):
                expected = pixels.tobytes() if hdr else np.rint(pixels / 257.0).astype(np.uint8).tobytes()
                if border:
                    expected = padFrame(expected, 4, 3, 2, 1)
                memory = SharedMemory(create=True, size=len(expected))
                try:
                    writer = InformationWriteOut(memory.name, len(expected), None,
                                                 4 if border else 2, 3 if border else 1,
                                                 2, 1, 3, border, hdr)
                    try:
                        writer.setPreviewFrame(bytes(12))
                        writer.setPreviewFrame(pixels.tobytes())
                        writer.setFramesRendered(1)
                        with patch.object(writer, "realTimePrint"), \
                             patch("src.FFmpeg.time.sleep", side_effect=lambda _: writer.stopWriting()):
                            writer.writeOutInformation()
                        self.assertEqual(bytes(memory.buf), expected)
                    finally:
                        writer.shm.close()
                finally:
                    memory.close()
                    memory.unlink()

    def test_video_stream_specifiers_and_last_option(self):
        for codec in ("-c", "-c:0", "-codec:0", "-c:v:0", "-codec:v:0", "-vcodec"):
            for pixel in ("-pix_fmt", "-pix_fmt:0", "-pix_fmt:v", "-pix_fmt:v:0"):
                args = [codec, "ffv1", pixel, "+gbrp16le", "-c:a", "copy"]
                self.assertEqual(self.pixel.high_depth_encoder_args(args, FFMPEG), args)
        args = ["-c:v", "libx264", "-c:0", "ffv1", "-pix_fmt:v", "yuv420p10le", "-pix_fmt:0", "gbrp16le"]
        self.assertEqual(self.pixel.high_depth_encoder_args(args, FFMPEG), args)

    def test_explicit_high_depth_format_is_preserved(self):
        for codec, pixel in (("ffv1", "yuv444p12le"), ("libsvtav1", "yuv420p10le"), ("png", "rgb48be")):
            args = ["-c:v", codec, "-pix_fmt:v", pixel]
            self.assertEqual(self.pixel.high_depth_encoder_args(args, FFMPEG), args)

    def test_video_summary_uses_channel_depth_from_actual_format(self):
        from src.utils.VideoInfo import FFMpegInfoWrapper
        info = FFMpegInfoWrapper.__new__(FFMpegInfoWrapper)
        info.ffmpeg_path = FFMPEG
        for pixel, depth in (("yuv420p", 8), ("yuv420p10le", 10), ("yuv444p12le", 12),
                             ("gbrp16le", 16), ("rgb48be", 16), ("rgba64be", 16), ("gray16le", 16)):
            info.stream_line = f"Stream #0:0: Video: rawvideo, {pixel}, 64x64"
            self.assertEqual(info.get_bit_depth(), depth, pixel)

    def test_hdr_uses_primary_video_transfer_even_without_ffprobe(self):
        import subprocess
        from unittest.mock import patch
        from src.utils.VideoInfo import FFMpegInfoWrapper
        for transfer, hdr in (("bt709", False), ("smpte2084", True), ("arib-std-b67", True)):
            with self.subTest(transfer=transfer):
                detail = ("Input #0, from 'HLG PQ.mkv':\n"
                          "  Stream #0:0: Video: mjpeg, yuvj420p, 32x32 (attached pic)\n"
                          f"  Stream #0:1: Video: hevc (Main 10), yuv420p10le(tv, bt2020nc/bt2020/{transfer}), 640x360, 24 fps\n"
                          "  Stream #0:2: Video: hevc, yuv420p10le(tv, bt2020nc/bt2020/smpte2084), 320x180")
                result = subprocess.CompletedProcess([], 1, stderr=detail)
                with patch("src.utils.VideoInfo.subprocess.run", side_effect=[FileNotFoundError(), result]):
                    info = FFMpegInfoWrapper("HLG PQ.mkv", FFMPEG)
                self.assertEqual(info.is_hdr(), hdr)
                self.assertEqual(info.get_color_transfer(), transfer)
                self.assertEqual(info.get_pixel_format(), "yuv420p10le")
                self.assertEqual(info.get_width_x_height(), [640, 360])

    def test_probe_supplies_timing_when_opencv_cannot_open_input(self):
        import subprocess
        from unittest.mock import patch
        from src.utils.VideoInfo import OpenCVInfo
        probe = b'{"streams":[{"width":640,"height":360,"avg_frame_rate":"24000/1001","nb_frames":"240","color_transfer":"arib-std-b67"}]}'
        with patch("src.utils.VideoInfo.cv2.VideoCapture") as capture, \
             patch("src.utils.VideoInfo.subprocess.run", return_value=subprocess.CompletedProcess([], 0, probe)):
            capture.return_value.get.return_value = 0
            info = OpenCVInfo("source.rm", ffmpeg_path=FFMPEG)
        self.assertTrue(info.is_valid_video())
        self.assertEqual(info.get_width_x_height(), [640, 360])
        self.assertEqual(info.get_total_frames(), 240)
        self.assertAlmostEqual(info.get_duration_seconds(), 10.01)
        self.assertTrue(info.is_hdr())

    def test_input_format_is_not_promoted_as_output(self):
        args = ["-pix_fmt", "rgb48le", "-i", "pipe:0", "-c:v", "ffv1", "-pix_fmt:v", "gbrp16le"]
        self.assertEqual(self.pixel.high_depth_encoder_args(args, FFMPEG), args)

    def test_rgb48_nvenc_preserves_scale_and_later_filters(self):
        raw = ["-f", "rawvideo", "-pix_fmt", "rgb48le", "-i", "-"]
        encoder = ["-c:v:0", "hevc_nvenc"]
        scale = ",scale=3840:2160:flags=lanczos"
        audio = ["-filter:a", "aresample=48000"]
        # 带 scale_cuda=format=p010le 的预设：软件 RGB48 管道里改为软件 format=p010le。
        args = raw + ["-filter:v", "scale_cuda=format=p010le" + scale] + audio + encoder
        expected = raw + ["-filter:v", "format=p010le" + scale] + audio + encoder
        self.assertEqual(self.pixel.high_depth_encoder_args(args, FFMPEG), expected + ["-pix_fmt", "p010le"])
        # 未显式指定像素格式时保留标准 10bit 4:2:0，由 FFmpeg 自行协商（如转 p010le）。
        self.assertEqual(self.pixel.high_depth_encoder_args(raw + encoder, FFMPEG),
                         raw + encoder + ["-pix_fmt", "yuv420p10le"])
        hardware = raw + ["-filter:v", "hwupload_cuda,scale_cuda=format=p010le"] + encoder
        hardware += ["-pix_fmt:v", "p010le"]
        self.assertEqual(self.pixel.high_depth_encoder_args(hardware, FFMPEG), hardware)
        explicit = raw + encoder + ["-pix_fmt:v", "gbrp16le"]
        self.assertEqual(self.pixel.high_depth_encoder_args(explicit, FFMPEG), explicit)

    def test_encoder_pixel_format_is_not_whitelisted(self):
        # hevc_nvenc 能力表登记 yuv444p10msble 而非 yuv444p10le；旧白名单会误报
        # “编码器 hevc_nvenc 不支持 yuv444p10le”。移除白名单后应原样透传，交由 FFmpeg 转换。
        args = ["-c:v:0", "hevc_nvenc", "-pix_fmt:v:0", "yuv444p10le"]
        self.assertEqual(self.pixel.high_depth_encoder_args(args, FFMPEG), args)
        # 4:4:4 10bit 名称也应保留，不因编码器未登记而报错。
        explicit = ["-c:v:0", "libx265", "-pix_fmt:v", "yuv444p10le"]
        self.assertEqual(self.pixel.high_depth_encoder_args(explicit, FFMPEG), explicit)

    @unittest.skipUnless(os.environ.get("VIDEOENHANCER_TEST_QUALITY_ROOT"), "需提供 NCNN 模型和动漫片段")
    def test_ncnn_rife_rgb48_against_original_cpu(self):
        from model_quality_audit import clip
        from src.ncnn.InterpolateNCNN import InterpolateRIFENCNN
        from src.utils.Frame import Frame

        np = self.np
        root = Path(os.environ["VIDEOENHANCER_TEST_QUALITY_ROOT"])
        source = clip(root / "inputs", "sample3.mp4", 320, 192, 3)
        inputs = [Frame("ncnn", 320, 192, "cpu", -1, False, "float32").set_frame_np(
            np.multiply(f[:, :, ::-1], 257, dtype=np.uint16)) for f in source[::2]]
        # 独立参考来自 Windows 原版 RifeWrapped 的 CPU 路径，取第一对原画中点的六处运动边界。
        points = [(40, 153), (80, 228), (72, 125), (127, 239), (190, 210), (188, 123)]
        samples = {
            "4.6": [[58, 54, 26], [75, 77, 56], [55, 59, 30], [138, 138, 94], [121, 114, 74], [104, 80, 43]],
            "4.7": [[67, 64, 35], [40, 42, 22], [73, 77, 48], [132, 130, 88], [133, 131, 89], [125, 112, 69]],
            "4.25": [[59, 54, 25], [38, 40, 21], [115, 119, 93], [100, 89, 48], [95, 81, 44], [146, 145, 97]],
            "4.26": [[65, 60, 31], [44, 46, 27], [118, 122, 96], [105, 95, 54], [105, 95, 57], [139, 134, 87]],
            "4.26-heavy": [[154, 147, 99], [127, 130, 106], [70, 74, 46], [146, 148, 104], [146, 145, 102], [149, 146, 99]],
        }
        for name, expected in samples.items():
            with self.subTest(model=name):
                path = root / "runtime/models/Frame-Interpolation/RIFE" / ("rife-v" + name)
                model = InterpolateRIFENCNN(str(path), 320, 192, gpuid=-1)
                self.assertEqual(list(model(inputs[0])), [])
                middle, = model(inputs[1])
                actual = middle.get_frame_np()
                np.testing.assert_allclose([actual[p] / 257 for p in points], expected, atol=1, rtol=0)
                self.assertGreater(np.unique(actual[:, :, 0]).size, 256)
                self.assertIs(list(model(inputs[0], transition=True))[0], inputs[0])
                if name != "4.7" and os.environ.get("CUDA_VISIBLE_DEVICES") != "-1":
                    from src.ncnn.UpscaleFloat import load_ncnn
                    gpu = load_ncnn().get_default_gpu_index()
                    if gpu >= 0:
                        device = InterpolateRIFENCNN(str(path), 320, 192, gpuid=gpu)
                        self.assertEqual(list(device(inputs[0])), [])
                        other, = device(inputs[1])
                        # 同帧按等效 RGB24 码值比较，覆盖非方形画面的水平、垂直位移系数。
                        diff = np.abs(actual.astype(np.float32) - other.get_frame_np()) / 257
                        self.assertLess(float(diff.mean()), 0.01)
                        self.assertLess(float(diff.max()), 1.0)
                        if name == "4.6":
                            # 三倍补帧的两张中间画面共享原画，在切镜处直接输出新镜头。
                            model.interpolateFactor = device.interpolateFactor = 3
                            model.frame0 = device.frame0 = None
                            pairs = [(inputs[0], False), (inputs[1], False),
                                      (inputs[0], True), (inputs[1], False)]
                            def collect(runner):
                                result = []
                                for frame, cut in pairs:
                                    result.extend(runner(frame, cut))
                                    result.append(frame)
                                return result

                            expected_stream = collect(model)
                            stream = collect(device)
                            self.assertEqual(len(stream), 10)
                            self.assertEqual(stream[4:7], [inputs[0]] * 3)
                            for actual_frame, reference in zip(stream, expected_stream):
                                np.testing.assert_allclose(actual_frame.get_frame_np(), reference.get_frame_np(),
                                                           atol=257, rtol=0)

    def test_ncnn_rife_legacy_rgb24_conversion(self):
        np = self.np
        rgb48 = np.array([0, 257, 32768, 32896, 65535], dtype=np.uint16)
        rgb24 = self.pixel.to_uint8_compat(rgb48)
        np.testing.assert_array_equal(rgb24, np.array([0, 1, 128, 128, 255], dtype=np.uint8))
        restored = self.pixel.to_uint16(rgb24)
        np.testing.assert_array_equal(restored, np.array([0, 257, 32896, 32896, 65535], dtype=np.uint16))

    def test_sdr_preview_keeps_raw_frame(self):
        from src.utils.Frame import Frame
        np = self.np
        values = np.arange(65536, dtype=np.uint16).reshape(256, 256)
        rgb = np.stack((values, values.T, 65535 - values), axis=2)
        raw = rgb.tobytes()
        frame = Frame("ncnn", 256, 256, "cpu", 0, False, "float32").set_frame_bytes(raw)
        expected = ((rgb.astype(np.uint32) + 128) // 257).astype(np.uint8)
        np.testing.assert_array_equal(frame.get_np_sdr(), expected)
        duplicate = frame.clone()
        duplicate.resize_frame(128, 128)
        self.assertEqual(duplicate.get_np_sdr().shape, (128, 128, 3))
        self.assertEqual(frame.get_frame_bytes(), raw)
        np.testing.assert_array_equal(frame.get_frame_np(), rgb)
        np.testing.assert_array_equal(self.pixel.to_uint8_compat(rgb[:, ::-1]), expected[:, ::-1])

    def test_unicode_rgba_16bit_roundtrip(self):
        np = self.np
        with tempfile.TemporaryDirectory(dir=Path(BACKEND).parent, prefix="中文 图片-") as folder:
            target = Path(folder) / "输出 图片.png"
            rgb = np.arange(48, dtype=np.uint16).reshape(4, 4, 3) * 1000
            alpha = np.arange(16, dtype=np.uint16).reshape(4, 4) * 4000
            self.image.save_image(rgb, alpha, target)
            decoded = self.image.read_image(target)
            self.assertTrue(target.exists())
            self.assertEqual(decoded.dtype, np.uint16)
            np.testing.assert_array_equal(decoded[:, :, :3][:, :, ::-1], rgb)
            np.testing.assert_array_equal(decoded[:, :, 3], alpha)

    def test_source_format_falls_back_to_png_for_jpeg(self):
        from types import SimpleNamespace
        with tempfile.TemporaryDirectory(dir=Path(BACKEND).parent) as folder:
            args = SimpleNamespace(output_original=False, output=folder, png=False)
            self.assertEqual(self.image.output_path(Path("中文.jpg"), args, "model").suffix, ".png")
            self.assertEqual(self.image.output_path(Path("中文.tiff"), args, "model").suffix, ".tiff")

    def test_ncnn_partial_tiles_crop_exact_valid_region(self):
        from src.ncnn.UpscaleFloat import tiled_rgb

        np = self.np
        # 既有整块也有右下角的单像素尾块。无填充卷积从四边各去掉两个输出像素。
        for h, w in ((9, 17), (7, 5), (1, 9), (9, 1)):
            source = np.arange(h*w*3, dtype=np.uint16).reshape(h, w, 3) * 131
            expected = source.repeat(2, 0).repeat(2, 1)
            for trim in (0, 2):
                def process(tile):
                    result = tile.repeat(2, 0).repeat(2, 1)
                    return result[trim:-trim, trim:-trim] if trim else result

                output = tiled_rgb(process, source, 2, tile=8, pad=2)
                np.testing.assert_array_equal(output, expected)
                self.assertTrue(output.flags.c_contiguous)

    def test_ncnn_parallel_scale_branches_need_no_weights(self):
        from unittest.mock import patch
        from src.ncnn.UpscaleNCNN import getNCNNScale

        # 主干先降采样两倍再放大四倍，与二倍的残差相加，倍率不能相乘。
        graph = """7767517
6 7
Input input 0 1 rgb
Split branches 1 2 rgb features shortcut
Convolution conv 1 1 features hidden 0=48 1=2 3=2 6=576
PixelShuffle up 1 1 hidden prediction 0=4
Interp skip 1 1 shortcut resized 0=1 1=2.000000e+00 2=2.000000e+00
BinaryOp add 2 1 prediction resized enhanced 0=0
"""
        with tempfile.TemporaryDirectory() as folder, patch.dict(os.environ, VIDEOENHANCER_NCNN_NATIVE_SCALE=""):
            path = Path(folder) / "重命名.v2.1.param"
            path.write_text(graph, encoding="utf-8")
            self.assertEqual(getNCNNScale(str(path.with_suffix(".bin"))), 2)
            self.assertEqual(getNCNNScale(str(path)), 2)
            os.environ["VIDEOENHANCER_NCNN_NATIVE_SCALE"] = "3"
            self.assertEqual(getNCNNScale(str(Path(folder) / "已识别的模型")), 3)

    @unittest.skipUnless(os.environ.get("VIDEOENHANCER_TEST_QUALITY_ROOT"), "需提供 NCNN 模型和动漫片段")
    def test_ncnn_dotted_unicode_model_matches_original(self):
        import shutil
        from model_quality_audit import clip
        from src.ncnn.UpscaleFloat import NCNNImageUpscaler

        root = Path(os.environ["VIDEOENHANCER_TEST_QUALITY_ROOT"])
        original = next((root / "runtime/models/Param-Bin").rglob("Waifu2x-2x.param")).with_suffix("")
        frame = clip(root / "inputs", "sample3.mp4", 64, 64, 1)[0]
        with tempfile.TemporaryDirectory() as folder:
            renamed = Path(folder) / "手绘 动漫.v2.1"
            for ext in (".param", ".bin"):
                shutil.copyfile(str(original) + ext, str(renamed) + ext)
            expected = NCNNImageUpscaler(original, 2, tile=64)(frame)
            actual = NCNNImageUpscaler(renamed, 2, tile=64)(frame)
            self.assertEqual(actual.shape, (128, 128, 3))
            self.np.testing.assert_array_equal(actual, expected)

    def test_ncnn_borrowed_input_lives_until_extraction(self):
        import weakref
        from types import SimpleNamespace
        from src.ncnn.UpscaleFloat import NCNNImageUpscaler
        np = self.np
        class BorrowedMat:
            def __init__(self, array):
                self.value = weakref.ref(array)
        class Extractor:
            def input(self, name, mat):
                self.mat = mat
                return 0
            def extract(self, name):
                value = self.mat.value()
                if value is None:
                    raise RuntimeError("NCNN 输入缓冲区已提前释放")
                return 0, value.copy()
        model = NCNNImageUpscaler.__new__(NCNNImageUpscaler)
        model.ncnn = SimpleNamespace(Mat=BorrowedMat)
        model.net = SimpleNamespace(create_extractor=Extractor)
        model.input_name, model.output_name = "input", "output"
        source = np.arange(48, dtype=np.uint16).reshape(4, 4, 3) * 1000
        np.testing.assert_array_equal(model._run(source), source)

    def test_scene_thresholds_keep_their_original_scale(self):
        from src.utils.SceneDetect import SceneDetect
        from src.utils.Frame import Frame
        for method in ("mean", "mean_diff", "mean_segmented", "pyscenedetect"):
            detector = SceneDetect(sceneChangeMethod=method, sceneChangeSensitivity=4)
            result = []
            for level in (100, 101, 255):
                frame = Frame("onnx", 32, 32, "cpu", 0, False, "float32").set_frame_np(
                    self.np.full((32, 32, 3), level, self.np.uint8))
                result.append(bool(detector.detect(frame)))
            self.assertFalse(result[1], method)
            self.assertTrue(result[2], method)

    def test_resized_frame_uses_current_tensor_dimensions(self):
        from src.utils.Frame import Frame
        frame = Frame("pytorch", 4, 2, "cpu", 0, False, "float32").set_frame_np(
            self.np.full((2, 4, 3), 65535, self.np.uint16))
        frame.resize_frame(8, 4)
        tensor = frame.get_frame_tensor()
        self.assertEqual(tuple(tensor.shape), (1, 3, 4, 8))
        self.assertEqual(float(tensor.min()), 1.0)

    def test_known_tensorrt_fp16_models_fall_back_to_fp32(self):
        from src.pytorch.UpscaleTorch import _resolve_upscale_precision
        for name in (
            "PTH/AniSD-DC-DAT2-97500-2x.pth",
            "ONNX/AniSD-DC-DAT2-97500-fp32FO-2x.onnx",
            "PTH/AniToon-RPLKSRL-280K-2x.pth",
            "PTH/APISR-GRL-GAN-generator-4x.pth",
        ):
            self.assertEqual(_resolve_upscale_precision(name, "tensorrt", "float16"), "float32")
        self.assertEqual(
            _resolve_upscale_precision("PTH/Ani4K-Compact-35000-2x.pth", "tensorrt", "float16"),
            "float16",
        )

    def test_fp32_frame_roundtrip_preserves_all_65536_codes(self):
        from src.utils.Frame import Frame
        np = self.np
        source = np.arange(65536, dtype=np.uint16).reshape(256, 256, 1).repeat(3, axis=2)
        frame = Frame("pytorch", 256, 256, "cpu", 0, False, "float32").set_frame_bytes(source.tobytes())
        tensor = frame.get_frame_tensor()
        output = frame.get_dummy_frame().set_frame_tensor(tensor).get_frame_bytes()
        self.assertEqual(output, source.tobytes())

    def test_real_onnx_tiling_retains_4096_levels(self):
        import onnx
        from onnx import helper, TensorProto, numpy_helper
        from src.onnx.UpscaleONNX import UpscaleONNX
        np = self.np
        with tempfile.TemporaryDirectory(dir=Path(BACKEND).parent) as folder:
            path = Path(folder) / "2x_identity.onnx"
            graph = helper.make_graph(
                [helper.make_node("Resize", ["input", "", "scales"], ["output"], mode="nearest",
                                  coordinate_transformation_mode="asymmetric", nearest_mode="floor")],
                "rgb48", [helper.make_tensor_value_info("input", TensorProto.FLOAT, [1, 3, "h", "w"])],
                [helper.make_tensor_value_info("output", TensorProto.FLOAT, [1, 3, "oh", "ow"])],
                [numpy_helper.from_array(np.array([1, 1, 2, 2], np.float32), "scales")])
            model = helper.make_model(graph, opset_imports=[helper.make_opsetid("", 18)])
            model.ir_version = 9
            onnx.save(model, path)
            source = np.rint(np.linspace(0, 65535, 4096)).astype(np.uint16).reshape(64, 64, 1).repeat(3, axis=2)
            upscaler = UpscaleONNX(str(path), device="cpu", width=64, height=64, tilesize=16)
            output = np.frombuffer(upscaler(source), dtype=np.uint16).reshape(128, 128, 3)
            np.testing.assert_array_equal(output, source.repeat(2, axis=0).repeat(2, axis=1))
            self.assertEqual(np.unique(output[:, :, 0]).size, 4096)


if __name__ == "__main__":
    unittest.main()
