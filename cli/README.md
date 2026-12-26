# videoenhancer CLI

`videoenhancer.exe` 是 `Video Enhancer GUI`（`rve-backend.py`）的命令行中转工具：
把 `-i / -modelpath / -interp-model / -ffmpeg-settings` 等简化参数翻译成后端参数并启动
`python\python\python.exe python\backend\rve-backend.py`，实现"命令很舒服"的视频超分辨率处理。

## 配置

`CoreRoot` 永远固定为 `videoenhancer.exe` 所在目录，不读取或写入路径 INI。便携安装器会把运行文件复制为
`3FUI\Plugin\videoenhancer\videoenhancer.exe`，并在同级建立 `models`、`python`、`bin`
三个便携核心目录；插件 DLL 单独保留在 `3FUI\Plugin` 根目录，3FUI 加载后会自动识别子目录 EXE。
配置、缓存、临时文件和更新文件分别保存在同级的 `videoenhancer.plugin.json`、`cache`、`.work` 和 `.update` 中。
启动时只读取插件目录内的配置。需要导入旧版 AppData 配置时，请按手动安装包说明执行迁移命令。

## 构建（单文件）

要求：CLI 使用 .NET 10 SDK，完整解决方案还需要 .NET 11 SDK；打包还需要 PowerShell 7。
插件编译依赖由 NuGet 还原，无需外部宿主 DLL。实际运行插件的宿主须提供
LakeUI 5.501 或更新的 5.x。
只发布未改名的 CLI 单文件时，直接发布 CLI 项目；该命令不构建或嵌入插件：

```powershell
dotnet publish .\VideoEnhancer.csproj -c Release
```

产物仅为标准发布目录中的
`bin\Release\net10.0-windows\win-x64\publish\videoenhancer.exe`，不会生成
`Artifacts`。需要安装程序和手动安装包时，在仓库根目录发布整个解决方案：

```powershell
dotnet publish .\VideoEnhancer.slnx -c Release
```

解决方案发布会构建插件、CLI 和图形安装程序；在仓库根目录的 `Artifacts` 中生成
`videoenhancer.exe`、`VideoEnhancerInstaller.exe` 和包含 DLL、EXE 与安装说明的
`VideoEnhancer.zip`。作为 3FUI 插件使用时，ZIP 内的程序放在
`Plugin\videoenhancer` 中运行，并与 `bin\`、`python\`、`models\` 同级。
可用 `VIDEOENHANCER_ARTIFACTS_DIR` 改变发布输出目录，相对路径以仓库根目录为基准。
插件安装目录通过 `VIDEOENHANCER_PLUGIN_DIR` 或 `PluginInstallDir` 指定，默认只生成本项目产物。

## 用法

```text
videoenhancer.exe -i <输入视频> -modelpath <模型目录> -ffmpeg-settings "<FFmpeg 参数 + 输出路径>"
videoenhancer.exe -i <输入视频> -interp-model <补帧模型> [-no-upscale] -ffmpeg-settings "<FFmpeg 参数 + 输出路径>"
videoenhancer.exe -i <输入视频> -no-upscale -backend cuda -interp-model <CUDA 补帧模型> -ffmpeg-settings "<FFmpeg 参数 + 输出路径>"
```

- `-i` / `--input`：输入视频路径，含空格时加双引号。
- `-modelpath` / `--modelpath` / `--model`：放大模型（完整路径 / models 下相对路径 / 模型名），省略用默认模型。NCNN、CUDA、TensorRT 都会递归搜索 `models` 的分类子目录，并排除独立的 `models\Frame-Interpolation` 和旧 `models\RIFE` 补帧目录；配合 `-no-upscale` 时可不提供（仅补帧模式）。
- `-interp-model` / `--interp-model`：补帧模型，优先放在 `models\Frame-Interpolation` 并使用架构相对路径，如 `RIFE/rife-v4.25`、`GIMM-VFI/gimm-vfi`、`GMFSS/gmfss`；旧 `models\RIFE` 目录继续兼容。NCNN 使用含 `.param/.bin` 的目录，CUDA 递归识别 `.pth/.pt/.pkl`；TensorRT 目前只支持 RIFE `.pth/.pt/.pkl`，首次使用时由 RVE 按实际输入尺寸和当前 GPU 自动构建 Engine，GIMM/GMFSS 暂不提供 TensorRT。
- `-interp-factor <N>`：补帧倍率（帧率倍数，默认 2，需大于 1；透传给 RIFE `--interpolate_factor`）。
- `-interp-backend <ncnn|cuda|tensorrt>`：独立补帧后端；NCNN 使用模型目录，内置 RIFE 以 FP32 处理 RGB48，4.7 在 CPU 上运行，其他四款使用 Vulkan。旧目录的其他计算图使用 RGB24 兼容接口。CUDA/PyTorch 使用权重文件，TensorRT 从 RIFE 权重自动构建 Engine。GIMM-VFI 与 GMFSS 选择后会自动切换到 CUDA。
- `-scene-threshold <N>`：转场检测阈值，使用 RVE 官方外部 0-10 标尺，默认 4；数值越低越敏感，越容易跳过转场处的插帧，直接透传给 RVE。
- `-dynamic-optical-flow`：CUDA/PyTorch 的 RIFE 和 GMFSS 按帧对调整光流尺度。GIMM-VFI 根据画幅选择固定尺度。
- `-tile-size <N>`：超分分块边长，0 表示 RVE 默认处理（不按显存自动试探）；显式值是输入帧边长，用于降低峰值显存但会增加处理时间。NCNN、CUDA/PyTorch、TensorRT 和动态输入 ONNX 可指定分块。固定输入 ONNX 使用模型自带的窗口，FlashVSR 单独管理分块。
- 非方形像素片源按存储像素处理。普通超分、补帧、RTX 和固定倍率分段在用户滤镜前恢复像素宽高比。自定义 `setsar` 或 `setdar` 仍按命令中的顺序生效。
- `-process-order <upscale-first|interp-first>` 选择先超分或先补帧。常规 RVE 组合在同一后端内逐帧传递，跨后端时使用 FFV1 无损中间视频，SDR 和 HDR 均为 `gbrp16le`，任务结束后自动清理。
- RVE 主画面以 RGB48 传递。旧版 NCNN RIFE 兼容接口会把插帧输入转为 RGB24，再扩回 RGB48。检测到 PQ 或 HLG 时，NCNN、ONNX 和 FlashVSR 超分会拒绝处理。
- RTX VSR 的通用帧管道以 10 位 P010 传给 FFmpeg，RTX HDR 使用 10 位 RGB。RVE 接 RTX 前会转换为 10 位 4:2:0，选择 16 位导出也无法恢复转换时舍弃的信息。需要 10 位成片时，选择支持 10 位的编码器和像素格式，例如 `-c:v libx265 -pix_fmt yuv420p10le`。自定义滤镜和编码器仍可能降位。
- `-backend <ncnn|cuda|tensorrt|onnx|flashvsr>`：推理后端。`ncnn`（默认，Vulkan）；`cuda`（PyTorch）——
  放大模型使用 `models` 及子目录下的 `.pth/.pt/.pkl/.ckpt/.safetensors` 文件（如 `PTH/AnimeJaNai-V2-2x-Compact-36K`），
  补帧模型使用 `models\Frame-Interpolation` 下的 `.pth/.pt/.pkl` 文件；超分与补帧可独立使用。
  `tensorrt` 超分选择支持转换的 PyTorch 或 ONNX 源模型，任务启动时按当前 GPU、输入宽高、输出倍率、分块、精度及转换器版本自动生成或复用 `models\Engine-Cache\TensorRT-Auto` 中的 Engine；不再使用远端预置 `.engine`。补帧只选择 RIFE 权重并自动生成 flow/encode Engine，统一写入 `models\Engine-Cache\RIFE\<模型>`，权重或运行时变化会使用新缓存，加载失败会删除成对缓存后自动重建。NCNN 使用递归发现的 `.param/.bin` 模型文件夹。放大模型列表统一以相对 `models` 的路径显示。
- `-no-upscale`：不放大（仅补帧模式，需配合 `-interp-model`）。
- `--inspect-interp-model <权重>`：读取 `.pth/.pt/.pkl` 内部结构并输出架构及 CUDA/TensorRT 能力 JSON，不用文件扩展名或目录名猜测。
- `--inspect-upscale-model <权重>`：安全读取 PTH/PT/CKPT/safetensors 或 ONNX，输出架构、用途、倍率、输入尺寸和后端能力。
- `--import-model <文件、目录或压缩包>`：预检模型并计算 SHA-256；通过后事务安装到 `models\User`，同时生成用户能力清单。支持 PyTorch/safetensors、ONNX、NCNN param+bin 及 ZIP/7Z/TAR 等压缩包；失败模型不会进入工作台下拉栏。
- `--list-model-catalog` / `--list-interp-model-catalog`：按当前后端输出结构化模型列表，包含稳定 ID、架构大类、倍率、来源和后端能力，供 LakeUI 二级模型菜单使用。
- `--list-user-models --json`：输出用户模型的完整能力清单，供模型导入页列表使用。
- `--update-user-model <ID>`：与 `--user-architecture`、`--user-purpose`、`--user-scale`、`--user-input-multiple`、`--user-backends` 配合修正自动识别结果；写入前会校验格式、任务和后端组合。
- `--delete-user-model <ID>`：删除用户模型的安装文件/目录，并同步移除能力清单记录；插件模型导入页会在确认后调用此命令。
- `--prepare-interp-engine <RIFE 权重> --prepare-width <宽> --prepare-height <高>`：调用 RVE 的真实 RIFE flow/encode 路径预构建 TensorRT Engine；可加 `--prepare-static-shape`。该命令不经过单帧超分转换器。
- `-ffmpeg-settings`：FFmpeg 编码参数片段，**最后一个参数是输出文件路径**（无 `-o`），末尾 `-y` 表示覆盖。
  - 自动处理：`-map` 流映射会被移除（后端写进程自带映射），`-map_metadata 0` / `-map_chapters 0` 改写为 `1`；
  - 进度行按每秒 1 行节流输出，避免界面闪烁；
  - FPS 精确重算：用「已渲染帧数 / 有效耗时（总耗时 − 暂停耗时）」计算并保留两位小数
    （后端自报为取整且包含暂停时间），ETA 按相同速率重算；暂停状态来自 `-pause-shm` 共享内存字节。
- `-h`：帮助（含固定便携目录说明）；`-scale <N>`：强制倍率；`--list-models` / `--search-models`：按后端递归列出 `models` 子目录中的放大模型，并排除补帧目录；`--list-interp-models`：列出 `models\Frame-Interpolation` 与旧 `models\RIFE` 下的兼容补帧模型（CUDA 列全部权重，TensorRT 只列可自动构建的 RIFE 权重；均可用 `--json` 输出一行 JSON 数组，供插件下拉框解析）；`--check`：仅检测环境。
- `-pause-shm <ID>`：透传暂停共享内存名（供插件暂停/恢复后端）；`-stop-shm <ID>`：停止共享内存名。字节变为 1 时，命令行等待 FFmpeg 封装并以 130 退出。新建 MP4 保留已完成的画面，插件按宿主设置清理确认残缺的文件。目标已存在且指定 -y 时，视频先写到插件的 .work 目录，完整任务成功后再替换原文件。
- `--debug-split`：仅打印 `-ffmpeg-settings` 的拆分结果（`custom_encoder` / `output` / `overwrite`），用于调试 -map 剥除逻辑。

PowerShell 示例：

```powershell
.\videoenhancer.exe -i "D:\videos\input.mp4" -modelpath RealESRGAN-AnimeVideoV3-2x `
    -ffmpeg-settings '-c:v libx264 -preset medium -crf 18 -pix_fmt yuv420p -c:a copy "D:\videos\out.mp4"'

# 仅补帧（2 倍帧率，不放大）：
.\videoenhancer.exe -i "D:\videos\input.mp4" -no-upscale -interp-model rife-v4.25 `
    -ffmpeg-settings '-c:v libx264 -preset medium -crf 18 -pix_fmt yuv420p -c:a copy "D:\videos\out_60fps.mp4"'

# 补帧 + 放大：
.\videoenhancer.exe -i "D:\videos\input.mp4" -modelpath RealESRGAN-AnimeVideoV3-2x -interp-model rife-v4.25 `
    -ffmpeg-settings '-c:v libx264 -preset medium -crf 18 -pix_fmt yuv420p -c:a copy "D:\videos\out.mp4"'

# CUDA 推理（PyTorch，仅补帧，需要 models\Frame-Interpolation\RIFE\*.pth）：
.\videoenhancer.exe -i "D:\videos\input.mp4" -no-upscale -backend cuda -interp-model rife46 `
    -ffmpeg-settings '-c:v libx264 -preset medium -crf 18 -r 60 -c:a copy "D:\videos\out_60fps.mp4"'

# CUDA 超分（PyTorch，需要 models\*.pth 放大模型）：
.\videoenhancer.exe -i "D:\videos\input.mp4" -backend cuda -modelpath AnimeJaNai-V2-2x-Compact-36K `
    -ffmpeg-settings '-c:v libx264 -preset medium -crf 18 -pix_fmt yuv420p -c:a copy "D:\videos\out_cuda.mp4"'
```

## 环境检测

启动时自动检测（任一缺失即报错退出）：

- 3FUI“工作目录”中的 `ffmpeg.exe` / `ffprobe.exe`（默认也可放在 3FUI 根目录；插件旧版 `bin\ffmpeg` 仅作为回退）
- `python\python\python.exe` + `python\backend\rve-backend.py` + python 库
- `models\` 模型库（含 `.param` / `.bin` 的模型文件夹）
- `models\Frame-Interpolation\` 补帧模型库（NCNN：含 `.param/.bin` 的子文件夹；CUDA：`*.pth/*.pt/*.pkl`；TensorRT：`RIFE/*.pth/*.pt/*.pkl`，Engine 首次使用自动生成；缺失时仅提示，不影响纯超分）
- `models\RIFE\` 旧版补帧目录（只为已有安装和配置保留兼容读取，新下载不再写入）

`--check` 会额外运行 `ffmpeg -version`、`import numpy, cv2` 与后端 `--version` 做功能验证。

## ModelScope 镜像

模型下载默认使用 `AerithDream/VideoEnhancer-Models`。如需切换到其他 `owner/name` 仓库，设置环境变量 `VIDEOENHANCER_MODELSCOPE_DATASET`。

下载列表支持 `BasicVSR++` 与 `Frame-Interpolation` 分类。补帧压缩包解压到 `models\Frame-Interpolation`，并在其 `.downloads` 子目录写入逐包安装标记，因此清理下载压缩包后仍能准确识别每个资源是否已安装。

私有仓库需要设置 `VIDEOENHANCER_MODELSCOPE_TOKEN` 或 ModelScope SDK 通用的 `MODELSCOPE_API_TOKEN`。CLI 不会把令牌写入配置文件，也不会读取 `modelscope login` 生成的 Python pickle Cookie；下载私有文件时使用进程内 HTTP 客户端，避免令牌出现在 aria2 命令行参数中。

## Backend 更新与完整修复

`--update-backend` 默认选择下载量最小的增量补丁链。更新器会先下载、校验并解析整条链，再开始改动后端；若某个文件已经等于后续补丁的目标哈希，会保留该文件并继续推进版本标记。无版本标记的后端如果被旧版哨兵误判到较新起点，更新器会在前置条件失败且事务已回滚后向前补入上一层补丁重试。无法确认的本地修改仍会安全回滚并输出 `BACKEND_FULL_REQUIRED|`。界面随后显示“下载完整修复包”，经用户确认后使用 `--update-backend --force-backend-full` 跳过增量补丁并事务安装通道中的完整 Backend；不会在未确认时自动下载数 GB 完整包。

## 插件自动更新

插件以 GitHub Release 为唯一版本标准：优先读取 `maxzrb/VideoEnhancer` 的 `releases/latest` 及其 `stable.json` 清单资产；GitHub 不可达时读取 ModelScope `stable.json` 兜底。可用 `VIDEOENHANCER_UPDATE_GITHUB_REPO=owner/name` 覆盖检查仓库，`VIDEOENHANCER_UPDATE_GITHUB_TOKEN` 供私有仓库或提高 API 限频使用。更新包下载首选 ModelScope 数据集 `AerithDream/VideoEnhancer-Releases`（可用 `VIDEOENHANCER_UPDATE_DATASET=owner/name` 切换），失败时回退 GitHub Release 资产；两源都校验清单中的大小与 SHA-256。发现更高 SemVer 后必须由用户确认。

发现新版本后，用户在插件界面确认，程序下载并校验运行 EXE，等待 3FUI 退出后更新 EXE/DLL 并重启 3FUI。独立的 `aria2-next`、模型和用户配置会保留。

## 目录结构

```text
Video Enhancer\              # 本 CLI 项目
  VideoEnhancer.csproj
  Program.cs
  README.md
FFmpegFreeUI\Plugin\
  videoenhancer.3fui.dll
  videoenhancer\
    videoenhancer.exe
    bin\ffmpeg\ffmpeg.exe   # 仅旧版兼容回退，可不安装
    python\python\python.exe
    python\backend\rve-backend.py
    models\...
```


归档预检、解压及 7z 创建统一调用独立 `bin/7zip/7za.exe`，支持 7z/ZIP/TAR/GZip/XZ/BZip2/Zstd，不支持 RAR。完整包独立安装 FFF.Native DLL 和许可证说明，运行 EXE 更新保留已有组件；项目 MIT、LakeUI 赞助授权与 Python RVE 集成 AGPL 范围见根目录 LICENSE-SCOPE.md。

源码与二进制分开打包：VideoEnhancer-Source.zip 含项目源码及第三方对应源码，安装器与手动安装 ZIP 仅含运行文件、许可证和来源说明。

独立源码附件统一为 VideoEnhancer-<version>-source.zip，仅上传 GitHub Release；ModelScope 不上传源码附件。
