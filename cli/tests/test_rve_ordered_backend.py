import importlib.util
import os
import queue
import types
import unittest
from unittest.mock import patch
from pathlib import Path


SCRIPT = Path(__file__).parents[1] / "embedded-tools" / "rve-ordered-backend.py"
SPEC = importlib.util.spec_from_file_location("rve_ordered_backend", SCRIPT)
ORDERED = importlib.util.module_from_spec(SPEC)
assert SPEC.loader is not None
SPEC.loader.exec_module(ORDERED)


class DummyFrame:
    def __init__(self, width, height, payload, hdr_mode=False):
        self.width = width
        self.height = height
        self.hdr_mode = hdr_mode
        self.backend = "ncnn"
        self.device = "cpu"
        self.gpu_id = 0
        self.dtype = "auto"
        self._bytes = payload

    def set_frame_bytes(self, payload):
        self._bytes = payload
        return self

    def get_frame_bytes(self):
        return self._bytes

    def get_dummy_frame(self):
        return DummyFrame(self.width, self.height, b"", self.hdr_mode)

    def clone(self):
        return DummyFrame(self.width, self.height, self._bytes, self.hdr_mode)

    def resize_frame(self, width, height):
        bytes_per_pixel = 6
        self.width = width
        self.height = height
        self._bytes = bytes(width * height * bytes_per_pixel)
        return self


class DummyInfo:
    def __init__(self):
        self.stopped = False
        self.preview = []
        self.rendered = []

    def get_is_paused(self):
        return False

    def stopWriting(self):
        self.stopped = True

    def setPreviewFrame(self, payload):
        self.preview.append(payload)

    def setFramesRendered(self, value):
        self.rendered.append(value)


class DummyReadBuffer:
    def __init__(self, frames):
        self.frames = list(frames)
        self.readQueue = queue.Queue()
        self.closed = False

    def get(self):
        return self.frames.pop(0)

    def close(self):
        self.closed = True


class DummyWriteBuffer:
    def __init__(self):
        self.writeQueue = queue.Queue()


def patched_render_class():
    module = types.SimpleNamespace()

    class SetupSceneDetect:
        def __init__(self, width, height):
            self.size = (width, height)

    class Render:
        def __init__(self):
            pass

        def setupInterpolate(self):
            self.setup_size = (self.width, self.height)
            self.sceneDetect = module.SceneDetect(width=self.width, height=self.height)

    module.Render = Render
    module.SceneDetect = SetupSceneDetect
    ORDERED._patch_render(module)
    return Render


def make_render(interpolate_result="frame", upscale_error=None):
    render_type = patched_render_class()
    render = render_type()
    source = DummyFrame(2, 1, bytes(12))
    render.width = 2
    render.height = 1
    render.modelScale = 2
    render.upscaleTimes = 2
    render.hdr_mode = False
    render.interpolateModel = "rife"
    render.upscaleModel = "2x"
    render.override_upscale_scale = None
    render.ceilInterpolateFactor = 2
    render.extraRestorationModels = []
    render.informationHandler = DummyInfo()
    render.readBuffer = DummyReadBuffer([source, None])
    render.writeBuffer = DummyWriteBuffer()
    calls = {}

    class SceneDetect:
        def detect(self, frame):
            calls["scene_size"] = (frame.width, frame.height)
            return True

    render.sceneDetect = SceneDetect()

    def upscale(frame):
        if upscale_error is not None:
            raise upscale_error
        # 模拟 NCNN：字节已放大，但 Frame 元数据仍是源尺寸。
        return DummyFrame(frame.width, frame.height, bytes(48))

    def interpolate(img1, transition):
        calls["interp_size"] = (img1.width, img1.height)
        calls["transition"] = transition
        if interpolate_result is None:
            return None
        return [DummyFrame(4, 2, b"i" * 48)]

    render.upscaleOption = upscale
    render.interpolateOption = interpolate
    return render, calls, source


class OrderedBackendTests(unittest.TestCase):
    def test_three_frame_model_keeps_the_current_frame_in_both_orders(self):
        from unittest.mock import patch
        for order in ("interp-first", "upscale-first"):
            with self.subTest(order=order), patch.dict(os.environ, VIDEOENHANCER_PROCESS_ORDER=order):
                render, _, _ = make_render()
                render.readBuffer = DummyReadBuffer([
                    DummyFrame(2, 1, bytes([code]) * 12) for code in (11, 22, 33)
                ] + [None])
                seen = []

                def upscale(frame, *, previous, following):
                    seen.append(tuple(item.get_frame_bytes()[0] for item in (previous, frame, following)))
                    return DummyFrame(4, 2, frame.get_frame_bytes() * 4)

                render.sceneDetect.detect = lambda frame: False
                upscale.uses_temporal_window = True
                render.upscaleOption = ORDERED._PrecisionAlignedUpscaler(upscale)
                render.interpolateOption = lambda img1, transition: iter(())
                render.render()
                self.assertIsNone(render._videoenhancer_render_error)
                self.assertEqual([(11, 11, 22), (11, 22, 33), (22, 33, 33)], seen)
                self.assertEqual([bytes([i]) * 48 for i in (11, 22, 33)] + [None],
                                 self._drain(render.writeBuffer.writeQueue))

    def test_single_frame_and_cut_stay_with_the_center_frame(self):
        one = iter([("A", True, {})])
        self.assertEqual([("A", True, {"previous": "A", "following": "A"})],
                         list(ORDERED._with_neighbors(one)))
        frames = iter([("A", False, {}), ("B", True, {}), ("C", False, {})])
        self.assertEqual([
            ("A", False, {"previous": "A", "following": "A"}),
            ("B", True, {"previous": "B", "following": "C"}),
            ("C", False, {"previous": "B", "following": "C"}),
        ], list(ORDERED._with_neighbors(frames)))

    def test_interp_first_repeated_transition_frame_is_not_upscaled_twice(self):
        from unittest.mock import patch
        with patch.dict(os.environ, VIDEOENHANCER_PROCESS_ORDER="interp-first"):
            render, _, source = make_render()
            render.interpolateOption = lambda img1, transition: iter((img1, img1))
            seen = []

            def upscale(frame):
                seen.append((frame.width, frame.height))
                frame.width, frame.height = 4, 2
                return frame.set_frame_bytes(bytes(48))

            render.upscaleOption = upscale
            render.render()
            self.assertIsNone(render._videoenhancer_render_error)
            self.assertEqual(seen, [(2, 1)] * 3)
            self.assertEqual((source.width, source.height), (2, 1))

    def test_single_upscale_loads_once_and_pause_still_releases_it(self):
        events = []

        class Option:
            def hotUnload(self):
                events.append("unload")

            def hotReload(self):
                events.append("load")

        class Render:
            def __init__(self, **kwargs):
                self.setupUpscale()
                self.upscaleOption.hotUnload()
                self.upscaleOption.hotReload()

            def setupUpscale(self):
                events.append("load")
                self.upscaleOption = Option()

            def setupInterpolate(self):
                pass

        ORDERED._patch_render(types.SimpleNamespace(Render=Render))
        for options in ({}, {"interpolateModel": "RIFE"}, {"extraRestorationModels": ["denoise"]}):
            with self.subTest(options=options):
                events.clear()
                render = Render(upscaleModel="SR", **options)
                expected = ["load", "unload", "load"] if options else ["load"]
                self.assertEqual(events, expected)
                render.upscaleOption.hotUnload()
                render.upscaleOption.hotReload()
                self.assertEqual(events, expected + ["unload", "load"])

    def test_combined_models_receive_independent_precisions_without_two_processes(self):
        previous = {
            name: os.environ.get(name)
            for name in (
                "VIDEOENHANCER_PROCESS_ORDER",
                "VIDEOENHANCER_UPSCALE_PRECISION",
                "VIDEOENHANCER_INTERP_PRECISION",
            )
        }
        os.environ["VIDEOENHANCER_PROCESS_ORDER"] = "upscale-first"
        os.environ["VIDEOENHANCER_UPSCALE_PRECISION"] = "float16"
        os.environ["VIDEOENHANCER_INTERP_PRECISION"] = "float32"
        try:
            module = types.SimpleNamespace(SceneDetect=lambda **kwargs: object())

            class Option:
                dtype = None

            class Render:
                def __init__(self, precision="auto"):
                    self.initial_precision = precision
                    self.precision = precision
                    self.width = 32
                    self.height = 24
                    self.upscaleTimes = 2
                    self.setupUpscale()
                    self.setupInterpolate()

                def setupUpscale(self):
                    self.upscale_setup_precision = self.precision
                    self.upscaleOption = Option()

                def setupInterpolate(self):
                    self.interp_setup_precision = self.precision
                    self.interpolateOption = Option()

                def render(self):
                    raise AssertionError("原生顺序不应在先超后补模式使用")

            module.Render = Render
            ORDERED._patch_render(module)
            render = Render(precision="auto")

            self.assertEqual("float16", render.initial_precision)
            self.assertEqual("float16", render.upscale_setup_precision)
            self.assertEqual("float32", render.interp_setup_precision)
            self.assertIsInstance(render.upscaleOption, ORDERED._PrecisionAlignedUpscaler)
        finally:
            for name, value in previous.items():
                if value is None:
                    os.environ.pop(name, None)
                else:
                    os.environ[name] = value

    def test_interp_first_uses_frame_pipeline_and_interp_input_precision(self):
        previous = {
            name: os.environ.get(name)
            for name in (
                "VIDEOENHANCER_PROCESS_ORDER",
                "VIDEOENHANCER_UPSCALE_PRECISION",
                "VIDEOENHANCER_INTERP_PRECISION",
            )
        }
        os.environ["VIDEOENHANCER_PROCESS_ORDER"] = "interp-first"
        os.environ["VIDEOENHANCER_UPSCALE_PRECISION"] = "float16"
        os.environ["VIDEOENHANCER_INTERP_PRECISION"] = "float32"
        try:
            module = types.SimpleNamespace(SceneDetect=lambda **kwargs: object())

            class Option:
                dtype = None

            class Render:
                def __init__(self, precision="auto"):
                    self.initial_precision = precision
                    self.precision = precision
                    self.width = 32
                    self.height = 24
                    self.upscaleTimes = 2
                    self.setupUpscale()
                    self.setupInterpolate()

                def setupUpscale(self):
                    self.upscale_setup_precision = self.precision
                    self.upscaleOption = Option()

                def setupInterpolate(self):
                    self.interp_setup_precision = self.precision
                    self.interpolateOption = Option()

                def render(self):
                    return "native"

            original_render = Render.render
            module.Render = Render
            ORDERED._patch_render(module)
            render = Render(precision="auto")

            self.assertEqual("float32", render.initial_precision)
            self.assertEqual("float16", render.upscale_setup_precision)
            self.assertEqual("float32", render.interp_setup_precision)
            self.assertIsNot(Render.render, original_render)
        finally:
            for name, value in previous.items():
                if value is None:
                    os.environ.pop(name, None)
                else:
                    os.environ[name] = value

    def test_ncnn_metadata_is_fixed_before_interpolation(self):
        render, calls, _ = make_render()
        render.render()

        self.assertEqual((2, 1), calls["scene_size"])
        self.assertEqual((4, 2), calls["interp_size"])
        self.assertTrue(calls["transition"])
        self.assertTrue(render.informationHandler.stopped)
        self.assertIsNone(render._videoenhancer_render_error)
        self.assertEqual([b"i" * 48, bytes(48), None], self._drain(render.writeBuffer.writeQueue))

    def test_both_orders_report_each_frame_once(self):
        for order in ("upscale-first", "interp-first"):
            with self.subTest(order=order), patch.dict(os.environ, VIDEOENHANCER_PROCESS_ORDER=order):
                render, _, _ = make_render()
                render.upscaleModel = None
                render.ceilInterpolateFactor = 3
                render.readBuffer = DummyReadBuffer([DummyFrame(2, 1, bytes([n]) * 12) for n in b"ad"] + [None])
                def interpolate(img1, transition):
                    if img1.get_frame_bytes()[0] != ord("a"):
                        yield DummyFrame(2, 1, b"b" * 12)
                        yield DummyFrame(2, 1, b"c" * 12)
                render.interpolateOption = interpolate
                render.render()
                self.assertIsNone(render._videoenhancer_render_error)
                self.assertEqual(self._drain(render.writeBuffer.writeQueue), [bytes([n]) * 12 for n in b"abcd"] + [None])
                self.assertEqual(render.informationHandler.rendered, [0, 1, 2, 3])

    def test_raw_bytes_are_wrapped_in_frame(self):
        render, _, source = make_render()
        frame = ORDERED._normalise_upscaled_frame(render, source, bytes(48))

        self.assertIsInstance(frame, DummyFrame)
        self.assertEqual((4, 2), (frame.width, frame.height))
        self.assertEqual(bytes(48), frame.get_frame_bytes())

    def test_missing_interpolated_first_frame_does_not_end_render(self):
        render, _, _ = make_render(interpolate_result=None)
        render.render()

        self.assertIsNone(render._videoenhancer_render_error)
        self.assertEqual([bytes(48), None], self._drain(render.writeBuffer.writeQueue))

    def test_render_error_is_recorded_and_unblocks_pipeline(self):
        render, _, _ = make_render(upscale_error=RuntimeError("upscale failed"))
        render.render()

        self.assertIsInstance(render._videoenhancer_render_error, RuntimeError)
        self.assertTrue(render.informationHandler.stopped)
        self.assertTrue(render.readBuffer.closed)
        self.assertEqual([None], self._drain(render.writeBuffer.writeQueue))

    def test_setup_splits_interpolator_and_scene_detector_sizes(self):
        render_type = patched_render_class()
        render = render_type()
        render.width = 1920
        render.height = 1080
        render.upscaleTimes = 2

        render.setupInterpolate()

        self.assertEqual((3840, 2160), render.setup_size)
        self.assertEqual((1920, 1080), render.sceneDetect.size)
        self.assertEqual((1920, 1080), (render.width, render.height))

    def test_hdr_payload_uses_six_bytes_per_pixel(self):
        render, _, source = make_render()
        render.hdr_mode = True
        source.hdr_mode = True
        frame = ORDERED._normalise_upscaled_frame(render, source, bytes(48))
        self.assertEqual((4, 2), (frame.width, frame.height))

        with self.assertRaisesRegex(ValueError, "expected 48"):
            ORDERED._normalise_upscaled_frame(render, source, bytes(24))

    @staticmethod
    def _drain(target):
        result = []
        while not target.empty():
            result.append(target.get_nowait())
        return result


@unittest.skipUnless(os.environ.get("VIDEOENHANCER_TEST_LONG_ROOT"), "需提供 14 帧动漫片段和隔离运行目录")
class LongInterpolationTests(unittest.TestCase):
    def test_repeated_shot_preserves_every_original_rgb48_frame(self):
        import subprocess
        import tempfile

        root = Path(os.environ["VIDEOENHANCER_TEST_LONG_ROOT"]).resolve()
        runtime = root / "runtime"
        ffmpeg = runtime / "bin/ffmpeg/ffmpeg.exe"

        def fingerprints(path):
            # 16:9 的样片按 320×192 存储后，像素宽高比必须是 16:15，不能先拉伸再缩回。
            ratio = subprocess.check_output([ffmpeg.with_name("ffprobe.exe"), "-v", "error", "-select_streams", "V:0",
                                             "-show_entries", "stream=sample_aspect_ratio,display_aspect_ratio",
                                             "-of", "csv=p=0", path], text=True).strip()
            self.assertEqual(ratio, "16:15,16:9")
            # 逐帧核对原片的 16 位通道，避免把整部视频同时展开到内存。
            output = subprocess.check_output([ffmpeg, "-v", "error", "-i", path, "-map", "0:V:0",
                                              "-pix_fmt", "gbrp16le", "-f", "framehash", "-hash", "sha256", "-"])
            return [line.rsplit(b",", 1)[-1].strip() for line in output.splitlines() if not line.startswith(b"#")]

        with tempfile.TemporaryDirectory(dir=root) as folder:
            source = Path(folder) / "原画.mkv"
            subprocess.run([ffmpeg, "-v", "error", "-stream_loop", "79", "-r", "24", "-i", root / "inputs/sample3.mp4",
                            "-map", "0:V:0", "-frames:v", "1120", "-vf", "scale=320:192:flags=area",
                            "-c:v", "ffv1", "-pix_fmt", "gbrp16le", source], check=True)
            originals = fingerprints(source)
            self.assertEqual(len(originals), 1120)
            self.assertGreater(len(set(originals)), 1)
            for backend, model in (("ncnn", "RIFE/rife-v4.6"), ("cuda", "GMFSS/GMFSS-Fortuna-Union"),
                                   ("cuda", "GIMM-VFI/GIMM-VFI-R")):
                with self.subTest(model=model):
                    output = Path(folder) / (Path(model).name + ".mkv")
                    args = [runtime / "videoenhancer.exe", "-i", source, "-no-upscale", "-backend", backend,
                            "-interp-backend", backend, "-interp-model", model, "-interp-factor", "2",
                            "-scene-threshold", "4", "--ffmpeg-path", ffmpeg,
                            "--ffprobe-path", ffmpeg.with_name("ffprobe.exe"),
                            "-ffmpeg-settings", f'-c:v ffv1 -level 3 -pix_fmt gbrp16le "{output}" -y']
                    subprocess.run(args, cwd=folder, check=True)
                    rendered = fingerprints(output)
                    self.assertEqual(len(rendered), 2 * len(originals) - 1)
                    self.assertGreater(len(set(rendered[1::2])), 1)
                    for i, frame in enumerate(originals):
                        self.assertEqual(rendered[2 * i], frame, f"{model} 第 {i + 1} 张原画发生变化")
                    print(f"PASS {model} {len(originals)} original frames, {len(rendered)} total", flush=True)


if __name__ == "__main__":
    unittest.main()

