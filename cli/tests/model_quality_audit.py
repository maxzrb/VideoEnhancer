"""用固定参考帧检查真实 CLI 的超分和补帧质量，复用 RGB48 矩阵的命令及工具链。"""

import argparse
import csv
from functools import lru_cache
import hashlib
import json
from pathlib import Path
import re
import subprocess
import time

import cv2
import numpy as np

from high_bit_depth_matrix import capture, command, model_size


# AniDoc 官方示例的原片作为参考，不随项目分发媒体。固定样例避免误用网络转码版本。
SAMPLES = {
    "sample1.mp4": "a54391f0fa7f6d24fb0a753950606cde005964ff46ad798b9731287f94e128dd",
    "sample2.mp4": "8d680900879db97048cda5e88fd567b8c44636ee889f8de42adf20f2d45fb930",
    "sample3.mp4": "d7c3d854d621b07fdc56edaf215ba3b008739895443b5f126cc240888d809ea1",
    "sample4.mp4": "525c93ca2f0f2ce520025378903f82bb87c3479c0410914a1ef3ba35dda3b3f3",
}
SCENES = ("line", "bleed", "texture", "noise")


def clip(folder, name, w, h, count):
    path = folder / name
    if hashlib.sha256(path.read_bytes()).hexdigest() != SAMPLES[name]:
        raise ValueError("样例 SHA-256 不符：" + name)
    capture = cv2.VideoCapture(str(path))
    frames = []
    try:
        for _ in range(count):
            ok, frame = capture.read()
            if not ok:
                raise ValueError("原片帧数不足：" + name)
            # 静态 ONNX 有横、竖两种输入比例，先按比例居中裁剪。
            height, width = frame.shape[:2]
            ratio = min(width / w, height / h)
            x, y = int((width - ratio * w) / 2), int((height - ratio * h) / 2)
            frames.append(cv2.resize(frame[y:height-y, x:width-x], (w, h),
                                     interpolation=cv2.INTER_AREA))
    finally:
        capture.release()
    return frames


def compress(frame, q):
    ok, packet = cv2.imencode(".jpg", frame, [cv2.IMWRITE_JPEG_QUALITY, q])
    if not ok:
        raise RuntimeError("生成压缩样例失败")
    return cv2.imdecode(packet, cv2.IMREAD_COLOR)


@lru_cache(maxsize=2)
def reference_frames(folder, w, h, interpolation, motion_clip="sample3.mp4"):
    if interpolation:
        # 连续镜头抽掉六个中间帧，逐帧对照原片。
        result = clip(folder, motion_clip, w, h, 13)
        return result[::2], result

    # 每组四帧。保留两段干净画面，对另两段分别叠加色渗与压缩、暗部噪声与压缩。
    rng = np.random.default_rng(142)
    frames, references = [], []
    for scene, index in zip(SCENES, (1, 3, 2, 4)):
        for clean in clip(folder, f"sample{index}.mp4", w*4, h*4, 4):
            low = cv2.resize(clean, (w, h), interpolation=cv2.INTER_AREA)
            if scene == "bleed":
                yuv = cv2.cvtColor(low, cv2.COLOR_BGR2YCrCb)
                yuv[:, :, 1:] = cv2.GaussianBlur(yuv[:, :, 1:], (9, 3), 2.4)
                low = compress(cv2.cvtColor(yuv, cv2.COLOR_YCrCb2BGR), 48)
            elif scene == "noise":
                low = compress(np.clip(low + rng.normal(0, 9, low.shape), 0, 255).astype(np.uint8), 55)
            frames.append(low)
            references.append(clean)
    return frames, references


def luma_ssim(a, b):
    def smooth(image):
        return cv2.GaussianBlur(image, (11, 11), 1.5)

    # 按 8 位码值计算单尺度 SSIM，移除高斯核越界区域。
    ma, mb = smooth(a), smooth(b)
    aa, bb, ab = ma * ma, mb * mb, ma * mb
    c1, c2 = (0.01 * 255)**2, (0.03 * 255)**2
    value = ((2 * ab + c1) * (2 * (smooth(a*b) - ab) + c2) /
             ((aa + bb + c1) * (smooth(a*a) - aa + smooth(b*b) - bb + c2)))
    return float(value[5:-5, 5:-5].mean())


def measure(reference, result):
    ref = cv2.cvtColor(reference, cv2.COLOR_BGR2YCrCb).astype(np.float32)
    out = cv2.cvtColor(result, cv2.COLOR_BGR2YCrCb).astype(np.float32)
    a, b = ref[:, :, 0], out[:, :, 0]
    error = b - a
    diff = np.abs(error)
    energy = np.abs(cv2.Laplacian(a, cv2.CV_32F))
    edge = cv2.dilate(energy, np.ones((5, 5), np.uint8)) >= 28
    flat = cv2.dilate(energy, np.ones((7, 7), np.uint8)) < 7
    # 平涂区的亮度偏移和细碎噪点分别记录，避免把整片变暗归为颗粒增加。
    fine = np.abs(error - cv2.GaussianBlur(error, (5, 5), 0))
    return dict(ssim=luma_ssim(a, b), mae=float(diff.mean()),
                chroma=float(np.abs(ref[:, :, 1:] - out[:, :, 1:]).mean()),
                edge=float(diff[edge].mean()) if edge.any() else 0.,
                flat=float(diff[flat].mean()) if flat.any() else 0.,
                fine=float(fine[flat].mean()) if flat.any() else 0.,
                bias=float(error[flat].mean()) if flat.any() else 0.,
                detail=float(np.abs(cv2.Laplacian(b, cv2.CV_32F)).mean() / max(1e-6, energy.mean())))


def scores(frames, references, scale, interpolation):
    groups = {}
    previous_luma = previous_error = None
    for i, result in enumerate(frames):
        if interpolation and i % 2 == 0:
            continue
        ref = references[i]
        if not interpolation and scale != 4:
            ref = cv2.resize(ref, (result.shape[1], result.shape[0]), interpolation=cv2.INTER_AREA)
        group = "motion" if interpolation else SCENES[i // 4]
        metrics = measure(ref, result)
        if interpolation:
            # 运动掩码只从原片计算，以免让不同模型在不同区域上打分。
            delta = cv2.absdiff(references[i-1], references[i+1])
            mask = cv2.cvtColor(delta, cv2.COLOR_BGR2GRAY) >= 24
            if mask.any():
                metrics["moving"] = float(cv2.absdiff(result, ref)[mask].mean())
        else:
            # 仅在同一镜头的参考画面中连续两帧稳定的区域比较残差变化。
            luma = cv2.cvtColor(ref, cv2.COLOR_BGR2GRAY).astype(np.float32)
            error = cv2.cvtColor(result, cv2.COLOR_BGR2GRAY) - luma
            if i % 4:
                stable = cv2.dilate(np.abs(luma - previous_luma), np.ones((3, 3), np.uint8)) <= 2
                if stable.any():
                    metrics["flicker"] = float(np.abs(error - previous_error)[stable].mean())
            previous_luma, previous_error = luma, error
        groups.setdefault(group, []).append(metrics)
    return {
        group: {key: round(float(np.mean([row[key] for row in rows if key in row])), 5)
                for key in dict.fromkeys(k for row in rows for k in row)}
        for group, rows in groups.items()
    }


@lru_cache(maxsize=None)
def reference_scores(folder, w, h, scale, interpolation, motion_clip):
    inputs, targets = reference_frames(folder, w, h, interpolation, motion_clip)
    if not interpolation:
        resized = [cv2.resize(frame, (w * scale, h * scale), interpolation=cv2.INTER_CUBIC)
                   for frame in inputs]
        return {"bicubic": scores(resized, targets, scale, False)}
    # 仅计算缺失帧，复制上一帧与两帧均值共用相同的运动区域。
    frames = targets.copy()
    frames[1::2] = inputs[:-1]
    previous = scores(frames, targets, 1, True)
    frames[1::2] = [cv2.addWeighted(a, 0.5, b, 0.5, 0) for a, b in zip(inputs, inputs[1:])]
    return {"hold": previous, "blend": scores(frames, targets, 1, True)}


def weight_digest(root, phase, model):
    # 与导入清单的内容摘要独立核对。RIFE 版本号里的点属于模型编号。
    path = root / "runtime/models"
    if phase == "interp" and not model["id"].startswith("User/"):
        path /= "Frame-Interpolation"
    path /= model["id"]
    digest = hashlib.sha256()
    if path.is_dir():
        flash = [path / name for name in ("diffusion_pytorch_model_streaming_dmd.safetensors",
                                           "LQ_proj_in.ckpt", "TCDecoder.ckpt", "Wan2.1_VAE.pth")]
        files = flash if all(p.is_file() for p in flash) else [p for p in path.rglob("*") if p.is_file()]
    else:
        files = [p for p in path.parent.glob(path.name + ".*")
                 if p.stem == path.name and p.suffix.lower() in (".pth", ".pkl", ".safetensors", ".onnx", ".pt")]
        if len(files) != 1:
            raise ValueError("无法确定唯一的模型文件：" + str(path))
    for file in sorted(files, key=lambda p: str(p).casefold()):
        if path.is_dir():
            digest.update(file.relative_to(path).as_posix().encode("utf-8"))
        with file.open("rb") as stream:
            while chunk := stream.read(1024 * 1024):
                digest.update(chunk)
    result = digest.hexdigest()
    if model.get("contentSha256") and result != model["contentSha256"].lower():
        raise ValueError("目录中的摘要与实际模型不符：" + str(path))
    return result


def upscale_size(model, requested):
    if requested:
        return tuple(map(int, requested.split("x")))
    return model_size(model) if re.search(r"240x320|320x448|480x320", model["id"]) else (256, 144)


def run_case(root, output, model, phase, backend, precision, motion_clip, size, tile):
    name = model["id"]
    interpolation = phase == "interp"
    w, h = size
    scale = 1 if interpolation else model["scale"]
    runtime = root / "runtime"
    ffmpeg = runtime / "bin/ffmpeg/ffmpeg.exe"
    inputs, references = reference_frames(root / "inputs", w, h, interpolation, motion_clip)
    data = np.stack(inputs).tobytes()
    key = hashlib.sha256(data).hexdigest()
    source = output / (key[:12] + ".mkv")
    if not source.exists():
        capture([ffmpeg, "-v", "error", "-y", "-f", "rawvideo", "-pix_fmt", "bgr24",
                 "-s", f"{w}x{h}", "-r", "15" if interpolation else "30", "-i", "pipe:0", "-c:v", "ffv1",
                 "-level", "3", "-pix_fmt", "gbrp16le", source], input=data)

    job = dict(kind="video", ub=backend if not interpolation else "", up=name if not interpolation else "",
               ib=backend if interpolation else "", interp=name if interpolation else "",
               flow="interp-first", precision=precision, tile=tile, output_scale=0)
    identifier = hashlib.sha256(f"{phase}/{backend}/{name}".encode()).hexdigest()[:16]
    target = output / (identifier + ".mkv")
    args = command(root, job, source, None, target, {})
    record = dict(model=name, backend=backend, phase=phase, scale=scale, input=[w, h],
                  fixture=key, id=identifier, precision=precision, tile=tile)
    if interpolation:
        record["clip"] = motion_clip
    with (output / (identifier + ".log")).open("w", encoding="utf-8") as log:
        log.write(subprocess.list2cmdline(args) + "\n")
        log.flush()
        start = time.perf_counter()
        process = subprocess.Popen(args, stdout=log, stderr=subprocess.STDOUT)
        try:
            code = process.wait(timeout=900)
        except subprocess.TimeoutExpired:
            subprocess.run(["taskkill", "/PID", str(process.pid), "/T", "/F"], capture_output=True)
            process.wait()
            code = None
        record["seconds"] = round(time.perf_counter() - start, 3)
    trace = (output / (identifier + ".log")).read_text(encoding="utf-8", errors="replace")
    render = re.findall(r"Time to complete render: ([0-9.]+)", trace)
    if render:
        record["render_seconds"] = float(render[-1])
    if "Loaded ONNX model with CPUExecutionProvider" in trace:
        record["cpu_fallback"] = True
    if code != 0:
        return dict(record, status="timeout" if code is None else f"exit={code}")
    if "NCNN 在 Vulkan 清理阶段异常退出" in trace:
        return dict(record, status="ncnn-cleanup")
    return score_output(root, target, record, references)


def score_output(root, target, record, references):
    ffmpeg = root / "runtime/bin/ffmpeg/ffmpeg.exe"
    ffprobe = ffmpeg.with_name("ffprobe.exe")
    w, h = record["input"]
    scale = record["scale"]
    interpolation = record["phase"] == "interp"
    motion_clip = record.get("clip", "sample3.mp4")
    stream = json.loads(capture([ffprobe, "-v", "error", "-select_streams", "v:0",
        "-show_entries", "stream=width,height,pix_fmt", "-of", "json", target]))["streams"][0]
    if stream["pix_fmt"] != "gbrp16le":
        return dict(record, status="pixel-format", stream=stream)
    if (stream["width"], stream["height"]) != (w*scale, h*scale):
        return dict(record, status="size", stream=stream)
    raw = capture([ffmpeg, "-v", "error", "-i", target, "-pix_fmt", "bgr24", "-f", "rawvideo", "pipe:1"])
    actual = np.frombuffer(raw, np.uint8).reshape(-1, h*scale, w*scale, 3)
    if len(actual) != len(references):
        return dict(record, status="frames", frames=len(actual))
    if any(np.ptp(frame) < 20 for frame in actual):
        return dict(record, status="flat")
    if interpolation:
        # 原画必须按 16 位逐像素透传。画质评分只使用其余六帧。
        source = target.with_name(record["fixture"][:12] + ".mkv")
        def rgb48(path):
            data = capture([ffmpeg, "-v", "error", "-i", path, "-pix_fmt", "gbrp16le",
                            "-f", "rawvideo", "pipe:1"])
            return np.frombuffer(data, np.uint16).reshape(-1, 3, h, w)
        frames16 = rgb48(target)
        if not np.array_equal(frames16[::2], rgb48(source)):
            return dict(record, status="original-frames")
        if record["backend"] == "ncnn" and any(np.all(f % 257 == 0) for f in frames16[1::2]):
            return dict(record, status="ncnn-rgb24")
    return dict(record, status="ok", stream=stream, frames=len(actual),
                metrics=scores(actual, references, scale, interpolation),
                reference=reference_scores(root / "inputs", w, h, scale, interpolation, motion_clip))


def refresh_catalogs(root):
    target = root / "catalogs"
    target.mkdir(exist_ok=True)
    exe = root / "runtime" / "videoenhancer.exe"
    for phase, backends in (("upscale", ("cuda", "onnx", "ncnn", "basicvsrpp", "flashvsr")),
                            ("interp", ("cuda", "ncnn"))):
        flags = ("--list-interp-model-catalog", "-interp-backend") if phase == "interp" else (
            "--list-model-catalog", "-backend")
        for backend in backends:
            response = subprocess.run([exe, "--json", *flags, backend], cwd=root, timeout=300, check=True,
                                      stdout=subprocess.PIPE, encoding="utf-8")
            items = json.loads(next(s for s in reversed(response.stdout.splitlines()) if s.startswith("[")))
            path = target / f"catalog-{phase}-{backend}.json"
            path.write_text(json.dumps(items, ensure_ascii=False, indent=2), encoding="utf-8")


def write_summary(output, records):
    # 重试只保留每个后端、每个模型的最后一次结果。不同原生倍率的误差不混合排名。
    fields = [("line", "ssim"), ("line", "edge"), ("bleed", "chroma"), ("texture", "detail"),
              ("noise", "flat"), ("noise", "fine"), ("noise", "bias"), ("noise", "flicker"),
              ("motion", "ssim"), ("motion", "moving")]
    tiled = any(item.get("tile", 0) for item in records.values())
    with (output / "results.csv").open("w", encoding="utf-8", newline="") as stream:
        writer = csv.writer(stream, lineterminator="\n")
        writer.writerow(["phase", "model", "backend", "scale", "input", "frames", "pixel_format",
                         "render_seconds", "wall_seconds", *[f"{scene}_{field}" for scene, field in fields],
                         "status", "weight_sha256"] + (["tile"] if tiled else []))
        for item in records.values():
            metrics = item.get("metrics", {})
            writer.writerow([item["phase"], item["model"], item["backend"], item["scale"],
                             "x".join(map(str, item["input"])), item.get("frames"),
                             item.get("stream", {}).get("pix_fmt"), item.get("render_seconds"), item["seconds"],
                             *[metrics.get(scene, {}).get(field) for scene, field in fields],
                             item["status"], item.get("weight")] + ([item.get("tile", 0)] if tiled else []))


def main():
    parser = argparse.ArgumentParser(__doc__)
    parser.add_argument("--root", type=Path, required=True, help="包含 runtime、inputs 和 catalogs 的隔离目录")
    parser.add_argument("--series", required=True, help="结果目录名，同一版本可断点续跑")
    parser.add_argument("--match", default=".", help="筛选后端和模型 ID 的正则")
    parser.add_argument("--precision", choices=("auto", "float16", "float32"), default="auto")
    parser.add_argument("--upscale-size", choices=("256x144", "320x180", "608x432", "640x360", "720x192", "960x240", "960x540"),
                        help="覆盖默认输入大小，用于比较同一片段在不同分块方式下的输出")
    parser.add_argument("--tile-size", type=int, default=0, help="超分分块边长，与 CLI 的 -tile-size 一致")
    parser.add_argument("--motion-clip", choices=SAMPLES, default="sample3.mp4")
    parser.add_argument("--motion-size", choices=("320x192", "640x384"), default="320x192")
    parser.add_argument("--refresh-catalogs", action="store_true", help="从隔离的 CLI 读取当前安装的模型目录")
    action = parser.add_mutually_exclusive_group()
    action.add_argument("--retry", action="store_true")
    action.add_argument("--rescore", action="store_true", help="只用原始输出重新评分并生成 CSV，不执行推理")
    options = parser.parse_args()
    if options.tile_size and options.tile_size < 32:
        parser.error("分块边长至少为 32，使用默认设置时填 0")
    root = options.root.resolve()
    if not re.fullmatch(r"[A-Za-z0-9_-]+", options.series):
        parser.error("结果目录名只接受字母、数字、下划线和短横线")
    output = root / "quality" / options.series
    output.mkdir(parents=True, exist_ok=True)
    if options.refresh_catalogs:
        refresh_catalogs(root)
    cv2.setNumThreads(1)
    binary = hashlib.sha256((root / "runtime/videoenhancer.exe").read_bytes()).hexdigest()
    records = output / "results.jsonl"
    motion_size = tuple(map(int, options.motion_size.split("x")))
    done = {}
    if records.exists():
        for line in records.read_text(encoding="utf-8").splitlines():
            previous = json.loads(line)
            if previous.get("precision", "auto") != options.precision:
                raise ValueError("推理精度已变化，请另选结果目录")
            if previous["phase"] == "upscale" and not options.rescore and previous.get("tile", 0) != options.tile_size:
                raise ValueError("超分分块大小已变化，请另选结果目录")
            if previous["exe"] != binary:
                raise ValueError("运行程序已变化，请另选结果目录")
            if previous["phase"] == "interp" and (
                previous.get("clip", "sample3.mp4") != options.motion_clip or
                tuple(previous["input"]) != motion_size
            ):
                raise ValueError("补帧参考镜头或分辨率已变化，请另选结果目录")
            done[previous["phase"], previous["backend"], previous["model"]] = previous
    if options.rescore:
        if not done:
            parser.error("没有可重新评分的输出")
        for key, item in done.items():
            if item["status"] != "ok":
                continue
            inputs, targets = reference_frames(root / "inputs", *item["input"], item["phase"] == "interp",
                                               item.get("clip", "sample3.mp4"))
            if hashlib.sha256(np.stack(inputs).tobytes()).hexdigest() != item["fixture"]:
                raise ValueError("参考输入与原始运行不一致：" + item["model"])
            scored = score_output(root, output / (item["id"] + ".mkv"), item, targets)
            if scored["status"] != "ok":
                raise ValueError(f"{item['model']} 重新评分失败：{scored['status']}")
            done[key] = scored
        write_summary(output, done)
        print(f"已汇总 {len(done)} 项，原始推理记录保持不变。")
        return
    failures = []
    matched = 0
    for path in sorted((root / "catalogs").glob("catalog-*-*.json")):
        _, phase, backend = path.stem.split("-", 2)
        # 同一权重在 TensorRT 和 CUDA/ONNX 中只取一份。TensorRT 另走精度矩阵。
        if backend == "tensorrt":
            continue
        for model in json.loads(path.read_text(encoding="utf-8-sig")):
            label = f"{backend}/{model['id']}"
            if not re.search(options.match, label, re.I):
                continue
            matched += 1
            previous = done.get((phase, backend, model["id"]))
            digest = weight_digest(root, phase, model)
            size = motion_size if phase == "interp" else upscale_size(model, options.upscale_size)
            if previous:
                if previous.get("weight") != digest or tuple(previous["input"]) != size:
                    raise ValueError("模型权重或输入尺寸已变化，请另选结果目录")
                if previous["status"] == "ok":
                    continue
                if not options.retry:
                    failures.append(label)
                    continue
            print("RUN", label, flush=True)
            result = run_case(root, output, model, phase, backend, options.precision,
                              options.motion_clip, size, options.tile_size if phase == "upscale" else 0)
            result["weight"] = digest
            result["exe"] = binary
            done[phase, backend, model["id"]] = result
            with records.open("a", encoding="utf-8") as stream:
                stream.write(json.dumps(result, ensure_ascii=False) + "\n")
            print(result["status"], result["seconds"], result["id"], label, flush=True)
            if result["status"] != "ok":
                failures.append(label)
    if not matched:
        parser.error("没有匹配的模型")
    write_summary(output, done)
    if failures:
        raise SystemExit("待检查：" + ", ".join(failures))


if __name__ == "__main__":
    main()
