# videoenhancer.3fui.dll — FFmpegFreeUI（3FUI）视频超分插件

为 3FUI 提供视频超分、运动补帧、模型管理和实时预览。启用后，在 3FUI 中添加任务即可使用插件处理视频。

## 安装

1. 双击 GitHub Release 中的安装程序，点击“选择目录”，选择包含 `FFmpegFreeUI.exe` 或 `FFmpegFreeUI.x64.exe` 的 3FUI 根目录，然后点击“安装”。安装后的目录结构为：
   ```
   <主程序目录>\Plugin\videoenhancer.3fui.dll
   <主程序目录>\Plugin\videoenhancer\videoenhancer.exe
   <主程序目录>\Plugin\videoenhancer\bin\...
   <主程序目录>\Plugin\videoenhancer\python\...
   <主程序目录>\Plugin\videoenhancer\models\...
   ```
2. 重启主程序，左侧最下方出现「视频超分」页面。

## 使用

页面采用 LakeUI `ModernTabListControl` 插件内左侧纵向导航，纵列底色透明并采样宿主背景。
导航按 3FUI 参数面板的尺寸与文字层级组织，并把「超分工作台」独立成块：

```text
┌─────────────────────────┬ 超分参数 / 补帧参数 / HDR 映射           ┐
│ 插件总开关 [开关] 已启用│ 蓝色分组标题                             │
│ 超分工作台              │ [彩色参数名] [编辑器]  栏外说明文字       │
│ 超分参数                │                                          │
│ 补帧参数                │ 对齐字段行，不使用内容滚动                │
│ HDR 映射                │                                          │
│ 媒体处理                │                                          │
│ 实时预览 / 图片 / 分段  │                                          │
│ 模型管理                │                                          │
│ 模型下载 / 转换 / 导入  │                                          │
│ 扩展工具                │                                          │
│ 右键超分 / 使用教程     │                                          │
└─────────────────────────┴──────────────────────────────────────────┘
```

纵列顶部只保留一条紧凑主开关控件区，直接显示启用、关闭或程序缺失状态；完整处理程序路径
位于状态文字的悬停提示。状态栏空闲时只显示“就绪”，仅在处理程序缺失时显示错误路径。
「超分工作台」依次包含超分参数、补帧参数和
HDR 映射三个页面，不再保留工作台总览或处理程序占位页。导航恢复四组蓝色标题：
「超分工作台」「媒体处理」「模型管理」「扩展工具」，不再保留搜索框。窗口较高时使用
30 DIP 标准标题，`800×520` 最小视口自动压缩到 18 DIP，保证纵列仍不滚动。纵列宽
196 DIP，条目文字使用 6 DIP 左内距，四组标题之间保留三条半透明分界线。
三个工作台页均采用无滚动分组布局；本机 144 DPI、`800×520` 完整显示，96/120/144/192 DPI
的缩放与 `960×640` 以上内容布局由 UI 探针覆盖。

### LakeUI 参数页标准

- 透明窗口样式下，插件内容根内边距取 3FUI 的 `10 DIP`，因此二级纵列紧贴宿主一级纵列；
  页面内容仍保留 3FUI 参数页的 `20 DIP` 内边距。
- 字段行高 `42 DIP`、控件高 `32 DIP`、字段顶部留白 `10 DIP`、多控件间隔 `10 DIP`；
  每页首组标题从内容顶端开始并使用 `32 DIP` 高度，后续分组标题高 `52 DIP`，
  与字段之间用 `20 DIP` 顶部留白拉开功能间隔。
- 下拉框不照搬参考页适合短英文参数的 `180 DIP`。插件按“中文前缀宽度 + PrefixGap +
  最长可见选项 + 左右内边距 + 下拉箭头”测量并统一为 `300 DIP`，同页所有选择控件同宽。
- 说明文字紧跟控件单元格，使用 `2 DIP` Margin 与 `10 DIP` 左 Padding，不再额外叠加列间距。
- 栏外说明使用 `9 pt` 次级字号，保证在窄页中单行完整显示。各页不再重复绘制页面标题，
  只保留首个分组标题并承接原页头说明。
- 分组说明末尾不追加句号，避免最后一个标点被挤到独立一行；顶部主开关状态继续保留
  处理程序路径的信息图标与悬停提示。
- 参数色由 `LakeParameterTone` 统一映射：推理 `Orange`、变换 `YellowGreen`、
  时序 `MediumPurple`、HDR `Violet`；页面代码不直接散落颜色。
- 分组标题、字段说明和下拉框都有独立探测：标题不可裁切、最长选项不可截断、三个工作台页
  在四档 DPI 下均不得产生内容滚动。

### 超分工作台

1. 「插件总开关」（BooleanSwitch，纵列顶部）——处理程序固定为
   `<主程序目录>\Plugin\videoenhancer\videoenhancer.exe`，完整路径可在右侧状态的
   悬停提示查看；程序缺失时底部状态栏会显示错误路径。启用后：
   - 「准备文件 → 加入编码队列」按钮被钩子接管；
   - 3FUI 6.6.11 的增强任务在入队时读取「主要编码任务」分配的 FFmpeg 和 FFprobe。切换版本后重新入队生效，已指定的目录缺少组件时会提示路径。普通任务和质量评测沿用宿主设置。
   - 宿主按功能目录固定启动 `ffmpeg.exe`，插件在 `videoenhancer/.queue/` 下以这个文件名保存中转程序副本，并用独立的数值键登记目录。它与原版 FFmpeg 分开存放，请勿把此目录指定为主编码目录。队列自恢复由宿主开关控制。
   - 旧宿主仍用全局替代进程。关闭插件后，新任务交回宿主处理。
2. 「超分开关」（BooleanSwitch）——打开时启用放大（需先开启插件总开关，可与补帧组合）；
   右侧「推理后端」使用短名称 `NCNN`（默认）、`CUDA`、`TensorRT`、
   `ONNX Runtime`、`FlashVSR`、`BasicVSR++` 和 `RTX VSR`；
   「放大模型」使用 LakeUI 原生二级菜单，调用 `--list-model-catalog` 获取结构化能力，
   按“架构大类 → 具体模型”显示；配置仍保存稳定的 models 相对路径。
3. 「补帧开关」（BooleanSwitch）——打开时启用 RIFE、GIMM-VFI 或 GMFSS 补帧，可与超分组合；
   使用 BasicVSR++ 时，开启补帧或视频超分会先询问是否关闭已开启的另一项。取消后保留原设置。
   「补帧模型」同样使用结构化二级菜单，按 RIFE、GMFSS、GIMM 等架构分组；
   「补帧倍率」下拉框（2/3/4/8 倍）直接保存并作为 `-interp-factor` 传给 videoenhancer.exe，不再弹出手动帧率提示。

### 实时预览

- 中央使用 LakeUI `PixelPictureBox` 预览已完成帧；兼容旧版 `Image` 和新版 `Source`，
  同尺寸新图也会替换图像源。GPU 表面读回回归覆盖实际插件显示回调，不以属性赋值代替绘制验证。
- 顶部「选择预览哪个」`ModernComboBox`：自动枚举编码队列中所有正在执行的任务
  （默认选中最上面的一个）；切换预览对象即时生效。
- 帧源：优先读取任务输出文件并用 ffmpeg 抽取最新帧；对于**直接处理视频**
  （未走超分中转、由 3FUI 原生 ffmpeg 执行）的任务，读取 3FUI 自身进度
  （`task.进度.当前时间`）并用 ffprobe 探测输入文件帧率（`avg_frame_rate`，
  结果缓存）估算帧号后从输入文件抽帧，状态栏标注「原生 ffmpeg」。
- 抽帧策略（修复黑屏）：实测正在写入的 MKV 用 `-sseof` 抽帧必然失败
  （“File ended prematurely”），而用 `-ss` 定位到已写入区域可以成功。
  因此改为按已知进度 `-ss (进度-0.2s)` → 回退 `-1.0s` → `-2.0s` → `-sseof -0.2`
  逐级尝试输出文件，全部失败再回退输入文件；CLI 中转任务没有原生进度时，
  用遥测 `帧号 ÷ 输入帧率` 换算内容位置。抽帧失败会把原因显示在状态栏
  （3 秒后消失），不再无声黑屏。
- 音频/ffprobe 步骤不抽视频帧；步骤或进程变化、视频时间回退、输出截断时重置游标并取消旧抽帧。
  分步编码从当前步骤的实际命令解析临时视频输出，不等待最终封装路径。
- 切换判定：固定间隔模式下，时间到达且「输出至少增长 64KB 或已有新进度」
  才切换；进度相对上次抽帧累计，不在每次轮询时覆盖，也不要求慢速任务积累0.25秒内容。
  调度轮询100ms，两次抽帧开始之间至少间隔 `max(0.5, 所选切换间隔)` 秒；
  抽帧单航班，忙碌期间不叠加请求，完成后按最新位置重新判断，避免进程风暴。
  抽帧格式改用 `mjpeg -q:v 2`（解码更快、内存占用更小）。
- 底部「切换频率」下拉框：`0.5 秒 / 1 秒 / 2 秒 / 3 秒 / 关键帧模式`；
  关键帧模式异步读取有界时间窗口中的视频包PTS和关键帧标记，不做全量解码；
  命中新关键帧才切换，PTS为0的首帧也有效。未命中仍记录探测文件大小，文件未增长不重扫。
  关键帧抽取成功后才提交显示游标；未写完整的帧按最小间隔重试，不提前消费，也不以输入帧冒充输出关键帧。
- 关键帧与输入帧率探测都使用异步管道读取及进程等待，2500ms超时后结束子进程。
  切换频率、任务、隐藏或停止预览会取消旧探测/抽帧，不让旧任务画面覆盖新选择。
- 说明文字：「处理速度较慢时，可能存在预览停顿」。
- 本页不依赖插件总开关；页面不可见时轮询自动暂停（消除切页动画卡顿）。

### 已移除的对比工具

四宫格对比功能已移除；1.3.13 同时删除旧窗体、视频槽控件及拼接/字幕生成代码，实时预览继续使用独立预览页。

### 模型转换器

- 可选择或直接拖入 `.pth/.pt/.pkl`。页面会读取权重内部结构：普通 `.pth` 放大模型调用 `convert_tensorrt.py`，RIFE 权重调用独立的 flow/encode TensorRT 构建流程，不能互相混用。
- 全部 Engine 统一存放在 `models\Engine-Cache`：自动超分为 `TensorRT-Auto`，手动转换为 `TensorRT-Personalized`，RIFE 补帧为 `RIFE`。缓存可整体删除后自动重建。
- 页面说明 TensorRT 的推理效率优势、离线转换特性，以及 Engine 应在实际使用设备上重新编译。

### 模型导入

- 点击「实测模型来源」，按用途打开模型发布页。选择 StarSample V2、Adore 或 Fallin 时下载 FP32 ONNX 版，AnimeSharpV4 选择 safetensors。FlashVSR 1.1 的四份权重放到同一个文件夹，再用「选择模型文件夹」导入。
- 支持选择或拖入 PTH、PT、PKL、CKPT、safetensors、ONNX、NCNN param/bin 文件夹，以及 ZIP、7Z、TAR 等压缩包。
- 导入前在临时区预检架构、用途、倍率、通道、输入尺寸要求、精度和后端能力，并按 SHA-256 去重；失败文件不会进入正式模型列表。
- 通过后事务安装到 `models\User\Upscale`、`Interpolation` 或 `Restoration`，并写入 `models\User\model-catalog.json`。1× 修复模型可在支持的后端中选择，默认保持原尺寸。
- 工作台按后端和模型架构分组。悬停在已实测的模型上可以查看画面特点。改名后的导入文件按内容匹配介绍。
- 处理图片、视频和分段任务时，插件从 ONNX 图识别输入限制。Adore 和 Fallin 至少需要 40×40 像素，宽高对齐到 4 的倍数。StarSample V2 HQ 对齐到 16 的倍数。插件自动补边并裁回目标尺寸，旧清单可以直接使用。
- 已导入模型以 LakeUI 列表展示；双击模型会展开两列能力编辑器，可修正架构、用途、倍率、输入尺寸倍数与后端。文件路径、格式和 SHA-256 保持只读，修正后立即刷新工作台下拉列表。
- 选中用户模型后按 `Delete`，或在模型行上单击右键选择「删除用户模型」；确认后会同时删除 `models\User` 中的安装文件/目录、能力清单记录，并刷新工作台模型菜单。

### 队列执行流程

1. 在「准备文件」页添加视频、在参数面板设置 FFmpeg 编码参数（命令行模板），
   点击「加入编码队列」：
   - 每个文件生成一条编码队列任务；
   - 任务命令 = `-i "<输入>" [-modelpath "<放大模型>"] [-interp-model "<补帧模型>" -backend <ncnn|cuda> -interp-factor <N> -no-upscale] -ffmpeg-settings "<参数面板生成的 FFmpeg 参数 + 输出路径>"`；
   - 任务自动切换到「编码队列」页显示。
2. 队列执行时由 videoenhancer.exe 启动 rve-backend：
   - 日志中的 `FPS: … Current Frame: … ETA: …` 与
     `Total Output Frames: …` 会被插件解析并写回任务进度
     （百分比 / 效率 / 剩余时间 / 当前阶段「视频超分」）；
     FPS 保留两位小数，由 videoenhancer.exe 按「排除暂停时间的有效耗时」精确重算；
   - 进度文本每秒更新一次，灰色参数区保持显示、不再闪烁；
   - 输出文件大小每 2 秒刷新一次（`输出大小文本 / 输出大小KB`）。
3. 除「准备文件」按钮外，编码队列页的拖入文件、右键菜单「添加文件到队列」也走同样的中转（任务命令含 `-pause-shm` / `-stop-shm`）。
4. 编码队列**单个任务右键 → 「预览输出」**：自动切换到 3FUI 主界面左侧「视频超分」页
   并选中该任务（任务未开始时会记住选择，开始执行后自动选中）。
   「预览输出」与插件总开关无关：插件加载即挂载（每 2 秒同步一次），队列窗体实例
   重建后也会自动恢复；右键时先确保菜单项存在再显示菜单。
4. 暂停/恢复：队列页的「暂停/恢复」按钮与空格键会先把暂停字节写入后端共享内存（`-pause-shm`），后端自行暂停/恢复。
5. 停止：队列页「停止」按钮被插件接管——向 `-stop-shm` 共享内存写停止字节，videoenhancer.exe 优雅结束（已处理部分正常写入输出文件，退出码 130）；不再调用 3FUI 原停止逻辑（原逻辑立刻 Kill 中转进程会丢弃输出）。任务状态置为「已停止」。
6. 关闭「插件总开关」后恢复原「加入编码队列」处理器。6.6.11 已入队的增强任务仍保留中转入口。

## 配置

插件配置固定保存在
`Plugin\videoenhancer\videoenhancer.plugin.json`
（Model / Enabled / UpscaleEnabled / InterpEnabled / InterpModel / InterpFactor / Backend 等）。
`ExePath` 不再持久化，也不能由环境变量覆盖；插件只使用 DLL 同目录下
`videoenhancer\videoenhancer.exe`。运行缓存、工作文件和更新文件分别位于同目录的
`cache`、`.work` 和 `.update`。

## 自动更新

插件页面加载后会在后台向 GitHub `maxzrb/VideoEnhancer` 的 `releases/latest` 检查更新，底部也可手动点击“检查更新”。发现新版本时，用户确认后下载并校验更新包。

模型下载页会显示 `Plugin/videoenhancer.exe` 资源，但“下载全部”会排除当前插件 EXE；正式升级使用底部“检查更新”入口。插件本体不混入模型解压目录。

插件下载并校验更新 EXE 后，等待 3FUI 退出，再替换运行 EXE 与插件 DLL，失败时回滚并重启 3FUI。`aria2-next`、模型和配置会保留。下载首选 ModelScope 镜像，失败回退 GitHub Release 资产（`VIDEOENHANCER_UPDATE_DATASET=owner/name` 可覆盖）；版本检查首选 GitHub、失败时使用 ModelScope，检查仓库可用 `VIDEOENHANCER_UPDATE_GITHUB_REPO=owner/name` 覆盖；配置中的 `AutoCheckUpdates` 可关闭启动后台检查。

## 构建

推荐在仓库根目录通过解决方案构建：

```powershell
dotnet build .\VideoEnhancer.slnx -c Release
```

也可以只构建插件：

```powershell
dotnet build .\VideoEnhancerPlugin\VideoEnhancerPlugin.vbproj -c Release
```

项目会生成
`VideoEnhancerPlugin\bin\Release\net11.0-windows10.0.17763.0\videoenhancer.dll`，
同时暂存为 `VideoEnhancerPlugin\obj\plugin-artifact\videoenhancer.3fui.dll`。
CLI 发布时会将其作为 `videoenhancer.3fui.dll` 放入
`Artifacts\VideoEnhancer.zip`。附加
`"-p:PluginInstallDir=Artifacts\test-host\Plugin"` 或设置 `VIDEOENHANCER_PLUGIN_DIR` 可直接复制到测试宿主，
不需要从 ZIP 中手动提取。

构建只需要 .NET 11 SDK 和 NuGet 依赖，不需要宿主 DLL 或相邻源码仓库。
`HostRuntime.vb` 在运行时访问进程内已加载的宿主，任务和进度写入直接作用于原对象。
安装路径相对仓库根目录解析，未指定时不复制到任何宿主目录。
LakeUI 编译引用通过 NuGet 固定为 `5.606.0`，
目标平台为 Windows 10 1809 或更新版本。运行时由宿主提供 LakeUI `5.602` 或更新的 5.x，
插件包不附带 LakeUI。本项目按已取得的上游赞助许可证使用，独立发布者须自行满足适用授权，详见根目录 LICENSE-SCOPE.md。

### 页面代码结构

插件运行时页面按照职责拆分：

- `Pages/PluginPanel.*Page.vb`：对应页面的布局、事件和业务逻辑；`PluginPanel.vb`
  只保留主面板、共享主题、页签协调和生命周期。
- 这些页面文件仍是 `PluginPanel` 的 Partial Class，不提供独立 Visual Studio Designer
  页面。这样可以避免设计器进程实例化完整 LakeUI 插件控件树而空白或卡死。
- 主面板以 96 DPI 创建完整控件树后启用 `AutoScaleMode.Dpi`，与 3FUI
  原生窗体保持一致。`LakeLayoutPanel.vb` 中的布局容器记录框架缩放比例，固定行列、
  字段标题和滚动内容高度据此换算，重新布局不会恢复为未缩放的像素尺寸。
- 常规页面沿用紧凑的 96 DPI 尺寸；超分工作台使用 42 高字段行、32 高编辑器和
  10 的顶部留白，参数名按推理、倍率、补帧和 HDR 语义着色。共享比例定义在
  `PluginPanel.vb`，各页面在对应 VB 文件中安排布局。
- 旧安装中的同名布局 JSON 不再影响界面；安装器仍保留对已知旧文件的迁移清理能力。

## 宿主兼容说明

- 依赖 3FUI 插件约定（`插件管理.vb`）：
  程序集名 + `.Entry` 类型、静态 `Entry()` 方法、
  `SetHost_AddCustomWinformPanel` 等 6 个回调注入。
- 钩子通过 WinForms `Control` 的事件列表反射实现：
  .NET Core+ 使用 `Events` 属性与 `s_clickEvent` 键，
  .NET Framework 回退到 `events` 字段与 `EventClick` 键。
- 若 3FUI 升级改变「加入编码队列」按钮字段名
  （`_MB_加入编码队列` / `_UltraDetailListView1`）或表单名，
  需同步更新 `HostAccess.vb` 中的查找逻辑。

## 注意事项

- 启用后队列任务不再直接执行 ffmpeg，而是执行 videoenhancer.exe
  （内部再调用 ffmpeg + rve-backend），请确保 videoenhancer.exe 的
  3FUI“工作目录”中有 FFmpeg，插件自身的 python / models 环境完整（`videoenhancer.exe --check` 可检测）。
- 超分与补帧可同时开启；组合时可选择先超后补或先补后超，跨后端会使用 FFV1 无损中间视频。
- 仅补帧模式（未开超分开关、仅开补帧开关）时任务命令会自动附加 `-no-upscale`。
- CUDA 推理（`-backend cuda`）：超分需在 `models` 下放置 `.pth/.pt/.pkl` 放大模型，
  补帧需在 `models\Frame-Interpolation\RIFE` 下放置 RIFE `.pth/.pt/.pkl` 权重（旧 `models\RIFE` 继续兼容）；当前开启的模式无兼容模型时
  插件自动回退到 NCNN 并在状态区提示。
- 旧宿主上多个插件同时修改 `替代进程文件名` 会互相影响，属已知限制。

## 更新日志

- 1.1（布局同步 + 预览输出常驻 + 预览性能优化 + 发布目标）：UI 按设计器坐标同步——
  修复底部状态栏与选项卡内容区 Dock 重叠（状态栏被选项卡覆盖、预览页底栏被裁切的问题），
  「插件总开关」文案加宽为「关闭此开关时，超分主页面功能不生效」，实时预览页左侧留 30px 边距；
  「预览输出」右键菜单项不再依赖插件总开关（实时预览始终可用），队列窗体重建后自动重挂；
  预览抽帧节流：最小抽帧间隔 + 64KB/0.25 秒阈值 + busy 期间合并待补一帧 + mjpeg 输出；
  当时 deploy.ps1 追加了发布版和开发版宿主的插件复制；当前安装目录由参数或环境变量指定。

- 1.1（实时预览抽帧修复 + 预览输出 + 设计器绝对定位）：实时预览抽帧改用 `-ss` 进度定位
  回退链（修复输出文件写入期间 `-sseof` 必然失败导致的持续黑屏）；CLI 中转任务
  用遥测帧号换算内容位置；抽帧失败原因显示在状态栏；编码队列右键新增「预览输出」
  （先切 3FUI 主界面左侧导航到「视频超分」页，再切到「实时预览」选项卡并选中该任务）；
  当时的预览页布局稿改为绝对坐标布局（无 Dock），用于核对真实页面的控件位置。
- 1.1（实时预览修复 + 四宫格比对工具）：实时预览改用原生 .NET `PictureBox` 抽帧切换
  （修复永远停在第一帧）；新增「选择预览哪个」下拉（多任务时默认最上面一个）；
  支持预览 3FUI 原生 ffmpeg 任务（读取队列进度 + ffprobe 输入帧率估算）；
  切页动画卡顿修复（页面不可见时暂停轮询、动画时长归零）；「补帧开关」标签加宽
  回到一行；exe 路径与说明移回「超分主界面」页；状态提示 5 秒后/切页后自动消失；
  高级功能页新增「制作四宫格比对视频」二级窗口（拖入/浏览、输出大小/缩放算法/
  分割线宽度颜色实时预览、xstack 滤镜、2/3/4 视频排版自适应）；并同步整理
  实时预览页的原生控件布局。
- 1.1（ModernTabControl 三分栏 + 实时预览）：插件页面重构为「超分主界面 / 实时预览 / 高级功能」
  三个选项卡；全部文字改用 LakeUI `HtmlColorLabel`（HTML 颜色字体 + 文字对齐 + Dock 自适应）；
  「插件总开关」置顶且仅控制超分主界面页，「实时预览」「高级功能」页不依赖总开关；
  新增实时预览页：`PixelPictureBox` 中央预览 + 切换频率下拉（0.5/1/2/3 秒 + 关键帧模式，
  关键帧模式用 ffprobe 探测输出文件关键帧 pts），按编码队列帧率自动计算切换节奏；
  高级功能页显示 exe 路径与「更改路径」按钮及 HTML 说明文字。
- 1.1 增量更新（CUDA 超分 + FPS 精确化 + 布局微调）：
  超分页面支持 `models` 下的 `.pth/.pt/.pkl` 放大模型（`--list-models -backend cuda` 列出，
  `-backend cuda` 对超分与补帧均生效）；CLI 进度行 FPS 重算为两位小数并排除暂停时间（ETA 同步重算）；
  插件 UI 微调：「插件总开关 / 超分开关 / 补帧开关」文字与左侧开关拉开间距（标签内边距），
  「放大模型」下拉框加宽 20%（380→456）并右移、「超分开关」与「放大模型」之间拉开距离。
- 1.1 曾使用独立路径配置；1.4 已移除此机制，核心目录固定为 videoenhancer.exe 同级；
  CLI 新增 `-interp-model / -interp-factor / -no-upscale / --list-interp-models`（RIFE 补帧）；
  插件 UI 简化为「插件总开关」布尔开关置顶，第二排「超分开关 + 放大模型」，
  第三排「选择推理方式」（NCNN / CUDA），第四排「补帧开关 + 补帧模型 + 补帧倍率」；
  超分/补帧互斥；补帧倍率选择后弹窗提示前往「视频参数-画面帧」设置帧率；
  CUDA 推理（PyTorch）按 rve-backend 传参（`-b pytorch --device cuda --pytorch_gpu_id 0`），
  需要 `models\RIFE` 下的 `.pth` 补帧模型；修复补帧强行停止时输出文件被销毁的问题
  （CLI 进程快照枚举改为 Unicode，停止时等待 ffmpeg 写进程 EOF 收尾，已处理部分正常写盘）。

预览使用独立安装的 `bin/fff-native-20` DLL；构建前获取官方 2026.12.9/API 20 固定容器并逐项校验。完整 ZIP/安装器分发十六个 DLL 及其许可证说明，插件源文件不携带 Base64 DLL。只更新运行 EXE 保留已有组件，缺失时请使用完整安装包修复。

源码与二进制分开打包：VideoEnhancer-Source.zip 含项目源码及第三方对应源码，安装器与手动安装 ZIP 仅含运行文件、许可证和来源说明。
