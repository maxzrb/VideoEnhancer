import json
import unittest
from pathlib import Path


MANIFEST = Path(__file__).resolve().parents[1] / "model-capabilities.json"
PROGRAM_SOURCE = Path(__file__).resolve().parents[1] / "Program.cs"
PLUGIN_ROOT = Path(__file__).resolve().parents[2] / "VideoEnhancerPlugin"
QUEUE_HOOK_SOURCE = Path(__file__).resolve().parents[2] / "VideoEnhancerPlugin" / "QueueHook.vb"


class ModelCapabilityManifestTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.document = json.loads(MANIFEST.read_text(encoding="utf-8"))
        cls.models = cls.document["models"]

    def test_manifest_is_unique_and_valid(self):
        self.assertEqual(1, self.document["schemaVersion"])
        self.assertEqual(98, len(self.models))
        names = [item["model"].casefold() for item in self.models]
        self.assertEqual(len(names), len(set(names)))
        for item in self.models:
            self.assertGreaterEqual(item["scale"], 1)
            self.assertTrue(item["architecture"])
            self.assertTrue(item["backends"])
            self.assertGreaterEqual(item.get("inputMultiple", 1), 1)

    def test_backend_coverage_matches_release_matrix(self):
        expected = {
            "ncnn": 21,
            "cuda": 47,
            "tensorrt": 69,
            "onnx": 28,
            "flashvsr": 1,
            "basicvsrpp": 1,
        }
        actual = {
            backend: sum(backend in item["backends"] for item in self.models)
            for backend in expected
        }
        self.assertEqual(expected, actual)

    def test_onnx_candidates_keep_onnx_runtime_and_allow_tensorrt(self):
        for item in self.models:
            if item["model"].startswith("ONNX/"):
                self.assertEqual({"onnx", "tensorrt"}, set(item["backends"]))

    def test_empirical_input_constraints_are_recorded(self):
        constrained = {
            item["model"]: item.get("inputMultiple", 1)
            for item in self.models
            if item.get("inputMultiple", 1) > 1
        }
        expected = {
            "ONNX/RealHatGAN-JP-Illustration-2x-fix1": 16,
            "ONNX/RealHatGAN-JP-Illustration-4x-fix1": 16,
            "ONNX/RealHatGAN-Universal-Illustration-2x-fix1": 16,
            "ONNX/RealHatGAN-x1-jp-Illustration-fix-only": 16,
            "PTH/AnimeSR-V2-4x": 4,
            "PTH/AniScale2-DITN-i16-75K-2x": 8,
            "PTH/AniSD-AC-CRAFT-92500-2x": 16,
            "PTH/AniSD-DC-CRAFT-127500-2x": 16,
            "PTH/AniScale2-ESRGAN-i16-110K-2x": 4,
            "PTH/AniScale2-ESRGAN-Lite-i16-165K-2x": 4,
            "PTH/APISR-RRDB-GAN-generator-2x": 4,
            "PTH/RealESRGAN_x2plus": 4,
        }
        for variant in ("AC-G6i2b-SwinIR-117500", "G6i1-SwinIR-165K"):
            for shape in ("240x320", "320x448", "480x320"):
                expected[f"ONNX/AniSD-{variant}-{shape}-fp32-2x"] = 8
        self.assertEqual(expected, constrained)

    def test_onnx_manual_tiling_is_available_end_to_end(self):
        program = PROGRAM_SOURCE.read_text(encoding="utf-8-sig")
        panel_paths = [PLUGIN_ROOT / "PluginPanel.vb"]
        panel_paths.extend(sorted((PLUGIN_ROOT / "Pages").glob("PluginPanel.*Page.vb")))
        plugin = "\n".join(
            path.read_text(encoding="utf-8-sig") for path in panel_paths
        )
        queue_hook = QUEUE_HOOK_SOURCE.read_text(encoding="utf-8-sig") + (
            PLUGIN_ROOT / "QueueCommandBuilder.vb"
        ).read_text(encoding="utf-8-sig")
        self.assertIn('backend is ("ncnn" or "cuda" or "tensorrt" or "onnx")', program)
        self.assertIn('o.Backend is not ("ncnn" or "cuda" or "tensorrt" or "onnx")', program)
        self.assertIn('Case "ncnn", "cuda", "tensorrt", "onnx"', queue_hook)
        self.assertIn('AndAlso SupportsTileSize(backend)', queue_hook)
        self.assertIn('_cmbTileSize.Enabled = _config.Enabled AndAlso _config.UpscaleEnabled AndAlso QueueCommandBuilder.SupportsTileSize(_config.Backend)', plugin)
        self.assertIn('args.Add("-tile-size")', plugin)
        self.assertIn('start.ArgumentList.Add("--tile-size")', program)
        self.assertIn('sb.Append(" -tile-size ")', queue_hook)

    def test_known_fp16_unstable_models_force_fp32(self):
        program = PROGRAM_SOURCE.read_text(encoding="utf-8-sig")
        self.assertIn('@"SwinIR|GRL|DAT2|AniToon-RPLKSRL"', program)
        self.assertIn('@"GRL|DAT2|AniToon-RPLKSRL"', program)


if __name__ == "__main__":
    unittest.main()
