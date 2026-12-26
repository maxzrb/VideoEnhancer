import base64
import importlib.util
import json
import os
import subprocess
import tempfile
import pathlib
import unittest


SCRIPT = pathlib.Path(__file__).parents[1] / "embedded-tools" / "rve-segmented-backend.py"
SPEC = importlib.util.spec_from_file_location("rve_segmented_backend", SCRIPT)
MODULE = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(MODULE)


class SegmentedBackendContractTests(unittest.TestCase):
    @unittest.skipUnless(os.environ.get("VIDEOENHANCER_TEST_QUALITY_ROOT"), "需提供动漫镜头和 CLI")
    def test_direct_segment_filter_and_metadata(self):
        root = pathlib.Path(os.environ["VIDEOENHANCER_TEST_QUALITY_ROOT"])
        runtime = root / "runtime"
        ffmpeg = runtime / "bin/ffmpeg/ffmpeg.exe"
        ffprobe = ffmpeg.with_name("ffprobe.exe")
        with tempfile.TemporaryDirectory(dir=root) as folder:
            source = pathlib.Path(folder) / "源 片段.mp4"
            subprocess.run([ffmpeg, "-v", "error", "-r", "24000/1001", "-i", root / "inputs/sample3.mp4",
                            "-vf", "scale=256:144", "-frames:v", "7", "-c:v", "libx264", source], check=True)
            original = source.read_bytes()
            alias = source.with_name("同一文件.mp4")
            alias.hardlink_to(source)
            for output in (source, alias):
                blocked = subprocess.run([runtime / "videoenhancer.exe", "-i", source, "-backend", "rtxvsr",
                                          "-ffmpeg-settings", f'-c:v ffv1 "{output}" -y'],
                                         capture_output=True, encoding="utf-8", errors="replace")
                self.assertNotEqual(blocked.returncode, 0)
                self.assertIn("指向同一个视频", blocked.stdout + blocked.stderr)
                self.assertEqual(output.read_bytes(), original)
            for spans in ([(1, 7)], [(1, 3), (4, 7)]):
                with self.subTest(spans=spans):
                    output = pathlib.Path(folder) / "输出 片段.mkv"
                    segments = [dict(Start=start, End=end, Backend="ffmpeg", Model="lanczos",
                                     TargetWidth=512, TargetHeight=288) for start, end in spans]
                    payload = base64.b64encode(json.dumps(segments).encode()).decode()
                    settings = ('-map 0:v:0 -map_metadata 0:g -map_chapters 0 -c:v ffv1 -level 3 '
                                '-metadata title="动漫 混合片段" -metadata "comment=第 ""3"" 镜" '
                                f'-filter:v:0 "eq=contrast=1.0, drawbox=w=1:h=1" "{output}" -y')
                    subprocess.run([runtime / "videoenhancer.exe", "-i", source, "-backend", "cuda",
                                    "--segments-base64", payload, "--allow-mixed-segment-backends",
                                    "--ffmpeg-path", ffmpeg, "--ffprobe-path", ffprobe,
                                    "-ffmpeg-settings", settings], check=True, stdout=subprocess.DEVNULL)
                    data = json.loads(subprocess.check_output([ffprobe, "-v", "error", "-count_frames",
                                      "-select_streams", "V:0", "-show_entries",
                                      "stream=width,height,nb_read_frames,avg_frame_rate:format_tags=title,comment",
                                      "-of", "json", output]))
                    self.assertEqual(data["streams"][0], dict(width=512, height=288,
                                                             nb_read_frames="7", avg_frame_rate="24000/1001"))
                    self.assertEqual({k.lower(): v for k, v in data["format"]["tags"].items()},
                                     {"title": "动漫 混合片段", "comment": '第 "3" 镜'})

    @unittest.skipUnless(os.environ.get("VIDEOENHANCER_TEST_QUALITY_ROOT"), "需提供动漫镜头、Waifu2x 和 CLI")
    def test_fixed_scale_segments_preserve_display_ratio(self):
        root = pathlib.Path(os.environ["VIDEOENHANCER_TEST_QUALITY_ROOT"])
        runtime = root / "runtime"
        ffmpeg = runtime / "bin/ffmpeg/ffmpeg.exe"
        ffprobe = ffmpeg.with_name("ffprobe.exe")
        with tempfile.TemporaryDirectory(dir=root) as folder:
            source = pathlib.Path(folder) / "非方形像素.mp4"
            subprocess.run([ffmpeg, "-v", "error", "-r", "24", "-i", root / "inputs/sample3.mp4", "-vf",
                            "scale=240:144,setsar=16/15", "-frames:v", "6", "-c:v", "libx264", source], check=True)
            for mixed in (False, True):
                with self.subTest(mixed=mixed):
                    output = pathlib.Path(folder) / "分段.mkv"
                    segments = [dict(Start=1, End=3 if mixed else 6, Backend="ncnn", Model="Param-Bin/Waifu2x-2x")]
                    if mixed:
                        segments.append(dict(Start=4, End=6, Backend="ffmpeg", Model="lanczos",
                                             TargetWidth=480, TargetHeight=288))
                    payload = base64.b64encode(json.dumps(segments).encode()).decode()
                    subprocess.run([runtime / "videoenhancer.exe", "-i", source, "-backend", "ncnn",
                                    "--segments-base64", payload, "--allow-mixed-segment-backends",
                                    "--ffmpeg-path", ffmpeg, "--ffprobe-path", ffprobe,
                                    "-ffmpeg-settings", f'-c:v ffv1 -level 3 -pix_fmt gbrp16le "{output}" -y'],
                                   check=True, stdout=subprocess.DEVNULL)
                    info = subprocess.check_output([ffprobe, "-v", "error", "-count_frames", "-select_streams", "V:0",
                             "-show_entries", "stream=width,height,sample_aspect_ratio,display_aspect_ratio,nb_read_frames",
                             "-of", "json", output])
                    self.assertEqual(json.loads(info)["streams"][0], dict(width=480, height=288,
                                     sample_aspect_ratio="16:15", display_aspect_ratio="16:9", nb_read_frames="6"))

    @unittest.skipUnless(os.environ.get("VIDEOENHANCER_TEST_QUALITY_ROOT"), "需提供动漫镜头、AnimeSR 和 CLI")
    def test_repeated_animesr_segments_start_with_independent_history(self):
        root = pathlib.Path(os.environ["VIDEOENHANCER_TEST_QUALITY_ROOT"])
        runtime = root / "runtime"
        ffmpeg = runtime / "bin/ffmpeg/ffmpeg.exe"
        ffprobe = ffmpeg.with_name("ffprobe.exe")
        with tempfile.TemporaryDirectory(dir=root) as folder:
            source = pathlib.Path(folder) / "同一镜头重复两次.mkv"
            output = pathlib.Path(folder) / "两段超分.mkv"
            # 相同三帧重复两段，第二段不应借用第一段的尾帧或递归特征。
            subprocess.run([ffmpeg, "-v", "error", "-r", "24", "-i", root / "inputs/sample3.mp4",
                            "-vf", "scale=96:64:flags=area,setsar=1,trim=end_frame=3,loop=1:3:0,setpts=N/(24*TB)",
                            "-frames:v", "6", "-c:v", "ffv1", "-pix_fmt", "gbrp16le", source], check=True)
            segments = [dict(Start=start, End=start + 2, Backend="cuda", Model="PTH/AnimeSR-V2-4x")
                        for start in (1, 4)]
            payload = base64.b64encode(json.dumps(segments).encode()).decode()
            subprocess.run([runtime / "videoenhancer.exe", "-i", source, "-backend", "cuda", "-tile-size", "32",
                            "--segments-base64", payload, "--ffmpeg-path", ffmpeg, "--ffprobe-path", ffprobe,
                            "-ffmpeg-settings", f'-c:v ffv1 -level 3 -pix_fmt gbrp16le "{output}" -y'],
                           check=True, stdout=subprocess.DEVNULL)
            pixels = subprocess.check_output([ffmpeg, "-v", "error", "-i", output, "-f", "rawvideo",
                                              "-pix_fmt", "gbrp16le", "-"])
            size = 384 * 256 * 6
            self.assertEqual(len(pixels), size * 6)
            self.assertTrue(pixels[:size] != pixels[size:2 * size])
            for i in range(3):
                self.assertTrue(pixels[size * i:size * (i + 1)] == pixels[size * (i + 3):size * (i + 4)],
                                f"两段中第 {i + 1} 帧的像素不同")

    def test_contiguous_segments_with_same_output_size_are_valid(self):
        width, height = MODULE.validate_segments([
            {"start": 1, "end": 3, "backend": "ncnn", "model": "a", "scale": 2,
             "outputWidth": 640, "outputHeight": 360},
            {"start": 4, "end": 8, "backend": "cuda", "model": "b", "scale": 2,
             "outputWidth": 640, "outputHeight": 360},
        ], 8)
        self.assertEqual((width, height), (640, 360))

    def test_gap_or_duplicate_boundary_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "必须从第 4 帧开始"):
            MODULE.validate_segments([
                {"start": 1, "end": 3, "backend": "ncnn", "model": "a", "scale": 2,
                 "outputWidth": 640, "outputHeight": 360},
                {"start": 3, "end": 8, "backend": "ncnn", "model": "b", "scale": 2,
                 "outputWidth": 640, "outputHeight": 360},
            ], 8)

    def test_output_size_must_match_across_backends(self):
        with self.assertRaisesRegex(ValueError, "与全片 640x360 不一致"):
            MODULE.validate_segments([
                {"start": 1, "end": 3, "backend": "ncnn", "model": "a", "scale": 2,
                 "outputWidth": 640, "outputHeight": 360},
                {"start": 4, "end": 8, "backend": "cuda", "model": "b", "scale": 2,
                 "outputWidth": 1280, "outputHeight": 720},
            ], 8)

    def test_tile_size_and_rve_ncnn_path_are_available(self):
        segmented_source = SCRIPT.read_text(encoding="utf-8")
        image_source = (SCRIPT.parent / "rve-image-backend.py").read_text(encoding="utf-8")
        self.assertIn('parser.add_argument("--tile-size"', segmented_source)
        self.assertIn("use_rve_ncnn=backend == \"ncnn\"", segmented_source)
        self.assertIn("from src.ncnn.UpscaleNCNN import UpscaleNCNN", image_source)
        self.assertIn("def process_bytes", image_source)


if __name__ == "__main__":
    unittest.main()
