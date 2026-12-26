"""ONNX 和 PyTorch 共用的分块坐标和窄带拼接。坐标区间左闭右开。"""

import numpy as np


def tile_axis(length, tile, padding, multiple=1, *, window=None, minimum=0):
    """每块返回读取起止坐标和写回起止坐标，后两项包含接缝两侧的混合区。"""
    if window:
        if length <= window:
            return [(0, length, 0, length)]
        # 固定尺寸网络把窗口贴住两端，均摊重叠，避免单独为尾部几列再推理一次。
        # SwinIR、HAT 从每个窗口的左上角重建注意力网格。中间块靠齐网格，
        # 首尾贴住原图，非整倍数的尾部仍可直接读取真实像素。
        grid = multiple if window % multiple == 0 and window >= 3 * multiple else 1
        margin = min(padding, (window - 1) // 2)
        if grid > 1:
            margin = max(margin, grid)
        step = window - 2 * margin
        span = length - window
        gaps = (span + step - 1) // step
        if grid > 1 and span >= grid * gaps:
            unit = grid * gaps
            starts = [(i * span + unit // 2) // unit * grid for i in range(gaps)] + [span]
        else:
            starts = [i * span // gaps for i in range(gaps + 1)]
        reads = [(x, x + window) for x in starts]
        cuts = [0] + [(a + window + b) // 2 for a, b in zip(starts, starts[1:])] + [length]
        # 小窗口均摊后相邻切点可能比原步长更近，限制混合宽度，避免三块重复加权。
        step = min(b - a for a, b in zip(cuts, cuts[1:]))
    else:
        step = max(multiple, tile // multiple * multiple) if tile else length
        if length <= step:
            return [(0, length, 0, length)]
        # 读取起点对齐网络栅格。小尾块从相邻区域借真实内容，整幅过小时才需补边。
        margin = (max(padding, minimum) + multiple - 1) // multiple * multiple
        cuts = [*range(0, length, step), length]
        reads = [(max(0, a - margin), min(length, b + margin)) for a, b in zip(cuts, cuts[1:])]

    # 重叠区外半段仅提供上下文。中间的一半用于平滑衔接，避免引入窗口边缘的伪影。
    radius = min(margin // 2, step // 2)
    return [(a, b, max(a, cuts[i] - radius), min(b, cuts[i + 1] + radius))
            for i, (a, b) in enumerate(reads)]


def stitch(output, rows, columns, scale, infer):
    """只复制上一行的交叠窄带。先横向、再纵向混合，交叉处的四块按相同规则加权。"""
    weights = {}
    numpy = isinstance(output, np.ndarray)
    if not numpy:
        import torch

    def blend(a, b, target, vertical=False):
        size = target.shape[-2 if vertical else -1]
        if size not in weights:
            if numpy:
                weights[size] = np.arange(1, size + 1, dtype=np.float32) / (size + 1)
            else:
                weights[size] = torch.arange(1, size + 1, device=output.device, dtype=output.dtype) / (size + 1)
        ramp = weights[size]
        if vertical:
            ramp = ramp[:, None]
        if numpy:
            # RGB48 先扩到浮点再相减，保留低位并避免无符号差值回绕。
            difference = np.subtract(b, a, dtype=np.float32)
            difference *= ramp
            difference += a
            np.rint(difference, out=target, casting="unsafe")
        else:
            torch.lerp(a, b, ramp, out=target)

    prev_bottom = 0
    for y, (y0, y1, top, bottom) in enumerate(rows):
        row = output[..., top * scale:bottom * scale, :]
        height = (prev_bottom - top) * scale
        if height:
            strip = row[..., :height, :]
            above = strip.copy() if numpy else strip.clone()
        prev_right = 0
        for x, (x0, x1, left, right) in enumerate(columns):
            pixels = infer(x, y, x0, y0, x1, y1)
            crop = pixels[..., (top - y0) * scale:(bottom - y0) * scale,
                          (left - x0) * scale:(right - x0) * scale]
            target = row[..., left * scale:right * scale]
            width = (prev_right - left) * scale
            if width:
                blend(target[..., :width], crop[..., :width], target[..., :width])
            target[..., width:] = crop[..., width:]
            prev_right = right
            del crop, pixels
        if height:
            blend(above, strip, strip, vertical=True)
            del above
        prev_bottom = bottom
    return output
