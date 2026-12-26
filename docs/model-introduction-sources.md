# 模型实测与选择

[逐项结果表](model-quality-2026-12-26.csv)记录 2026-12-26 的实测。[模型短介绍](../VideoEnhancerPlugin/model-introductions.json)随插件 DLL 提供。内置模型按完整目录编号显示，导入模型按权重的 SHA-256 匹配。给文件改名不会丢掉对应说明。

## 如何选模型

| 想解决的问题 | 先用现有模型 | 值得导入的模型 |
| --- | --- | --- |
| 保住干净原画里的发梢、眼线 | NCNN Waifu2x 2×，选原版。线条 SSIM 为 0.98462，纹理强度为参考的 0.99 倍。 | 2× AnimeSharpV4 标准版。线条 SSIM 为 0.98545，色渗误差为 0.93。Fast 版处理更快，暗部颗粒也更多。 |
| 旧片暗部有颗粒、压缩杂点 | NCNN Waifu2x Noise3 2× 将平涂区亮度误差从原版的 3.27 降至 1.66。连续镜头可试 AniToon RPLKSRS，暗部相邻帧变化为 1.84。 | 批量处理用 2× StarSample V2 Lite 或 Adore。希望夜景干净、细线完整，可用 StarSample V2 HQ，渲染时间比 Lite 长。 |
| 画面已经够大，想清理色渗 | AniSD DB 1× 主要处理边缘溢色。H.264 的压缩杂点用 DenoiseH264 1×。 | 1× StarSample V2 NS 的色渗误差为 0.96，Lite NS 的暗场平涂区误差更低。 |
| 插画或动画需要放大四倍 | ONNX RealESRGAN JP Illustration fix1-d。线条 SSIM 为 0.96540，色渗误差为 1.04。 | 4× UltraSharp V2 的线条 SSIM 为 0.96805，纹理强度为参考的 2.62 倍。适合希望突出笔触的画面。 |
| 强调连续运动和背景纹理 | AnimeSR 和 BasicVSR++ 会利用相邻原画。FlashVSR 能重绘大量背景细节。 | FlashVSR 1.1 的线条 SSIM 从初版的 0.88277 提升到 0.89886。两个版本在纹理镜头上都显著增强高频细节。 |
| 转头、摆臂、衣物快速运动 | 快速补帧用 RIFE 4.6。重视转头时五官位置和轮廓，先试 GIMM-VFI-R。飘动的头发和衣物可对比 GIMM-VFI-F。 | [补帧对照](#补帧对照)列出新模型在同一批动作上的结果。 |

表中 135 项含 98 个内置超分与修复项、17 个内置补帧项和 20 个导入项。AniSD 的 `G6i1-SPAN-215K-2x` 和 `G6i1-SPAN-2x-215K` 对应同一份权重，保留两个目录名称便于查找。九份模型目录共 209 个选项，其中 74 个 TensorRT 选项沿用对应源模型的短评。

## 测试片段与评分

四段无声动画来自 [AniDoc 的示例素材](https://github.com/robbyant-research/AniDoc/tree/77e0696cea9df7bb1cd2c254ba21639d3a6ab8f8/data_test)，每段 14 帧。本次用 v1.4.2 作为改动前的对照。主表和补帧分镜记录 1.4.3 开发阶段的一轮完整实测，程序 SHA-256 为 `472486a0f7a95183e1b74619f26df3ef60ef6f7e060e46fd8fb7d80c76b24966`。[评测脚本](../cli/tests/model_quality_audit.py)在解码前核对原片摘要。后续的分块、批处理和显示比例修复另做专项复测，主表保留同一批次的结果。

超分与修复用四组各 4 帧的原画，按目标宽高比居中裁剪。以输入宽高的 4 倍制作参考图，再按面积缩小到输入大小。动态模型输入 256×144，六个固定窗口 SwinIR 分别输入 320×240、448×320 或 320×480。各模型按原生倍率输出，参考图同步缩到输出尺寸。跨倍率或跨裁剪的分数不能直接排名。

| 镜头 | 输入处理 | 表格指标及读法 |
| --- | --- | --- |
| sample1 线条 | 缩小原画 | `line_ssim` 是亮度结构相似度，越接近 1 越好。`line_edge` 是强边缘附近的亮度平均绝对误差，越低越好。 |
| sample3 色渗 | 对色度做 9×3 高斯模糊，再用 JPEG 质量 48 压缩 | `bleed_chroma` 是 Cr、Cb 两通道平均绝对误差，越低越贴近原色。 |
| sample2 纹理 | 缩小原画 | `texture_detail` 为亮度拉普拉斯绝对值均值与参考的比值。接近 1 表示整体高频强度接近，超过 1 也可能来自噪点或描边。 |
| sample4 暗场 | 叠加标准差 9 的高斯噪声，再用 JPEG 质量 55 压缩，固定随机种子 142 | 平涂区的 `noise_flat` 为亮度平均绝对误差，`noise_bias` 为有符号亮度偏差，负数表示变暗。`noise_fine` 为去除 5×5 低频分量后的残差绝对值均值。`noise_flicker` 衡量同镜头稳定区域相邻帧的残差变化，越低越平稳。 |
| sample3 补帧 | 取前 13 帧，送入第 1、3、5、7、9、11、13 帧，补出中间 6 帧 | 只给补出的画面打分。`motion_ssim` 为亮度结构相似度。`motion_moving` 为运动区三通道平均绝对误差。先取前后两帧的每通道绝对差，灰度值至少为 24 的位置纳入运动区。 |

视频通过 CLI 运行，编码为 FFV1 的 16 位平面 RGB。超分样例按 30 fps 编码，补帧样例将 15 fps 加倍到 30 fps。逐项检查像素格式、尺寸、帧数、异常单色帧和补帧时保留的原画。画质误差使用 8 位码值，先逐帧计算，再对该场景的有效帧等权平均。强边缘取参考亮度拉普拉斯绝对值在 5×5 邻域内最大值至少为 28 的位置，平涂区取 7×7 邻域内最大值小于 7 的位置。稳定区要求连续两帧参考亮度在 3×3 邻域内变化不超过 2。

测试机使用 RTX 3060 Laptop 6 GB，精度设为自动。`render_seconds` 取后端报告的处理秒数，未报告时留空。`wall_seconds` 从启动 CLI 计至进程退出，包括加载与编码。这些时间用于比较同一台机器上的短片任务，长片可分摊加载成本。五款 NCNN RIFE 均以 FP32 处理 RGB48。4.7 使用 CPU，另四款使用 Vulkan 加速。实拍与照片模型的用途依据作者资料，画面表现取自上述动漫片段。

## 和 v1.4.2 的同机对照

[逐项耗时与像素摘要](model-pairs-2026-12-26.csv)覆盖全部 115 个内置条目。对照程序为 [v1.4.2](https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.4.2)，SHA-256 为 `f6934c7219c456e59bf6f1f7223a94d6e7f4fe10304b81d61a0cdf33c2d7b72b`。两轮使用相同的样例、输入像素、模型权重和自动精度选项。每项各运行一次。下表只统计两轮都完整输出且没有异常单色帧的 113 项。耗时取组内中位数，横线表示后端没有报告渲染耗时。

| 任务 | 配对数 | 1.4.2 总耗时（秒） | 优化后总耗时（秒） | 1.4.2 渲染（秒） | 优化后渲染（秒） | 逐位相同的输出数 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| NCNN 超分与修复 | 21 | 12.898 | 3.879 | 0.540 | 0.520 | 21 |
| CUDA 超分与修复 | 47 | 13.944 | 11.999 | 0.580 | 0.530 | 45 |
| ONNX 超分与修复 | 28 | 10.712 | 10.350 | 5.565 | 5.430 | 28 |
| BasicVSR++ 超分与修复 | 1 | 18.854 | 16.847 | — | — | 1 |
| NCNN 补帧 | 4 | 9.974 | 5.499 | 0.210 | 0.390 | 0 |
| CUDA 补帧 | 12 | 14.151 | 12.169 | 0.580 | 0.910 | 0 |

113 个可配对任务中，95 个输出的每个像素逐位相同。其余 18 个包括两款超分模型和 16 款补帧模型。超分用 sample1 的线条评分，补帧用 sample3 在 320×192 下的运动区评分。

| 变化 | 1.4.2 | 优化后 |
| --- | ---: | ---: |
| AnimeSR 线条 SSIM | 0.83309 | 0.93126 |
| AniScale2 DITN 线条 SSIM | 0.04712 | 0.96472 |
| GIMM-VFI F 运动区误差 | 33.74778 | 16.28990 |
| GIMM-VFI F-LPIPS 运动区误差 | 32.71520 | 16.71134 |

任务总耗时包含读取模型、初始化、渲染和编码。NCNN 超分的主要收益来自减少启动工作。NCNN 补帧改为浮点推理，保留 RGB48 低位。长片需要关注渲染时间，四款原有可用模型的渲染耗时中位数从 0.21 秒增加至 0.39 秒。

CUDA 补帧的速度变化取决于模型。GIMM-VFI F 改用权重对应的 FlowFormer，渲染时间从 0.53 秒增至 2.58 秒。GIMM-VFI R 从 5.21 秒缩短到 1.95 秒。GMFSS Union 复用相邻原画的光流，从 3.74 秒缩短到 0.94 秒。

旧版 NCNN RIFE 4.7 补出的六帧全黑，FlashVSR 在 6 GB 显卡上耗尽显存。这两项单独保留在对照表中。优化后，前者生成六张有效补间，后者以 FP16 完成 16 帧。表内 `rgb48` 摘要取 FFmpeg 解码后按帧排列的 `gbrp16le` 原始字节。

用 sample3 循环 80 次复核长片补帧，输入 1,120 帧、320×192，像素宽高比为 16∶15。开发版 `e056e5045a79` 的 NCNN RIFE 4.6、GMFSS Union、GIMM-VFI R 各输出 2,239 帧，原画逐位一致，显示比例为 16∶9。

## 1080p 分块接缝

用四段原片各取 4 帧，生成 960×540 输入，分别选择 256 和 320 像素分块，输出 1920×1080。每种分块都处理同一段 16 帧视频。三款内置模型同时运行 v1.4.2 和开发版 `e056e5045a79`，六款新导入模型只测当前程序。

把两种分块结果按像素相减，可以看到同一个物体在不同切块位置下的变化。在这张差图上，比较分界线两侧相邻像素的绝对差，以及离分界线 4 至 16 像素处的同类差值。表格的“边界 / 邻近”按 RGB 通道、画面及分界线取平均，单位为 8 位码值。边界值明显高于邻近值时，容易看到拼接痕迹。全画面差异是两种分块输出的 RGB 平均绝对误差。

| 2× 模型 | 1.4.2 分块 256 边界 / 邻近 | 当前 256 边界 / 邻近 | 当前 320 边界 / 邻近 | 全画面差异 | 当前总耗时 256 / 320（秒） |
| --- | ---: | ---: | ---: | ---: | ---: |
| AnimeSharpV4 Fast | — | 0.530 / 0.529 | 0.535 / 0.537 | 0.304 | 37.58 / 31.20 |
| AnimeSharpV4 | — | 0.273 / 0.285 | 0.278 / 0.294 | 0.190 | 80.01 / 70.16 |
| AniToon RPLKSRS | 1.620 / 0.327 | 0.266 / 0.282 | 0.286 / 0.295 | 0.727 | 35.13 / 28.78 |
| Waifu2x | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 | 8.90 / 7.90 |
| Waifu2x Noise3 | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 | 8.47 / 7.93 |
| Adore | — | 0.202 / 0.209 | 0.220 / 0.232 | 0.195 | 14.01 / 9.78 |
| Fallin Soft | — | 0.126 / 0.126 | 0.136 / 0.138 | 0.101 | 14.68 / 10.52 |
| StarSample V2 | — | 0.302 / 0.272 | 0.313 / 0.303 | 0.094 | 145.93 / 96.97 |
| StarSample V2 Lite | — | 0.095 / 0.042 | 0.101 / 0.044 | 0.005 | 13.15 / 10.55 |

AniToon RPLKSRS 使用 256 像素分块时，边界跳变由 1.620 降至 0.266，相邻区域为 0.282。分块输出在交叠的窄带内按距离加权。动态网络的尾块先读取相邻画面，再补足网络要求的最小尺寸与倍数。

### 固定窗口对齐

另用四个镜头检查固定尺寸 ONNX。两款 320×240 的 AniSD SwinIR 将四个窗口的横向起点从 0、213、426、640 调整到 0、216、424、640。每帧仍推理四次。在原分界线附近取同一条宽 16 个输入像素的区域，比较相邻窗口独立预测的 RGB 平均绝对差。AC 版从 0.48770 降到 0.00095，普通版从 0.42459 降到 0.00123。这项指标反映相邻块的一致性。

再用完整 16 帧、960×540 输入对比对齐前后的开发版 `59c11effc772` 与 `6e0ac5c183dd`。AC 版的线条 SSIM 从 0.96490 变为 0.96497，色渗误差从 1.1902 变为 1.2064。普通版线条 SSIM 从 0.96726 变为 0.96733，色渗误差从 1.11713 降到 1.09020。两版在各自的前后两次实测中渲染时间相同，分别是 57.40 和 57.92 秒。

## 补帧对照

[按镜头查成绩](model-motion-2026-12-26.csv)。四段动画分别在 320×192、640×384 下测试。每次取出 6 张中间帧，再用相邻原画补回。每种方法共测 48 帧，覆盖 24 个不同的原画时刻。下表对 8 组结果等权平均。运动区误差、边缘误差越低越好，SSIM 越高越好。主结果表只列 sample3 的 320×192 一组。

| 模型 | 运行方式 | 运动区误差 | 亮度 SSIM | 边缘误差 | 320 宽运动区误差 | 640 宽运动区误差 |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| GIMM-VFI F | CUDA | 17.546 | 0.90930 | 13.069 | 17.295 | 17.797 |
| GIMM-VFI F-LPIPS | CUDA | 17.665 | 0.90560 | 13.275 | 17.291 | 18.038 |
| GIMM-VFI R | CUDA | 17.510 | 0.90991 | 13.020 | 17.283 | 17.738 |
| GIMM-VFI R-LPIPS | CUDA | 17.556 | 0.90621 | 13.136 | 17.300 | 17.813 |
| GMFSS Base | CUDA | 23.969 | 0.84981 | 18.530 | 28.489 | 19.448 |
| GMFSS Union | CUDA | 20.553 | 0.87761 | 15.555 | 22.464 | 18.642 |
| GMFSS Union AnimeRun | CUDA | 21.167 | 0.87085 | 16.236 | 23.883 | 18.452 |
| RIFE 4.25 | CUDA | 17.699 | 0.90209 | 13.004 | 17.343 | 18.056 |
| RIFE 4.26 | CUDA | 17.699 | 0.90205 | 13.009 | 17.348 | 18.049 |
| RIFE 4.26 Heavy | CUDA | 17.670 | 0.90220 | 12.974 | 17.298 | 18.043 |
| RIFE 4.6 | CUDA | 17.516 | 0.90347 | 12.888 | 17.163 | 17.870 |
| RIFE 4.7 | CUDA | 17.683 | 0.90295 | 12.996 | 17.332 | 18.034 |
| RIFE 4.25 | NCNN Vulkan | 17.697 | 0.90208 | 13.005 | 17.339 | 18.055 |
| RIFE 4.26 | NCNN Vulkan | 17.689 | 0.90207 | 13.010 | 17.328 | 18.050 |
| RIFE 4.26 Heavy | NCNN Vulkan | 17.661 | 0.90224 | 12.975 | 17.293 | 18.029 |
| RIFE 4.6 | NCNN Vulkan | 17.510 | 0.90351 | 12.882 | 17.145 | 17.874 |
| RIFE 4.7 | NCNN CPU | 17.688 | 0.90293 | 12.995 | 17.349 | 18.027 |
| Sapsan | 单独试验 | 19.264 | 0.90309 | 13.803 | 19.482 | 19.046 |
| Nano v16 | 单独试验 | 30.177 | 0.84888 | 18.483 | 29.335 | 31.018 |
| Nano v17 | 单独试验 | 30.178 | 0.84895 | 18.482 | 29.335 | 31.021 |
| SPEED BF16 | 单独试验 | 18.887 | 0.89240 | 14.553 | 18.928 | 18.846 |
| SPEED FP32 | 单独试验 | 18.884 | 0.89253 | 14.549 | 18.927 | 18.841 |
| 重复前一帧 | 参照 | 35.059 | 0.84024 | 21.006 | 34.186 | 35.933 |
| 前后取均值 | 参照 | 31.441 | 0.84396 | 18.815 | 30.282 | 32.600 |

这组动画优先选 RIFE 4.6 或 GIMM-VFI-R。两者的运动区误差都约为 17.51。NCNN RIFE 4.6 在 320 和 640 两种宽度下，补帧任务的渲染时间中位数为 0.285 秒和 0.610 秒。GIMM-VFI-R 分别为 1.935 秒和 2.380 秒，八组平均亮度 SSIM 最高。sample3 的 320×192 版本中，GIMM-VFI-F 的运动区误差为 16.290，适合对比风吹头发和摆臂的效果。

三种新方案中，SPEED 的运动区误差最小。它用四个随机种子分别完成八组测试，组均值在 BF16 下为 18.880 至 18.889，FP32 下为 18.872 至 18.885。Sapsan 的平均 SSIM 为 0.90309，运动区误差仍高于 RIFE。Nano v17 在 640×384 下生成 6 帧的耗时中位数为 0.024 秒，运动区误差为 31.021。当前保留这三种方案的对照数据，默认模型目录继续使用现有补帧模型。

- [Sapsan-VFI](https://github.com/SnJake/SnJake_Sapsan-VFI/tree/e1d6cde95b5cf6c2ffdb75cafbb138da9e7bec64) 使用[作者权重](https://huggingface.co/SnJake/Sapsan-VFI/tree/832918686223f2198a2a788fe2ed04a60d82c437)，RGB 输入，时间点取 0.5。
- [Open-Frame-gen](https://github.com/Deadly-pro/open-frame-gen/tree/26597575c267359b957a51f88157a64137a4b78e) 使用 BGR 输入，Nano v17 用 PTH，v16 用 ONNX CUDA。
- [SPEED](https://github.com/bbldCVer/SPEED/tree/5add4bee2afb3bfb9f8ca04424fa6d0ec8f18a28) 使用[作者权重](https://huggingface.co/zhZ524/SPEED/tree/06525dc071b4f18e822cf55d25ed6bfa858d4544)，逐对输入 RGB 原画。表中使用随机种子 0，另用 1、2、3 检查结果波动。

表中插件后端的计时口径与主结果表一致。单独试验的候选模型在预热后各运行四次，`experiment_seconds` 取生成 6 帧的耗时中位数。Sapsan 和 Nano 直接读写显存，SPEED 采用作者逐对推理接口，包含主机与显卡之间的传输。`torch_peak_allocated_bytes` 记录 PyTorch 分配峰值，ONNX 另行管理的显存未计入。

## HDR 映射对照

四段原片各取 14 帧，以 640×384、24 fps、BT.709 顺序拼接。RTX 通过插件运行，检查输出为 BT.2020 PQ、16 位 RGB。两套候选在相同的 56 帧上直接运行作者代码。按 ST 2084 逆变换得到线性 RGB，用 BT.2020 亮度系数计算尼特值。下表按帧等权平均。静止区取同一镜头中 SDR 三通道变化都不超过 2 个 8 位码值的像素，列出相邻两帧 PQ 的平均绝对变化，单位为 10 位码值。

| 方案 | 亮度中位数（尼特） | 亮度第 99 百分位（尼特） | 静止区变化 |
| --- | ---: | ---: | ---: |
| RTX Video HDR | 52.77 | 329.86 | 1.141 |
| HDRTVNet+ Ensemble AGCM LE | 72.21 | 289.67 | 1.494 |
| HDRTVNet+ HR | 72.59 | 284.74 | 1.306 |
| sdr2hdr 启发式 | 192.25 | 712.29 | 1.302 |
| sdr2hdr 模型增强 | 193.41 | 736.00 | 1.320 |

RTX 在这组动画的静止区最稳定。公开版 20261004 和本机组件输出的 RGB48 完全相同。将 SDK 启动合并为一次后，同一台机器从启动 CLI 到完成编码用时从 16.33 秒降至 9.92 秒。这里对比的是开发版 `f54a3168511b` 与 `487d9941ce40`。输入是 SDR，表中亮度用于比较映射风格。该片源没有对应的 HDR 母版。

[HDRTVNet+](https://github.com/xiaom233/HDRTVNet-plus/tree/c77ad33a2d186482ef1f4d23990cbf39d8dbd727) 使用作者的两套权重和四分之一尺寸的双三次条件图。两者 CUDA 推理用时分别为 2.09 和 2.10 秒。[sdr2hdr](https://github.com/jpneagle/sdr2hdr/tree/e88923d7e777b402db3fb3b188c803f57ddf747f) 使用 BT.1886、1,000 尼特目标，关闭抖动。默认模式用时 0.80 秒，加载 `enhancement_model_reuse_v1.pt` 后用时 1.17 秒，最亮像素分别达到 1,177 和 1,221 尼特。候选的时间只统计预热后逐帧运行，含回传，未计入条件图准备、模型加载和视频编解码。

现有 RTX 路径适合这组动画。非 RTX 环境可优先评估 HDRTVNet+ HR，它在两种 HDRTVNet+ 权重里帧间变化更小，双线程 CPU 实测 56 帧用时约 43 秒。

## 新模型来源与接入方式

「模型导入」页右上角的「实测模型来源」按用途列出 13 个发布页，覆盖下面 19 个可直接导入的选项。单文件模型选择权重，FlashVSR 选择整个模型文件夹。第 20 个选项 StarSample V3 HQ 需要先导出 ONNX。全部权重留在本机测试目录，源码包和手动安装包只收录说明与摘要。

| 模型与来源 | 数量与格式 | 试用建议 |
| --- | --- | --- |
| [AnimeSharpV4 和 Fast](https://github.com/Kim2091/Kim2091-Models/releases/tag/2x-AnimeSharpV4) | 2 个 2×，RCAN、Fast RCAN PU 的 safetensors，CUDA | 标准版适合线稿和夜景，Fast 适合预览。 |
| [Adore](https://github.com/renarchi/Re-SISR/releases/tag/Adore)、[Fallin](https://github.com/renarchi/Re-SISR/releases/tag/Fallin) | 3 个 2×，FP32 ONNX | Adore 侧重清除暗部颗粒，Fallin Soft 保留渐变，Strong 强化轮廓。 |
| [StarSample V2](https://github.com/Derpiesaurus/models/releases/tag/v2.0)、[Lite](https://github.com/Derpiesaurus/models/releases/tag/v2.0_Lite)、[HQ](https://github.com/Derpiesaurus/models/releases/tag/v2.0_HQ)、[NS](https://github.com/Derpiesaurus/models/releases/tag/v2.0_NS)、[Lite NS](https://github.com/Derpiesaurus/models/releases/tag/v2.0_Lite_NS) | 3 个 2×、2 个 1×，FP32 ONNX，opset 17 | 两个 NS 版本适合只做清理。2× Lite 适合批量，HQ 侧重细线。 |
| [StarSample V3 HQ 预发布 1](https://github.com/Derpiesaurus/models/releases/tag/v3.0_pre-release1_HQ) | 1 个 2×，本地转换的 192×192 FP32 ONNX | 精细插画备选。原始权重需要作者提供的 HAT-iLN2 网络定义。 |
| [Archivist](https://github.com/Loganavter/Archivist-Project-Denoiser/releases/tag/v1.0) | 5 个 1×，AntiLines、Medium、RGB、Rough、Soft 的 PTH，CUDA | 老片按瑕疵类型选。先试 Soft 或 Medium，彩噪试 RGB，横纹试 AntiLines。 |
| [90s Sonic Small](https://openmodeldb.info/models/2x-90s-Sonic)、[Large](https://openmodeldb.info/models/2x-90s-Sonic-LG) | 2 个 2×，PTH，CUDA | 老动画手绘线条选 Small，想加强背景笔触可试 Large。 |
| [UltraSharp V2](https://huggingface.co/Kim2091/UltraSharpV2) | 1 个 4×，safetensors，CUDA | 加强高频纹理。用于动画时可先看线条周围的反差。 |
| [FlashVSR 1.1](https://huggingface.co/JunhaoZhuang/FlashVSR-v1.1/tree/2aa7e1f3ab50e743537d1eca243fb0bff442b336) | 1 个目录，4 份权重，FlashVSR | 试用连续运动镜头。保持四个文件来自同一版本，和原版分目录存放。 |

[StarSample V2](https://github.com/Derpiesaurus/models/releases/tag/v2.0) 各版按作者发布页标为 CC0-1.0。[AnimeSharpV4](https://github.com/Kim2091/Kim2091-Models/releases/tag/2x-AnimeSharpV4)、[Adore](https://github.com/renarchi/Re-SISR/releases/tag/Adore) 和 [StarSample V3 HQ](https://github.com/Derpiesaurus/models/releases/tag/v3.0_pre-release1_HQ) 标为 CC BY-NC-SA 4.0。[Fallin](https://github.com/renarchi/Re-SISR/releases/tag/Fallin) 标为 CC BY 4.0。[FlashVSR 1.1](https://huggingface.co/JunhaoZhuang/FlashVSR-v1.1) 标为 Apache-2.0。

### StarSample V3 的两种运行方式

在相同的 16 帧素材上，分别使用作者的 HAT-iLN2 推理代码和 [9 月 20 日](https://github.com/Derpiesaurus/models/releases/tag/v3.0_pre-release_HQ)、[9 月 29 日](https://github.com/Derpiesaurus/models/releases/tag/v3.0_pre-release1_HQ)发布的原始权重。FP16 运行耗时分别为 19.89 和 19.91 秒，线条 SSIM 分别为 0.98386 和 0.98725。原生推理的计时范围与 CLI 不同。

结果表中的 `StarSample-3-HQ-pre1-192` 来自后一个版本，输入权重 SHA-256 为 `a0658ce10f9c3772689c3950c1a514b26615101ea850da6deea2840cb0cffc07`。用固定形状 1×3×192×192、FP32、opset 17 导出，交给 ONNX 后端分块。这份转换件的线条 SSIM 为 0.98702，色渗误差为 0.89。它在 256×144 输入的 2× 组里这两项成绩最好，渲染 16 帧用了 80.30 秒，同组 AnimeSharpV4 标准版用时 3.74 秒。320×320 窗口在这台 6 GB 显卡上耗尽显存。原始 safetensors 目前需要先转换，插件只对表中转换件的摘要显示对应短评。

复现时，将 [pre-release1 发布页](https://github.com/Derpiesaurus/models/releases/tag/v3.0_pre-release1_HQ)中的 `hat_iln2_infer.py` 和 safetensors 放在同一文件夹。在装有 PyTorch、NumPy、Pillow、safetensors 和 ONNX 的 Python 环境中，从该目录运行 `python -B hat_iln2_infer.py 2x_StarSample_pre-release1-V3.0_HQ.safetensors --cpu --onnx StarSample-3-HQ-pre1-192.onnx --onnx-size 192`，然后在插件里导入生成的 ONNX。此次用作者脚本复跑得到相同的文件摘要。

| 文件 | SHA-256 |
| --- | --- |
| 作者导出脚本 | `01c744de59341a3b5458ec8a67162c65d91cb1960ca5057ea9a5133bbb3c02dc` |
| 测试用 192×192 ONNX | `d8c20e44bdc7510c1bf7e23c315dfa46c4a720ca635d19d9ffc052defb988156` |

## 复测方法

1. 在项目 `tmp/` 下建立隔离目录。将便携 CLI、后端和模型放入该目录的 `runtime/`，从上面的 AniDoc 链接取得四段原片。把 `sample1.mp4` 至 `sample4.mp4` 放到 `inputs/`。保持原名称和内容。候选模型按上表导入。
2. 在项目根目录用带 NumPy 和 OpenCV 的 Python 执行以下命令。脚本从隔离 CLI 读取目录，跳过使用相同源权重的 TensorRT 项，写入 `quality/run01/`。完整目录、输入和输出均留在隔离目录。

```powershell
python -B -X utf8 cli/tests/model_quality_audit.py --root tmp/check --series run01 --refresh-catalogs
python -B -X utf8 cli/tests/model_quality_audit.py --root tmp/check --series run01 --rescore
python -B -X utf8 cli/tests/model_quality_audit.py --root tmp/check --series motion02 --match '^cuda/(GIMM-VFI|GMFSS|RIFE)/|^ncnn/RIFE/' --motion-clip sample2.mp4 --motion-size 640x384
python -B -X utf8 cli/tests/model_quality_audit.py --root tmp/check --series hd256 --upscale-size 960x540 --tile-size 256 --match '(2x-AnimeSharpV4(_Fast)?_RCAN(_PU)?|AniToon-RPLKSRS-242500-2x|Waifu2x-(Noise3-)?2x|2x_Adore_renarchi_fp32|2x_Fallin_soft_renarchi_fp32|2x_StarSample_V2\.0(_Lite)?-fp32-opset17)$'
```

3. `results.jsonl` 记录测试程序摘要、输入帧摘要、权重摘要、计时和参照分数，`results.csv` 汇总最终结果。`--rescore` 保留原始记录，用已生成的视频重新计分。单文件直接计算 SHA-256。目录按相对路径忽略大小写排序，依次追加 UTF-8 相对路径与文件字节，FlashVSR 只计四份权重。更换程序、权重或输入参数后另选结果目录。

## 内置模型来源

| 模型或系列 | 公开资料 | 训练用途与版本差异 |
| --- | --- | --- |
| AnimeJaNai HD/SD、V2/V3 | [作者说明](https://github.com/the-database/mpv-AnimeJaNai/blob/main/README.md) | 针对制作时放大的高清片源和低分辨率动画，区分不同版本的线色、景深与阴影。 |
| AnimeJaNai V3.1 Balanced/Performance、Sharp1 | [3.3.0 发布说明](https://github.com/the-database/mpv-AnimeJaNai/releases/tag/3.3.0) | 速度档位与 Standard、Sharp 的训练取向。 |
| AniSD 基础/AC/DC/DB/PS | [作者的套件文档](https://github.com/Sirosky/Upscale-Hub/wiki/✨-AniSD-Suite-Documentation-‐-Faithful-Anime-DVD-Restoration) | 面向 DVD 和网络标清片源。AC 和 DC 侧重清理，DB 处理色渗，PS 侧重保留原貌。 |
| AniScale2 各网络、Refiner | [作者的模型文档](https://github.com/Sirosky/Upscale-Hub/wiki/🌟-AniScale-2-&--AniScale-2-Refiner) | 不同网络处理线稿与虚化背景的特点，Refiner 用于修整线条。 |
| AniToon Small/标准/Large | [作者发布页](https://github.com/Sirosky/Upscale-Hub/releases/tag/AniToon) | 三种网络大小，面向老卡通和动画修复。 |
| OpenProteus | [作者发布页](https://github.com/Sirosky/Upscale-Hub/releases/tag/OpenProteus) | 高清、低噪声的实拍影视素材。 |
| Ani4K Compact | [作者发布页](https://github.com/Sirosky/Upscale-Hub/releases/tag/Ani4K) | 高清动画的细节保留。 |
| Nomos8k OTF strong/medium/weak | [作者上传的模型卡](https://openmodeldb.info/models/4x-Nomos8k-span-otf-strong)、[medium](https://openmodeldb.info/models/4x-Nomos8k-span-otf-medium)、[weak](https://openmodeldb.info/models/4x-Nomos8k-span-otf-weak) | 针对照片，按退化程度选择去噪强度。 |
| RealESRGAN x2plus/x4plus/anime 6B、General/WDN | [官方模型清单](https://github.com/xinntao/Real-ESRGAN/blob/master/docs/model_zoo.md)、[官方实现](https://github.com/xinntao/Real-ESRGAN/blob/master/inference_realesrgan.py) | 通用和动漫网络、6 个残差块的轻量版、General 与 WDN 的去噪取向。 |
| AnimeVideo v3 | [官方模型说明](https://github.com/xinntao/Real-ESRGAN/blob/master/docs/anime_video_model.md)、[NCNN 加载实现](https://github.com/xinntao/Real-ESRGAN-ncnn-vulkan/blob/master/src/main.cpp) | 动画逐帧增强，PTH 的 4× 网络和 NCNN 的 2×、3×、4× 图。 |
| Real-CUGAN Conservative | [官方说明](https://github.com/bilibili/ailab/blob/main/Real-CUGAN/README.md) | 温和放大，侧重保留原画风与纹理。 |
| Waifu2x | [作者仓库](https://github.com/nagadomi/waifu2x) | 动画和照片两类素材的放大、去噪及强度分级。 |
| DnCNN ColorBlind | [作者仓库](https://github.com/cszn/DnCNN) | 原尺寸清理强度未知的彩色高斯噪声。 |
| DenoiseH264 | [上游 RVE](https://github.com/TNTwise/REAL-Video-Enhancer/blob/v2-main/README.md) 与本机模型清单 | 原尺寸处理 H.264 压缩痕迹。 |
| APISR RRDB/DAT/GRL | [官方仓库](https://github.com/Kiteretsu77/APISR)、[CVPR 论文](https://openaccess.thecvf.com/content/CVPR2024/papers/Wang_APISR_Anime_Production_Inspired_Real-World_Anime_Super-Resolution_CVPR_2024_paper.pdf) | 针对动画制作过程中的画质退化，保留手绘线条与色彩。 |
| AnimeSR | [官方仓库](https://github.com/TencentARC/AnimeSR) | 利用相邻帧和递归特征修复动画。 |
| BasicVSR++ | [官方 BasicSR](https://github.com/XPixelGroup/BasicSR)、本项目后端实现 | 双向传播相邻帧信息，恢复视频细节。 |
| FlashVSR | [官方仓库](https://github.com/OpenImagingLab/FlashVSR)、本项目后端实现 | 单步扩散式时序超分。当前插件提供直接 2× 和 4× 输出。 |
| RIFE | [官方仓库](https://github.com/hzwer/ECCV2022-RIFE) | 利用两幅原画估计中间时刻的画面。 |
| GMFSS | [作者仓库](https://github.com/98mxr/GMFSS_Fortuna) | 基于运动和多层图像特征合成补间，Union 另有 RIFE 分支。 |
| GIMM F/R/LPIPS | [官方说明](https://github.com/GSeanCDAT/GIMM-VFI#GIMM-VFI-Models) | F 采用 FlowFormer，R 采用 RAFT。LPIPS 版本在训练中增加感知损失。 |

RealHatGAN、RealESRGAN JP Illustration、ModernSpanimation、BHI 和 Sudo Shuffle 的多款变体按各自输出记录线条、色渗与暗部差异。可在[结果表](model-quality-2026-12-26.csv)中按完整模型编号和权重摘要定位。模型悬停提示由 `cli/tests/ModelMetadataUi` 的 `--tooltips` 探针校验。
