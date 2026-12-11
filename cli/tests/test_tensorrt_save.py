"""验证 TensorRT 保存只 trace 一次，避免小显存重复校验 OOM。"""
import ast
import contextlib
import gc
import types
import unittest
from pathlib import Path


CONVERTER = Path(__file__).resolve().parents[1] / "embedded-tools/convert_tensorrt.py"
HANDLER = Path(__file__).resolve().parents[1] / "third-party/RVE/high-bit-depth/src/pytorch/TensorRTHandler.py"


def load_save_torchscript():
    tree = ast.parse(CONVERTER.read_text(encoding="utf-8-sig"))
    function = next(
        node
        for node in tree.body
        if isinstance(node, ast.FunctionDef) and node.name == "save_torchscript"
    )
    events = {}

    class FakeJit:
        def trace(self, module, example, check_trace=True):
            events["trace"] = (module, example, check_trace)
            return "traced"

        def save(self, module, path):
            events["save"] = (module, path)

    class FakeCuda:
        @staticmethod
        def is_available():
            return True

        @staticmethod
        def empty_cache():
            events["empty_cache"] = True

    torch = types.SimpleNamespace(
        jit=FakeJit(),
        cuda=FakeCuda(),
        no_grad=contextlib.nullcontext,
    )
    namespace = {"gc": gc, "torch": torch}
    exec(
        compile(ast.Module(body=[function], type_ignores=[]), str(CONVERTER), "exec"),
        namespace,
    )
    return namespace["save_torchscript"], events


class TensorRtSaveTests(unittest.TestCase):
    def test_torchscript_save_disables_duplicate_trace_check(self):
        save_torchscript, events = load_save_torchscript()
        save_torchscript("module", "engine.engine", "example")
        self.assertEqual(events["trace"], ("module", "example", False))
        self.assertEqual(events["save"], ("traced", "engine.engine"))
        self.assertTrue(events["empty_cache"])

    def test_rve_handler_uses_single_trace_path(self):
        source = HANDLER.read_text(encoding="utf-8-sig")
        self.assertIn("check_trace=False", source)
        self.assertNotIn("torch_tensorrt.save(", source)
        self.assertNotIn("torch_tensorrt.save(", CONVERTER.read_text(encoding="utf-8-sig"))


if __name__ == "__main__":
    unittest.main()
