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
    @classmethod
    def setUpClass(cls):
        import numpy as np
        from src.utils import PixelFormat
        cls.np, cls.pixel = np, PixelFormat
        spec = importlib.util.spec_from_file_location("image_backend_rgb48", Path(BACKEND) / "rve-image-backend.py")
        cls.image = importlib.util.module_from_spec(spec)
        spec.loader.exec_module(cls.image)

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

    def test_ncnn_rife_compatibility_is_explicitly_eight_bit(self):
        np = self.np
        rgb48 = np.array([0, 257, 32768, 32896, 65535], dtype=np.uint16)
        rgb24 = self.pixel.to_uint8_compat(rgb48)
        np.testing.assert_array_equal(rgb24, np.array([0, 1, 128, 128, 255], dtype=np.uint8))
        restored = self.pixel.to_uint16(rgb24)
        np.testing.assert_array_equal(restored, np.array([0, 257, 32896, 32896, 65535], dtype=np.uint16))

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
