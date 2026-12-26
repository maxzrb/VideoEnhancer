"""在隔离运行目录验证模型归组、导入兼容性与真实输出尺寸。"""
import argparse
import base64
import hashlib
import json
import os
import shutil
import subprocess
import time
from pathlib import Path


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--runtime", required=True)
    parser.add_argument("--input", required=True, type=Path, help="至少含四帧画面的真实视频")
    parser.add_argument("--catalog-only", action="store_true")
    parser.add_argument("--tensorrt-grid-only", action="store_true", help="检查 DITN 分块尺寸对齐和跨画幅引擎复用")
    parser.add_argument("--image-batch-only", action="store_true", help="用同一模型批量放大不同尺寸的 RGB48 和透明图片")
    parser.add_argument("--onnx-alignment-only", action="store_true",
                        help="用 Adore、两款 Fallin 和两代 StarSample HQ 验证动态尺寸与固定窗口")
    parser.add_argument("--extra-only", action="store_true")
    parser.add_argument("--final-only", action="store_true")
    parser.add_argument("--scale-fix-only", action="store_true")
    args = parser.parse_args()
    runtime = Path(args.runtime).resolve()
    work = runtime.parent / "verification"
    work.mkdir(exist_ok=True)
    exe = runtime / "videoenhancer.exe"
    ffmpeg = runtime / "bin/ffmpeg/ffmpeg.exe"
    ffprobe = runtime / "bin/ffmpeg/ffprobe.exe"
    results = []
    environment = dict(os.environ, PYTHONUTF8="1")

    def run(name, arguments, expected=0, timeout=300):
        child = subprocess.run([str(exe), *map(str, arguments), "--ffmpeg-path", str(ffmpeg), "--ffprobe-path", str(ffprobe)],
                               cwd=work, env=environment, capture_output=True, encoding="utf-8", errors="replace", timeout=timeout)
        (work / (name + ".log")).write_text(child.stdout + "\n" + child.stderr, encoding="utf-8")
        assert child.returncode == expected, f"{name}: {child.returncode}, {(child.stdout + child.stderr)[-1500:]}"
        return child.stdout

    def record(name):
        results.append(name)
        suffix = next((tag for active, tag in (
            (args.tensorrt_grid_only, "-tensorrt-grid"), (args.image_batch_only, "-image-batch"), (args.onnx_alignment_only, "-onnx-alignment"), (args.catalog_only, "-catalog"), (args.scale_fix_only, "-scale-fix"),
            (args.final_only, "-final"), (args.extra_only, "-extra"),
        ) if active), "")
        result_name = f"results{suffix}.json"
        (work / result_name).write_text(json.dumps(results, ensure_ascii=False, indent=2), encoding="utf-8")
        print("PASS", name, flush=True)

    def probe(path):
        child = subprocess.run([str(ffprobe), "-v", "error", "-select_streams", "v:0", "-count_frames",
                                "-show_entries", "stream=width,height,nb_read_frames", "-of", "json", str(path)],
                               capture_output=True, encoding="utf-8", check=True)
        return json.loads(child.stdout)["streams"][0]

    def json_line(text):
        return json.loads(next(line for line in reversed(text.splitlines()) if line.startswith(("[", "{"))))

    if args.tensorrt_grid_only:
        # DITN 以 8 为步长。32 的内容加两侧各 10 个像素，实际窗口需要向上取整至 56。
        model = "PTH/AniScale2-DITN-i16-75K-2x"
        for width, height in ((98, 66), (144, 96)):
            tag = f"ditn-{width}x{height}"
            original = work / (tag + "-original.mkv")
            target = work / (tag + "-out.mkv")
            subprocess.run([ffmpeg, "-y", "-v", "error", "-i", args.input.resolve(), "-map", "0:V:0",
                            "-vf", f"scale={width}:{height}:flags=area,setsar=1", "-frames:v", "3",
                            "-c:v", "ffv1", "-pix_fmt", "gbrp16le", original], check=True)
            run(tag, ["-i", original, "-backend", "tensorrt", "-modelpath", model, "-tile-size", "32",
                      "-upscale-precision", "float32", "-ffmpeg-settings",
                      f'-c:v ffv1 -level 3 -pix_fmt gbrp16le "{target}" -y'], timeout=900)
            info = probe(target)
            assert (info["width"], info["height"], int(info["nb_read_frames"])) == (width*2, height*2, 3), info
            log = (work / (tag + ".log")).read_text("utf-8")
            assert "engine input 56x56" in log, log[-1200:]
            if width == 144:
                assert "复用已验证缓存" in log, log[-1200:]
            record("tensorrt-aligned-tile-" + tag)

    if args.image_batch_only or args.tensorrt_grid_only:
        import tempfile
        import cv2
        import numpy as np

        with tempfile.TemporaryDirectory(dir=work) as temp:
            root = Path(temp)
            capture = cv2.VideoCapture(str(args.input.resolve()))
            try:
                ok, frame = capture.read()
                assert ok
            finally:
                capture.release()
            # 同一张图在批首批尾各处理一次，中间穿插不同尺寸和透明度，核对结果与顺序无关。
            inputs = []
            sizes = ((98, 66), (80, 53), (67, 61), (98, 66))
            if args.tensorrt_grid_only:
                # 批首缩略图比双侧留边更窄，后续大图仍应沿用 56×56 引擎。
                sizes = ((16, 16), (98, 66), (144, 96), (16, 16))
            for i, size in enumerate(sizes):
                data = cv2.resize(frame, size, interpolation=cv2.INTER_AREA).astype(np.uint16) * 257
                if i != 1:
                    data = np.dstack((data, data[:, :, 1]))
                source = root / f"原画{i}.png"
                ok, encoded = cv2.imencode(".png", data)
                assert ok
                source.write_bytes(encoded.tobytes())
                inputs.append((source, data))
            failures = []
            backends = (
                ("cuda", "PTH/Ani4K-Compact-35000-2x", None),
                ("ncnn", "Param-Bin/Waifu2x-2x", "NCNN blobs "),
                ("onnx", "ONNX/AniSD-AC-G6i2a-Compact-72500-fp32-2x", "Loaded ONNX model with "),
            )
            if args.tensorrt_grid_only:
                backends = (("tensorrt", model, "Loaded prebuilt TensorRT engine:"),)
            for backend, model, marker in backends:
                target = root / backend
                name = "batch-" + backend
                options = ["--image-png", "-backend", backend, "-modelpath", model, "-tile-size", "32"]
                if backend == "tensorrt":
                    options.extend(("-upscale-precision", "float32"))
                run(name, [*(arg for file, _ in inputs for arg in ("--image-input", file)), "--image-output", target,
                           *options], timeout=900)
                log = (work / (name + ".log")).read_text("utf-8")
                if backend == "tensorrt":
                    assert "复用已验证缓存" in log and "engine input 56x56" in log, log[-1200:]
                if marker and log.count(marker) != 1:
                    failures.append((backend, log.count(marker)))
                outputs = sorted(target.glob("*.png"))
                assert len(outputs) == len(inputs)
                for path, (file, source) in zip(outputs, inputs):
                    output = cv2.imdecode(np.frombuffer(path.read_bytes(), np.uint8), cv2.IMREAD_UNCHANGED)
                    h, w, channels = source.shape
                    assert path.stem.startswith(file.stem + "-")
                    assert output.dtype == np.uint16 and output.shape == (2*h, 2*w, channels)
                    assert np.ptp(output[:, :, :3]) > 4096
                    if channels == 4:
                        expected = cv2.resize(source[:, :, 3], (2*w, 2*h), interpolation=cv2.INTER_LINEAR)
                        np.testing.assert_array_equal(output[:, :, 3], expected)
                assert outputs[0].read_bytes() == outputs[-1].read_bytes(), backend
                record(name + "-rgb48-and-alpha")
                if backend == "tensorrt":
                    # 单张图像小于两侧留边之和时，整幅放入独立的小窗口即可。
                    target = root / "single"
                    run("ditn-16x16", ["--image-input", inputs[0][0], "--image-output", target, *options], timeout=900)
                    single, = target.glob("*.png")
                    output = cv2.imdecode(np.frombuffer(single.read_bytes(), np.uint8), cv2.IMREAD_UNCHANGED)
                    assert output.shape == (32, 32, 4) and output.dtype == np.uint16
                    alpha = cv2.resize(inputs[0][1][:, :, 3], (32, 32), interpolation=cv2.INTER_LINEAR)
                    np.testing.assert_array_equal(output[:, :, 3], alpha)
                    record("tensorrt-tiny-single")
            assert not failures, f"异形图片批次应只加载一次权重，实测 {failures}"
            record("batch-single-load")
        return

    if args.onnx_alignment_only:
        # 这些发布文件在旧清单中记录为任意尺寸。按内容匹配，文件名不参与推断。
        constraints = {
            "532c1b30711c2bb7ea6ddf123fd219df87ca9816fbb8ddaaad5c1f311d5b7c44": ("adore", 4, 40),
            "487792c65406a6851a6bd48d5cbdcee75317fdc3e241f02fe7054936b9914d15": ("fallin-soft", 4, 40),
            "b19c5eafb1e91c4233cb091b4a062f9eeb1c05d2df9bdedd482b40e8e034eb81": ("fallin-strong", 4, 40),
            "b10cb249b75d55ed6ad0800ef825e750940582a72e219a2b2b781789381615e3": ("star-hq", 16, 0),
            "d8c20e44bdc7510c1bf7e23c315dfa46c4a720ca635d19d9ffc052defb988156": ("star3-fixed", 16, 0),
        }
        catalog_path = runtime / "models/User/model-catalog.json"
        original = catalog_path.read_bytes()
        stored = {m["sha256"].lower(): m for m in json.loads(original)["models"]}
        entries = json_line(run("alignment-catalog", ["--json", "--list-model-catalog", "-backend", "onnx"]))
        current = {m["contentSha256"].lower(): m for m in entries if m["source"] == "user"}
        ids = {}
        for digest, (name, multiple, minimum) in constraints.items():
            assert digest in current, f"缺少指定版本的 {name}"
            assert current[digest]["inputMultiple"] == multiple, current[digest]
            ids[name] = current[digest]["id"]
            copy = work / "未标注架构的权重.onnx"
            shutil.copyfile(runtime / "models" / stored[digest]["relativePath"], copy)
            inspected = json_line(run("inspect-" + name, ["--inspect-upscale-model", copy]))
            assert (inspected["scale"], inspected["inputMultiple"], inspected["minimumSize"]) == (2, multiple, minimum), inspected
            record("alignment-" + name)
        image = work / "tiny.png"
        video = work / "narrow-tail.mkv"
        for target, size, extra in ((image, "37:35", ["-frames:v", "1", "-pix_fmt", "rgb24"]),
                                    (video, "98:66", ["-frames:v", "4", "-c:v", "ffv1"])):
            subprocess.run([str(ffmpeg), "-y", "-v", "error", "-i", str(args.input.resolve()),
                            "-map", "0:v:0", "-vf", "scale=" + size + ":flags=area", *extra, str(target)], check=True)
        directory = work / "alignment-image"
        directory.mkdir(exist_ok=True)
        previous = {p: p.stat().st_mtime_ns for p in directory.glob("*.png")}
        run("tiny-onnx", ["--image-input", image, "--image-output", directory, "--image-png",
                          "-modelpath", ids["adore"], "-backend", "onnx"])
        outputs = [p for p in directory.glob("*.png") if p.stat().st_mtime_ns != previous.get(p)]
        assert len(outputs) == 1, outputs
        meta = probe(outputs[0])
        assert (meta["width"], meta["height"]) == (74, 70), meta
        record("onnx-tiny-reflect-and-crop")
        segments = [dict(Start=a, End=b, Backend="onnx", Model=ids[model], TargetWidth=196, TargetHeight=132)
                    for a, b, model in ((1, 2, "fallin-soft"), (3, 4, "fallin-strong"))]
        payload = base64.b64encode(json.dumps(segments).encode()).decode()
        output = work / "segmented-onnx.mkv"
        run("narrow-tail", ["-i", video, "-modelpath", ids["fallin-soft"], "-backend", "onnx", "-tile-size", "33",
                            "--segments-base64", payload, "-ffmpeg-settings", f'-c:v ffv1 -pix_fmt gbrp16le "{output}" -y'])
        meta = probe(output)
        assert (meta["width"], meta["height"], int(meta["nb_read_frames"])) == (196, 132, 4), meta
        record("onnx-two-segments-narrow-tail")
        assert catalog_path.read_bytes() == original, "处理任务不应重写用户清单"
        record("onnx-existing-catalog-unchanged")
        return

    # 短片与图片尺寸相同，避免重复推理验证无关路径。
    image = work / "source.png"
    video = work / "source.mkv"
    for output, extras in [(image, ["-frames:v", "1"]), (video, ["-frames:v", "4", "-c:v", "ffv1"])]:
        subprocess.run([str(ffmpeg), "-y", "-v", "error", "-i", str(args.input.resolve()),
                        "-map", "0:v:0", "-vf", "scale=96:64:flags=area", *extras, str(output)], check=True)
    assert int(probe(video)["nb_read_frames"]) == 4, "原片不足四帧"
    renamed = work / "renamed-weight.pth"
    shutil.copyfile(runtime / "models/PTH/realesr-animevideov3.pth", renamed)
    imported = json_line(run("import-renamed", ["--json", "--import-model", renamed]))[0]
    assert imported["success"], imported
    catalog = json_line(run("catalog-cuda", ["--json", "--list-model-catalog", "-backend", "cuda"]))
    builtin = next(item for item in catalog if item["id"] == "PTH/realesr-animevideov3")
    user = next(item for item in catalog if item["id"] == imported["id"])
    assert builtin["architectureGroup"] == user["architectureGroup"] == "Compact"
    assert builtin["scale"] == user["scale"] == 4
    assert user["contentSha256"].lower() == hashlib.sha256(renamed.read_bytes()).hexdigest()
    record("same-weight-renamed-import")
    catalog_file = runtime / "models/User/model-catalog.json"
    original = catalog_file.read_bytes()
    manifest = json.loads(original)
    entry = next(item for item in manifest["models"] if item["id"] == imported["id"])
    installed = runtime / "models" / entry["relativePath"]
    before = installed.stat()
    changed = time.time_ns()
    try:
        # 改最后写入时间模拟清除缓存，保留用户自己的安装时间和清单。
        os.utime(installed, ns=(before.st_atime_ns, changed - 4_000_000_000))
        cold = json_line(run("catalog-cold", ["--json", "--list-model-catalog", "-backend", "cuda"]))
        assert next(item for item in cold if item["id"] == imported["id"]) == user
        assert catalog_file.read_bytes() == original
        record("cold-import-digest-and-native-capabilities")

        if os.name == "nt":
            import msvcrt
            # 模拟另一个程序正在替换一份权重。目录仍能用，解锁后同一条目重新得到摘要。
            os.utime(installed, ns=(before.st_atime_ns, changed - 17_000_000_000))
            with installed.open("r+b") as busy:
                msvcrt.locking(busy.fileno(), msvcrt.LK_NBLCK, 1)
                try:
                    locked = json_line(run("catalog-busy", ["--json", "--list-model-catalog", "-backend", "cuda"]))
                    assert builtin in locked
                    assert not next(item for item in locked if item["id"] == imported["id"]).get("contentSha256")
                finally:
                    msvcrt.locking(busy.fileno(), msvcrt.LK_UNLCK, 1)
            recovered = json_line(run("catalog-retry", ["--json", "--list-model-catalog", "-backend", "cuda"]))
            assert user in recovered
            assert catalog_file.read_bytes() == original
            record("busy-weight-does-not-break-catalog")

        entry["scale"] = 2
        catalog_file.write_text(json.dumps(manifest, ensure_ascii=False), encoding="utf-8")
        saved_bytes = catalog_file.read_bytes()
        os.utime(installed, ns=(before.st_atime_ns, changed - 8_000_000_000))
        catalog = json_line(run("catalog-legacy-manual", ["--json", "--list-model-catalog", "-backend", "cuda"]))
        assert next(item for item in catalog if item["id"] == imported["id"])["scale"] == 4
        assert catalog_file.read_bytes() == saved_bytes
        record("legacy-manual-record-preserved-native-detected")
    finally:
        catalog_file.write_bytes(original)
        os.utime(installed, ns=(before.st_atime_ns, before.st_mtime_ns))
    if args.catalog_only:
        print(f"Verified {len(results)} catalog scenarios", flush=True)
        return
    base_video = ["-i", video, "-modelpath", "PTH/realesr-animevideov3", "-backend", "cuda"]
    settings = f'-c:v ffv1 "{work / "invalid.mkv"}" -y'
    error = run("reject-inference-override", [*base_video, "-scale", "2", "-ffmpeg-settings", settings], expected=2)
    record("fixed-weight-rejects-scale-override")
    run("reject-output-range", [*base_video, "-output-scale", "17", "-ffmpeg-settings", settings], expected=2)
    record("output-scale-range")

    def video_case(name, backend, model, target, native, extra=()):
        output = work / (name + ".mkv")
        arguments = ["-i", video, "-modelpath", model, "-backend", backend,
                     "-ffmpeg-settings", f'-c:v ffv1 "{output}" -y', *extra]
        if target:
            arguments += ["-output-scale", str(target)]
        run(name, arguments, timeout=600)
        metadata = probe(output)
        effective = target or native
        assert (metadata["width"], metadata["height"]) == (96 * effective, 64 * effective), metadata
        # RIFE 在相邻源帧间补一帧：四个源帧和三个间隙，共七帧。
        expected_frames = 7 if "-interp-factor" in extra else 4
        assert int(metadata["nb_read_frames"]) == expected_frames, metadata
        record(name)

    if args.scale_fix_only:
        for backend, model, target, native in (
            ("cuda", "PTH/realesr-animevideov3", 2, 4),
            ("tensorrt", "PTH/realesr-animevideov3", 2, 4),
            ("ncnn", "Param-Bin/RealESRGAN-AnimeVideoV3-2x", 1, 2),
            ("onnx", "ONNX/AniSD-AC-G6i2a-Compact-72500-fp32-2x", 3, 2),
            ("basicvsrpp", "BasicVSR++/basicvsr_plusplus_c64n7_8x1_600k_reds4_20210217-db622b2f", 2, 4),
            ("flashvsr", "FlashVSR", 2, 4),
            ("flashvsr", "FlashVSR", 3, 4),
        ):
            video_case(f"fix-{backend}-{target}", backend, model, target, native)
        interp = ["-interp-model", "Frame-Interpolation/RIFE/rife4.25.pkl", "-interp-backend", "cuda", "-interp-factor", "2"]
        for order in ("upscale-first", "interp-first"):
            video_case("fix-combined-" + order, "cuda", "PTH/realesr-animevideov3", 2, 4,
                [*interp, "-process-order", order])
        video_case("fix-cross-backend", "ncnn", "Param-Bin/RealESRGAN-AnimeVideoV3-2x", 3, 2, interp)
        for backend in ("cuda", "tensorrt"):
            output = work / ("fix-image-" + backend)
            output.mkdir(exist_ok=True)
            run(output.name, ["--image-input", image, "--image-output", output,
                "-modelpath", "PTH/realesr-animevideov3", "-backend", backend, "-output-scale", "2"])
            metadata = probe(next(output.glob("*.png")))
            assert (metadata["width"], metadata["height"]) == (192, 128), metadata
            record(output.name)
        engines = list((runtime / "models/Engine-Cache/TensorRT-Auto").rglob("*__scale-2*.engine"))
        assert engines, "缺少实际输出倍率为 2x 的 TRT Engine"
        record("fix-trt-cache-output-scale-2")
        print(f"Verified {len(results)} scale fix scenarios", flush=True)
        return

    if args.final_only:
        restoration = work / "renamed-restoration.pth"
        shutil.copyfile(runtime / "models/PTH/AniScale2-Refiner-10K-1x.pth", restoration)
        imported_restoration = json_line(run("import-restoration", ["--json", "--import-model", restoration]))[0]
        assert imported_restoration["success"], imported_restoration
        for backend in ("cuda", "tensorrt"):
            catalog = json_line(run("catalog-restoration-" + backend, ["--json", "--list-model-catalog", "-backend", backend]))
            entry = next(item for item in catalog if item["id"] == imported_restoration["id"])
            assert entry["architectureGroup"] == "Compact" and entry["scale"] == 1, entry
        record("imported-1x-restoration-visible-in-supported-backends")
        misleading_onnx = work / "misleading-4x.onnx"
        shutil.copyfile(runtime / "models/ONNX/AniSD-AC-G6i2a-Compact-72500-fp32-2x.onnx", misleading_onnx)
        inspected = json_line(run("inspect-misleading-onnx", ["--inspect-upscale-model", misleading_onnx]))
        assert inspected["scale"] == 2 and inspected["architecture"] == "Compact", inspected
        record("onnx-filename-does-not-override-native-scale")
        renamed_swinir = work / "renamed-transformer.onnx"
        shutil.copyfile(runtime / "models/ONNX/AniSD-AC-G6i2b-SwinIR-117500-240x320-fp32-2x.onnx", renamed_swinir)
        inspected = json_line(run("inspect-renamed-swinir", ["--inspect-upscale-model", renamed_swinir]))
        assert (inspected["architecture"], inspected["scale"], inspected["inputMultiple"]) == ("SwinIR", 2, 8), inspected
        record("onnx-swinir-graph-family")
        output = work / "video-existing-filter.mkv"
        run("video-existing-filter", [*base_video, "-output-scale", "3", "-ffmpeg-settings",
                                      f'-vf crop=64:48:0:0 -s 640x480 -c:v ffv1 "{output}" -y'])
        metadata = probe(output)
        assert (metadata["width"], metadata["height"]) == (288, 192), metadata
        record("existing-filter-then-final-target-scale")
        print(f"Verified {len(results)} final scenarios", flush=True)
        return

    if args.extra_only:
        renamed_ncnn = work / "renamed-ncnn"
        shutil.copytree(runtime / "models/Param-Bin/RealESRGAN-AnimeVideoV3-2x", renamed_ncnn, dirs_exist_ok=True)
        imported_ncnn = json_line(run("import-ncnn-renamed", ["--json", "--import-model", renamed_ncnn]))[0]
        assert imported_ncnn["success"], imported_ncnn
        ncnn_catalog = json_line(run("catalog-ncnn", ["--json", "--list-model-catalog", "-backend", "ncnn"]))
        entry = next(item for item in ncnn_catalog if item["id"] == imported_ncnn["id"])
        assert entry["architectureGroup"] == "Compact" and entry["scale"] == 2, entry
        record("ncnn-renamed-graph-import")
        video_case("ncnn-imported-2x-to-3x", "ncnn", imported_ncnn["id"], 3, 2)
        renamed_onnx = work / "renamed-graph.onnx"
        shutil.copyfile(runtime / "models/ONNX/AniSD-AC-G6i2a-Compact-72500-fp32-2x.onnx", renamed_onnx)
        inspected = json_line(run("inspect-renamed-onnx", ["--inspect-upscale-model", renamed_onnx]))
        assert inspected["architecture"] == "Compact" and inspected["scale"] == 2, inspected
        record("onnx-renamed-structure-and-scale")
        imported_onnx = json_line(run("import-onnx-renamed", ["--json", "--import-model", renamed_onnx]))[0]
        assert imported_onnx["success"], imported_onnx
        video_case("onnx-renamed-2x", "onnx", imported_onnx["id"], 0, 2)
        video_case("onnx-renamed-2x-to-3x", "onnx", imported_onnx["id"], 3, 2)
        video_case("restoration-tensorrt-1x-to-2x", "tensorrt", "PTH/AniScale2-Refiner-10K-1x", 2, 1)
        # 两种同后端顺序及跨后端均在结果进入下游前落实目标尺寸。
        interp = ["-interp-model", "Frame-Interpolation/RIFE/rife4.25.pkl", "-interp-backend", "cuda", "-interp-factor", "2"]
        for order in ("upscale-first", "interp-first"):
            video_case("combined-cuda-" + order, "cuda", "PTH/realesr-animevideov3", 3, 4,
                       [*interp, "-process-order", order])
        video_case("combined-ncnn-cuda", "ncnn", "Param-Bin/RealESRGAN-AnimeVideoV3-2x", 3, 2, interp)
        video_case("flashvsr-direct-2x", "flashvsr", "FlashVSR", 2, 4)
        text = (work / "flashvsr-direct-2x.log").read_text(encoding="utf-8")
        progress = next(line for line in text.splitlines() if line.startswith("FLASHVSR_PROCESS|"))
        assert progress.split("|")[3] == "2", progress
        assert "自动（由后端按设备选择）" in text, "FlashVSR 的自动精度不应被 CLI 改写"
        assert any(line in ("FLASHVSR_PRECISION|fp16", "FLASHVSR_PRECISION|fp32") for line in text.splitlines())
        print(f"Verified {len(results)} extra scenarios", flush=True)
        return

    for backend in ("cuda", "tensorrt"):
        for target in (0, 2, 3, 4):
            name = f"video-{backend}-{target or 'native'}"
            video_case(name, backend, "PTH/realesr-animevideov3", target, 4)
            directory = work / f"image-{backend}-{target or 'native'}"
            directory.mkdir(exist_ok=True)
            arguments = ["--image-input", image, "--image-output", directory,
                         "-modelpath", "PTH/realesr-animevideov3", "-backend", backend]
            if target:
                arguments += ["-output-scale", str(target)]
            run(directory.name, arguments, timeout=600)
            metadata = probe(next(directory.glob("*.png")))
            effective = target or 4
            assert (metadata["width"], metadata["height"]) == (96 * effective, 64 * effective), metadata
            record(directory.name)
    # 缓存按实际输出倍率隔离；低目标倍率应生成图内缩放的 Engine。
    engines = list((runtime / "models/Engine-Cache/TensorRT-Auto").rglob("*.engine"))
    assert engines and all(any(f"__scale-{scale}" in item.name for scale in (2, 3, 4)) for item in engines), [item.name for item in engines]
    record("tensorrt-cache-output-scale-isolated")
    video_case("ncnn-compiled-2x-to-3x", "ncnn", "Param-Bin/RealESRGAN-AnimeVideoV3-2x", 3, 2)
    video_case("onnx-fixed-2x-to-3x", "onnx", "ONNX/AniSD-AC-G6i2a-Compact-72500-fp32-2x", 3, 2)
    video_case("restoration-native-1x-to-2x", "cuda", "PTH/AniScale2-Refiner-10K-1x", 2, 1)
    # 专用时序后端也在写入编码器前调整目标尺寸。
    video_case("basicvsrpp-4x-to-2x", "basicvsrpp", "BasicVSR++/basicvsr_plusplus_c64n7_8x1_600k_reds4_20210217-db622b2f", 2, 4)
    print(f"Verified {len(results)} scenarios", flush=True)


if __name__ == "__main__":
    main()
