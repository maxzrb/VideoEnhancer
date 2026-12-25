"""验证 TensorRT 保存只 trace 一次，避免小显存重复校验 OOM。"""
import ast
import contextlib
import gc
import os
import sys
import tempfile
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

        def save(self, module, stream):
            events["save"] = module
            stream.write(b"engine")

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
    namespace = {"gc": gc, "torch": torch, "os": os, "tempfile": tempfile}
    exec(
        compile(ast.Module(body=[function], type_ignores=[]), str(CONVERTER), "exec"),
        namespace,
    )
    return namespace["save_torchscript"], events


class TensorRtSaveTests(unittest.TestCase):
    def test_handler_preserves_source_files_and_existing_engines(self):
        tree = ast.parse(HANDLER.read_text(encoding="utf-8-sig"))
        handler = next(node for node in tree.body if isinstance(node, ast.ClassDef)
                       and node.name == "TorchTensorRTHandler")
        runtime = types.SimpleNamespace(__version__="test")
        namespace = {"os": os, "sys": sys, "log": lambda _: None, "__version__": "test",
                     "trt": runtime, "torch_tensorrt": runtime}
        # 只构造处理器，类型标注延迟求值，无需安装 CUDA 和 PyTorch。
        import __future__
        exec(compile(ast.Module(body=[handler], type_ignores=[]), str(HANDLER), "exec",
                     flags=__future__.annotations.compiler_flag), namespace)
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            names = ("模型-TensorRT.pth", "TensorRT 文档.txt", "old-tensorrt.engine",
                     "other-tensorrt.onnx", "model.pth")
            for name in names:
                (root / name).write_text(name, encoding="utf-8")
            namespace["TorchTensorRTHandler"](folder)
            self.assertEqual({p.name: p.read_text(encoding="utf-8") for p in root.iterdir()},
                             {name: name for name in names})

    def test_torchscript_save_disables_duplicate_trace_check(self):
        save_torchscript, events = load_save_torchscript()
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder) / "超分 模型.engine"
            save_torchscript("module", str(path), "example")
            self.assertEqual(path.read_bytes(), b"engine")
            self.assertEqual(list(path.parent.iterdir()), [path])
        self.assertEqual(events["trace"], ("module", "example", False))
        self.assertEqual(events["save"], "traced")
        self.assertTrue(events["empty_cache"])

    def test_rve_handler_uses_single_trace_path(self):
        source = HANDLER.read_text(encoding="utf-8-sig")
        self.assertIn("check_trace=False", source)
        self.assertNotIn("torch_tensorrt.save(", source)
        self.assertNotIn("torch_tensorrt.save(", CONVERTER.read_text(encoding="utf-8-sig"))


if __name__ == "__main__":
    unittest.main()
