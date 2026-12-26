# Project Status

Last updated: 2026-12-26 20:29
Updated by: Codex

本文件是唯一 AI 操作状态来源。历史原文已冻结归档至 [记录归档](../archive/records-2026-10-01/README.md)，仅查历史时读取；归档中的版本、远端、环境和 TODO 不代表当前状态。

## Current Snapshot

- 2026-12-26 20:29 1.4.3 已正式发布。[GitHub v1.4.3](https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.4.3) 是最新正式版，[ModelScope Releases](https://www.modelscope.cn/datasets/AerithDream/VideoEnhancer-Releases) 及 Models 备用 EXE 均已生效。发布提交 034adc335e883b4359688a9d3e4d27c559e09ecf。22 个更新的 Python 脚本随主程序发布，独立后端 2026.12.13.2 沿用原包。正式主程序 a218fe763c5e，入口 DLL c3f47ad25a6d。本机仍为菜单修正版 af94005f4c38，未在发布时安装。正式资产摘要在 tmp/release-1.4.3/hashes.json，发行目录在 tmp/precision-143/src/release/dist。
- 2026-12-26 19:59 同机 Codex 接续。1.4.3 画面位深修正版已打包至 tmp/precision-143/precision-fix/，未覆盖本机菜单修正版。RTX VSR 通用管道改为 P010，RTX HDR 仍传 RGB10。非 NCNN 的 15 组实片对照保留了输入低位差异，FlashVSR 保留原有注意力算法。用户关心画面位深，后续继续区分像素、张量运算与导出预设。
- 2026-12-26 19:18 同机 Codex 接续，用户已授权安装。3FUI 6.6.16 已安装 1.4.3 菜单修正版，入口 DLL 644499988d1d，主程序与队列 af94005f4c38。保留插件开关开启、TensorRT 配置、模型及独立后端 2026.12.13.2。菜单、DPI、外观、图片和宿主接口复测通过。测试包在 tmp/menu-143/menu-fix/，上个界面修正版的程序备份在 tmp/local-143-menu-20261226-191651/before-menu-fix-1.4.3-ui.zip。原 RC1 和上一界面修正版的包未改动，公开版仍为 1.4.2。
- [模型实测与选择](../model-introduction-sources.md)含 135 项主表、115 项与 1.4.2 配对、192 条补帧分镜。主表来自开发构建 472486a0，1080p 分块实测来自 e056e504，后续专项覆盖了图片批处理、窄窗口、静态网格、长片、RTX、界面和打包。候选版额外验收见本日 Session Log。使用 AniDoc 四段原片。20 个导入选项按摘要匹配，19 个可直接导入，StarSample V3 HQ 需先导出。未向包中放入模型或测试素材。
- 验收范围按“尽快锁定”收口。保留各轮证据及可复测命令，没有在 1.4.3 二进制上重复运行整个 135 项主表和 694 项组合。测试机只串行执行 GPU 任务，NCNN 4.7 已知问题图按文件摘要使用 CPU。

- 2026-12-26 01:24 VideoEnhancer 1.4.2 已正式发布并安装在本机 3FUI 6.6.16。[GitHub v1.4.2](https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.4.2)、[ModelScope Releases](https://www.modelscope.cn/datasets/AerithDream/VideoEnhancer-Releases) 和 [Models 备用程序](https://www.modelscope.cn/datasets/AerithDream/VideoEnhancer-Models/resolve/master/Plugin/videoenhancer.exe)均已核验。发行提交 `12dbc8a020f444e841550edb61218d5f9e290bb3`，注释标签 `v1.4.2`。GitHub Latest 的 5 项资产已逐个下载，大小和 SHA-256 一致。独立后端保持 2026.12.13.2。#18 已按 completed 关闭，评论数为 0。用户要求完成后关机，收尾记录提交并同步后执行。
- 正式 EXE 和入口 DLL 已通过更新器安装，配置及后端未变。队列临时副本由 3FUI 下次启动时自动刷新。本机回退包 `tmp/release-1.4.2/before-1.4.2.zip` 保存 #18 测试版 3 个文件。使用宿主自带 LakeUI 5.602 及以上 5.x，5.601 请先升级宿主。完整哈希及测试结果见本日 Session Log。

- 2026-12-25 23:46 用户授权本机安装测试，已将 #18 本地覆盖包部署到本机 3FUI 6.6.16。主程序、同内容的队列副本和入口 DLL 回读均与覆盖包一致，保留现有配置、模型和独立后端。使用本机宿主程序集及 LakeUI 5.606 验证接口、外观和 DPI 通过。未启动 3FUI，待用户交互试用。安装前备份为本机 `tmp/VideoEnhancer-before-issue18-20261225-2341.zip`，仅包含三个被替换的文件。项目版本仍是 1.4.1，未发布。

- 2026-12-25 23:09 Codex 接续处理 [GitHub #18](https://github.com/maxzrb/VideoEnhancer/issues/18)。基于 `25780cefc9` 完成本地修复与回归，版本仍为 1.4.1。当时仅在隔离副本验证，之后按用户授权完成本机安装。未提交、推送、发布、留言或关闭 issue。本机可用 `tmp/VideoEnhancer-issue18-local-patch.zip` 覆盖已有 1.4.1 的两个文件。
- 运行时的配置、引擎、日志、临时文件、下载状态和子进程缓存集中在 `Plugin/videoenhancer` 内，3FUI 入口仍为 `Plugin/videoenhancer.3fui.dll`。保留用户指定的输出和主动执行的旧版迁移。按用户选择仅手动注册资源管理器菜单时写入当前用户菜单项，删除插件前先在「右键超分」移除。

- 2026-12-18 00:24 VideoEnhancer 1.4.1 已正式发布。发行提交 `a463c5a2d8c1f6f235bf056d40d1b21318c2b763`，带注释标签 `v1.4.1`（标签对象 `fb189b47e1c06f238ad3202f6b1298a3cc74fb36`），`main` 与标签已推送 `origin`。GitHub Latest 为 `v1.4.1`，非草稿、非预发布，只有五项资产，正文与本地 `release/release-notes.txt` 完全一致且逐行格式检查通过。最终资产：运行 EXE 12,854,499 / `5b89844960c5e9705f9c4503c524b422fd6482110509ac1feb24482d11893801`、安装器 20,623,858 / `b74394d9781f46af1afbd638633d3fae7a11a2c6252439c15c0691462178a6ec`、手动 ZIP 22,850,575 / `40b533d489b211d26d6321d11ba245a3e865079fb7cb0f5409bb582ea9941bfe`、源码 ZIP 66,403,213 / `460b313c4a6c49bee8f438bf123a45d10f5ab913898077663579df991435696c`、stable.json 1,678 / `f7befe6510b84537f27d5bc252e93a284d5a4c35eaaa9315d77a912c5314e0d1`；最终插件 DLL 394,240 / `76f666ca6711d490d53946e12282724dec16262be31ef79c8566cb9f4d7b159c`。ModelScope Releases 的版本目录与根目录 tree 哈希逐项与 GitHub API `digest` 和本地产物一致，`ModelScope Models/Plugin/videoenhancer.exe` 与运行 EXE 哈希一致；ModelScope 版本目录只有 EXE、安装器、手动 ZIP 三个大文件，不含源码附件。本次 LakeUI 编译依赖升级为最新正式版 5.601.0，FFF.Native 保持最新 2026.12.9 / API 20，容器、16 个 DLL 哈希与配置 112 字节/快照 608 字节 v23 已核验。独立后端 2026.12.13.2 无变化，未重传后端。按用户最新要求停止大型资产下载，SHA-256 通过两站远端 API 元数据与已下载的 stable.json 核验，未声称完成所有大文件的完整重下回读。文档记录更新后将单独提交。

- 2026-12-18 00:06 1.4.1 正式候选已构建并完成发布前门禁，待提交、打标签和双源发布。按发行门禁复查：FFF_Project 最新正式版仍为 2026.12.9 / API 20，LakeUI 最新 NuGet 已从 5.508.0 升到 5.601.0；项目、测试探针、第三方声明和文档已同步 5.601.0。FFF.Native 容器 20,332,605 字节 / SHA256 `3b14c14804b89b65f7851a90a5e6077336855e98083db6f27792eb545df5f30c`，16 个 DLL 哈希与 `runtime.json` 一致，配置结构 112 字节、快照结构 608 字节/版本 23；LakeUI 5.601.0 NuGet 包为 `4b564313fc0996545c3017150c2b96c2b5d2d4fa795f434a7bad70d10a02f097`，`net11.0-windows` 编译 DLL 为 `dcaab3eb9edd57abda1aa50464caa24c4c0a5c995c6028335eb290ed67035ee2`。预构建候选：运行 EXE 12,854,492 字节 / `b92f7e443e4e399d8085d273965d3cec19256f1c4e457d81c396e576e7d433d2`、安装器 20,614,152 / `75539001a2350b22828fbf1de38147a87bb1951d1c74c2c63f3bd30283ae59b3`、手动 ZIP 22,850,548 / `778050ac72f3f4e0f9b29bde7d77a1858a241926d392c51a28c4aa3cbab228cf`、源码 ZIP 66,403,214 / `560d22d3e3f5cc9b9acf52c7d411ed3b0860aa7ce5f2111f486a30b4af87e48b`、stable.json 1,678 / `dd2f6122e2e9952fa371e309c93957555f9ce8bb5f596c28813400a2a3f5f1e5`；插件 DLL 394,240 / `a0cd81875824c43262e63c363cca21fc785f05bb1f5cb44a4419dbcb14ccdd16`。后端以本机已发布且线上最新 `2026.12.13.2` 目录逐文件审计，0 加/0 替换/0 删，`--backend-status` 返回 current，本次不重传后端通道。Release 构建与发布前门禁通过：第三方包 171 项/API20、归档 40 项、发布门禁 5 项、安装器、更新器回滚、Burn 8 项、后端更新器 10 项、通道历史 10 项、下载队列 11 项、组件状态 23 项、下载队列 UI、像素预览 5.601.0、ModelMetadataUi 7 组（5.601 编译与真实宿主 5.602）、Python 9/10 项通过，高色深 22 项在本次运行中跳过。修复 `DownloadQueueUi` 过时测试键 `Backend/probe.7z` → `Backend/update`（产品从 1.4.0 起使用统一后端项）。尚未提交、打标签、推送或上传。

- 2026-12-17 23:31 已修复并安装 3FUI 6.6.11 跨页重复缩放、动态分段行放大及预览误报 FFmpeg 缺失。保持 1.4.1。真实 LakeUI 5.602 控件树逐页检查通过，完整宿主文字渲染待目视确认。

- 2026-12-17 23:10 已按用户最新指示安装 3FUI 6.6.11 适配版 VideoEnhancer 1.4.1。仅替换 DLL 和 EXE，保留配置、模型和后端。两项 SHA256 与测试产物一致，安装版 --version 返回 1.4.1。未启动宿主或执行视频增强，未发布。

- 2026-12-17 23:03 适配 3FUI 6.6.11，增强任务单独登记功能目录，跟随主编码版本，LakeUI 5.602 界面倍率及宿主队列跨进程恢复已在 tmp 验证。保持 1.4.1，用户要求暂不安装或发布。主分支有既有改动，未提交。仍需完整宿主视频增强实测，升级宿主时复核数值键兼容性。

- 2026-12-13 14:23 线上后端增量通道已从 5 段回填到 10 段，覆盖 `2026.08.25.1 → 2026.12.13.1` 的连续路径。`Backend/channel.json` 现存 10 个补丁和 10 个旧版基线，大小 5,514 字节、SHA256 `6601ecfd69bf68d6c5bffbe72e3aa162f47103bc5a0e7ffe06245701bbfccf80`，远端下载与本地候选完全一致。10 个补丁文件均实际下载并与 ModelScope tree 的 size/SHA256 对齐；逐个基线跑 `--backend-status` 均能识别正确旧版本并返回 10 到 1 段补丁路线，最老的 `2026.08.25.1` 预计下载 4,445,768 字节，不再回退 2.79 GB 完整包。本机安装后端 `2026.12.11.1` 实测 `update-available`、`patch`、1 段、2,541 字节。只更新了 channel，未改完整包或历史补丁；产品版本和 Git 均未提交。

- 2026-12-13 13:59 后端增量补丁保留窗口已从最近 5 代扩大到最近 10 代。`release/prepare-backend-update.ps1` 的默认 `PatchRetentionCount` 改为 10，`release/test-backend-channel-history.ps1` 改为构造 12 段旧链并验证保留最后 10 段、第 10 段可增量、第 11 段回退完整包；发布流程文档同步更新。`BACKEND_CHANNEL_HISTORY_TESTS_PASS|10` 与 `BACKEND_UPDATER_TESTS_PASS|10` 均通过，两个脚本 PowerShell AST 解析通过。未提升产品版本、未重建发布资产、未提交或推送。

- 2026-12-12 18:40 RTX 后端已增加 Windows Job Object 子进程统一回收。`vsr_backend.exe` 启动后创建带 `JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE` 的作业对象并把自身加入，作业句柄保持到进程退出，后端正常退出、异常退出或被强杀时，Windows 会一起结束 `nvngx_update.exe` 等全部后代进程。另注册 `atexit` 兜底，正常返回时递归枚举并终止后代进程。新增 `backend/src/platform/process_guard.{h,cpp}` 并纳入 `vsr_backend_core`，`main.cpp` 在日志初始化后、RTX 进程创建前安装。硬件后端构建成功，`vsr_backend.exe` 971,264 字节/`17574F13E185687C92A70A24C1D34CAC21B3E0905301303AA898C10DC21312B4`，`ctest` 93/93。实机强杀验证：Job Object 后端启动后出现 8 个 `nvngx_update.exe`，`taskkill /F` 杀掉 `vsr_backend` 5 秒后计数 0；正常 6 帧任务结束后也为 0。安装路径同样通过。已替换本机后端，旧版 `AD39942E…2F1` 备份为 `tmp/rtx-fastmode-generalization-20261212/install-backup/vsr_backend.before-job-cleanup.exe`。当前无 `nvngx_update`/`vsr_backend` 残留，系统可用内存 32.49 GiB。Git 工作树非干净，尚未提交。

- 2026-12-12 17:56 排查大量 `nvngx_update.exe` 占用内存。它们是 NVIDIA 驱动在 `vsr_backend.exe` 初始化 NGX VSR/TrueHDR 时拉起的特性更新子进程，每个后端实例会生成 16 个（4 个 cmsid × dlss/dlssd/truehdr/vsr 四类）。正常应很快退出。本轮 17:16、17:34–17:43、17:46–17:47 的多次短生命周期后端烟测造成父进程退出后更新进程持续存活，累计 1,073 个，工作集 35.4 GiB、私有内存 24.92 GiB。已用 `tmp/nvenc-bisect-20261212/cleanup_ngx.ps1 -Apply` 清理 1,041 个孤儿进程，保留 32 个属于当前活动任务和 3FUI 的进程；系统可用内存由 8.89 GiB 回到 34.03 GiB。当前用户任务 `videoenhancer` 31752、`vsr_backend` 61068、`ffmpeg` 52560 仍在运行且响应正常。后续避免短时间内反复启动短生命周期 `vsr_backend`，需要多次烟测时复用同一个后端实例并在结束阶段检查孤儿 NGX 更新进程。18:28 复核该正常整片任务已在 17:56:39 完成，输出 1,276,472,528 字节、1080p HEVC Main10、6667.661 秒；相关 `videoenhancer`、`vsr_backend`、`ffmpeg` 和全部 `nvngx_update` 已退出，可用内存 32.78 GiB，正常单任务不会永久残留。

- 2026-12-12 17:44 快速模式的失败策略已按用户要求定为忠实预设、拒绝即报错，不做自动改写或静默降级。查清 P7/UHQ 与 B 帧冲突的根因是 UHQ 会启用 NVENC 时域滤波，要求 `frameIntervalP >= 5`，也就是省略 `-bf` 时自动使用 4 个 B 帧，显式 `-bf 4/5` 也可通过；`-bf 1/2/3/6/7/8` 都会被 NVENC 以 `Invalid argument` 拒绝，换 `rc=vbr/cbr/constqp`、`multipass`、`b_ref_mode disabled`、`b_adapt 0`、`zerolatency`、`rc-lookahead` 均无法救回。FFmpeg 上游只在 `libavcodec/nvenc.c` 打印 `Temporal filtering needs at least 4 B-Frames (-bf 4).` 警告后继续提交，不会自动纠正这条组合。快速模式现在严格原样提交预设，NVENC 拒绝时明确提示关闭“NVENC 快速模式”后让 3FUI FFmpeg 按原预设执行。`FfmpegOptionSpec` 已改为保留选项名大小写，`init_qpP/init_qpB/init_qpI` 可原样转发，仅流类型比较使用小写。全解决方案 Release 构建 0 警告 0 错误；后端 93/93；`test_rtx_hdr_controls` 10/10；ModelMetadata 通过；`rtx_nvenc_regression.py` 14 组 PASS，新增实际 `p7/uhq/rc=2/cq28/p010le` 直出、安全 `p7/hq + bf/qmin/qmax/AQ/lookahead/GOP` 直出，以及 `p7/uhq + bf=3` 原样拒绝且不留下输出文件。本机已安装新 CLI 12,685,815 字节/`775F9C09FF1704E36A8A461AC7AC7B0BE359245893A885FA372B7F49C56FA07D` 和新后端 966,144 字节/`AD39942E192E17140DCB3B24DF0C70FA0EF0DD4486E1AA06BCB88FD3D5B0F2F1`，备份 SHA256 分别为 `B4C6D743…A283` 和 `690B0801…6983`。安装路径实测 `uhq` 默认、`uhq + bf4` 全参数、`-b:v:0` CBR 和 HEVC Fast 均直出通过，`uhq + bf3` 以明确提示失败。Git 工作树非干净，尚未提交。

- 2026-12-12 16:40 用户已用快速模式完成《缎带英雄》整片真机任务。源视频 111 分 07.87 秒、159,864 个视频包；输出 111 分 07.66 秒、7,157,038,756 字节、159,864 个视频包，视频为 HEVC Main10、3840×2160、BT.2020/PQ。源与输出的有序 PTS 间隔分布完全一致（41/42 ms），DTS 单调、无负 DTS，尾部 seek 解码退出码 0。任务从 16:06:40 到 16:36:15 约 29 分 35 秒，平均约 90.1 fps，相对旧路径 7–8 fps 约 11 倍，相对实时约 3.76 倍。峰值时 P0、整卡约 72–81 W、约 86°C，NVENC 98–99%、3D 89–92%、硬解 20–22%，`SW Thermal Slowdown` 激活但没有硬件热降频。输出按实际预设映射保留一路日语音轨并转为双声道 Opus，没有字幕流；这与生成命令仅 `-map 0:a:0?` 的选择一致。任务结束后无 RTX 直出临时文件残留。

- 2026-12-12 16:40 RTX 快速模式推广范围已完成源码审计和首轮参数实测。当前上游 `vsr_backend` 对 `encoderOptions` 的硬白名单为 `preset/tune/rc/cq/qp/b:v/maxrate/bufsize/spatial-aq/temporal-aq/aq-strength/rc-lookahead/multipass/g`；HEVC P7/UHQ/P010 以及带 multipass、AQ、lookahead、GOP 的组合已在本机直出成功。现有本机 5 个 NVENC 预设中，HEVC Fast、HEVC P7/UHQ 和两个简单 AV1 NVENC 预设属于可推广的简单编码器组合；`AV1 单文件高画质` 还含 `qmin/qmax/bf/b_ref_mode/b_adapt/lookahead_level` 及 SDR 色彩标签，当前后端不接受，不能直接开放。实测还发现 `-b:v:0` 被现有解析器拆成 `b`/`v`/`0`，导致 CBR 组合错误回退；控制台参数解析与直出判定需要统一支持流类型和后缀索引。后续分三级推进：先修正解析并覆盖现有 14 参数，再重编后端增加经显式映射的 AVCodecContext 选项（`b:v/maxrate/bufsize/g/bf` 等）和新 NVENC 私有选项，最后参数化 HDR 开关以推广到 RTX VSR-only。未知视频参数必须默认回退，缩放、降噪、锐化、字幕烧录、`filter_complex` 及 x265/SVT-AV1 继续保持通用路径。

- 2026-12-12 16:04 RTX HDR 页面标题行已加入默认关闭的“NVENC 快速模式”开关，位置在“需要 RTX 20 系及以上显卡”右侧，沿用 LakeUI 标准开关和带圈感叹号悬停说明。配置、队列命令和 CLI 已贯通，新参数为 `RtxHdrFastMode` / `-rtx-hdr-fast-mode`。只有 RTX HDR、HEVC/AV1 NVENC、10-bit P010 且视频滤镜仅为 `hwupload_cuda,scale_cuda=format=p010le` 时才显存直出；H.264、x265、SVT-AV1、额外滤镜或复杂滤镜链仍自动回退通用帧管道，预设音视频参数不删改。修复了 `-filter:v` 曾被直出判定过早拒绝的问题。UI 外观与 96/120/144/192 DPI 探针通过，HDR 单测 10/10、ModelMetadata 参数解析和完整 RTX NVENC 回归通过。同一条 4K 339 帧样本端到端通用路径 41.13 秒/8.24 fps，快速模式 20.68 秒/16.39 fps，约 1.99 倍，二者均为 HEVC Main10、BT.2020/PQ、339/339 帧。本机已安装开发验证构建，插件 DLL `BF4C8C92484CAF460563511CF56F7D441DB8FA1568F644BF9BAF6094FF8276EE`、CLI `B4C6D743FF921F00742A18A927B75A5FA21C7A204DE8A2A55CFC8C231739A283`，旧文件和配置备份在 `tmp/local-1.4.1-fastmode-20261212/backup`。启动后活动配置已写入 `RtxHdrFastMode: true`，其余 HDR 数值保持 `100/100/50/650`；当前配置 1,625 字节、SHA256 `5D77F32C61A0C71E461E19291FF4C7DDA45F62B2950D6798EAC7856236F6916B`，3FUI 进程 `23824` 响应正常。旧 1.4.1 冻结资产已被本次代码改动取代，尚待用户真机核验后重新构建和跑完整发布门禁，不能上传、打标签或发布。

- 2026-12-12 15:08 用户正在处理的 4K `缎带英雄` RTX HDR 任务未充分利用 CPU/GPU。实测任务为 3840×2160、23.976 fps 输入，直接 RTX HDR 到 4K HEVC NVENC P2/HQ/VBR/CQ24。GPU 长期处于 P5 低功耗档，核心约 690–720/2100 MHz、显存约 810/7001 MHz、功耗约 19 W、温度约 60°C，无热/功耗降频；GPU SM 约 38–68%，显存控制器持续 100%，NVENC 0–31%，硬解 4–13%，NVENC 会话平均 7–8 fps、延迟约 13 ms。CPU 总占用未满，任务进程约 ffmpeg 1.3 核、vsr_backend 0.9 核、videoenhancer 0.15 核，磁盘基本空闲。GPU Engine 计数显示 ffmpeg 3D 约 25%+编码 22%，RTX 后端 3D 约 20%+解码约 7%，没有单个计算引擎打满。当前主要瓶颈是 4K HDR 处理后的 RGB10 GPU→系统内存→GPU P010 往返、4 MiB 命名管道分段与低 P-state 共同造成的序列化/带宽效率问题，NVENC、解码、CQ24 和磁盘均非主瓶颈。

- 2026-12-12 14:53 VideoEnhancer 1.4.1 发布候选已构建并安装到本机，等待用户真机核验，尚未提交、打标签或上传。插件默认 RTX HDR 已改为 `100/100/50/650`，并纳入 `scale_cuda` 预设前的 `hwupload_cuda` 兼容修复与宿主 FFmpeg 失败快速返回。发布时复查 FFF.Native 最新正式版仍为 2026.12.9/API 20，LakeUI 最新 NuGet 仍为 5.508.0。后端逐文件审计为 `2026.12.11.1 → 2026.12.11.1` 无变化。候选五项资产已冻结在本机：运行 EXE 12,848,522 字节/`9AF4A057…DEFC`、安装器 20,605,312/`9E2B0218…31DA`、手动 ZIP 22,842,529/`09F544B4…A265`、源码 ZIP 66,391,530/`F5C3F0AB…216E`、stable.json 872/`0EB6751E…709`。本机安装版插件 DLL `D3FD8D40…3B4C`、CLI `9AF4A057…DEFC`、配置 `E742CA08…FE07`，版本 1.4.1，159 个模型和后端 2026.12.11.1 保持。3FUI 进程 30196 启动后响应正常。全解决方案 0 警告 0 错误；八组 UI 回归、HDR 单测 9/9、RTX 实机 14/14、第三方 171、归档 40、发布门禁 5、后端更新器 10、通道历史 5、下载集成 8、安装器、自更新、Burn 8 项通过。下载集成首次一次瞬时 Range 失败，同夹具完整重跑 8/8 通过。

- 2026-12-12 14:31 用户确认无字幕古堡片段上各档 HDR 均已接近 SDR 原片，也再次支持硬字幕会明显干扰 TrueHDR。既然候选之间无法形成稳定主观差异，取消激进的暖色优先方案，正式推荐改用 NVIDIA 中性默认 `100/100/50/650`：保持厂商原始对比度、饱和度和中灰色，只把 SDR 白点从旧值的 1000 nit 压到 650 nit。`80/125/44/650` 保留为偏好暖色时的可选档，不写默认值。本机活动配置现已写入该推荐值，文件 SHA256 由 `06A9AA90…2D6` 变为 `E742CA08…FE07`，旧配置备份在 `tmp/rtx-hdr-tuning-20261212/local-config-backup`；RTX HDR 总开关仍保持关闭。

- 2026-12-12 14:26 用户复看后反馈 HDR 丢失原片的柔和温暖感，灰部显脏、白色过亮并有过曝感。旧 `100/95/44/1000` 比 NVIDIA 默认 `100/100/50/650` 更暗、峰值高 54%，确实会放大上述倾向；已按“保温柔、压白场、降尖锐感”重新筛选，首选暂定 `对比度 80 / 饱和度 125 / 中灰度 44 / 最大亮度 650`。原 CS 片段没有字幕流，白色对白是硬字幕像素，遮罩测试上 840 行同映射 VMAF 为 94.275，但遮罩源还有二次编码变量，不能据此判断全局自适应影响。用户随后提供原生无字幕 19.3 秒、1440×1080/60 fps 古堡片段；已生成旧推荐、NVIDIA 默认、SoftWarm、WarmPlus、400 nit 下限和首选候选共 6 个 HDR 文件，连同原片和说明推送手机 `Movies/Castle-HDR-Warm-Tests`，每个 HEVC 均为 1158 帧、Main10/BT.2020/PQ，远端 SHA-256 全部一致。实测首选相对原片的六帧平均亮度 80.275 对 81.452、饱和度 0.2359 对 0.2316、梯度 2.770 对 3.985，在维持中灰亮度的同时比旧推荐更暖、更柔和；等待用户真机选择后才写活动配置。

- 2026-12-12 13:58 用户反馈六组 HDR 参数观感几乎相同，HDR 比原始 SDR 明显放大瑕疵、画质下降且画面变锐、不柔和。诊断已排除本机硬编预设和 CUDA 转换：同段只执行 `NVENC-HEVC-Fast` 的 SDR CQ30 相对原片 VMAF 为 99.579 mean / 99.568 harmonic；正常 `hwupload_cuda,scale_cuda` 与移除 `scale_cuda` 的 CQ20 HDR 在相同 Hable 映射下 VMAF 为 99.582 mean / 99.571 harmonic / 95.220 min。HDR CQ30 对 CQ20 同映射 VMAF 为 99.377 mean，CQ20 升到 CQ16 对 SDR 相似度只由 57.600 增至 57.635，因此提高码率不是当前观感差异的主因，剩余重点为 RTX TrueHDR 映射与手机 HDR 显示处理。已生成 `HDR_CQ30_SDRPreview.mp4`，并在不改预设的前提下增加 Soft `70/80/50/800` 与 Strong `130/115/40/1200` 两档大跨度对照；8 个视频和 1 份说明已推送至手机 `Movies/CS-HDR-Diagnostics`，视频均为 900 帧，手机 SHA-256 全部一致，等待用户按 `DIAGNOSTIC_GUIDE.txt` 实看。

- 2026-12-12 13:36 用户否决《缎带英雄》测试片段，改用 `C:\Users\maxzr\Downloads\【CS】C+卧底计划_完美S装新手,看队友反应.hvc1.1.6.L150.90.1080P_高码率.mp4`。源为 137.166 秒、1080p30、HEVC 8-bit BT.709 SDR；选定 `00:01:35–00:02:05`，覆盖明亮外场、近黑狙击镜、暗廊、强日照出口和 HUD 更新。精确重建的 30.02 秒 SDR 输入为 900 帧，并以 `SOURCE_SDR_095-125.mp4` 作为原始 SDR 对照一并放入手机目录。6 个 HDR 参数版本均以 `NVENC-HEVC-Fast` 生成 HEVC Main10/P010/BT.2020/PQ、900/900 帧，连同原片段与说明传到 `Movies/CS-HDR-Tests`，手机端 SHA-256 全部一致且媒体库已扫描。推荐仍暂定 `100 / 95 / 44 / 1000`，等待用户用 Next Player 实看反馈。

- 2026-12-12 13:13 RTX HDR（TrueHDR）预设兼容与参数调优完成。选取《缎带英雄》`00:38:27–00:38:57` 的 30.73 秒火灾镜头，源为 1920×1080/23.976 fps/BT.709 SDR。推荐参数为先保持 NVIDIA 中性对比度 `100`，饱和度轻微降低到 `95`，中灰度保持 `44`，最大亮度保持 `1000 nit`；正式 30 秒段用 `NVENC-HEVC-Fast` 输出 HEVC Main10/P010/BT.2020/PQ，720/720 帧，实测约 61–66 fps。RTX 宿主现在只在用户预设的 `scale_cuda=format=p010le` 前补 `hwupload_cuda`，不改写或删除预设参数，使系统内存原始帧进入 CUDA 后直接交给 NVENC。宿主 FFmpeg 非零退出时会取消 sidecar 并返回真实 stderr，不再无限停在第 2–3 帧。正式安装版 CLI 12,682,109 字节/SHA256 `40B057A6339FD68BCA272C817CD8315B8F520A33EE400F395C540484C52450F5`，旧 EXE 和配置备份在 `tmp/rtx-hdr-tuning-20261212/install-backup`。

- 2026-12-12 13:13 本机活动配置已写入 RTX HDR 数值 `100 / 95 / 44 / 1000`，总开关保留关闭。兼容实测 24/24 帧通过：`NVENC-HEVC-Fast`、`预设-20260823-004450`、SVT-AV1 平衡 CRF38/高画质 CRF20、x265 K02/K10/K06 三套；安装版 HEVC 与 SVT-AV1 也再次通过。RTX 3060 Laptop 无 AV1 NVENC，因此 AV1 硬编预设不能在本机实测；旧 `预设-20261123-120128` 的 `x265-params` 缺少前导 `-`，属于预设语法问题，适配器未擅自修改。手机 `MEP-AN00` 已通过无线 ADB 连接，6 个不同 HDR 参数文件及说明已传到 `Movies/VideoEnhancer-HDR-Tests`，手机端 SHA-256 与本地全部一致。`test_rtx_hdr_controls` 9 项通过，全解决方案 Release 构建 0 警告 0 错误。当前工作树有 4 个源码/测试文件和 2 个记录文件待提交。

- 2026-12-11 19:53 VideoEnhancer 1.4.0 已正式发布。GitHub Latest 为 [v1.4.0](https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.4.0)，发行提交 `95a79a36`，注释标签 `v1.4.0`。五项 GitHub 资产的远端大小和 SHA-256 已通过 API 核对；ModelScope 本体镜像、四项运行资产和 Models 备用 EXE 已实际下载核对，双源 `stable.json` 都是 1,175 字节/`bad41174d75dfb9afcbcf00c6adba78e72aa279316f3bcc1621a1c5956c53b54`，版本 1.4.0，包路径、大小和哈希一致。后端完整包 3,393,999,368 字节/`28138451b54da8e6edd7396a8a7207b10c0c314b1a15a9154dfc219ae2479111`、增量包 4,211,358 字节/`cd73ca45dc9d6bc5903d1ffea53857072630c2ba7b50286a1f891f512ede644c`、channel 2,951 字节/`3dcd25ec0a44f2743a15b533ecb63dc568562f03ce7156134acfa512760cdf3e` 均已从远端回读。正式运行 EXE 为 12,847,973 字节/`901de597c4fdc1f7193fee30ffa4eb6edf5091ffab953748ed6936bba7e2bd17`，安装器为 20,604,286 字节/`a20eaf52eb09beab42d70a87b03290d8ae4e507ade8d211d099a94a871dc7805`，手动 ZIP 为 22,842,279 字节/`c09c1a7fc484d3dec19dbc213fa9f8e1e72e8825ec577216657b8e6843d1eff1`。

- 2026-12-11 19:36 用户真机核验通过，1.4.0 最终候选已重新发布构建并冻结。最终五项资产为运行 EXE 12,847,973 字节/`901de597c4fdc1f7193fee30ffa4eb6edf5091ffab953748ed6936bba7e2bd17`、安装器 20,604,286 字节/`a20eaf52eb09beab42d70a87b03290d8ae4e507ade8d211d099a94a871dc7805`、手动 ZIP 22,842,279 字节/`c09c1a7fc484d3dec19dbc213fa9f8e1e72e8825ec577216657b8e6843d1eff1`、源码 ZIP 66,390,630 字节/`003295cfae9c0fe4d25f2fadfeb01f39fcc9777f28000df9a18a1770732956da`、stable.json 1,175 字节/`bad41174d75dfb9afcbcf00c6adba78e72aa279316f3bcc1621a1c5956c53b54`。后端完整包仍为 3,393,999,368 字节/`28138451b54da8e6edd7396a8a7207b10c0c314b1a15a9154dfc219ae2479111`，最终补丁 4,211,358 字节/`cd73ca45dc9d6bc5903d1ffea53857072630c2ba7b50286a1f891f512ede644c`，channel 2,951 字节/`3dcd25ec0a44f2743a15b533ecb63dc568562f03ce7156134acfa512760cdf3e`。该轮完成最终构建和 API 20 真实预览，随后提交 `95a79a36`、推送注释标签并完成正式双源发布，当前状态见上一条。

- 2026-12-11 19:19 1.4.0 发布候选已构建并安装到本机 3FUI，等待用户真机核验后继续提交和发布。FFF.Native 已从 2026.8.19/API 11 升到最新 2026.12.9/API 20，LakeUI 已升到最新 5.508.0。API 20 容器 SHA256 3b14c148…f30c，16 个 DLL 与四份对应源码均通过 `runtime.json` 哈希；配置结构 112 字节、快照结构 608 字节/版本 23，真实 D3D12 预览完成打开、播放、暂停、快照和拖动。全解决方案与发布构建 0 警告 0 错误；八组 UI 回归、第三方包 171 项、归档 40 项、后端更新器 10 项、通道历史 5 项、发布门禁 5 项、安装/回滚/Burn/自更新均通过。最终暂存资产为运行 EXE `901de597…bd17`、安装器 `560a51be…481a`、手动 ZIP `b44e6b53…7b03`、源码 ZIP `01f356f6…cbe4`、stable.json `19065f59…7ac5`；后端完整包 `28138451…9111`、补丁 `8401a585…f958`、channel `16192649…51ca`。本机已保留配置哈希和 159 个模型文件，后端仍为 2026.12.11.1/current。发布尚未提交、打标签、上传或公告。当前阻断仅为等待用户真机核验。

- 2026-12-11 12:51 本机 3FUI 已安装跨 Y 候选 CLI 和独立后端 2026.12.11.1，安装版图片、视频、RTX HDR 验证通过。上一条“未安装”已由本次安装取代。插件 DLL 仍是 A2008051…，CLI 1.3.20 的 SHA256 为 2553D812…，线上仍为 2026.12.04.1。备份与测试在 tmp/backend-y-20261211/install-20261211-1247。

- 2026-12-11 12:16 跨 Y 后端候选已落地。插件/CLI 仍为 1.3.20，线上后端 2026.12.04.1。本地独立候选 2026.12.11.1 在 `tmp/backend-y-20261211`。发布时配套使用 `base/python`、`candidate/python`、`python_20261211_1.7z` 和 `backend-update`，验收 EXE 为 `final/videoenhancer.exe`。仅在隔离目录测试，未安装、上传、提交或推送。RVE 继续使用 2.4.1-dev17 RGB48 定制版，吸收 #260 暂停处理，修复 FFprobe 主视频流探测及 NVENC 的 PQ/HLG 原色与传递函数。NCNN 升到 1.0.20261020，图片和视频自动选卡。详情见本次 Session Log。

- 2026-12-11 11:03 已按用户反馈修正右键页“工作台模型”标签层级。字段标签不再复用偏小的 `CreateOfficialCaption`，改为 9.6 pt `Microsoft YaHei UI`、`UiTextSecondary`；右侧工作台模型内容固定为 9.0 pt，确保标题字号和视觉权重都高于内容。`--appearance` 新增 `shellWorkbenchCaption.Font.Size > shellWorkbench.Font.Size` 断言，外观、DPI、滚动全部通过，构建 0 警告 0 错误。最终 DLL 为 389120 字节、SHA256 `A2008051C2075C19D6D87A3C61F8F5FE72B68168FC41044FA40505A5C24313F2`，上一版 `B1E6...` 已备份到 `tmp/shell-caption-standard-20261211/backup`；安装前后哈希一致。3FUI 启动为进程 `29408`，10 秒后响应正常；随后当前已退出，近 15 分钟应用日志无 FFmpegFreeUI 相关异常。

- 2026-12-11 10:56 已按用户反馈重做右键超分模型入口，不再在右键页重复平铺 69 个模型。`PluginPanel.ShellPage.vb` 删除独立的 `_cmbShellBackend` / `_cmbShellModel` 与后端目录异步加载，直接复用超分工作台当前配置 `_config.Backend` + `_config.Model`，并从工作台 `_modelCatalog` 取展示名；页面显示“后端 · 来源 · 模型”，按钮改为“加入当前工作台模型”。RTX VSR 明确拒绝加入图片右键超分；同一 `(backend, model)` 自动去重。要使用不同后端时，在工作台切换后端和模型后再次加入即可，`ShellUpscaleModel` 仍逐项保存后端。
- 2026-12-11 10:56 验证通过：插件与探针构建 0 警告 0 错误；`--appearance` 新增“复用工作台当前模型、同一列表加入 CUDA/TensorRT 两个后端、重复添加不增长、旧下拉框已删除、页首单行说明”检查；`--dpi`、`--scroll` 通过；`--shell` 隔离注册表测试继续确认 CUDA/TensorRT/ONNX 三项可在同一右键菜单共存且每项 command 保留正确后端。最终 DLL 为 389120 字节、SHA256 `B1E6BCD16154281F034CBC88B620838B1DBA75D72BE703C1FB1310EC19619936`，上一版 `2D7C...` 已备份到 `tmp/shell-workbench-reuse-20261211/backup`；安装前后哈希一致，3FUI 已启动为进程 `17744`，响应正常。

- 2026-12-11 10:49 右键超分修正版已安装并验证可同时使用不同后端。最终 DLL 为 389632 字节、SHA256 `2D7C88897B8EB4080C3DE316A54A853224436FD588541FFF2454A1A8DA960340`，替换前 `AEA4...` 已备份到 `tmp/local-shell-model-preview-20261211/backup`，安装前后哈希一致；3FUI 已启动为进程 `22464`，响应正常。新增隔离注册表探针用临时菜单键真实写入 CUDA、TensorRT、ONNX 三个 `ShellUpscaleModel`，确认同一“超分辨率”菜单能同时容纳三项，且每项 command 分别保留 `-backend "cuda"`、`-backend "tensorrt"`、`-backend "onnx"` 和对应模型路径；测试菜单随后完整清理，正式右键菜单键未被改动。

- 2026-12-11 10:31 继续排查右键超分模型池。实测本机 `videoenhancer.plugin.json` 的 `ShellModels` 为空，资源管理器菜单当前没有模型；右键页下拉框又固定默认 `NCNN`，所以只显示 21 个，而用户当前工作台后端是 `TensorRT`，实际有 69 个。各后端实测可用数：NCNN 21、CUDA 47、TensorRT 69、ONNX 28、FlashVSR 1、BasicVSR++ 1。已让右键页默认后端跟随工作台后端，加载后显示“当前后端共 N 个可用模型”，混合 PTH/ONNX 列表加来源前缀，并增加异步请求版本号，防止快速切后端时旧结果覆盖新结果；页首也明确写明“添加并应用后显示在图片右键菜单”。插件和探针构建 0 警告 0 错误；`--appearance`（含新的默认后端/模型选项断言）、`--dpi`、`--scroll` 通过。候选 DLL 为 389632 字节、SHA256 `3C698C6EF9C2EE53045A5D6880DB54011EA2AEBC75C4C78F411915154EE6AE0E`；3FUI 正由用户运行（进程 `11640`），尚未替换，当前安装哈希仍为 `AEA4...`。

- 2026-12-11 10:04 已完成“打开引擎缓存”按钮与统一引擎缓存落地。全部 Engine 收敛到 `models\Engine-Cache`：自动超分为 `TensorRT-Auto`，手动转换为 `TensorRT-Personalized`，RIFE 补帧为 `RIFE\<模型名>__<路径哈希>`；根目录生成 `README.txt` 说明三分区。按用户确认不做旧缓存兼容：`models\TensorRT-Cache` 与顶层 `models\TensorRT-Personalized` 不再读取、不迁移；“打开引擎缓存”按钮位于“检查更新”左侧并直接打开统一根目录，模型转换输出与右键超分扫描排除也改用新路径。本机原有 3 个旧 Engine（7,216,052 字节）已移到 `tmp/local-engine-cache-preview-20261211/legacy-models/TensorRT-Cache`。
- 2026-12-11 10:04 RIFE 不再把 flow/encode Engine 留在权重旁。CLI 在启动任务或 `--prepare-interp-engine` 时按模型路径建立稳定子目录，并通过 `VIDEOENHANCER_RIFE_ENGINE_CACHE_DIR` 传入；`InterpolateRIFE.py` 仅做幂等缓存目录重定向，预构建脚本新增 `--cache-dir` 并在重定向未生效时直接报错。已用真实外部后端文件验证补丁只改两处目标字符串，Python 语法通过，权重与 Engine 命名规则未动。
- 2026-12-11 10:04 CLI、插件和 UI 探针构建均 0 警告 0 错误；`--appearance`、`--scroll`、`--dpi`、`--image`、`--converter`、`--tooltips` 和默认回归全部通过。外观探针新增“打开缓存按钮解析 `models\Engine-Cache`”与“三分区目录 + RIFE 模型稳定子目录”检查；发布单文件 EXE 在隔离外部后端夹具中真实创建三分区、生成 README 并完成重定向。新插件 DLL 为 `1.3.20.0`、388608 字节、SHA256 `AEA4D10A6724BBE94DB19BFD310427B0E01C3D89E1ABB26FA398F1D98C970F4F`；发布 CLI 为 12,680,241 字节、SHA256 `726C47AA230ADF58735F210539AECD3632BAB411AA3DD3B13B6C7C6C9DFE27CB`。DLL、CLI 与后端原文件已备份到 `tmp/local-engine-cache-preview-20261211/backup`；已安装并核对哈希。3FUI 启动后由用户主动退出，当前未运行，不是异常，安装文件保留。

- 2026-12-11 09:20 已完成非工作台模块第二批深度重制。新增共享 `CreateModuleRow`（42 DIP 行高、10 DIP 内容顶端、32 DIP 编辑器），模型转换、模型导入、模型下载、实时预览、资源管理器右键超分、图片超分和分段超分全部收敛到统一字段行。右键超分从固定绝对布局改为响应式网格，模型列表自动占满剩余高度；图片超分从固定 328 DIP 根高改为随页面分配，状态区固定在底部 48 DIP；分段超分从固定 656 DIP 页内滚动改为页首/字段/开关/表头/状态固定、表格占满剩余空间并独立滚动。图片、分段、右键的常用下拉框改用彩色中文前缀，图片开始按钮回到标准操作行。
- 2026-12-11 09:20 已按用户截图确认分段页数据来源并修正文案：`RefreshSegmentedVideos()` 读取 `QueueHook.GetCurrentPrepareFilePaths()`，其宿主来源是 3FUI `Form_v6_准备文件` 的 `_UltraDetailListView1`，不是编码队列。页面标题说明、视频框前缀、占位文案、刷新按钮和空列表错误现在统一为“3FUI「准备文件」页”；按钮由“刷新视频列表”改为“刷新准备文件”。用户随后否决了两行页首方案，已把 `PageLeadHeight` 回退为 32 DIP；改为压缩各模块说明到单行，并新增四档 DPI 的单行不换行回归检查。
- 构建 0 警告 0 错误；`--appearance`、`--scroll`、`--dpi`、`--image`、`--converter`、`--tooltips` 和默认回归全部通过。探针新增“模块页首说明保持单行、不换行裁切”和“分段页明确标注 3FUI 准备文件来源”检查，DPI 覆盖 96/120/144/192、响应式页面高度、32 DIP 编辑器、28 DIP 按钮、四档文字与列宽。最新 DLL 为 `1.3.20.0`、387584 字节、SHA256 `88C4F6DF77268DB718D67CB13D9A4C0359BAF0287ECE619B4CCCDDB94B9C00AF`；未记录候选 `2699...` 备份到 `previous-preview-17`，首批候选 `8159...` 备份到 `previous-preview-18`，已回退的 64 DIP 候选 `0CEE...` 备份到 `previous-preview-19`，3FUI 已启动为进程 `31188`，8 秒后响应正常。

- 2026-12-11 08:35 已完成非工作台模块的第一批深度标准化，并把“按钮文字必须完整显示”纳入全局标准。新增 `LakeParameterFormStandard.MeasureButtonWidth()` 与 `ConfigureActionButton()`：按 96 DPI 字体测量文字宽度并加 24 DIP 留白，同时设置最小宽度；`ModernHorizontalPanel` 在首次零宽布局时不再把 `Anchor=None` 控件压成 0，修复真实按钮被裁切的根因。图片、分段、右键、模型转换、模型下载、实时预览等动作按钮已统一走该入口。非工作台页面左右内容边距统一为 20 DIP，实时预览标题改用 `CreateOfficialSectionHeading`。外观探针新增“十个模块所有按钮文字完整显示”检查。`--appearance`、`--scroll`、`--dpi`、`--image`、`--tooltips` 和默认回归全部通过，构建 0 警告 0 错误。最新 DLL 为 `1.3.20.0`、389632 字节、SHA256 `BC6B8BC6EFE8636A220371A64D12AFF2B5D571115073618DF5CAA0E6C6855233`，替换前 `43EC...` DLL 备份到 `previous-preview-15`，3FUI 已重新启动为进程 `4280`，响应正常。

- 2026-12-11 08:13 用户确认 `10 DIP` 的导航文字左内距合适。`PluginPanel.vb` 的 `TabItemTextPadding` 已从 7 调到 10，所选导航项蓝色竖线与文字的间距同步加大；纵列宽度、主开关行和页面布局不变。`--appearance`、`--scroll`、`--dpi` 全部通过，构建 0 警告 0 错误。最新 DLL 为 `1.3.20.0`、389632 字节、SHA256 `43ECE871724BFF501E892FC4C1C799CF898F5A45F93EBFFA164A478B695656BD`，替换前 `D230...` DLL 备份到 `previous-preview-14`，3FUI 已重新启动为进程 `18476`，响应正常。

- 2026-12-11 08:07 按“两处间距再稍微拉开一点”继续微调主开关行：标签列保持 62 DIP，标签到开关由 2 DIP 调到 4 DIP，开关到状态由 4 DIP 调到 6 DIP，实际可视间距约为 6/6 DIP；状态列仍为 72 DIP 左对齐。三种状态文字全部通过不裁切检查。外观、滚动和四档 DPI 探针通过，构建 0 警告 0 错误。最新 DLL 为 `1.3.20.0`、389632 字节、SHA256 `D2302F70425C1BFDD16BFFD0B899C4E6A1C682F3F2A22D035525A4A266B92328`，替换前 `C317...` DLL 备份到 `previous-preview-13`，3FUI 已重新启动为进程 `3292`，响应正常。

- 2026-12-11 08:04 已按“两处间距再稍微拉开一点”的反馈，把主开关行从过紧的 0/1 DIP 调整为对称的 2/4 DIP：标签列仍为 62 DIP，标签到开关间隙 2 DIP，开关到状态间隙 4 DIP，状态列固定 72 DIP 并保持左对齐，末尾弹性占位列吸收剩余宽度。三种状态文字均通过不裁切检查。外观、滚动和四档 DPI 探针全部通过，构建 0 警告 0 错误。最新 DLL 为 `1.3.20.0`、389632 字节、SHA256 `C3173A13B78439E6148E5CF4087952A52B869CC0BB62C99E39CE7F6668AFE280`，替换前 `17DD...` DLL 备份到 `previous-preview-12`，3FUI 已重新启动为进程 `1592`，响应正常。

- 2026-12-11 07:56 已按截图把顶部主开关行进一步收紧。`BuildNavHeader` 的标签列由 78 DIP 收到 62 DIP，标签到开关的间隙由 2 DIP 收到 0，开关到状态的间隙由 2 DIP 收到 1；状态列固定为 72 DIP 并改为左对齐，末尾增加透明弹性占位列，使开关两侧间隙同步收紧且三种状态文字都不裁切。导航高度仍为 32 DIP，主开关尺寸仍为 38×20 DIP。外观、滚动和四档 DPI 探针全部通过，构建 0 警告 0 错误。最新 DLL 为 `1.3.20.0`、389632 字节、SHA256 `17DD220F29A87F0AF8B881AAD252CBB1E938519D672A8984F907D07D6367BF9C`，替换前 `98E5...` DLL 备份到 `previous-preview-11`，3FUI 已重新启动为进程 `27268`，响应正常。

- 2026-12-11 00:29 已修复 TensorRT 自动构建在 6GB 显卡上的保存 OOM。根因是 `torch_tensorrt.save(..., output_format="torchscript")` 对自定义算子 FX 图会再执行一次 `torch.jit.trace(..., check_trace=True)` 并做数值比较；1920×1080 输入、4× 输出在 RTX 3060 Laptop 6GB 上保存阶段再次分配 760 MiB 失败。`convert_tensorrt.py` 现统一通过 `save_torchscript()` 在 `gc.collect()` / `torch.cuda.empty_cache()` 后只用 `torch.jit.trace(..., check_trace=False)` trace 一次；`TensorRTHandler.save_engine()` 同步改为相同策略。新增 `cli/tests/test_tensorrt_save.py`。真实 `realesr-animevideov3` 1920×1080、4×、FP16 转换成功（146.08 秒），生成的引擎实测输出 `(1,3,4320,7680)` 且数值有限，`validate_tensorrt_engines.py` 返回 `ENGINE_VALID`。已备份并安装后端文件：converter `AEF19870FB8425D6EE3D7A7345798569F37639F581126F0E5F5794D8C23E93C1`、handler `07868585707BB19E04B7EE7A400B0681574A1C66940455FDB5F03C95834B4F05`；并按前端缓存键预置 `models/TensorRT-Cache/realesr-animevideov3__input-1920x1080__scale-4__tile-0__cfg-2e3ad79f51d5ac67595d__src-b8a837681107.engine`（SHA256 `2C1846F338314AD80924276061120121965A8CD5DE7E24AA13A078055515BD90`），用户重跑同一任务可直接命中。TensorRT 8 项单测通过（1 项 GPU ONNX 按环境变量默认跳过，已单独启用以通过）。

- 2026-12-11 00:04 已按截图完成 BasicVSR++ 冲突确认、统一页首与导航文字微调。打开补帧或反向打开视频超分时，BasicVSR++ 冲突改为阻塞式 LakeUI 确认框，默认按钮为“否”；取消后开关恢复原状态，不再静默关闭。切换到 BasicVSR++ 且两项同时开启时也会先确认，取消则恢复原后端。十个模块页首标题统一为距内容顶端 `8 DIP`、高 `32 DIP`；模型下载页保留 36 DIP 首行以维持 28 DIP 按钮，标题本身仍为 32 DIP。纵列 `TabItemTextPadding` 由 6 调到 7 DIP，144 DPI 下文字约右移 1.5 px。构建 0 警告 0 错误，外观、滚动、四档 DPI、图片、tooltip 和默认回归全部通过。最新 DLL 为 `1.3.20.0`、389632 字节、SHA256 `5306DA8049C1403B74C480D7BEED61B77BEF2235D5E00D0F3395030F95F79842`，替换前的 A56A DLL 已备份到 `previous-preview-9`；已启动 3FUI 进程 `1220`，响应正常。

- 2026-12-10 23:35 已修正截图中的两处位置问题。顶部主开关状态列通过收紧列间空隙、扩大右侧可用宽度、把信息图标尺寸比例降到 `0.65` 并把图标间距缩到 `2 DIP`，使“已启用/程序缺失”和信息图标保持同一行；144 DPI 下标签宽度 93、首选宽度 90，悬停路径提示保留。分组说明统一在标题生成函数中裁掉末尾句号，分段页“自定义处理可设置宽高”后的孤立句点不再换行。外观、滚动和四档 DPI 探针全部通过，构建 0 警告 0 错误。最新 DLL SHA256 为 `A56A01FCC59C2C6D98285E6EEA9E160EB4962E3D9E490FE8138680C10533D5F1`，已安装并重新启动 3FUI 进程 `18660`，响应正常。

- 2026-12-10 23:20 已按截图完成纵列密度、分组线和补帧开关修复。二级纵列由 `210 DIP` 收窄到 `196 DIP`，条目与蓝色标题文字左内距由 `12 DIP` 收到 `6 DIP`，顶部主开关行起点不变；四组蓝色标题之间恢复三条半透明分界线。窗口较高时导航项 32 DIP、标题 30 DIP；`800×520` 最小视口自动使用 28 DIP 项、18 DIP 标题和零上下留白，原生 144 DPI 下 total 624 / viewport 636，仍不滚动。三个工作台页首组标题改为从内容顶端开始的 32 DIP 行，后续分组仍为 52 DIP；已删除“彩色文字是参数名”表述。BasicVSR++ 不再锁死补帧开关：开启补帧会自动关闭冲突的视频超分并提示，反向开启视频超分会关闭补帧。构建 0 警告 0 错误，`--appearance`、`--scroll`、`--dpi` 全部通过。最新 DLL SHA256 为 `8EF061E7ACA507E2AC684569A3325B8093CD78565C83623CAEBEC946790AC246`，已安装并重新启动 3FUI 进程 `21720`，响应正常。

- 2026-12-10 23:06 已按截图反馈合并重复标题并恢复纵列蓝色分组标题。三个工作台页删除独立页面标题，原页头说明并入首个分组标题：超分页为「超分引擎」，补帧页为「补帧引擎」，HDR 页为「HDR 映射」。纵列恢复「超分工作台」「媒体处理」「模型管理」「扩展工具」四组 CornflowerBlue 标题，替代原先三条间隔线。窗口较高时使用标准 `30 DIP` 标题高度，`800×520` 最小视口自动压缩到 `18 DIP` 并清除纵列上下留白，原生 144 DPI 下 total 636 / viewport 636，仍不滚动；三页内容最大 627 / 视口 684。构建 0 警告 0 错误，`--appearance`、`--scroll`、`--dpi` 全部通过。最新 DLL SHA256 为 `5E8B8F67540F1973AAB32D2D4BF297449A36EC42C0A1FCC1FD8F29C1DDAA7AA2`，已安装并重新启动 3FUI 进程 `1704`，响应正常。

- 2026-12-10 22:29 已按截图反馈取消状态栏常驻的“处理程序就绪 + 路径”。状态栏空闲时恢复为简洁的“就绪”，仅在处理程序缺失时显示红色错误路径；完整处理程序路径继续保留在主开关右侧状态的悬停提示中，状态栏本身不再挂路径提示图标。外观与四档 DPI 探针通过，插件构建 0 警告 0 错误。最新 DLL SHA256 为 `D4BF22D8F27DDC5A74E16092F98EE6382DA0D04C8C55B44B605A8906C4A3C62C`，已安装并重新启动 3FUI 进程 `13024`，响应正常。

- 2026-12-10 22:24 已按第四轮反馈完成纵列顶部主开关并安装本机预览。工作台删除「工作台总览」与「处理程序」占位页，只保留超分、补帧、HDR 三页；主开关移入纵列顶部 `32 DIP` 控件带，显示已启用、已关闭或程序缺失，完整处理程序路径放入状态文字提示与底部状态栏。纵列继续透明采样、保留三条 `12 DIP` 分组间隔线；本机 144 DPI、`800×520` 下导航 total 612 / viewport 621，三个工作台页最大内容 675 / 视口 684，均不滚动。构建 0 警告 0 错误，`--appearance`、`--scroll`、`--dpi`、默认倍率、`--image`、`--tooltips` 全部通过。最新 DLL SHA256 为 `8F41D35833DE118804DA6EDBEE20FE0C5C02FDCBADBC364F90DDC849610C5001`，已安装并重新启动 3FUI 进程 `3144`，响应正常。

- 2026-12-10 21:54 已按第三轮截图反馈完成导航与文字修正并安装本机预览。左侧纵列删除搜索框、恢复三条分组间隔线并改为透明背景采样；透明根边距保持 3FUI 的 `10 DIP`，三组 `16 DIP` 间隔线在 `800×520` 最小视口仍不滚动。工作台分组标题从 43 增高到 52 DIP，栏外说明改为 9 pt 次级字号；UI 探针改用 LakeUI `GetPreferredSizeForText` 实测 HTML 行高，在原生 144 DPI 下确认页头、分组标题、说明文字和下拉框均不裁切。构建 0 警告 0 错误，`--appearance`、`--scroll`、`--dpi`、默认倍率、`--image`、`--tooltips` 全部通过。最新 DLL SHA256 为 `14C0C7AF413A5EB4CC481CFBB8E2F629609D8CA39576A620B4B8A5CBB7DA52FF`，已安装并重新启动 3FUI 进程 `25084`，响应正常。

- 2026-12-10 21:39 已按用户第二轮视觉反馈完成并安装 LakeUI 参数页标准。导航移除了四行蓝色分组说明，只保留超分工作台后一条 `12 DIP` 细分隔线；透明窗口样式下内容根边距改为 3FUI 的 `10 DIP`，状态栏收到 `36 DIP`，导航在 `800×520` 最小视口也不再滚动。超分工作台统一使用 42 高字段行、32 高控件、10 顶部留白和 `300 DIP` 外宽；选择框按“中文前缀 + PrefixGap + 最长选项 + 内边距 + 箭头”实测，参数色和控件间距集中到 `LakeParameterFormStandard`。后端选项改为短名，说明文字收紧并紧跟控件单元格。插件构建 0 警告 0 错误；外观、四档 DPI、无滚动、默认倍率、图片和 tooltip 探针全部通过。最新 DLL SHA256 为 `AB2B2AFB2398EFBA33FF09693D31DF8D99ECBDC5F4F7DD8C138F1ED71CEF9008`，已安装并重新启动 3FUI 进程 `3120`，响应正常。

- 2026-12-10 21:03 已完成首轮 LakeUI UI 重构并安装到本机 3FUI 6.6.8 预览。插件基线升级为 `net11.0-windows` / LakeUI 5.501，主面板改为插件内左侧纵向导航，超分工作台独立成块并拆为工作台总览、超分参数、补帧参数、HDR 映射四页。四页均改为无滚动原生页面，使用 `ModernPanel` 分组、对齐字段行和 Orange/YellowGreen/MediumPurple/Violet 参数前缀；导航宽度、项高、搜索框和透明灰阶沿用 3FUI 参数面板的设计参数。插件 Release 构建 0 警告 0 错误，`--appearance`、`--dpi`、`--scroll` 在 96/120/144/192 DPI 及 `800×520` 最小视口通过。最新 DLL SHA256 为 `C9EE300C14C56C33F564183B3257A136CA1ADE974B9B3126E572CBA099792017`，已备份原 `1.3.20` DLL 到 `tmp/local-ui-preview-20261210/backup` 并完成安装前后哈希核验；随后启动 3FUI 进程 21236，响应正常。等待用户实际查看效果。本轮未改版本、未提交或推送，工作树非干净。

- 2026-12-05 16:43 已按用户授权安全清理构建产物与临时文件。`Artifacts`、`tmp`、`release/dist` 及 27 个 `bin/obj/out/publish/.publish/__pycache__` 目录共 30 项，已整体移动到 `C:\tmp\3fui-cleanup`。唯一数据为 1,450,610 个文件、372.80 GiB，移动失败 0 项。源码、`.git`、文档、发布脚本、安装器源文件和 `archive` 保持原位。归档内保留了 41 个 Junction 及其原目标路径，恢复时须整体移回。清理前 Git 工作树干净，当前记录更新后将出现文档改动，未提交。

- 2026-12-05 13:15 VideoEnhancer 1.3.20 已正式发布，GitHub Latest、ModelScope 镜像和 Models 备用 EXE 通过下载哈希核验。公开独立后端沿用 `2026.12.04.1`，通道读取和当前补丁回读通过。

- 2026-12-05 12:59 用后端占用修复候选重新验证线上两段增量、官方完整包安装和本体自更新。两条后端路径均到达 `2026.12.04.1`，改动文件或完整目录哈希通过，重复更新返回已是最新版。

- 2026-12-05 12:53 后端占用修复已构建并完成隔离验证。后端更新占用走独立可重试状态，界面只显示进程名和 PID。已核实的本安装便携 Python 可在用户确认后按原模式重试，正常任务和其他安装进程受保护。候选尚未部署或发布。

- 2026-12-05 12:29 用 1.3.19 正式 EXE 复现后端目录内的后台 `pythonw.exe` 同时阻止增量和完整更新。增量界面会误提示文件不一致并引导下载完整包。测试进程退出后，原增量更新正常完成。

- 2026-12-04 20:34 补测 `2026.11.09.2` 到 `2026.12.04.1` 的真实增量链通过。用户另有一台设备更新失败，需取得该设备的报错、插件版本和后端状态以复现。

- 2026-12-04 20:27 VideoEnhancer 1.3.19 已正式发布。GitHub Latest 与 ModelScope 本体镜像逐项下载并通过 SHA-256 校验，Models 备用 EXE 与正式 EXE 一致。后端 `2026.12.04.1` 的通道、完整包和 5 段增量元数据回读通过，本次增量包实际下载校验通过。发布提交和注释标签已经推送。

- 2026-12-04 18:26 已修复本机 3FUI 的 HEVC NVENC 预设无法编码 RGB48 的问题。用报错原片的短截取和相同预设，从安装目录成功输出 69 帧 4K Main 10 及 48 kHz 双声道 Opus。

- 2026-12-04 17:29 多模型三项优化已安装到本机 3FUI。正式目录实测 AVV3 TensorRT 2× 输出 48 帧 4K HEVC Main 10，逐帧哈希与同滤镜基线一致。正式目录的 4 项定向后端回归通过。

- 2026-12-04 15:50 多模型 RGB48 回传、TensorRT 缓存启动与写队列容量优化已在工作树实现并完成定向验收。本机正式安装仍是先前的预览补丁。测试数据和限制见本文件末尾。

- 2026-12-04 14:08 AVV3 2× 写端复制实验完成。相同 48 帧，原 bytes 写法耗时 9.38/9.65 秒，只读缓冲区耗时 10.66/9.82 秒，四份输出逐帧一致。优先测 GPU 张量复制、同步与回传能否重叠。

- 2026-12-04 13:56：本机安装后单变量复验通过：无预览时仅恢复 CPU 预览转换，普通 2× 两轮为 13.91/14.08 秒，跳过后 9.38/9.63 秒。普通与裁剪两组内的逐帧解码像素各自一致。

- 2026-12-04 13:50：预览性能补丁已安装到本机 3FUI 的 VideoEnhancer 1.3.18，独立后端 2026.11.14.1。安装目录自带 Python 已从实际路径加载 FFmpeg.py，无预览与进度探针通过。

- 2026-12-04 13:13：已交付 1.3.18 独立后端单文件预览热修复。3060 Laptop 上每组两次 192 帧，修复前合计 3.14 FPS，补丁后 5.03 FPS，旧版 5.56 FPS。两次热修复输出的全部帧与正式版基准的解码像素 SHA256 一致。

- 2026-12-04 12:42：RTX 3060 Laptop 双版本对照已完成。倒序一组复现旧版约快 2 倍，首组方向相反，GPU 频率与热降频差异明显。交错单测两套 2× 引擎均约 170 ms/帧，RGB48 的帧转换、回传与写端有可测开销。

- 2026-12-04 12:30：3060 新旧版实测按用户要求暂停。上次检查时旧版 2× Engine 仍在构建；自动队列已停止，两套隔离后端的渲染入口均已暂存为 rve-backend.py.hold。用户明确说可继续后再恢复入口，检查引擎缓存并做正式对照。

- 2026-12-04 12:16：AVV3 单阶段 TensorRT 2× 的编码滤镜已修订，RTX 3060 Laptop 复验确认 CPU scale 节点消失。整链三轮没有观察到提速，5060 Ti 的差距仍待实机分段计时。

- 2026-11-14 16:01：**`1.3.18`已正式发布，GitHub与ModelScope双源及独立后端均完成实际回读。** 发行提交`031c909`、注释标签`v1.3.18`（标签对象`0096322`），GitHub Release为非草稿、非预发行且Latest；五项GitHub资产均实际下载并匹配大小/SHA。ModelScope运行EXE、安装器、手动ZIP、`stable.json`、说明/README及Models备用EXE通过回读。独立后端`2026.11.14.1`已发布，完整包2790848704 bytes、新补丁24404 bytes、channel 2804 bytes；远端5段补丁链元数据一致，最新补丁实际下载并哈希通过。Release构建0警告0错误，发布门禁5/5、后端更新器8/8、有序后端回归及宿主/滚动/外观探针通过。

- 2026-11-14 15:30：**用户实机确认`8 ms`滚动定时器无明显差异且无新问题，授权发布下一个正式版本`1.3.18`。** 前端与CLI版本已统一提升，发行说明只列NCNN补帧兼容、后端增量更新修复、重复后端入口修复、滚动刷新节奏和独立后端升级。Release构建0警告0错误；发布门禁5/5、后端更新器8/8、有序后端回归及宿主/滚动/外观探针通过。独立后端候选基于`2026.11.09.2`创建`2026.11.14.1`，计划替换NCNN实现、像素兼容转换、回归测试和精度说明；完整包正在最终打包与解压核验。当前尚未提交、打标签、上传或宣称正式发布。

- 2026-11-14 15:06：**已按用户要求制作并部署`16 ms → 8 ms`的滚动定时器单变量对照，等待实机视觉验收。** 本轮只修改`LakeScrollPanel.vb`中的`_scrollTimer.Interval`，三版实验代码仍保持回退状态。Release构建0警告0错误，滚动与外观探针在96/120/144/192 DPI通过；完整publish成功。官方`--apply-update`输出`UPDATE_COMPLETE|1.3.17`，安装EXE SHA256=`24698E9D3112D269E3EA07D2D8D20EB625FE4295D44CA093FDDF4FC5E8E5B160`、插件DLL SHA256=`2A412886A0E414B028A619A1DD38DD4B85631E8A4BC947049F719B66F03D519E`，均与候选一致；后端`current/2026.11.09.2`，配置/独立组件保护项、157个模型及待处理事务保持正常。Windows Forms定时器只提高更新请求频率，不保证DWM实际120 FPS；源码暂未提交，待用户实测后决定保留或撤销。

- 2026-11-14 14:53：**用户确认三版滚动修复的实际效果均差于原始状态，已全部回退并部署本轮开始前基线。** `LakeScrollPanel.vb`、`LakeLayoutPanel.vb`、`PluginPanel.vb`、`UpscalePage.vb`及两项UI探针恢复到`e58652d^`；不再包含额外渲染事务、擦除拦截、背景源切断或布局表面禁用。Release构建0警告0错误，原有滚动/外观检查在96/120/144/192 DPI通过；完整publish成功。官方`--apply-update`部署输出`UPDATE_COMPLETE|1.3.17`，安装EXE SHA256=`a644d021ef318d87f628b3520eae49f34f47da80a45920217b7f435b6dcc8335`、插件DLL SHA256=`ab737c9c22bce2adb8100c1cfe6474e66b98fea7dddc772129a0625f09df3496`，CLI/后端、配置、157个模型及更新事务保持。原始轻微问题可能重新出现，但当前更严重的断层已移除；LakeUI 5.201/上游HEAD无单surface滚动方案。

- 2026-11-14 14:49：**已核对 LakeUI 5.201.0 与上游最新 HEAD，当前没有可直接启用的一体化滚动解决方案。** 上游`dbff827`与本地5.201.0的`ModernPanel.vb`、`D3D_HwndCompositionPresenter.vb`、`D3D_V5Presentation.vb`和`D3D_ControlSurfaceRegistry.vb`哈希完全一致；滚动仍是移动子HWND，每个控件仍使用独立`IDCompositionSurface`和`AlphaMode.Ignore`。`BeginBatch`只合并DComp提交，不控制HWND几何移动，因此无法保证大量子表面的移动和重绘在同一呈现帧完成。LakeUI README也明确V5没有CPU纹理透明层。插件侧继续调`BackgroundSource`、擦除或双缓冲无法根治；可行路径只剩给滚动页使用稳定不透明底色，或改LakeUI为单surface滚动容器/可透明Premultiplied子表面。

- 2026-11-14 14:44：**根据实机断层截图完成第三版滚动背景修复并部署。** 第二版移除了移动内容根自身的背景表面，但滚动子树仍被统一绑定到宿主背景源，每个字段/标签/控件会各自烘焙背景切片；移动提交不同步时形成截图中的横向断层。第三版在滚动内容根边界停止传播`BackgroundSource`，固定`SmoothScrollPanel`成为唯一背景层，移动子控件保持透明合成；同时所有纯`DpiLayoutPanel`默认进入无GPU表面透明模式。Release构建0警告0错误，96/120/144/192 DPI滚动/外观探针通过，明确验证滚动子树不再绑定宿主背景源。候选已通过`--apply-update`部署，EXE SHA256=`365053c39fe133d4289c28265ca88e182ed903a3c7675fa0653d90f3bcbdc215`、插件DLL SHA256=`84301311bddf24de747f4416d478abe3d16a1ff620cbb8e8aba83b2b3d792225`，CLI/后端及用户文件保持；等待用户重开3FUI复验。

- 2026-11-14 14:35：**用户实机反馈第一版滚动修复后背景仍会抽动，已找到第二层原因并部署新候选。** 固定滚动视口本身绘制的是正确背景，但`GpuScrollContentPanel`仍以`Normal`模式再绘制一份背景源；内容根每个动画帧移动时，这两层分别采样和提交，产生一帧相对错位。第二版只让固定`SmoothScrollPanel`承担背景呈现，内容根恢复`SkipWhenFullyTransparent`，移动时不再建立自己的GPU背景表面；原生擦除拦截、`SWP_NOCOPYBITS`和统一滚动事务保留。Release构建0警告0错误，滚动/外观探针在96/120/144/192 DPI通过。新候选已通过`--apply-update`部署，安装EXE SHA256=`84b4247cdb40d31afac6ac79e7d06ab3af410dfe6e71f746c58936983b444773`、插件DLL SHA256=`a75f2581b82c191374bba4af66388ee7f21a9ebe2a7b77e05c32b6dc9c53c50d`，CLI/后端及用户文件保持；等待用户重开3FUI复验背景是否仍有抽动。

- 2026-11-14 14:26：**超分工作台滚动背景闪烁修复已部署到本机3FUI测试安装。** 关闭3FUI与CLI后，本地候选通过官方`--apply-update`事务输出`UPDATE_COMPLETE|1.3.17`；安装EXE SHA256=`9b1156c2ae2baf8a4feda9dca8a2105c58654a722b68d9260fd7b0da0aa66459`，插件DLL SHA256=`33a2526ccfb212c926c5c2887be837667ce5b5f7c73888300804461bf6bdd7ff`，均与构建候选一致。安装后CLI回读版本`1.3.17`，后端仍为`current/2026.11.09.2`；保护项不变，157个模型共10,796,183,134字节及用户模型清单均保持，待处理更新事务为0。宿主保持关闭，等待用户重开后在超分工作台连续上下滚动完成最终视觉确认；本轮未提升版本、未发布，也未修改公开标签或远端资产。

- 2026-11-14 14:22：**超分工作台上下滚动时的背景闪烁已形成修复候选，等待宿主实机视觉验收。** 根因是滚动位置已在外层 `D3D_PaintBridge.BeginRenderUpdate` 中统一提交时，内容根每次 `LocationChanged` 仍额外请求一次整树失效；同时 LakeUI 的 GPU 表面会收到 WinForms 原生背景擦除，移动窗口时可能先清空再等待 DirectComposition 重画。`SmoothScrollPanel` 现将滚轮、拖动、滚动条点击和程序化跳转统一包进同一滚动事务，事务内的位置事件不再重复排队；滚动视口与内容根显式保持`TransparentRenderMode.Normal`，并在两层拦截`WM_ERASEBKGND`，普通透明Grid/Horizontal布局仍保留`SkipWhenFullyTransparent`。Release构建0警告0错误；滚动探针覆盖96/120/144/192 DPI、滚轮/拖动状态、位置事务、禁止原生擦除、背景源和无旧像素复制，外观探针确认连续GPU呈现与普通透明布局优化并存。本轮未部署、未提升版本、未发布，也未修改公开标签或远端资产。

- 2026-11-14 14:08：**NCNN补帧8bit兼容模式已修复、实机验收并部署到本机3FUI测试安装。** 旧`InterpBackend=ncnn`配置不再在加载时关闭补帧，补帧后端选择器也不再被关闭的补帧开关锁死；NCNN项明确显示“8bit兼容”。RVE入口将RGB48量化为RGB24交给现有NCNN RIFE，插帧结果按`uint8 * 257`扩回RGB48，因此NCNN继续可用、主链路和默认AV1编码仍为10bit/16bit，但插帧计算不冒充真实10bit精度。Solution Release与完整publish均0警告0错误；UI探针20/20、Python高位深回归13/13通过。RTX3060真实短视频在部署候选和部署后正式安装入口各通过纯NCNN补帧、先超分后补帧、先补帧后超分三项：均7帧，分别输出`96x64 gbrp16le`、`192x128 gbrp16le`和`192x128 AV1 yuv420p10le`。本机后端所有权仍为`external`，本地测试安装仅同步修改过的`InterpolateNCNN.py`、`PixelFormat.py`，原件已备份；下个正式版本必须把这两处加入独立后端更新包，否则只更新前端不能修复外部后端。安装EXE SHA256=`53e94e20...`、DLL SHA256=`c036e88c...`；配置哈希、157个模型及10,796,183,134字节均保持，事务日志已清理。首次更新因宿主加载DLL被Windows拒绝，关闭宿主后第二次正常恢复并输出`UPDATE_COMPLETE|1.3.17`；该失败未改变任何安装文件。备份与证据位于`Artifacts/local-test-20261114/`。

- 2026-11-14 13:41：**后端增量补丁修复已部署到本机3FUI测试安装。** 用户明确授权后，本地候选通过`--apply-update`事务更新`C:/Program portable/3FUI/3FUI/Plugin`，输出`UPDATE_COMPLETE|1.3.17`；实际启动已安装CLI确认版本`1.3.17`，后端为`current`/`2026.11.09.2`。安装EXE SHA256=`b095dc9b...`、插件DLL SHA256=`4aad6b84...`，均与候选一致。现有`Plugin/videoenhancer/models`共157文件、10,796,183,134字节，用户模型清单可由已安装CLI正常读取；更新事务只替换EXE/DLL，模型未进入迁移或替换路径。部署前备份及证据位于`Artifacts/local-test-20261114/`。未自动启动3FUI，等待用户重开做宿主界面/实际任务验收。

- 2026-11-14 13:30：**后端增量补丁的设备差异修复候选已实现并完成隔离复验。** CLI 现在先下载、校验并解析整条补丁链，允许文件已经等于后续补丁目标哈希；无版本标记后端若被旧哨兵误判到较新起点，只在首段因确定性文件前置条件失败且事务已回滚时自动向前展开一层重试。`release/test-backend-updater.ps1` 从6项扩至8项，新增“提前到达后续版本目标”和“无标记误判回溯”覆盖，8/8通过；CLI Release为0警告0错误。原先失败的真实09.30.1+`v1.3.17`内嵌核心隔离状态，在有标记和无标记两种情况下均已增量完成到`2026.11.09.2`并进入`current`。本轮未提升版本、未发布，也未修改正式安装或公开资产。

- 2026-11-14 13:18：**后端增量更新设备差异已复现，根因定位为 `v1.3.17` 内嵌核心与旧版本补丁链交叠。** [诊断报告](../backend-incremental-update-diagnosis.md)。普通命令会先同步内嵌高精度核心；`v1.3.17` 的 `UpscaleTorch.py` 已是后端第二段补丁终值 `9a94d484...`，而 `2026.09.30.1 -> 2026.11.09.1` 第一段仍要求 `v1.3.16` 值 `fa95f86a...`。隔离复现中，未先运行 `v1.3.17` 的旧后端两段补丁均成功；先运行过的同版本标记后端第一段稳定失败并输出 `BACKEND_FULL_REQUIRED`。无版本标记的后端还可能被单文件哨兵误判为 `2026.11.09.1`，跳过第一段后因新增说明文件缺失失败。建议下版本实现补丁链向前兼容并增加该状态回归；本轮未改产品代码、正式安装或公开 `v1.3.17` 资产。

- 2026-11-09 21:19：**模型下载页重复显示两条“Backend 后端”的问题已修复并提交。** 原因不是双源发布，而是远端仍保留 `Backend/python_20261109.7z` 和 `Backend/python_20261109_2.7z` 两个完整包；CLI普通模型列表把它们都返回，下载页又按后端状态改写成相同名称。现已让CLI从普通模型列表排除全部 `Backend/*`，页面固定从 `--backend-status` 合成唯一一条 `Backend/update` 更新项，并继续兼容旧CLI错误返回的后端文件。CLI与插件均0警告0错误，定向下载目录契约通过；重建CLI真实远端列表的 `BACKEND_ROWS=0`。修复提交d4f4593，尚未提升版本或发布；保留给下个版本统一合入发行，公开v1.3.17资产不改写。

- 2026-11-09 20:57：**1.3.17正式发布与双源远端验收完成。** GitHub v1.3.17为Latest、非草稿/非预发行，5项资产冻结且实际下载大小/SHA256通过；发行提交41f7a92，注释标签v1.3.17解引用同一提交，v1.3.16仍保持c7f46be。ModelScope 1.3.17运行目录、stable清单及Models备用EXE实际下载通过，源码仅GitHub。独立后端2026.11.09.2的channel、完整包与补丁链远端元数据一致；27356字节增量包实际下载SHA256 `48c106318677af5ebc3ee0dce202afde15d9ff6a8924c2e87e694692f0cbc7a3`通过，并从真实2026.11.09.1基线成功应用、4个目标文件哈希匹配、Python 3.12.9健康检查通过。首次补丁应用失败为验收树CoreRoot层级放错，修正后通过，不构成产品缺陷，v1.3.17无需替换。接下来仅提交发布记录并核对main=origin/main。

- 2026-11-09 20:16：**1.3.17发布候选已通过本地发行构建，前端与独立后端等待提交、打标签和上传。** 版本元数据及功能式Release Notes已切到1.3.17，并明确独立后端同步至2026.11.09.2；Release Notes不包含矩阵资源和防御性测试内容。完整构建为0警告0错误，110项包/源码/隔离安装/API11、安装与自更新回滚、后端升级器6项均通过；后端增量审计仍为0新增/4替换/0删除。冻结前端资产为运行EXE 12831808字节/`db93847910add1a78dc0fba0d5730c688e2e638f3225f2ca29ee9bb9fb3d726c`、安装器16401198字节/`ea0657b6056dae2b79a20946152b5bd5c7380a28dd57f33610dbf879cd2014b9`、手动ZIP 18080981字节/`25460dd50a39fc8438089ff1c5dba4a0fa7bbf9d9059d20ad8690ed4bb567f45`、源码ZIP 62967474字节/`2a720c8c296836c67545e802388d320257403437b699cf484d2f9d6d189b235c`、stable.json 712字节/`8e1f6db1388e865fedd10ea72e9ddc80394567cfe8ae12c04ed5a7d3aea44461`。后端完整包2645835588字节/SHA256 `0aa52bbc03bd3d68e2f1dd1ce140b3573e321c98eaf421e0f210da655fe18537`，最终增量包27356字节/SHA256 `48c106318677af5ebc3ee0dce202afde15d9ff6a8924c2e87e694692f0cbc7a3`，channel.json 2304字节/SHA256 `dfa997d8bdd41fd3d9424a9478c6634f6f1fb6aa0199a553d6e803861410cd49`。接下来提交候选、原子推送main与v1.3.17并完成双源发布。

- 2026-11-09 19:44：**RGB48完整矩阵完成，TensorRT FP16黑帧问题已修复并完成定向复验。** 629例首轮为614 PASS、11 RESOURCE_OOM、3 FAIL_CONTENT、1 PASS_GATE；11个OOM全部是RTX3060 Laptop 6GB上的FlashVSR硬件边界。3个内容失败均由TensorRT FP16 Engine输出NaN造成，诊断确认FP16 Engine为0/73728有限值、对应FP32 Engine为73728/73728有限值。CLI与RVE后端已对AniToon-RPLKSRL、DAT2、GRL回退FP32，后端同时拒绝已知模型的旧FP16 Engine；3个失败案例与2个正常FP16对照的端到端复验全部通过。受管内嵌路径的UpscaleTorch.py源码/安装哈希一致，构建0警告0错误，6项能力测试与12项RGB48回归通过。合并矩阵结论为617 PASS、1 PASS_GATE、11个显存边界、0个已知内容失败。修复与记录已普通提交2e5cad7并推送，main=origin/main，工作树干净；v1.3.16标签和资产保持冻结，本轮修复尚未发布新版本。

- 2026-11-09 16:54：**1.3.16正式发布，独立后端补全为2026.11.09.1。** GitHub v1.3.16为Latest、非草稿/非预发行，五资产冻结且标签仍c7f46be；ModelScope运行附件、stable清单和Models备用EXE同步。后端完成3.04GB完整包、94,003字节增量包和channel上传，远端大小/SHA及最新补丁实际下载通过；标准旧后端与已有cli所有权标记的受管后端均实际升级通过。发布正文已补入后端版本。629例矩阵仍暂停在298/629，本机正式安装未改；发布记录已普通提交59b649a并推送，main=origin/main，工作树干净。

- 2026-11-09 15:33：**LakeUI5.201适配及定向核验完成，重建1.3.16草稿附件中。** 固定编译/测试基线5.201.0、纯布局Grid/Horizontal启用SkipWhenFullyTransparent；根背景/滚动面板保留自身呈现，增加底色会恢复绘制。预览改公开强类型PixelPictureCallbackSource并声明SDR色域/传递函数，去除反射表达式工厂。0警告0错误、四档DPI/滚动/图片/透明外观与5.201实际GPU红蓝换帧/清空/所有权均通过。旧发行附件已备份before-lakeui，GitHub仍草稿、ModelScope未上传，后续冻结新包并对齐未公开候选标签再完成双源发布。

- 2026-11-09 15:23：**用户追加发布前适配最新LakeUI，发行已停在草稿，开始5.201.0适配。** main/tag v1.3.16已推送098db9e（修复提交2d247cc、PR17祖先合并098db9e），gh上传器25872已停止；GitHub草稿有4资产、publishedAt=null，未公开，ModelScope未同步。本机宿主已升级6.3.0，旧记录6.2.43不再适用。NuGet查询最新5.201.0；上游d844f8d源码已取到Artifacts/lakeui-adaptation/upstream，当前5.110插件在5.201原有预览兼容探针通过。计划升级固定编译/测试依赖到5.201、纯布局面板启用原生透明免绘制、预览改强类型Source，重新打包后完成此前已授权发布。矩阵保持298/629暂停。

- 2026-11-09 15:05：**用户要求先发布Z+1，当前准备1.3.16，扩大矩阵暂停。** 旧调度器12336已停止派发，298/629（297PASS/1独占FlashVSR FP32资源OOM）断点保存，在途自然完成后保留日志。发行说明按用户要求只列功能/修复，不加入测试或显存防御性条目。两项目版本与版本历史已准备，git pull最新、PR17仍固定6b8d700开放可合并；按授权保存修复并合入PR17祖先，构建/必要发行门禁后发布双源。

- 2026-11-09 14:48：**五路轻量并发已实机生效，矩阵271/629（270PASS/1独占FlashVSR FP32资源OOM）。** 同时5个CLI进程，采样3112MiB/6144MiB、GPU57%；首个五路案例通过。按层先轻量后大型，重型独占；共享TensorRT缓存键互斥，避免同一Engine并发写入。DAT2 FP32在途自然完成，before-five日志留存，未入账案例后续用缓存复验。调度器当前--jobs 5，正式候选/安装均不改。

- 2026-11-09 14:42：**用户追加轻量5路并发，已修改调度，270例断点切换中。** 三路已实际通过23例无争用OOM；当前269PASS/1RESOURCE_OOM。只结束旧调度器8636，DAT2 FP32在途CLI13728自然完成后启动--jobs 5，重型独占与并发OOM独占重试保持。5并发调度契约探针通过：真实达到5个轻量任务，重型/重试时active=1，两次日志保留，结果取最终8PASS。

- 2026-11-09 14:33：**用户要求轻量模型3路并发、OOM独占处理，矩阵已按247例断点切换续跑。** high_bit_depth_matrix.py增加--jobs 3、轻量线程池、大型/大尺寸独占屏障、并发OOM独占重试并保留两次日志，JSONL记录execution_mode/configured_jobs。切换仅结束旧调度器，当前CLI自然完成后重跑未入账一例，候选与缓存不更换；已有246通过/1资源OOM保持。大型FlashVSR/BasicVSR++、HAT/DAT/GRL/SwinIR/GIMM和大尺寸独占。没有修改安装、提交或发布。

- 2026-11-09 14:12：**629例扩大矩阵运行中，已完成198例，状态{'PASS': 197, 'RESOURCE_OOM': 1}。** CUDA目录及全部NCNN正式入口、CUDA补帧、10例TRT RIFE已通过；FlashVSR FP32在RTX3060 6GB OOM，FP16短片通过（日志峰值4362197504字节），不可把默认FP32宣传为本卡可用。GIMM请求FP16会强制FP32，GMFSS实际float16已通过，softsplat回退是实现回退而非精度回退。ONNX目录继续验收，完整结果未齐。发现的输入位深摘要误报已修正源VideoInfo.py（核心变16文件），7格式单项检查通过；运行中基线保持r1不变，修正版候选待矩阵归类后打包。

- 2026-11-09 13:41：**按用户选择启动629例RGB48完整扩大矩阵，运行中。** 新脚本cli/tests/high_bit_depth_matrix.py，清单/断点结果位于Artifacts/hbd-matrix-20261109；冻结r1+PR17候选、隔离缓存/模型，串行RTX3060 6GB。覆盖全部目录双精度、auto架构、双顺序、全部后端配对、图片/分块/分段/默认编码，资源不足和退化单列。当前只是早期通过，尚未完整验收；源码仍未提交，无部署发布。

- 2026-11-09 13:24：**RVE高位深修订、PR17源码组合、GPU短样本及候选打包完成。** [报告](../rve-high-bit-depth-review.md)。最终后端RVE-high-bit-depth-20261109-r1.zip（395哈希/335语法/15核心与资源一致），前端VideoEnhancer-1.3.15-rgb48-pr17-candidate-20261109.zip，位于Artifacts/rve-high-bit-depth-fix-20261108；完整publish及110项打包/隔离安装/API11通过。CUDA65536精确、ONNX/PyTorch/NCNN正式入口、中文ONNX TRT、PTH/ONNX两条TRT FP32和两种Compact/RIFE顺序通过；TRT对ORT参考最大差1码。NCNN借用内存修复+10例回归，独立后端保留/托管升级/所有权转交、PR17图标/参数/DPI均通过。默认SVT-AV1 Main10仅缺视频编码器时补入。完整FlashVSR/BasicVSR++、长片/全模型及RIFE端点时长仍有边界。main3902108与origin一致，无提交/推送/远端合并/部署/发布，工作树非干净；建议继续或换工具前提交源码和记录。

- 2026-11-09 13:13：**高位深修正、PR17源码整合及定向GPU核验完成，最终候选重打包中。** 报告见 [RVE/PR17](../rve-high-bit-depth-review.md)。主线PR16中文路径保留；PR17固定6b8d700已组合两处原生精度提示、明确FP16/FP32及独立后端脚本所有权；本轮保留全自动FP32策略。额外修复NCNN Mat临时输入提前释放（NaN/异常像素）、Frame缩放尺寸及旧Engine精度缓存。RTX3060：CUDA65536码值精确，ONNX/PyTorch/真实Compact TRT14879级、TRT对ORT最大差1码，中文ONNX真实Engine通过；NCNN数值修正+正式16bit图片成功、两种Compact/RIFE顺序通过。默认输出已实测AV1/10bit420，仅缺视频编码器时补入。独立/托管/转交所有权及UI/DPI通过，10例新回归通过。原安装未改，无远端PR合并/提交/推送/发布，工作树非干净；最终publish/清单与候选ZIP待本次收尾记录确认。

- 2026-11-09 12:58：用户授权前后端一起修正、默认编码改10bit420，并允许GPU核验；续接追加结合PR17。当前已实现包内五项修复、RGB48核心15文件内嵌、前端中间文件/混合分段16bit、默认AV1 Main10兼容参数、FP32默认和显式半精度、旧缓存隔离/NCNN补帧提示。CLI/插件完整publish候选已通过；CPU定向回归、普通及混合短片4096级逐字节一致、新默认AV1/yuv420p10le实测通过。GPU已通过CUDA65536码值、ONNX CUDA、PyTorch真实Compact、中文ONNX路径TRT Engine及真实Compact TRT（与ONNX CUDA最大差1码值）。额外发现NCNN Mat临时NumPy输入提前释放，已修正待GPU重验；PR17正在读取和组合。候选构建在Artifacts/rve-high-bit-depth-fix-20261108，原安装/ZIP未动，无发布/部署/提交推送；main3902108仍同步，工作树非干净。

- 2026-11-08 14:19：审查用户提供的 RVE-high-bit-depth-20261108.zip，目标为 SDR/HDR 主处理链统一16bit。报告 [RVE高位深审查](../rve-high-bit-depth-review.md)。包内五项问题：流标识像素格式被覆盖（当前12bit444默认会追加10bit420）、中文图片路径读失败/写乱码、三个均值转场算法量纲未同步、数字编码器误判、包内转换器回退主线PR16中文路径修复；另有当前前端覆盖旧脚本和混合分段rgb24两项整合阻挡。清单393/语法334/时序3例与真实FFmpeg65536级无损往返通过；完整高位深测试停在原生依赖初始化，未算通过。仅审查和记录，未改产品/安装/版本，未提交推送；main已pull到3902108，报告和两份记录待提交。

- 2026-11-02 20:43：**1.3.15正式发布及验收完成。** [GitHub Release](https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.3.15)为Latest，五项冻结资产；ModelScope Releases运行白名单六文件与Models备用EXE同步，源码仅GitHub。发行源码/注释标签21436b7已atomic推送；十项远端实际下载大小/SHA256、正文/双清单/目录白名单、更新回退分支隔离检查均通过。后端逐文件审计UNCHANGED，保持2026.09.30.1，不上传Python/RTX/权重或空channel。本机正式1.3.15已升级，45文件一致、5保护项/157模型保持、API11及ONNX目录/HAT约束通过。未启动宿主，由用户重开；ARM及旧低显存问题保留。收尾文档普通提交推送后核对干净与远端一致。

- 2026-11-02 20:32：1.3.15已公开GitHub Latest，ModelScope本版运行白名单六文件及Models备用EXE同步成功，登录由用户刷新后恢复。五资产已冻结、源码和v1.3.15标签21436b7已atomic推送；必要发行门禁/安装回滚/Burn/预览等均通过，后端逐文件UNCHANGED。九项远端实下载hash通过，GitHub独立源码ZIP下载复验中，尚不作完整远端验收完成声明。本机正式1.3.15已升级，45文件/5保护项/157模型保持、API11与目录约束通过；未启动宿主。

- 2026-11-02 20:17：用户明确授权“发布新release，版本号Z+1”，由1.3.14递增至1.3.15；两项目Version、分类Release Notes及版本历史已准备。启动main/origin/main=12e0997且干净，v1.3.15尚未存在。按既有发布流程执行后端真实目录逐文件审计、完整构建/必要门禁、冻结五资产、源码/标签及双源发布校验。ModelScope新CLI返回401，旧SDK无有效会话，已请用户本机重新登录，构建准备继续；不能提前宣称发布完成。

- 2026-11-02 20:04：**已按用户要求将PR13/14/15及两项补修部署到本机3FUI测试。** 安装位置C:/Program portable/3FUI/3FUI，宿主6.2.43，插件仍显示1.3.14（本地候选、非新Release）。复用已验证的产品2edcfb1完整载荷，45文件与ZIP逐项SHA一致、5保护文件hash及157模型清单/大小/时间不变，CLI版本/FFF API11通过。已备份15个CLI管理/兼容脚本后，经安装EXE轻量目录入口同步，仅ONNX预检与TensorRT转换器两脚本更新，其余兼容源码保持；28项ONNX目录/HAT尺寸约束16确认。未启动宿主，由用户重开测试。备份及证据见Artifacts/pr13-pr15-merged/local-install，部署记录收尾提交推送后核对干净及远端同步。

- 2026-11-02 19:57：**PR13/14/15均已远端MERGED，补修及组合测试完成。** 普通push main将a4f4bf0更新至1e9e2ed，GitHub回读三PR merged=true/closed（北京时间19:57:13），两项P2补修7b0ea06/0422327均在主线；产品合并提交2edcfb1。完整publish、打包/安装/回滚/Burn和宿主/预览/转换回归、真实两帧ONNX-TRT-RVE-FFmpeg及缓存复用、手动约束图对齐、VMAF24项恢复均通过，详见[报告](../pr13-pr15-review.md)。收尾仅文档补记后普通提交推送并核对干净工作树。版本仍1.3.14；没有覆盖本机正式安装、发布新版本或全模型/长视频压力验收。

- 2026-11-02 19:55：**PR13/14/15补修、本地安全合并及组合测试已完成。** PR13数字第0路编码保护7b0ea06；PR15目录协议输出inputMultiple并传入手动ONNX转换0422327。三次无冲突merge3c2fb3f/4a50f0b/2edcfb1保留完整PR祖先。完整publish、110打包/API11/隔离安装、22模型/HDR、转换/宿主/图片/预览与安装/自更新/Burn均通过；实际宿主6.2.43恢复24模型项并保留AUTO。实际SPANF3两帧96x64→192x128、二次复用已验证缓存；手动无metadata约束图经真实CLI目录取得16倍数，1920x1080→1920x1088构建序列化成功。原设备安装/后端/模型未改，未发布，版本仍1.3.14；准备普通push并回读三个PR合并状态，见报告及最新会话。

- 2026-11-02 19:52：用户明确授权修正后安全合并并测试。上轮审查记录已保存b625fd8；PR13补修7b0ea06、PR15补修0422327及对应回归已提交，主线三次无冲突合并3c2fb3f/4a50f0b/2edcfb1保留全部PR祖先。本地完整publish、110项打包隔离安装/API11、22模型/HDR、转换入口/宿主/图片/29预览、六FFmpeg转发、数字流真实FFV1、安装/自更新回滚及Burn已通过。两帧真实ONNX-TRT-RVE-FFmpeg成功；缓存复用/手动约束GPU最后验证进行中。暂未推送/部署/发布；版本仍1.3.14。

- 2026-11-02 19:33：新 Codex 会话审查当前三个 OPEN PR，报告 [PR13–15审核](../pr13-pr15-review.md)。固定头 #13 ea56d0b、#14 22f0540、#15 9cefb61；#13 数字输出流编码器被兜底覆盖、#15 手动 ONNX 转换漏传尺寸倍数，各一项 P2，建议修正后合并；#14 本轮未发现阻挡项，实际宿主6.2.43独立进程恢复24模型项并保留AUTO。三插件普通Release构建及必要定向回归通过，两CLI仅托管构建，不等同发行打包。主线产品未改，未远端评论/合并/部署/发布；报告与两份记录未提交，工作树非干净，版本仍1.3.14。

- 2026-10-20 16:16：**1.3.14已正式发行并验收**：[GitHub Release](https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.3.14)，五项资产及ModelScope Releases/Models备用EXE同步；发行源码及注释标签6fe8545。10项远端实下载大小/SHA256、双源故障回退分支隔离检查、完整安装/回滚/Burn及预览门禁通过。本机正式1.3.14完整部署45文件一致，5项保护配置/组件及157模型清单保持、FFF API11通过；未启动宿主，实际图片/预览仍待用户重开验收。独立Backend 2026.09.30.1审计UNCHANGED，未重发Python/RTX/模型。VMAF自动枚举、ARM和旧低显存问题保留。收尾记录普通提交推送后核对干净工作树。

- 2026-10-20 15:41：用户明确授权发布1.3.14。启动main/origin/main=50be815且干净，v1.3.14标签/Release未存在；版本源与分类说明已同步1.3.14，旧1.3.13版本记录完整保留历史。按既有流程准备后端真实目录逐文件审计、必要发行门禁、五项GitHub资产与运行镜像；源码ZIP仅GitHub。VMAF枚举/ARM/旧低显存问题保留。

- 2026-10-20 15:29：**PR12修正、远端合并及本机完整安装已完成。** dbf7e24修复两项P2，e6524b2合入main并普通推送，PR12回读MERGED。完整最终publish及组合门禁通过；本机C:/Program portable/3FUI/3FUI已安装本地测试版1.3.13，45文件与最终ZIP逐项SHA一致，5项配置/独立组件hash及157模型文件清单/元数据保持，CLI版本与FFF API11通过。备份 `C:\Codex Program\3fui plugin\Artifacts\local-test-20261020\backup-20261020-152721`；证据Artifacts/local-test-20261020/local-deployment.json。未启动宿主，等用户重开实际测试；无新Release/标签/版本变动。收尾记录提交推送后核对干净工作树。

- 2026-10-20 15:24：用户明确授权“修正后合并，然后安装本机3FUI测试”。PR12两项P2已提交dbf7e24并本地合入main，29项预览及图片/多DPI/宿主/18倍率UI/110打包隔离安装/两宿主名安装回滚/六项原生FFmpeg转发均通过，完整publish成功。测试入口及两份记录冲突保留双方历史解决。准备保存合并提交、普通推送以合并远端PR并部署本机；无新Release，1.3.13保持。

- 2026-10-20 15:12：按用户授权已分两提交保存前述修复：d7441ae（x64宿主名/自更新/原生工具兼容）、99ed3d9（图片参数转义/错误详情）。PR12固定头c68cb93审核完成：普通构建0警告0错误，25预览/18倍率UI/宿主/双LakeUI实际GPU换图通过；独立探针确认两项P2：超时帧率0永久缓存、CLI中转末尾工具路径误作输出，建议先修再合并。报告 [PR12审核](../pr12-review.md)。与当前main有Program.cs测试入口及两份记录冲突，产品代码自动合并；未实际合并/推送/发布/部署。审核记录将单独提交保存，最后核对干净工作树。

- 2026-10-20 14:55：图片超分截图已定位并复现：手工引用 `Z:\` 等末尾反斜杠目录吞掉后续ONNX后端/模型参数，CLI退回默认NCNN报模型缺失，并非简单未下载。图片启动改为ArgumentList逐参数传递；主错误优先展示、进度/状态分行、详情按钮及完整UTF8错误日志已补。插件Release构建0警告0错误，真实子进程参数回读/错误详情/600与1100宽布局及96/120/144/192DPI往返通过。未跑真实ONNX推理或在反馈者设备验收，未部署/发布，1.3.13保持；本轮只重建插件DLL，先前候选EXE/ZIP/安装器尚未包含图片修复，后续分发前须完整重打包。

- 2026-10-20 13:53：同工具继续核查ARM问题；CLI RID=win-x64、Burn Platform=x64，FFF.Native.dll PE Machine实测0x8664。当前不能宣称兼容ARM64原生宿主。建议下一步安装器读取宿主EXE实际PE架构并对ARM64明确拒绝/提示，不能只加入arm64文件名；也不应仅因OS为ARM64就将x64仿真情形等同原生ARM宿主。用户本轮询问方案，尚未实施架构检测或完整ARM移植，无ARM设备运行验收。

- 2026-10-20 13:13：新 Codex 会话，main/origin/main 472d62f 启动同步且干净。已修复首次下载 `FFmpegFreeUI.x64.exe` 被安装器/自更新器拒绝的问题，统一识别两种名称并同步提示。质量评测全局替代进程误收原生 FFmpeg 参数的冲突已补转发，已停用启动时清除本插件遗留路径。完整 publish、两种名称安装/x64自更新回滚、真实 FFmpeg 六项/宿主接口/既有七项通过；本地候选 1.3.13，未部署/发布/提交。第三方原反馈细节未知，**启用时内置 VMAF 模型扫描目标仍受全局替代路径影响，未解决**，不得宣称完整质量评测已恢复。详见 [排查说明](../host-install-quality-compatibility.md)。

- 2026-10-16 21:54：**本轮完整修复已提交上游[PR #12](https://github.com/maxzrb/VideoEnhancer/pull/12)，OPEN、非草稿、可合并，未合并/发布/部署。**源码提交f29d0112b92a8572ddc3df8e61ec60123890ccfd，源user-Wing/VideoEnhancer-fork:fix/realtime-preview-20261016，目标maxzrb/VideoEnhancer:main，已附当前聊天；远端回读CLEAN、检查列表为空，不宣称CI通过。10项源码/测试/文档符合范围，版本仍1.3.13，未上传问题说明/媒体/二进制。收尾记录随同PR分支普通提交推送；已跟踪修复无其他未提交改动，用户videoenhancer pr.txt保留未跟踪，因此整个工作树并非完全干净，无需再次保存本轮源码。

- 2026-10-16 21:53：用户授权将本轮完整实时预览修复提交maxzrb上游PR，取代之前不提交/推送限制；不授权合并、发行、部署或改版本。目标maxzrb/VideoEnhancer:main，源user-Wing/VideoEnhancer-fork:fix/realtime-preview-20261016，上游472d62f未变、当前无对应OPEN PR。提交前托管构建0警告0错误、25项预览基础回归、18项倍率UI及LakeUI5.112实际GPU换图重验；前轮5.110、真实4K原片和纯压制日志保留。只提交本轮10项源码/测试/文档，不纳入用户问题说明、媒体、提取宿主DLL及产物。版本仍1.3.13；准备普通提交和推送fork，不直接推origin/main。

- 2026-10-16 21:42：**针对纯压制预览继续补修：音频/探测阶段等待视频，阶段/进程/时间回退及输出截断重置游标，使用当前步骤临时视频输出；失败关键帧保留重试。**已确认用户安装的是上轮修复DLL（4F40…），不能归咎旧版未替换。本轮新DLL CBDCE1173744CD436FA50007CB4840B2CA1EB4444C926D03E28D58D0AE1B93C1尚未部署。原安装DLL在新增音频阶段测试失败；修订版25项基础检查通过。用户OP原片为3840×2160/约48fps/AV1/yuv444p12le，3秒p6/CRF12禁音频纯压制144包/3.003秒成功，模拟音频→真实视频编码期间收到6张不同预览。原片四档也持续换图，但解码使实际间隔约1.26/1.32/4.01/6.12秒，不能宣称精确达到选项周期。原片8秒无损截段未封口写入可更新三个关键帧；两版LakeUI GPU表面读回确认实际插件回调红→蓝正常，没有修改LakeUI控件。真实安装宿主分步成员契约与18项倍率UI通过；完整宿主实际任务/全部用户预设可视验收仍待替换候选DLL后确认。版本1.3.13保持，普通发行构建FFF下载限制保持，未提交/推送/PR/发布/改安装或用户原视频；工作树非干净，建议确认后提交。

- 2026-10-16 20:56：**本机源码已同步最新origin/main 472d62f（1.3.13），实时预览两项修复已完成本地回归，未安装/提交/推送/发布。**从最新上游建立fix/realtime-preview-20261016，旧分支和用户未跟踪videoenhancer pr.txt保留；PR11当前已MERGED，不再沿用旧OPEN状态。关键帧/输入帧率探测均异步、单航班、2500ms超时终止进程；关键帧改-read_intervals窗口包PTS/flags，不解码全量帧，独立记录探测大小，支持PTS0。定时模式按上次抽帧进度而非上一Tick判断、取消0.25秒内容门槛，调度100ms，切换模式/任务/隐藏/停止取消旧工作并拒绝旧画面。旧代码两项失败复现；新增慢探测/UI心跳/超时/去重/取消和真实媒体回归通过，0.5/1/2/3秒实测约0.53/1.10/2.08/3.04秒，未封口AV1/yuv444p12le样本持续显示多个新关键帧且写入进程正常完成。托管DLL构建0警告0错误；普通构建受FFF固定上游下载失败阻挡，使用DesignTimeBuild=true跳过依赖下载进行编译，不能称完整发行构建通过。38项Python、18项倍率UI、宿主契约和LakeUI5.110/5.112预览回调通过。现版本保持1.3.13，原GB级原片/实际3FUI可视交互仍需用户复验；建议提交保存本轮修复后再切换工具。

- 2026-10-06 20:36：**1.3.13已正式发行并完成验收**：[GitHub Release](https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.3.13)五项正式资产，main/发行标签源码b97622a。四宫格三文件及按钮/窗体/回调/释放/专属DPI残留安全剥离，当前实时预览双LakeUI回调通过。完整对应源码合为一个独立ZIP仅GitHub；ModelScope仅本版三个运行附件与stable/说明，Models备用EXE同步，API列表确认无源码附件。10项远端实下载大小/SHA通过。完整安装载荷已安全部署本机，45文件与ZIP一致、FFF10DLL齐全，配置/用户模型/aria2/7zip/RTX保持，未启动宿主。后端2026.09.30.1无变化，不重发Python/模型/RTX。必要本地门禁通过，6GB/1080p/4x保存OOM及同条件历史速度差异仍保留。本条收尾记录待普通提交推送，最后核对干净工作树与远端SHA。

- 2026-10-06 20:30：1.3.13最终构建与必要门禁通过，四宫格专属代码已剥离；修正安装/Burn检查的旧Artifacts路径误读。后端UNCHANGED，准备冻结并上传五项GitHub资产/运行镜像，源码ZIP仅GitHub。提交3747d0a已保存，检查脚本和本条待保存，正式发布仍待完成。

- 2026-10-06 20:20：继续发行1.3.13，新增四宫格残留安全剥离范围；完成引用检查并删除专属三文件/入口残留/DPI测试，实时预览兼容层保留，构建与发行门禁待执行。

- 2026-10-06 19:48：用户明确授权发布1.3.13，并指定项目/第三方对应源码合并为一个独立ZIP，仅上传GitHub Release，不上传ModelScope。Git启动已同步且干净，main15e4139，v1.3.13未存在。版本源同步1.3.13，发布脚本分离GitHub源码目录与ModelScope运行白名单暂存目录，来源说明/README/发布流程同步；旧版本记录移历史并补1.3.12历史，1.3.13当前为发布中。准备本体构建、既有门禁、后端逐文件审计与远端哈希核对；不追加长速度测试，保留6GB/1080p/4x保存问题。

- 2026-10-06 19:34：用户授权安全合并PR10/11，已完整合入main：PR11 eb51739，PR10 c3f667d，合并前审核恢复点81be99d/codex/pre-pr10-pr11-20261006。产品代码无冲突，两份记录冲突已保留双方会话且逐块校验。组合版在Artifacts/pr10-pr11-merged完成publish、110项打包/真实项目内安装及FFF API11、LakeUI5.110/5.112实际回调、FPS和倍率UI18项检查；转换器内嵌资源/源码ZIP SHA一致。源码ZIP约60MiB独立，运行ZIP约17MiB，包内无源码归档。根据用户“无必要就不发”核对LGPL2.1第4条、MS-RL3(A)与GPL2第3条：相关第三方完整对应源码须可获取，ZIP形式非强制；当前仓库自动源码不含完整FriBidi/构建补丁/WiX源码，因此保留PR10独立source.zip作为后续发行的履约方案，旧1.3.12不补发、不上传Release、不改版本、不部署。两PR远端均MERGED，origin/main已包含两个合并提交；本条收尾记录将提交并普通推送，完成后核对工作树与远端SHA。原速度反馈同条件A/B及6GB/1080p/4x保存OOM仍未解决，不恢复长测速。

- 2026-10-06 19:32：用户授权安全合并PR10/11，已完整合入main：PR11 eb51739，PR10 c3f667d，合并前审核恢复点81be99d/codex/pre-pr10-pr11-20261006。产品代码无冲突，两份记录冲突已保留双方会话且逐块校验。组合版在Artifacts/pr10-pr11-merged完成publish、110项打包/真实项目内安装及FFF API11、LakeUI5.110/5.112实际回调、FPS和倍率UI18项检查；转换器内嵌资源/源码ZIP SHA一致。源码ZIP约60MiB独立，运行ZIP约17MiB，包内无源码归档。根据用户“无必要就不发”核对LGPL2.1第4条、MS-RL3(A)与GPL2第3条：相关第三方完整对应源码须可获取，ZIP形式非强制；当前仓库自动源码不含完整FriBidi/构建补丁/WiX源码，因此保留PR10独立source.zip作为后续发行的履约方案，旧1.3.12不补发、不上传Release、不改版本、不部署。本地合并完成，准备普通推送origin/main，远端PR状态待核对。原速度反馈同条件A/B及6GB/1080p/4x保存OOM仍未解决，不恢复长测速。

- 2026-10-06 18:00：PR #10/#11 审核完成，建议接纳，未合并。固定头 ea3776f / 6f0756b，共同基线 main f261e37；报告 docs/pr10-pr11-review.md。PR11 在 LakeUI5.110/5.112 实际回调均通过，未修复插件在5.112复现同一 set_Image 异常；此前AVV3图内缩放已生效，本PR主要补内嵌转换脚本与FPS统计，不能据作者异机/改SVT参数结果宣称原9→3.9反馈全部解决。6GB/1080p/4x保存校验OOM仍未处理，未重跑大尺寸/长测速。PR10完整publish、40归档与110打包检查通过；取消RAR支持。PR11两构建、CPU/CUDA2项、FPS与倍率UI18项通过。两PR产品代码自动合并，STATUS/中文进度冲突需保留双方；无实际组合运行。主工作区保留原记录改动，仅新增审核报告并更新两份记录，非干净，无提交/推送/部署/发布。

- 2026-10-06 13:51：**本轮修复已提交上游[PR11](https://github.com/maxzrb/VideoEnhancer/pull/11)，未合并/发布。**源码提交4583bbd6d278b8605c214cb9ea3dcdb211d7e465，源user-Wing/VideoEnhancer-fork:fix/trt-native-lakeui-20261006，目标maxzrb/VideoEnhancer:main；普通OPEN PR（非草稿），回读mergeStateStatus=CLEAN，尚无CI检查，不能写成CI通过。21项源码/测试/文档仅包含本轮修复，版本1.3.12保持，无视频/权重/Engine/安装二进制；PR已附当前聊天。构建和定向回归均通过，性能边界已列入说明；收尾记录随PR分支同步，不直接修改origin/main或fork/main。

- 2026-10-06 13:49：用户已授权将本轮AVV3/LakeUI/FPS修复及测速记录提交maxzrb上游PR，覆盖前述仅本地不推送的限制，但未授权合并/发布/改版本。当前fix/trt-native-lakeui-20261006基于origin/main f261e37，上游已最新；目标maxzrb/VideoEnhancer:main，源user-Wing/VideoEnhancer-fork同名分支，尚无对应PR。提交前复验build0警告0错误、38项Python、18项倍率UI、FPS/ETA、LakeUI5.110/5.112实际预览回调、宿主契约均通过。全部dirty文件均为本轮已记录的源码/测试/文档，准备显式暂存、提交和推送；视频/Engine/安装包/本机缓存不纳入，版本1.3.12保持。

- 2026-10-06 13:44：**MyGO / AVV3 TensorRT 2x / 用户新SVT参数实际约三分钟测试通过，未持续掉到4fps。**输入01.mkv为1080p/23.976，复用1080p/scale2缓存、FP16无分块，p6/CRF12/yuv444p10le、禁音频；新串tune0/CDEF-1/scm3/QM2及4/variance1/filmgrain5非adaptive/AC1/lp4完整保持。编码启动后181.69秒正常停止，分段超分7.821→8.196→8.694fps，编码7.330→8.499→8.882fps；积压约140帧后缩至约100帧、编码工作集约9–10GB、GPU大多高负载，无采样热降频标记。输出1575视频包/65.691秒，AV1/3840×2160/yuv444p10le，仅视频；编码末frame1575/progress=end、首帧解码通过，不宣称全片逐帧解码。证据.work/verification/20261006-mygo-avv3-svt，[报告](../trt-preview-performance-20261006.md)已追加。只改诊断脚本/文档，不改预设/产品/版本/安装，1.3.12保持；仍未提交/推送，整集持续性及旧版历史差异待验证。

- 2026-10-06 11:14：用户明确“不必测了，等pr”，已终止当前冷却复测进程树，不再追加测试，等待贡献者 UI/AVV3 PR。1.3.12发布/本机/隔离EXE SHA一致；1080p/FP16/60帧空输出已有2x 3.984FPS、3x 3.643FPS，4x诊断3.574FPS（原版保存校验在6GB显存OOM，仅测试改CPU数值比较后构建）。4x回传后缩小的路径对照2x 3.536FPS、3x 3.544FPS；仅路径模拟，不是旧发行版同机A/B。GPU明确SW Power Cap/SW Thermal Slowdown Active，当前55W/默认80W、纯Engine测时577–900MHz，不能把9→3.9全部归因代码或宣称已确认完整性能回退。此前修复已生效，但小尺寸验收未证明恢复9FPS。产品源码/版本/安装/发布均不改，完整证据Artifacts/avv3-speed-audit。

- 2026-10-06 10:07：**SVT参数逐项短测确认主要降速项为显式 enable-cdef=1。**直接压用户Rebellion2160p原片前240帧，不超分、不跑完整片，p6/CRF12/yuv444p10le固定。完整串4.726fps，快速组合11.808fps；完整串只去掉CDEF为10.002fps，只改为用户追加要求的enable-cdef=-1为10.689fps；快速组合仅加CDEF1降到4.877fps。AC0/DLF1/QM0/TF1/variance0及删DLF均约4.9–5.2fps，没有单独恢复。11组串行，速度按240/benchmark rtime，包含短片启动/排空，不称全片稳定值；画质/码率等价性和1.3.0历史差异仍未验证。新增release/tests/MeasureSvtParameters.ps1及[排查报告](../svt-parameter-ablation-20261006.md)，证据.work/verification/20261006-svt-ablation。版本仍1.3.12，本轮不改产品代码/安装/预设，不关闭已打开宿主，不commit/push/PR/Release；保留之前所有未提交修改。

- 2026-10-06 09:34：用户授权仅将SVT preset6改10作持续对照，其余参数/模型/片段/运行环境保持，不写回预设。**能跟上约9fps，但请求p10被SVT4.2.0的4K Random Access限制为实际p9。**960帧渲染106.72秒（9.00fps），处理中约9.3–9.5fps，未降到4；GPU多约90%–97%、编码工作集约12GB、PPCS156（p6为300）。ffprobe完整确认AV1/3840×2160/yuv444p10le/960帧；配置SHA FDEAC061…保持，无代码/版本/安装/发布更改。日志fixed-janai-svt-p10-960.*及复验报告已追加；旧版p6能9fps的差异仍未定位，不能将快速preset测试当作旧版回归已修复。

- 2026-10-06 09:27：**本地 TensorRT / LakeUI 修复已部署，保持 1.3.12，不发布远端。**已从 maxzrb 的 origin/main `f261e37` 建立 `fix/trt-native-lakeui-20261006`，旧 feature/backup 分支保留；origin=maxzrb/VideoEnhancer，fork=user-Wing/VideoEnhancer-fork，不能沿用下文旧会话远端命名。AVV3 显示 `realesr-animevideov3 2/3/4x`，用户确认保留官方 4x 权重、GPU 图内 2x/3x 输出；转换脚本内嵌随 CLI 同步，4x 与 >4x 策略保持。实时预览/四宫格兼容 LakeUI Image/Source，修正 FPS 首条进度帧偏移；没有调整 UI 布局或画质参数。
- 持续降速已按用户 SVT-AV1 参数复现：OP.mkv 前 960 帧、AnimeJaNai 原生 2x、TRT FP16、无分块，NVENC p1/CQ30 为96.81秒（9.92fps），用户 libsvtav1 preset6/CRF12/yuv444p10le/完整 svtav1-params 为256.29秒（3.75fps）。143秒附近超分803帧但编码337帧，编码工作集约23–25GB，GPU多次1%–3%，无热降频标记，后期GPU完成后继续编码排空；瓶颈在SVT编码反压，不宣称TRT已将同参数整链恢复9fps。尚未做1.3.0同环境历史对照。证据见[复验记录](../trt-preview-performance-20261006.md)。
- 验证：LakeUI5.110/5.112实际插件帧回调、38项Python、18项倍率UI、FPS偏移/暂停/ETA、host契约、安装/自更新/回滚通过；AVV3新建2/3/4x Engine输出160×128/240×192/320×256，6x复用4x输出480×384，均12帧。已用官方自更新入口部署，本机EXE/DLL/转换脚本与产物一致，配置SHA256 FDEAC061…保持；备份 `.work/backups/20261006-before-trt-preview-fix`。未启动3FUI，实际可视预览待用户复验。源码含本轮未提交修改，无提交/推送/PR/Release操作。

- 2026-10-05 18:04：本轮四项已完成，源码提交 649aeb9 已推送；[PR #10](https://github.com/maxzrb/VideoEnhancer/pull/10) 已创建（OPEN、非草稿、可合并），[issue #6](https://github.com/maxzrb/VideoEnhancer/issues/6) 已附核查证据并以 completed 关闭。MIT 原创 C#/VB、RVE Python AGPL-3.0-only、已确认 LakeUI 赞助授权及全部第三方许可分界已落实；FFF API 11 独立构建获取/分发，移除 SharpCompress并统一 7za，源码与二进制分包。最终 publish 0 警告/0 错误，40归档/110打包/8下载/6后端更新/5门禁及安装/更新/回滚通过。分支 fix/dependency-licenses-native-archives；收尾记录提交后同步并复核干净工作树，未合并 PR、改版本、发行或部署。以下记录均为历史。

- 2026-10-05 15:15：用户反馈 RTX 报 `The first backend release writes MP4 output.：rawvideo`，已通过源码历史定位为旧组件请求校验：ea16ce4 删除 MP4-only 限制，c83df0f 加入原始帧管道；当前2db5b02不含该错误，CLI明确传rawvideo/framePipePath。判断为新版CLI调用旧RTX组件；用户实际EXE/hash未取得，尚待核对更新及旧路径残留。优先加载bin/rtx-video/vsr_backend.exe，其次runtime/vsr_backend.exe，前者旧副本可能遮蔽后者。仅诊断与记录，无代码修改、部署或发布。

- 2026-10-05 15:08：本轮跨设备 Codex 续接，整改第三方许可、FFF.Native 独立分发及统一 7za 解压，完成后向 maxzrb/VideoEnhancer 提交 PR 并核查 issue #6。用户已确认取得 LakeUI 赞助许可证；VideoEnhancer 自有源码保留 MIT。当前主线 f261e37/1.3.12，以下旧暂停与候选快照均为历史，发行收尾已见最新日志。

- 2026-10-04 23:49：**老视频 RTX 再排查修复完成，仅本地候选。**真实奇数尺寸 MPEG-4 Visual 343×259 复现 D3D11 上传缓冲失败（报 Cannot allocate memory）；内部 NV12/P010 缓冲偶数化+边缘补齐，保持可见尺寸，完整 CLI 4x 输出1372×1036/4帧通过。补 RGB/PAL/灰度/打包YUV软解帧转换，原BGR24/gray的 format_unsupported 已消除。11老视频样本、五解码及五黑边回归、19C++单元通过；RV40仅四包视频前缀，不含完整RMVB/COOK验收。报告 docs/rtx-legacy-decode-audit.md，综合候选 patch 基于6afb9a8并包含黑边修复，不能与 visible-rect patch 叠加。候选SHA 690b0801859eb625fb32b7706d378046777c6fe5363433983eac522413396983，替代上条黑边候选SHA；用户原片/日志/RTX是否更新未知。继续暂停上传、推送和本机部署。

- 2026-10-04 23:01：**RTX黑边已构造复现并完成本地修复验证，未部署/发布。**342×258可见画面/384×288编码画布的合法crop样本，原组件4x输出右/底黑边283274像素，2x也复现70646像素；源片正常解码无黑边。根因D3D11源矩形禁用，采样隐藏编码填充；硬解需显式可见矩形+crop偏移，软解保留并完整应用crop避免对齐残边。修复后五裁剪/非对齐输入黑像素0，既有五解码及16C++测试通过。反馈原片未知，不能断言完全同根因。报告docs/rtx-black-border-audit.md；候选RTX hash04fd467035699b97022ef955d4e593c2fb37297ca03bc011dc8b48dcc4fca83f。

- 用户“先不急发布”暂停后续发行；组件识别修订1.3.11源码/标签9989899及GitHub/两处MS资产在暂停到达前已上传，尚未回读修订11项远端hash/本机覆盖。暂停后未继续上传、推送或部署；黑边修复与同日期RTX严查SHA补充仍本地未提交。

- 2026-10-04 22:28：用户“这些做完后覆盖11”明确授权同版本修订1.3.11，取代临时1.3.12开发分流，版本源已恢复1.3.11。通用Bin组件SHA256安装标记、旧安装版本待核验、同路径旧完整包/旧续传缓存失效已实现。组件状态22场景、真实下载/标记及旧缓存替换通过；0警告0错误。先前1.3.11五资产留存Artifacts/release-1.3.11-before-component，WiX已clean避免同版本载荷缓存；修订发行构建/门禁进行中，随后覆盖源码标签/GitHub/MS及本机。RTX独立包仍2026.10.04.1，不覆盖其权重/运行库。

- 2026-10-04 22:19：**1.3.11正式发布完成**：[GitHub v1.3.11](https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.3.11)、ModelScope Releases及Models备用EXE同步；源码/标签7ffeea2。RTX2026.10.04.1同步Models，源码6afb9a8/tag已推送。11本体远端实际下载hash+RTX归档hash+最新包筛选通过，双源故障回退通过；真实CLI覆盖旧RTX并记录版本通过。本机正式升级1.3.11及RTX，配置/用户清单/aria2/7zip保持，宿主未启动。用户新增要求：其他组件也须更新识别，随后独立实现，不修改已发布1.3.11资产。

- 2026-10-04 22:12：用户已授权发布1.3.11，覆盖之前仅本机试用限制。版本源与分类说明已更新；补RTX安装版本标记及下载页“可更新”入口，旧用户升级本体后刷新列表即可下载覆盖组件。RTX独立版本2026.10.04.1，源提交6afb9a8。发行五资产已冻结，本地publish/安装与回滚/自更新/Burn/队列/宿主/滚动/Python11项/组件状态4场景通过；Python独立归档仍2026.09.30.1，29,709文件审计UNCHANGED，尺寸脚本作为CLI内嵌资源同步，不上传新Python包。即将提交推送和发布双源，远端回读及本机正式升级尚待完成。

- 2026-10-04 21:47：AVV3官方PTH确认网络4x，目标2x来自后缩放；官方示例用CPU Lanczos4，项目TRT沿用图内双三次。更正NCNN“原生2/3x”：本项目2/3x图仍48通道卷积+PixelShuffle4，末尾Interp0.5/0.75，属于2/3x输出图，不是独立2/3x训练网络；待复核界面/清单用词。仅文档纠正，不修改已部署修复。

- 2026-10-04 21:30：**用户授权部署供3FUI测试，已备份并部署到本机Plugin目录。CLI/插件DLL/RTX组件与配套尺寸脚本共16项hash核对通过，配置/用户清单/aria2/7zip保持。真实安装CLI对FMP4样本RTX2x输出1280x720/4帧成功；宿主未启动，等待用户测试。仍1.3.10本地试用，不发布远端。**

- 2026-10-04 21:21：**模型目标尺寸与RTX解码回退修复完成，隔离构建/实机定向验收通过。TRT低倍率恢复图内双三次，CUDA及BasicVSR++张量侧Lanczos4留在GPU；NCNN/ONNX/Flash现有CPU输出在下游前调整。六后端、图片、两种补帧顺序、跨后端及TRT分块/高倍率通过；RTX五输入和完整CLI FMP4输出4帧通过，双显卡能力探测同步选择NVIDIA。源码差异及候选资产可审查，未部署/发布/改版本/提交/推送。**

- 2026-10-04 19:47：MPEG-4 Visual对照已复现RTX普通尺寸解码失败：FMP4 640x360 RTX首包Invalid argument/0帧；同源NCNN2x输出1280x720/4帧成功，低尺寸192x128 RTX软解输出384x256/4帧成功。三FourCC样本FFmpeg/OpenCV通过。sidecar仅按低尺寸软解，缺按编码能力回退；待确认用户失败后端/日志，详见[定位报告](../mpeg4-visual-decode-audit.md)，未实施修复。

- 2026-10-04 19:40：全后端补查完成。CUDA/NCNN/ONNX低目标同样原生推理后FFmpeg缩小，相比旧RVE队列前OpenCV缩小改变管道量/算法；先超后补可一直按原生高尺寸运行。FlashVSR2/4x直接推理，BasicVSR++官方4x仍后缩放。统一方案扩大至全部后端，详见审计报告；未实施产品修复或测速。

- 2026-10-04 19:37：全模型倍率路径审计完成，见[审计报告](../model-output-scale-path-audit.md)。98项清单中41项TRT（11项4x、28项2x、2项1x）共用通用转换入口，低倍率输出风险不限AVV3；视频/图片、分块及组合补帧须整体处理。FlashVSR显式2/4x保留，其他后端原生后缩放不能直接等同TRT旧版回归。尚未实施产品修复或逐模型速度测试。

- 2026-10-04 19:33：用户确认AVV3为TRT。发现旧版按后缀传目标倍率到convert_tensorrt.py，FinalOutputScale将4x后bicubic缩小编入GPU引擎；新版固定4x Engine→4x帧回传/管道→FFmpeg Lanczos缩小，存在可解释的性能退化路径，尚未同参数计时。FFmpeg本机包含RM/RV10–40；官方RMVB样本前缀4帧RGB解码通过，OpenCV首帧可读，但帧数报告偏大。四宫格漏rm/rmvb扩展名，RVE元数据依赖OpenCV，需定向修复；本轮未改产品代码。

- 2026-10-04 19:21：三条用户反馈完成代码核查：普通RVE由后端启动FFmpeg默认CPU解码并管道送帧，分段同样软解；RTX为独立sidecar，历史低分辨率软解已有专项修复，不能据此宣称所有编码都可回退。AVV3内置NCNN有原生2/3/4x，PTH登记4x；目标2x在固定4x模型后缩放。已询问失败后端/日志、模型格式及前后版本，未修改产品代码或发布。

- 2026-10-04 11:35：**1.3.10正式发布完成：[GitHub v1.3.10](https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.3.10)、ModelScope Releases及Models备用EXE同步；源码/注释标签9bfba97已推送。PR9合并fb19abe，PR8仅aria2选择性提交5f1c9c0，原PR8已关闭。11远端实际下载hash、双源故障回退通过；本机正式升级1.3.10，配置/用户清单保持，aria2-next2.8.3。Backend继续2026.09.30.1、不动模型权重；发行收尾文档提交推送后核对干净工作树。**

- 2026-10-04 11:25：1.3.10主线整合与最终门禁完成，五项资产已冻结。PR8仅aria2选择性提交5f1c9c0，PR9合并fb19abe；build/publish0警告0错误、六类插件UI/宿主契约、下载队列5场景、Python路径16项、发布5/后端更新6、内外层安装回滚/自更新通过。后端逐文件UNCHANGED，准备推送main/v1.3.10并发布双源。

- 2026-10-04 11:15：用户反馈试用功能合理，明确授权选择性合并PR8/PR9并发布1.3.10；覆盖先前不正式合并/不发布限制。PR8仅aria2提交5f1c9c0，PR9原版ae94b26无冲突合入；保留倍率语义和WiX。准备正式发行门禁、双源发布与本机升级。

- 2026-10-04 10:46：用户已升级3FUI至6.2.35/LakeUI5.110；PR8仅aria2-next2.8.3版本/固定哈希/源码与许可打包选择性移植到main，不合并倍率或安装交互。PR9精确ae94b26在Artifacts/pr9-review隔离组合publish通过，已备份后部署；EXE/DLL/aria2哈希一致，配置/用户能力清单保持。PR9未合并，未发布/提交，等待实际试用反馈。详见[审核报告](../pr8-pr9-review.md)。

- 2026-10-01 17:54：**1.3.9已按授权替换为8x修订版**。目标范围1–8，旧9–16x配置载入为8；源码与v1.3.9标签`b1cebcb`已推送，五资产/稳定清单/分类正文及两处ModelScope同步。11项实际下载哈希、故障回退通过，本机同版本替换成功且配置/用户能力清单/aria2保持。已安装旧1.3.9可等后续版本正常更新；修订及收尾记录已推送，工作树干净。

- 2026-10-01 17:47：8x范围修订及旧配置兼容通过定向CLI/15项UI检查；最终build/publish0警告0错误、安装/自更新及ZIP/清单哈希通过，Backend审计仍UNCHANGED。冻结修订资产，开始按授权提交并替换1.3.9标签/GitHub与ModelScope资产。

- 2026-10-01 17:41：用户明确授权将目标输出倍率上限改8x并替换已发布1.3.9；CLI/插件/图片桥与旧配置载入同步调整，原生能力不变。原发行资产本地保留，按同版本覆盖流程重新构建、验证、更新标签及双源资产，正在实施。

- 2026-10-01 17:30：**1.3.9正式发布完成**：[GitHub v1.3.9](https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.3.9)、ModelScope Releases及Models备用EXE已同步；源码/注释标签`0f38b64`已推送。五项资产双源及Models共11实际下载大小/SHA256通过，双源故障回退通过；本机正式升级1.3.9，配置/用户清单/aria2保持，未启动宿主。独立Backend继续2026.09.30.1。收尾文档提交推送后核对干净工作树。

- 2026-10-01 17:22：1.3.9本地构建和版本/清单/ZIP哈希通过，内层安装器与自更新隔离通过，Python33/33、倍率参数、UI12/悬停23、发布门禁5/后端更新6通过；独立Backend审计UNCHANGED。准备提交推送、标签和双源发布。

- 2026-10-01 17:17：用户明确授权正式发布1.3.9；已同步Git、确认凭据和版本未复用，版本源/发行说明/版本记录更新。构建、后端逐文件审计及最终版本门禁进行中，之后提交推送并发布双源；不重复完整GPU矩阵。

- 2026-10-01 17:01：用户截图反馈长路径/SHA-256仍裁切，已改为可选择复制的LakeUI只读多行文本框，字符自动换行并保留完整原文。两项长字段96高，实际落实固定说明/按钮行与小屏滚动；17项布局/字符覆盖检查通过，最终构建与本地部署哈希一致，配置保持。

- 2026-10-01 16:42：修复能力编辑弹窗底部裁切，路径/校验值、说明与按钮预留独立行，小屏可滚动。导入选择按钮按实际字体测量宽度。9项布局检查、编译/publish及diff检查通过，已部署本机，配置哈希不变。

- 2026-10-01 16:24：修复模型悬停提示窗释放后的复用与已显示状态阻止再次显示；提示关联当前菜单弹窗。介绍依据公开作者资料重写，纠正实拍/动漫定位、具体修复用途和过时限制，来源见[模型介绍依据](../model-introduction-sources.md)。23项提示/文案检查及12项倍率UI检查通过，已部署本机。

- 2026-10-01 15:54：用户选择/重新选择超分模型即恢复原生输出倍率(OutputScale=0)，两页同步；清单刷新与补帧选择保留目标。12项UI检查通过并部署本机。缩放算法保留Lanczos，本机mpv HQ放大ewa_lanczossharp、缩小catmull_rom，仅核对比较未移植。

- 2026-10-01 15:45：旧导入倍率已确认会传给RVE输出缩放覆盖；TRT用户改2x/3x可用源于真实推理后缩放，旧字段混合了两种倍率语义。

- 2026-10-01 15:30：修复切换模型后倍率提示滞后；菜单保存新模型ID后刷新，旧列表入口也同步刷新工作台/图片提示。8项UI检查通过，完整构建并再次部署本机，DLL/EXE哈希一致，未自动启动宿主。

- 2026-10-01 15:18：按用户要求已将模型架构/输出倍率改动部署到本机3FUI测试；正式自更新返回UPDATE_COMPLETE|1.3.8，DLL/EXE与完整构建产物哈希一致，现有插件配置哈希未变，未自动启动宿主。

- 2026-10-01 15:10：模型架构家族统一与原生/输出倍率分离已完成；98项逐项审计，修正42项内置架构/输入约束/多倍率声明。详见[审计报告](../model-capability-audit.md)与[逐项证据](../model-capability-audit.json)。代码尚未提交；随后按用户要求已部署本机测试，版本号保持1.3.8，不发布远端。
- 新增 `-output-scale 1–8` 与工作台/图片页选择，默认原生；固定权重先原生推理再Lanczos缩放，FlashVSR可直接2x/4x。TensorRT缓存按推理倍率复用。旧用户路径、ID与能力记录不自动改写；重新检测先展示差异、载入修正窗口后由用户保存。

- 上一正式版本 **1.3.8 / 2026-10-01**：GitHub [v1.3.8](https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.3.8)、ModelScope Releases及Models备用EXE已发布，标签指向源码提交 `2895ce8`；未覆盖旧版本。
- 本日下载/解压/缓存/WiX改动已纳入1.3.8；本地构建与门禁、11项双源文件实际下载哈希、双源故障回退均通过。宿主退出后经正式自更新入口部署本机，备份与EXE/DLL哈希已核对；未自动启动宿主，重启后的真实窗口观察仍由用户完成。
- Python Backend沿用 **2026.09.30.1**：29,709文件审计UNCHANGED，远端channel仍保留2条历史补丁，不发布空更新。RTX runtime、模型、配置与独立组件未更换。
- 教程缓存位于 `Plugin/videoenhancer/cache/TutorialImages`，迁移已知旧图片缓存，保留冲突/无关文件。下载完整异常进 `logs/downloads.log`，文件部署失败进 `logs/installer.log`；错误提示样式与五秒显示时长保持。
- 7z 使用便携 7-Zip 26.03 x64 多线程解压，SharpCompress 先做归档路径/链接预检，原生 CRC 保留；单运行 EXE 内含工具、许可证和对应源码。界面仅显示解压百分比，不显示文件名；取消轮询只在任务有标记时启用。
- 下载全部先单独完成后端安装，再按列表顺序最多三个模型任务并行、持续补位。取消或普通失败不阻断队列；离线/认证问题停止补位并等当前任务结束。手动重试加入队尾，重复点击去重，有空位立即开始，按文件最新状态统计；不自动重试。
- 下载全部运行时可点击停止全部，停止补位并取消当前可取消任务；后端替换事务不强杀，安全结束后不启动模型队列。分类下载采用相同队列规则。Windows Job 负责宿主退出后的下载子进程清理。
- 保留现有 WiX Burn 6.0.2 窗口；链仅含 Permanent EXE，Cache=remove，默认 Burn 日志关闭，/log 诊断保留。实测正常成功/正常失败后无本次载荷缓存、Bundle 缓存、临时卸载和依赖登记。不是 MSI；旧缓存及异常强杀/断电、Windows 自身记录不保证清零。

## Active TODO

- [x] 2026-12-26 20:29 1.4.3 发行提交、标签、GitHub 和 ModelScope 双源发布及远端回读完成。
- [x] 2026-12-26 19:59 非 NCNN 画面位深复核、RTX 通用管道修复、两套运行库实测和本地测试包检查完成。
- [x] 2026-12-26 19:18 菜单修正版安装与实机插件回读复测完成。

- [x] 2026-12-26 19:15 按用户截图复现 SPAN 15 项错位并修复，覆盖超分、补帧和实测模型来源。

- [x] 2026-12-26 18:46 本机已从 RC1 切至 1.4.3 界面修正版，已验证安装文件、缩放与宿主接口。

- [x] 2026-12-26 18:41 重现并修复 9 个开关的布局和图片命名框宽度，真实宿主组件上验证首屏、切页、缩放及命中区域。

- [x] 1.4.3 RC1 已在本地锁定，详见最新 Session Log。
- [x] 2026-12-26 18:09 本机安装 1.4.3 RC1，环境、插件加载和队列实片检查通过。
- [ ] 收到正式发行指令后，再核对当时的 FFF.Native、LakeUI 和候选摘要，生成正式更新清单并按发布流程执行。

- [x] 2026-12-26 01:24 1.4.2 双源发布与本机升级验证完成，#18 已关闭。

- [ ] 跨 Y 发布时同步更新独立后端。现有候选已过全量解压和真实增量验证，若重新改动后端或压缩参数，重建并复核候选。继续跟踪带 NCNN RIFE 的 Vulkan 收尾警告和 HDR 长片实机观感。

- [x] 完成首轮导航外壳与超分工作台重构：`.NET 11` / LakeUI 5.501、左侧纵向导航、无滚动字段行布局和参考色前缀均已构建并通过关键 UI 探针。
- [x] 将最新候选安装到本机 3FUI，仅替换 `Plugin/videoenhancer.3fui.dll`；安装前后哈希一致，原 DLL 已备份。
- [x] 提炼并落实 LakeUI 参数页标准：3FUI 实测间距、导航去说明行、只留一条细分隔线、字段同宽、文字实测不截断，并把语义色与控件尺寸集中到共享标准。
- [x] 第二次安装最新标准版 DLL，保留首轮预览版备份，并重新启动 3FUI。
- [x] 根据第三轮截图删除纵列搜索框、恢复三组透明间隔线、透明导航背景，并用 `GetPreferredSizeForText` 修正分组标题与栏外说明的实际裁切检测。
- [x] 第三次安装最新预览 DLL，并重新启动 3FUI。
- [x] 把主开关收进纵列顶部 `32 DIP` 控件带，删除工作台总览与处理程序占位页，把完整路径放入提示和状态栏，并保持透明纵列、三条 `12 DIP` 间隔线与 `800×520` 无滚动。
- [x] 第四次安装最新预览 DLL，备份上版并重新启动 3FUI。
- [x] 按截图反馈取消状态栏常驻的“处理程序就绪 + 路径”：正常时只显示“就绪”，缺失时才显示错误路径，完整路径仅保留在状态文字悬停提示。
- [x] 合并三个工作台页的重复页面标题与首个分组标题，恢复四组蓝色导航标题，并用自适应标题高度保持 `800×520` 无滚动。
- [x] 第六次安装最新预览 DLL，备份上版并重新启动 3FUI。
- [x] 二级纵列收窄到 196 DIP，文字左移到 6 DIP 内距，恢复三条模块分界线，并把每页首组标题改为从内容顶端开始的 32 DIP 行。
- [x] 修复 BasicVSR++ 下补帧开关不可操作：开关保持可点，补帧优先时自动关闭冲突的视频超分。
- [x] 第七次安装最新预览 DLL，备份上版并重新启动 3FUI。
- [x] 修正顶部信息图标被挤到第二行的问题，并在分组说明生成处统一裁掉末尾句号，消除分段页孤立句点。
- [x] 第八次安装最新预览 DLL，备份上版并重新启动 3FUI。
- [ ] 用户查看顶部信息图标位置、分段说明换行和补帧开关实际交互，再决定下一轮调整。
- [x] 完成非工作台模块第二批：统一 42 DIP 模块行、响应式右键/图片/分段页、3FUI「准备文件」来源文案，并回退两行页首方案为 32 DIP 单行说明。
- [ ] 用户在新预览中核对分段页“3FUI「准备文件」”文案、32 DIP 单行页首和各页响应式列表高度。
- [x] 完成引擎缓存统一：新增 `EngineCacheLayout`、`models\Engine-Cache` 三分区、RIFE 模型子目录、打开缓存按钮和转换输出路径，发布单文件 CLI 与插件 DLL 已安装并通过真实后端夹具探针。
- [ ] 用户在新预览中核对“检查更新”左侧“打开引擎缓存”按钮、三分区目录与 RIFE 任务落盘；旧缓存已移到项目 `tmp` 备份，不再参与读取。
- [x] 右键超分模型池已修正默认后端和工作台不一致的问题，加入后端模型总数、PTH/ONNX 来源区分、异步防串台和应用关系提示；候选 DLL 已构建并通过外观/DPI/滚动探针。
- [x] 右键超分修正版已安装：最终 DLL `2D7C8889...`，隔离注册表探针确认 CUDA、TensorRT、ONNX 三项可共存于同一菜单且各自保留后端；测试项已清理，宿主进程 `22464` 响应正常。
- [x] 右键超分已改为复用工作台当前模型：删除第二套大下拉框，页面直接显示工作台后端/来源/模型并一键加入；CUDA 与 TensorRT 两项加入和去重测试通过，最终 DLL `B1E6BCD1...` 已安装，宿主进程 `17744` 响应正常。
- [x] “工作台模型”字段标签已按标准分层：9.6 pt 次级文字色标题、9.0 pt 内容文本，并加入字号大小回归断言；最终 DLL `A2008051...` 已安装，启动后响应正常，当前已退出且无相关应用异常。
- [ ] 用户在超分工作台切换一个模型并验证右键页显示一致，加入后点“应用设置”；再切到另一后端模型加入，确认同一右键菜单可分别执行不同后端。
- [ ] 用资源管理器实际右键已加入的图片执行一次，确认图片输出、命名和宿主菜单刷新行为。

- [x] 用户重新打开3FUI后连续上下滚动超分工作台，确认`8 ms`定时器没有明显差异，也没有出现新的滚动问题；保留该调整并纳入1.3.18。

- [x] 完成1.3.18正式发行：冻结五项前端资产、完成后端2026.11.14.1完整包/增量包/channel上传、提交main与注释标签、发布GitHub和ModelScope并实际回读。

- [x] 超分工作台滚动背景断层实验已全部回退并部署原始基线；用户已明确原始状态优于三版候选。后续若继续处理，只考虑稳定不透明底色或LakeUI单surface滚动能力。

- [x] 超分工作台滚动背景断层第三版已部署本机3FUI测试；用户实机确认仍有断层。LakeUI 5.201.0与最新上游相关实现一致，插件侧参数修复路径已排除。

- [x] 后端增量更新补丁链修复已部署本机3FUI测试：只更新前端EXE/插件DLL，安装后CLI与后端状态通过，157个模型及用户模型清单保留；用户重开宿主后的实际界面/任务验收仍由用户完成。
- [x] 模型下载页重复后端修复：已提交d4f4593并通过CLI/插件编译、定向契约和真实远端列表检查；待下个版本统一合入发行，公开v1.3.17不改写。
- [x] 正式发布1.3.17：版本提交41f7a92、注释标签v1.3.17、GitHub五项冻结资产、ModelScope运行附件和Models备用EXE同步；双源实际下载与本独立后端2026.11.09.2增量升级通过。
- [x] RVE全链路16bit源码与配套前端：包内问题、主线中文ONNX路径、PR17提示和脚本所有权、16bit中间文件/分段、NCNN输入生命周期均已修正；CPU/GPU短样本与UI/DPI通过，已随1.3.16正式发布。
- [x] 后端/前端配套发布：ModelScope独立后端升级至2026.11.09.1，完整包、增量包和channel远端通过；补丁从既有cli受管标记和标准旧后端两种起点实测成功。
- [x] RGB48完整扩大矩阵：629例中617 PASS、1 PASS_GATE、11个RTX3060 Laptop 6GB资源OOM、0个已知内容失败；3个TensorRT FP16黑帧已修复并由原失败案例端到端复验。
- [ ] 可用性边界继续验收：长片吞吐、RTX/HDR边界、FlashVSR/BasicVSR++在更大显存设备上的组合、RIFE端点与时长行为仍需后续样本。

- [x] 正式发布1.3.15：源码/标签、五项GitHub资产、运行镜像、十项实下载hash、回退分支隔离验证与本机正式升级完成；ModelScope登录已由用户刷新并验收上传。

- [ ] 用户重开本机3FUI验收PR13默认编码/HDR状态、PR14 VMAF模型列表、PR15 ONNX TensorRT选择/自动与手动转换；候选已部署，文件/脚本/保护项校验通过，尚未实际宿主窗口验收。

- [x] PR13：7b0ea06修正数字第0路编码器识别，真实FFmpeg保持FFV1，音频单独指定/末项覆盖回归通过；已随main推送，远端PR13回读MERGED。
- [x] PR15：0422327将统一目录能力的inputMultiple传入手动转换，内置/用户/旧协议/真实子进程及1920x1088 GPU构建通过；已随main推送，远端PR15回读MERGED。
- [x] 审查PR13/14/15固定头，报告docs/pr13-pr15-review.md；PR14实际宿主6.2.43模型补全入口及既有24项HostRuntime通过。旧VMAF待办在合并部署前继续保留。

- [x] 正式发布1.3.14：源码/标签、五项GitHub资产、运行镜像、远端十项hash、双源故障回退分支隔离检查与本机正式升级完成。

- [x] 用户授权提交前述两组修复：d7441ae、99ed3d9，已随main推送并包含于1.3.14。
- [x] PR12固定c68cb93审核完成，报告docs/pr12-review.md；25预览/18倍率UI/宿主接口/双LakeUI渲染通过。
- [x] PR12两项P2已在dbf7e24修复；29项预览与组合门禁通过，测试入口/双方记录完整保留。远端合并与本机部署执行见最新会话。

- [x] 图片超分盘符根目录/末尾反斜杠参数吞并：改ArgumentList，真实进程回读保留ONNX后端/模型；错误正文和完整详情入口及DPI布局通过。
- [x] 含图片修复及PR12修正的CLI内嵌插件/安装器/ZIP已完整重打并本机部署。
- [ ] 用户重开本机3FUI验收图片盘符根目录、错误详情及实时预览；第三方反馈者实际ONNX图片任务仍待复验。

- [x] 安装/自更新兼容 FFmpegFreeUI.x64.exe；文件选择器、提示/说明和定向安装回滚通过。
- [x] 原生 FFmpeg 工具命令转发与停用/冷启动插件路径清理；真实滤镜查询、PSNR/SSIM和标准流/退出码验证通过。
- [ ] 质量评测第三方原反馈仍缺完整报错/复现；PR14模型补全已合入并通过真实宿主6.2.43独立验证（24项/AUTO），待后续部署及原反馈者实际验收，不再将代码层面的模型发现列为未实施。

- [x] 正式发行1.3.13并剥离四宫格专属代码；全部必要门禁、十项远端下载hash、单GitHub源码与本机完整升级验收通过。

- [x] PR #10/#11 审核及定向隔离验证完成，见 docs/pr10-pr11-review.md；此前图内缩放已生效，PR11补脚本分发及统计。已按用户授权完整合并，两份进度记录冲突均保留双方历史解决。
- [ ] 6GB/1080p/4x Engine保存校验OOM仍未解决；原9→3.9反馈缺同条件旧版A/B。用户停止测速的指令保持，本轮发行不追加长测速，后续大尺寸/长测速待明确指示。
- [x] 实时预览LakeUI兼容已合并PR11；组合版实际回调在5.110/5.112通过，未修复对照复现反馈异常。完整宿主绘制仍待实际使用验收；1.3.13已剥离四宫格专属代码。

- [x] 本轮实施与定向回归：补全许可/源码、FFF DLL 构建获取及独立分发、移除 SharpCompress、统一 7za；真实 API 11、ZIP/安装载荷、aria2 下载回归通过。
- [x] 本轮收尾：最终打包检查通过，649aeb9 提交推送，PR #10 已创建；issue #6 已附实下载源码/许可及回归证据后关闭。后续由维护者审查合并；本轮不发布或部署。

- [ ] 倍率术语复核：区分学习网络倍率与已编译图输出倍率；AVV3 NCNN2/3x实际为4x网络+图内缩小，之前“原生2/3x”表述不准确。现有图输出尺寸/缓存行为保持，尚未改产品元数据或界面。

- [x] 用户本轮 AVV3 TensorRT 倍率选择、GPU 图内输出与新版 LakeUI 预览入口兼容修复、FPS 初始帧偏移：实现、回归和本机部署完成。
- [ ] 本轮实际宿主可视预览复验；若继续追查相对1.3.0的差异或优化SVT吞吐，需同环境历史基线/单独资源配置对照，不擅自降低画质或改用户预设。

- [ ] 倍率术语复核：区分学习网络倍率与已编译图输出倍率；AVV3 NCNN2/3x实际为4x网络+图内缩小，之前“原生2/3x”表述不准确。现有图输出尺寸/缓存行为保持；2026-10-06已明确本轮TRT文案，其他后端术语仍待复核。

- [x] 用户确认RTX超分；已修复解码能力判断、硬解初始化/首帧失败回退、平面YUV转换及双显卡能力误判。RTX五输入及完整CLI FMP4通过；用户原片仍未取得，不扩大为所有老编码变体验收。

- [x] 全后端模型目标尺寸修复：TRT图内输出/缓存、CUDA/BasicVSR++原设备Lanczos4、CPU封装结果缩放、视频/图片/两种补帧顺序/跨后端/分块同步完成并定向验证。未做全模型逐项或旧新整链性能比较。
- [x] 正式分发1.3.11：本体双源/RTX独立包、远端hash、更新回退、本机正式升级完成。
- [x] 暂停已由用户发布1.3.12授权解除：黑边/老视频上传及SHA识别整合1.3.12，双源回读与本机更新通过；1.3.11修订不再另行覆盖或挪动标签。
- [x] RTX黑边构造复现与本地修复：可见矩形/偏移/软解完整crop五样本通过；原用户片未知，继续保留实际反馈核对。
- [ ] 老视频入口后续工作：四宫格补.rm/.rmvb、RVE元数据改可靠FFmpeg探测；不属于已确认RTX MPEG-4 Visual解码修复，尚未实施。

- [x] PR9+aria2组合已本机部署，用户反馈功能合理并授权合并/发布；不把该反馈扩大为全部GPU或历史专项验收。

- [ ] 本机重启3FUI测试能力修正弹窗/导入按钮宽度和模型菜单重复打开/切换分组后的悬停介绍、模型选择恢复原生倍率及导入重新检测；本轮已部署且哈希核验通过，未自动启动宿主。
- [ ] 维护清理：本机旧版三份载荷缓存约 59 MB；项目三份完整解压验证输出约 18 GB。后者曾两次被自动审批以 blocked by policy 拒绝，未绕过。确认归属与路径后再单独处理，勿清系统共享缓存。
- [ ] 历史发布验证补充：1.3.7 的 GitHub 大资产此前 CDN 下载超时，仅 API digest/大小核对；ModelScope 实际下载哈希通过。网络恢复后可补 GitHub 大资产实际下载校验。
- [ ] 长期可选工作：发行自动化与上游选择性同步清单；模型镜像逐文件来源/授权审计。项目自身 MIT 已落实，不沿用旧的“项目许可证未定”说法。
- [ ] 遗留专项验收记录：高 DPI/模型菜单/预览压力/四宫格完整交互、真实 TensorRT 缓存及组合视频专项在旧记录中未全部补最终验收；后续相关修改时定向复验。本次用户反馈仅关闭本轮下载交互验收，不代表全部历史专项完成。

旧预览目录、已发布 1.1.0、已合并 PR 和已被新后端取代的验证任务已退出当前 TODO，原始上下文保留在归档；不得按旧记录恢复到预览主线或旧后端。

## Recently Completed

- 2026-11-14 13:41：后端补丁链修复通过本机3FUI候选更新事务部署，已安装CLI为1.3.17、后端2026.11.09.2，157个模型及用户模型清单保留；未自动启动宿主。

- 2026-11-09 20:57：1.3.17正式发布，TensorRT FP16黑帧修复进入前端与独立后端2026.11.09.2；GitHub/ModelScope双源实际下载、Latest状态、标签提交关系和最新后端增量应用均通过。

- 2026-10-06 20:36：1.3.13正式发行、四宫格清理、单GitHub源码附件、运行镜像及本机完整升级全部完成，详见最新会话。

- 2026-10-05 17:55：第三方许可/固定对应源码与原创 MIT 范围、独立 FFF DLL、统一 7za、安全归档预检、独立源码 ZIP、安装器及 ZIP 一致性已完成。40 归档/110 打包/8 下载/6 后端事务/5 发行门禁与安装/自更新回滚通过。

- 2026-09-30：正式发布 1.3.7，教程图片滚动缓存优化；GitHub/ModelScope 发布记录已提交并推送。
- 2026-10-01：便携教程缓存、原生解压、取消和日志、WiX 安装残留收敛、解压百分比显示、持续补位与手动重试入队完成；本机已更新，用户反馈无明显问题。
- 2026-10-01：当前操作记录压缩、完整原文归档、导航更新；归档入Git后的字节/SHA256再次核对一致。
- 2026-10-01：正式发布1.3.8及1.3.9，均完成双源回读、故障回退和本机正式自更新；1.3.9包含模型能力/倍率/介绍与导入界面专项。

## Decisions

- 2026-12-13：后端增量补丁链默认保留 10 段，而不是 5 段。频繁发布后端修复时，多设备仍可从最多 10 个连续旧版本增量升级；超出窗口再使用完整包。

- 2026-11-14：高位深主帧保持RGB48/uint16，自动FP32、显式FP16；最终默认AV1 p6/CRF12/Main/yuv420p10le（仅缺视频编码器兜底）。沿PR17尊重独立后端脚本，`.videoenhancer-rgb48-owner=external`时保留，`cli`时由CLI按哈希维护。NCNN超分继续走浮点Mat高位深路径；NCNN RIFE保留为明确标注的8bit兼容模式：插帧计算量化为RGB24，结果扩展回RGB48，真实10bit补帧要求CUDA/PyTorch或TensorRT。RTX/HDR/固定精度模型等限制不扩大承诺。
- 2026-11-09：内嵌16bit核心继续作为前端/后端协议同步保障，同时必须发布独立后端版本，避免CLI显示仍为旧后端。所有权标记保留在完整包，通过-PatchExcludePaths从增量补丁排除，使标准旧后端和已写cli标记的受管后端都能升级。

- 2026-10-06用户覆盖此前双源源码镜像约定：完整对应源码统一合并为一个独立 VideoEnhancer-<version>-source.zip，仅上传GitHub Release；ModelScope只上传运行文件、清单和说明，来源说明指向GitHub同版源码附件。旧发行资产不删除。

- 后续正式发行保留独立 VideoEnhancer-<version>-source.zip，供受GPL/LGPL/MS-RL约束的随包组件对应源码与构建材料获取；ZIP本身不是许可强制格式，若改用其他等效完整源码渠道，必须同步所有来源说明和发布检查。普通用户无需下载，运行EXE/ZIP/安装器不含第三方源码归档。本轮不补发旧发行、不上传附件，不改正式版本。

- 2026-10-05 17:55：用户已确认 LakeUI 赞助授权；按用户要求源码与二进制分包，保留必要 Python 运行资源和许可声明，不把第三方源码归档放入运行 EXE/安装器。C#/VB 原创为 MIT，RVE Python 内容为 AGPL-3.0-only。
- 2026-10-05 17:55：实际 FFF 8.20 DLL 为 API 12，纠正启动阶段按源码推定 API 11，锁定 8.19/c43614ca（真实 API 11）；独立 LGPL DLL 允许替换。7za Extra 不支持 RAR，支持列表与资源后缀同步。
- 2026-10-05 17:55：WiX 6.0.2 保持，补 MS-RL、OSMFEULA、源提交与完整源码。不假定营收或维护费授权状态，发布者按实际营收核对。用户授权 PR/issue，不扩大为新发行或部署。

- 2026-10-04 21:30：用户“部署到3fui我测试”明确授权本机覆盖部署，取代21:21未部署状态；不扩大为远端发布。先备份、检查进程退出，再部署并hash核对，保留配置/模型/独立下载组件。

- 2026-10-04 21:21：用户授权执行全部模型后端与RTX修复，并明确尽可能保持GPU处理。GPU Lanczos通过张量运算实现，不将CUDA一概改成双三次；TRT低倍率沿用旧转换图内双三次。保留真实权重倍率、Flash真实2/4x及分段独立倍率语义。NCNN/ONNX封装、Flash分块合并现有CPU边界如实保留。

- 2026-10-04 11:35：用户“功能合理，选择性安全合并并发布1.3.10”授权正式合并/推送/发行，取代此前仅本机试用限制。PR8保留aria2部分、排除倍率预设和控制台安装逻辑；PR9已合并。运行要求LakeUI5.110+（5.x），旧aria2自动更新时保持，需要安装器/手动包升级独立组件。

- 2026-10-04 10:46：用户授权仅选择性移植PR8的aria2升级并部署PR9组合，不整包合并PR8、不正式合并PR9，版本保持1.3.9、不发布远端。

- 2026-10-01 17:56：用户确认1.3.9刚发布，同版本替换影响小；旧1.3.9用户可等待下一版本正常更新，无需当前手动替换，不增加同版本自动更新机制。

- 当前根目录 main 是唯一开发主线；origin 为独立维护仓库，upstream 仅供选择性移植。不沿用旧 fork/origin 名称或 preview 工作目录。
- 保留 LakeUI 界面和当前 WiX 安装器；用户明确拒绝已有便携自解包交互窗口。
- 后端体积敏感，先单独安装；模型数量敏感，使用三并发滑动窗口。单项取消与停止全部分开，失败/取消不自动重试，手动重试可加入运行队列。
- 错误完整信息写插件日志；不改五秒错误提示，不展示解压文件名。减法针对运行期查询/轮询/输出开销，不宣称安装包更小。
- 保留后端增量路由、完整修复确认和事务回滚；半成品不标为安装成功，取消保留可重试缓存/断点。
- 项目 MIT 与第三方各自许可证并存；Aria2 Next Release 源码资产供许可证履行，普通用户不用另外安装该源码包。
- 跨后端/模型能力、转场阈值和分块语义以当前源码为准；历史被推翻的决定仅查归档，不从旧快照恢复默认值。

## Risks And Blockers

- 2026-10-05 17:55：私有 ModelScope 使用生产客户端与本机模拟服务/虚构令牌验证认证、401、拒绝重定向、原子临时文件；真实公共 HTTPS 已通过。未登录实际私有数据集，未完成本设备宿主/GPU预览。WiX 官方工具营收维护费条件已列入声明和发布门禁，用户尚未说明授权状态。
- 2026-10-05 17:55：旧安装需要完整 ZIP/安装器补齐独立 FFF DLL；单 EXE 更新仅保留既有独立组件。源码内嵌及体积的旧记录不再适用新布局；固定 SHA256 的 FFF 许可原文以 .gitattributes 保留字节。

- 1.3.8双源发布、实际下载和故障回退已验证；原始IO/end失败根因仍未确证，后续复发读取插件日志。
- 用户最初的 99% 五分钟后 IO/end 类失败未复现；原实现同包最终成功，不能把根因写成已确证。再次发生时读取插件日志。
- 原生工具/源码内嵌增加运行 EXE 约 2 MB；优化结果是解压耗时与运行开销降低，不是文件体积下降。
- 历史“无 NVIDIA/缺宿主程序集/只隐藏控制面板”等过时阻塞已移出当前状态；当前设备曾完成真实 GPU 验证，本轮也已有可用构建引用。换设备后仍须重查。
- 旧清理拒绝和 GitHub CDN 验证限制见 Active TODO；不将历史注册残留推测当实测事实。

## Environment Notes

- 2026-12-26 19:18 本机 C:/Program portable/3FUI/3FUI/Plugin 当前为 1.4.3 菜单修正版。与上一测试版同号，按文件摘要区分。

- 2026-12-26 18:46 本机 3FUI 6.6.16 插件目录 C:/Program portable/3FUI/3FUI/Plugin 已安装界面修正版，和 RC1 均显示 1.4.3，以 DLL 和 EXE 的摘要区分。

- 2026-12-26 18:09 本机测试根目录为 C:/Program portable/3FUI/3FUI。插件已更新至 1.4.3 RC1，保留既有 TensorRT 选项与总开关。回退时以 tmp/local-1.4.3-rc1-20261226-180709/before.json 和同目录 ZIP 为准，队列副本升级前为 1.4.1。

- 2026-11-14 14:53当前本机3FUI测试安装：`C:/Program portable/3FUI/3FUI/Plugin`，已回退滚动实验至本轮开始前基线；插件`1.3.17`、后端`2026.11.09.2/current`。EXE SHA256=`a644d021ef318d87f628b3520eae49f34f47da80a45920217b7f435b6dcc8335`，插件DLL SHA256=`ab737c9c22bce2adb8100c1cfe6474e66b98fea7dddc772129a0625f09df3496`；`models`157文件/10,796,183,134字节。备份和部署证据位于`Artifacts/local-test-20261114/backup-scroll-rollback-20261114-145315`。本条优先于旧安装记录；宿主未自动启动。

- 2026-11-14 14:44当前本机3FUI测试安装：`C:/Program portable/3FUI/3FUI/Plugin`，插件`1.3.17`、后端`2026.11.09.2/current`。EXE SHA256=`365053c39fe133d4289c28265ca88e182ed903a3c7675fa0653d90f3bcbdc215`，插件DLL SHA256=`84301311bddf24de747f4416d478abe3d16a1ff620cbb8e8aba83b2b3d792225`；`models`157文件/10,796,183,134字节。备份和部署证据位于`Artifacts/local-test-20261114/backup-scroll-flicker-v3-final-20261114-144422`。本条优先于旧安装记录；宿主未自动启动。

- 2026-11-14 14:35当前本机3FUI测试安装：`C:/Program portable/3FUI/3FUI/Plugin`，插件`1.3.17`、后端`2026.11.09.2/current`。EXE SHA256=`84b4247cdb40d31afac6ac79e7d06ab3af410dfe6e71f746c58936983b444773`，插件DLL SHA256=`a75f2581b82c191374bba4af66388ee7f21a9ebe2a7b77e05c32b6dc9c53c50d`；`models`157文件/10,796,183,134字节。备份和部署证据位于`Artifacts/local-test-20261114/backup-scroll-flicker-v2-20261114-143536`。本条优先于旧安装记录；宿主未自动启动。

- 2026-11-14 14:26当前本机3FUI测试安装：`C:/Program portable/3FUI/3FUI/Plugin`，插件`1.3.17`、后端`2026.11.09.2/current`。EXE SHA256=`9b1156c2ae2baf8a4feda9dca8a2105c58654a722b68d9260fd7b0da0aa66459`，插件DLL SHA256=`33a2526ccfb212c926c5c2887be837667ce5b5f7c73888300804461bf6bdd7ff`；`models`157文件/10,796,183,134字节。备份和部署证据位于`Artifacts/local-test-20261114/backup-scroll-flicker-20261114-142600`。本条优先于旧安装记录；宿主未自动启动。

- 2026-11-14 13:41当前本机3FUI测试安装：`C:/Program portable/3FUI/3FUI/Plugin`，插件`1.3.17`、后端`2026.11.09.2/current`。EXE SHA256=`b095dc9b7f9f430fbf2b7c720cb60503f9b38b75f64b6eb729db2c57a207db31`，插件DLL SHA256=`4aad6b84bf84fc46ef816bf8918369e5d2ff104b176fb46e57b929accecbfb6f`；`models`157文件/10,796,183,134字节。备份`Artifacts/local-test-20261114/backup-20261114-133725`，部署证据为该目录下`local-deployment.json`。本条优先于旧1.3.15安装记录；宿主未自动启动。

- 2026-11-09本机GPU恢复可用：RTX3060Laptop/6GiB/621.14；Python3.12.9、PyTorch/TorchTRT2.9.0+cu130、TensorRT10.12.0.36。所有执行在项目隔离目录，读原安装运行库/复制小模型；不改依赖/正式安装。初期CUDA不可用及TorchTRT加载停滞不再作为当前GPU不可测结论，后续真实构建运行已通过；NCNN独立探针原生清理退出1仍记录，正式图片入口退出0。

- 2026-11-02 20:43当前本机正式安装：C:/Program portable/3FUI/3FUI，宿主6.2.43、插件1.3.15。CLI SHA256=ab22799b2ef371203082934b765c3cedec91abcf40d1315531f5d23541a2bd28；DLL SHA256=efa52f0ccd84ceaf21b6a25b5667e42b177778c085fcb4c5a56adbc4cf16e25e。备份C:\Codex Program\3fui plugin\Artifacts\release-1.3.15\local-install\backup-20261102-203059，45文件与正式ZIP一致、5项保护和157模型保持。当前ModelScope CLI经用户重新login后以AerithDream身份上传成功；旧git凭据不适用于新OpenAPI，未在文件/日志存储令牌。GitHub源码附件单连接和旧缓存下载较慢，使用系统证书校验及新的HTTP范围请求分段实下载完成，不关闭TLS校验；临时回退测试服务已停止。

- 2026-11-02 20:04当前本机安装：C:/Program portable/3FUI/3FUI，宿主6.2.43、PR13/14/15合并产品2edcfb1本地测试版1.3.14。EXE SHA256=e1f16c16bcd09ac8f670ff30da662679ca3c3606a3bc07c20cf0ba52b8e3c423，插件DLL SHA256=74db883c6080382e07aa0f0f360ce2656d53e46cca41368c7420f269cda44f1f。备份C:/Codex Program/3fui plugin/Artifacts/pr13-pr15-merged/local-install/backup-20261102-200411，含45载荷目标原文件和15个CLI管理/兼容脚本；本条优先于旧正式1.3.14安装hash记录。

- 2026-11-02 19:33现场复查：pwsh7、.NET SDK10.0.403、系统Python3.14.6；当前本机宿主程序集6.2.43，优先于旧6.2.38环境描述。只从本机EXE提取托管程序集到Artifacts/pr-review-20261102/host独立加载，不操作用户宿主实例。GPU小图探针使用已安装便携Python及torch2.9.0+cu130、onnx1.22.0、TensorRT10.12.0.36和RTX3060 Laptop；PYTHONDONTWRITEBYTECODE=1，输出都在项目内，无依赖/正式安装修改。

- 2026-10-20 16:16当前安装：C:/Program portable/3FUI/3FUI，宿主6.2.38，正式插件1.3.14。CLI SHA256=5f236644884228834d51f8f0716db0e055e55b60cbf42e31f26fd7052ea38133，插件DLL SHA256=e369f39f5e36892ccc515a18b1308ee4f6a3967db324948419bb93bac3db6916；备份及45文件部署证据见Artifacts/release-1.3.14/local-install，本条优先于旧版本安装记录。

- 2026-10-20 16:16：本机代理127.0.0.1:7897使GitHub资产TLS报10053，远端验收使用requests.trust_env=False及aria2无代理分段实下载通过，不改系统代理；.NET空代理单流下载仍受限，回退分支用隔离端点验证。aria2构建上游连接不稳定，复用锁定SHA的项目缓存经本地HTTP供MSBuild读取，固定hash仍强制验证，服务已关闭。

- 2026-10-20 15:29当前本机3FUI6.2.38路径C:/Program portable/3FUI/3FUI；已安装合并e6524b2对应1.3.13本地测试版，CLI SHA256=0d0678700e742c9cbc4a95670798dbab303dbb89e33953b48e015161d25ac985，插件DLL SHA256=9ca2c588ab46b5d77e083d8f60f606a3a106dba3349b66aeaef96b5bab449bf4。备份 `C:\Codex Program\3fui plugin\Artifacts\local-test-20261020\backup-20261020-152721`；配置/独立组件5项与模型157文件保持，FFF API11验证；本条优先于旧正式发行hash。

- 2026-10-06 20:36当前maxzr设备/工作区C:/Codex Program/3fui plugin；正式安装C:/Program portable/3FUI/3FUI已为1.3.13，完整载荷补齐FFF独立DLL且保护项hash保持。备份C:\Codex Program\3fui plugin\Artifacts\.refactor-tmp\backup-before-release-1.3.13-20261006-203252；所有发布检查临时目录设在项目Artifacts/release-1.3.13/temp。本条优先于以下历史设备/安装记录。

- 2026-10-05 17:55：当前 Steve/Windows11、SDK10.0.401/runtime10.0.12；官方便携 Python3.12.10 在忽略目录 Artifacts/python-tests。生成 .NET 许可在 cli/obj，清除本轮误写源码目录的三个生成文件。没有沿用旧机器宿主/GPU路径。

- 2026-10-05 15:08当前设备为 Steve/Windows 11，工作区 E:/DesktopPlus/Works/Code/VideoEnhancer，.NET SDK 10.0.401、pwsh 7、Node、GitHub CLI 可用，Python 启动器未找到安装解释器。不得沿用原 maxzr 设备的安装/GPU路径。GitHub 凭据有效（sandbox 内误报，授权网络下复核成功）。

- 2026-10-04 21:30当前安装为1.3.10模型/RTX修复本地试用：CLI 25d20aba6475092b57fa267fbeab7aac873429f5f8ba63d54a390aecdb76b296，插件DLL 7398496759b5d9fa7eadff2b4fa4f5edec63281cce706c6f6a8afffc63eb5392，RTX b64761cd06f58517755964f5b6f797152c4abab14b31329057558028e0bcb844。备份 C:\Codex Program\3fui plugin\Artifacts\.refactor-tmp\backup-before-model-rtx-fix-20261004-212715；证据Artifacts/model-fix-build/local-deployment.json。下方正式版本hash为部署前历史。

- 2026-10-04 21:21本轮继续同设备：.NET10.0.400、MSVC14.51、Visual Studio18生成器；RTX3060 Laptop实机。隔离运行目录Artifacts/model-audit/runtime的backend是实际副本，python解释器及models部分为已核查链接；只更改项目内backend/测试文件，不覆盖真实安装。独立RTX源码位于Artifacts/rtx-backend-fix，基准c83df0f；FFmpeg/RTXSDK/CMake依赖使用本机已有只读位置，下次换设备重查，不作为便携配置。

- 2026-10-04 11:35当前本机正式1.3.10（3FUI6.2.35/LakeUI5.110），EXE hash `ac50014afde5b3e8f0181350f3c4f7ff079d72de15ec40de20d050b539516ac1`，DLL `c7f2fa9988d4941feb29a2b86e3977250c8f50e5032196c421261f96b953e1bd`，aria2-next2.8.3。备份`C:/Codex Program/3fui plugin/Artifacts/.refactor-tmp/backup-before-release-1.3.10-20261004-112800`；证据Artifacts/.refactor-tmp/release-1.3.10/local-deployment.json。以下旧试用/发行环境条目仅为历史参考。

- 2026-10-04 10:46：当前实际宿主6.2.35/LakeUI5.110，本机部署为PR9+aria2-next2.8.3试用1.3.9；下述旧HostBin/发行hash仅为历史。PR9构建无需HostBin。备份`C:/Codex Program/3fui plugin/Artifacts/.refactor-tmp/backup-before-pr9-aria2-20261004-104341`，证据`Artifacts/pr9-review/Artifacts/local-deployment.json`。
- 当前试用EXE SHA256 `2534d4fbb916374b68b262a87124af4c2a987a4264441e5cfdd7b21bb089108c`，DLL `139e74127b08518f3078eacb9c507098b7c9c121dd017e5be8074befb0c83bcb`，aria2 `08afaf2a44811d38e7ce538da719ab06d6925bcaad1231ee7b92c497f58e5aac`。

以下仅为本机已验证路径，不能当作跨设备配置。

- 工作区：`C:/Codex Program/3fui plugin`；Windows / PowerShell，.NET 10，文件读写 UTF-8。
- 本轮构建 HostBin：`C:/Users/maxzr/AppData/Local/Temp/3fui-core-compat-host`，LakeUI 5.9。实际宿主发布根不含可用 FFmpegFreeUI.dll，构建需显式 HostBin。
- 安装位置：`C:/Program portable/3FUI/3FUI`，插件位于其 `Plugin` 下。覆盖前检查 FFmpegFreeUI/videoenhancer 均退出，备份再复制并校验哈希。
- 最新发行部署备份：`C:/Codex Program/3fui plugin/Artifacts/.refactor-tmp/backup-3fui-before-1.3.9-8x-20261001-175231`，含替换前EXE/DLL与插件配置；证据Artifacts/.refactor-tmp/release-1.3.9-8x/local-deployment.json。
- 当前安装正式1.3.9（8x修订）：EXE SHA256 `98519EDFD9F25D25CFE151F38BC6AAD62763905025C0D9E5BDB3AD08CAED84DB`，DLL `1040B389AF9877EF3C6AF3E152B215F436B809B4E6A5DC5363147969685E2998`；升级前文件完整备份。CLI实际位于Plugin/videoenhancer/videoenhancer.exe。
- 构建获取固定版 Aria2 Next 与 7-Zip，校验哈希并打包许可/源码；上游曾返回 502，重试成功。构建脚本用 pwsh，不增加用户运行依赖。
- 历史 GPU 矩阵存在真实 RTX 3060 测试证据；换机器或验证 GPU 专项时重查硬件、驱动与运行库。认证状态也需现查，Token 不进仓库。

## Verification And Commands

- 2026-12-13 14:23：ModelScope `Backend/patches` 共保留 11 个历史补丁；线上 channel 已回填最近 10 段并远端回读为 5,514 字节/SHA256 `6601ecfd69bf68d6c5bffbe72e3aa162f47103bc5a0e7ffe06245701bbfccf80`。10 个补丁全部实际下载并核对大小与 SHA256。用真实哨兵文件逐版本检查 `--backend-status`：`2026.08.25.1` 为 10 段/4,445,768 字节，`2026.08.26.1` 为 9 段/4,434,265，`2026.09.12.1` 为 8 段/4,423,426，`2026.09.19.1` 为 7 段/4,415,134，`2026.09.30.1` 为 6 段/4,401,316，`2026.11.09.1` 为 5 段/4,307,313，`2026.11.09.2` 为 4 段/4,279,957，`2026.11.14.1` 为 3 段/4,255,553，`2026.12.04.1` 为 2 段/4,213,899，`2026.12.11.1` 为 1 段/2,541。`2026.08.26.1` 的 `backend/rve-image-backend.py` 旧哈希 `d4f927…6578` 已由上一补丁 manifest 的 oldSha256 独立确认，状态烟测用 marker 验证其补丁路线。

- 2026-12-13 13:59：`release/test-backend-channel-history.ps1` 使用 `Artifacts/videoenhancer.exe` 实跑，输出 `BACKEND_CHANNEL_HISTORY_TESTS_PASS|10`，确认默认保留 10 段、10 段前版本走 patch、11 段前版本走 full；`release/test-backend-updater.ps1` 全量 10/10 通过，原增量、冲突、回滚、恢复、完整包、前向兼容和回溯路径无回归。两个脚本经 PowerShell AST 解析无语法错误。

- 2026-12-11 12:51 安装后及推理后复核 34 项补丁操作、433 项清单、EXE、插件 DLL 和配置哈希。CLI 候选通道状态 current，无 pending.json。

- 2026-12-11 12:16 `tmp/backend-y-20261211` 中 Release 单文件发布、45 项单测、14 项 RTX 实机回归、双 GPU 各 21 模型、NCNN 图片/视频/RIFE 组合与 CUDA HLG 短片通过。旧版和候选均观察到 NCNN 组合任务收尾访问冲突，CLI 已校验完整输出。独立包解压审计通过，34 个补丁操作和 433 条清单核对通过。

- 2026-12-11 11:03：右键页“工作台模型”标题改为 9.6 pt YaHei / `UiTextSecondary`，内容改为 9.0 pt，`--appearance` 新增标题字号必须大于内容的断言；`--appearance`、`--dpi`、`--scroll` 全部通过，插件和探针构建 0 警告 0 错误。最终 DLL 安装后 SHA256 `A2008051C2075C19D6D87A3C61F8F5FE72B68168FC41044FA40505A5C24313F2`，宿主进程 `29408` 响应正常。

- 2026-12-11 10:56：`--appearance` 验证右键页已无 `_cmbShellBackend` / `_cmbShellModel`，工作台 CUDA 模型与 TensorRT 模型可先后加入同一 `ShellModels`，第三次重复加入不增长，页面摘要和单行页首说明通过；`--dpi`、`--scroll` 通过，页首说明在 96/120/144/192 DPI 均保持单行。`--shell` 继续通过隔离注册表测试：CUDA/TensorRT/ONNX 三项 command 各自保留正确后端，正式菜单键和测试父键均被清理。插件与探针构建 0 警告 0 错误。最终 DLL `B1E6BCD16154281F034CBC88B620838B1DBA75D72BE703C1FB1310EC19619936` 安装后哈希一致，宿主进程 `17744` 响应正常。

- 2026-12-11 10:49：新增 `ModelMetadataUi --shell` 隔离注册表探针。测试使用 `Software\VideoEnhancerTests\ShellMenu_<随机GUID>` 临时键，构造 CUDA、TensorRT、ONNX 三个 `ShellUpscaleModel` 并调用真实 `ShellUpscaleMenu.Apply`；回读确认主菜单和三个子项存在，逐项 command 的 `-backend` 与 `-modelpath` 正确，随后 `Remove` 清理叶子键与测试父键。正式 `Software\Classes\SystemFileAssociations\image\shell\VideoEnhancer.Upscale` 在测试前后都不存在，未被测试污染。插件与探针构建 0 警告 0 错误，`--shell`、`--appearance`、`--dpi`、`--scroll` 全部通过。最终 DLL 安装后 SHA256 `2D7C88897B8EB4080C3DE316A54A853224436FD588541FFF2454A1A8DA960340`，宿主进程 `22464` 响应正常。

- 2026-12-11 10:31：安装版 CLI `--json --list-model-catalog -backend <backend>` 实测 NCNN 21、CUDA 47、TensorRT 69、ONNX 28、FlashVSR 1、BasicVSR++ 1，日志在 `tmp/shell-model-audit-20261211/`。插件与探针构建 0 警告 0 错误；`--appearance` 新增“右键超分默认跟随工作台后端、PTH/ONNX 来源前缀、应用关系提示”检查并通过，`--dpi`、`--scroll` 也通过。候选 DLL 389632 字节、SHA256 `3C698C6EF9C2EE53045A5D6880DB54011EA2AEBC75C4C78F411915154EE6AE0E`，因宿主进程 `11640` 仍在运行而未安装。

- 2026-12-11 10:04：`dotnet build cli\VideoEnhancer.csproj -c Release`、`dotnet build VideoEnhancerPlugin\VideoEnhancerPlugin.vbproj -c Release -p:DesignTimeBuild=true`、`dotnet build cli\tests\ModelMetadataUi\ModelMetadataUi.csproj -c Release` 均 0 警告 0 错误。UI 探针用 apphost 直接启动，避免 `dotnet ModelMetadataUi.dll` 让 `Environment.ProcessPath` 指向 dotnet 宿主；`--appearance`、`--scroll`、`--dpi`、`--image`、`--converter`、`--tooltips` 和默认回归全部通过，日志在 `tmp/engine-cache-checks-20261211/`。`dotnet publish cli\VideoEnhancer.csproj -c Release -o tmp\engine-cache-publish-20261211` 生成单文件 EXE；该文件在临时布局中连接真实 `InterpolateRIFE.py` 副本，执行 `--list-models -backend ncnn --json` 后确认三分区、README、两处 RIFE 重定向均生效且未创建旧目录。`py_compile` 等价语法检查覆盖补丁后的 `InterpolateRIFE.py` 和 `prepare_rife_tensorrt.py`。`git diff --check` 仅有仓库既有 LF/CRLF 提示。

- 2026-11-09 21:19：复现确认v1.3.17重建前 `--list-download-models --json` 返回两条Backend完整包；`dotnet build cli/VideoEnhancer.csproj -c Release --no-restore`与`dotnet build VideoEnhancerPlugin/VideoEnhancerPlugin.vbproj -c Release --no-restore`均0警告0错误；目标下载目录契约1项通过。重建后同一真实ModelScope远端列表的Backend普通文件行数为0，页面源码确认只新增一条合成后端更新项。完整`test_user_model_import.py`另有既有LakeUI 5.110旧断言失败，与本修复无关。

- 2026-11-09 20:57：GitHub v1.3.17 API为Latest、非草稿/非预发行，5资产大小/digest与冻结记录一致；运行EXE、安装器、手动ZIP、源码ZIP与stable.json均经完整下载校验。GitHub浏览器下载跳转仍可能空闲，验收改用认证API资产端点的并行Range请求，未降低SHA核验。ModelScope本版4项运行文件、Models备用EXE和公开说明通过实下载；后端channel/tree与2026.11.09.2完整包及4段补丁链一致，最新补丁实际下载、从2026.11.09.1应用、目标哈希和Python健康检查通过。

- 2026-11-09 16:54：后端2026.11.09.1差异34项（11新增/23替换/0删除）；完整包3041286511字节/SHA256 4e287f23213665480deba33b6c3d3be5834c97114841655844c0ac55377e8665，与目标目录逐项一致。增量包94003字节/SHA256 ca02985f3a4672a7d81106a0925a538a277f2f0cb762da38949cc79081174462；标准旧后端及已有cli标记均实际应用并识别current。ModelScope完整包/补丁线通道大小/SHA、最新补丁实下载，GitHub五资产实下载、正文和Latest状态通过。证据见Artifacts/rve-high-bit-depth-fix-20261108/backend-release-20261109与Artifacts/release-1.3.16。

- 2026-11-09 13:24：完整dotnet publish成功；release/test-third-party-package.ps1为110/API11通过；后端395项manifest+335 AST和15核心/辅助资源匹配，前端EXE/DLL与ZIP、当前源码与Source.zip核对通过。GPU含PTH与ONNX→TRT FP32真实构建运行（参考最大差1码）、NCNN生命周期修正及正式入口、两个真实Compact/RIFE顺序；PR17所有权三场景、两图标精度参数、DPI通过。具体证据见Artifacts/rve-high-bit-depth-fix-20261108/package-checks.json、gpu/checks.json、gpu/ncnn-fixed.json、combined/checks.json与报告。

- 2026-11-08 14:19：RVE候选审查：git pull --ff-only/status；393项MANIFEST SHA256、334个Python AST语法、test_temporal_low_memory三例通过；真实FFmpeg RGB48/FFV1往返65536码值逐字节一致。定向CPU探针复现输出格式覆盖/数字编码器/中文图片/转场量纲；主线ONNX路径解析三例定向候选后1过2失败。test_high_bit_depth未完成原生依赖初始化，已停止本轮自有进程，不计通过。证据Artifacts/rve-high-bit-depth-review-20261108。

- 2026-10-06 20:36：1.3.13必要本地门禁、110包检查、10远端实下载与本机45文件hash通过；Artifacts/release-1.3.13/checks-summary.txt、frozen-package.log、remote-verification.json、local-deployment.json。首次build日志中的安装hash拒绝为旧目录误读，已修正并由installer.log/updater.log/burn-installer.log验证通过。

本轮最终验证：

- dotnet publish VideoEnhancer.slnx -c Release --no-restore：0 警告/0 错误；release/test-third-party-package.ps1 最新 110 项通过（实际 FFF API 11、安装与 ZIP 全部 core 文件哈希、许可和源码分离）。
- release/test-native-archives.ps1 40 项、test-download-integration.ps1 8 项、test-backend-updater.ps1 6 项、test-release-gates.ps1 5 项，以及 test-installer.ps1/test-updater.ps1 安装、更新和回滚通过。真实 ModelScope 公共 HTTPS 内容哈希一致。
- 已发布 1.3.12 的 aria2 对应源码 SHA256=420E31256B5E29DE6AB9B295423ED29431494527B4FDC9AFB3946DFF4A73EAF7，实检完整 third_party 与构建脚本；旧发布资产不修改。验收范围详见 docs/third-party-license-audit.md。


截至本轮已完成的证据（不是每次文档整理都重跑）：

- 原版/新版同 3.07 GB 包解压：245.66s / 65.41s；29,709 文件集合、大小、SHA256 全部相同；原生完整性检查通过。
- 下载取消集成 6/6、原 UI 取消探针 6/6、后端事务 6/6、单 EXE 离线工具释放与 ZIP 许可/源码检查通过。
- 最终下载队列测试 11/11、真实编译插件配假 CLI 界面 5 场景通过；取消→重试→重复点击仅重试一次。
- WiX 真实外层安装正常成功/无效目录失败/故障回滚、默认无临时日志、精确缓存/卸载/依赖状态清理门禁通过；内层目录/许可证/哈希/回滚门禁通过。
- 最终 solution build/publish 0 警告/0 错误，git diff --check 通过；本机部署哈希一致。用户本轮反馈“感觉没啥问题了”。

常用命令（在项目根执行，HostBin 按设备核实）：

```powershell
dotnet publish VideoEnhancer.slnx -c Release "-p:HostBin=<可用宿主程序集目录>"
dotnet run --project release/tests/DownloadQueue/DownloadQueue.vbproj -c Release
dotnet run --project release/tests/DownloadQueueUi/Probe.csproj -c Release -- (Get-Location).Path "<可用宿主程序集目录>"
pwsh -NoProfile -File release/test-installer-burn.ps1
git diff --check
```

文档整理仅验证归档字节/SHA256、UTF-8、链接和记录结构，不重跑程序测试。程序验收与发行详见 `release/发布流程.md`。

## Git Sync

- 2026-12-26 20:29 git push --atomic 已将 main 和 v1.4.3 推至 origin，标签对象 4b301c943c5712ddac44f24e4a95ba697225590f，指向 034adc335e883b4359688a9d3e4d27c559e09ecf。回读后仅将发布记录作为单独提交推送到 main，发行标签不移动。
- 2026-12-26 19:59 GitHub 443 仍无法连接，git pull --ff-only 未完成。main 与本地缓存 origin/main 均为 689e9c0135，未暂存、提交或推送。
- 2026-12-26 19:18 git pull --ff-only 连接 github.com:443 失败，main 与本地 origin/main 均为 689e9c0135。未暂存、提交或推送，换设备前建议提交。

- 2026-12-26 19:15 git pull --ff-only 无法连接 github.com:443。main 与缓存的 origin/main 均为 689e9c0135。当前未提交改动含此前工作，换设备前建议先提交。

- 2026-12-26 18:46 同机接续。git pull --ff-only 连接 github.com:443 失败。main 与本地 origin/main 均为 689e9c0135。既有未提交改动保留，未暂存或推送。

- 2026-12-26 18:41 git pull --ff-only 连接 github.com:443 失败，使用本地 1.4.2 备份和 RC1 锁定包复核。main 与缓存的 origin/main 均为 689e9c0135。82 个已修改文件、15 个未跟踪文件，含此前工作。未暂存、提交、推送或发版。

- 2026-12-26 18:09 同一工作区 main 689e9c0135。git pull --ff-only 连接 github.com:443 失败，未更改本地分支。沿用锁定的候选文件，无需获取新代码。未暂存或提交，换机前建议先提交。

- 2026-12-26 17:48 Codex 同工具接续。main 和 origin/main 均为 689e9c0135。当前本地 1.4.3 RC1 由 259 个源文件的逐文件摘要和 6 份产物的 SHA-256 锁定，未暂存、提交、推送或打标签。换设备前建议先提交本轮改动。

- 2026-12-26 09:26 本次从干净 main 689e9c0135 开始，git pull --ff-only 已最新。审查中的改动留在工作区。

- 2026-12-26 01:24 main 和 `v1.4.2` 已原子推送到 origin，`git ls-remote` 确认标签对象 `7be81e6aa7c3465d1014241605bfc62bffa81023` 指向 `12dbc8a020f444e841550edb61218d5f9e290bb3`。发行后工作区干净，本轮仅追加 STATUS 和两份版本记录，单独提交并推送 main，保留发行标签。

- 2026-12-26 01:14 `git pull --ff-only` 已同步。基线 main 和 origin/main 为 `25780cef`，工作区为本次 #18、依赖更新和发行记录，准备提交并推送，未改 upstream。混合换行的 Entry.vb 保留原格式，使用 `git -c core.whitespace=cr-at-eol diff --check` 核对。

- 2026-12-25 23:46 本机安装测试前再次执行 `git pull --ff-only`，已为最新。`main` 和 `origin/main` 同为 `25780cefc9`。工作树仍为 #18 的 42 项未提交状态，本轮在仓库内仅更新 STATUS 和工作进度，备份及测试数据均在忽略的 tmp 下。

- 2026-12-25 23:09 已执行 `git pull --ff-only`，同步时 `main` 与 `origin/main` 同为 `25780cefc9`，开始时工作树干净。#18 改动尚未暂存，新增面板作业类未跟踪。本地测试产物位于忽略的 `tmp/`。

- 2026-12-13 14:23：线上 channel 回填不涉及源码提交；`release/prepare-backend-update.ps1`、`release/test-backend-channel-history.ps1`、`release/发布流程.md`、`docs/codex/STATUS.md` 和 `version/工作进度.md` 的改动仍未提交。`main` 与 `origin/main` 仍为 `ce8792d1`，工作树同时保留此前 RTX HDR 等未提交改动和未跟踪 `cli/FfmpegOptionSpec.cs`。

- 2026-12-13 13:59：`git pull --ff-only` 已是最新，`main` 与 `origin/main` 同为 `ce8792d1`。本轮只改 `release/prepare-backend-update.ps1`、`release/test-backend-channel-history.ps1`、`release/发布流程.md` 及状态记录，工作树中另有既有未提交代码与 `cli/FfmpegOptionSpec.cs` 未跟踪文件；本轮未提交、未推送。建议先审阅并分批提交。

- 2026-12-11 12:51 git pull --ff-only 已是最新。main 与 origin/main 同为 66cd9216，45 个修改、4 个未跟踪，无暂存。建议切换环境前提交。

- 2026-12-11 12:16 `git pull` 已是最新，main 与 origin/main 同为 66cd9216。原有未提交 UI、缓存、TensorRT 等改动继续保留。全工作区 45 项修改、4 项未跟踪，无暂存。跨工具或设备前建议分批提交。

- 2026-12-11 10:04：启动 `git pull --ff-only` 为 Already up to date，`HEAD` 与 `origin/main` 均为 `66cd9216eb93332550994b74caaac3a362a9b295`。本轮统一缓存源码、探针、UI、README 与记录均未提交、未推送；`tmp/` 保持忽略。工作树仍含此前多轮 UI/TensorRT 未提交改动、未跟踪 `$log` 与 `cli/tests/test_tensorrt_save.py`，整体非干净；切换工具或设备前建议先审阅并提交。

- 2026-12-10 23:35：`main` 仍与 `origin/main` 同基线，起始提交 `66cd9216eb93332550994b74caaac3a362a9b295`。本轮顶部信息图标布局、说明句号规则、探针、README 和记录均未提交、未推送；`tmp/` 保持忽略。工作树非干净，切换工具或设备前建议先保存提交。

- 2026-12-10 23:20：`main` 仍与 `origin/main` 同基线，起始提交 `66cd9216eb93332550994b74caaac3a362a9b295`。本轮纵列宽度、文字内距、分界线、首组标题顶部对齐、补帧开关、探针、README 和记录均未提交、未推送；`tmp/` 保持忽略。工作树非干净，切换工具或设备前建议先保存提交。

- 2026-12-10 23:06：`main` 仍与 `origin/main` 同基线，起始提交 `66cd9216eb93332550994b74caaac3a362a9b295`。本轮标题合并、蓝色导航标题、自适应密度、探针、README 和记录均未提交、未推送；`tmp/` 保持忽略。工作树非干净，切换工具或设备前建议先保存提交。

- 2026-12-10 22:29：`main` 仍与 `origin/main` 同基线，起始提交 `66cd9216eb93332550994b74caaac3a362a9b295`。本轮状态栏文案、探针和文档改动均未提交、未推送；`tmp/` 保持忽略。工作树非干净，切换工具或设备前建议先保存提交。

- 2026-12-10 22:24：`main` 仍与 `origin/main` 同基线，起始提交 `66cd9216eb93332550994b74caaac3a362a9b295`。本轮顶部主开关、三页工作台、路径状态、探针、README 和记录均未提交、未推送；`tmp/` 保持忽略。工作树非干净，切换工具或设备前建议先保存提交。

- 2026-12-10 21:54：`main` 仍与 `origin/main` 同基线，起始提交 `66cd9216eb93332550994b74caaac3a362a9b295`。本轮导航透明化、删除搜索框、恢复间隔线、标题高度和 HTML 实测探针均未提交、未推送；`tmp/` 保持忽略。工作树非干净，切换工具或设备前建议先保存提交。

- 2026-12-10 21:39：`main` 仍与 `origin/main` 同基线，起始提交 `66cd9216eb93332550994b74caaac3a362a9b295`。本轮新增 UI 标准、导航收紧、探针和文档改动均未提交、未推送；本机预览 DLL 与构建产物 SHA256 一致。`tmp/` 被忽略，工作树非干净，切换工具或设备前建议先保存提交。

- 2026-12-10 21:03：启动时 `main` 与 `origin/main` 同基线，起始提交 `66cd9216eb93332550994b74caaac3a362a9b295`；起始工作树保留上轮记录改动和未跟踪 `tmp/`，本轮未切换分支、未提交、未推送。当前提交范围包含 UI 源码、UI 探针、依赖基线及 README/发布说明更新；本机预览安装不改 Git 远端。收尾后工作树仍非干净，切换工具或设备前建议先提交。

- 2026-11-14 13:41：启动`git pull --ff-only`后main=origin/main=83c5f12，工作树干净；本机修复候选由本地提交6eeb632、bf142a5构成，部署时main较origin/main领先2个提交。本轮部署记录将再形成1个本地提交，仍不推送；公开v1.3.16/v1.3.17标签和资产保持冻结。

- 2026-11-09 21:19：启动main=origin/main=6631bfa且工作树干净；修复已提交d4f4593，当前仅记录提交待推送。本轮不改版本、标签或公开发行，修复保留下个版本统一发布。

- 2026-11-09 20:57：发布提交41f7a92已推送origin/main，本地注释标签v1.3.17解引用41f7a92，Main与本轮启动时HEAD一致；v1.3.16仍解引用c7f46be且公开标签/资产未移动。当前仅待提交STATUS、中文工作进度和版本迭代记录的正式发布收尾，随后普通推送并复核工作树干净和main=origin/main。

- 2026-11-09 16:54：启动main/origin/main=c7f46be、v1.3.16解引用c7f46be；公开Release和标签均未移动。收尾仅修改后端补丁工具、发布流程和后端版本说明，另更新STATUS/中文进度/版本迭代记录；已普通提交59b649a并推送，main=origin/main，工作树干净。本机正式安装、模型和配置未改。

- 2026-11-09 13:24：HEAD/main/origin/main仍3902108；只fetch PR17到origin/pr17=6b8d700并组合代码，未远端合并/评论。工作树源码、15核心、新测试和记录均未提交，无部署/发布；候选与探针在忽略Artifacts内。建议保存提交后再切换工具/设备。

- 2026-11-08 14:19：新Codex会话，启动main=0034eea且干净，git pull --ff-only快进到3902108（包含PR16中文ONNX路径补修），与origin/main一致。审查收尾仅新增docs/rve-high-bit-depth-review.md并更新STATUS/中文工作进度，工作树非干净；没有产品修改、提交/推送、发布或部署，建议继续/换工具前提交审查记录。

- 2026-11-02 20:43：发行源码21436b7、注释标签v1.3.15已atomic普通推送origin/main；GitHub正式Release已公开，ModelScope运行镜像同步。正式资产保持冻结，不移动标签或重打公开包；本条/中文进度/版本记录仅文档收尾，随后普通commit/push并核对本地远端SHA一致和干净工作树。

- 2026-11-02 20:04：同工具续接，git pull --ff-only已最新，main/origin/main=94091e1且启动干净；部署使用产品2edcfb1的已验证候选（94091e1之前仅操作文档变化）。本轮不改产品源码/版本，只补STATUS、中文进度和报告部署记录；随后普通commit/push并核对工作树干净、本地远端一致，无需额外源码提交。

- 2026-11-02 19:57：普通git push origin main成功a4f4bf0→1e9e2ed；GitHub连接器回读PR13/14/15均closed、merged=true，mergedAt=2026-11-02T11:57:13Z。HEAD/origin/main/ls-remote三者均1e9e2ed且主工作树干净；两个补修worktree亦干净。自产品2edcfb1之后仅三份操作文档变化，验证产物仍对应产品源码。此条远端确认另作收尾文档提交推送，最终核对本地/远端一致；无需用户重复提交已保存工作。

- 2026-11-02 19:55：上轮审查记录b625fd8已保存；补修7b0ea06/0422327及三个merge本地完成，产品合并HEAD=2edcfb129945b948ddfcd2d5962f4dd2c5533972。推送前fetch确认origin/main仍a4f4bf0、PR13/14/15头仍ea56d0b/22f0540/9cefb61，无新增上游差异。测试均通过，准备保存本条及报告后普通推送主线；无force或fork分支改写。

- 2026-11-02 19:33：启动git pull --ff-only已最新，main=origin/main=a4f4bf0且原工作树干净；fetch三个PR固定头并在Artifacts/pr13-review、pr14-review、pr15-review建立detached工作树。三组两两merge-tree无冲突，未实际合并。收尾只有docs/pr13-pr15-review.md及STATUS/中文进度记录未提交；PR工作树跟踪文件未改且已将临时日志移回主项目忽略目录，建议继续/切换工具前考虑Git提交。

- 2026-10-20 16:16：main和v1.3.14已atomic普通推送origin，发行标签固定6fe8545；五项正式资产已公开。仅文档收尾待普通提交推送；不移动标签、不重打已公开资产，完成后核对远端HEAD及工作树。

- 2026-10-20 15:29：main合并提交e6524b2已普通推送origin，包含PR12原头c68cb93和修正dbf7e24；GitHub PR12状态MERGED。无force/tag/Release。仅本次收尾记录待单独提交推送，最终核对远端HEAD及工作树；本机备份/安装产物留项目忽略目录。

- 2026-10-20 15:12：main已提交d7441ae、99ed3d9，origin/main仍472d62f，未推送；启动pull已最新。PR12 fetch到origin/pr-12-review=c68cb93，项目Artifacts/pr12-review detached工作树干净。本轮审核报告/STATUS/中文进度将单独提交，最终核对主工作树干净；不实际合并PR。

- 2026-10-20 13:13：启动 `git pull --ff-only` 已最新，main=origin/main=472d62f；本轮源码/测试/文档均未提交，工作树非干净。未 push、建标签、远端发行或覆盖正式安装；版本保持已发布 1.3.13，本地产物属于候选。建议继续或切换设备前考虑 Git 提交。

- 2026-10-06 20:36：main与origin/main已推送发行源码b97622a；v1.3.13注释标签解引用同一SHA，GitHub Release五资产正式公开。仅本次文档收尾待普通提交推送，完成后核对git status及远端SHA；不用改发行标签或重发冻结资产。

- 2026-10-06 19:34：两PR远端均MERGED，origin/main已包含两个合并提交；本条收尾记录将提交并普通推送，完成后核对工作树与远端SHA。普通Git操作，无force；原审核记录已提交81be99d，两个PR精确head作为合并父提交保留。验证worktree无跟踪文件变化。

- 2026-10-06 19:32：本地合并完成，准备普通推送origin/main，远端PR状态待核对。普通Git操作，无force；原审核记录已提交81be99d，两个PR精确head作为合并父提交保留。验证worktree无跟踪文件变化。

- 2026-10-06 18:00：git pull --ff-only已最新，main=f261e37与origin/main同步；fetch PR10/11至独立review refs，项目Artifacts内创建两个detached worktree，均无跟踪文件修改。主工作区仅STATUS/中文进度与新增审核报告，非干净；无合并/提交/推送/正式安装/发布。

- 2026-10-06 11:14：main=f261e37与origin/main同步，启动git pull --ff-only已最新；保留启动时两份记录未提交改动，本轮仅更新STATUS/中文进度。产品源码未改，测速/诊断构建在忽略目录Artifacts，未提交/推送/部署/发布。

- 2026-10-05 18:04：源码649aeb9已提交推送至 origin/fix/dependency-licenses-native-archives，目标 PR #10（maxzrb/main）OPEN/MERGEABLE、无托管检查；本地门禁已通过。issue #6 回读为 CLOSED/COMPLETED。记录提交前工作树干净，仅本次 STATUS/中文进度收尾待提交，随后推送复核本地与远端 HEAD 一致；无需在切换工具前再提交源码。

- 2026-10-05 17:55：分支 fix/dependency-licenses-native-archives，初始 git pull --ff-only 已成功，base f261e37；origin=SteveYu000 fork、PR/issue目标=maxzrb。上游 main 再核查仍为 base，所有当前变更均属本轮；准备提交推送，无 main 合并/发行操作。

- 2026-10-05 15:08：git pull --ff-only 已同步，开始时 main=f261e37 且干净；本机 origin=SteveYu000/VideoEnhancer（fork，拥有推送权限），目标 PR/issue=maxzrb/VideoEnhancer（只有读取权限）。本轮分支 fix/dependency-licenses-native-archives。普通 sandbox 不能写 FETCH_HEAD，按授权升级执行后成功。

- 2026-10-04 21:21：git pull --ff-only已最新，main=0664186跟踪origin/main；本轮源码/测试/两份审计报告/RTX补丁/记录未提交，工作树非干净，无push。Artifacts内构建/模型/测试夹具不纳入Git，切换工具或设备前建议考虑提交。

- 2026-10-04 11:35：PR8选择性5f1c9c0、PR9合并fb19abe、发行9bfba97及v1.3.10已推送。PR9状态MERGED，PR8选择性移植后CLOSED；不整包合并PR8。后续仅收尾文档提交，main与tag正常推送、无强推；冻结资产不纳入Git。

- 2026-10-04 10:46：main=5942b48同步origin/main；aria2选择性代码/许可/发布流程及审核记录未提交，工作树非干净。PR9 detached ae94b26仅附加同样aria2改动；未推送。

- Repository: 当前根目录；branch main 跟踪 origin/main。
- 最新发行修订提交：`b1cebcb fix: cap output scale at 8x for 1.3.9`，main及注释标签v1.3.9已同步origin；用户明确同版本替换授权，tag以精确lease更新，main未强推。首次发行0f38b64仍保留历史，收尾文档另作提交。
- origin：`https://github.com/maxzrb/VideoEnhancer.git`；upstream：`https://github.com/user-Wing/VideoEnhancer.git`。
- 所有前序源码、测试和归档已提交；发行产物、上传缓存与验证夹具留在忽略目录，不纳入Git。收尾提交后工作树应干净，切换设备前确认远端同步。

## Session Log

以下前三条是当日重要工作的压缩摘要；逐条原文与此前记录见归档。

### 2026-10-01 11:32 - Codex（归档摘要）

- 教程缓存移入插件，下载异常进插件日志，原生解压与取消完成并部署。同包解压65.41s、29,709哈希一致，原始失败未复现。
- 保留 WiX，Cache=remove、默认日志关闭；真实成功/失败清除临时登记和缓存。旧59MB缓存与约18GB测试输出未清，后者受自动审批拒绝。

### 2026-10-01 12:14 - Codex（归档摘要）

- 按用户要求保留后端先行，模型三并发持续补位；取消和普通失败不终止批量，离线/认证停止补位，新增停止全部及分类计数。
- 队列8/8、界面4场景通过，构建并部署；版本未改、代码未提交。

### 2026-10-01 12:41 - Codex（归档摘要）

- 手动重试加入运行队列尾部，去重与空位立即唤醒；取消/失败计数转回待下载，未执行排队项在结束后恢复下载入口。
- 队列11/11、界面5场景通过，publish0/0；最新DLL/EXE部署哈希一致，候选安装器/ZIP同步重建。未发布、未提交。

### 2026-10-01 12:48 - Codex

- Request/orientation：用户反馈本轮“感觉没啥问题了”并要求压缩归档过期 STATUS/工作进度；记录当前交互验收通过。同工具续作，读取 AGENTS/INDEX/STATUS 和 HandShake；git pull 已最新，保留全部未提交代码。
- Changes：完整冻结旧 STATUS 和工作进度到 docs/archive/records-2026-10-01，当前状态改为有效快照、去重TODO、最新Git/环境及压缩日志；工作进度保留当日成果和当前摘要，INDEX增加按需历史导航。版本迭代记录内容保持不变，无程序或版本修改。
- Verification：归档字节及SHA256与整理前一致，UTF-8可解码、导航链接有效，必须状态章节与时间戳存在；git diff --check通过。未重跑程序测试。
- Next/Git：本轮和前序源码/记录均未提交，main同步origin/main，工作树非干净；建议考虑提交，切换工具/设备前保存。清理与长期专项待办保留，未升级为本轮执行任务。

### 2026-10-01 12:51 - Codex

- 用户追加要求汇报未完成事项；以压缩后的Active TODO归纳：提交/未来发布收尾、历史缓存与测试输出清理、GitHub大资产下载验证、历史专项验收及长期自动化/来源审计。当前下载交互已获用户可用反馈，不重复列为待修复。
- 文档终检：10个本地链接、9个必需状态章节、2份归档SHA256、UTF-8读取均通过；旧原文字节一致、版本记录未变，STATUS与工作进度分别缩减97.7%和98.4%。main同步origin/main，工作树未提交，建议考虑提交。

### 2026-10-01 13:06 - Codex

- 用户授权按发布流程发布1.3.8；同工具续作，读取AGENTS/INDEX/STATUS、HandShake与发布流程，git pull已最新。保留前序改动并纳入本次发行。
- 版本源、分类Release Notes和版本记录更新；build-modelscope-release生成最终EXE/安装器/ZIP/源码/stable，build/publish均0警告0错误。Backend审计29,709文件UNCHANGED、版本保持2026.09.30.1。
- 验证：Python33/33，队列11/11，编译插件UI5场景，发布门禁5/5，后端更新器6/6，历史补丁5/5；内层安装器、自更新隔离、最终WiX外层成功/失败/回滚与精确缓存/登记清理通过。历史测试首次误传多文件apphost缺DLL，改用最终单EXE后通过，非产品失败。ZIP原生工具/源码与EXE哈希、stable大小/hash一致。
- Git：main原HEAD ef7bee8，前序源码和记录尚未提交；下一步提交推送、标记v1.3.8并发布五项资产，同步ModelScope后回读。不重新打包或覆盖1.3.7。

### 2026-10-01 13:15 - Codex：1.3.8发布收尾

- Release：https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.3.8；源码2895ce8已推送main，注释标签v1.3.8同指向，正式稳定版、五项资产、逐行分类正文与本地一致。
- Mirrors：modelscope upload AerithDream/VideoEnhancer-Releases release/dist/modelscope --repo_type dataset（6文件提交、0失败、0删除）；Models同路径备用EXE使用--no-cache上传，未动模型/后端资产。
- 回读：GitHub五文件、ModelScope五文件及Models备用EXE共11项HTTP200/大小/实际下载SHA256全部一致；两份stable清单完全一致，README优先级正确。模型列表96项无重复，Plugin/videoenhancer.exe仅1项、大小正确。Backend通道latestVersion2026.09.30.1、两条补丁保持。
- 环境排障：首次Python requests GitHub证书校验因本机CA集合不足失败，改用已安装truststore读取Windows可信证书后全部通过，未关闭TLS校验；重复gh下载已停止。
- 故障回退：最终编译插件实测GitHub不存在仓库→ModelScope清单1.3.8；ModelScope无效数据集→GitHub包，最终SHA256正确。首个夹具误用无效GitHub配置格式同时影响包URL，改为真实404仓库后验证通过；产品未改。
- 本机：确认FFmpegFreeUI/videoenhancer退出，备份后用最终EXE --apply-update --wait-pid 0执行正式升级，UPDATE_COMPLETE|1.3.8；EXE/DLL哈希与发行产物一致。未自动启动3FUI，未重复GPU处理测试；当前设备历史RTX3060/TensorRT验证见归档。
- 证据：Artifacts/.refactor-tmp/release-1.3.8中的asset-hashes、remote-verification、remote-backend-channel、remote-models、local-deployment与故障回退夹具；本机备份C:/Codex Program/3fui plugin/Artifacts/.refactor-tmp/backup-3fui-before-release-1.3.8-20261001-131000。归档入Git字节/hash一致，冻结目录属性保留原换行/历史空白。
- aria2-next-2.5.6-source.tar.gz: 2493064 bytes / SHA256 `0a1e324cc8ddae583e3d3b18411594ee24f24d210ee7216cf11872e3454ccb72`。
- VideoEnhancer-1.3.8-manual-install.zip: 18601773 bytes / SHA256 `f38631bbe20d6b29afc7480003d3ddb60567630feebd1f7c7c1deed30bdc3128`。
- VideoEnhancer-1.3.8-win-x64.exe: 17303147 bytes / SHA256 `71d3f724fdae745a84d1b97afc5933f432ebe04561b7d04cf6845191bcad7e64`。
- VideoEnhancerInstaller-1.3.8-win-x64.exe: 16079246 bytes / SHA256 `bcbb86c4f5492ca8a55f94a288313e320677c569e814ff7756b49c279152342d`。
- stable.json: 1175 bytes / SHA256 `b2cfb285ff406f3fb6c9d6f367c864f68936222f4a0c71ae9c82ce24ec786d13`。
- Records/Git：STATUS、中文工作进度和版本记录更新；发行发布任务已完成，旧缓存/测试输出清理及历史专项/长期审计仍为独立待办。最后提交推送收尾文档并核对干净工作树。

### 2026-10-01 14:30 - Codex：模型能力专项启动

- 同工具续作，已读取AGENTS/INDEX/STATUS及HandShake；git pull --ff-only已最新，起始main工作树干净。
- 用户确认按真实架构家族归组，覆盖全部超分/修复模型，原生倍率与1–16x目标输出倍率分开；补帧不纳入。
- 本机Torch2.9.0+cu130/CUDA可用，ONNX1.22.0；本机模型只读，审计输出在Artifacts/model-audit。逐项98条读取完成，发现Compact/ESRGAN误归类、SPAN命名与内容不符、RRDB输入倍数不足，以及检测器架构字段为字符串时预检失败。
- 代码实施与定向验证进行中；未发布、未部署、未更改现有用户模型记录。

### 2026-10-01 15:10 - Codex：模型架构与倍率专项收尾

- Changes：统一architectureGroup；修正Compact/ESRGAN/RRDB/HAT/SPANPlus等实际归类与RRDB/DITN/CRAFT输入约束；模型ID、安装路径、文件名和权重保持不变。模型清单仍schemaVersion1，新增字段向后兼容。新增原生/目标输出倍率接口、同步界面、导入重新检测；1x修复模型不再被工作台排除。
- Detection：PTH由真实权重与描述器识别，处理字符串架构和AnimeSR专用类；ONNX架构来自图，22个动态图CPU探测输出倍率，不按文件名猜倍率；NCNN已审计图按param内容SHA256匹配，执行传真实param/bin基名，导入改目录名仍可用。检测缓存按文件路径/大小/修改时间，位于便携cache，旧用户清单不自动写回。
- Scaling：新增-output-scale1–16，默认原生；视频在最终编码滤镜末尾Lanczos缩放、图片保存前缩放；显式目标替代预设-s尺寸。旧-scale只接受真实推理倍率；FlashVSR记录支持2x/4x。图片后端接收原生倍率，不再自行猜已知模型；固定TensorRT权重缓存不因目标倍率新增Engine。RTX与分段继续各自输出规格。
- Files：cli能力清单/分组/检测缓存/NCNN图签名/倍率与参数/嵌入脚本；插件模型DTO/菜单/提示/导入管理/图片与工作台/队列配置；新增docs/model-capability-audit.md和.json、审计与定向运行脚本、C#倍率与UI探针；STATUS及中文工作进度。项目版本未改，版本迭代记录保持不变。
- Verification：98项结构/倍率核对无未识别或预检错误，42项清单修正。37个不同实际运行场景通过（分三轮25/12/8，基础4项复核去重）：CUDA/TRT图片与视频原生/2x/3x/4x、原生4xEngine复用、重命名PTH/ONNX/NCNN、保留旧人工记录、1x修复与TRT、BasicVSR++、FlashVSR直接2x、两种组合顺序与NCNN→CUDA跨后端、现有crop和-s最终输出尺寸。全部模型没有逐个GPU推理；结构审计和代表推理证据分开。
- Commands：python -m unittest discover -s cli/tests -p test_*.py（33/33；异常传播测试的预期traceback不是产品失败）；dotnet run cli/tests/ModelMetadata（倍率范围/滤镜/参数/分组）；dotnet run cli/tests/ModelMetadataUi（6项界面状态，不显示窗口）；solution Release build与最终CLI自包含裁剪publish均0警告0错误；git diff --check通过。最终代码变化只定向重验，不重跑下载/安装器/完整GPU矩阵。
- Environment/evidence：实际Torch2.9.0+cu130/CUDA可用、ONNX1.22.0；HostBin仍用本机已记录temp兼容宿主。隔离测试在Artifacts/model-audit，后端为实际复制，python解释器及各只读模型目录为本机junction，User和TensorRT-Cache均在隔离目录；本机路径仅作环境记录。初次测试FFmpeg仅复制EXE缺DLL，补齐隔离目录DLL后通过；VB变量Scale与继承成员冲突、ChrW命名以及裁剪JSON反射在实施中修正，最终编译无警告。
- Deployment/Git：未发布、未部署、未自动启动宿主；安装EXE SHA256仍为71D3F724FDAE745A84D1B97AFC5933F432EBE04561B7D04CF6845191BCAD7E64。main同步origin/main，但本轮代码/报告/记录未提交，工作树非干净；切换工具/设备前建议考虑git提交。原有长期TODO不变，专项实施已完成，下一步按用户指令决定提交或部署。
### 2026-10-01 15:18 - Codex：模型专项部署本机测试

- Authorization：用户明确要求“部署到我本地3fui测试”，覆盖先前不部署的默认限制；不发布远端、不递增版本、不自动启动宿主。
- Startup/Git：同工具续作，沿用已读AGENTS/INDEX/STATUS及HandShake；git pull --ff-only已最新，main跟踪origin/main，本轮实施改动保留未提交。
- Build：dotnet publish VideoEnhancer.slnx -c Release，HostBin沿用已核实兼容宿主目录；完整solution发布成功，更新EXE嵌入本轮插件DLL。附带本地打包产物没有上传或执行安装器，不重复下载/GPU压力测试。
- Deployment：确认FFmpegFreeUI/videoenhancer均退出；备份旧DLL、EXE与插件配置到`C:/Codex Program/3fui plugin/Artifacts/.refactor-tmp/backup-3fui-before-model-architecture-20261001-151724`；用Artifacts/videoenhancer.exe --apply-update --update-package <同一构建EXE> --update-target <本机Plugin目录> --wait-pid 0，返回UPDATE_COMPLETE|1.3.8。
- Verification：安装EXE SHA256 `F98B5B79BD20521E4E0A493FABABBBCB05EE9683DBEC78649E9E9AAE409C0221`，DLL `5047F0DC711329BCFD00CCF218B99E910269FC989A8AEDB89880CDC30858268A`，均与构建产物一致；现有videoenhancer.plugin.json哈希与备份一致，未手动改写用户能力记录或移动模型文件。部署证据Artifacts/model-audit/local-deployment.json；git diff --check通过（仅autocrlf提示）。
- Closeout：STATUS与中文工作进度更新，版本迭代记录不变。工作树非干净，代码/审计/记录仍未提交，建议本机测试通过后考虑git提交；下一步由用户启动3FUI检查模型分组、倍率菜单和重新检测交互。
### 2026-10-01 15:30 - Codex：模型切换自动更新倍率提示

- 同工具续作；读取AGENTS/INDEX/STATUS及HandShake，git pull --ff-only已最新，main跟踪origin/main；保留前序未提交修改。
- 原因：SetCatalogSelection先SyncOutputScaleControls后保存_config.Model，提示使用旧模型；旧OnModelSelected没有刷新提示。
- 修复：菜单先保存选择再刷新倍率控件；旧列表选择保存后同样刷新。工作台与图片页同步，未添加额外弹窗。变更文件为PluginPanel.UpscalePage.vb和cli/tests/ModelMetadataUi/Program.cs。
- 验证：插件Release build 0警告0错误；UI探针8项通过，新增实际模型切换2x→4x断言，立即展示“原生 4x；原生推理后缩放至 2x”，两个页面一致；完整solution publish成功，git diff --check通过。不重复GPU、下载或安装器测试。
- 部署：沿用用户本地测试授权，检查FFmpegFreeUI/videoenhancer退出，备份`C:/Codex Program/3fui plugin/Artifacts/.refactor-tmp/backup-3fui-before-scale-hint-20261001-153010`后正式--apply-update --wait-pid 0成功；安装EXE `3D7CCA4A37D0C76ED40B3CC32E021188A9C72F3987E385F4E2B3677AD5637E8B`、DLL `E96E772DAC75C293BB890E7453E66F3EADEE931011081F060AAE6365F791BC83`与构建产物一致，现有配置哈希未变，未启动宿主/发布远端/更改版本。
- 收尾：STATUS与中文工作进度更新；工作树非干净，本轮和前序修改尚未提交，建议测试通过后考虑git提交。下一步用户启动3FUI切换不同原生倍率模型检查即时提示。

### 2026-10-01 15:45 - Codex：确认旧导入倍率与TRT缩放机制

- 用户补充：同一内置AnimeVideo v3权重自行导入、修改记录倍率，在TensorRT使用2x/3x。只读核对HEAD旧Program/ModelCapabilityCatalog及本机实际RVE后端。
- 旧清单直接使用user.Scale；CLI将倍率传给--override_upscale_scale。RenderVideo由模型/Engine获取真实modelScale，在超分后resize_image_bytes调整目标尺寸；缩小采用INTER_AREA，放大采用INTER_LANCZOS4。因此旧导入倍率混用了原生与目标输出语义，用户反馈不能据此证明固定4x权重原生2x/3x。
- 本轮新增输出倍率是显式分离既有能力，而不是首次让TRT可以输出2x/3x；新版最终Lanczos与旧RVE缩小INTER_AREA不是完全相同的算法。未取得该用户运行日志，不能确认其当次Engine具体缓存状态。
- 未改产品代码、未再次部署/测试，main前序改动仍未提交；已更新中文进度，建议本机验收后考虑git提交。

### 2026-10-01 15:54 - Codex：模型选择恢复原生倍率与mpv算法核对

- 用户要求模型重新选择自动采用其原生倍率，并询问Lanczos与本机mpv变体。沿用AGENTS/INDEX/STATUS及HandShake，同工具续作，git pull --ff-only已最新；main前序改动保留未提交。
- Changes：SetCatalogSelection的保存超分选择分支及旧OnModelSelected设置OutputScale=0，随后保存并同步工作台/图片页。即使重新选择同一模型也恢复原生；清单刷新(saveConfig=False)与补帧选择不重置。
- Verification：插件Release build 0警告0错误；ModelMetadataUi 12项通过，涵盖恢复原生/两页同步/清单刷新保留/补帧不影响/显式修改后提示；完整solution publish成功，git diff --check通过；未重复GPU、下载或安装器测试。
- Algorithms：只读本机MPV Vanta Edition与mpv-full-private-v1.3.0的portable_config/mpv.conf和profiles.conf，两套启用HQ，scale=ewa_lanczossharp、dscale=catmull_rom、scale-antiring=0.5、sigmoid-upscaling=yes、correct-downscaling=yes、linear-downscaling=no。核对mpv官方manual stable：EWA为Jinc滤波，sharp有锐化；升降采样可分别设置，不是所有缩放均用同一Lanczos变体。建议当前输出仍保留Lanczos；未做画质A/B，不能宣称EWA必然更好。未修改本机mpv配置或产品缩放算法。
- Deployment：检查FFmpegFreeUI/videoenhancer退出，备份`C:/Codex Program/3fui plugin/Artifacts/.refactor-tmp/backup-3fui-before-native-reset-20261001-155334`后正式自更新UPDATE_COMPLETE|1.3.8。EXE `9A824BE308BFE4ED88EE0176FE2AFFDFD631F05C40086416728FBBC8A7A5709B`、DLL `955D9EFBD7A3EB82CBE5F1FD12ED9748220A2A9D5D4A9751021CD5D3F75F4AA9`与构建一致，插件配置哈希保持，证据Artifacts/model-audit/native-reset-deployment.json；未启动宿主或发布远端，版本不变。
- 收尾：STATUS与中文进度更新，代码/审计/记录尚未提交，工作树非干净；建议用户本机测试后考虑git提交。画质算法对比仅为建议，未新增为必须实施任务。

### 2026-10-01 16:24 - Codex：模型菜单悬停与公开介绍修正

- 启动：同工具续作，沿用已读AGENTS/HandShake，复读INDEX/STATUS；git pull --ff-only已最新，main跟踪origin/main，前序实施未提交。用户重复请求及“继续”均作为本任务续作。
- Lifecycle：核对项目暂存的LakeUI源码，FloatingToolTipForm会因关联控件/窗体状态调用Close并释放；原控制器保留readonly窗体且已显示项直接短路。改为延迟创建、关联当前菜单popup、失效/换分组时重建；只有实际可见且未释放才认为已显示；菜单关闭仍释放计时器/窗体/字体。不修改LakeUI或用户mpv。
- Descriptions：ModelDescriptionProvider重写并精简名称/倍率/来源重复。公开信息优先说明训练素材、处理问题与版本差异；纠正OpenProteus实拍、Nomos8k照片、AniSD AC/DC/DB/PS用途、AniScale2 DITN限制与Refiner顺序；解释GIMM RAFT/FlowFormer/LPIPS；删除FlashVSR不能与补帧组合的旧说法和无依据的架构画风/版本排名。RealHatGAN/fix导出、BHI/Sudo/ModernSpanimation训练差异仍待复核，不夸大支持。
- Sources：新增docs/model-introduction-sources.md，记录21组作者仓库/模型卡/论文与限制；OpenProteus发布正文用GitHub API补读。网络搜索曾有错误仓库路径/页面不可读，最终使用正确官方地址；未把未取得内容的链接当证据。98条实际文案导出Artifacts/model-audit/model-introductions.json，长度均不超过180字符，结构能力以先前权重审计为准。
- Files：PluginPanel.vb、PluginPanel.UpscalePage.vb、ModelDescriptionProvider.vb；ModelMetadataUi/Program.cs及新增Program.Tooltips.cs；公开依据文档、STATUS和中文进度。注释中文、UTF-8及源文件CRLF保持。
- Verification：Release插件build 0警告0错误；完整solution publish成功。--tooltips在不切换到前台的独立Windows测试桌面运行，实际菜单三次打开、提示自关释放后重建、切换popup、关闭释放共15项；7项关键文案与98条长度检查共8项，总23项通过。既有倍率UI探针12项通过；git diff --check通过，仅autocrlf提示。未启动本机宿主、移动用户鼠标或重复GPU/下载/安装器测试。初次STA已占窗口资源无法SetThreadDesktop，改新线程先关联桌面后运行，最终无警告。
- Deployment：沿用本地测试授权，确认FFmpegFreeUI/videoenhancer退出，备份`C:/Codex Program/3fui plugin/Artifacts/.refactor-tmp/backup-3fui-before-model-tooltips-20261001-162313`后正式自更新返回UPDATE_COMPLETE|1.3.8；EXE `C85DC315D40FF3D0312F46D326ADD29644516A47CF367F00F4ED9BE67EF1103F`、DLL `12E00DD13C5312865B99CCE97848FAD7517A560CAFEF02D5C5175A575E200A85`与完整构建一致，现有插件配置哈希未变。证据Artifacts/model-audit/tooltips-deployment.json；不自动启动宿主、不发布远端、版本不变。
- 收尾：记录已更新，工作树非干净，前序和本轮代码/文档尚未提交；建议用户在实际窗口检查悬停交互后考虑git提交。无新增执行阻塞，实际宿主观察仍由用户完成。

### 2026-10-01 16:42 - Codex：导入能力弹窗与按钮布局

- 启动：同工具续作，读取AGENTS/INDEX/STATUS及HandShake；git pull --ff-only已最新，main同步origin/main，保留前序未提交改动。
- 变更：PluginPanel.ModelImportPage.vb能力编辑窗口加宽、标签列180，路径/校验值64高，说明56与操作60各占独立行；内容高度与标题padding共同决定窗口高度，小屏用LakeUI垂直滚动。选择模型/文件夹按钮最小210，按实际字体文字宽度+48测量并随FontChanged更新。能力值与保存逻辑不变。
- 验证：Release插件build和完整solution publish均0警告0错误，git diff --check通过。临时Artifacts/model-audit/import-layout-probe验证实际模态弹窗9项通过：两按钮12/18pt留白4项、说明和保存/取消完整3项、六后端及双行路径2项。96DPI客户区820x660，内容818x624；实际高DPI仍由用户观察。独立桌面创建完整插件页停滞，仅终止自有测试进程后改STA普通桌面短暂弹窗验证；路径高度初始断言未计margin，改按真实双行字高。DrawToBitmap是黑图，不作为视觉证据。未增加正式测试或重复GPU/下载/安装器测试。
- 部署：确认宿主/CLI退出，备份旧DLL/配置到`C:/Codex Program/3fui plugin/Artifacts/.refactor-tmp/backup-3fui-before-import-layout-20261001-164012`；CLI备份和首次哈希路径误写为Plugin/videoenhancer.exe，非终止错误后正式自更新仍返回UPDATE_COMPLETE|1.3.8。按真实子目录重新验证EXE/DLL与构建一致，配置与更新前备份哈希一致。旧CLI未留存本轮备份，记录限制；没有重复更新。证据Artifacts/model-audit/import-layout-deployment.json；未自动启动3FUI、不发布远端、版本不变。
- 收尾：STATUS与中文进度更新，main同步origin/main但工作树非干净，前序/本轮均未提交；建议用户本机验证后考虑git提交。

### 2026-10-01 17:01 - Codex：长路径及SHA-256完整显示

- 同工具续作，复核INDEX/STATUS，沿用AGENTS及HandShake；git pull --ff-only已最新，main同步origin/main，前序未提交改动保留。用户截图确认上次行高断言不能证明完整显示。
- 变更：ModelImportPage两个只读长字段由LakeTextLabel换为LakeUI ModernTextBox，ReadOnly/MultiLine/WordWrap启用，完整文本可选择复制，多行滚动支持异常长值；字段各96高。固定说明56/按钮60行与LakeUI垂直滚动容器实际加入，窗口高度显式加标题/边框而不依赖Attach之后尚未生效的Padding。
- 纠正上次记录：先前机械替换的多行片段因CRLF匹配未落实，实际仅窗口宽高/标签列加大；16:42记录关于固定行/滚动的描述超出当时源码。本轮按源码片段明确替换并复读确认，不改写历史日志。
- 验证：插件Release build及最终solution publish均0警告0错误，git diff --check通过。临时UI探针17项通过：原9项布局加两个长字段各4项（只读换行、实际宽度与300px下每个字符均进入视觉行、完整选择）。测试使用真实弹窗/实际LakeUI视觉行，不以区域高度或黑色DrawToBitmap推断文本完整。96DPI窗口820x724、内容818x688。首次试改未命中原行配置，代码复读后落实；VB循环变量Height与控件属性冲突改rowHeight，窄宽度测试先SuspendLayout避免父布局重设，最终通过。未新增正式测试/重跑GPU或下载测试。
- 部署：宿主/CLI退出后完整备份到`C:/Codex Program/3fui plugin/Artifacts/.refactor-tmp/backup-3fui-before-import-details-20261001-170035`，正式自更新UPDATE_COMPLETE|1.3.8；EXE/DLL均与最终构建一致，插件配置与备份哈希一致，证据Artifacts/model-audit/import-details-deployment.json。未发布远端、未更改版本、不自动启动3FUI。
- 收尾：STATUS及中文进度更新；main同步远端但工作树非干净，代码与记录未提交。用户实际窗口查看仍待反馈，建议确认后考虑Git提交。

### 2026-10-01 17:17 - Codex：1.3.9发行启动

- 同工具续作，读取AGENTS/INDEX/STATUS及发布流程，沿用HandShake；git pull --ff-only已最新，main全部未提交变化属于本轮模型专项。
- 用户“发布1.3.9release”授权提交/推送/标签/双源正式发布与流程内本机升级，覆盖先前不发布限制。两项目Version设1.3.9、逐行分类Notes及版本历史保留完成；后端独立包须脚本审计，Python检测/图片桥更新为CLI嵌入资源。
- 前序模型结构/代表GPU验证沿用，运行最终发行所需门禁，不重复完整下载/安装器压力或完整GPU矩阵。下一步本地构建/验证→提交推送/发布→远端与本机升级校验。

### 2026-10-01 17:22 - Codex：1.3.9本地门禁

- build-modelscope-release生成最终五项资产；build/publish0警告0错误，CLI1.3.9与两项目版本一致，stable大小/hash、ZIP内DLL/EXE与构建一致，GPL源码hash正确。内层安装器、自更新成功及回滚通过。
- Python33/33与两项修改脚本py_compile、ModelMetadata倍率/分组参数、ModelMetadataUi12及悬停23、release门禁5与backend更新6通过；预期错误日志属于异常/回滚夹具。前序98模型结构与37种GPU代表场景、17导入布局沿用，本轮不重复GPU矩阵。
- Backend原已发布2026.09.30.1的29709文件逐项SHA256审计UNCHANGED，本轮桥脚本由CLI嵌入同步，独立完整包/channel不发布空更新。最终资产哈希保存在Artifacts/.refactor-tmp/release-1.3.9/asset-hashes.json。
- 接下来完成最终WiX正常/失败缓存门禁，提交本轮源码与版本记录并推送origin main/标签；GitHub发布后上传相同dist到ModelScope，禁止重新打包造成哈希变化。

### 2026-10-01 17:30 - Codex：1.3.9双源发行收尾

- Release：https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.3.9；提交0f38b64已推送main，注释标签v1.3.9同指向。正式稳定版/latest，五项资产且分类正文与本地Notes完全一致。
- ModelScope：Releases目录39项中跳过33项，提交6项，0失败/0删除；Models备用Plugin/videoenhancer.exe用--no-cache同步，复用同hash对象，未动权重/Backend/channel。两份stable JSON完全相同，README下载优先级正确。
- 回读：GitHub五文件、ModelScope五文件及Models备用EXE共11项HTTP200、实际大小与SHA256均与冻结dist一致。模型远端96项、无重复/PotPlayer，备用EXE唯一且大小17312224。Backend线上latestVersion2026.09.30.1，两条历史补丁保持；独立包29709文件审计UNCHANGED，本轮辅助脚本由CLI嵌入更新，不发布空后端版本。
- 最终门禁：build/publish均0警告0错误，Python33/33和修改脚本py_compile、ModelMetadata倍率/分组、ModelMetadataUi12及悬停23、发布门禁5、后端更新6通过。build脚本内层安装/自更新成功和回滚通过；最终WiX外层成功/无效目录/回滚及精确缓存/注册清理通过；ZIP内EXE/DLL/aria2/许可与stable校验通过。前序98模型结构、37种不同GPU代表场景、17导入布局证据继续有效，未重跑完整GPU矩阵；本机有NVIDIA并已完成本轮实际TRT图片/视频代表推理，未宣称所有模型逐个GPU验收。
- 双源回退：用最终编译插件将GitHub检查配置指向真实404仓库，回退ModelScope读到1.3.9；将ModelScope下载数据集设无效，实际回退GitHub下载1.3.9且SHA256正确。测试只在项目隔离夹具，不改变真实用户配置。
- 本机升级：确认FFmpegFreeUI/videoenhancer退出，完整备份到`C:/Codex Program/3fui plugin/Artifacts/.refactor-tmp/backup-3fui-before-release-1.3.9-20261001-172635`，执行冻结发行EXE --apply-update --wait-pid 0返回UPDATE_COMPLETE|1.3.9；安装CLI --version=1.3.9，EXE/DLL哈希匹配，videoenhancer.plugin.json、models/User/model-catalog.json和aria2-next.exe哈希保持。未自动启动宿主，实际高DPI/窗口目视继续由用户反馈。
- 证据：Artifacts/.refactor-tmp/release-1.3.9中的asset-hashes、github-release、remote-verification、remote-models、remote-backend-channel、local-deployment、backend-audit与updater-probe；不纳入Git。
- 来源/风险：模型介绍公开依据和待复核项已写docs/model-introduction-sources.md；结构能力依据权重审计，本轮不新增/重传模型权重；模型再分发来源/授权逐文件复核保留长期TODO。原历史清理/其他专项待办不扩大为本轮任务。
- 收尾：STATUS、中文工作进度及版本迭代记录更新，发行任务已完成；main代码与标签同步origin，最后提交推送收尾文档并核对干净工作树，切换工具/设备前无需遗留未提交源码。

- 1.3.9发行资产：
  - aria2-next-2.5.6-source.tar.gz: 2493064 bytes / SHA256 `0a1e324cc8ddae583e3d3b18411594ee24f24d210ee7216cf11872e3454ccb72`。
  - VideoEnhancer-1.3.9-manual-install.zip: 18611136 bytes / SHA256 `869421a26080208a5f1e41892e2f55a7fec79ee6127d95f9a136888c39af845c`。
  - VideoEnhancer-1.3.9-win-x64.exe: 17312224 bytes / SHA256 `e5acdf9c681224d04421811f4b601066cc5d454adff172ed1880fc7eeacd0f94`。
  - VideoEnhancerInstaller-1.3.9-win-x64.exe: 16089960 bytes / SHA256 `121a0bb8eee61254d0e3da2d00ed779e64986648f45fdcc167be5f28ae094072`。
  - stable.json: 1592 bytes / SHA256 `61049243ef96f2b549837cd913ad3e2f339ee9a3beabe9f814ce61ad021b6e8e`。

### 2026-10-01 17:41 - Codex：1.3.9同版本8x修订启动

- 同工具续作，复核AGENTS/INDEX/STATUS，沿用HandShake与发布流程；git pull --ff-only已最新，起始main干净。用户明确授权替换1.3.9，同步GitHub资产、稳定清单、ModelScope Releases/Models及标签，保留旧版资产证据在Artifacts/.refactor-tmp/release-1.3.9-before-8x。
- CLI/图片桥目标范围设1–8，插件两页列表一致；OutputScale配置属性将旧9–16钳制8，队列/图片/工作台共用值。只改目标输出范围，不改模型原生scale或用户能力记录。定向8边界/9拒绝及旧配置UI测试已加入，尚待运行。

### 2026-10-01 17:47 - Codex：8x修订本地验证完成

- 范围：两页选项原生/1–8，CLI及图片桥同步；PluginConfig.OutputScale用属性钳制0–8，旧JSON16实际反序列化为8，队列和图片用同一值。模型原生scale、Engine缓存、用户模型能力清单不变。
- 验证：ModelMetadata接受8并拒绝9/16/17，UI15项通过（JSON迁移、两页9个选项、8边界、既有状态同步），图片桥py_compile，build/publish0警告0错误；最终安装/回滚、自更新/独立组件保留、ZIP DLL/EXE和stable大小/hash通过。Backend29709文件审计UNCHANGED，不重跑GPU/下载/完整WiX压力矩阵；此前完整门禁沿用。
- 文件：PluginConfig、UpscalePage、OutputScale、CliHelp、图片桥、倍率/UI探针、能力审计文档、Notes及状态/中文版本记录。PluginConfig原文件已有混合换行，机械插入首次造成新增CRLF尾白提示，按Git原始字节仅替换属性块保留未改行，diff检查最终通过；据最终原编码源码重新publish并冻结资产，未在上传后重包。
- 原资产保存Artifacts/.refactor-tmp/release-1.3.9-before-8x；修订证据Artifacts/.refactor-tmp/release-1.3.9-8x。用户明确同版本覆盖，下一步提交推送main、用精确tag lease更新v1.3.9、clobber相同五资产并更新正文，ModelScope同路径--no-cache替换。已有旧1.3.9客户端SemVer不会发现同版本，需要手动安装；本机会同步更新。

### 2026-10-01 17:54 - Codex：1.3.9同版本8x修订覆盖收尾

- Authorization/Git：用户明确“改完之后替换1.3.9release”，本轮不增版本；源码b1cebcb正常推送main，v1.3.9注释tag用force-with-lease只更新该标签。旧tag对象60b132e记录在previous-tag-object.txt，新对象275161c指向b1cebcb；没有强推main。原资产/正文保留在release-1.3.9-before-8x。
- Remote：GitHub同一Release五资产clobber，正文与target_commitish更新；先四包再stable。ModelScope用隔离目录仅含1.3.9及清单/README/Notes，--no-cache替换，7项提交、0失败/0删除；Models备用EXE同路径同步。旧其他版本、模型权重和独立Backend资产未更换。
- Verification：11文件（GitHub5、ModelScope5、Models备用1）实际HTTP200、大小/SHA256均匹配冻结8x修订产物；两份stable JSON一致、分类正文一致，后端2026.09.30.1两条历史补丁保持。实际编译插件的GitHub检查失败→ModelScope清单及ModelScope包失败→GitHub新hash下载通过。
- Product：CLI和图片桥目标1–8，工作台/图片选择原生+1–8共9项，PluginConfig载入旧JSON16→8且两页/队列使用同值。15项界面检查、CLI8接受/9以上拒绝、图片桥py_compile通过；build/publish0警告0错误、最终安装/回滚与自更新/独立组件保留、ZIP/清单hash通过。Backend29709文件逐项审计UNCHANGED。此前模型结构、代表GPU与完整WiX门禁沿用，不重复完整GPU/下载/安装压力。
- Local：检查宿主/CLI退出，备份`C:/Codex Program/3fui plugin/Artifacts/.refactor-tmp/backup-3fui-before-1.3.9-8x-20261001-175231`后用最终修订EXE正式--apply-update返回UPDATE_COMPLETE|1.3.9；安装EXE/DLLhash匹配，-h输出范围1–8。配置、models/User/model-catalog.json与aria2-next.exe哈希保持，不自动改能力记录、不启动宿主。旧高倍率只在新程序载入配置时归一，未在部署脚本改写配置。
- Assets/evidence：新EXE17312244字节/hash98519edf…，安装器16091564/hash253b5c4b…，ZIP18611086/hash2efb7398…，stable1665/hash9bbe3253…，GPL源码hash不变；完整hash见版本记录及Artifacts/.refactor-tmp/release-1.3.9-8x。构建末尾仅为保持PluginConfig原有混合换行重publish，最终产物重新冻结并验证后才上传，上传后未重新打包。
- Limitation：同版本SemVer不会触发已装旧1.3.9的自动更新，其他设备需手动安装修订版；本机已替换。用户选择此同版本覆盖策略，未扩展修改更新器语义。
- Closeout：STATUS/中文进度/版本记录更新；main与tag已推送，最后提交推送收尾记录并核对干净工作树。此前独立TODO不变。

### 2026-10-01 17:56 - Codex：确认旧1.3.9迁移策略

- 用户说明1.3.9刚发布，直接替换影响小；旧1.3.9等下一版即可。更新当前快照、持久决策及版本迁移说明，撤回前述要求立即手动更新的建议；保留历史日志说明当时记录。
- 仅文档修改，不改程序/资产/标签，不重跑构建或发布；git pull已最新，起始main干净。UTF-8和原换行保留，diff检查后提交推送文档，结束核对工作树。

### 2026-10-04 10:32 - Codex：PR #8/#9 审核与原版构建

- 读取AGENTS/INDEX/STATUS及HandShake，新会话；git pull --ff-only已最新，main=5942b48。gh默认识别upstream，发现后显式-R maxzrb/VideoEnhancer并核对URL，最终审核本仓库PR。
- 获取origin/pr-8及pr-9，项目Artifacts/pr9-review隔离检出ae94b26；原版publish成功，host-runtime（含真实宿主契约）、DPI、scroll通过；不重复GPU/下载/安装器全矩阵。
- 从实际单文件宿主只读提取FFmpegFreeUI/LakeUI到Artifacts/pr9-host-check，版本6.2.33/5.109；PR要求5.110，已向用户询问试用策略，未部署。PR8倍率方案被当前输出倍率覆盖、安装交互违背已确认方向；aria2可单独考虑。只读merge-tree检出5处冲突。
- 新增docs/pr8-pr9-review.md；main仅审核和状态记录变化，无源码合并、版本/远端发布或GitHub评论。待用户选择后完成本机备份部署和收尾。

### 2026-10-04 10:46 - Codex：aria2选择性移植及PR9本机部署

- 同工具续作，复读AGENTS/INDEX/STATUS并沿用HandShake；git pull --ff-only已最新，保留审核记录。用户明确授权只合aria2并试用PR9。只读提取升级宿主确认6.2.35/5.110，原兼容阻碍解除；GitHub API核对aria2 tag653e070b→f58a2d9和Windows官方digest。
- main与隔离PR9移植csproj的aria2版本/固定二进制与源码hash、源码下载/产物、依赖许可验证及两种安装载荷打包；SOURCE、THIRD-PARTY-NOTICES和DEPENDENCY-LICENSES同步，发布流程示例源码名更新。未引入倍率预设、convert_tensorrt、InstallerManager/InstallerBundle变化或移除WiX。
- 组合dotnet publish成功，插件/安装器0警告0错误；二进制和源码SHA256匹配，COPYING/AUTHORS与源码一致，13项依赖许可规范行末空白后相同；ZIP15项中的DLL/EXE/aria2/依赖许可与最终文件一致。aria2 --version2.8.3，实际下载GitHub stable.json1665字节/hash9bbe3253…与官方digest一致。升级后真实宿主契约通过，前轮DPI/scroll仍有效，未重跑GPU/全量安装器矩阵。
- 实施纠正：首个移植脚本在试用树工作目录执行，仅改试用树后第二路径不存在，改在项目根明确同步main；初次依赖许可严格比较失败原因仅行末空白，检查后规范比较通过；记录脚本初次JSON路径键使用正斜杠而证据含反斜杠，规范键后更新成功。均未影响安装结果。
- 宿主/CLI退出后备份`C:/Codex Program/3fui plugin/Artifacts/.refactor-tmp/backup-before-pr9-aria2-20261004-104341`，最终EXE正式--apply-update返回UPDATE_COMPLETE|1.3.9；自更新保留独立组件，随后显式替换aria2及随附许可。EXE/DLL/aria2哈希一致，配置及models/User/model-catalog.json哈希保持；证据Artifacts/pr9-review/Artifacts/local-deployment.json。未启动宿主、不动模型/Backend、不发布或变更版本。
- 收尾记录更新；main选择性代码和文档未提交，工作树非干净，PR9未合并。等待用户实际界面/真实任务反馈，建议考虑提交aria2选择性升级。

### 2026-10-04 11:15 - Codex：1.3.10整合与发行启动

- 同工具续作，复读AGENTS/INDEX/STATUS和发布流程，沿用HandShake；git pull --ff-only已最新。用户授权提交推送、选择性整合、1.3.10双源正式发行及流程内本机升级。
- PR8仅aria2相关代码/许可/记录提交5f1c9c0，未带入旧倍率和控制台安装。PR9合并ae94b26无冲突；比较已试用源码，仅aria2源码产物路径自动合并仍用旧变量，改ResolvedArtifactsDirectory恢复试用版本。PR9合并提交保留原分支 ancestry；PR8以选择性移植结案。
- GitHub/ModelScope认证可用，v1.3.10不存在，SDK10.0.400及磁盘空间可用。继续构建/必须发行门禁→提交标签/上传冻结资产→双源哈希回读/故障回退及本机部署，不扩大GPU全矩阵。

### 2026-10-04 11:25 - Codex：1.3.10本地门禁与冻结产物

- Release与插件/CLI版本一致，六类插件检查（宿主契约/DPI/scroll/appearance/tooltips/倍率）、DownloadQueueUi5场景通过；Python16项路径/控制静态检查通过。旧测试仍要求外部宿主Private=false/ExternallyResolved，修正为LakeUI编译包/不带运行库和无宿主Reference，非产品代码故障。
- build/publish0警告0错误；发布门禁5与后端更新6、内层安装/无效目录/回滚、自更新独立组件保留/回滚、最终WiX成功/无效目录/回滚及缓存/临时登记清理通过。ZIP15项，DLL/EXE/aria2/依赖许可hash一致，不含宿主/渲染DLL或外置布局JSON。不重跑完整GPU矩阵。
- 独立后端按上一发行目录逐项SHA256审计UNCHANGED，继续2026.09.30.1。aria2源码下载遇EOF且停滞，终止自有dotnet发布进程，改为存在源码缓存时复用并始终锁定hash；发布脚本复用构建产物再hash，防止重复下载。缓存恢复自已验证41,412,730字节归档，最终hash420e3125…匹配。重新完整构建成功，首次失败日志保留。
- 冻结五项资产hash在Artifacts/.refactor-tmp/release-1.3.10/asset-hashes.json；上传后不重包。接下来提交/推送/标签、GitHub及ModelScope同步、11文件实际hash和双源故障回退、本机正式升级。

### 2026-10-04 11:35 - Codex：1.3.10双源发行与收尾

- Git：main已推送5f1c9c0(aria2选择性)、fb19abe(PR9有祖先关系合并)、9bfba97(release1.3.10)，注释tagv1.3.10同指向9bfba97。PR9自动标记MERGED；PR8因排除其余行为仅关闭，不伪装整包合并，不发送评论。
- GitHub正式latest五资产及逐行分类正文正确；ModelScope隔离上传只含新版本/README/Notes/stable，7项提交、0删除，Models备用EXE同路径--no-cache复用hash。冻结后未重包，旧发行/模型/Backend channel不变。
- 验证：GitHub5/ModelScope5/Models1共11文件实际HTTP200、大小/SHA256与冻结资产一致，两份stable相同；模型96项，无PotPlayer/重复，备用EXE唯一且17,316,043字节。Backend线上2026.09.30.1与两条补丁保持，本地逐项审计UNCHANGED。
- 网络：首次Python下载GitHub资产read-timeout、插件包回退TLS握手EOF；ModelScope六文件当时通过。只重试GitHub失败项，用Windows curl实际下载通过，结果remote-verification.json11/11；插件故障回退先临时进程IPv6关闭重试成功（DNS本无IPv6），随后撤掉该变量在默认环境再次通过。没有关闭TLS验证或修改产品网络逻辑，原失败日志保留。
- 实际更新器：GitHub检查仓库404→ModelScope1.3.10；ModelScope包数据集404→GitHub1.3.10包且hash通过。夹具在项目Artifacts，不改真实配置。最终六类UI、队列5场景、Python16项、release5/backend6、内外层安装回滚/缓存清理与自更新通过；未重复GPU全矩阵，用户此前实际功能反馈合理。
- 本机：确认宿主/CLI退出，备份`C:/Codex Program/3fui plugin/Artifacts/.refactor-tmp/backup-before-release-1.3.10-20261004-112800`后正式--apply-update返回UPDATE_COMPLETE|1.3.10；显式补齐aria2/许可，EXE/DLL/aria2hash匹配、插件配置及models/User/model-catalog.json保持。未自动启动宿主，版本记录/中文进度/审核报告更新。
- 证据：Artifacts/.refactor-tmp/release-1.3.10中的asset-hashes、github-release、remote-verification、remote-models、remote-backend-channel、local-deployment、build-release、门禁/UI日志及updater-probe。长期TODO保持，不扩大本轮任务。完成收尾文档提交推送后核对干净工作树。

### 2026-10-04 19:21 - Codex：解码与AVV3倍率反馈核查

- 新会话，使用HandShake，读取AGENTS/INDEX/STATUS，git pull --ff-only已最新，起始main=0664186、工作树干净。
- 核查：cli/Program.cs BuildBackendArgs将原视频路径与FFmpeg路径传给RVE；部署后端src/FFmpegBuffers.py与项目Artifacts/model-audit/runtime副本SHA256一致（a8077454…），FFmpeg读取命令无hwaccel，CPU解码为rawvideo并通过stdout供模型使用。分段桥同样使用无hwaccel的FFmpeg解码管道，不要求预先转码。
- RTX与RVE分开：归档记录2026-09-14已对宽<320或高<240走软解/上传D3D11且边界专项通过，但本轮未检查sidecar完整源码或复现老视频，不能推断所有编码通用软解已支持。需用户失败后端、输入编码和错误日志再定位。
- AVV3：cli/model-capabilities.json明确NCNN 2/3/4x三个条目，PTH realesr-animevideov3为4x；DetectScale优先能力清单/图结构/检测，固定模型目标倍率通过OutputScale.Encoder在编码前Lanczos缩放。本地Compact实现由末层权重形状推导PixelShuffle倍率；改名不改变该PTH结构。用户旧版仅改后缀的行为尚未复现，不能据此否定其性能反馈。
- 下一步：待用户提供AVV3文件格式/模型名、旧新版本、软解失败时后端/日志，区分原生2x识别问题与4x后缩放性能问题，再形成定向实现方案；不恢复全局文件名覆盖权重倍率。
- 验证仅源码检查/部署后端文件hash核对，未运行GPU/性能测试，不宣称速度下降原因已确证。更新STATUS和中文进度，版本记录不变；没有提交/推送/部署/发布。本轮只新增两份记录修改，建议切换工具前考虑Git提交。

### 2026-10-04 19:33 - Codex：TRT图内缩放与旧编码兼容性核查

- 同工具继续HandShake，复读STATUS快照/最近日志，沿用AGENTS/INDEX；git pull --ff-only已最新，main=0664186，保留上一轮两份未提交记录。
- 用户澄清AVV3为TRT。核查v1.3.8 DetectScale文件名倍率解析、EnsureTensorRtEngine的outputScale参数以及现版模型检测/OutputScale.Encoder。部署convert_tensorrt.py与项目副本SHA256一致（db4d1187…），FinalOutputScale明确将模型输出用F.interpolate bicubic缩放后再导出；目标2x/3x的Engine可由同一原生4x权重构建，不是内嵌三套原生权重。
- 性能解释：旧版改后缀可将2x传入转换脚本、生成GPU图内缩放的2x输出Engine；新版目标倍率与原生倍率分离后，固定4x权重默认生成4x Engine，再在FFmpeg Lanczos缩小，向CPU/编码管道输出4x帧，像素数为2x输出的4倍。该变化具有明确源码依据，尚未用用户旧新参数计时，不宣称模型卷积计算量变为4倍或性能根因已实测锁定。普通RVE覆盖倍率为CPU OpenCV INTER_AREA缩小；TRT转换特例不同，纠正中间GPU缩放泛化推测。
- 在线主源：Real-ESRGAN官方inference_realesrgan.py明确AVV3 upscale=4；FFmpeg n7.1 allcodecs.c有RV10/20/30/40，allformats.c有RM解复用。实际本机兼容FFmpeg -decoders/-demuxers列出RM、RV10–40、MPEG1/2/4、WMV1/2/3及Cook。宿主Settings工作目录为空导致首次枚举命令失败，随后显式使用已知后备FFmpeg，未修改设置。
- 定向样本：从https://samples.ffmpeg.org/real/VC-RV40/spygames-2MB.rmvb下载，45秒超时仅887800/2097152字节前缀；保留证据、不当完整文件。前缀ffprobe为rv40/yuv420p/576x320；FFmpeg成功解4帧rgb24共2211840字节，等于576*320*3*4；部署Python OpenCV打开/首帧成功、fps23.9760437、报告帧数174722，不能作为实际完整帧数。结果Artifacts/feedback-decode-audit/result.json，未进入Git。
- 兼容性：模型接收RGB像素/张量而非RMVB压缩码流，编码支持取决于解码器。RVE RenderVideo实际使用OpenCVInfo读尺寸/fps/帧数，VideoInfo/RenderVideo部署文件hash与项目副本一致；老编码可能在此先失败或进度异常。QuadGridForm IsVideoFile和文件筛选漏.rm/.rmvb，SetVideo明确拒绝，因此该入口存在独立限制。没有用户原片，不能据此认定其具体报错原因。
- 下一步方案：保留原生4x元数据，对TRT低倍率输出恢复显式目标倍率的图内缩放及按实际输出倍率缓存；兼顾分块、组合补帧和画质算法差异，不恢复全局改名倍率覆盖。老视频优先补入口扩展名并替换OpenCV元数据依赖为可靠FFmpeg探测；用用户原片日志验证。当前用户要求调查，未实施/发布/部署/改版本。
- 记录：STATUS快照/待办及中文进度更新；验证仅上述源码/hash/4帧解码，未运行GPU矩阵/速度对比。本轮两份记录未提交，git diff --check通过，工作树非干净；建议考虑提交后切换工具。

### 2026-10-04 19:37 - Codex：其他模型倍率风险扩展审计

- 用户担心其他模型同类问题，同工具沿用HandShake/AGENTS/INDEX，复读STATUS快照和最近日志；git pull --ff-only已最新，保留两份记录修改，main=0664186。
- 全清单机器统计98项，其中TRT41项=4x11/2x28/1x2。检查普通视频、图片、同后端/跨后端组合、分段、FlashVSR及RTX的入口和缩放位置；新增docs/model-output-scale-path-audit.md，列出全部41项TRT候选范围和条件。
- 确认低目标倍率引擎构建/编码后缩放为通用路径，并非AVV3特判；TRT图片同类。先超后补目标只在编码时生效可导致补帧仍按原生高尺寸运行；需同步帧/预览/补帧缓存及分块拼接。FlashVSR声明2/4x已有直接推理选择；其他后端与TRT图内缩放回归区分，未宣称全部模型实际变慢。
- 下一步为统一TRT原生/Engine输出/目标倍率管理、缓存隔离和视频图片同步，涵盖分块/组合补帧及算法差异，不做AVV3名称补丁。用户本轮为风险核查，未实施产品代码修复，不改版本或发布/部署。
- 验证：清单JSON读取与逐项统计、源码路径核对及git diff --check；未进行GPU矩阵/逐模型性能测试。本轮报告与两份记录未提交，工作树非干净，建议考虑提交后切换工具。

### 2026-10-04 19:40 - Codex：CUDA/NCNN/ONNX及时序后端倍率核查

- 用户要求范围不限TRT，同工具沿用HandShake，复读STATUS/前序审计，git pull --ff-only已最新，保留已有三份文档修改，main=0664186。
- 逐后端统计CUDA47(1x2/2x33/4x12)、NCNN21(1x2/2x13/3x1/4x5)、ONNX28(1x2/2x23/4x3)、FlashVSR1、BasicVSR++1；声明可重叠，不作为额外唯一模型总量。
- 核对v1.3.8覆盖倍率参数、部署RenderVideo/Util普通CPU INTER_AREA缩放，以及主线目标只进FFmpeg滤镜，确认其他普通后端也存在位置/算法变化和原生高尺寸管道量。GPU→CPU是否增加须区分：普通旧路径也先回CPU，TRT旧版图内缩放单独支持；未泛化为全部旧版GPU缩放。
- 核对FlashVSR dispatcher将override scale传给runner并传node.main，2/4x为直接推理；其他目标仍后缩放。BasicVSR++根据is_low_res_input确定4/1x，原生片段numpy输出后进入RawVideoWriter，官方4x低目标须后缩放。
- 核对同后端先超后补按upscaleTimes初始化并在模型结果后执行override尺寸，跨后端先超后补中间视频无目标滤镜，当前低目标只最终编码生效，可增加补帧面积；先补后超不同。图片通用Pillow后缩放、时序桥原生输出也核查。
- 更新审计报告全后端表与统一方案；修复范围扩大为模型原生倍率、处理链帧尺寸、目标尺寸统一管理，各后端在后续处理前缩放一次，尽可能GPU侧，否则至少减少管道量；保留真实多倍率和算法差异，不只修TRT。
- 本轮源码审计/JSON统计，未改产品或运行GPU/性能测试；STATUS和中文进度已更新，git diff --check通过。报告与两份记录未提交，工作树非干净，建议考虑提交后切换工具。

### 2026-10-04 19:47 - Codex：MPEG-4 Visual/FMP4实际解码对照

- 用户提供失败源编码MPEG-4 Visual/XviD/DivX/FMP4，同工具沿用HandShake及AGENTS/INDEX；复读STATUS最新状态/日志，git pull --ff-only已最新，main=0664186，保留前序文档修改。
- 三个4帧640x360合成样本，FFmpeg mpeg4+FMP4/XVID/DIVX FourCC、yuv420p。部署后备FFmpeg和实际宿主FFmpeg8.1.1软解均成功，各RGB24字节2764800，OpenCV均正常640x360/24fps/4帧并首帧成功；不是用户原片或全部XviD特性矩阵。
- 实际安装CLI1.3.10：FMP4640x360普通NCNN AVV3-2x成功，输出1280x720/4帧；同源RTX VSR2x处理0帧、退出1、decoder send packet Invalid argument。192x128 FMP4低尺寸RTX成功，输出384x256/4帧。首次NCNN后端已完成渲染、CLI对既有Vulkan退出阶段异常有提示，未将其误认成此次解码失败，最终输出帧数完整。
- 读取对应已发行sidecar源码c83df0f：回退仅width<320或height<240，普通尺寸choose_d3d11_format无D3D11格式时返回NONE，没有编码能力回退。在线主源与本机对照支持RTX路由问题；用户失败后端尚未确认，已询问是否RTX/HDR及错误日志，不把样本复现直接等同用户原片。
- 网络：raw源码下载502，用gh contents API获取base64源码副本成功，未更改远端。诊断捕获CLI含混合控制台编码，保存UTF-8日志；关键英文错误/JSON与输出探测可读，不据乱码推断业务失败。
- 来源/证据：docs/mpeg4-visual-decode-audit.md；Artifacts/feedback-decode-audit的源码副本、mpeg4-decode-results.json、mpeg4-pipeline-results.json、三项实际处理日志与输出；产物不入Git。直接FFmpeg/模型验证与CLI输出均使用项目Artifacts，不修改用户配置或视频；CLI自身沿用已安装运行日志机制。
- 方案：独立RTX runtime按解码器硬解能力选择软解/上传，不仅按尺寸；初始化失败需明确重开软件解码边界，像素格式转换范围另检查。普通后端有问题则先看原片/日志而非添加模型编码限制。
- STATUS/中文进度和新增报告已更新；无产品修改、版本/发行/部署，不重跑完整模型矩阵。git diff --check通过，当前四份文档未提交，工作树非干净，建议考虑Git提交后切换工具。


### 2026-10-04 21:21 - Codex：模型结果端尺寸与RTX软解回退实施、实机验收

- 同工具继续HandShake，已复读AGENTS/INDEX/STATUS/skill，git pull --ff-only已最新，main=0664186；保留前序审计和未提交改动。用户明确授权执行修复，随后要求Lanczos尽可能留GPU。未请求重复批准，不扩展到发布或真实安装部署。
- 模型链：Program.cs把低目标输出传给TRT Engine构建/缓存，图片同步；普通模型统一走rve-ordered包装器，在结果进入插帧/预览/写队列前落实尺寸；独立精度对齐保留。新增rve_output_scale.py原设备Lanczos4，逐瓣累加限制临时显存；NCNN/ONNX的CPU输出用cv2 Lanczos4。Flash/Basic runner以内嵌脚本随CLI同步，Flash2/4x真实推理保持，Basic在回CPU前缩放。OutputScale.Encoder保留编码端最终尺寸兜底支持用户滤镜。
- 先补后超修复转场重复Frame共享导致原地改写，逐帧clone并按生成器顺序处理；新增共享帧回归。模型原生能力清单/权重不变，分段模式不套普通-output-scale。Flash原有CPU分块合并、NCNN/ONNX原生回传没有伪称消除。
- RTX：Artifacts/rtx-backend-fix中cpp枚举AVCodecHWConfig，硬解初始化或首帧失败重开软解；保留首帧探测所有流packet重放，软件帧转NV12/P010上传D3D11；补常见平面422/444/高位深。完整CLI最后发现双显卡capabilities探测默认集显误判，已对RTX/NVENC探测优先选择NVIDIA，与实际处理一致。可审查两文件diff存release/patches/rtx-video-decode-fallback.patch，reverse apply --check通过，README注明rve-patches/c83df0f。
- 验证：solution Release build/publish0警告0错误；GPU Lanczos2项（含4种目标尺寸、FP16设备/常量）通过，9项顺序/精度/错误退出测试通过（错误夹具traceback为预期），ModelMetadata参数/最终滤镜验证通过。RTX已有16项FfmpegTranscodePipeline单测通过。Python脚本语法编译通过，git diff --check通过。
- 实机模型：verify_model_catalog_runtime.py --scale-fix-only共17场景记录通过，六后端/图像/两顺序/跨后端/2x Engine；追加TRT32分块2x及目标6x、最终两顺序、完整RTX CLI共5项通过。测试先把2倍RIFE输出误预期8帧，源码与实际对照是4源帧+3间隙=7帧，已改断言，不改产品尾帧语义。新断言检查精确帧数。
- RTX新构建5种输入通过：FMP4 640x360、H264 high10/444/低尺寸软解上传；普通H264保持D3D11VA。输出均4帧、音频帧数不丢；能力JSON VSR/TrueHDR/H264NVENC/HEVCMain10为true（3060不支持AV1 NVENC）。最终CLI原调查FMP4输出1280x720/4帧成功。证据Artifacts/rtx-decode-fix-verification及model-audit/verification。不是所有历史XviD/DivX变体或用户原片验收。
- GPU缩放单步测速：3060 Laptop 4K FP16→1080p预热3/测10次平均11.793ms，峰值分配314154496字节，FP16相对CPU FP32最大误差0.0004884；只测缩放，未承诺整链提速比例或恢复用户旧版全部速度。Lanczos4不等同FFmpeg/Pillow参数/抗锯齿逐像素结果。
- 交付：Artifacts/model-fix-build内CLI、插件ZIP、安装器及rtx-video-runtime.zip，hash清单model-rtx-fix-assets.json。RTX源码补丁含在组件ZIP，相关报告更新；版本仍1.3.10，版本迭代记录不变。无提交/推送/部署/发布，实际安装保持原样。完成本轮授权修复，后续发布或部署再沿用这些可审查产物；建议考虑Git提交。


### 2026-10-04 21:30 - Codex：按用户授权部署3FUI试用

- 同工具续做，已复读AGENTS/INDEX/STATUS/HandShake启动规则；git pull --ff-only已最新，main=0664186，保留已有源码/测试/文档未提交改动。用户明确要求部署，无需另行确认。
- 本机进程检查：部署前后均未发现FFmpegFreeUI/3FUI/videoenhancer/vsr_backend运行。实际Plugin目录 C:/Program portable/3FUI/3FUI/Plugin，python/backend为实际目录。候选4资产逐项SHA256匹配model-rtx-fix-assets.json，手动ZIP内CLI与候选EXE一致。
- 备份：C:\Codex Program\3fui plugin\Artifacts\.refactor-tmp\backup-before-model-rtx-fix-20261004-212715。保存16项目标部署前文件及用户配置/模型清单/下载组件，deployment-before.json记录原hash和原不存在文件。项目内deploy-local.py只写明确Plugin目录内目标，未删除/搬动原目录。
- 部署：ZIP中的CLI及plugin/videoenhancer.3fui.dll；独立RTX包中的runtime EXE/DLL（DLL既有hash相同）；image/Flash/Basic/尺寸模块及1.3.10 embedded-tools下ordered/尺寸模块。16项目标hash匹配，用户videoenhancer.plugin.json、models/User/model-catalog.json、aria2-next和7za hash不变，权重不修改，未自动启动宿主。
- 验证：部署CLI -h为1.3.10；使用已部署CLI和RTX组件对项目FMP4 640x360样本运行2x、FFV1最终编码，成功输出1280x720、完整4帧。日志deployment-rtx-smoke.log、输出及local-deployment.json在Artifacts/model-fix-build；部署后再次逐项hash和保护文件核对通过。不重跑六后端GPU矩阵。
- 状态：本机试用已落实，等待用户从3FUI测试实际素材。项目/Backend远端版本和发布资产不变，无push/发布；STATUS、中文进度和两份审计的部署说明同步。工作树非干净、改动未提交，建议测试反馈后考虑Git提交。


### 2026-10-04 21:47 - Codex：AVV3官方倍率与NCNN图结构再核对

- 用户询问官方是否没有原生2x可选。沿用HandShake/当前部署状态，git pull --ff-only已最新、工作树保留既有未提交改动。仅查源和文档，不重跑GPU或修改部署。
- 在线主源：Real-ESRGAN docs/anime_video_model.md标X4（可用于1/2/3x）；inference_realesrgan.py的AVV3明确upscale4/netscale4；utils.py的outscale不同则cv2.INTER_LANCZOS4。确认官方这份PTH为4x网络+输出缩放；项目TRT GPU双三次不是官方具体算法指定。
- 实际读取项目隔离模型2x/3x/4x.param尾部：2/3x均Conv48通道、PixelShuffle4、Nearest残差4x相加后Interp0.5/0.75，4x无末端Interp。纠正先前把NCNN2/3x输出图称为原生2/3x网络的说法；官方NCNN README及src/main.cpp仅证明2/3/4x输出模型选择。没有证据把同一4x权重改后缀变成独立2x训练网络。
- 审计报告新增官方来源和图结构说明，STATUS快照/TODO与中文进度同步。当前模型图输出倍率检测及已部署TRT低倍率修复仍有效；新增术语复核TODO，不擅自改产品行为。无版本/发布/部署变更，无提交/推送；建议试用反馈后考虑Git提交。


### 2026-10-04 22:12 — Codex继续：1.3.11发行门禁与RTX组件更新入口

- 2026-10-04 22:12：用户已授权发布1.3.11，覆盖之前仅本机试用限制。版本源与分类说明已更新；补RTX安装版本标记及下载页“可更新”入口，旧用户升级本体后刷新列表即可下载覆盖组件。RTX独立版本2026.10.04.1，源提交6afb9a8。发行五资产已冻结，本地publish/安装与回滚/自更新/Burn/队列/宿主/滚动/Python11项/组件状态4场景通过；Python独立归档仍2026.09.30.1，29,709文件审计UNCHANGED，尺寸脚本作为CLI内嵌资源同步，不上传新Python包。即将提交推送和发布双源，远端回读及本机正式升级尚待完成。

- 修改：两版本源、release-notes.txt、DownloadInstallStatus.vb、ModelDownloadPage.vb、ModelDownloadManager.cs；保留本轮全后端/RTX修复。旧版无标记视作可更新，仅成功校验解压后记录版本；pending继续阻止误判。
- 验证：Artifacts/release-1.3.11内package/burn/release-gates/backend-updater/queue/queue-ui/host-runtime/scroll/python日志；组件状态probe通过旧无标记/旧版本/新版本/pending四场景。既有真实GPU和RTX五输入结果沿用，不重复全矩阵。
- Git：main同步0664186，工作树仅本轮预期修改；准备发行提交及标签。下一步上传RTX及本体双源、实际下载校验和本机正式更新。


### 2026-10-04 22:19 — Codex：1.3.11正式发行收尾

- 2026-10-04 22:19：**1.3.11正式发布完成**：[GitHub v1.3.11](https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.3.11)、ModelScope Releases及Models备用EXE同步；源码/标签7ffeea2。RTX2026.10.04.1同步Models，源码6afb9a8/tag已推送。11本体远端实际下载hash+RTX归档hash+最新包筛选通过，双源故障回退通过；真实CLI覆盖旧RTX并记录版本通过。本机正式升级1.3.11及RTX，配置/用户清单/aria2/7zip保持，宿主未启动。用户新增要求：其他组件也须更新识别，随后独立实现，不修改已发布1.3.11资产。

- 本机证据Artifacts/release-1.3.11/local-deployment.json，备份C:\Codex Program\3fui plugin\Artifacts\.refactor-tmp\backup-before-release-1.3.11-20261004-221638。远端与升级证据verify-remote.log/remote-verification.json/remote-rtx.json/fallback-probe.log/rtx-upgrade.log/local-rtx-update.log。
- PythonBackend仍2026.09.30.1/channel历史2条补丁；GPU和RTX既有验证沿用。首个远端校验使用便携Python缺truststore，切换本机发布Python后11项通过。
- Git：源码7ffeea2、v1.3.11及RTX6afb9a8/标签已推送；本条文档收尾提交后继续用户组件更新需求。


### 2026-10-04 22:28 — Codex：通用组件更新识别及同版本覆盖授权

- 2026-10-04 22:28：用户“这些做完后覆盖11”明确授权同版本修订1.3.11，取代临时1.3.12开发分流，版本源已恢复1.3.11。通用Bin组件SHA256安装标记、旧安装版本待核验、同路径旧完整包/旧续传缓存失效已实现。组件状态22场景、真实下载/标记及旧缓存替换通过；0警告0错误。先前1.3.11五资产留存Artifacts/release-1.3.11-before-component，WiX已clean避免同版本载荷缓存；修订发行构建/门禁进行中，随后覆盖源码标签/GitHub/MS及本机。RTX独立包仍2026.10.04.1，不覆盖其权重/运行库。

- 修改DownloadInstallStatus/ModelDownloadPage/ModelDownloadManager：CLI列表包含sha256；组件只有核心文件+对应归档hash标记才认作最新，兼容初版1.3.11的RTX日期标记。失败/pending继续不认完成。旧组件无hash记录显示版本待核验，同路径hash改变显示可更新。下载前移除不同内容的完整旧包及旧身份续传缓存，当前身份继续断点。
- 验证release/tests/ComponentInstallStatus/Probe.vbproj：4组件各5状态+RTX两兼容状态，共22场景；真实CLI归档hash标记和旧缓存替换通过。初次在未部署aria2的build目录下载报缺依赖，复制项目内测试所需便携aria2后通过，不修改安装目录。
- 本体原版发布结果保留；本轮修订用户明确授权覆盖同版本，安装初版1.3.11的用户需安装器/ZIP手动覆盖，SemVer自动更新不触发。源码尚未提交修订。


### 2026-10-04 23:01 — Codex：暂停发行，复现并修复RTX编码填充黑边

- 2026-10-04 23:01：**RTX黑边已构造复现并完成本地修复验证，未部署/发布。**342×258可见画面/384×288编码画布的合法crop样本，原组件4x输出右/底黑边283274像素，2x也复现70646像素；源片正常解码无黑边。根因D3D11源矩形禁用，采样隐藏编码填充；硬解需显式可见矩形+crop偏移，软解保留并完整应用crop避免对齐残边。修复后五裁剪/非对齐输入黑像素0，既有五解码及16C++测试通过。反馈原片未知，不能断言完全同根因。报告docs/rtx-black-border-audit.md；候选RTX hash04fd467035699b97022ef955d4e593c2fb37297ca03bc011dc8b48dcc4fca83f。

- 用户补充老视频可能非标准尺寸，暂无原片参数。先10普通/非标准/8K/非方形像素输入无新增黑边，再构造合法SPS crop复现；完整CLI普通342×258无黑边，定位落在sidecar处理区域。首个CLI探针带-y触发-y/-n冲突，移除诊断命令-y后通过，未将无关参数问题扩展为产品修复。
- 源码Artifacts/rtx-backend-fix基于6afb9a8，修改ffmpeg_transcode_pipeline.cpp；主仓可审查patch release/patches/rtx-video-visible-rect.patch及验证cli/tests/verify_rtx_visible_rect.py、定位报告。保留原解码回退patch，不改已发布RTX2026.10.04.1。候选仅Artifacts/rtx-border-audit/runtime；修复首版左/上软解残10像素，通过禁用解码器自动crop并在CPU侧明确UNALIGNED应用后解决，最终五场景0黑像素。
- 组件SHA补充：DownloadInstallStatus.vb有远端hash时不接受仅日期标记，避免同日换RTX包漏更新；对应ComponentInstallStatus验证改为23场景。补丁逆向apply --check及git diff --check通过。
- 发行真实状态：9989899/v1.3.11修订GitHub资产已覆盖；gh release edit短SHA被422拒绝，改完整SHA后成功；ModelScope Releases与Models备用EXE均上传完成。用户暂停到达时上传已结束，暂停后无新的发布/部署。修订远端回读及本机覆盖未完成。当前本机仍初版1.3.11+原RTX2026.10.04.1（非本轮黑边候选）。
- Git：main HEAD9989899已同步，当前DownloadInstallStatus/组件测试/patch README与本轮新报告/黑边验证/patch未提交；RTX源码独立工作树也未提交。建议将诊断与修复提交后再恢复发行，不继续挪动已发布标签或覆盖远端直到用户恢复。

### 2026-10-04 23:49 Codex 同工具续接：老视频 RTX 再排查

- 启动遵循 AGENTS/HandShake：读取 INDEX、STATUS 和技能；主线 git pull 已同步，HEAD9989899，保留上一轮未提交更改。当前本机环境沿用已核验 MSVC/CMake/RTX SDK/FFmpeg 与便携 Python，执行限定项目产物目录。
- 源码修改：Artifacts/rtx-backend-fix/backend/src/video/ffmpeg/ffmpeg_transcode_pipeline.cpp 及 backend/tests/unit/ffmpeg_transcode_pipeline_tests.cpp；新增可提交镜像 release/patches/rtx-video-legacy-upload.patch、cli/tests/verify_rtx_legacy_decode.py、docs/rtx-legacy-decode-audit.md；README 补应用基准与不叠加说明。
- 对照复现：MPEG-4 343×259 为奇数尺寸上传失败；BGR24/灰度为未支持帧格式。改偶数内部纹理、保持GPU可见矩形，补整数RGB/PAL/灰度/打包YUV转换，不新增DLL。转换函数供定向单元验证调用。
- 命令与验证：cmake --build Artifacts/rtx-backend-fix/build --config Release -j6；19 C++单元通过；verify_rtx_legacy_decode.py 11样本通过；verify_rtx_decode_fallback.py 五样本、verify_rtx_visible_rect.py 五样本通过；CLI奇数MPEG4 4x输出1372×1036/4帧通过。日志在 Artifacts/rtx-legacy-audit。前期常量指针/内部链接构建错误已修正；最终构建及回归通过。
- TODO：原用户反馈无法确诊，待其组件更新情况/失败代码；恢复发行后打包独立RTX并验证下载更新、远端hash及本机安装。此前发布暂停保持，不覆盖当前安装或远端2026.10.04.1；新修复仅隔离runtime。
- Git：主线9989899及独立源码6afb9a8均有未提交改动，未推送；主线含此前黑边/同日期SHA补充，本轮保留。建议在继续或切换工具前提交源码与记录。

### 2026-10-05 00:00 Codex：1.3.12发行授权与准备

- 用户明确发布1.3.12，解除暂停；读取HandShake/AGENTS/INDEX/STATUS，主仓及RTX git pull最新，保留预期修改。两版本源改1.3.12，分类说明与README组件路径同步。发行步骤：冻结RTX和本体、门禁、提交标签/双源上传、远端hash及旧安装更新验证；不重跑全模型GPU矩阵。

### 2026-10-05 00:03 1.3.12候选冻结

- build/publish、安装/回滚、自更新通过；组件23场景、队列及UI、Python11项通过，Python后端逐文件UNCHANGED。Burn/host/scroll及发布门禁执行中。RTX源码2db5b02/标签videoenhancer-runtime-2026.10.04.2已本地提交；归档c7d44d8f59f866b0f236b0bea46efe9e34e810a7aad5b300d77ebe04219f9064，EXE690b0801859eb625fb32b7706d378046777c6fe5363433983eac522413396983，包内其他运行库保持。
- 本体五资产冻结于release/dist/modelscope/releases/1.3.12及stable.json；仅当前版本上传目录Artifacts/release-1.3.12/modelscope-publish，SHA清单asset-hashes.json。准备提交主线/标签，全部门禁通过后上传双源与RTX，实际下载hash和旧组件更新验收。

### 2026-10-05 00:12 Codex：1.3.12正式发行收尾

- 本体源码1b442ea/v1.3.12、RTX源码2db5b02/videoenhancer-runtime-2026.10.04.2均已提交推送；GitHub五资产/分类正文、ModelScope Releases当前版本五资产+stable/README、Models备用EXE及RTX独立包同步。不修改Python后端channel/模型权重，不覆盖1.3.11标签。
- 检查：build/publish0警告0错误；安装/自更新/回滚及Burn清理通过；组件23、队列5/UI5、host/scroll、Python11、release门禁5/backend updater6通过；前轮已通过RTX11老视频+五解码+五黑边+19C++验证沿用。Python后端逐文件审计UNCHANGED。
- 远端实际下载：五本体资产双源+Models备用EXE共11项SHA/大小一致，RTX包22777585字节/hash一致；GitHub发布正文、稳定清单和Backend历史两补丁保持核对通过。故障注入验证GitHub版本检查失败→ModelScope及ModelScope下载失败→GitHub通过。
- 本机更新：宿主/任务退出检查后备份，正式--apply-update安装1.3.12，真实--download-model覆盖旧RTX并写新归档SHA标记，配置/用户模型清单/aria2/7zip哈希不变。记录local-deployment.json、备份Artifacts/.refactor-tmp/backup-before-release-1.3.12-20261005-000807；模型列表仅一个最新RTX且SHA正确、单备用EXE、无PotPlayer。未启动宿主。
- 安装后RTX完整CLI MPEG4 343×259做4x输出1372×1036/4帧成功（installed-odd-4x.log/json）；首个探针误写样本文件名，纠正为mpeg4-odd.avi后通过，无产品额外修改。
- 证据：Artifacts/release-1.3.12/asset-hashes.json、verify-remote.log/remote-verification.json/remote-rtx.json、fallback-probe.log、local-update.log/local-rtx-update.log/model-list.json；新补丁保留可审查来源。反馈原片/日志仍未知，不宣称所有老视频均保证可用。
- Git：发布源码和标签已同步，主线及RTX工作树在收尾记录前干净；本条记录提交推送后复核。建议切换设备/工具前维持当前已提交状态。

### 2026-10-05 15:08 Codex：许可证与原生组件整改启动

- 启动读取 AGENTS.md、docs/codex/INDEX.md、STATUS.md；跨设备续接。Git 同步及权限已核查，保留 main，为用户指定四项建立功能分支，无已有用户改动。
- 发现 README 仍称 SharpCompress/aria2 2.5.6；实际 aria2 2.8.3 已独立安装并已有 GPL/源码资产。FFF Native API 11 当前 DLL 以 Base64 内嵌且缺依赖完整声明。官方最新 API 16 不兼容，选择固定 2026.8.20/API 11，构建读取发布容器而不执行播放器。
- 用户明确确认 LakeUI 赞助许可证已取得；采用该授权，不篡改上游 GPL 文本，不在仓库存私密编号。RVE 上游为 AGPL-3.0，Python 集成与可选运行库须单列许可，不能一概按项目 MIT。
- 下一步：独立 DLL/许可/源码获取与打包、7za 预检/解压/创建、定向回归、PR。当前未提交，建议阶段完成后考虑 git commit。

### 2026-10-05 15:15 Codex：RTX rawvideo/MP4-only 错误来源核查

- 新会话按HandShake读取AGENTS、INDEX、STATUS与技能；git pull --ff-only已最新，main f261e37，启动工作树干净。
- 用户提供错误完整文本，检索当前CLI/独立RTX源码和git log -S/git show：旧job_types.h在output.container非mp4时返回unsupported_container及该英文原文；ea16ce4已删除，c83df0f加入framePipePath，已发布RTX源码2db5b02含管道支持。CLI Program.cs主动传rawvideo和命名管道，由宿主FFmpeg最终编码。该错误发生于任务创建校验，不能归因输入MPEG-4解码或VSR驱动。
- 结论：错误证据指向旧组件与新CLI不匹配；用户实际加载路径/EXE hash未取得，不宣称已在用户设备确认或修复。建议插件1.3.12+下载页刷新并更新RTX组件；若仍失败核对FindBackend两候选，顶层旧EXE优先于runtime内EXE，不能只凭日期包名确认更新。
- 验证：核对既有Artifacts/release-1.3.12/installed-odd-4x.log，正式安装CLI+RTX此前已完成4帧rawvideo管道→宿主FFmpeg输出。未重复GPU测试，未修改产品代码/版本/安装/远端。命令含rg/git log/git show及UTF-8读取；git diff --check核对记录。
- 更新STATUS当前快照及中文工作进度。待用户更新反馈，必要时取实际加载路径/hash。收尾仅两记录未提交，工作树非干净，建议考虑Git提交后继续或切换工具。

### 2026-10-05 17:51 Codex：许可/独立原生组件/源码分包实施与回归

- 延续启动已读取的 AGENTS、INDEX、STATUS；初始 git pull --ff-only 成功且工作树干净，创建功能分支。现复核 Git 状态及上游 main=f261e37。用户 LakeUI 赞助授权和源码/二进制分包要求已落实，无需再次确认。
- 代码：删除 EmbeddedFffNativePayload.vb、ManagedArchiveExtractor.cs 和 SharpCompress 依赖/许可；增加 FffNativeRuntime.vb、共享 ThirdParty.props 与 acquire-fff-native.ps1，构建只解析官方容器白名单 DLL 并校验哈希，实际 API 11 固定 FFF 2026.8.19（8.20 实际为 API 12）。DLL 位于 bin/fff-native-11，保留 LGPL 用户替换能力。
- NativeSevenZipExtractor.cs 统一清单/解压/7z 创建，覆盖压缩 TAR、Unicode、多线程进度、取消、CRC失败；写盘前拒绝越界/Windows特殊路径/符号硬链接/重解析点/加密/冲突。支持列表与帮助统一，不再宣称支持 RAR。
- 分发与许可：csproj、create-source-package.ps1、build-modelscope-release.ps1 生成/版本化独立源码 ZIP，运行 EXE/二进制 ZIP/安装器不带源码归档；保留必要 Python 运行资源、许可和源码说明。补 FFF 所有动态依赖许可、FriBidi/vcpkg 原始源码与补丁、LakeUI 赞助来源、RVE AGPL-3.0-only、WiX MS-RL/OSMFEULA及完整对应源码、实际 .NET pack 许可。修改 LICENSE-SCOPE、README/手动说明/发布流程/第三方审计，旧安装 RTF 声明也移除 SharpCompress。
- 下载：测试发现 aria2-next 默认 SQLite 状态在当前环境写入受限、HTTP下载成功后 BT 公网监听拖住退出。使用独立插件 cache state-dir、关闭用户全局配置；仅 HTTP/HTTPS 分支绑定 loopback并关闭 DHT/LPD/端口映射，不改官方 GPL 二进制。真实公共 ModelScope HTTPS 成功且哈希一致。
- 验证：归档 40、打包 110、下载 8、后端事务 6、发布门禁 5 项通过；安装、真实内层载荷、自更新/回滚通过；上一轮 publish 0 警告/0 错误。私有下载仅模拟服务协议验收，宿主/GPU播放未测。已发布 1.3.12 aria2 源码资产实检包含 third_party 与上游构建脚本，可据方案 B 核查 issue #6。
- 环境与修正：UTF-8 原编码/BOM 保留；.NET10.0.401/runtime10.0.12，测试解释器仅 Artifacts/python-tests。.NET 许可生成目录改入 cli/obj，清除本轮误生成的 cli/third-party/dotnet 三文件。所有缓存/夹具/发布候选保持忽略，不保存私密凭据。
- 下一步：最终 publish 与包检查，提交推送并创建 PR，评论核查结果和按证据关闭 issue #6，再提交收尾记录。未改版本、发布或部署；建议阶段完成后考虑 git commit，本轮已由用户授权直接提交。

### 2026-10-05 17:55 Codex：最终包检查与提交准备

- 最新全 solution publish 成功（0 警告/0 错误），独立源码包生成；最新 test-third-party-package.ps1 110 项全部通过，真实 FFF API 11、内层安装与手动 ZIP 每个 core 文件哈希一致。
- 修正 .NET 许可目录早期 MSBuild 属性为空导致的源码目录生成问题，改为绝对 cli/obj/third-party/dotnet/Release/win-x64；构建复核无 cli/third-party/dotnet。旧 InstallerNotice.rtf 移除 SharpCompress，明确 MIT 的 C#/VB 范围。README 产物列表加入独立源码 ZIP。
- .gitattributes 对固定校验的 FFF 许可原文禁用换行转换，并把该文件纳入源码包，避免 Windows 新检出后 SHA256 不一致。未改变上游许可原文字节。
- 状态与中文进度已更新，版本不变。下一步提交推送/PR/issue核查收尾；建议继续前考虑 Git 提交，本轮已获用户直接提交授权。

### 2026-10-05 18:04 Codex：PR #10 与 issue #6 核查关闭收尾

- Git：git diff --cached --check通过，源码提交649aeb98691472ea2404b7f27b82bde703951ce2已推送至 SteveYu000 fork 的 fix/dependency-licenses-native-archives。十份固定哈希上游许可经暂存和 core.autocrlf=true 实际检出后 SHA256 均一致；两份上游法律文本原有末尾空白依属性保留。源码 ZIP 更新至183项，与二进制分离。
- PR：gh pr create --repo maxzrb/VideoEnhancer --base main --head SteveYu000:fix/dependency-licenses-native-archives --body-file 创建 https://github.com/maxzrb/VideoEnhancer/pull/10；回读 OPEN、非草稿、MERGEABLE、head=649aeb9，无托管CI检查。正文记录许可证边界、LakeUI已获赞助授权、独立DLL/API11、7za/RAR限制、源包分离、各项回归与私有认证/GPU验收边界。
- issue #6：实核当前主线及已发布1.3.12 ZIP/aria2对应源码，采用方案B；既有发行已经包含GPL/作者/来源/精确哈希与完整third_party和构建脚本。评论 https://github.com/maxzrb/VideoEnhancer/issues/6#issuecomment-5992264852 明确现有许可问题已整改、本轮额外下载加固/分包仍待PR合并。gh issue close --reason completed成功，回读CLOSED/COMPLETED。
- 验证范围：最终publish0警告0错误；40归档/110包检查/8下载/6后端事务/5发布门禁，安装/自更新回滚通过，真实公共ModelScope HTTPS哈希一致。私有下载为本机模拟协议验证；本设备未启动宿主或做GPU播放。不重复与此次收尾无关的模型矩阵。
- 授权与后续：用户明确授权PR和已解决issue的关闭，均已执行；没有合并main、版本变化、发行上传或本机部署。WiX官方工具营收维护费条件仍按发布者实际情况核对，已进入公开声明/发行门禁，不推定其已获付费协议。项目既有其他TODO保持，不扩大本轮范围。
- 记录：更新本文件当前快照/TODO/Git状态并在version/工作进度.md追加中文收尾；版本迭代记录不变。当前仅两份收尾记录待提交，随即提交推送后确认工作树干净。切换工具/设备前本轮无需追加源码提交，后续新修改仍按项目要求考虑git commit。

### 2026-10-06 09:27 Codex：上游同步、TRT倍率与LakeUI预览修复，本机部署与持续性能复验

- 同工具新请求：用户要求拉maxzrb最新，修复AVV3倍率与PixelPictureBox.set_Image异常，调查原生2x持续降速。先查轻量历史索引及AGENTS/INDEX/STATUS/README，核对本机安装/远端；旧feature干净，git pull --ff-only已最新，git fetch origin取得f261e37，从origin/main建立fix/trt-native-lakeui-20261006。旧feat/trt-portable-aria2-20261001与backup分支保留，无reset、stash、合并旧PR8或恢复旧安装器。
- 用户确认AVV3保留官方4x权重、优化GPU内2x/3x输出，不换权重。本机已为1.3.12，上游已有按目标倍率构建/调度路径；本轮将convert_tensorrt.py作为CLI资源同步，更新模型显示名与两页输出提示，不改模型ID/原生倍率、缓存schema、用户记录或权重。新转换器真实构建80×64的2/3/4x Engine，目标2/3x I/O shape已核实；6x复用4x Engine后缩放，四项各12帧输出正确。
- 预览根因：新版LakeUI5.112取消PixelPictureBox.Image入口，旧引用在回调JIT时抛MissingMethodException。新增PixelPreviewImage兼容Image/Source；新版用缓存的回调工厂调用D3D DrawImage，图片由调用方管理。PreviewPage、PluginPanel释放与QuadGridForm全部替换该setter，换源后释放旧图，失败显示状态；没有改控件几何。
- 性能：初次96帧NVENC短测为9–10fps，未复现4fps。用户补充增强模式与完整SVT参数后，将OP原片视频流复制前960帧进行持续复验，并记录GPU温度/频率/功耗/显存/限制标记、超分与实际编码计数、编码CPU与工作集。NVENC渲染96.81秒/9.92fps，用户SVT完整参数256.29秒/3.75fps，实测输出3840×2160/yuv444p10le/960帧。SVT缓冲填充后编码反压超分、GPU明显空闲；没有擅自改变画质参数，没有宣称恢复同参数9fps或排除所有1.3.0历史差异。详见docs/trt-preview-performance-20261006.md及本机verification日志/CSV。
- 附带定向修复实际FPS统计错误：首条进度计时重置却包含先前帧，修正为首条之后帧数差，ETA同步；不是GPU或编码吞吐提升。FpsTracker Probe验证起点帧偏移、暂停与ETA；ModelMetadataUi18项覆盖原生/2/3x GPU提示/>4x/两页同步，PixelPreview Probe在5.110及5.112均实际调用插件回调并验证替换、清空与所有权；host契约与38项Python通过。
- 构建：dotnet publish VideoEnhancer.slnx -c Release成功，CLI/插件版本仍1.3.12，未改版本迭代记录。test-updater与test-installer哈希/保留组件/回滚通过。第一次安装器测试与构建并行未找到正在重建文件，等待完成后通过；小样本NVENC因低于最小尺寸失败，复验改80×64+FFV1，第二次失败为先前空输出已存在，改独立路径并按CLI约定末尾-y，不修改产品绕过。
- 本机：确认FFmpegFreeUI/VideoEnhancer任务退出后，备份EXE/DLL/转换脚本及配置至Plugin/videoenhancer/.work/backups/20261006-before-trt-preview-fix，再由新EXE --apply-update --wait-pid 0部署，不启动宿主。最后本机EXE SHA09B64D97…、DLL SHA A85C1D96…、转换器SHA D1E3CBA1…均与最终产物一致；配置SHA FDEAC061…备份前后保持。模型与其他运行组件未替换，新增Engine仅用于本轮验证。
- 收尾：README、复验报告、STATUS快照/TODO与中文进度同步；git diff --check通过。工作树含本轮未提交源码/测试/文档；未commit/push/PR/Release操作。建议试用实际宿主预览后考虑提交，跨设备/工具前保留本机证据；后续SVT资源优化或历史对比须单独保留原参数基线。

### 2026-10-06 09:34 Codex：SVT preset10持续对照（实际preset9）

- 同工具续做，读取AGENTS/INDEX、STATUS快照/最近会话、README与已有复验报告；轻量历史索引仅作定位，实时状态以本机为准。git pull --ff-only已最新，保留上一轮所有未提交源码/测试/文档；确认无3FUI/VideoEnhancer/FFmpeg任务再测试，不改代码、版本、安装或用户预设。
- 使用release/tests/MeasureTensorRt.ps1及同一op-960.mkv、AnimeJaNai原生2x、TRT FP16、不分块。由p6日志取得实际编码参数，仅将-preset:v:0 6改为10，保留CRF12/yuv444p10le/完整svtav1-params与映射相关选项；输出及日志使用独立fixed-janai-svt-p10-960命名，不覆盖p6证据。
- SVT4.2.0日志明确4K以上Random Access最高M9，自动将请求M10改M9；屏幕内容工具按M9关闭、film grain快preset开销警告仍保留，未移除用户film-grain4。处理中约9.3–9.5fps，渲染106.72秒/960帧=9.00fps，最终FFmpeg计数960、9.05fps；103.04秒超分842/编码724，积压约118而不是p6约470帧。GPU多约90%–97%，工作集约12GB、PPCS156，无热降频标记；该片段能跟上模型，没有跌至4fps，不能代替整片长测。
- ffprobe -count_frames完整确认AV1/3840×2160/yuv444p10le/960帧，文件约232.86MB；配置SHA FDEAC061…未变。只读git show v1.3.0确认旧FPS公式也未减首次计数；没有运行旧版、旧FFmpeg对照，不据此认定旧反馈只是虚高。用户强调旧版本p6可维持速度的差异保持待查，需后续同环境基线与真实格式/参数核对。
- README、复验报告、STATUS与中文进度追加，git diff --check通过；工作树仍含之前未提交修改，未commit/push/PR/Release。建议后续版本对照前考虑提交现有修复和证据，不将本轮快速预设试验当作产品修复。

### 2026-10-06 10:07 Codex：SVT参数逐项短片对照与CDEF自动模式

- 同工具续做，已读AGENTS/INDEX、STATUS快照/最近会话及README；主目录无project/changelog。git pull --ff-only已最新，保留既有本地修复与所有dirty文件。轻量历史查询仅用于测速取证和保留用户参数的原则，实际参数/版本/格式重新核验；本机已打开3FUI但无其他编码任务，不关闭或覆盖宿主。
- 用户确认preset6/CRF12不变，明确不压完整片；直接读取D:/RebellionHEVC444p10-700MBPS-SoftwareLast.mkv（HEVC/3840×2160/yuv444p10le/24000/1001），每组开头240帧、仅视频，不经过超分管道。新增MeasureSvtParameters.ps1，串行运行11组，记录真实FFmpeg benchmark rtime、frame/end、每五秒工作集、CSV与独立输出，不覆写已有证据。完整串没有旧参数complex-hvs1，快速对照也保留keyint1025/scd-min33。
- 结果：完整50.778秒/4.726fps，快速20.326秒/11.808fps；关闭AC47.222秒/5.082、DLF1为47.922秒/5.008、QM0为48.598秒/4.938、TF1为49.344秒/4.864、variance0为46.574秒/5.153、删DLF48.904秒/4.908。仅删CDEF23.995秒/10.002fps；快速仅加CDEF1为49.208秒/4.877fps，双向验证主要影响项。用户追加enable-cdef=-1测试，只改这一项22.454秒/10.689fps，约2.26倍；删项与-1的小差异未重复统计，不宣称不同自动模式或普适速度。
- 核对官方4.2.0参数解析到整数cdef_level、-1自动及默认初始化；官方tag仍有420限制，不能冒充与本机扩展构建完全一致。码流首帧两对照tile行列均log2=0，排除不同自动分块；CodecPrivate未初始化序列头与实际码流分别识别，不据首个CDEF0误判滤波关闭。
- 收尾验证：五份关键输出逐个ffprobe -count_frames完整读取，均AV1/3840×2160/yuv444p10le/24000/1001/240帧；脚本语法检查及git diff --check通过，已无测试FFmpeg编码进程。本轮两次读取plugin.json哈希均F5380A5F…，不同于此前会话哈希但宿主已打开，未将历史值冒充本轮基线，也未主动写配置。
- 报告docs/svt-parameter-ablation-20261006.md、README、STATUS与中文进度同步。只新增诊断脚本/文档；不改版本、用户预设、产品代码、模型或安装文件，不执行提交/推送/PR/发布。工作树仍非干净，建议继续或切换工具前考虑提交保存本地修复与证据。短片不代替全片或画质验收，旧版本历史差异保持待查。

### 2026-10-06 11:14 Codex：AVV3本地测速，按用户要求停止等PR

- 启动读取AGENTS/INDEX/STATUS/HandShake，git pull --ff-only最新；main f261e37，保留原两份未提交记录。先查UI异常：NuGet及本机LakeUI5.110仍有PixelPictureBox.Image，上游5.112改Source，与用户MissingMethodException吻合，但未取得用户实际DLL；用户说明贡献者将交PR，停止自主UI修复。四宫格入口早已移除，只留不可达旧代码，不恢复功能。
- 用户授权先验证本地AVV3速度，未提交的PR尚不可对比，gh pr list当前为空。隔离复制冻结1.3.12 EXE和已安装backend、PTH；仅Python解释器/FFmpeg只读链接，共享解释器禁止生成pyc。发布/本机/隔离EXE SHA均13777336c711577faab02268ae762debecb5a421be8185872f9fbb74477d1600，PTH SHA b8a8376811077954d82ca3fcf476f1ac3da3e8a68a4f4d71363008000a18b75d。安装目录不修改。
- 测试条件：RTX3060 Laptop 6GB；1920x1080 testsrc2/H264、60帧、FP16、无分块/补帧，FFmpeg wrapped_avframe/null空输出。计时只算RVE渲染段，排除导入、Engine构建和任务启动，不含实际压制编码。2x 15.06s/3.984FPS；3x 16.47s/3.643FPS；4x诊断16.79s/3.574FPS。全部有效有进度frame=60/progress=end。2x首次预热12.39s/4.843FPS保留，未作为稳态结果。首次加入带空格的progress路径被现有参数拆分导致失败，改项目相对文件名后通过，不修改产品。
- 4x原版流程构建完成后，torch_tensorrt.save→torch.jit.trace重复输出校验将4x大帧转FP64，torch.testing.assert_close再申请760MiB导致CUDA OOM；不能认作4x普通成功。仅诊断benchmark_convert4.py把大输出同容差数值比较移CPU（保留设备一致性检查），两次比较通过后保存Engine，用于后续推理测量。未覆盖安装/已发布转换脚本，不将诊断当产品修复。
- 路径对照：同1.3.12推理4x/7680x4320帧回传，再FFmpeg Lanczos缩2x为16.97s/3.536FPS，缩3x为16.93s/3.544FPS。不是旧发行版整体复现，也未验证用户原9FPS参数/设备。约13%的2x数值差只作本轮观测，受功耗温控影响，不能当恒频性能承诺。
- 纯Engine预热5/测20次：2x平均269.364ms/3.712FPS，3x276.999ms/3.610FPS，4x274.301ms/3.646FPS，实际输出均FP16且尺寸正确。单独RGB量化/回传约14.14/24.65/49.60ms。同步GPU采样81–82℃、577–900MHz；nvidia-smi -q显示SW Power Cap及SW Thermal Slowdown Active，Current Power Limit55W/Default80W，Target Temperature75℃。因此不能将当前全部低速归因代码或以本轮断言此前修复无效；之前正确低倍率路径已确认，但先前96x64/4帧验证没有证明恢复9FPS。
- 用户“不必测了，等pr”到达时冷却2x复测进行中，taskkill /PID 26096 /T /F只终止本轮已核对root及4个子进程；该轮无有效结果，不计入数据。不再追加GPU/构建测试。命令及证据：Artifacts/avv3-speed-audit的prepare.py/run.py、identity.json/results.json、各CLI/progress日志、4-build-cpu-check.log、engine-results.json、gpu-limits-after.log；所有产物位于项目内忽略目录。
- 当前结论：等待PR审核，不推断“集成效率回来了”具体实现或真实性；产品源码/版本/安装/发布不改，版本迭代记录不改。STATUS与中文进度收尾，工作树仅两份记录未提交、非干净，建议后续继续或切换工具前考虑Git提交。

### 2026-10-06 13:44 Codex：MyGO AVV3 2x与用户新SVT参数约三分钟持续测试

- 同工具续做，按AGENTS/INDEX和STATUS快照/最近记录定位，读取README（根目录无project/changelog）。git pull --ff-only已最新，保留全部既有未提交源码/测试/文档。用户明确实际运行约三分钟；p6保持，CRF沿前轮12，y410按既有yuv444p10le理解并提前说明，无音频，不改用户预设。
- 实测输入D:/Animation Enhance/MyGO BDRemux/01.mkv为H264/1920×1080/yuv420p/24000/1001。安装版AVV3官方PTH、TensorRT FP16、tile0、output-scale2，命中1080p scale2 cfg-cdf1f5d880590924cc61缓存；实际后端Model Scale2和rawvideo写管道3840×2160。用户新svtav1-params逐字保留，编码日志p6/VQ/CRF12/YUV444/10-bit/lp4/PPCS102、grain5 adaptive False等核对通过；lp4是并行级别而非四线程，不强行改其设置。
- MeasureTensorRt.ps1增加可选OutputScale/StopAfterSeconds、独立命名停止共享内存、从编码器出现起计时、RenderSeconds/StopRequested采样、正常停止退出130接受。首次完整模型路径缺引号导致ReadyToRun未知参数，在渲染前失败；修正仅该诊断脚本，保留失败日志，以-run前缀独立重试，不改产品代码。实际渲染181.69秒写停止字节，通过既有GracefulStop排空并封装。
- 区间差分：23.32–58.01秒超分7.821/编码7.330fps；63.85–116.74秒8.196/8.499；122.68–175.72秒8.694/8.882。积压先约140帧后缩到约100帧；编码采样最大10396MiB，GPU大多高负载、温度最高84℃，软件/硬件热降频未激活，功耗限制激活不误报为热降频。开头约9fps后有波动，但后段回升，不称持续下降或全片恒速。
- 核验：FFmpeg末frame1575/progress=end/8.26fps；ffprobe整文件1575视频包，唯一流AV1/3840×2160/yuv444p10le/24000/1001，65.691秒、139659317字节；首两帧解码通过，无音频/字幕，不冒称逐帧全解码。测试进程已退出。插件配置两次SHA均A071F867…保持，不沿用前会话哈希。本机日志/CSV/编码器日志与MKV保存在.work/verification/20261006-mygo-avv3-svt。
- README、持续复验报告、STATUS、中文进度同步，脚本语法及git diff --check通过。版本仍1.3.12，产品/安装/模型/配置保持，未commit/push/PR/Release；工作树非干净，建议后续或切换工具前考虑提交保存。只验证这组参数/素材开头三分钟，不是旧参数同素材单变量对照，整集/场景变化及画质待用户进一步测试。

### 2026-10-06 13:49 Codex：按授权准备上游修复PR

- 同工具续做，读取AGENTS/INDEX/STATUS与README；根目录无project/changelog。git pull --ff-only已最新，确认origin=maxzrb、fork=user-Wing/VideoEnhancer-fork，登录user-Wing，fork父仓库maxzrb；当前fix/trt-native-lakeui-20261006跟踪origin/main f261e37，所有本轮未提交修改已逐文件审查。上游开放PR10属于他人第三方许可改动，不修改；当前分支无同名PR，计划新建main目标PR，历史PR8不作为本轮更新目标。
- 提交前重新build Release通过（0警告0错误），38项Python含CUDA图内缩放、18项倍率UI、FPS起点/暂停/ETA、LakeUI5.110/5.112实际插件回调、宿主运行契约全部通过；git diff --check通过。没有重新运行长片编码或安装/发布，引用此前真实Engine/部署和MyGO三分钟记录，不扩大为全片性能保证。
- 准备将AVV3转换器内嵌/显示、Image/Source预览兼容、FPS统计与测试/测速记录显式暂存。版本仍1.3.12，不包含视频、权重、Engine、缓存或二进制。PR说明采用直接中文条目和验证边界；写作风格技能未提供可用检索工具，依据用户当前表达撰写，不声称检索了历史写作样本。待完成提交/推送/创建后追加实际链接与同步检查。

### 2026-10-06 13:51 Codex：上游PR11提交与交付核对

- 显式暂存并审查21项源码/测试/文档，git diff --cached --check通过；无exe/dll/engine/mkv/pth/zip/7z纳入。源码提交4583bbd（fix: bundle TRT output scaling and support LakeUI preview APIs），非强制推送至fork/fix/trt-native-lakeui-20261006并设置该远端跟踪，不修改上游main或fork/main。
- gh pr create指定repo=maxzrb/VideoEnhancer、base=main、head=user-Wing:fix/trt-native-lakeui-20261006成功，PR https://github.com/maxzrb/VideoEnhancer/pull/11；普通开放PR，已调用attach_artifact附当前聊天。回读head SHA等于4583bbd6d278b8605c214cb9ea3dcdb211d7e465，目标/源正确，21文件与提交一致，mergeStateStatus=CLEAN。gh pr checks报告没有检查，不能冒称CI通过；未执行合并、标签、Release或安装部署。
- PR说明按中文直接条目列出低倍率图内输出、LakeUI兼容、FPS修正及38项Python/18项UI/双LakeUI回调/宿主验证，并明确官方4x权重不变、GPU缩放不是独立2x/3x网络、短测不保证整片性能/画质。本轮采用写作风格技能依据当前用户表达组织说明，没有可用的检索工具或历史样本检索声明。
- 源码首次提交推送后git status为空；本条及中文进度作为收尾文档提交再次同步到同一PR分支，最终回读远端HEAD和干净状态。无需额外提交本轮已同步文件；版本仍1.3.12，后续合并/发布需要用户另行授权。

### 2026-10-06 18:00 Codex：审核 PR #10/#11

- 同工具延续会话，按HandShake读取AGENTS/INDEX/STATUS及技能，git pull --ff-only与status完成，保留启动时两份记录改动。审核固定maxzrb/VideoEnhancer #10 ea3776f7898677ac61b1ba3b1f7aba71cc972eb9、#11 6f0756bbcf188f7804e11f46fb0b7d662be43178，共同基线f261e375；gh查询显式--repo，两个PR OPEN、无远端自动检查。先前默认gh选中upstream的PR查询不能作为本fork是否有PR的证据。
- 执行git fetch origin refs/pull/10/head:refs/remotes/origin/pr-10-review及11对应ref，在项目Artifacts/pr10-review-current、pr11-review-current建立detached worktree，产品审查不改主分支。
- PR10：dotnet build cli/VideoEnhancer.csproj -c Release通过0警告0错误；dotnet publish VideoEnhancer.slnx -c Release -p:PluginInstallDir=成功生成EXE/ZIP/安装器/183项源码包。test-native-archives.ps1 40项、test-third-party-package.ps1 110项通过，包含归档预检、错误/取消、模拟内部安装、逐项哈希、FFF API11与导出检查。独立FFF不内嵌LakeUI，移除SharpCompress，RAR不再支持且文档已写。只确认许可材料的技术打包，不对未公开商业授权作独立法律判断。
- PR11：CLI与插件Release构建0警告0错误；PixelPreview Probe按LakeUIVersion=5.110.0及5.112.0运行实际OnPreviewFrameReady，assign/replace/clear/ownership均通过。PR10未修复回调在5.112通过同一Probe复现MissingMethodException:set_Image，退出-532462766属于预期对照。FpsTracker Probe通过initial-frame-offset/pause-time/eta。便携Python -B运行test_tensorrt_output_scale.py，CPU/CUDA两项通过，非测速；ModelMetadataUi Probe18项通过，未启动宿主/显示窗口。
- 结论：没有发现阻止合并的新缺陷。此前AVV3目标倍率调度及安装转换脚本已有图内缩放，PR11补充随CLI内嵌同步，未替换官方4x权重；2/3x仍4x网络后GPU双三次缩小。FPS修正不提高实际吞吐。作者约9FPS数据包含异机及SVT CDEF自动策略/预设变化，其原始日志不在本仓库，不能宣称全部性能回退已解决或证明此前修复失败。此前6GB/1080p/4x torch_tensorrt.save校验OOM逻辑仍存在，作为既有未解决问题；没有大尺寸构建/长时间测速。四宫格只修遗留调用，入口未恢复。
- git merge-tree --write-tree显示产品代码可自动合并，仅docs/codex/STATUS.md与version/工作进度.md冲突；合并须保留两边历史及本地审核记录。本轮没有实际合并或组合版本运行。两个review worktree各自git diff --check通过；PR10的.gitattributes保留上游许可原文空白，不改其哈希。
- 收尾新增docs/pr10-pr11-review.md，更新STATUS snapshot/TODO/Git Sync及此会话记录，并追加中文进度。不改版本迭代记录。所有下载/构建/模拟安装在项目Artifacts隔离目录；本机正式安装、版本、远端不变。主工作区三个文档变化，非干净，无提交/推送/部署/发布，建议继续合并或切换工具前考虑Git提交。


### 2026-10-06 19:32 Codex：PR10/11安全合并与独立源码供给（prepared）

- 同工具续做，读取AGENTS/INDEX/STATUS与HandShake；git pull --ff-only已最新，main f261e37，保留三份本地审核文档。用户明确授权合并，不再询问方案；先显式提交审核记录81be99d，再建立codex/pre-pr10-pr11-20261006恢复分支，fetch核对PR10 ea3776f、PR11 6f0756b没有变化。
- 顺序git merge --no-ff --no-commit PR11与PR10；产品代码自动合并，STATUS/中文进度冲突用UTF-8保留双方段落、按冲突区域内新增会话时间合并，原冲突字节备份Artifacts/pr-record-conflicts-pr11/pr10。完整历史逐块对比81be99d及两PR通过；合并提交eb51739和c3f667d，两个head均通过merge-base --is-ancestor核对，未重写贡献者历史、未删除分支。
- 组合验证：git worktree add --detach Artifacts/pr10-pr11-merged c3f667d；缓存从项目内既有审核目录复用，只覆盖隔离新建目录；dotnet publish solution -c Release -p:PluginInstallDir=且FffNativeCacheDirectory指定项目内已校验缓存。成功生成四类产物，源码ZIP192项约62882085字节，运行ZIP18040761字节；独立源码不进入运行包。test-third-party-package.ps1 110项、PixelPreview Probe5.110/5.112实际插件回调、FpsTracker Probe及ModelMetadataUi18项通过，转换器内嵌资源与独立源码ZIP均匹配源文件SHA。没有重复40项归档/长GPU测速、没有启动或覆盖本机宿主/正式安装。
- 用户追加“根据许可证要求有必要增发源码包吗，没有必要就不发”。在线核对OSI许可原文：LGPL2.1第4条要求分发库二进制时提供对应完整源码/同处等效下载；MS-RL第3(A)要求相关文件源码；GPL2第3条规定完整对应源码供给方式。7-Zip官方FAQ对未修改组件有明确来源链接说明，不能泛称所有组件都强制ZIP；MIT原创主体也无强制源码ZIP义务。具体履约方案选择为保留现有独立源码资产，因自动GitHub项目源码不含FriBidi完整源码、vcpkg构建补丁及WiX对应源码。该选择是当前分发方案的完整源码供给方式，ZIP格式不是唯一法律要求；若未来取消，须先提供等效完整渠道。参考：https://opensource.org/license/lgpl-2-1、https://opensource.org/license/ms-rl、https://opensource.org/license/gpl-2.0、https://www.7-zip.org/faq.html。GNU网页部分超时，使用OSI原文及上游官方FAQ核对。
- 本地合并完成，准备普通推送origin/main，远端PR状态待核对。本次不修改/补发已发布v1.3.12附件、不上传新Release、不改版本或版本迭代记录、不部署，不宣称原9→3.9问题及4x OOM全部解决。审核报告追加组合验证与源码方案核对，STATUS及中文进度同步，完成步骤后考虑Git提交；本轮将保存并推送记录，最终核对干净工作树。


### 2026-10-06 19:34 Codex：PR10/11远端合并确认与收尾

- git push origin main成功，f261e37→cfbb2c5，未强制推送。gh api回读PR10与PR11均closed/merged=true，合并SHA分别c3f667dc51d9186b4f300e8bbc75467083030fc4、eb51739af9e32752190b0d2e27d48b2d0716a486。git ls-remote与本地HEAD均cfbb2c51f0619702b6316889440c0d316720943a，主工作树及组合验证worktree无未提交文件，冲突标记检查为空。
- 完整会话历史再次核对通过。用户追加的源码问题已按前条核对：有第三方对应源码供给义务，ZIP非唯一格式；当前保留后续独立source.zip流程，没有补发旧版或上传Release。组合验证结果见前条及审核报告，版本与正式安装未改，速度与低显存4x问题仍保留。
- 更新当前快照与此收尾记录、追加中文进度，随后提交并普通推送；最终核对远端HEAD与工作树。合并、验证记录都已保存，无需用户再次提交本轮内容；继续或切换工具前可确认Git状态。


### 2026-10-06 19:48 Codex：准备1.3.13发行与GitHub独立源码附件

- 用户明确授权1.3.13 Release，取代此前仅合并不发布范围；源码附件合为一个ZIP且仅上传GitHub。启动读取AGENTS/INDEX/STATUS、沿用HandShake与发布流程，git pull --ff-only最新、main15e4139/工作树干净，GitHub v1.3.13与本地tag不存在。执行环境仍Windows/PowerShell7/.NET10，gh与modelscope可用；未打印凭据值。
- 同步两项目Version为1.3.13、更新分类Release Notes、修正版本记录（保存原1.3.11当前段至历史，补1.3.12发行历史）。发布脚本将source.zip暂存到dist/github/releases/<version>，ModelScope采用仅本版运行文件/清单/说明的暂存目录，防止源码或历史资产混入上传。README/许可范围/第三方SOURCE/发行说明同步单GitHub源码获取约定，保持UTF-8/BOM/换行。
- 本轮将构建并完成项目发布门禁、后端真实目录逐文件审计、来源/包哈希与安装/更新验证，再提交推送版本源码与标签、上传双源运行资产及单GitHub源码附件，回读核验并收尾。模型/RTX/Python独立包不计划重发；不运行长期GPU测速，不承诺已完全解决此前9→3.9或4x OOM。


### 2026-10-06 20:20 Codex：继续1.3.13并剥离四宫格残留

- 用户追加授权安全剥离四宫格残留。同工具续做，读取AGENTS/INDEX/STATUS和HandShake，git pull --ff-only最新，保留前轮18项发行准备改动。修复cli/README混合换行被规范化产生的无关差异。
- 引用核对确认QuadGridForm/QuadGridControls/GridCompositionBuilder仅为已取消功能使用；删除三文件、主面板未接入按钮/窗口字段/点击回调/释放代码和专属DPI检查，保留主面板DPI与实时预览PixelPreviewImage兼容层、独立FFF运行分发。发布说明及当前文档同步，旧历史保留。
- 尚未发布；接下来运行必要构建、预览双版本与DPI及既有发行门禁，保存提交后发布固定产物与单GitHub源码附件。


### 2026-10-06 20:30 Codex：1.3.13发行门禁通过并准备冻结

- Release构建0警告0错误，Python顺序回归9项通过；后端逐文件审计UNCHANGED，保持2026.09.30.1，无后端/模型/RTX包重发。新189项独立源码包、110项运行/源码/隔离安装/API11检查通过。
- 首次installer/Burn检查命中既有脚本硬编码Artifacts目录导致误读旧载荷/旧运行EXE，不是新包安装损坏；为两脚本添加ArtifactsRoot参数并由发布脚本传入。改后installer/updater/回滚/Burn/5项release门禁、DownloadQueue/ComponentInstallStatus/DownloadQueueUi、host-runtime/scroll、主面板DPI和LakeUI5.110/5.112实际预览回调全部通过；日志Artifacts/release-1.3.13。
- 四宫格专属三文件与主面板残留已删除并成功构建，现存正常预览不变。代码准备提交、单独刷新源码ZIP（脚本修正不改变运行二进制），冻结五资产后推送v1.3.13并发布GitHub和ModelScope；源码仅GitHub，镜像暂存目录仅六个本版运行/说明文件。尚未上传，原性能与4x OOM限制保留。


### 2026-10-06 20:36 Codex：1.3.13正式发行、源码单GitHub与本机验收

- 发行源提交3747d0a（四宫格剥离/版本/源码约定）与b97622a（定制目录检查修正/验证记录）；git push --atomic origin main v1.3.13成功，标签解引用b97622a7421daddd9b4834f415c48817358bfa40，未改旧标签。gh release create --repo maxzrb/VideoEnhancer --verify-tag --notes-file创建正式非草稿非预发行Release，五项附件和逐行正文回读一致。
- 发布后ModelScope白名单目录上传六文件、删除0；仅1.3.13运行EXE/安装器/手动ZIP及stable/README/notes，另同步Models Plugin/videoenhancer.exe。源码ZIP仅GitHub，不删除旧版既有源码归档，ModelScope API本版目录恰为三个运行文件。源码189项、62859474bytes、SHA256 9e519fe45529245b583a986bf00ad2dcf6b5cafc9a0205626c5b824d21109502；源码包中无被删除的四宫格三文件，包含最新修正发布/安装/Burn检查脚本。运行ZIP18003356bytes，运行EXE12760744bytes，不包含源码归档。冻结清单Artifacts/release-1.3.13/asset-hashes.json。
- verify-remote.py实下载GitHub五项、ModelScope四项和Models备用EXE，共10项大小/SHA一致；GitHubdigest/正文格式、ModelScope源码缺席、README约定与后端channel保持2026.09.30.1/2条历史补丁通过。证据remote-verification.json/modelscope-version-tree.json/remote-backend-channel.json及日志均在Artifacts/release-1.3.13，未提交产物/凭据。
- 本地部署前确认宿主/处理任务退出，备份C:\Codex Program\3fui plugin\Artifacts\.refactor-tmp\backup-before-release-1.3.13-20261006-203252，通过内部完整安装载荷静默安装并跳过旧版清理。45文件与手动ZIP逐项匹配，FFF API11十DLL固定hash匹配，--version为1.3.13；配置/用户模型清单/aria2/7zip/RTX六项原hash保持，没有启动宿主或重发RTX。EXE d4e7d7764966d311c2e3d89e470a62f1e03c076e1d829431d940386c512f3767，DLL 3ad7ddc26a1bf86b3aed28ec21eeedaf51537c0dcfecd66847d89561a2007985；local-deployment.json保存备份和保护项前后hash。
- 验证：Release build 0警告0错误、Python顺序9项、110项打包/隔离安装/API11、安装/更新/回滚/Burn、发布门禁、队列/组件状态/队列UI、宿主/滚动/主面板DPI及LakeUI5.110/5.112真实预览回调均通过。安装/Burn旧硬编码路径问题已修复并定向重跑；没有重复长GPU测速、没有承诺全部9FPS或修复既有低显存4x OOM，宿主可视交互仍待实际使用反馈。
- 更新STATUS当前快照/TODO/环境/验证/Git及本条、追加中文进度、更新1.3.13版本发行与冻结资产记录。发行前git status干净、origin/main和tag均b97622a；本条为后续记录提交，普通推送后再次核对本地/远端SHA和干净状态，无需用户额外保存本轮文件。

### 2026-10-16 20:56 Codex：同步最新源码并修复实时预览卡死与频率切换

- 同工具跨日期续做，读取AGENTS/INDEX/STATUS、根README（根目录无project/changelog）及用户videoenhancer pr.txt。轻量记忆仅作旧PR/路径/边界定位，现场git/源码为准。旧分支git pull --ff-only已最新，但仅同步fork；git fetch origin取得472d62f/v1.3.13，gh回读PR11已于10月6日合并。新建fix/realtime-preview-20261016从origin/main开始，保留旧fix分支、备份和未跟踪说明文件，无reset/stash，不把用户说明纳入修改。
- 根因复核：WinForms Tick同步ReadToEnd后才WaitForExit，原超时不能覆盖读管道，关键帧使用全文件-show_frames/skip_frame触发反复解码；输入帧率探测也存在同类同步读取。定时模式每Tick更新_lastProgressSeconds，慢速内容进度无法累计到0.25秒门槛；500ms调度抖动还可能将0.5秒请求延迟到1秒。
- 先增加ModelMetadataUi --preview-engine/--preview-probe及独立进程工具夹具，未修复版本分别在0.5秒累计进度断言、关键帧Tick耗时断言失败，确认可复现。PreviewEngine改Async Tick并用_tickBusy防重入；stdout/stderr异步排空、WaitForExitAsync和2500ms linked token覆盖读取/等待，取消或超时结束进程树。关键帧按-lastProbePosition/当前进度构造有界-read_intervals，show_packets解析PTS/flags，未命中也记录探测大小；首个PTS0有效，不再遗失busy期间的关键帧目标。
- 定时模式仅在StartExtract更新已抽帧大小/进度，1ms以上新内容进度即可触发，实际开始仍受所选0.5/1/2/3秒节流；轮询100ms避免500ms相位抖动。切换任务/频率/模式、隐藏和停止取消旧探测/抽帧，后台及UI回调均拒绝过期画面并释放图片；未更改控件几何、CLI、后端、模型、版本或用户预设。
- 验证：慢探测时UI心跳继续、探测单航班、真实超时结束PID、文件无增长不重探、0秒首关键帧和新包标记更新、四类取消及慢抽帧不回灌均通过。真实ffmpeg动态样本实测四档约0.53/1.10/2.08/3.04秒、相邻画面PNG哈希不同；实时复制写入AV1/4:4:4 12-bit MKV时显示至少三个新关键帧，写入进程正常退出，覆盖未封口场景。样本Artifacts/preview-20261016，独立夹具TEMP/VideoEnhancer-preview-*；仅小样本，不冒充用户1.3GB原片和实际宿主可视验收。
- 构建限制：上游AcquireFffNative固定下载请求失败，常规插件构建被依赖获取阻挡，没有擅自修订URL/哈希/许可。用-p:DesignTimeBuild=true --no-restore跳过原生获取，仅编译托管插件，0警告0错误；两版LakeUI实际插件回调、宿主运行契约、18项倍率UI及38项Python通过。未称完整安装/打包成功，也未覆盖安装目录或操作用户任务。
- README、插件README、STATUS和中文进度同步；旧文件有混合换行，格式修整只保留未改行原换行，不全文件规范化。版本保持1.3.13，不更新版本迭代记录。工作树含本轮源码/回归/文档及用户原说明，未commit/push/创建PR/合并/发布，建议验证后考虑提交保存。
- 20:59最终收尾：预览31项检查全部通过，最后一轮四档0.55/1.10/2.09/3.05秒；日志Artifacts/preview-20261016/preview-regression.log，最后夹具TEMP/VideoEnhancer-preview-760abf56cbf24bbb853d07c70536088e。混合换行保留后再次构建托管插件0警告0错误，日志同目录managed-build.log，最终DLL位于VideoEnhancerPlugin/obj/plugin-artifact/videoenhancer.3fui.dll，SHA256 4F40BDB91C96F0BF19F580003F58A2F089CB407F4B4C1BC127304C4C0AD0F3DD；git diff --check通过。无测试ffmpeg/ffprobe/ModelMetadataUi残留，不部署或推送；实际用户大文件与宿主可视复验仍保留。

### 2026-10-16 21:42 Codex：音频先行、分步临时输出与关键帧重试补修

- 同工具延续，已读取AGENTS/INDEX/STATUS及README相关说明；git pull --ff-only已最新，保留fix/realtime-preview-20261016全部先前修改和用户videoenhancer pr.txt。轻量记忆只用于验证边界。本机安装DLL SHA为4F40…，对应上轮候选，用户确实已替换；本轮不关闭/启动用户3FUI，不覆盖配置、安装或原视频。
- PreviewEngine读取当前步骤显示名称/实际执行参数（尚未执行时回退步骤命令），识别-vn、音频和ffprobe阶段，明确等待视频，不把音频out_time当视频位置；当前进程/阶段/命令变化、时间回退或输出变小均取消旧工作并清空游标。视频抽帧优先使用当前步骤命令末尾的绝对输出路径，支持末尾-y/-n，不再只找尚未生成的最终封装文件。HostRuntime新增可选当前步骤访问，旧宿主缺少成员可回退。
- 新关键帧先缓存，只有成功抽取且当前代UI回调有效时才提交已显示PTS；失败保留目标，文件大小不变也可按最小0.5秒重试；关键帧不回退到普通进度/原始输入冒充命中。避免关键包尚未写完整时一次失败后等整个长GOP。未修改PixelPreviewImage/PluginPanel显示路径、控件几何、CLI、模型、后端、编码预设和版本。
- 回归：用可选VIDEOENHANCER_PREVIEW_PLUGIN直接测试用户当前安装DLL，新增音频阶段第一项断言失败；修订版25项基础检查全部通过，包括音频等待、实际临时输出、同任务时间回退、失败关键帧原地重试、阶段切换取消旧图和恢复，以及既有异步/超时/心跳/单航班/频率/隐藏/停止检查。Program.Preview.cs及Program/HostRuntime夹具扩展，不改宿主业务行为。
- 用户给定OP.mkv实查943306349字节、3840×2160、7001/146fps、AV1/yuv444p12le，含FLAC和ASS。原片窗口包探测0/30/60秒各约0.09–0.10秒；真实媒体四档持续取得不同图，显示间隔1.26/1.32/4.01/6.12秒，复杂4K解码不保证按0.5/1/2/3秒精确呈现，测试上限按抽帧预算而非小图+1秒设置。8秒无损截段在重封装写入、未封口期间持续显示三个新关键帧，写入正常结束；该项是复制写入，不冒充重新编码。
- 实际纯压制：原片5秒处取3秒内容，不超分，SVT-AV1 p6/CRF12/yuv444p12le/禁音频，enable-tf=0:enable-cdef=-1:lp=4，测试GOP48便于短段产生关键帧（不声称完全复用用户全部预设）。先模拟音频阶段80秒进度，再用真实FFmpeg -progress驱动视频阶段；最终封装路径始终不存在，144视频包/3.003秒正常完成，预览6帧且6个PNG哈希不同。输出位于TEMP/VideoEnhancer-preview-6cae4856360c41849b75c52b83b7136d/native-p6-video.mkv，编码日志同目录；原视频未修改。该项不是整段压制或实际3FUI宿主UI验收。
- LakeUI绘制：computer-use技能已完整读取，但当前无node_repl运行工具，未做屏幕自动化；改用独立测试程序与真实WinForms消息循环读回LakeUI V5 GPU表面。DrawToBitmap不包含GPU表面，早期读回还因VB整数除法优先级误取边框像素，均纠正且移除诊断性强制重绘/篡改。最终测试只调用实际OnPreviewFrameReady，不额外刷新控件：5.110和5.112均从同尺寸红图绘制为蓝图，RGBA分别255/255/0/0和255/0/0/255。未因测试伪失败给产品追加Invalidate或改LakeUI。
- 从本机FFmpegFreeUI.exe单文件包只提取托管程序集至忽略的Artifacts目录，宿主现有当前步骤/编码步骤显示名称/实际执行参数/命令行元数据契约通过；不运行宿主、不载入用户设置。18项倍率UI通过。托管插件DesignTimeBuild=true --no-restore构建0警告0错误，未重试/改造FFF下载和完整安装包；新DLL位于VideoEnhancerPlugin/obj/plugin-artifact/videoenhancer.3fui.dll，SHA256 CBDCE1173744CD436FA50007CB4840B2CA1EB4444C926D03E28D58D0AE1B93C1，安装DLL仍4F40…。
- 证据集中Artifacts/preview-20261016：preview-phase-regression.log、preview-2160-followup.log、preview-native-encode.log、render-5110/5112.log、host-followup.log、managed-followup-build.log；媒体及提取DLL均忽略不提交。README与插件README更新音频等待/临时输出/关键帧重试，并纠正插件README把当前PixelPictureBox写成PictureBox的旧说明；STATUS与中文进度同步，版本保持1.3.13、不改版本迭代记录。实际宿主重新加载候选DLL后的可视复验待用户确认；无commit/push/PR/发行/部署，工作树非干净，建议确认后考虑提交。

### 2026-10-16 21:53 Codex：准备提交实时预览修复上游PR

- 用户明确授权把这一轮更新提交maxzrb仓库PR。读取AGENTS/INDEX/STATUS、README，沿用本轮源码，不追加产品改动；轻量记忆仅用于fork PR路径和验收边界。git pull --ff-only已最新，origin/main仍472d62f；远端OPEN列表为空，fork确认为user-Wing/VideoEnhancer-fork且parent为maxzrb/VideoEnhancer，同名远端分支尚未存在。
- 重新执行托管插件build（DesignTimeBuild=true --no-restore）0警告0错误，25项预览基础回归、18项倍率UI及LakeUI5.112 GPU表面同尺寸红→蓝测试通过。前轮5.110 GPU/真实4K原片四档/3秒p6纯压制/未封口写入与宿主契约已有日志，本轮不重复长编码，不冒充实际3FUI全部预设可视验收。
- 准备显式暂存README、PreviewEngine、HostRuntime、插件README、ModelMetadataUi三个测试文件、PixelPreview测试及STATUS/中文进度，共10文件；用户videoenhancer pr.txt保持未跟踪且不上传，Artifacts和媒体/安装产物不提交。PR说明按用户简洁中文偏好列变更、验证和限制，版本保持1.3.13。普通提交后只推fork修复分支，再创建目标main的普通PR；不推上游main、不合并/发布/部署。

### 2026-10-16 21:54 Codex：实时预览修复PR #12已创建

- 显式暂存10项本轮源码/测试/文档，git diff --cached --check通过；提交f29d0112b92a8572ddc3df8e61ec60123890ccfd，普通push -u fork fix/realtime-preview-20261016成功，未写origin/main。gh pr create目标maxzrb/VideoEnhancer:main、head为user-Wing:fix/realtime-preview-20261016，创建[PR #12](https://github.com/maxzrb/VideoEnhancer/pull/12)并attach_artifact附到当前聊天。
- 回读标题“修复实时预览卡死、刷新频率及音频先行阶段同步”，state=OPEN、isDraft=false、mergeStateStatus=CLEAN、statusCheckRollup为空；远端文件清单恰为本轮10文件，无版本/媒体/二进制，不能把本地回归通过写成远端CI通过。PR正文使用简洁中文列修复、命令和验证边界，普通构建FFF依赖下载限制及实际宿主可视复验未被掩盖。
- 本条和中文进度记录作为文档收尾提交，普通推送同一PR分支后再核对HEAD/远端SHA与状态。用户videoenhancer pr.txt仍未跟踪、不暂存、不上传；本轮修改已保存，不需要用户再次提交，整个工作树因该用户说明而非完全干净。版本1.3.13保持，不合并PR、不发布、不覆盖本机安装。

### 2026-10-20 13:13 Codex：宿主 x64 名称与质量评测兼容排查

- 启动使用 AGENTS/INDEX/STATUS 与 HandShake，识别新 Codex 会话；git pull --ff-only 最新、main472d62f干净。执行环境核对为 pwsh7、Python/miniconda3、dotnet，所有新产物/临时目录位于本项目。仅读取本机3FUI版本6.2.38/工具路径，没有修改正式安装。
- 修改 cli/HostInstallation.cs、InstallerManager/SelfUpdateManager 及安装UI/RTF/README/手动说明，统一接受标准和x64名称；扩展现有安装/x64自更新测试与旧静态断言。
- 新增 cli/FfmpegPassthrough.cs、Program原生工具转发；Entry/HostRuntime/PluginPanel/UpscalePage加入停用启动与选择性清理。新增真实FFmpeg脚本和HostRuntime两项行为断言。文档 docs/host-install-quality-compatibility.md记录已修部分、源码证据与未解边界。
- 上游源码通过GitHub读取固定457b4c6（与本机6.2.38一致）至Artifacts/host-quality-audit；确认质量评测也走全局替代路径且扫描EXE枚举模型。原反馈来自第三方、具体情况未知；不能认定全部同根因，内置VMAF自动枚举仍未解决，不使用全局临时切换等并发风险方案。
- 验证：完整solution Release publish通过；release/test-installer.ps1 两名安装/哈希/无效目录/回滚通过；test-updater.ps1 x64-only更新/组件保持/回滚通过；test-ffmpeg-passthrough.py六项（filters逐字节、PSNR、SSIM、二进制stdin/stdout、stderr/退出码、增强路由）通过；ModelMetadataUi --host-runtime及既有test_rtx_hdr_controls.py七项通过。首次标准流继承测试失败后已显式按字节复制并复验。最终git diff --check与UTF8/BOM检查均通过；既有文件UTF8/BOM保持。
- 首次publish因GitHub下载EOF失败，file协议重试不被DownloadFile支持；最终用项目内localhost服务提供已缓存固定aria2，构建照常校验固定SHA，未更改生产下载源。临时服务关闭，日志Artifacts/host-compat-20261020。一次批量修改/构建命令被自动审批拒绝，随后用可审阅apply_patch执行源码编辑、单独正常构建完成，未要求用户额外授权。
- 更新STATUS快照/TODO/Git及中文进度；版本保持1.3.13，不改版本迭代记录。未提交/推送/部署/发布或启动宿主，不追加长片/GPU测试。工作树非干净，建议继续或切换工具前考虑Git提交。下一步取得原用户报错并复验、处理VMAF自动扫描与全局路径设计。


### 2026-10-20 13:53 Codex：ARM安装兼容性判断

- 同工具续查，重读AGENTS/INDEX、STATUS快照/最新会话与HandShake既有指引。git pull --ff-only已最新，main472d62f；保留上一轮全部未提交修改，工作树非干净。
- 核查cli/VideoEnhancer.csproj固定win-x64，installer/Bundle/VideoEnhancer.Bundle.wixproj固定x64；项目缓存FFF.Native.dll读取PE头Machine=0x8664（AMD64）。原生预览库与后端不能因托管插件DLL可能跨架构就视作ARM兼容。
- 微软官方文档确认普通ARM64进程不能加载普通x64 DLL，x64仿真应用与ARM64原生宿主应区分：https://learn.microsoft.com/en-us/windows/arm/arm64ec 。Windows11 on ARM可仿真x64 EXE，但不能以此宣称当前插件整链已通过ARM设备验收。
- 建议安装器按所选宿主实际PE Machine做检查，而非只看名称/OS；原生ARM宿主明确提示当前仅支持x64。完整ARM移植须另审原生DLL、Python/推理后端和分发清单。用户仅询问是否需要兼容，未修改产品或扩大为完整移植任务，建议待后续明确实施范围。
- 仅读取源码/PE及官方文档，无构建或新增测试；更新本文件和中文进度，不改版本/部署/发布/提交。git diff --check收尾核验；继续或切换工具/设备前建议考虑Git提交。


### 2026-10-20 14:55 Codex：图片超分根目录转义与错误显示修复

- 同工具续接，按AGENTS/INDEX/STATUS定位；git pull --ff-only最新，main472d62f，保留全部之前未提交改动。用户补图确认ONNX Runtime/RealHatGAN-JP-Illustration-2x-fix1及下载页已安装，前图输出Z:\。更正前轮仅笼统“模型未找到”的判断，不能要求用户重复下载作为根因修复。
- 用原QuoteCommandArgument算法启动真实Python argv回读，--image-output的Z:\结尾转义关闭引号，后续image-suffix/image-png/backend/modelpath/upscale-precision全被吞入同一个输出参数，能解释默认NCNN分支错误。没有在反馈者机器运行或检查其实际文件。
- 修改VideoEnhancerPlugin/Pages/PluginPanel.ImagePage.vb：抽出CreateImageStartInfo改ArgumentList逐项传参并删除手工QuoteCommandArgument；保留原处理流程。错误摘要复用CliErrorMessage优先[错误]正文，进度条独立一行、状态48逻辑像素另行及查看错误详情按钮，内容高度272→328；完整stderr、逐参数清单、退出码和时间UTF8写logs/image-last-error.txt，点击用默认文本编辑器查看，写入/打开失败回退现有LakeUI提示。
- 新增cli/tests/ModelMetadataUi/Program.Image.cs，Program.cs增加--image与--echo-args探针；真实子进程验证Z:\及UNC末尾反斜杠、中文空格输入目录逐项无损、ONNX与模型独立；错误摘要不再取末行用法提示，详情保留原文，600/1100宽度布局通过。首次探针有可空注解警告，改为既有项目风格后复验无警告。Program.DpiLayout.cs更新图片内容高度并检查错误行缩放。
- 验证：dotnet build VideoEnhancerPlugin/VideoEnhancerPlugin.vbproj -c Release -p:PluginInstallDir=通过0警告0错误；ModelMetadataUi --image与--dpi通过，DPI覆盖本机144启动及96/120/144/192往返与既有窗口边界。git diff --check、图片页UTF8/BOM保持及无替换字符检查通过。日志Artifacts/host-compat-20261020/image-build.log、image-test.log、image-dpi-test.log。未做GPU/ONNX真实增强，不宣称原设备全流程已验收。
- 更新STATUS快照/TODO和中文进度，版本不变，不改版本迭代记录。仅插件DLL重建，早前Artifacts/host-compat-20261020候选安装器/EXE/ZIP未重新打包，不能作为含本轮修复的发布包。未部署、启动宿主、提交/推送/发布；工作树非干净，继续或切换工具/设备前建议考虑Git提交。


### 2026-10-20 15:12 Codex：保存两组修复并审核PR12

- 用户明确要求“提交以上两个修复，并审核pr12”。同工具续接，读取AGENTS/INDEX/STATUS并沿用HandShake；git pull --ff-only最新，保留前述全部源码/测试/记录。核对已有构建/定向验证日志、审查差异与git diff --check，不重复无关测试；ARM只记录建议，没有假装实现。
- 分组显式暂存后提交：d7441ae fix: accept x64 host names and forward native ffmpeg tools（20项安装/更新/原生工具/对应说明与测试），99ed3d9 fix: preserve image job arguments and expose full error details（6项图片代码/测试及历次状态进度记录）。两提交后主工作树干净，main领先origin/main2，无推送或发行授权操作。
- PR12=https://github.com/maxzrb/VideoEnhancer/pull/12已附本聊天；gh固定头c68cb935677cf6f09a01ff5b60572f7dcee1881f、基线472d62f，回读OPEN/CLEAN、检查空。应用管理worktree创建因尚未fetch的ref失败，没有成功创建；fetch PR到origin/pr-12-review后在项目Artifacts/pr12-review建detached工作树，始终保持产品/测试跟踪文件不改。
- 普通Release插件构建0警告0错误，复用主项目已存在FFF缓存但仍执行固定SHA校验；没有使用作者DesignTimeBuild绕过。25预览基础回归、18倍率UI、HostRuntime测试通过；LakeUI5.110/5.112实际回调及GPU红→蓝表面读回均通过。证据Artifacts/pr12-review-*.log。未跑完整发行包/长片/实际3FUI用户任务或部署。
- 独立审核探针确认2项P2：RunProbeAsync 2500ms超时空串被ProbeInputFpsAsync缓存为0，恢复工具后同引擎仍0且仅调用1次，新引擎24；ResolvePreviewOutput把合法CLI命令末尾--ffprobe-path的EXE当输出，真实宿主普通命令行任务也有当前步骤，造成回退原帧或关键帧无图。诊断首次因WinForms同步上下文未泵消息而挂起，终止自身诊断并清除该上下文后复验；不计作产品缺陷。源码/证据位于忽略目录Artifacts/pr12-audit-probe。
- git merge-tree只读检查显示产品代码可自动合并，cli/tests/ModelMetadataUi/Program.cs与两份操作记录有冲突，尚未实际合并/组合运行。报告docs/pr12-review.md给出发现位置/复现/建议/验证边界，建议两项修正后合并。未向GitHub提交审核消息/评论/批准或修改PR。
- 当前快照/TODO/Git及中文进度同步，本轮报告记录单独提交保存后核对干净工作树。版本仍1.3.13，无版本迭代记录变更，无push/tag/Release/正式安装修改。源码已保存，继续或切换工具/设备前建议核对Git提交与远端同步状态。


### 2026-10-20 15:24 Codex：修正PR12、组合验证并准备合并部署

- 用户明确授权修正后合并并安装本机3FUI测试，覆盖前轮仅审核限制；不扩展为新版本发布。读取AGENTS/INDEX/STATUS，git pull --ff-only最新，main740fe15干净且领先origin3；PR12仍c68cb93/OPEN。本机3FUI6.2.38路径C:/Program portable/3FUI/3FUI可读，初查无宿主/增强任务进程。
- 项目内Artifacts/pr12-review从固定头建立codex/pr12-preview-fixes，修正FPS失败不缓存0及中转命令输出路径，两项产品改动与四项回归提交dbf7e24。普通插件build0警告0错误，29项预览通过。
- main执行git merge --no-ff --no-commit修正分支；产品代码自动合并，Program.cs两处冲突完整保留image/echo及previewfixture/preview-engine入口；STATUS和中文进度冲突保留双方并按时间排列会话。冲突原始字节存Artifacts/pr12-merge-conflicts，逐会话对比索引两侧原文均保留。
- 组合版完整solution publish成功；复用项目内localhost提供已校验aria2缓存，生产URL不改。图片参数/详情、DPI96/120/144/192往返、HostRuntime、18倍率UI、29预览、110项第三方打包/隔离安装/API11、两种宿主名安装/回滚及六项真实FFmpeg转发通过。产物/日志Artifacts/local-test-20261020。没有长视频或GPU测速。
- 更新审核报告，将原发现标为已修复但保留初审证据。准备保存带PR完整祖先的merge提交、普通push origin main使远端PR合并，再重建最终载荷并备份覆盖本机。版本1.3.13不变，配置/模型/独立组件须核对保护，最终安装与远端SHA结果后续追加。


### 2026-10-20 15:29 Codex：PR12远端合并、本机安装及收尾

- main以e6524b2保存非快进合并，保留PR12完整祖先及dbf7e24修正；git push origin main成功472d62f→e6524b2，gh回读PR12 MERGED（mergedAt2026-10-20T07:24:12Z）。此前两组d7441ae/99ed3d9及审核记录也随main同步，无force或新版本Release。
- 从合并提交再次完整publish至Artifacts/local-test-20261020，确保最终载荷来自合并源码；生产下载源保持，项目localhost缓存仍经固定SHA校验。此前组合29预览、图片参数/详情、多DPI、宿主/18倍率UI、110打包/隔离安装/API11、安装两名/回滚、六FFmpeg转发全部通过；最终重建只改变提交元数据，部署逐文件核对最终ZIP，不宣称完整宿主实际运行或新长视频测试。
- 部署前再次确认无宿主/增强任务，不结束任何用户程序；对45个载荷目标中既有文件逐项备份并hash验证至 `C:\Codex Program\3fui plugin\Artifacts\local-test-20261020\backup-20261020-152721`。使用最终内部便携载荷--install-folder/--quiet/--skip-legacy-cleanup安装，保留现有事务回滚且不跑旧文件清理。未写Settings或插件配置/用户清单/模型/Python/RTX目录。
- 实际安装45文件逐项SHA与最终手动ZIP一致；5个存在保护文件hash前后相同；157个模型文件相对路径/长度/mtime_ns清单完全相同，不对整个权重做无必要hash。aria2/7zip在部署前与载荷相同；配置保持。CLI --version=1.3.13，ctypes按插件同样加载标志调用FFF3FP_GetApiVersion=11。CLI hash 0d0678700e742c9cbc4a95670798dbab303dbb89e33953b48e015161d25ac985；DLL hash 9ca2c588ab46b5d77e083d8f60f606a3a106dba3349b66aeaef96b5bab449bf4。完整证据local-deployment.json及deploy-local.py保存在忽略目录。
- 没有启动3FUI，由用户重开验收。旧文件可由项目内备份恢复；无已发布标签或资产变动，仍是1.3.13本地测试版。VMAF模型自动枚举、ARM架构识别建议及旧低显存问题均不因此关闭。临时localhost依赖服务已关闭。
- 更新PR12报告结论、STATUS当前快照/环境/TODO/Git和中文进度；不改版本迭代记录。随后提交并普通推送收尾记录，核对远端HEAD与本地一致、主工作树及修正worktree干净。工作已保存，无需用户额外提交本轮内容；继续或切换工具/设备前可确认Git状态。


### 2026-10-20 15:41 Codex：准备1.3.14正式发行

- 用户明确授权“发布1.3.14release”，覆盖仅本机试用限制；同工具续接，读取AGENTS/INDEX/STATUS及发布流程，git pull --ff-only最新、main50be815/工作树干净，v1.3.14不存在。凭据只通过工具状态核验，无明文token写入；pwsh7/.NET10.0.402/GitHub与ModelScope CLI可用。
- 版本两项目同步1.3.14，分类Release Notes包含宿主名称、图片参数/详情、PR12及审核补修、原生工具转发，并明确VMAF枚举尚未解决；旧当前1.3.13完整移入版本历史。计划完成后端逐文件审计、完整publish/必要门禁，再冻结五资产、提交标签与发布双源运行/单GitHub源码，并验证远端哈希。
- 不新增ARM实现，不改变模型/画质参数，不追加长片或GPU测速；后端是否重发以现场目录审计为准。当前记录/版本准备将先提交保存，正式发布仍未完成。

### 2026-10-20 16:16 Codex — 1.3.14正式发布与本机升级

- 授权：用户明确“发布1.3.14release”，沿用已合并修正、本机安装测试授权；无额外确认或子代理。
- 源码：6fe8545同步CLI/插件Version、分类Release Notes及版本记录；main与注释标签v1.3.14已atomic推送。GitHub正式Release五项资产、ModelScope白名单六文件及Models备用EXE均发布，源码ZIP仅GitHub，旧发行资产未覆盖。
- 后端审计：直接比本机目录发现9个CLI释放脚本差异，均逐字节等于当前cli/embedded-tools；候选目录为安装后端快照，仅将CLI覆盖脚本恢复原已发布基线并排除新增CLI脚本，不改原安装。其余29,709文件逐项SHA256比较UNCHANGED，审计与差异证据位于Artifacts/release-1.3.14/backend-audit、backend-runtime-overlay.json；独立后端仍2026.09.30.1，不上传Python/RTX/模型或空channel。
- 构建：完整publish通过，110项源码/二进制/安装API11分离检查通过。Burn验收发现WiX沿用旧1.3.13载荷，强制-t:Rebuild后重新分发本地安装器，正式上传前实际安装hash/回滚/无缓存登记全通过；未覆盖任何已公开发行资产。
- 必要门禁：发布5项、Backend更新6项、安装两宿主名/回滚、自更新/保护组件、Burn、下载队列/组件状态/队列UI、宿主/滚动/DPI/18倍率UI、图片参数与错误详情、29预览、双LakeUI5.110/5.112实际GPU换图、9项ordered-backend Python通过；日志与checks-summary位于Artifacts/release-1.3.14。不追加长视频推理或历史性能对比。
- 远端验收：GitHub latest=v1.3.14、非草稿/非预发行、正文与stable说明完全一致。GitHub5项、ModelScope4项及Models备用EXE共10项实际下载大小/SHA256与冻结asset-hashes一致；API版本目录恰3个运行文件、无源码；Backend channel仍2026.09.30.1/两条旧补丁。真实插件更新器故障注入：GitHub查询失败转线上ModelScope清单通过；ModelScope包失败后执行GitHub下载分支，隔离HTTP端点提供已从GitHub实下载并验证SHA的发行EXE，最终插件校验SHA通过。GitHub线上单连接下载受本机网络限制未完成，不能宣称真实线上第二回退端到端通过；GitHub五资产另用aria2直连分段实下载并核验通过。初始代理TLS失败及未完成单流日志保留。
- 本机：C:\Program portable\3FUI\3FUI正式升级1.3.14，45文件与最终ZIP逐项hash一致，5保护项与157模型清单/大小/时间保持，CLI --version和FFF API11通过。备份C:\Codex Program\3fui plugin\Artifacts\release-1.3.14\local-install\backup-20261020-155804；证据Artifacts/release-1.3.14/local-install/local-deployment.json。未自动启动3FUI，用户实际窗口验收待完成。
- 边界：VMAF内置模型自动枚举、原生ARM宿主支持/架构保护、6GB/1080p/4x保存OOM及旧版同条件性能差异未解决；不把原生FFmpeg转发等同全部质量评测修复。
- 收尾：本文件快照/TODO/Git/环境和本条、中文工作进度及版本记录更新，随后普通commit/push记录并核对主工作树干净、远端HEAD一致；无需额外保存本轮改动，后续新工作再考虑Git提交。发行标签保持6fe8545。

### 2026-11-02 19:33 Codex：审查PR13、PR14、PR15

- 按用户“审查一下几个pr”，使用AGENTS、INDEX、STATUS与HandShake定位为新Codex会话。git pull --ff-only已最新，main/origin/main=a4f4bf0、启动干净。GitHub连接器列出三个OPEN PR并取固定SHA；commit statuses为空，不宣称远端CI通过。
- 审查头：#13 ea56d0b99969dd9bd429afbdc750447a6e123aee；#14 22f05408ac91c03c22b8b58f61f0e43b883d2e14；#15 9cefb618fd5e3ff9842eea452e11974e43ad5bc9。git fetch后在项目Artifacts内detached检出，主线产品未修改；三组git merge-tree --write-tree均无冲突，没有实际合并或组合运行。
- #13 P2：VideoEncodingDefaults仅识别:v形式，合法-c:0/-codec:0被误判并追加SVT覆盖。PR CLI --debug-split复现，两种数字选项均错误追加、-c:v:0对照正常；真实FFmpeg -c:0 ffv1及ffprobe确认该选项有效。
- #15 P2：新手动ONNX入口不读能力约束，现有RunTensorRtConversion只传输入/输出目录，不传input-multiple。四个RealHatGAN清单声明16、实际metadata为空且高宽动态；默认1080不满足。无metadata/16倍数动态小图经PR真实转换器GPU在64x56失败，传--input-multiple16后64x64构建序列化成功；未完整编译四个大型模型，不将小图验证扩大为全部模型验收。
- #14无已发现阻挡项。现场宿主已6.2.43；从正式EXE读取托管程序集至项目忽略目录，用独立进程实例化真实评测控件、新DLL RepairAsync和真实FFmpeg，17原始标识恢复24个可用项且AUTO保持。首次探针传斜杠路径被一致性保护拒绝，改用与生产Resolver同样规范化路径后通过，不计为产品缺陷。既有24项HostRuntime通过，未重复完整评分/全部竞争场景。
- 构建：三个普通Release插件均0警告0错误，固定FFF缓存2026.8.19经SHA校验；首次错误指定8.19导致下载失败，纠正路径后通过。#13/#15 CLI DesignTimeBuild=true/SelfContained=false托管构建0警告0错误，不称完整发行包；#15能力6项/用户导入9项通过。未执行长视频/GPU吞吐或大型模型压力测试。
- 报告docs/pr13-pr15-review.md及本文件快照/TODO/环境/Git/本会话、version/工作进度.md已更新；版本仍1.3.14，不改版本迭代记录。证据/独立探针/程序集/Engine在Artifacts/pr-review-20261102；不纳入Git，不覆盖安装/模型/后端。
- 最后执行git diff --check、UTF8/原字节保留与Git状态检查。主线未提交报告及两份记录，工作树非干净；PR工作树产品文件保持不变。未GitHub评论/审核提交、修复、合并、提交/推送、部署或发布；建议修正#13/#15后复核，继续或切换工具/设备前考虑Git提交保存审查记录。

### 2026-11-02 19:55 Codex：修正并安全合并PR13/14/15、组合测试

- 用户明确授权“修正后安全合并，并测试”；同工具续接，重读AGENTS/INDEX/STATUS、HandShake和审核报告。git pull --ff-only已最新，启动仅保留上轮三份审查文档，先提交b625fd8；没有其他用户改动。GitHub回读三PR保持OPEN及固定审核头，未额外申请确认或调用子代理。
- 在项目内原审核worktree建立codex/pr13-encoder-fix、codex/pr15-converter-fix。PR13补修7b0ea06：按后端视频固定为输出第0路识别-c:0/-codec:0，避免音频数字流抑制视频兜底；ModelMetadata增加数字视频、仅音频及最后选项覆盖检查，CLI实际debug-split与真实FFmpeg/ffprobe两选项均保持FFV1。
- PR15补修0422327：CLI目录协议增加inputMultiple，取内置/用户/检查后的统一能力；插件手动ONNX按相对模型ID读取同一协议，将倍数传给子进程，PTH路径保持。ModelMetadataUi新增7项实际协议/旧字段默认/中文含空格参数跨进程回读检查通过；没有另建一套能力清单或硬编码HAT名称。
- main创建恢复点codex/pre-pr13-pr15-20261102；无冲突合并补修PR13（3c2fb3f）、PR14（4a50f0b）、补修PR15（2edcfb1），保留三个原始PR祖先和独立补修，不改fork分支。最终产品提交2edcfb129945b948ddfcd2d5962f4dd2c5533972。
- 完整dotnet publish VideoEnhancer.slnx -c Release -p:ArtifactsDirectory=Artifacts/pr13-pr15-merged成功，包含CLI、插件、ZIP、源码包和WiX；生产aria2 URL首次EOF产生MSB3924后自动重试成功，不改下载源或绕过哈希。110打包/实际项目内安装/FFF API11、安装两宿主名/回滚、自更新/保护组件/回滚、Burn实际安装及缓存/登记清理通过。没有发布资产或覆盖正式安装。
- 组合版：22项模型能力/导入/HDR Python回归、转换7项、宿主24项、图片参数/错误、29项预览、倍率/解析/编码缺省检查及六项真实FFmpeg透传通过。一次用dotnet直接运行测试DLL使Environment.ProcessPath指向dotnet而非测试apphost，改用测试EXE后通过；自更新测试首次漏传-Version，补1.3.14后通过，均为测试调用问题，不计产品缺陷。
- 实际GPU：项目内runtime复制正式后端源码、Python解释器目录junction仅用于只读依赖，缓存/临时文件都在项目；只复制0.7MB的真实SPANF3 ONNX。合并EXE自动编译/验证Engine→RVE→FFmpeg，两帧96x64输入得到192x128两帧；第二次明确命中已验证缓存，ffprobe计帧/尺寸通过。没有长视频、吞吐基准或大模型压力测试。
- 手动GPU：用无metadata且要求16倍数的小ONNX图放入隔离目录对应内置能力项，从合并EXE实际JSON目录读取16，经合并DLL真实CreateTensorRtConversionStartInfo启动转换器，默认1080高对齐1088，1920x1088 Engine序列化成功。该夹具验证能力传递，不冒称四个大型HAT逐一GPU验收。
- PR14组合实测：独立进程加载实际宿主6.2.43及合并DLL、真实FFmpeg，恢复24模型项且AUTO保持；未操作用户运行中的宿主。证据在Artifacts/pr13-pr15-merged/vmaf.log。验证汇总checks-summary.json、构建/门禁/完整GPU日志均留该忽略目录。
- 本文件快照/TODO/Git和中文进度、审核报告已同步，版本仍1.3.14，不改版本迭代记录。git diff --check及UTF8/历史记录保持检查后保存文档并普通push，再回读三个PR与远端HEAD收尾。没有安装本机3FUI、Release/tag或后端/权重升级；后续部署和用户实际宿主验收不在本轮测试结论内。建议每步继续前核对提交，源码补修和合并均已保存。

### 2026-11-02 19:57 Codex：远端合并回读与收尾

- git push origin main正常完成a4f4bf0→1e9e2ed，包含全部PR祖先、两个P2补修、三次本地merge及审查/测试记录。没有force、改写fork或新增Release/tag。
- GitHub连接器回读PR13、14、15均state=closed且merged=true，合并时间2026-11-02T11:57:13Z（北京时间19:57:13）；不以单纯本地merge替代远端完成判断。HEAD、origin/main和git ls-remote均1e9e2ed；主工作树和两个补修worktree干净。
- 产品源码自2edcfb1未变化，仅报告/STATUS/中文进度文档收尾；前条完整构建与必要验证继续适用，不重复测试。所有产物与独立测试在项目Artifacts/pr13-pr15-merged，没有覆盖本机正式安装或源模型/后端。
- 当前快照/TODO/Git及报告、中文进度已补远端成功结果；收尾普通文档commit/push后最后核对干净及远端SHA一致。用户请求的修正、安全合并和测试完成，版本保持1.3.14；全模型和长视频、用户实际宿主可视验收不冒称已完成。工作已提交保存，继续或切换工具/设备前可核对Git，无需重复提交本轮内容。

### 2026-11-02 20:04 Codex：本机部署PR13/14/15候选供用户测试

- 用户明确“部署到我本机测试”。同工具续接，重读AGENTS/INDEX/STATUS、HandShake、组合测试证据及旧部署脚本；git pull --ff-only最新，main/origin/main94091e1干净。当前产品与已完整publish/110打包/安装/回滚/Burn及GPU验证的2edcfb1无代码差异，不做无必要重建和重复测试。
- 只读核对实际宿主C:/Program portable/3FUI/3FUI存在且6.2.43；初次、正式安装前及部署后均未发现宿主/增强进程，没有强制结束用户程序。候选EXE/DLL与已验证ZIP一致，aria2/7zip已安装与载荷hash相同，独立组件不降级。
- 部署脚本及日志在Artifacts/pr13-pr15-merged/local-install。先逐项备份45载荷目标既有文件并校验hash，同时备份9个CLI内嵌辅助脚本和6个现有兼容脚本，备份目录C:\Codex Program\3fui plugin\Artifacts\pr13-pr15-merged\local-install\backup-20261102-200411。再使用已通过隔离安装验证的完整PortablePayload --install-folder/--quiet/--skip-legacy-cleanup安装，沿用内置事务回滚、不执行旧版清理。
- 安装45文件逐项SHA与候选ZIP一致；5个保护文件hash前后相同（Settings、插件配置、用户模型清单及独立组件按存在项核对），157模型相对路径/大小/mtime_ns清单保持。CLI --version=1.3.14，实际FFF3FP_GetApiVersion=11。
- 为保证手动转换页即刻可用，经安装EXE --list-model-catalog -backend onnx --json同步配套脚本并回读目录：28个ONNX项，RealHatGAN约束inputMultiple=16。9个内嵌脚本逐项hash等于当前源码，15个备份脚本中仅inspect_upscale_models.py和convert_tensorrt.py实际更新，6个兼容加载器及其余脚本保持；初始化后再次核对保护文件及模型清单未变。没有更换Python环境、推理后端包、RTX组件或权重。
- 部署EXE hash=e1f16c16bcd09ac8f670ff30da662679ca3c3606a3bc07c20cf0ba52b8e3c423；插件DLL hash=74db883c6080382e07aa0f0f360ce2656d53e46cca41368c7420f269cda44f1f。完整证据local-deployment.json，包含所有目标before/after/expected及脚本变化、保护项和备份位置。
- 没有启动3FUI，由用户重开实际测试HDR/默认编码、VMAF模型和ONNX TensorRT。仍为1.3.14本地候选，不创建或覆盖远端Release/tag，不改版本迭代记录；已有合并测试结论不等同用户宿主可视验收。
- STATUS当前快照/环境/TODO/Git及本会话、中文工作进度和审核报告已补部署结果。git diff --check、UTF8与历史会话保持校验后普通commit/push，最终确认本地远端SHA一致且工作树干净；工作会保存提交，用户无需重复提交，继续或切换设备前可核对Git状态。

### 2026-11-02 20:17 Codex：准备1.3.15正式发布

- 用户明确发布新Release并要求Z+1，按当前SemVer1.3.14递增补丁号为1.3.15；同工具续接，读取AGENTS/INDEX/STATUS、HandShake和release/发布流程.md，用户实施方向明确不重复确认。git pull --ff-only最新、main12e0997干净，远端最新v1.3.14且v1.3.15不存在。
- 两项目Version同步1.3.15，分类说明涵盖PR13/14/15及两项补修，原1.3.14当前版本记录完整移入历史。准备先保存版本提交，再完整构建及必要门禁，冻结五资产后发布，不覆盖已公开旧版。
- GitHub凭据可用；当前ModelScope新CLI没读取旧会话，复用已存git凭据仍被OpenAPI返回401，SDK无有效cookie。已异步请用户本机modelscope login，无令牌写入文件/日志，等待期间继续本地准备。
- 对本机后端创建项目内只读硬链接快照，九个CLI内嵌覆盖脚本逐字节对当前源码确认后在快照解除链接、恢复已发布后端基线；不改真实安装。独立后端逐文件审计进行中，是否重发依据实际结果，不以两个相同目录跳过。
- 版本/说明与记录将提交保存；尚未上传、打标签或发布，现有本机1.3.14候选保持。后续保存发行验证/双源校验与本机版本状态，结束前必须更新STATUS及中文进度、核对Git同步。

### 2026-11-02 20:43 Codex：1.3.15正式发行、双源验收及本机升级

- 用户授权发布新Release、Z+1及会话内既有本机部署，按1.3.14→1.3.15执行，不覆盖旧版本；HandShake/AGENTS/INDEX/STATUS与发布流程已读取，无子代理或重复发布确认。版本准备21436b7含两项目Version、逐行分类说明和保留完整1.3.14历史的版本记录；main和注释标签v1.3.15以atomic普通推送，标签固定21436b7。
- 功能：PR13默认SVT y412编码与提前检查、HDR保存/入队状态；PR14 VMAF内置模型恢复；PR15 ONNX TensorRT选择/自动编译/缓存。包含数字第0路编码器保留和手动转换统一尺寸倍数补修，相关产品代码已在前序2edcfb1通过实际GPU小视频、缓存与手动约束图检查；本轮只改版本/说明，不冒称重新完成全模型或长视频性能验收。
- 后端：对本机真实目录创建项目内只读硬链接快照，9个CLI管理脚本逐字节等于当前资源后解除快照链接、恢复已发布后端基线，原安装未改。prepare-backend-update逐文件SHA审计UNCHANGED；独立Backend仍2026.09.30.1，不上传Python/RTX/模型或新channel。快照、覆盖说明与审计在Artifacts/release-1.3.15。
- 构建：build-modelscope-release完整solution publish及110项源码/二进制/隔离安装/API11通过；WiX在最终冻结前显式-t:Rebuild并更新本地分发/镜像暂存，Burn真实安装hash/回滚/无缓存登记通过。安装两宿主名、自更新/保护组件/回滚由发布脚本再次通过，资产均来自本版最终载荷。
- 必要门禁：release-gates、backend-updater、ordered-backend Python、下载队列/组件状态/队列UI、宿主24项、滚动/DPI/倍率UI、图片参数/错误、29预览、双LakeUI5.110/5.112 GPU换图、22模型/导入/HDR Python、转换7项与Python脚本语法均通过；checks-summary.txt及日志留项目内。不运行旧1.1.0的历史大矩阵或新增长视频测速。
- 认证：新ModelScope CLI开始未读到有效OpenAPI凭据，复用旧git token被401拒绝，SDK无有效会话，已向用户请求本机登录并继续构建。用户回复“已登录”后whoami=AerithDream，上传正常完成；不把令牌写入脚本、日志或仓库。
- 发布：GitHub Latest=v1.3.15，非草稿/非预发行，正文与stable notes逐字一致，五项正式资产。ModelScope本版运行目录恰3文件，白名单上传恰六文件（运行3+stable/说明/README），模型页Plugin/videoenhancer.exe同步；完整项目/第三方对应源码ZIP仅GitHub，未上传历史资产或删除旧文件。
- 远端：GitHub5、ModelScope4、Models备用EXE共10项实际下载大小/SHA256与asset-hashes.json完全一致。Github源码ZIP初始aria2/gh单连接下载停滞，已结束本轮自己的停滞进程；使用pip随带truststore调用系统证书，新的HTTP Range请求分段取回后按完整大小/SHA核验成功，不关闭TLS、不以API digest替代实下载。ModelScope README优先级/无源码约定及后端channel仍2026.09.30.1/两条历史补丁通过。
- 回退：实际插件故障注入时GitHub查询失败读取线上ModelScope 1.3.15清单成功；ModelScope包失败后进入Github下载分支，以本地隔离端点提供已从GitHub实际下载并验SHA的正式EXE，插件最终SHA校验通过。不能将该隔离分支测试称为真实线上Github单流回退端到端通过；临时18877服务已停止。
- 本机：正式1.3.15已使用最终内部便携载荷备份后安装，45文件逐项SHA对正式ZIP一致、5保护项hash及157模型清单/大小/时间保持，CLI --version/API11/28项ONNX目录/HAT倍数16通过。配套9脚本均匹配资源，15脚本备份及变化记录齐全；没有更换Python包/RTX/权重，没有启动3FUI。备份C:\Codex Program\3fui plugin\Artifacts\release-1.3.15\local-install\backup-20261102-203059，证据local-install/local-deployment.json。
- 本文件快照/TODO/Git/环境、中文进度和版本记录已更新；仅文档收尾提交推送，最后核对主工作树干净及远端SHA。发行标签不移动，公开资产不再构建覆盖；工作将保存，无需用户额外提交，后续新工作可先考虑Git提交。ARM原生宿主/架构保护、旧6GB/1080p/4x保存OOM及同条件旧新版性能差异仍保留。

### 2026-11-08 14:19 Codex：审查RVE高位深候选，确认16bit主链路目标

- 用户提供下载目录RVE-high-bit-depth-20261108.zip要求检查，并补充“抛弃8bit精度，拥抱16bit高精度链路”；按明确方向执行只读审查，没有将其扩大为自动实施、部署或发布授权。使用HandShake2.1.0-beta、AGENTS/INDEX/STATUS，识别新Codex会话；git pull --ff-only将0034eea快进3902108，启动干净。
- ZIP SHA256=e72eb55982e764865986121f3438aae0e26cde89e34a11d3e4a4e02a4c18fdd2。仅解到项目Artifacts/rve-high-bit-depth-review-20261108/candidate，对照实际安装python/backend与当前嵌入资源；393项清单hash一致、334个Python AST通过。Python3.14提示第三方旧转义SyntaxWarning，无语法失败；没有重装依赖。
- 包内确认：PixelFormat仅认-pix_fmt，当前默认-pix_fmt:v yuv444p12le被追加yuv420p10le；中文PNG输入imread=None、输出imwrite=True却写乱码文件名；mean/mean_diff/mean_segmented阈值4时灰阶100→101误判，pyscenedetect对照False；-c:0/-codec:0 ffv1被误认libx264，-c:v:0对照正常；convert_tensorrt回退parse_from_file，主线现有解析回归定向候选后1过2失败（mock/AST，不冒称GPU复现）。
- 整合阻挡：Program.cs内嵌资源仍按hash覆盖旧图片/分段/时序脚本，ordered入口仍来自旧资源；混合分段源切片/拼接仍rgb24。报告单列主帧16bit/模型FP16或FP32/最终10或12或16bit区别、NCNN RIFE明确拒绝、RTX10bit桥接和旧Engine缓存边界，不将预览8bit视为主处理精度下降。
- 验证：使用现有Python3.12运行库只读依赖，时序低内存三例通过；真实FFmpeg RGB48→FFV1/gbrp16le→RGB48保留65536码值，字节完全一致。完整test_high_bit_depth和含Torch的附加探针在原生依赖初始化期间长时间无结束，已核对命令行后停止本轮自有PID29136/5304，未停止用户进程；不能声称高位深测试套件或真实模型推理通过。不新增全模型/长片/吞吐测试。
- 运行环境仅为核对本机Python和FFmpeg能力，不改现有安装、模型/配置/Engine/依赖。初次默认PowerShell配置启动未及时返回，改用pwsh7 -NoProfile对应login=false完成所有后续命令；Python输出显式UTF8，保留中文源文件。审查/夹具/输出均在项目目录，原ZIP未改；无需computer use或子代理。
- 改动仅docs/rve-high-bit-depth-review.md、docs/codex/STATUS.md、version/工作进度.md。保留原历史并更新快照/TODO/验证/Git，本轮版本仍1.3.15，不改版本迭代记录。最后git diff --check和UTF8/原记录保留检查，工作树非干净，未提交/推送；建议继续或切换工具/设备前git提交保存审查记录。

### 2026-11-09 12:58 Codex：高位深实施与GPU核验中途记录、续接PR17

- 延续用户明确实施方向；同意前端与后端一起修改，默认输出由12bit444改SVT-AV1 p6/CRF12/Main/10bit420，仅缺视频编码器时补入。旧fork专用SVT参数实测拒绝scd-min-keyint，已改为通用tune=1:lp=4并实际编码通过；中间链路保持RGB48/FFV1 gbrp16le。
- 主线PR16内存解析保留；包内编码流标识/中文图片/转场量纲已修复，增加当前尺寸Frame工具缓存、TF32关闭/旧Engine缓存指纹、TensorRT能力元数据查询。15个RVE核心源码入cli/third-party/RVE/high-bit-depth并内嵌，前端同步失败即停止而不混用协议；正常入口和现有CLI兼容补修同步。
- CLI与插件0警告0错误；完整solution publish含EXE/ZIP/安装器/源码ZIP已完成，仍为1.3.15本地候选。原高位深5+窗口3通过、新回归9通过、ordered9/segment4/路径解析3（GPU用例在这轮CPU命令跳过）/导入9及默认编码、图片与队列精度参数、15核心释放与重复同步通过；若干首次探针参数/测试夹具调用错误已纠正，不计产品缺陷。
- 普通ONNX与含FFmpeg最近邻段混合短片4096级逐字节一致；混合先发现swscale neighbor误差4码，改zscale point后精确。CPU阶段ONNX曾回退CPU；用户允许GPU后，RTX3060Laptop/6GiB/驱动621.14可用，CUDA与原生TorchTRT加载成功。GPU证据gpu/checks.json：CUDA65536精确、ONNX CUDA4096精确、真实Compact ONNX/PyTorch均14879级，中文ONNX TRT构建和4096精确、真实Compact TRT同14879级且对ONNX CUDA差<=1码。
- GPU额外发现NCNN临时输入被Mat借用，未保留数组会出现NaN或1e14异常值；临时数组/保留数组对照已复现。已在包与内嵌UpscaleFloat保留planar，追加弱引用生命周期回归，尚待稳定GPU重验；不得沿用初版脚本仅检查层级数的NCNN通过标记。
- 用户2026-11-09续接要求结合PR17，已重读AGENTS/INDEX/STATUS并git pull --ff-only最新，正在读取PR和固定SHA。现有工作树均本轮/上轮未提交改动，禁止覆盖。未remote评论/审核/合并、提交/推送、部署/发布；原安装和模型保持。完成后需更新报告/STATUS/中文工作进度，重打包含最终NCNN/PR17的前端候选和后端ZIP，验证清单再收尾。

### 2026-11-09 13:24 Codex：完成RGB48修订、PR17组合与GPU/打包验收

- 用户授权：修正包内问题并保留主线中文ONNX路径、前后端一起修改、默认改10bit420、允许GPU核验；11-09追加结合PR17。重读AGENTS/INDEX/STATUS与HandShake规则，git pull --ff-only最新，保留上轮报告/记录及本轮未提交源码，没有stash或覆盖用户改动。GitHub连接器读取PR17、固定head6b8d700（base3902108）并本地fetch；不提交远端审核、评论或合并。
- 实施：包内流标识像素格式/数字编码器/中文图片/转场量纲/PR16内存解析修复，Frame按当前尺寸/精度转换、TF32构建策略/旧Engine缓存隔离；15个核心入源码并内嵌，图片/分段/时序/ordered入口同步RGB48。前端源切片/拼接/跨后端中间gbrp16le；最近邻改zscale point避免swscale低位偏差4码。新配置默认FP32，半精度明确float16，保留原用户精度选择；NCNN RIFE旧8bit入口拒绝，旧启用配置暂停并保留模型。
- PR17结合：两处LakeUI原生ⓘ及精度说明、明确精度/中间位深相同改动纳入，CLI自动模式均明确FP32（本轮FlashVSR自动策略也FP32）；外部分发的rgb48-v1完整后端保留全部Python并使用自带ordered/segmented。新增owner=external/cli区分外部与CLI维护，完整外部包覆盖时可交还所有权，写入中断会在下次完整重试。两次独立启动、旧后端升级及重复同步、转为外部后保留独立修订均实测通过。
- GPU新增问题：NCNN Mat借用临时NumPy数组，旧代码可产生NaN/1e14异常值。保留planar到extract完成，弱引用生命周期回归、RTX重复输出有限且一致；正式NCNN中文16bit图片输出成功、退出0。原生独立探针清理退出1保留，不冒称原生清理可靠；正式入口沿用既有退出规避。
- GPU：RTX3060Laptop/6GiB/驱动621.14；CUDA65536码值往返精确，ONNX CUDA4096恒等精确；真实Compact ONNX/PyTorch14879级；中文ONNX输入路径实际TRT FP32构建运行、恒等4096精确；真实Compact ONNX→TRT14879级、PTH→TRT14874级，两个Engine对ONNX CUDA参考最大差均1码。PTH分支实际build_engine(disable_tf32=True)构建/序列化/加载通过，不仅测试ONNX原生builder。
- 真实组合：Compact+RIFE4.6两顺序均128x128/gbrp16le、首帧14879级、独立Python文件哈希保持。初始探针误预期4帧，按现有RIFE端点规则改核验实际3帧，没有修改端点算法；总帧数估计/时长关系留报告，不把该样本扩大为任意时长保真。完整FlashVSR/BasicVSR++、全部模型/长片/吞吐与RTX/HDR边界未扩充验收。
- 必要检查：原高位深5/窗口3、新回归10、ordered9、segment4、中文路径解析3（CPU命令GPU单例跳过，另有上述真实GPU）、导入9及编码缺省检查通过；PR17原生图标/文案、图片和队列FP32/显式FP16与真实参数回读、DPI往返通过。CLI/插件0警告0错误，最终完整solution publish成功，110项许可/源码/运行包/隔离安装/API11通过。首次包规则误把核心作为license复制，已排除，源码仍独立打包；两次Github504后改用已存在缓存并始终验证固定SHA，不改URL或略过门禁。各首次夹具/参数/编码器能力假设错误均修正，不作为产品失败。
- 候选：后端1260279字节/SHA f467d0d88da1314c2ee60e92843fc33451a0a333aaf7bc1ad36f34b9de724218，前端18079031字节/SHA 7d90dbc1c2cbcb30f86d7ac7eecd1336d74abfc67d92cc7bb92b31e3d1836eb1；395文件manifest/335Python AST、15核心与入口资源一致，前端EXE/DLL与最终ZIP逐字节一致、Source ZIP包含当前核心及PR17源码。文件及SHA旁注在Artifacts/rve-high-bit-depth-fix-20261108；后端backend-r1.patch供逐项复核。原下载ZIP SHA不变。
- 改动涵盖CLI Program/资源/默认编码/打包缓存与排除规则、RveHighBitDepthSupport、6份辅助Python、15份核心、插件配置/队列/图片/精度提示及必要测试，docs/rve-high-bit-depth-review.md、STATUS和中文进度更新；版本仍1.3.15，不动版本迭代记录。未修改正式安装、用户配置/权重、Python依赖，无新Release/tag、commit/push、远端合并或部署。本轮候选可复核，源码/记录未提交、工作树非干净；继续或换设备/工具前建议git提交保存。

### 2026-11-09 13:41 Codex：启动RGB48完整扩大可用性矩阵

- 用户要求安排矩阵，异步选择“完整扩大矩阵，允许更长耗时”。本轮同工具续接；AGENTS/INDEX/STATUS/HandShake已读取，git pull --ff-only已同步，main/origin仍3902108；保留全部既有未提交源码。
- 隔离Artifacts/hbd-matrix-20261109：前端来自冻结PR17候选，后端来自r1 ZIP；156模型文件硬链接（排除原TensorRT缓存），Python/FFmpeg目录junction只作运行使用。candidate.json保存EXE/后端包哈希，original-models.json保存原权重路径、大小和mtime，模型新增Engine仅写隔离树，正式安装不覆盖。
- 新增cli/tests/high_bit_depth_matrix.py。629例：目录186项×FP32/FP16共372，auto架构54，两顺序108，六超分×两补帧后端×双精度×双顺序48，图片18，tile32与目标1x各12，混合分段3，默认10bit420与NCNN补帧门禁各1。16bit彩色渐变/运动4帧；检查尺寸、4/7帧、像素格式、逐帧色阶/范围/截断，保存实际设备/精度日志。资源不足、CPU退化、超时均不算通过。
- 已生成manifest.json、逐例JSONL/CSV和results.md；逐例落盘支持定向重跑，GPU串行、超时结束该例子进程树。BasicVSR++/CUDA RIFE FP32、Compact CUDA双精度、CUDA/ONNX混合分段auto试运行通过。分段夹具补齐显式混合开关并修正CLI大写JSON字段；最初脚本调用错误已修正重跑，不记作产品问题。
- 完整矩阵正在运行（包含全部70个TRT目录项双精度与5个TRT RIFE双精度）。尚未完成，不把早期通过扩大为全部可用；日志Bit Depth固定仅识别p10le导致16bit摘要误报8，已定位为VideoInfo.py显示问题、未改变冻结候选，待本轮归类。
- 命令：便携Python cli/tests/high_bit_depth_matrix.py --root Artifacts/hbd-matrix-20261109；报告Artifacts/hbd-matrix-20261109/results.md。未提交/推送/部署/发布，无版本变化；建议阶段性git提交。

### 2026-11-09 14:12 Codex：扩大矩阵阶段检查与摘要修正

- 当前结果{'planned': 629, 'completed': 198, 'statuses': {'PASS': 197, 'RESOURCE_OOM': 1}}，完整结果仍运行，不能宣称629例通过。全CUDA超分与补帧目录、NCNN目录42例和TRT RIFE10例通过；FlashVSR FP32确认为6GB资源限制，FP16输出位深/帧数/内容检查通过；默认auto仍坚持FP32，不静默降精度。
- 新增docs/rve-high-bit-depth-matrix.md说明629例构成、可重复入口、精度请求与实际执行区别、资源/CPU退化/超时判定及短片限制。更正初期口头将GMFSS softsplat回退混同精度回退：仅GIMM强制FP32，GMFSS日志实际float16；文档已修正。
- 修正VideoInfo.py仅识别p10le、其他输入位深都显示8的问题；只影响摘要，不参与处理链路。新增到cli/third-party/RVE/high-bit-depth/src/utils/VideoInfo.py，复用FFmpeg像素描述符位深，README核心数量15→16；test_high_bit_depth_regressions.py新增摘要检查，实际FFmpeg描述符验证8/10/12/16bit共7格式通过。隔离summary-fix/backend检查，未修改运行基线，未重复其他已通过回归。
- git diff --check通过（仅既有换行提示）；矩阵清单及CSV/JSONL/日志已逐例保存。工作树仍非干净，没有部署/发布/提交/推送；完整TRT超分、架构/后端组合及图片等仍待跑完。后续若生成修正版候选，应明确r1矩阵结果与摘要修正的验证范围。

### 2026-11-09 14:33 Codex：按用户要求提升至轻量3路并发

- 用户指出GPU余量大并明确“轻量模型3路并发，遇到OOM再单独处理”。检查瞬时GPU8MiB/6144MiB、系统可用内存约32GiB；原全串行对轻量首次构建偏保守，按指令修改调度。
- high_bit_depth_matrix.py新增--jobs 1/2/3、轻量线程池、重型/大尺寸独占屏障；并发OOM先入账并标记待重试，等在途任务清空后独占重试。重试输出与日志独立后缀，不覆盖争用证据；JSONL保存执行模式、最大并发与重试原因。共享夹具生成加锁，结果/CSV/Markdown仅由主线程写入。
- 629个用例ID唯一与语法检查通过。停止旧驱动25884（不结束CLI子树），当前0a3e29318524ead3自然完成但未入账，保留before-parallel日志，使用缓存重新核验。247例断点（246PASS/1RESOURCE_OOM）完整续用，三个轻量TRT任务已同时启动；不重复全目录已通过案例。
- 启动：便携Python cli/tests/high_bit_depth_matrix.py --root Artifacts/hbd-matrix-20261109 --jobs 3；parallel-resume.json记录切换信息，docs/rve-high-bit-depth-matrix.md同步新策略。GPU实测余量与并发OOM后续继续观察，不能把争用OOM当成模型失败。
- 工作树仍有之前所有修复及本轮脚本/文档改动，未提交/推送/部署/发布；建议阶段性git提交，完整矩阵仍在进行。

### 2026-11-09 14:42 Codex：按追加指令尝试轻量5路并发

- 用户要求“轻量模型尝试5路并发”。--jobs扩展至1–5；大型独占与并发OOM独占重试不变，三路阶段实际23例通过、无新OOM，270例断点269PASS/1独占FlashVSR FP32资源OOM。
- 结束三路调度器8636，不结束在途DAT2 FP32 CLI13728，等待自然完成再续跑，避免大型模型与轻量并发争显存。未入账在途案例保留原日志后使用已建Engine再次核验，已有结果和缓存不丢弃。
- 新增test_high_bit_depth_matrix_scheduler.py，五路模拟探针1项通过：轻量peak=5，重型与OOM独占重跑active=1，首次OOM与重试日志独立，JSONL保留9次尝试而summary取8PASS。该检查不加载GPU，也不重复完整产品回归。文档更新五路命令。
- 待在途结束后启动 --jobs 5 并核对实际5进程/显存/完成速度；完整矩阵尚未完成，无部署/发布/提交/推送。工作树非干净，阶段性提交建议仍有效。

### 2026-11-09 14:48 Codex：五路正式续跑并核对资源

- DAT2 FP32在途CLI13728自然完成（日志完成标记/有效视频），未捕获退出码的案例不直接算通过；保留ed959a11dab53b22.before-five.log，后续复用缓存重新捕获退出码与输出探测。
- 当前实际调度器命令--jobs 5，5个CLI进程同时运行，采样GPU3112MiB/6144MiB/57%；首个五路ESRGAN Lite FP32通过，暂未并发OOM。后续看真实吞吐，不以GPU瞬时低占用断言空转。
- 调度同层轻量优先、大型后跑；新增TRT缓存键互斥，auto按FP32归一，补帧区分顺序后的实际输入尺寸，避免相同Engine构建文件竞争。五路/重型/OOM重试探针改动后再次通过（单项，不跑GPU）。CSV字段补execution_mode/configured_jobs/retry_reason；完整JSONL保留切换前后尝试。
- docs/rve-high-bit-depth-matrix.md采用--jobs 5，STATUS与中文进度同步；未提交/推送/部署/发布。完整矩阵运行中，后续需检查全部结果、原模型元数据、冻结后端哈希，并补摘要修正候选打包。建议阶段性保存Git提交。


### 2026-11-09 15:05 Codex：暂停矩阵并准备1.3.16正式发布

- 用户明确先发布Z+1 release、后续再矩阵，追加发行说明不用防御性内容。按1.3.15→1.3.16推进，不重复确认；停止五路调度器，不强杀在途构建，298例断点保存。没有将未捕获退出码的在途案例计入通过。
- git pull --ff-only最新，PR17连接器回读仍6b8d700、open/mergeable；GitHub v1.3.16不存在，gh和ModelScope账号有效。版本元数据同步、逐行功能说明与版本历史准备。受管RGB48核心包含新VideoInfo，共16文件；完整矩阵仍待后续，不在公开说明加入测试/显存限制。
- 接下来保存修复、接入PR17祖先、完整构建和必要门禁、冻结资产，普通推送新标签与双源发布/回读。用户此次授权发布，不据此改动正式安装或自动恢复矩阵。

### 2026-11-09 15:23 Codex：暂停草稿发行，适配LakeUI5.201

- 用户在发布执行期间新增“发布前适配最新LakeUI特性”，原发行意图保持，新增适配优先。立即定位并停止gh release create上传器25872；读取GitHub发行isDraft=true、publishedAt=null，已有EXE/安装器/手动ZIP/stable四附件，源码附件未完成，不宣称已发布。main/tag已atomic推送098db9e，正式安装未变，ModelScope上传尚未开始。
- 前一阶段正式构建0警告0错误，后端29,709文件审计UNCHANGED、110包/API11、安装/自更新/回滚/Burn、release5/backend-updater6/Python24及宿主/图片/DPI通过。UI初次用dotnet DLL启动导致参数回读ProcessPath指向dotnet，改apphost EXE后通过，是调用方式问题。原始权重156文件大小/mtime和隔离后端335Python哈希均保持，5个未入账在途日志归档，不计额外通过。
- 当前同工具续接，重读HandShake/AGENTS/INDEX/STATUS，git pull最新、工作树起始干净。GitHub连接器确认上游Lake1059/LakeUI及README，NuGet官方dotnet package search确定最新5.201.0；网页搜索索引陈旧、NuGet直接HTTP EOF，未据过期GitHub Releases页面认定最新。上游clone固定d844f8d（2026-11-07），源码Version5.201；本机FFmpegFreeUI.exe6.3.0。
- 适配方向：固定编译与测试引用5.201；仅纯布局Grid/Horizontal面板启用SkipWhenFullyTransparent，保留带背景/滚动内容的绘制职责；PixelPreviewImage使用公开强类型PixelPictureCallbackSource及SDR像素语义，替换动态反射工厂。保留宿主提供LakeUI、不在插件包分发DLL的约定。已有插件在5.201下真实预览assign/replace/clear/ownership探针通过，为适配前基线。
- 后续：实现与少量针对渲染/预览/布局的核验，更新功能式发行说明，重建并冻结新附件；草稿和未公开标签的源指向需在最终发行时核对，不能误用旧附件。完整矩阵按用户要求继续暂停，不自动恢复；建议阶段性git提交保存适配。


### 2026-11-09 15:33 Codex：完成LakeUI5.201原生特性适配

- 升级插件vbproj、ModelMetadataUi和PixelPreview探针至固定5.201.0，保留PrivateAssets/all、ExcludeAssets/runtime与宿主提供LakeUI；更新最低编译/运行提示、README、当前第三方说明和发布流程，不改历史记录。
- ModernGridPanel/ModernHorizontalPanel纯布局节点启用SkipWhenFullyTransparent，背景根和SmoothScrollPanel不启用，避免丢失宿主背景或滚动条。外观探针验证透明免绘制、着色后恢复绘制、透明后重新免绘制以及根/滚动呈现职责。
- PixelPreviewImage移除反射/Expression动态工厂，直接使用公开PixelPictureCallbackSource/Source和DrawImage，明确SRgb/传递函数/Bgra32，预览图像仍由页面负责释放。未将8bit预览旁路冒称为16bit主帧；主处理链不变。
- 构建0警告0错误；appearance、dpi、scroll、image通过，覆盖96/120/144/192及往返；新版实际GPU readback红→蓝像素准确，assign/replace/clear/ownership通过。只运行适配相关检查，矩阵未恢复。
- 改动涉及上述插件/测试、SOURCE/NOTICES/README/发布流程、功能式Release Notes与版本记录；之前5资产备份至Artifacts/release-1.3.16/before-lakeui。即将提交适配、完整重建、最终包/安装检查并更新草稿，确保源标签/资产一致。当前用户已授权完成发布，无需再次发布确认；建议继续前保存Git提交，下面会执行提交。


### 2026-11-09 16:54 Codex：1.3.16正式发行、独立后端更新与远端验收

- 同工具续接，重读HandShake/AGENTS/INDEX/STATUS；启动git pull --ff-only显示main=origin/main=c7f46be，v1.3.16标签解引用c7f46be。用户指出看不到后端更新后重新核查：原发行只把16bit核心内嵌到1.3.16并由CLI同步，ModelScope Backend/channel仍为2026.09.30.1，独立后端语义不完整。内嵌机制继续保留以绑定rgb48-v1协议，同时补发正式独立后端版本2026.11.09.1。
- 以2026.09.30.1完整目录为基线叠加r2后端396文件，最终34项差异：11新增、23替换、0删除。完整包3041286511字节/SHA256 4e287f23213665480deba33b6c3d3be5834c97114841655844c0ac55377e8665，prepare脚本解压后与目标目录逐项一致；增量包94003字节/SHA256 ca02985f3a4672a7d81106a0925a538a277f2f0cb762da38949cc79081174462；channel保留09.12→09.19→09.30→11.09三版补丁链。
- 发现并处理升级兼容：插件已运行后可能先写入cli所有权标记，若补丁把external标记当普通新增文件会拒绝。release/build-backend-patch.ps1和prepare-backend-update.ps1新增PatchExcludePaths，保留完整包标记但从补丁排除；release/发布流程.md记录原因。标准旧后端与已有cli标记两种隔离起点均实际应用补丁，状态均为current/2026.11.09.1，业务树与目标393文件一致。
- 按完整包→增量包→channel顺序上传ModelScope Models；3.04GB全量包带断点缓存上传成功，随后94KB补丁和channel提交成功。远端完整包/全部补丁大小与SHA、channel内容完全一致，最新补丁实际下载哈希通过；remote-backend-verification.json保存结果。
- GitHub v1.3.16仍Latest、非草稿/非预发行，五项资产大小/SHA实际下载通过，源码独立下载62967080字节/hash一致；Release正文补入后端2026.11.09.1说明并重新核验。公开标签和资产均未重打或移动。
- 本轮只改后端发布工具/流程与记录，未改运行产品、正式安装、模型或配置；629例矩阵按用户先前要求保持298/629暂停。Git已普通提交59b649a并推送，main=origin/main，工作树干净。


### 2026-11-09 16:58 Codex：确认内嵌核心设计与提交同步

- 复核1.3.16内嵌核心：顶层rve-backend.py与src下15个Python文件共16个，嵌入EXE约18MB运行ZIP中的配套源码，不包含3.04GB完整后端和模型。后端未声明external时由CLI按哈希同步；独立后端先验证rgb48-v1和必要入口，避免帧协议错配。
- 内嵌方案保留为协议同步保障，同时独立后端通道已完成2026.11.09.1发布，避免只更新内嵌副本而用户看不到后端版本变化。后端补丁排除运行期所有权标记，标准旧后端及已有cli标记均通过升级验证。
- 发布工具、流程和记录已提交59b649a并推送origin/main；v1.3.16仍解引用c7f46be，未移动公开标签或冻结资产。629例矩阵保持298/629暂停，本机正式安装未改。


### 2026-11-09 19:44 Codex：完成RGB48矩阵并修复TensorRT FP16黑帧

- 同工具续接；按HandShake要求重新核对AGENTS、INDEX、STATUS、Git与现有隔离证据。原629例完整矩阵最终为614 PASS、11 RESOURCE_OOM、3 FAIL_CONTENT、1 PASS_GATE。11个OOM全部是FlashVSR在RTX3060 Laptop 6GB上的资源边界，没有CPU退化、超时或其他内容失败。
- 3个稳定失败为PTH/AniToon-RPLKSRL、PTH/AniSD-DC-DAT2和ONNX/AniSD-DC-DAT2的TensorRT FP16案例，均正常退出但输出全黑。隔离Engine探针绕过FFmpeg和16bit帧转换后确认，3个FP16 Engine对有限输入均输出0/73728个有限值，对应FP32 Engine均为73728/73728有限值，根因是FP16 Engine数值不稳定而非RGB48链路。
- cli/Program.cs在TensorRT精度解析、Engine缓存键和转换入口对GRL|DAT2|AniToon-RPLKSRL强制FP32；UpscaleTorch.py增加同规则的后端兜底，并拒绝已知模型的旧FP16 Engine，避免直接调用后端时再次静默写黑帧。CUDA路径原有SwinIR|GRL|DAT2|AniToon-RPLKSRL回退保持不变。
- 新建Artifacts/hbd-matrix-20261109-fp16fix隔离候选，EXE SHA256 606218a02d68130ee3cb63d0e2521140c412744d694250d4e2faf1fb9257befb；模型缓存使用硬链接、解释器和运行时组件使用目录联接，后端代码完整复制。原矩阵目录与证据未覆盖。
- 3个原失败ID端到端重跑全部PASS，输出gbrp16le，每帧约1.93万级色阶、范围约5.3万码、裁剪比例0；日志确认请求FP16时加载FP32 Engine。PTH/Ani4K-Compact与PTH/AniScale2-Refiner两个正常对照仍加载FP16 Engine并PASS，回退名单未扩大。
- 受管后端路径实际安装内嵌UpscaleTorch.py，仓库源与安装副本SHA256均为9a94d4840b1c91b6d1f444797b9b6f88f1d74dfb49bf91e42dffee693f0fdc94，运行输出PASS；外部后端仍走ValidateExternal不覆盖，独立后端发布升级与CLI内嵌同步职责保持分离。
- 证据位于Artifacts/hbd-matrix-20261109/results.*与Artifacts/hbd-matrix-20261109-fp16fix/fp16-fix-verification.json。dotnet build cli/VideoEnhancer.csproj -c Release --no-restore为0警告0错误；test_model_capabilities 6项、test_high_bit_depth_regressions 12项、Python语法和git diff --check通过。
- 合并结论为629例中617 PASS、1 PASS_GATE、11例6GB显存OOM、0例已知内容失败；剩余11例不宣称可在该显卡运行。v1.3.16标签/资产和本机正式安装未改，本次作为发布后修复留待后续版本。源码、测试、STATUS、中文进度和矩阵说明已普通提交2e5cad7并推送；main=origin/main，v1.3.16仍解引用c7f46be，工作树在收尾记录提交前仅有本轮文档状态更新。


### 2026-11-09 20:57 Codex：1.3.17正式发布与远端验收

- 按用户“发布新release修复”与“若属产品缺陷则替换17”的明确授权承接已完成发布；重新读取AGENTS、INDEX、STATUS、HandShake并执行git pull --ff-only，启动时main=origin/main=41f7a92且工作树干净。GitHub v1.3.17为Latest、非草稿/非预发行，5项资产；注释标签v1.3.17解引用41f7a92，v1.3.16继续解引用c7f46be。
- GitHub安装器/手动ZIP/源码ZIP的浏览器下载跳转曾长时间收到0字节；认证API资产端点的小Range返回206和正确总长度，随后以8路4MiB Range完整下载。运行EXE 12831808/`db93847910add1a78dc0fba0d5730c688e2e638f3225f2ca29ee9bb9fb3d726c`、安装器16401198/`ea0657b6056dae2b79a20946152b5bd5c7380a28dd57f33610dbf879cd2014b9`、手动ZIP 18080981/`25460dd50a39fc8438089ff1c5dba4a0fa7bbf9d9059d20ad8690ed4bb567f45`、源码ZIP 62967474/`2a720c8c296836c67545e802388d320257403437b699cf484d2f9d6d189b235c`、stable 712/`8e1f6db1388e865fedd10ea72e9ddc80394567cfe8ae12c04ed5a7d3aea44461`均实际下载通过。
- verify-remote.py最终输出`REMOTE_RELEASE_VERIFY_PASS|github-source-only|modelscope-runtime-only|backend-2026.11.09.2`；ModelScope本版运行目录4项及Models备用EXE均实际下载大小/SHA一致，源码未上传ModelScope。Release正文与功能式notes一致，未加入矩阵资源限制或防御性验证内容。
- 后端channel已回读latestVersion=2026.11.09.2，完整包远端Range总长2645835588与channel一致，tree中的4段补丁大小/SHA一致；最新27356字节补丁实际下载SHA256 `48c106318677af5ebc3ee0dce202afde15d9ff6a8924c2e87e694692f0cbc7a3`通过。
- 首次从旧完整包抽取2026.11.09.1真实基线做补丁应用时，验收命令把coreRoot误设为`python`目录，更新器因此找不到业务文件并提示改用完整包。核对BackendUpdateManager.PythonRoot=coreRoot/python后修正测试树层级，同一远端补丁成功输出`BACKEND_PATCH_COMPLETE|2026.11.09.2`；4个替换文件目标SHA、版本标记previousVersion=2026.11.09.1及Python 3.12.9健康检查全部通过。该失败属于验收脚本构造错误，不构成产品缺陷，故不替换v1.3.17。
- 本轮只更新STATUS、中文工作进度和版本迭代记录的正式发布状态；已公开资产、标签、运行源码和本机正式安装均不重建/覆盖。收尾提交推送后核对工作树干净、main=origin/main及两个发行标签解引用不变。


### 2026-11-09 21:19 Codex：修复模型下载页重复后端

- 用户报告模型下载页出现两个完全相同的“Backend 后端”。复现确认远端普通模型列表同时返回`Backend/python_20261109.7z`与`Backend/python_20261109_2.7z`；下载页对每条Backend文件都应用相同更新状态，因而生成两个同名行。这与GitHub/ModelScope双源本身无关。
- `ModelRepositoryClient.FetchRemoteModels`不再把任何`Backend/*`文件混入普通模型目录，后端版本、增量路由和完整包仍由独立channel与状态接口管理。`ModelDownloadPage`固定从`--backend-status`创建一条`Backend/update`行，同时忽略旧CLI可能返回的Backend普通文件，避免版本命名变化再次产生重复。
- CLI与插件Release构建均0警告0错误，目标下载目录契约通过；重建后真实ModelScope列表的Backend普通文件行为0，页面源码确认合成项只追加一次。完整测试文件的既有LakeUI5.110断言已过期且与本修复无关，不使用它作为本轮失败结论。
- 修复提交为d4f4593，本轮不提升版本或发布；按用户要求保留到下一个版本统一合入发行。已公开v1.3.17标签和资产保持冻结。


### 2026-11-14 13:18 Codex：定位后端增量更新设备差异

- 同工具续接；重新读取AGENTS、INDEX、STATUS和HandShake，执行`git pull --ff-only`，启动时main=origin/main=83c5f12且工作树干净。用户报告部分设备应用增量补丁、部分设备要求下载完整包，但没有提供具体设备样本。
- 复核调用顺序确认`--backend-status`与`--update-backend`先返回；普通视频、图片和模型探测命令才调用`EnsureInterpolationSupportScripts()`。`RveHighBitDepthSupport.Install()`会更新内嵌核心并保留旧`.videoenhancer-backend.json`标记。
- 哈希对照确认`v1.3.16`提交c7f46be的`UpscaleTorch.py`（工作树CRLF）为`fa95f86ae21d5b6e8380ebe89e1a86c6baceecd866ff87586d01467025e97e19`，等于09.30→11.09.1补丁目标；`v1.3.17`提交41f7a92为`9a94d4840b1c91b6d1f444797b9b6f88f1d74dfb49bf91e42dffee693f0fdc94`，等于11.09.1→11.09.2补丁目标。
- 隔离矩阵复现两条确定性路径：原版09.30.1未先运行v1.3.17时，两段补丁退出码均0并到达current/11.09.2；标记为09.30.1但已先运行v1.3.17时，第一段补丁退出码1，`ValidatePatchFiles`明确报告UpscaleTorch.py旧哈希不匹配，`ApplyBackendPatchArchive`输出BACKEND_FULL_REQUIRED。无版本标记且先同步核心的后端可由单文件哨兵误判为11.09.1，跳过第一段后因新增说明文件不存在失败。
- 新增`docs/backend-incremental-update-diagnosis.md`记录调用链、复现矩阵、哈希证据、临时失败归并问题和建议修复。诊断产物位于`Artifacts/backend-patch-diagnosis-20261114/`。本轮未修改CLI/插件运行代码、正式安装、后端channel或公开资产；v1.3.17继续冻结，不重打标签。
- 建议下一版本让更新器预读完整补丁链，接受文件已等于后续补丁目标哈希的状态，并增加“09.30.1标记+已运行v1.3.17”回归；无标记旧版应结合新增文件/多文件指纹判断，而非只依赖单个哨兵。结束前运行git diff --check，仅存在仓库既有的LF/CRLF提示。
- 诊断记录已本地提交，工作树干净；main较origin/main领先1个提交，本轮未推送。远端v1.3.16仍解引用c7f46be，v1.3.17仍解引用41f7a92，公开标签未移动。


### 2026-11-14 13:30 Codex：实现后端增量更新版本链修复

- 承接诊断继续实现。`cli/BackendUpdateManager.cs`增加可选后续目标哈希集合；补丁替换文件若已是同一路径后续补丁的目标值，则保留并由后续段推进版本。
- `cli/Program.cs`将增量更新改为先暂存整条链的下载、大小/SHA校验、解压、清单解析及通道版本连续核对，再开始事务应用。行内记录每条后续补丁的目标哈希，并在应用当前段时传入。
- 对无版本标记后端增加受限回溯：仅当首个补丁因“新增文件已存在”“待更新文件不存在”或“旧文件SHA256不匹配”失败，并且`ApplyExtractedPatch`事务已回滚且版本标记仍不存在时，查询通道上一层补丁并重试；文件锁、权限、健康检查或取消等临时错误不会触发回溯。
- `release/test-backend-updater.ps1`增加场景7和8：标记为旧版但文件已提前到后续目标、无标记且单哨兵误判到较新起点并需要回溯。该测试当前8/8通过，原有冲突拒绝、健康回滚、中断恢复、完整包和幂等场景保持通过。
- `cli/VideoEnhancer.csproj` Release构建0警告0错误；当前SDK为11.0.100，首次`--no-restore`因缺win-x64运行时包失败，执行正常restore后构建成功，属于本机依赖缓存，不是源码问题。
- 真实隔离复验：`Artifacts/backend-patch-diagnosis-20261114/repro-0930-synced-v1317`从09.30.1标记开始直接完成两段补丁；`repro-0930-no-marker-synced`先从误判的11.09.1首段失败，再自动调整到09.30.1并完成两段。二者都输出`BACKEND_UPDATE_COMPLETE|2026.11.09.2`，最终状态`current`。
- README、发布流程和诊断报告已同步新行为。修复候选已本地提交，工作树干净，main较origin/main领先2个提交；本轮未推送、未提升版本、未发布，也未修改正式安装、后端通道或公开标签。


### 2026-11-14 13:41 Codex：部署补丁链修复到本机3FUI测试

- 用户明确要求部署到本地3FUI测试。启动时重新读取HandShake、AGENTS、INDEX、STATUS并执行`git pull --ff-only`；main=origin/main=83c5f12，已有本地修复提交6eeb632、bf142a5并领先远端2个提交。
- 使用本地候选的官方`--apply-update`事务更新`C:/Program portable/3FUI/3FUI/Plugin`，输出`UPDATE_COMPLETE|1.3.17`。安装EXE与插件DLL的实际SHA256分别为`b095dc9b7f9f430fbf2b7c720cb60503f9b38b75f64b6eb729db2c57a207db31`和`4aad6b84bf84fc46ef816bf8918369e5d2ff104b176fb46e57b929accecbfb6f`，均与构建候选一致。
- 已安装CLI实际回读为`1.3.17`；`--backend-status --json`返回`state=current`、installed/latest均为`2026.11.09.2`。`--list-user-models --json`能正常读取现有用户模型，后端/模型配置及独立组件保护哈希保持。
- 交接摘要中的模型检查路径曾误写为`Plugin/videoenhancer/python/models`，因此部署JSON一度记录0文件。复核实际目录`Plugin/videoenhancer/models`为157文件、10,796,183,134字节；已修正证据JSON，改为部署后实测统计并明确部署前未生成完整模型清单。更新事务源码只迁移/替换EXE与插件DLL，现有应用根下的models不进入替换路径。
- 部署前备份位于`Artifacts/local-test-20261114/backup-20261114-133725`，部署证据为`Artifacts/local-test-20261114/local-deployment.json`。没有自动启动宿主或结束用户程序，下一步由用户重开3FUI验证界面、后端更新提示和实际任务。
- 公开v1.3.16/v1.3.17标签与资产、远端后端通道、用户配置和模型均未改写。本轮仅更新STATUS与中文工作进度并形成后续本地提交，main仍不推送。


### 2026-11-14 14:08 Codex：修复并本机验收NCNN补帧兼容模式

- 用户截图显示补帧关闭时后端选择器同时被禁用，而旧NCNN配置又无法开启补帧，形成配置死锁。修改保留NCNN而不删除功能：配置载入不再自动关闭NCNN补帧，后端下拉框在插件总开关打开时可直接切换，补帧开关允许NCNN并以“8bit兼容”标记和提示说明精度边界；CLI同步取消两项NCNN补帧硬拒绝。
- RVE入口新增`to_uint8_compat()`，仅在旧NCNN RIFE边界把RGB48量化为RGB24，插帧后按每码值乘257扩回RGB48。NCNN超分仍使用独立的浮点Mat路径，不经过此降级；真实10bit/16bit补帧仍由CUDA/PyTorch或TensorRT提供。文档、矩阵门禁和Python回归同步更新，历史629例矩阵的“拒绝”结论保留为历史记录。
- `dotnet build VideoEnhancer.slnx -c Release`及完整`dotnet publish`均0警告0错误。`ModelMetadataUi` 20项全部通过，包括“补帧关闭时仍可选择NCNN后端”和“NCNN兼容配置可开启补帧”；`test_high_bit_depth_regressions.py`在真实隔离后端环境13/13通过。
- RTX3060真实短样本先由候选入口后由安装入口各跑三项：纯NCNN补帧输出7帧、`96x64 gbrp16le`；NCNN 2x超分后NCNN补帧输出7帧、`192x128 gbrp16le`；NCNN补帧后NCNN超分使用默认编码输出7帧、AV1/`yuv420p10le`。两项FFV1输出均确认存在按8bit兼容规则扩展的帧，退出码0。
- 宿主运行时首次`--apply-update`因`videoenhancer.3fui.dll`被Windows加载而失败，事务留下恢复日志但旧EXE/DLL、配置和模型哈希未改变。发送正常关闭请求并确认宿主与CLI退出后重试，先自动恢复遗留事务，再输出`UPDATE_COMPLETE|1.3.17`；安装EXE=`53e94e20658ad3fabd2db6cb3491232e8134ea85bf41ab8c2d6a74143b5aea48`、DLL=`c036e88ccbfd53e159f4e93bdf4415b5fd08b48aa6e7d3f10edb121950b1575e`，均与候选一致。安装后`--backend-status`仍为`current/2026.11.09.2`，NCNN补帧模型可列出5项，事务目录和待恢复日志为0。
- 本机独立后端标记为`external`，CLI按PR17约定不覆盖其脚本；因此本地测试只将`InterpolateNCNN.py`和`PixelFormat.py`同步到现有外部后端，原文件备份在`Artifacts/local-test-20261114/pre-ncnn-compat-backup/`。下个版本发布时必须把这两处加入独立后端包，并验证从`2026.11.09.2`升级，不能只发布前端DLL/EXE。
- 部署前备份、首次失败记录、最终事务结果和两种入口的三项输出位于`Artifacts/local-test-20261114/`。现有配置哈希保持`84f26473...`，157个模型文件及大小不变；未启动3FUI。公开标签和资产保持不变，本轮只形成下版本候选提交，不提升版本或发布。


### 2026-11-14 14:22 Codex：修复超分工作台滚动背景闪烁

- 同工具续接；重新读取AGENTS、INDEX、STATUS，执行`git pull --ff-only`。启动时main=origin/main，工作树干净，main较远端领先4个本地提交。
- 复核滚动链确认外层渲染事务已经会按外到内刷新完整视口；内容根的`LocationChanged`又调用一次`OuterToInnerRefreshScheduler.RequestFull(Me, invalidateChildren:=True)`，造成同一帧的重复失效请求。LakeUI GPU层同时仍可能收到WinForms`WM_ERASEBKGND`，在窗口移动后先清空表面。
- `LakeScrollPanel.vb`新增统一`RunScrollUpdate`状态，滚轮、拖动、滚动条点击和程序化跳转均在位置变更前进入状态，并在同一个`D3D_PaintBridge.BeginRenderUpdate`中提交；`OnContentMoved`在该状态内直接返回。`SmoothScrollPanel`与`GpuScrollContentPanel`显式保持`Normal`GPU呈现，并拒绝原生背景擦除；普通透明Grid/Horizontal布局的`SkipWhenFullyTransparent`不变。
- `Program.Scroll.cs`增加连续GPU呈现、固定背景源、禁止原生背景擦除和位置变更位于事务内的检查；`Program.Appearance.cs`增加滚动内容根的外观契约。`dotnet build VideoEnhancer.slnx -c Release`为0警告0错误，`ModelMetadataUi --scroll`与`--appearance`全部通过。
- 本轮未部署本机3FUI、未提升版本、未发布；公开v1.3.16/v1.3.17标签和资产保持不变。视觉闪烁最终仍需宿主实机滚动验收，代码工作树包含3个修改文件，建议切换设备或工具前提交。


### 2026-11-14 14:26 Codex：部署滚动背景闪烁修复到本机3FUI测试

- 用户要求部署测试。确认3FUI与CLI已关闭后，用本地候选的官方`--apply-update`事务更新`C:/Program portable/3FUI/3FUI/Plugin`，输出`UPDATE_COMPLETE|1.3.17`；安装EXE SHA256=`9b1156c2ae2baf8a4feda9dca8a2105c58654a722b68d9260fd7b0da0aa66459`、插件DLL SHA256=`33a2526ccfb212c926c5c2887be837667ce5b5f7c73888300804461bf6bdd7ff`，均与候选一致。
- 安装后实际启动CLI回读版本`1.3.17`；`--backend-status --json`仍为`current`/`2026.11.09.2`。配置与独立组件保护项不变，157个模型共10,796,183,134字节及用户模型清单保持，待处理更新事务为0，`update-result.txt`为`OK|1.3.17`。
- 部署前备份和证据位于`Artifacts/local-test-20261114/backup-scroll-flicker-20261114-142600`，含`before.json`、`deployment.json`、`update-output.txt`及旧二进制/保护文件。未自动启动3FUI，等待用户重开后在超分工作台连续上下滚动做最终视觉确认。
- 公开v1.3.16/v1.3.17标签和资产、远端后端通道、用户配置和模型均未改写。版本未变化；本轮只形成滚动修复与部署记录的本地提交，尚未推送。


### 2026-11-14 14:35 Codex：修正滚动内容根重复背景并再次部署

- 用户实机反馈第一版部署后背景图滚动时仍会抽动。复核确认固定`SmoothScrollPanel`和移动中的`GpuScrollContentPanel`都使用`Normal`呈现并各自采样同一背景源；内容根位置逐帧变化后，两层背景提交存在相对错位窗口。
- 第二版将固定滚动视口保留为唯一连续GPU背景层，内容根恢复`SkipWhenFullyTransparent`，因此移动时不再建立自己的背景表面；原有`WM_ERASEBKGND`、`SWP_NOCOPYBITS`和同一渲染事务内位置更新继续保留。测试改为明确断言固定视口负责呈现、内容根无自绘透明模式处于激活状态。
- `dotnet build VideoEnhancer.slnx -c Release`为0警告0错误，`ModelMetadataUi --scroll`和`--appearance`在96/120/144/192 DPI通过；完整publish成功并生成0警告0错误安装候选。
- 官方`--apply-update`输出`UPDATE_COMPLETE|1.3.17`；安装EXE SHA256=`84b4247cdb40d31afac6ac79e7d06ab3af410dfe6e71f746c58936983b444773`、插件DLL SHA256=`a75f2581b82c191374bba4af66388ee7f21a9ebe2a7b77e05c32b6dc9c53c50d`，均与候选一致。后端仍为`current/2026.11.09.2`，配置/独立组件保护项、157个模型及用户目录不变，待处理更新事务为0。
- 备份和证据位于`Artifacts/local-test-20261114/backup-scroll-flicker-v2-20261114-143536`。宿主保持关闭，等待用户重开后在超分工作台连续上下滚动复验。公开标签、远端资产和版本均未改变。


### 2026-11-14 14:44 Codex：移除滚动子树背景烘焙并部署第三版

- 用户提供实机截图，连续滚轮和拖动滚动条时均出现横向断层。截图中的断层边界对应不同字段/标签控件的GPU表面，确认第二版只移除了内容根表面，滚动子树仍被`BindScrollableGpuBackgroundSources`递归绑定到`ModernPanel1`；每个移动表面都缓存了宿主背景切片，提交不同步时切片来自不同滚动位置。
- 第三版让背景绑定在`GpuScrollContentPanel`边界停止传播。固定`SmoothScrollPanel`继续绘制唯一宿主背景，移动中的字段、标签和交互控件不再采样宿主背景，只绘制自身半透明内容并叠加在固定视口上。
- `DpiLayoutPanel`默认改为`SkipWhenFullyTransparent`，纯字段/页面布局容器不再建立无内容GPU表面；`SmoothScrollPanel`仍显式使用`Normal`绘制背景和滚动条，`GpuScrollContentPanel`仍显式无自绘。
- Release构建0警告0错误，滚动/外观探针在96/120/144/192 DPI通过；新增检查确认滚动子树没有任何控件继续指向宿主`BackgroundSource`。完整publish生成0警告0错误候选。
- 正常关闭正在运行的FFmpegFreeUI宿主后，官方`--apply-update`输出`UPDATE_COMPLETE|1.3.17`。安装EXE SHA256=`365053c39fe133d4289c28265ca88e182ed903a3c7675fa0653d90f3bcbdc215`、插件DLL SHA256=`84301311bddf24de747f4416d478abe3d16a1ff620cbb8e8aba83b2b3d792225`，均与候选一致；后端`current/2026.11.09.2`、保护项、157个模型和待处理事务均正常。
- 备份和证据位于`Artifacts/local-test-20261114/backup-scroll-flicker-v3-final-20261114-144422`。宿主保持关闭，等待用户重开后在超分工作台连续上下滚动复验。公开标签、远端资产和版本均未改变。


### 2026-11-14 14:49 Codex：核对 LakeUI 当前架构与上游解决方案

- 用户报告第三版仍有断层并询问 LakeUI 是否已有解决方案。读取上游`https://github.com/Lake1059/LakeUI`最新HEAD`dbff827669c69a273c571085fef3672e7c21ea83`，与仓库内LakeUI 5.201.0源码比较：`ModernPanel.vb`、`D3D_HwndCompositionPresenter.vb`、`D3D_V5Presentation.vb`、`D3D_ControlSurfaceRegistry.vb`四项SHA256均完全一致。
- `ModernPanel.ScrollTo`仍通过`应用子控件偏移`移动子HWND；每个V5控件仍创建独立`IDCompositionSurface`，Presenter使用`AlphaMode.Ignore`并逐表面清为不透明黑色。`BeginBatch/EndBatch`只把DComp内容更新合并到一次`CompositionDevice.Commit`，Win32子窗口位置变化在批量提交之外，不能保证移动、裁剪和各表面重绘属于同一个视觉帧。
- 上游README明确说明LakeUI V5没有CPU纹理层，原版透明背景映射无法可靠兼容。这与当前断层现象一致：即使插件固定背景源、停止子树BackgroundSource绑定和禁用纯布局表面，仍无法让多个独立HWND/DComp surfaces在连续滚动中原子换位。
- 结论：LakeUI 5.201.0及当前上游HEAD没有可直接调用的单surface滚动容器、DComp visual offset滚动或Premultiplied透明子表面方案。插件侧可立即采用稳定不透明滚动底色消除可见断层；完整保留背景图需要上游新增单surface滚动容器或透明合成能力。本轮只做上游/架构核查，未修改产品代码、安装、版本或远端资产。


### 2026-11-14 14:53 Codex：回退全部滚动修复并部署原始基线

- 用户明确表示三版滚动修复状态均差于原始版本，要求回退。将`LakeScrollPanel.vb`、`LakeLayoutPanel.vb`、`PluginPanel.vb`、`PluginPanel.UpscalePage.vb`、`Program.Scroll.cs`和`Program.Appearance.cs`恢复为`e58652d^`（`bf0a70d`）内容，保留前序提交和本文件历史作为审计记录。
- 回退后Release构建0警告0错误；原有滚动/外观检查在96/120/144/192 DPI通过。完整publish成功并生成0警告0错误安装候选。
- 官方`--apply-update`输出`UPDATE_COMPLETE|1.3.17`；安装EXE SHA256=`a644d021ef318d87f628b3520eae49f34f47da80a45920217b7f435b6dcc8335`、插件DLL SHA256=`ab737c9c22bce2adb8100c1cfe6474e66b98fea7dddc772129a0625f09df3496`，均与候选一致。后端仍为`current/2026.11.09.2`，配置/独立组件保护项、157个模型及待处理事务均正常。
- 备份和证据位于`Artifacts/local-test-20261114/backup-scroll-rollback-20261114-145315`。宿主保持关闭，等待用户重新打开；本轮未提升版本、未发布，也未修改公开标签或远端资产。


### 2026-11-14 15:06 Codex：部署8 ms滚动定时器单变量对照

- 用户指出原始版本可能通过提高刷新节奏减轻滚动问题。复核表明已发布`v1.3.16`与`v1.3.17`均为`ScrollDurationMilliseconds=120.0`和`_scrollTimer.Interval=16`，即120毫秒动画时长、约62.5 Hz定时请求；仓库历史中没有120 Hz设置。按用户要求仅将定时器从16毫秒改为8毫秒。
- `dotnet build VideoEnhancer.slnx -c Release`为0警告0错误；`ModelMetadataUi --scroll`与`--appearance`在96/120/144/192 DPI通过；完整publish成功，产物位于`Artifacts/local-test-20261114/build-scroll-8ms`。
- 官方`--apply-update`输出`UPDATE_COMPLETE|1.3.17`；安装EXE SHA256=`24698E9D3112D269E3EA07D2D8D20EB625FE4295D44CA093FDDF4FC5E8E5B160`、插件DLL SHA256=`2A412886A0E414B028A619A1DD38DD4B85631E8A4BC947049F719B66F03D519E`，均与候选一致。后端`current/2026.11.09.2`，配置/aria2/后端所有权标记保护项相同，157个模型共10,796,183,134字节，待处理事务0。
- 部署备份与证据位于`Artifacts/local-test-20261114/backup-scroll-8ms-20261114-150511`。`8 ms`只是UI定时器间隔，不能保证实际120 FPS或原子化LakeUI多表面合成；源码暂未提交，宿主保持关闭，等待用户重新打开3FUI进行连续上下滚动验收。


### 2026-11-14 15:30 Codex：准备1.3.18正式发行

- 用户实机确认`8 ms`与`16 ms`没有明显差异，也没有出现新问题，并授权发布下一个正式版本。两处项目Version已从1.3.17提升到1.3.18；发行说明只列用户可见功能，不包含矩阵资源限制或防御性测试。
- 自`v1.3.17`之后待发布的主线修复统一纳入：NCNN补帧8bit兼容、后端增量补丁链前向兼容与无标记回溯、下载页重复后端入口修复、滚动实验全部回退以及8毫秒定时器。
- 独立后端以已发布`2026.11.09.2`为基线建立`2026.11.14.1`，业务变化预期为NCNN实现、PixelFormat兼容转换、回归测试和精度说明共4项替换；清单395项，Python AST和8bit量化/扩位抽样通过。
- Release构建0警告0错误；发布门禁5/5、后端更新器8/8、`test_rve_ordered_backend`、宿主运行时、96/120/144/192 DPI滚动与外观探针全部通过。后端最终完整包正在生成，尚未提交、推送、打标签或上传。


### 2026-11-14 16:01 Codex：发布1.3.18并完成后端双源核验

- 用户明确授权发布后，提交`031c909`已推送`main`，创建并推送注释标签`v1.3.18`；标签对象为`0096322`，解引用到`031c909`。`v1.3.16`仍为`c7f46be`，`v1.3.17`仍为`41f7a92`。
- Release构建最终标记`EXIT=0`。前端完整构建0警告0错误；发布门禁5/5、后端更新器8/8、`test_rve_ordered_backend`、宿主运行时、96/120/144/192 DPI滚动与外观、第三方包110项、安装器与自更新检查通过。
- 五项冻结资产：运行EXE 12834907 bytes / `3ad9478d33c5814b100dc21b67b8db616c9d9155cc69806e57135d3660b39a1e`；安装器16401198 bytes / `ea0657b6056dae2b79a20946152b5bd5c7380a28dd57f33610dbf879cd2014b9`；手动ZIP 18083285 bytes / `e25e499b87785a2c3b273f4a5cf40217ab0c2f205505fb9f3fe25dd9048305c8`；源码ZIP 62971445 bytes / `5f8977db29c3a2a21762ed30ca53c0326bc54e58294b017f044addf11c3037`；`stable.json` 778 bytes / `91cb22620a3fa9b35f28fe68aa5ad5f0a8a5b950cfffed7dfd5ebdf9f37117b4`。
- GitHub `v1.3.18`已确认非草稿、非预发行且Latest，五项资产通过资产API或项目内置四连接下载实际回读并通过大小/SHA。ModelScope运行EXE、安装器、手动ZIP、`stable.json`、说明/README及Models备用EXE均实际下载并匹配。
- 独立后端按完整包→增量包→channel顺序上传至`2026.11.14.1`。完整包2790848704 bytes / `be1e765119b5b5dfee47eace7d0c0444b49c512a045ecc208efaae026673e119`；新补丁24404 bytes / `26331bf2b2b62f11e1b77e6f8f395f450b83bafa7bd58be1a5e9d0d701dbfa79`；channel 2804 bytes / `aeec00a1102d581c2a2d89f0053285ca7fd96ee33d24fd1f5324e438390fe126`。最终补丁5个替换项的基线哈希、包内负载和目标哈希一致；远端5段补丁链元数据一致，最新补丁实际下载并哈希通过。
- 远端证据位于`Artifacts/release-1.3.18/remote-verification/`，上传日志与冻结资产位于`Artifacts/release-1.3.18/upload-final-run2/`。当前只剩本次发布记录需要提交。

### 2026-12-04 12:16 Codex：AVV3 2× 编码路径与实机对照

- 新 Codex 会话。读取 AGENTS.md、INDEX、STATUS 及 HandShake，git pull --ff-only 已同步。起点 main=origin/main=0193a9b，开始时干净。
- cli/Program.cs 保留分词后的编码参数，cli/OutputScale.cs 仅在单阶段 TensorRT 引擎已满足目标倍率且没有 RTX HDR 时，对无视频滤镜或已识别的单个 libplacebo 色彩滤镜跳过末尾 Lanczos。等位深 4:2:0 的 planar → P010 排布直接交给 libplacebo。复杂图、裁剪、其他推理路径继续保留原尺寸处理。测试在 cli/tests/ModelMetadata/Program.cs。
- 在 tmp/avv3-encoder 下 dotnet build CLI Release（0 警告、0 错误），运行 ModelMetadata 通过。正式 1.3.18 可执行文件 SHA256 以 3ad9478d 开头，候选与其使用同一份 1080p/24 测试源、AVV3 FP16 图内 2× Engine、RGB48 管道、宿主 FFmpeg 和 HEVC NVENC p1。verbose 日志确认旧版 Parsed_scale_1 做 yuv420p10le → p010le，候选直接输出 P010，无 Parsed_scale/auto_scale。旧版、候选及带裁剪候选的 ffprobe 都为 3840×2160、48 帧、HEVC Main 10、BT.709 限幅；裁剪从 3800×2100 正确恢复。测试图的两条编码前 P010 输出最大绝对差 1 个 10 位码值（259200 个采样）；不承诺逐像素相同。
- 写端单独使用同一 4K RGB48 帧循环编码 96 帧，各两轮。旧版滤镜 5.478 / 5.321 秒，候选 5.201 / 5.270 秒。48 帧整链三轮 backend render 时间为 14.42 / 16.47 / 33.22 秒和 14.93 / 19.04 / 58.84 秒。后段波动显著，其中第二轮候选与其他质量验证有时间重叠，单机数据不足以确定回归幅度、全部瓶颈或 5060 Ti 的收益。原始日志在 tmp/avv3-encoder，before-encoder.log、after2-encoder.log、crop-real-encoder.log 为真实写端日志。
- 下一步在报告问题的 5060 Ti 上固定原片、预设、驱动、供电与预热条件复测，记录模型推理、RGB48 回传/管道和编码分别耗时。正式安装未改，未发布或提交。main 与远端基线相同，工作树包含代码、回归、两份记录和未跟踪的 tmp 本地证据。

### 2026-12-04 12:30 暂停 3060 对照测速

3060 新旧版实测按用户要求暂停。上次检查时旧版 2× Engine 仍在构建；自动队列已停止，两套隔离后端的渲染入口均已暂存为 rve-backend.py.hold。用户明确说可继续后再恢复入口，检查引擎缓存并做正式对照。 隔离目录 tmp/avv3-versions，已备正式 1.3.8、1.3.18、同权重、同 FFmpeg、1080p 样片及分项脚本；旧版使用归档的 RGB24 后端。git pull --ff-only 已同步，既有候选改动保留。尚无本轮有效版本对照 FPS。

### 2026-12-04 12:42 Codex：恢复 AVV3 两个正式版本的实机对照

- 恢复 tmp/avv3-versions 下两份隔离渲染入口。旧版正式 1.3.8 EXE 用归档 RVE 2.4.1-dev17 RGB24 后端和改名 PTH，新版正式 1.3.18 用 RGB48 后端和原名 PTH、-output-scale 2。模型相同、匹配本机缓存 FP16 2× Engine、固定同一 1920×1080/24 fps 合成片、宿主 FFmpeg、HEVC NVENC p1 和 BT.709。全部成片均为 3840×2160、48 帧，旧 Main 8bit、新 Main 10。GPU 测试现已结束。
- 在 tmp 下串行执行 run.py new-A old-A old-B new-B，按 48 帧除以后端渲染时间计，排除启动和引擎编译。首个进度至渲染结束间的 nvidia-smi 采样：new-A 3.16 FPS、1425 MHz、67.7 W、热降频 0/26 个采样；old-A 2.68 FPS、341 MHz、39.8 W、热降频 26/32 个采样；old-B 5.33 FPS、1024 MHz、81.7 W、热降频 0/14 个采样；new-B 2.64 FPS、1575 MHz、65.3 W、热降频 1/33 个采样。暖缓存、同源但各轮 GPU 工况没有匹配。不能由两轮推出固定版本倍率，也不能把本卡降频归因到用户的 5060 Ti。
- stages.py 同 GPU 同输入交错轮转、各 16 个 CUDA Event 样本：旧/新引擎中位数 170.56/170.38 ms。4K 输出每帧 24,883,200/49,766,400 字节；实际 tensor_to_frame（含整数转换与回传）中位数 6.89/12.90 ms，另行 tobytes 为 4.64/8.64 ms。独立 FFmpeg stdin 写入及完整滤镜编码，每帧两轮平均 57.89/70.90 ms。各项独立计时，原流水线可并行。证据在 tmp/avv3-versions/stages.json、四组 JSON/CLI/编码日志/GPU CSV。若要验收 5060 Ti 的差距，优先在原始素材/预设上同步记录帧率、频率和同类分项耗时。
- 此轮只跑测试和更新两份记录；此前候选源码在工作树，未提交或发布。

### 2026-12-04 13:13 AVV3 预览转换修复和交付核验

已交付 1.3.18 独立后端单文件预览热修复。3060 Laptop 上每组两次 192 帧，修复前合计 3.14 FPS，补丁后 5.03 FPS，旧版 5.56 FPS。两次热修复输出的全部帧与正式版基准的解码像素 SHA256 一致。

- cli/third-party/RVE/high-bit-depth/src/FFmpeg.py 调整 InformationWriteOut。普通渲染按帧进度更新，连接预览的渲染由显示线程转换最新帧。SDR 预览沿用原量化，HDR 预览沿用 RGB48。计时改用单调时钟，修复首次刷新时可能出现的除零。
- cli/tests/test_high_bit_depth_regressions.py 新增无预览的进度和暂停测试、共享内存 SDR/HDR/边框测试。15 项高位深和 9 项有序后端测试通过。CLI Release 构建 0 警告 0 错误，ModelMetadata 通过。
- 隔离证据 tmp/avv3-versions。long_fix.py 和 run_stock_patch.py 使用 192 帧同源 1080p 合成片、AVV3 FP16、4K HEVC NVENC p1。1.3.8 两轮 34.50/34.59 秒。1.3.18 正式版 65.50/56.89 秒。正式 EXE 搭配本次热修复 37.70/38.57 秒。另含先前 CLI 滤镜优化的工作树候选 36.20/37.27 秒。GPU 工况随运行变化。5060 Ti 和原动漫片待实测。
- 两次正式 EXE 热修复输出均为 3840×2160 Main 10，每次 192 帧的 framehash 与 1.3.18 基准逐帧一致。早先 CLI 的 P010 优化有舍入差异，独立补丁只含已验证像素一致的后端改动。补丁 Artifacts/VideoEnhancer-1.3.18-preview-hotfix-1.zip，ZIP SHA256 93d775657678ea1e8072e2d62ac530bb70bc32df0cb37fdcde4c59e8f9ec43df。已校验包内源码与实测后端一致、完整性通过，包含说明和许可。保持用户实际安装与远端发行原样，当前 main 存在本地源码及记录改动和 tmp 证据。下次发行将 FFmpeg.py 同步到独立后端包。

### 2026-12-04 13:50 安装本机 3FUI 预览补丁

预览性能补丁已安装到本机 3FUI 的 VideoEnhancer 1.3.18，独立后端 2026.11.14.1。安装目录自带 Python 已从实际路径加载 FFmpeg.py，无预览与进度探针通过。原脚本已备份至 Artifacts/local-preview-backup-20261204-134946/FFmpeg.py（SHA256 7a29631f…），安装后哈希 8c8107af… 与补丁一致。此次未在正式安装中启动渲染测速。

### 2026-12-04 13:56 验证 CPU 预览转换与 2× 缩放

本机安装后单变量复验通过：无预览时仅恢复 CPU 预览转换，普通 2× 两轮为 13.91/14.08 秒，跳过后 9.38/9.63 秒。普通与裁剪两组内的逐帧解码像素各自一致。在正式安装后端的独立进程内用 tmp/avv3-versions/preview-cause-check/wrapper.py 临时重放旧转换，使用同一 TensorRT FP16 引擎及编码链。预览转换两轮每 48 帧耗时 4.85/4.80 秒，裁剪组 14.06/9.53 秒。六次均为 3840×2160、48 帧、HEVC Main 10。裁剪 3800×2100 后恢复目标尺寸，像素与未裁剪组不同。本轮未改安装文件和产品代码。详细数据在上述目录的 results.json。

### 2026-12-04 14:08 复核 AVV3 写端和启动开销

AVV3 2× 写端复制实验完成。相同 48 帧，原 bytes 写法耗时 9.38/9.65 秒，只读缓冲区耗时 10.66/9.82 秒，四份输出逐帧一致。优先测 GPU 张量复制、同步与回传能否重叠。进程内对照基于已安装预览补丁、同一 FP16 Engine、RGB48 和 10 位编码。证据在 tmp/avv3-versions/audit-write-buffer/results.json。按既有 stages.json，纯引擎中位 170.38 ms/帧。源码另显示 CLI 的 TensorRT 视频路径重复探测输入尺寸，运行时探测和缓存验证各启动 Python。后续保留缓存校验并单测启动延迟。

### 2026-12-04 15:50 Codex：多模型渲染优化与验收

- CUDA/PyTorch、TensorRT 最终帧及 BasicVSR++ 使用单帧锁页缓冲与独立复制流。保留 RGB48 量化、末帧排空、预览和队列顺序。BasicVSR++ 保留其原有舍入规则。CPU 格式的结果直接走原输出路径。FlashVSR 已返回 CPU 帧，本轮未做其整链性能对照。
- Program.cs 按任务复用输入尺寸，TensorRtProbe.cs 在同一 Python 子进程内查询运行环境并调用原验证器。缓存键与构建锁沿用原实现。真实引擎正确尺寸通过、损坏文件和错误 profile 被拒绝。单组缓存命中启动对照：验证完成从 35.11 降到 14.04 秒，首次进度从 54.62 降到 29.23 秒。
- 公共 FFmpeg 写队列按 128 MiB RGB48 待编码负载预算计算，最少 1 帧、最多 25 帧；实测 1080p/4K/8K 队列上限 10/2/1 帧。此预算不包含编解码器、回传缓冲、模型权重和在处理的帧。
- 验证目录 tmp/multi-model-opt。AVV3 TensorRT、PyTorch Compact/SPAN、ONNX SPAN、NCNN SPAN、BasicVSR++ 分别与各自基准逐帧一致；渲染耗时随模型及 GPU 状态波动。NCNN 两端均触发已有 Vulkan 清理异常，正式 CLI 核对成品后返回成功。纯 RIFE 由 6 帧输出 11 帧，原始帧相同，生成的 5 帧在重复运行间也有差异，未确认为整片逐像素一致。固定 CUDA 输入单独验证 FP16/FP32 回传的完整字节与同步参考一致。
- Release 构建 0 警告 0 错误，17 项高位深和 9 项有序后端回归、ModelMetadata、git diff --check 均通过。证据见 matrix.json、temporal.json、ncnn-cli.json、startup.json、rife-repeat.json、cache-probe.log 与各回归日志。main 与 origin/main 同基线，工作树含本轮和之前的未提交改动，正式安装未替换。下一步如需部署，需同时交付 CLI 与配套独立后端。

### 2026-12-04 17:29 安装本机 3FUI 多模型优化

多模型三项优化已安装到本机 3FUI。正式目录实测 AVV3 TensorRT 2× 输出 48 帧 4K HEVC Main 10，逐帧哈希与同滤镜基线一致。正式目录的 4 项定向后端回归通过。

- 延续本地测试，git pull --ff-only 已同步，main 与 origin/main 同基线。自包含 CLI 由当前源码编译，部署构建沿用 1.3.18 的编码滤镜与编码参数拆分路径，保留安装的 3FUI 插件 DLL。在独立后端 2026.11.14.1 安装有序入口、BasicVSR++ 入口、输出倍率模块、写队列及三处张量模块共 7 个脚本。先前的预览补丁经过哈希复核。
- 第一次安装后的渲染成功，验收脚本误把后端转发后的日志路径当作入口标记，触发回滚。核对旧 EXE 哈希后改用安装模块加载探针和成片哈希，复装通过。正式目录复用同设备、同源模型的测试引擎，新增一个缓存文件，原缓存保留。
- 安装版 EXE SHA256 为 8f4a240a7b7e9bcd13b3deb47b92e3969fd5093cf707feade2672abf8f78ed76。部署及备份的 8 个文件均独立复核哈希。实际成片 3840×2160、48 帧、BT.709、Main 10，48 帧哈希集合与基准一致。已安装 Python 的 4 项回归覆盖 FP16/FP32 RGB48 回传、末帧、队列容量、暂停和 SDR/HDR 预览。没有单独测量本次安装后的 FPS 收益。
- 回退源文件和哈希位于 Artifacts/local-multi-opt-backup-20261204-155938，验收证据位于 tmp/local-install-multi。项目版本仍为 1.3.18，工作树包含未提交源码和记录。

### 2026-12-04 18:26 修复本机 NVENC 预设初始化失败

已修复本机 3FUI 的 HEVC NVENC 预设无法编码 RGB48 的问题。用报错原片的短截取和相同预设，从安装目录成功输出 69 帧 4K Main 10 及 48 kHz 双声道 Opus。

- 日志显示 AVV3 FP16 2× 引擎正常加载。安装版预检复现未显式指定像素格式时 HEVC NVENC 拒绝 10 位平面格式。独立 FFmpeg 复现补上 P010 后，前置 scale_cuda 也无法接受 RGB48 软件帧。
- PixelFormat.py 对以 scale_cuda=format=p010le、p012le 或 p016le 开头的软件 RGB48 输出滤镜换成等格式的软件协商，并在未显式指定输出格式时带入编码器。已有硬件上传链、有尺寸参数的 CUDA 滤镜与显式编码格式沿用原处理。FFmpegBuffers.py 记录编码初始化异常的实际消息。18 项高位深回归通过。
- CLI、宿主 DLL 保持上次本地构建。已备份并替换两个独立后端脚本，安装后哈希吻合。备份在 Artifacts/local-rgb48-filter-backup-20261204-182529。验证日志、成片与部署清单位于 tmp/local-cuda-filter。原片截取包含 60 个视频包，现有 FFmpeg 解码重定时时输出 69 帧，安装后渲染输出同为 69 帧。整片未执行。CLI 倍率摘要的 4× 与后端实测 2× 不一致，当前只修复编码失败。
- git pull --ff-only 已同步，main 与 origin/main 同基线，源码及进度仍为未提交改动。

### 2026-12-04 19:06 准备发布 1.3.19

按授权准备 VideoEnhancer 1.3.19 与独立后端 2026.12.04.1。发布内容为已验证的预览性能、RGB48 回传、TensorRT 启动、队列容量与 NVENC 预设兼容修复。 正式候选沿用本机安装已验收的原编码滤镜。可能改变舍入的滤镜实验已留档于 tmp/release-1.3.19/encoder-filter-experiment。发布构建中的 WiX 外层安装器强制重建，解决增量构建沿用旧载荷。两代码工程版本同步。

### 2026-12-04 19:37 本地门禁通过，上传 1.3.19

- 两处版本及冻结 EXE 均为 `1.3.19`。完整后端按 `python/` 外层重新打包后，解压逐文件大小和 SHA-256 与候选目录一致。独立后端保留 5 段增量历史，本次增量替换 11 项。新完整包 2,790,856,345 字节。
- 冻结包通过安装器、Burn 清理、回滚、自更新、第三方打包、发布门禁、宿主契约和滚动检查。临时队列 UI 探针按当前 LakeUI 和后端任务路径调整后通过 5 个原有场景。隔离目录实际应用本次后端增量及完整包均通过。
- 冻结 EXE 在 RTX 3060 Laptop 利用现有 2× FP16 TensorRT 引擎，以原 HEVC NVENC 预设完成 69 帧 4K Main 10 和 48 kHz 双声道 Opus。对照证据及发布过程日志位于 `tmp/release-1.3.19/`。
- `git push --atomic origin main v1.3.19` 成功。发布提交 `dc14a8b77aa90f11c8e05aa689e2950a0e68b430`，标签对象 `251a46145e511af963933c5ae087742f41f77b30`。完整后端上传进行中。遇到中断时检查 `upload.log`、`uploaded-*.ok` 和远端元数据，再用 `upload-frozen.ps1` 续接已冻结的资产。

### 2026-12-04 20:27 正式发布 VideoEnhancer 1.3.19

- [GitHub Release](https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.3.19)、[ModelScope 本体镜像](https://www.modelscope.cn/datasets/AerithDream/VideoEnhancer-Releases)和[独立后端通道](https://www.modelscope.cn/datasets/AerithDream/VideoEnhancer-Models/resolve/master/Backend/channel.json)已生效。发行提交 `dc14a8b77aa90f11c8e05aa689e2950a0e68b430`，注释标签 `v1.3.19`，标签对象 `251a46145e511af963933c5ae087742f41f77b30`。GitHub 为正式 Latest，发布说明与本地发布清单一致。
- GitHub 五项、ModelScope 四项和 Models 的备用运行 EXE 均实际下载并逐项核对字节数及 SHA-256。源码包随 GitHub Release 分发。后端通道实际回读一致，完整包核对远端字节数、SHA-256 元数据与 HTTP 读取，5 段增量元数据均一致，本次增量实际下载校验。实测 GitHub 版本检查失败时可读取 ModelScope 清单。ModelScope 下载故障回退使用回环服务，服务返回已从 GitHub 分段下载且 SHA-256 相符的运行 EXE。本机网络未完成客户端的 GitHub 整包请求。
- 冻结 EXE 使用 RTX 3060 Laptop 和现有 AVV3 2× FP16 TensorRT 缓存，输入 RGB48 编码路径输出 69 帧 3840×2160 HEVC Main 10 及 48 kHz 双声道 Opus。沿用已验收的编码滤镜以保留像素舍入。真实完整及增量后端安装、安装器及自更新在隔离目录通过。
- 发布验证明细位于 `tmp/release-1.3.19/`，包括 `frozen-assets.json`、`backend-update/backend-release-audit.json`、`remote-verification/remote-verification.json`、`test-dual-source-fallback-controlled.log` 和 `gpu-smoke/frozen.json`。终验后提交并推送项目记录，保留未跟踪的 `tmp/`。

### 2026-12-04 20:34 排查另一台设备的后端增量失败

- 从线上 ModelScope 回读通道并下载补丁，逐个核对字节数及 SHA-256。在项目 tmp 隔离目录中以 1.3.17 与 1.3.19 的发行 EXE 执行升级。带版本标记的正式 2026.11.09.2 基线在两个版本均应用 2 个补丁共 66,058 字节并到达 2026.12.04.1。
- 无标记的正式 2026.11.09.2 副本命中 2026.11.09.1 的旧哨兵。1.3.19 应用 3 段补丁共 93,414 字节并到达最新版。首次隔离测试只准备了标记路径的两段补丁，漏下载第 3 段导致本地找不到测试包，补齐后通过。
- 当前本机只读查询返回插件 1.3.18，后端 2026.11.14.1。当前补丁涉及的 11 个文件分别命中基线或目标 SHA-256。未获取报告故障的那台设备的插件版本、后端状态和失败详情。
- 复测日志位于 tmp/backend-chain-20261204/。git pull --ff-only 后 main 与远端同步，本轮只更新记录。

### 2026-12-05 12:29 复现后台 Python 阻止后端更新

- 同一 Codex 会话续查用户截图中的全量和增量失败。v1.3.19 增量和完整安装共用 `EnsureBackendNotRunning`，枚举 `python` 和 `pythonw` 并按可执行文件路径判断是否在当前后端目录内。增量捕获此异常后发出 `BACKEND_FULL_REQUIRED`，插件界面把占用归为文件不一致。
- 在 `tmp/backend-pythonw-20261205/` 用冻结 v1.3.19 EXE、正式 2026.11.14.1 基线及冻结后端包复现。只启动隔离后端的 `pythonw.exe` 执行等待，不运行超分。增量与完整包均在安装前报告“后端仍在运行”，版本标记未变化。退出该测试进程后，增量更新成功到 2026.12.04.1。
- 群反馈设备是否命中此机制，需核对失败时的具体报错及 Python 可执行文件路径。谁启动了该进程待查。本轮只增加排查记录。已有本地进度记录和 tmp 产物保留，核对时本地 main 与 origin/main 引用一致。

### 2026-12-05 12:53 修复后端占用与重试

- CLI 在下载前、写入前核对进程。短暂占用自动等待，持续占用返回 `BACKEND_BUSY`。本安装的任务、插件直启转换及更新通过同一个目录锁协调，补丁链、完整更新和事务恢复沿用原有完整性检查。确定的补丁旧文件冲突仍提示完整修复。
- 下载页占用状态保留增量或完整模式。可核实的便携 Python 显示进程名和 PID，并提供重试、强制结束、取消。强制结束需确认，CLI 在同一 Windows 进程句柄核对 PID、启动时间及确切解释器路径，保护运行中的本安装任务、旧版 CLI 或宿主启动的后端和有 FFmpeg 渲染子进程的后端。每次确认只结束选定进程。路径仅用于内部校验。
- 发布构建、后端更新器 10 项、发布门禁 5 项通过。隔离 UI 探针验证占用按钮和确认后的 CLI 参数。实进程测试覆盖 `python.exe`、`pythonw.exe`、旧 CLI 任务、其他安装、过期启动标识、退出自动继续、完整包写入前出现占用和多进程逐个确认。RTX 3060 Laptop 实测 AVV3 2× 渲染时完整更新被拒，原任务正常输出 69 帧 4K HEVC Main 10。首次渲染竞态探针在冷启动期间等待不足，延长等待后通过。
- 证据及本地候选在 `tmp/backend-activity-fix/`。`git pull --ff-only` 后 main 与远端同步，源代码与进度记录尚未提交。未改版本号或公开发布资产。

### 2026-12-05 12:59 复测正常更新

- 在 `tmp/backend-update-recheck-20261205/` 使用占用修复候选 EXE（SHA-256 `456450e0b683d1b56d730948e5a9c15e4d7010116a62d1478fba57ee9c9cc5b1`）。正式 `2026.11.09.2` 基线经默认 ModelScope 通道和便携 aria2 下载两个增量包，共 66,058 字节，依次到达 `2026.11.14.1` 和 `2026.12.04.1`。13 个涉及文件与目标 SHA-256 一致。
- 以 `2026.11.14.1` 为基础，使用已经冻结并通过预期归档哈希校验的 2,790,856,345 字节官方完整包在隔离目录安装。共 29,720 个后端文件逐项验证 SHA-256，运行期版本标记单独核对。两种更新均通过 Python 启动检查，保留测试模型和配置，重复执行返回 `BACKEND_CURRENT`。
- 同一候选运行包通过 `release/test-updater.ps1` 的 EXE/DLL 自更新、独立组件保留和失败回滚。记录在上述 tmp 目录的 `patch.log`、`full.log` 和 `self-updater.log`。本轮更新验证记录，未改代码或本机 3FUI 安装。main 与 origin/main 一致，候选及记录改动尚未提交。

### 2026-12-05 13:00 准备发布 1.3.20

- 用户授权提交并发布后端占用修复。本体两处版本同步提升为 1.3.20。独立后端沿用 2026.12.04.1，使用上一版正式候选目录和完整安装隔离目录做逐文件审计。

### 2026-12-05 13:15 正式发布 1.3.20

- [GitHub Release](https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.3.20)为正式 Latest，[ModelScope 本体镜像](https://www.modelscope.cn/datasets/AerithDream/VideoEnhancer-Releases)已同步。发行提交 `9395c43c4fc55676efc514bb94293d5813ecebca`，注释标签 `v1.3.20`。本体两处版本一致。
- GitHub 五项、ModelScope 四项与 Models 备用 EXE 均实际下载并逐项校验字节数和 SHA-256。GitHub 大文件分段回读。GitHub 版本检查失败回退到实际 ModelScope 清单，ModelScope 包失败回退由本机服务返回已从 GitHub 下载并校验的同一 EXE。
- 后端两份独立目录逐文件审计一致，沿用 `2026.12.04.1`。[线上通道](https://www.modelscope.cn/datasets/AerithDream/VideoEnhancer-Models/resolve/master/Backend/channel.json)字节一致，完整包和五段增量元数据回读通过，现行末段增量实际下载校验通过。
- 正式 EXE 从 `2026.11.09.2` 在线应用两段增量到 `2026.12.04.1`，13 个文件哈希一致，重复更新返回已是最新版。安装器、自更新与回滚、Burn 清理、后端更新器 10 项、发布门禁 5 项和第三方打包 110 项通过。隔离目录使用 1.3.19 与 1.3.20 正式资产完成自更新，EXE/DLL 匹配，配置、模型和后端测试文件保留。占用、强制结束边界及 RTX 3060 Laptop 并发渲染沿用同一修复代码的前轮证据。
- 发布产物、命令日志和校验报告在 `tmp/release-1.3.20/`。验收后提交并推送记录。

### 2026-12-05 16:43 安全清理构建产物与临时文件

- 启动前读取 `AGENTS.md`、`CLAUDE.md`、`docs/codex/INDEX.md` 和 `STATUS.md`，执行 `git pull --ff-only`，main 与 origin/main 已同步。起始提交 `66cd9216eb93332550994b74caaac3a362a9b295`，Git 仅有未跟踪 `tmp/`。
- `.gitignore` 将 `Artifacts/`、`tmp/`、`release/dist/`、`bin/`、`obj/`、`out/`、`publish/`、`.publish/` 和 `__pycache__/` 定义为生成物。据此移动 `Artifacts` 194.769 GiB、`tmp` 172.922 GiB、`release/dist` 4.490 GiB，以及 27 个较小生成目录。源路径和目标路径均在 C 卷，使用原子目录移动。
- 归档位于 `C:\tmp\3fui-cleanup`。按唯一文件统计为 1,450,610 个文件、400,288,512,237 字节、372.80 GiB，30 项全部成功。此前按目录遍历得到的 424.04 GiB 包含 `Artifacts` 内 Junction 目标的重复计数。归档记录 41 个 Junction，其中 20 个指向原项目的其他构建目录，移动保留原目标路径，整体移回可恢复内部链接。
- 源码和风险资产未移动，包括 `.git`、`cli`、`VideoEnhancerPlugin`、`release` 脚本与测试、`installer` 源文件、`docs`、`version`、`archive`、`.zcode` 和许可证。清理后生成目录在原项目均不存在，Git 工作树在状态记录更新前干净。
- 归档清单和恢复说明见 `C:\tmp\3fui-cleanup\manifest.json`、`README.md`、`move-results.json` 与 `junctions.json`。本次只做本地清理，不修改产品版本、源码内容或公开资产。

### 2026-12-10 19:56 UI 重构调研与方案对齐

- 启动时读取 `AGENTS.md`、`CLAUDE.md`、`docs/codex/INDEX.md`、`STATUS.md` 和 HandShake 规则；执行 `git pull --ff-only`，`main` 与 `origin/main` 已同步，起始提交 `66cd9216eb93332550994b74caaac3a362a9b295`。起始工作树已有 `STATUS.md` 与 `version/工作进度.md` 的上轮记录改动，本轮只在其后追加，不覆盖。
- 在 `tmp/ui-study/` 只读取得 LakeUI `5.508` 与 FFmpegFreeUI `6.6.8` 源码，用于核对官方 README、D3D11 渲染说明、控件 Demo 和参考“参数面板”的实际实现；该目录未跟踪、未纳入产品构建，后续确认不需要时应清理。
- 参考页的真实结构是 `ModernTabListControl` 纵向导航、`ModernPanel` 原生滚动、`Dock.Top` 分组块和 `JustEmptyControl` 间距，不是普通 WinForms 卡片拼接。参数名由 `ModernComboBox.PrefixText` / `ModernTextBox.PrefixText` 着色，说明与状态由 `HtmlColorLabel` 的 HTML 富文本、信息图标和 tooltip 承载；窗体统一以 96 DPI 设计尺寸配合 `AutoScaleMode.Dpi`。
- 当前插件为 9 个顶栏页签，工作台、图片页和分段页各自维护固定内容高度、96 DPI 比例、手工行坐标和页面宽度同步；滚动页使用自定义 `SmoothScrollPanel` 与 `GpuScrollContentPanel`，并有下拉框文本视口和数字框的反射兼容修正。现有 UI 测试覆盖 96/120/144/192 DPI、滚动动画、透明外观和 tooltip。
- 版本边界已核对：本机宿主 3FUI 6.6.8 目标为 .NET 11，仓库公开构建兜底引用 LakeUI 5.501；插件当前目标为 .NET 10 并固定 LakeUI 5.201。LakeUI 5.301 起要求 .NET 11，5.501 增加 D3D12 后端、标签页背景与首帧恢复等改进；D3D11 文档仍说明每控件独立 GPU surface，滚动背景同步问题不能仅靠升级假定解决。
- 方案方向已整理为四层：先锁定 .NET 11 / LakeUI 5.501 基线与兼容边界；再建立主题、导航、卡片、字段行、页头等共享 UI 组件；然后分两批迁移全部页面；最后做 DPI、滚动、外观、宿主契约和发布回归。当前等待用户确认最低宿主版本、导航形态、控件密度、卡片透明度和首批范围，未进入源码修改。
- 本轮未运行构建、UI 探针或发布检查，未改版本号、产品源码或公开资产。记录更新后工作树为非干净状态；进入实现前建议先提交本轮调查记录，并决定 `tmp/ui-study` 的去留。

### 2026-12-10 21:03 UI 重构首轮实现与本机预览安装

- 用户确认采用推荐方案，并将导航形态改为符合 3FUI 语义的插件内左侧纵向导航；超分工作台在导航中独立成块。实现对照 LakeUI 源码、Demo 和 3FUI 6.6.8 参数面板设计器参数，没有把 LakeUI 当作普通 WinForms 控件猜测布局。
- 插件 `TargetFramework` 和 UI 探针升级为 `net11.0-windows10.0.17763.0`，LakeUI 固定为 5.501；运行兼容提示、README、发布流程、第三方来源说明同步到 5.501。导航采用 `ModernTabListControl` 左侧纵向模式、页内搜索、描述行和分隔线；超分工作台四页使用 `ModernPanel`、`Dock.Top` 分组及对齐字段行，内容不使用 `SmoothScrollPanel` 或任何自绘滚动。
- 参数颜色沿用参考页语义：推理与模型为 `Orange`，倍率/分块/顺序为 `YellowGreen`，补帧/场景为 `MediumPurple`，RTX/HDR 为 `Violet`。`ModernHorizontalPanel` 增加内容顶部留白，使 42 高字段行内的 32 高编辑器不被压缩；图片页窄窗口按钮和预览页导航索引同步调整。
- `dotnet build .\VideoEnhancerPlugin\VideoEnhancerPlugin.vbproj -c Release -p:DesignTimeBuild=true` 与 UI 探针项目构建均为 0 警告 0 错误。`ModelMetadataUi --appearance`、`--dpi`、`--scroll` 全部通过：四档 DPI、原生无滚动页面、`800×520` 完整显示、滚轮不改值、旧滚动页保留。`git diff --check` 通过。
- 仅替换本机 `C:/Program portable/3FUI/3FUI/Plugin/videoenhancer.3fui.dll`，未改 CLI、后端、模型、配置或 `videoenhancer.plugin.json`。安装前宿主/插件进程均未运行；原 DLL SHA256 `2531ABFBB8AA3673A08F492CAA748189DACD515CB214A0FF439CCDFCB6365010` 已备份到 `tmp/local-ui-preview-20261210/backup/videoenhancer.3fui.dll`。安装后 DLL 为 `1.3.20.0`、386560 字节、SHA256 `C9EE300C14C56C33F564183B3257A136CA1ADE974B9B3126E572CBA099792017`，与构建产物一致。
- 未使用 Computer Use 或主动截图。安装完成后启动本机 3FUI，进程 `21236`（`FFmpegFreeUI`）启动 4 秒后仍存活且 `Responding=True`。下一步由用户查看实际效果；版本号保持 `1.3.20`，代码和记录仍未提交，Git 工作树非干净。

### 2026-12-10 21:39 提炼 LakeUI 参数页标准并更新本机预览

- 用户反馈控件文字被截断、同组控件宽度不统一，并要求从参考图提炼可复用的 LakeUI 排版标准；随后追加要求删除导航蓝色分组说明、让二级纵列紧贴宿主一级纵列，其他间距直接采用 3FUI 源码值。本轮以 FFmpegFreeUI 6.6.8 参数页设计器和透明窗口样式代码为依据，没有继续逐项临摹截图。
- `LakeLayoutPanel.vb` 新增 `LakeParameterTone` 与 `LakeParameterFormStandard`：页面内边距 20、控件高 32、行高 42、顶部留白 10、多控件间隔 10、分组标题顶部留白 20、透明窗口导航内边距 10；选择控件外宽按前缀、PrefixGap、最长选项、左右 Padding 和箭头实测，统一取 300 DIP。参数颜色由语义枚举统一映射到 Orange、YellowGreen、MediumPurple、Violet。
- `PluginPanel.vb` 删除四行蓝色分组说明，只保留超分工作台后一条 12 DIP 细分隔线；状态栏由 44 收到 36 DIP，按钮高度仍为 28。导航项 32、搜索 30、宽 210 和透明灰阶保持不变，`800×520` 最小视口的原生 144 DPI 检查确认无导航滚动。
- `PluginPanel.UpscalePage.vb` 全工作台采用统一 300 DIP 控件，说明文字紧跟控件，字段标题使用参考页的 32/43 高度与 20 顶部留白；推理项使用 NCNN/CUDA/TensorRT 等短名，最长可见选项不再截断，输出倍率提示压缩为“原生 4x → 输出 Nx”。说明文字缩短为单行，避免在窄页中换行后被裁切。
- UI 探针新增或更新：导航不允许说明项；只允许 1 条分隔线；本机 144 DPI 下 800×520 DIP 导航无滚动；工作台 13 个选择/数字控件外宽均为 300 DIP；下拉框按中文前缀和最长选项验证；字段说明、页头和分组标题完整显示。`--appearance`、`--dpi`、`--scroll`、默认倍率、`--image` 和 `--tooltips` 全部通过，插件与探针构建 0 警告 0 错误。
- 关闭首轮预览宿主后仅替换插件 DLL。上一版预览 SHA256 `C9EE300C14C56C33F564183B3257A136CA1ADE974B9B3126E572CBA099792017` 已备份到 `tmp/local-ui-preview-20261210/previous-preview`；新安装 DLL 为 `1.3.20.0`、387072 字节、SHA256 `AB2B2AFB2398EFBA33FF09693D31DF8D99ECBDC5F4F7DD8C138F1ED71CEF9008`，安装后哈希一致。随后启动 3FUI 进程 `3120`，响应正常。
- 未使用 Computer Use 或截图。版本号仍为 `1.3.20`，未改 CLI、后端、模型、配置和远端资产；源码与记录未提交，Git 工作树非干净。

### 2026-12-10 21:54 纵列透明、去搜索、恢复间隔线并修复真实文字裁切

- 第三轮截图指出纵列搜索框应删除、三条分组间隔线应恢复、纵列应透明，且分组标题仍有半截裁切。`PluginPanel.vb` 删除 `_navSearch` 和 `ConfigureNavSearch`，不再给 `ModernTabListControl` 绑定搜索框；透明 `TabStripBackColor` 配合 `BackgroundSource = ModernPanel1`，恢复三组 `16 DIP` 间隔线。`800×520` 原生 144 DPI 检查为 total 678、viewport 684，无导航滚动。
- `HtmlColorLabel` 在 AutoSize=False 时 `GetPreferredSize` 直接返回当前尺寸，之前的“完整显示”检查是假通过。探针改用 LakeUI `GetPreferredSizeForText` 实测 HTML 行高后，确认 43 DIP 分组标题在 144 DPI 需要 78 像素，而原控件只有 65 像素，确实会裁掉大半行。
- `LakeParameterFormStandard` 新增页头 32 DIP、分组标题 52 DIP；栏外说明统一为 9 pt。原生 144 DPI 下 `800×520`/`960×640`/`1280×1000` 三档宽度均通过标题、说明和下拉选项完整显示检查，四个工作台页仍无内容滚动。
- `--appearance` 通过 `transparent-vertical-nav|no-nav-search|three-dividers`；`--scroll` 通过 `nav-800x520-fit|workbench-800x520-fit`；`--dpi` 通过 `uniform-300|text-fit`；默认倍率、`--image` 与 `--tooltips` 也通过。插件与探针构建 0 警告 0 错误。
- 关闭进程 3120 后仅替换插件 DLL。上一版预览 SHA256 `AB2B2AFB2398EFBA33FF09693D31DF8D99ECBDC5F4F7DD8C138F1ED71CEF9008` 已备份到 `tmp/local-ui-preview-20261210/previous-preview-2`；新 DLL 为 `1.3.20.0`、386560 字节、SHA256 `14C0C7AF413A5EB4CC481CFBB8E2F629609D8CA39576A620B4B8A5CBB7DA52FF`，哈希一致。随后启动 3FUI 进程 `25084`，响应正常。
- 未使用 Computer Use 或截图。版本号未变，未改 CLI、后端、模型、配置和远端资产；源码与记录未提交，Git 工作树非干净。

### 2026-12-10 22:24 主开关顶部化、删除总览与处理程序占位

- 启动时读取 `AGENTS.md`、`CLAUDE.md`、`docs/codex/INDEX.md` 和 `STATUS.md`；执行 `git pull` 返回 Already up to date，`main` 与 `origin/main` 同基线，起始提交 `66cd9216eb93332550994b74caaac3a362a9b295`。起始工作树保留了前三轮 UI 重构的未提交源码、探针和记录，本轮只在其后继续，不覆盖用户改动。
- `PluginPanel.vb` 删除工作台总览页和处理程序占位页，纵列只保留超分、补帧、HDR 及原有功能页；`_navHeader` 作为 LakeUI 纵列顶部的固定控件槽，承载主开关和启用、关闭、缺失状态，`Text` 保持为空，因此不会触发导航过滤。透明横带高 32 DIP，顶部槽未恢复搜索输入框。
- 纵列仍使用透明 `TabStripBackColor`、`BackgroundSource = ModernPanel1` 和三条半透明分隔线。为吸收顶部 `32 DIP` 控件带并让真实 9 pt 状态文字完整显示，分隔线由 16 收到 12 DIP；本机 144 DPI、`800×520` 的布局检查为 total 612 / viewport 621。
- 删除独立 `_lblExe`。主开关右侧状态继续显示已启用、已关闭或程序缺失；完整处理程序路径放入状态的 `ToolTipText` 和底部 `_lblStatus` 提示。状态栏空闲时显示处理程序路径，临时操作或错误提示优先显示，清空或切页后恢复路径状态。
- UI 探针同步为 14 个导航项、三条间隔线和三个工作台页，并明确禁止「工作台总览」「处理程序」项及 `_pageWorkbenchOverview`、`_lblExe` 字段。原生 144 DPI、`800×520` 下三个工作台页最大内容 675 / 视口 684；96/120/144/192 DPI 的缩放布局在 `960×640` 与 `1280×1000` 视口继续通过。
- `dotnet build .\VideoEnhancerPlugin\VideoEnhancerPlugin.vbproj -c Release -p:DesignTimeBuild=true` 与 UI 探针项目构建均为 0 警告 0 错误。`--appearance` 输出 `transparent-vertical-nav|top-master-switch|three-dividers|three-workbench-pages|path-tooltip-and-status`；`--scroll`、`--dpi`、默认倍率、`--image`、`--tooltips` 全部通过。`git diff --check` 在规范 README 新增行换行后通过。
- 关闭本机首轮预览宿主后仅替换 `C:/Program portable/3FUI/3FUI/Plugin/videoenhancer.3fui.dll`。安装前 DLL 为上一版 `14C0C7AF413A5EB4CC481CFBB8E2F629609D8CA39576A620B4B8A5CBB7DA52FF`，已备份到 `tmp/local-ui-preview-20261210/previous-preview-3/videoenhancer.3fui.dll`。新 DLL 为 `1.3.20.0`、387072 字节、SHA256 `8F41D35833DE118804DA6EDBEE20FE0C5C02FDCBADBC364F90DDC849610C5001`，安装前后哈希一致；随后启动 3FUI 进程 `3144`，6 秒后仍响应正常。
- 未使用 Computer Use 或主动截图。版本号保持 `1.3.20`，未改 CLI、后端、模型、配置和远端资产；源码与记录尚未提交，Git 工作树非干净。下一步由用户实际查看顶部主开关、三页工作台、路径提示和状态栏效果。

### 2026-12-10 22:29 取消状态栏常驻处理程序路径

- 用户截图指出底部状态栏不需要显示“处理程序就绪：<完整路径>”。`SetIdleStatus` 改为正常时只输出“就绪”；只有处理程序缺失时才显示红色错误路径。完整路径仍保留在 `_lblMaster` 的悬停提示中，状态栏不再设置路径 `ToolTipText`，底部信息图标也随之消失。
- 外观探针改为校验“正常时状态栏不包含路径，缺失时才包含路径”，并确认状态栏提示为空；四档 DPI 探针同步更新。`--appearance` 与 `--dpi` 全部通过，插件构建 0 警告 0 错误。
- 关闭旧预览宿主后仅替换插件 DLL。替换前文件为 `8F41D35833DE118804DA6EDBEE20FE0C5C02FDCBADBC364F90DDC849610C5001`，已备份到 `tmp/local-ui-preview-20261210/previous-preview-4/videoenhancer.3fui.dll`。新 DLL 为 `1.3.20.0`、387072 字节、SHA256 `D4BF22D8F27DDC5A74E16092F98EE6382DA0D04C8C55B44B605A8906C4A3C62C`，安装前后哈希一致；随后启动 3FUI 进程 `13024`，6 秒后仍响应正常。
- 未使用 Computer Use 或主动截图。版本号保持 `1.3.20`，未改 CLI、后端、模型、配置和远端资产；源码与记录尚未提交，Git 工作树非干净。

### 2026-12-10 23:06 合并重复页标题并恢复蓝色导航分组

- 用户截图指出页面标题「超分参数」与下方首个分组标题「超分引擎」层级重复，并希望利用纵列空余空间恢复蓝色标题。已从旧版预览 DLL `previous-preview` 的 UTF-16 字符串中确认原四组标题为「超分工作台」「媒体处理」「模型管理」「扩展工具」，按原分组恢复。
- 删除 `CreateWorkbenchPageHeading` 及三个工作台页的独立页面标题。超分页首个分组标题改为「超分引擎」，说明合并为“模型按后端过滤，彩色文字是参数名；输出倍率与 RTX VSR 在下方设置”；补帧页和 HDR 页的原页头说明也合入各自首个分组标题。
- `PluginPanel.vb` 用四个 `IsDescription` 导航项替换三条间隔线，标题颜色显式设为 LakeUI 默认的 CornflowerBlue。新增 `ApplyNavDensity`：窗口足够高时使用 30 DIP 标题与 10 DIP 纵列留白；空间不足时切换为 18 DIP 标题和 0 上下留白。原生 144 DPI、`800×520` 下 total 636 / viewport 636，仍无滚动；`960×640` 较高窗口恢复 30 DIP 标准标题。
- 三个工作台页取消重复页头后内容整体上移。原生 144 DPI、`800×520` 下超分/补帧/HDR 内容底部分别为 501、627、564，均小于视口 684；四档缩放布局和 `960×640`/`1280×1000` 检查继续通过。
- `--appearance` 通过 `blue-nav-titles|merged-page-headings`；`--scroll` 通过 `blue-nav-titles|adaptive-nav-density|nav-native-800x520-fit`；`--dpi` 通过 `blue-nav-titles|merged-page-headings|text-fit`。插件与探针构建均 0 警告 0 错误，`git diff --check` 通过。
- 本轮首次安装前的 `D4BF22D8F27DDC5A74E16092F98EE6382DA0D04C8C55B44B605A8906C4A3C62C` 已备份到 `previous-preview-5`；清理无引用常量并完成最终构建后，替换前的中间候选 `2D832C4FDFB8873FDDA349096553DBCC644026655CB7C787E2D26D22D2D1068D` 备份到 `previous-preview-6`。最终 DLL 为 `1.3.20.0`、387584 字节、SHA256 `5E8B8F67540F1973AAB32D2D4BF297449A36EC42C0A1FCC1FD8F29C1DDAA7AA2`，安装前后哈希一致；随后启动 3FUI 进程 `1704`，6 秒后仍响应正常。
- 未使用 Computer Use 或主动截图。版本号保持 `1.3.20`，未改 CLI、后端、模型、配置和远端资产；源码与记录尚未提交，Git 工作树非干净。

### 2026-12-10 23:20 收窄纵列、恢复分界线并修复补帧开关

- 用户截图要求二级纵列文字更靠近宿主一级菜单、整体列宽略收窄、恢复模块分界线、每页首组标题从顶端开始，并移除“彩色文字是参数名”的说明。`PluginPanel.vb` 将 `TabStripWidth` 从 210 调到 196 DIP，`TabItemTextPadding` 从 12 调到 6 DIP；顶部主开关行左内距不变，因此开关及标题起点不被这次文字左移影响。
- 导航保留四个蓝色分组标题，并在「超分工作台」「媒体处理」「模型管理」之后各加一条半透明分界线。`ApplyNavDensity` 同时管理标题、条目和留白：高窗口项高 32 DIP、标题 30 DIP、上下留白 10 DIP；最小窗口项高 28 DIP、标题 18 DIP、上下留白 0。原生 144 DPI、`800×520` 下 total 624 / viewport 636。
- `CreateWorkbenchLeadHeading` 将三个工作台页首组标题设为 32 DIP、无顶部内距，直接从页面内容顶端开始；后续分组仍保持 52 DIP 和 20 DIP 顶部留白。Upscale 页说明移除“彩色文字是参数名”，改为“模型按后端过滤；输出倍率与 RTX VSR 在下方设置”。
- 补帧开关根因是 BasicVSR++ 后端会无条件把 `_switchInterp.Enabled` 设为 False。现改为仅由总开关控制可用性；当 BasicVSR++ 与视频超分同时开启时，打开补帧会调用 `ResolveBasicVsrCombinedInterpolation` 自动关闭视频超分并提示，反向开启视频超分则关闭补帧，避免无效组合。
- `--appearance` 通过 `group-dividers|narrower-nav|basicvsr-interp-switch`；`--scroll` 通过 `group-dividers|narrower-nav|lead-heading-top|nav-native-800x520-fit`；`--dpi` 通过 `group-dividers|narrower-nav|lead-heading-top|text-fit`。插件与探针构建 0 警告 0 错误，`git diff --check` 通过。
- 关闭旧预览宿主后仅替换插件 DLL。替换前的 `5E8B8F67540F1973AAB32D2D4BF297449A36EC42C0A1FCC1FD8F29C1DDAA7AA2` 已备份到 `tmp/local-ui-preview-20261210/previous-preview-7/videoenhancer.3fui.dll`。新 DLL 为 `1.3.20.0`、388608 字节、SHA256 `8EF061E7ACA507E2AC684569A3325B8093CD78565C83623CAEBEC946790AC246`，安装前后哈希一致；随后启动 3FUI 进程 `21720`，6 秒后仍响应正常。
- 未使用 Computer Use 或主动截图。版本号保持 `1.3.20`，未改 CLI、后端、模型、配置和远端资产；源码与记录尚未提交，Git 工作树非干净。

### 2026-12-10 23:35 修正顶部信息图标与说明句号换行

- 顶部“已启用”状态的信息图标此前因所在列过窄被挤到第二行。`PluginPanel.vb` 将主开关行内部两个固定间隙从 4 收到 2 DIP，纵列右内距从 10 收到 4 DIP，并把 `_lblMaster.InfoIconSizeRatio` 设为 `0.65`、`InfoIconTextGap` 设为 `2`。原生 144 DPI 下标签宽 93、首选宽 90，文字与图标处于同一行；完整路径悬停提示保持不变。
- 用户确认分段页描述不需要改成悬停提示，只需去掉末句号。`CreateOfficialSectionHeading` 与 `CreateWorkbenchSectionHeading` 统一调用 `TrimDescriptionPeriod`，所有分组说明末尾句号在生成时裁掉，分段超分说明不再把最后一个句点挤到第二行。
- 外观探针新增分组说明无末尾句号、主开关信息图标不与文字分行两类断言；`--appearance`、`--scroll`、`--dpi` 全部通过，插件与探针构建 0 警告 0 错误，`git diff --check` 通过。
- 关闭旧预览宿主后仅替换插件 DLL。替换前文件为 `8EF061E7ACA507E2AC684569A3325B8093CD78565C83623CAEBEC946790AC246`，已备份到 `tmp/local-ui-preview-20261210/previous-preview-8/videoenhancer.3fui.dll`。新 DLL 为 `1.3.20.0`、388608 字节、SHA256 `A56A01FCC59C2C6D98285E6EEA9E160EB4962E3D9E490FE8138680C10533D5F1`，安装前后哈希一致；随后启动 3FUI 进程 `18660`，6 秒后仍响应正常。
- 未使用 Computer Use 或主动截图。版本号保持 `1.3.20`，未改 CLI、后端、模型、配置和远端资产；源码与记录尚未提交，Git 工作树非干净。

### 2026-12-11 00:04 BasicVSR++ 冲突确认、统一页首与导航文字微调

- 启动时读取 `AGENTS.md`、`docs/codex/INDEX.md` 和 `STATUS.md`；`git pull` 返回 Already up to date，`main` 与 `origin/main` 同基线 `66cd9216eb93332550994b74caaac3a362a9b295`。起始工作树保留了此前多轮 UI 重构的未提交源码、探针和记录，本轮只在其后继续，不覆盖用户改动。
- 用户截图指出 BasicVSR++ 冲突时只改状态栏，实际会误关超分或补帧。`PluginPanel.UpscalePage.vb` 新增 `BasicVsrConflictResolution` 与两条冲突解析函数；补帧开关、超分开关和后端切到 BasicVSR++ 三条交互路径均改为阻塞式 `ShowLakeConfirm`，默认“否”。取消时补帧或超分开关恢复为关闭，配置和另一项保持原状；确认后才关闭冲突项。`_basicVsrConflictConfirm` 仅作为探针注入点，运行时始终走 LakeUI 确认框。
- 用户截图要求各模块页首标题从 3FUI 的统一高度开始，导航文字仅右移约 2 px。`LakeParameterFormStandard` 新增 `PageTopInset = 8` 与 `PageLeadHeight = 32`；超分、补帧、HDR、实时预览、图片、分段、模型下载、模型转换、模型导入、右键超分共十页统一为顶端 8 DIP、标题高 32 DIP。模型下载页首行仍为 36 DIP，用标题底部 4 DIP 外距保持 32 DIP 标题，同时让“下载全部/刷新资源”按钮维持 28 DIP。`PluginPanel.vb` 将 `TabItemTextPadding` 从 6 调到 7 DIP，顶部主开关行和纵列宽度不变。
- 探针同步更新：`--appearance` 校验双向 BasicVSR++ 冲突取消/确认语义及提示文案，输出 `basicvsr-confirm`；`--scroll` 在 96/120/144/192 DPI 校验十页标题均为 8/32，输出 `unified-page-tops`；`--dpi` 继续覆盖四档缩放、控件高度、文本完整显示和模型列表列宽。插件与探针构建均 0 警告 0 错误，`git diff --check` 通过（仅 Git 的 LF/CRLF 提示）。
- `--appearance`、`--scroll`、`--dpi` 全部通过；`--image`、`--tooltips` 和默认回归也通过。`--image` 需使用 apphost `ModelMetadataUi.exe` 启动，使用 `dotnet ModelMetadataUi.dll` 时子进程 `Environment.ProcessPath` 指向 dotnet 宿主，会报找不到 `--echo-args`，属于调用方式问题，不是插件行为。
- 安装前本机 3FUI 已退出。替换前 DLL `A56A01FCC59C2C6D98285E6EEA9E160EB4962E3D9E490FE8138680C10533D5F1` 已备份到 `tmp/local-ui-preview-20261210/previous-preview-9/videoenhancer.3fui.dll`；新 DLL 为 `1.3.20.0`、389632 字节、SHA256 `5306DA8049C1403B74C480D7BEED61B77BEF2235D5E00D0F3395030F95F79842`，安装前后哈希一致。随后启动 `FFmpegFreeUI.exe` 进程 `1220`，8 秒后仍响应正常。
- 未使用 Computer Use 或主动截图。版本号保持 `1.3.20`，未改 CLI、后端、模型、配置和远端资产；源码与记录尚未提交，Git 工作树非干净。

### 2026-12-11 00:29 修复 TensorRT 保存阶段 OOM 并预置 1080p×4 引擎缓存

- 用户提供 3FUI 任务日志：`realesr-animevideov3` 在 RTX 3060 Laptop 6GB 上自动构建 1920×1080、4× TensorRT Engine，构建本身 29.89 秒成功，随后在 `convert_tensorrt.py` 的 `torch_tensorrt.save(..., output_format="torchscript")` 内触发 `torch.OutOfMemoryError: Tried to allocate 760.00 MiB`。堆栈显示 `torch.jit.trace` 的 `_check_trace` 再次运行模型并比较输出，第二遍占满显存；不是 TensorRT 编译或模型本身失败。
- `cli/embedded-tools/convert_tensorrt.py` 新增 `save_torchscript()`：先 `gc.collect()` 和 `torch.cuda.empty_cache()`，再在 `torch.no_grad()` 下执行 `torch.jit.trace(module, example, check_trace=False)`，最后 `torch.jit.save`。PTH 与 ONNX 两条转换路径都改走该函数；PTH 保存前释放 `wrapper`、`model`、`handler` 引用。`cli/third-party/RVE/high-bit-depth/src/pytorch/TensorRTHandler.py` 的 `save_engine()` 同步改为单次 trace，避免其他自动构建入口复现同一问题。
- 新增 `cli/tests/test_tensorrt_save.py`，用 AST 隔离 `save_torchscript` 验证 `check_trace=False`、只保存一次；同时禁止两个转换入口再出现 `torch_tensorrt.save(`。`test_tensorrt*.py` 共 8 项通过（1 项 GPU ONNX 默认跳过；单独设置 `VIDEOENHANCER_TEST_TRT=1` 后已通过）。`py_compile` 通过。
- 使用本机便携 Python 按真实任务参数执行 `convert_tensorrt.py`：1920×1080、4×、FP16，146.08 秒完成并生成 2,402,556 字节 engine；实测 `torch.jit.load` 后输出 `(1,3,4320,7680)`，`torch.isfinite` 为真；`validate_tensorrt_engines.py --width 1920 --height 1080` 返回 `ENGINE_VALID`。临时产物保存在 `tmp/local-ui-preview-20261210/trt-fix-test/`。
- 已备份并替换本机后端文件：备份在 `tmp/local-ui-preview-20261210/previous-backend-20261211/`（converter 原 `4DA42B66...`，handler 原 `D9490933...`）；安装后 converter `AEF19870FB8425D6EE3D7A7345798569F37639F581126F0E5F5794D8C23E93C1`、handler `07868585707BB19E04B7EE7A400B0681574A1C66940455FDB5F03C95834B4F05`。按前端缓存键计算并预置 `models/TensorRT-Cache/realesr-animevideov3__input-1920x1080__scale-4__tile-0__cfg-2e3ad79f51d5ac67595d__src-b8a837681107.engine`（SHA256 `2C1846F338314AD80924276061120121965A8CD5DE7E24AA13A078055515BD90`）；源权重 SHA256 前缀 `b8a837681107` 与日志一致，配置哈希复算为 `2e3ad79f51d5ac67595d`，同一任务重跑应直接命中缓存。
- 用户此前未见此问题的原因：此前 TensorRT 任务可能已命中旧缓存、使用较小分块/分辨率，或走 ONNX 保存路径；本次是首个按整帧 1080p、4× 原生模型自动构建并保存的案例，保存阶段的一次额外 trace 是新增触发点。
- 未使用 Computer Use 或主动截图。3FUI 曾由用户重启为进程 `18620`，随后用户已退出，当前未运行；版本号保持 `1.3.20`，未改 CLI、插件 DLL、模型、配置和远端资产。源码、后端补丁与记录尚未提交，Git 工作树非干净。

### 2026-12-11 08:07 主开关行间距两轮微调

- 用户先指出顶部主开关行仍不够紧凑，随后又指出“两处没有同步收紧导致不对称”。`PluginPanel.vb` 的 `BuildNavHeader` 行由 `78/2/38/2/-1` 改为标签 62 DIP、标签→开关间隙 4 DIP、开关 38 DIP、开关→状态间隙 6 DIP、状态列 72 DIP，末尾用透明弹性占位列吸收剩余宽度；`_lblMaster.TextAlign` 改为 `MiddleLeft`，使状态文字紧跟开关而不是被右对齐拉远。
- 探针同步增加三种主开关状态文字（已启用、已关闭、程序缺失）的宽度检查，并校验标签→开关与开关→状态的可视间隙都在 5–7 DIP 范围内。`--appearance`、`--scroll`、`--dpi` 全部通过，插件与探针构建 0 警告 0 错误。
- 关闭旧预览宿主后替换 DLL。替换前 `C3173A13B78439E6148E5CF4087952A52B869CC0BB62C99E39CE7F6668AFE280` 已备份到 `tmp/local-ui-preview-20261210/previous-preview-13/videoenhancer.3fui.dll`；新 DLL 为 `1.3.20.0`、389632 字节、SHA256 `D2302F70425C1BFDD16BFFD0B899C4E6A1C682F3F2A22D035525A4A266B92328`，安装前后哈希一致；随后启动 3FUI 进程 `3292`，8 秒后仍响应正常。
- 未使用 Computer Use 或主动截图。版本号保持 `1.3.20`，未改 CLI、后端、模型和配置；源码与记录尚未提交，Git 工作树非干净。

### 2026-12-11 08:35 非工作台模块第一批标准化与按钮文字标准

- 用户要求继续深度重制其他模块，并新增“按钮文字必须完整显示”的界面标准。`LakeParameterFormStandard` 新增 `ButtonMinWidth`、`ButtonTextPadding` 和 `MeasureButtonWidth()`，按 96 DPI 设计字号测量文字后加 24 DIP 留白；`PluginPanel.vb` 新增 `ConfigureActionButton()`，统一字体、主题、最小宽度和 28 DIP 高度。图片、分段、右键、模型转换、模型下载和实时预览的动作按钮已改用该入口。
- 修复了按钮被裁切的真实布局根因：`ModernHorizontalPanel` 在首次宽度为 0 时仍执行 `Anchor=None` 排版，会把按钮宽度写成 0；现在零宽布局直接返回，不再破坏控件的原始宽度。分段页“＋ 添加断点”等按钮的列宽也改为按测量结果生成。
- 非工作台页面统一到工作台的 20 DIP 左右内容边距：实时预览、模型下载、模型转换、模型导入和右键超分直接加页面 Padding；图片超分与分段超分的绝对根节点按 20 DIP 计算 left/width。实时预览页删除自定义标题标签，改用 `CreateOfficialSectionHeading("实时预览", "队列画面监看")`。
- 外观探针新增遍历十个模块的按钮文字完整性检查，当前全部通过；`--appearance`、`--scroll`、`--dpi`、`--image`、`--tooltips` 和默认回归全部通过，插件与探针构建 0 警告 0 错误。
- 关闭 3FUI 后仅替换插件 DLL。替换前 `43ECE871724BFF501E892FC4C1C799CF898F5A45F93EBFFA164A478B695656BD` 已备份到 `tmp/local-ui-preview-20261210/previous-preview-15/videoenhancer.3fui.dll`；新 DLL 为 `1.3.20.0`、389632 字节、SHA256 `BC6B8BC6EFE8636A220371A64D12AFF2B5D571115073618DF5CAA0E6C6855233`，安装前后哈希一致；随后启动 3FUI 进程 `4280`，8 秒后仍响应正常。
- 未使用 Computer Use 或主动截图。当前完成的是非工作台模块的基础外壳、按钮与页面边距标准化；列表、分段表格等专有布局仍保留功能特例，后续可按页继续收敛字段行密度。版本号保持 `1.3.20`，源码与记录尚未提交，Git 工作树非干净。

### 2026-12-11 08:13 导航蓝线与文字间距确认 10 DIP

- 用户指出截图中的“蓝线和按钮之间”应为“蓝线和文字之间”，并确认 10 DIP 的左内距合适。`PluginPanel.vb` 将 `TabItemTextPadding` 从 7 DIP 调到 10 DIP，扩大所选导航项蓝色竖线与文字的间距；`TabStripWidth`、顶部主开关行和所有页面布局未动。
- 外观探针同步将 `TabItemTextPadding` 断言改为 10；`--appearance`、`--scroll`、`--dpi` 全部通过，插件与探针构建 0 警告 0 错误。
- 关闭旧预览宿主后替换 DLL。替换前 `D2302F70425C1BFDD16BFFD0B899C4E6A1C682F3F2A22D035525A4A266B92328` 已备份到 `tmp/local-ui-preview-20261210/previous-preview-14/videoenhancer.3fui.dll`；新 DLL 为 `1.3.20.0`、389632 字节、SHA256 `43ECE871724BFF501E892FC4C1C799CF898F5A45F93EBFFA164A478B695656BD`，安装前后哈希一致；随后启动 3FUI 进程 `18476`，8 秒后仍响应正常。
- 未使用 Computer Use 或主动截图。版本号保持 `1.3.20`，未改 CLI、后端、模型和配置；源码与记录尚未提交，Git 工作树非干净。

### 2026-12-11 09:20 非工作台模块第二批重制、准备文件文案与单行页首回归

- 启动时读取 `AGENTS.md`、`CLAUDE.md`、`docs/codex/INDEX.md` 和 `STATUS.md`；`git pull --ff-only` 返回 Already up to date，`main` 与 `origin/main` 同基线 `66cd9216eb93332550994b74caaac3a362a9b295`。起始工作树保留了此前 UI 重构、TensorRT 修复和记录改动，本轮只在其后继续，不覆盖已有修改。
- 发现一处交接缺口：`STATUS.md` 最后记录为 08:35 / DLL `BC6B...`，但本机当时已安装未记录的 `2699E0...`，且 `tmp/local-ui-preview-20261210/previous-preview-16` 已存在。本轮先备份该未记录候选到 `previous-preview-17`，没有把未记录状态误当成已提交成果。
- 新增共享 `CreateModuleRow`：42 DIP 行高、10 DIP 内容顶端、32 DIP 编辑器，供非工作台页面复用。模型转换的输入/输出/操作行、模型导入的来源/操作行、实时预览的任务/底栏行全部改为标准 42 DIP；模型下载标题+按钮行改为 42 DIP，标题保留 32 DIP，按钮垂直居中并保持 28 DIP。
- 资源管理器右键超分从固定绝对布局改为响应式 `ModernGridPanel`：页首、双字段行、操作行、模型列表、底部应用行按网格分配，模型列表使用剩余高度，并补齐 `ItemSpacing` / `ContentPadding`。
- 图片超分从固定 328 DIP 根高改为响应式网格：输入、输出、命名/格式、倍率/开始按钮统一 42 DIP，进度条使用标准行，错误状态固定 48 DIP 并位于页面底部。删除 `ImageContentHeight` 与 `SyncImageRootBounds`。命名方式、格式、输出倍率改为彩色中文前缀。
- 分段超分从固定 656 DIP 页内滚动改为响应式网格：页首、准备文件、计数模式、两个开关、表头、分段表格、状态区按行分配，分段表格占满剩余高度并独立滚动。删除 `SegmentContentHeight` 与 `SyncSegmentedRootBounds`。准备文件、计数模式改为彩色中文前缀。
- 用户截图询问“添加文件列表”是否指 3FUI 准备文件。核对 `RefreshSegmentedVideos()` → `QueueHook.GetCurrentPrepareFilePaths()` → `HostAccess.GetFileListView(Form_v6_准备文件)` → `_UltraDetailListView1`，确认来源就是 3FUI「准备文件」页，不是编码队列。标题说明、视频框前缀、占位文案、刷新按钮和空列表错误统一改为“3FUI「准备文件」页”，按钮改为“刷新准备文件”。
- 第一版裁切修复曾把 `PageLeadHeight` 提到 64 DIP 以容纳两行说明。用户明确否决“两行标题的处理”，已完整回退为 32 DIP；随后改为压缩各模块说明到单行，并新增 `--scroll` 回归：96/120/144/192 DPI 所有模块页首说明必须保持单行、不换行裁切。下载页标题列、Shell 页说明也进一步缩短以适配窄视口。
- 插件和探针构建均 0 警告 0 错误。最终 `--appearance`、`--scroll`、`--dpi`、`--image`、`--converter`、`--tooltips` 和默认回归全部通过；`--scroll` 输出新增 `module-field-rows|responsive-module-pages`，`--dpi` 验证响应式页面高度、32 DIP 编辑器、28 DIP 按钮和四档文字/列宽；`git diff --check` 仅提示既有 LF/CRLF 转换。
- 本机预览已更新：先安装首批候选 `8159...`，备份未记录候选 `2699...` 到 `previous-preview-17`；再安装含 3FUI 文案与响应式页面的中间候选 `0CEE...`，备份 `8159...` 到 `previous-preview-18`；用户否决两行页首后，回退为 32 DIP 并压缩单行说明，最终 DLL 为 `1.3.20.0`、387584 字节、SHA256 `88C4F6DF77268DB718D67CB13D9A4C0359BAF0287ECE619B4CCCDDB94B9C00AF`。替换前 `0CEE...` 备份到 `previous-preview-19`，安装前后哈希一致；3FUI 已启动为进程 `31188`，8 秒后响应正常。
- 未使用 Computer Use 或主动截图。版本号保持 `1.3.20`，未改 CLI、后端、模型、配置和远端资产；源码与记录尚未提交，Git 工作树非干净。根目录仍有先前遗留的空 `$log` 和 `cli/tests/test_tensorrt_save.py` 未跟踪文件，本轮未处理。

### 2026-12-11 10:04 统一 TensorRT 与 RIFE 引擎缓存

- 启动时读取 `AGENTS.md`、`docs/codex/INDEX.md` 和 `STATUS.md`；`git pull --ff-only` 返回 Already up to date，`main` 与 `origin/main` 同基线 `66cd9216eb93332550994b74caaac3a362a9b295`。起始工作树包含此前多轮 UI、TensorRT 和后端未提交改动，本轮在其后继续，不覆盖已有修改。用户明确说明旧缓存无需兼容，重新生成即可。
- 新增并收敛 `EngineCacheLayout`：统一根目录为 `models\Engine-Cache`，自动超分为 `TensorRT-Auto`、手动转换为 `TensorRT-Personalized`、RIFE 为 `RIFE\<模型名>__<相对路径SHA256前12位>`；`Ensure()` 创建三分区并生成 `README.txt`，不扫描、不迁移旧目录。`Program.cs` 的自动 Engine 路径、Engine 验证扫描和 `--list_backends --engine_dir` 均改到新根目录；`ModelCapabilityCatalog` 改为只从 `Engine-Cache/TensorRT-Auto` 回溯源模型能力。
- RIFE 缓存不再留在权重旁。正常任务和 `--prepare-interp-engine` 都会计算模型专属 RIFE 目录并设置 `VIDEOENHANCER_RIFE_ENGINE_CACHE_DIR`；`prepare_rife_tensorrt.py` 新增 `--cache-dir`，若后端未按该目录落盘会直接失败。`EnsureRifeEngineCacheCompatibility()` 对 `InterpolateRIFE.py` 做幂等、定点的两处重写：`trt_cache_dir` 读取环境变量，`TorchTensorRTHandler` 使用该目录。独立外部后端也只改这一处缓存路径，其余 Python 文件不动。
- UI 已按用户最初要求把“打开引擎缓存”放在“检查更新”左侧，按钮打开 `models\Engine-Cache`；模型转换页输出到 `Engine-Cache\TensorRT-Personalized`，右键超分补扫排除整个 `Engine-Cache` 并继续排除两个旧目录。模型下载页按钮文案改为说明 TensorRT 自动/手动和 RIFE Engine 都在同一根目录，可直接整体删除后重建。
- 验证覆盖：CLI、插件、探针构建 0 警告 0 错误；七个 UI/回归模式全部通过；外观探针新增统一路径与 RIFE 稳定子目录断言；发布单文件 EXE 在临时外部后端夹具中执行真实 `--list-models`，确认补丁、目录、README 生效且旧目录未创建；补丁后的 Python 文件语法通过。
- 本机部署：旧插件 DLL `88C4...`、旧 CLI 和旧 `InterpolateRIFE.py` 备份到 `tmp/local-engine-cache-preview-20261211/backup`；安装新插件 DLL `AEA4D10A6724BBE94DB19BFD310427B0E01C3D89E1ABB26FA398F1D98C970F4F`（388608 字节）与发布 CLI `726C47AA230ADF58735F210539AECD3632BAB411AA3DD3B13B6C7C6C9DFE27CB`（12,680,241 字节），安装前后哈希一致。运行安装版 CLI 触发真实后端补丁与 `Engine-Cache` 创建成功；旧 `models\TensorRT-Cache` 的 3 个 Engine（7,216,052 字节）已移到 `tmp/local-engine-cache-preview-20261211/legacy-models/TensorRT-Cache`。随后启动 `FFmpegFreeUI.exe`；用户确认该宿主是本人主动退出，当前未运行，不是异常，安装文件保留。
- 未使用 Computer Use 或主动截图。版本号保持 `1.3.20`，未改模型、用户配置、版本号或远端资产；源码与记录尚未提交，Git 工作树非干净。

### 2026-12-11 10:31 右键超分模型池后端同步与计数提示

- 用户要求继续看右键超分。读取实际配置发现 `ShellModels` 为空且注册表 `VideoEnhancer.Upscale` 菜单不存在，说明资源管理器右键菜单当前没有模型；页面模型下拉又固定默认 NCNN，忽略了用户配置中的 TensorRT 工作台后端，导致只看到 21 个而不是 TensorRT 的 69 个。这不是模型丢失。
- `PluginPanel.ShellPage.vb` 新增六后端选项常量和 `PreferredShellBackendIndex()`：右键页首次构建时按 `_config.Backend` 选择后端，`rtxvsr`/空值回退 NCNN。加载完成后在状态栏显示“当前后端共 N 个可用模型”；TensorRT 等同时包含 PTH 与 ONNX 的列表增加 `PTH ·` / `ONNX ·` 来源前缀，避免同名项难区分。
- `LoadShellModels()` 增加请求版本号，只有最后一次后端选择对应的目录结果能回填下拉框，避免快速切换后端时旧进程结果覆盖新结果。添加成功/重复添加现在都有明确状态提示；页首说明改为“添加并应用后显示在图片右键菜单”，明确资源管理器菜单只显示手动添加的模型。
- 插件和探针构建 0 警告 0 错误；`--appearance` 新增默认后端跟随、RTX VSR 回退、BasicVSR++ 索引、来源前缀和页面说明断言并通过；`--dpi` 与 `--scroll` 通过。安装版 CLI 六后端目录实测计数已写入验证记录。
- 候选 DLL `3C698C6EF9C2EE53045A5D6880DB54011EA2AEBC75C4C78F411915154EE6AE0E`（389632 字节）已构建。检查安装时 3FUI 正由用户运行（进程 `11640`），没有强关或热替换；当前安装哈希仍为 `AEA4...`，待用户退出后安装。
- 未使用 Computer Use 或主动截图。版本号保持 `1.3.20`；源码与记录尚未提交，Git 工作树非干净。

### 2026-12-11 11:03 修正“工作台模型”字段标题层级

- 用户指出“工作台模型”标题比右侧内容更小。该行原使用 `CreateOfficialCaption` 的 9.0 pt Muted 样式，而内容 `HtmlColorLabel` 继承了偏大的默认字体。现标题改为 9.6 pt `Microsoft YaHei UI` / `UiTextSecondary`，内容包括空态提示固定为 9.0 pt YaHei，标题字号和视觉权重均高于内容。
- 外观探针新增字段标题字号必须大于内容字号的断言；`--appearance`、`--dpi`、`--scroll` 全部通过，插件和探针构建 0 警告 0 错误。
- 最终 DLL `A2008051C2075C19D6D87A3C61F8F5FE72B68168FC41044FA40505A5C24313F2`（389120 字节）已安装；上一版 `B1E6...` 备份到 `tmp/shell-caption-standard-20261211/backup`，安装前后哈希一致。3FUI 启动为进程 `29408`，10 秒后响应正常；收尾时已退出，近 15 分钟应用日志无 FFmpegFreeUI 相关异常。
- 未使用 Computer Use 或主动截图。版本号保持 `1.3.20`；源码与记录尚未提交，Git 工作树非干净。

### 2026-12-11 10:56 右键超分改为复用工作台当前模型

- 用户反馈右键页平铺模型太多、无法区分，要求复用超分工作台能力并把工作台里的模型直接加入。已删除右键页独立的后端/模型下拉框和 69 项目录加载，改为读取工作台当前 `_config.Backend`、`_config.Model`，并用 `_modelCatalog` 取可读名称；页面摘要显示“后端 · 来源 · 模型”，按钮为“加入当前工作台模型”。
- `OnShellAdd()` 直接保存当前工作台模型到 `ShellModels`，同一后端+模型自动去重；RTX VSR 明确指出不支持图片右键超分。不同后端仍受支持：在工作台切换 CUDA/TensorRT/ONNX 等后端和模型，再次加入即可，每项在配置和注册表命令中保留自己的 `Backend`。
- 移除 `LoadShellModels()`、`_shellCatalog`、`_shellModelLoadVersion` 和右键页专用模型选择控件，页签激活只刷新工作台摘要；空列表提示改为引导用户先在工作台选模型再点上方按钮。页首说明缩短为“工作台模型加入后显示在图片右键菜单”，四档 DPI 均保持单行。
- `--appearance` 新增复用工作台模型测试：CUDA 与 TensorRT 两个模型先后加入成功，重复加入被拒绝，`ShellModels` 最终两项且后端/模型正确；测试后清空。`--dpi`、`--scroll`、`--shell` 全部通过，插件与探针构建 0 警告 0 错误。
- 最终 DLL `B1E6BCD16154281F034CBC88B620838B1DBA75D72BE703C1FB1310EC19619936`（389120 字节）已安装；上一版 `2D7C...` 备份到 `tmp/shell-workbench-reuse-20261211/backup`，安装前后哈希一致。3FUI 已启动为进程 `17744`，响应正常。
- 未使用 Computer Use 或主动截图。版本号保持 `1.3.20`；源码与记录尚未提交，Git 工作树非干净。

### 2026-12-11 12:16 跨 Y 后端评估、集成和候选验证

- 同工具接续。已读 AGENTS、INDEX、STATUS，执行 git pull、git status、git log。GitHub 发布/提交与 ModelScope 通道核对结果：TNTwise/REAL-Video-Enhancer 稳定版 2.4.1，v2-main 的 #260（fc511ca3）适用，refactor 仍在改包结构。maxzrb/RTXHDR-RTXVSR 的 rve-patches 2db5b025 已包含 Zennmn 1.0.2，领先 4 提交，模型仓库最新运行包为 RTXVideoRuntime_20261004.7z。PyPI 有新版 torch/torch-tensorrt、TensorRT、ORT 等，未整套替换。RIFE NCNN 包 1.4.5 无更新。
- `cli/Program.cs` 用单调计时和暂停采样计算首条进度后的有效时间。主视频流以 ffprobe V:0 为准，缺失时只看 FFmpeg 视频描述。RTX 输入输出补传原色与传递函数，VSR 的 HLG 中间片沿用 HLG。旧 CLI 对 BT.709「测试 HLG PQ.mkv」误拦截已复现。两个 FFmpeg 构建仅写输出参数均出现 unknown，传入原始帧元数据后实测恢复。只核验标记、像素格式和帧数，未做 HDR 屏幕视觉标定。
- `cli/third-party/RVE/high-bit-depth` 的 rve-backend.py、src/FFmpeg.py、FFmpegBuffers.py、utils/VideoInfo.py、ncnn/UpscaleFloat.py 及 `cli/embedded-tools/rve-image-backend.py` 增加暂停、元数据回退、NCNN 版本回报、自动选卡和模型/设备释放顺序。补充 README、核心说明、test_high_bit_depth_regressions.py、rtx_nvenc_regression.py。使用 PyPI CP312 win_amd64 wheel，SHA-256 见核心说明。按正式包基线整体替换 ncnn、ncnn.libs 和对应 dist-info 并锁定后端 requirements，重建 MANIFEST，包含本地既有 TensorRT 保存、RIFE 缓存修订。
- `dotnet publish cli/VideoEnhancer.csproj -c Release --no-restore`，最终 EXE SHA256 2553D8122B8DCB573BEF60EC5EB0793A5F788B0319789886BEB44D63468F0880。隔离 Python 3.12.9、RTX 3060 Laptop + AMD Radeon，unittest 启用 VIDEOENHANCER_TEST_TRT=1，38+7 项通过（final-tests.log、extra-tests.log）。rtx_nvenc_regression.py 共 14 项通过（rtx.log，RTX 代码完成后仅调整 RVE 资源及测试）。CUDA HLG 超分 2560×1440 6 帧，RTX VSR PQ/HLG 1280×720 各 6 帧。NCNN 图片 RGB48、视频 3 帧，RIFE 单独和组合 5 帧。独立脚本旧新库均复现过清理异常，最终 verify21-0/1.log 两卡各 21 个模型 128×128 随机图块重复推理一致并正常退出。不同版本存在像素差异。带 RIFE 任务仍偶发清理异常，旧版组合复测也出现，尺寸和帧数校验成功。
- `release/prepare-backend-update.ps1` 比对公开 2026.12.04.1 完整包（SHA256 bc2e5d04cb4e365b9a17e989fadeac94032d9f42236e819d0768e26e480e0f40）和候选，完整包 3,393,996,999 字节，SHA256 2d251c70801fd8dbea74ed34fdf5666666c09de62af1da5256229d54fcf2060b。使用快速压缩，发布前可按体积需求重压并重做审计。增量包 4,209,536 字节，SHA256 c8b7f5bf5b83a9de32f15551f5e535f99c1ecbcb6825c1c08829e69a6a1d32fb。保留 5 段链，`--apply-backend-patch` 和 `--backend-status` 实测 current；verify-upgrade.log 确认 8 加、17 替换、9 删及清单。自动审批策略拒绝清理隔离升级副本 `upgrade/python`，该验证目录保留。
- 本轮改动 git diff --check 通过。全树普通检查另报已有 VideoEnhancerPlugin/README.md:125、cli/README.md:62 行末 CR，按 cr-at-eol 检查通过。Git main 非干净，未提交，版本迭代记录待正式版本切换。未使用 Computer Use。

### 2026-12-11 12:51 本机安装跨 Y 后端候选

- 用户要求安装候选包。同工具接续，复核 AGENTS、INDEX、STATUS 和 Git。安装前 3FUI 和后端均已退出，34 个补丁路径有 31 项符合旧版、3 个 TensorRT/RIFE 脚本已符合候选。核验安装源 EXE 和补丁 SHA256，备份旧 EXE、版本标记及已有目标文件共 28 份到 `tmp/backend-y-20261211/install-20261211-1247/backup`，操作清单为同级 backend-patch.json。
- 在本机 `C:/Program portable/3FUI/3FUI/Plugin/videoenhancer` 原子替换 CLI（726C47AA… → 2553D8122B8DCB573BEF60EC5EB0793A5F788B0319789886BEB44D63468F0880），执行安装版 --apply-backend-patch，由 2026.12.04.1 升至 2026.12.11.1。--backend-status 指定本地候选通道为 current，NCNN 1.0.20261020。安装后、实测后补丁与清单均通过，DLL 及用户配置哈希一致。
- 安装版 CLI 实测 NCNN AnimeVideoV3 2x 自动使用 RTX 3060，图片 256×192 rgb48be，视频 256×192 gbrp16le 3/3 帧。带 HLG PQ 文件名的 BT.709 素材经 RTX HDR 生成 640×360、10 位 BT.2020/PQ，6/6 帧。日志位于上述安装目录下的 apply.log、image.log、video.log、hdr.log。未启动 3FUI 窗口，未用 Computer Use。本次未重测 NCNN RIFE 偶发退出警告。
- 更新 STATUS 与 version/工作进度.md。本机预览安装，后续仍需跨 Y 正式发布。未提交或推送，Git 工作树非干净。

### 2026-12-11 19:19 升级 FFF API 20/LakeUI 5.508 并安装 1.4.0 候选

- 同工具接续。用户确认新版应同步升级 FFF.Native 与 LakeUI，并要求先安装本机，待真机核验后再继续发布。已复核 AGENTS、INDEX、STATUS，执行 `git pull --ff-only`，`main` 与 `origin/main` 仍同步，起始工作树有跨轮未提交改动；本轮不覆盖既有改动。
- FFF 最新正式版为 2026.12.9，API 20；LakeUI 最新 NuGet 版为 5.508.0。官方 FFF 容器 20,332,605 字节、SHA256 `3B14C14804B89B65F7851A90A5E6077336855E98083DB6F27792EB545DF5F30C`，从容器提取 16 个 DLL 并逐项锁定。FFF 源码提交 `51e9d11cc81a02aeaa0c386ed2410289ccfb28f0`，源码归档 2,746,660 字节、SHA256 `888DA6EC71DDEB437791AD320E1B8D0EDE400AE9470F2582A4A0D5732827ADA6`；LibRaw 0.22.3、FriBidi 1.0.16、vcpkg e03dc9b 源码哈希均通过。更新 `runtime.json`、许可证、SOURCE、安装目录 `bin/fff-native-20`、README、发布流程和第三方审计；AGENTS 新增每次发行必须刷新 FFF.Native API 与 LakeUI 的硬性要求。
- `VideoEnhancerPlugin.vbproj` 与 CLI/UI 探针锁定 LakeUI 5.508.0；插件与 UI 探针目标框架为 net11。`dotnet restore` 与 `dotnet build VideoEnhancer.slnx -c Release --no-restore` 均 0 警告 0 错误，实际解析 LakeUI 5.508.0.0。反射实测 FFF 配置结构 112 字节、快照结构 608 字节；`FFF3FP_GetApiVersion` 实际返回 20。
- LakeUI/UI 探针 `--appearance`、`--scroll`、`--dpi`、`--image`、`--converter`、`--tooltips`、`--shell` 和默认回归全部通过。首次 `--image` 经 `dotnet ModelMetadataUi.dll` 启动时因测试回读参数拿到 `dotnet.exe` 失败，改用项目 apphost 后完整通过，未修改产品代码。
- 发布构建 `dotnet publish VideoEnhancer.slnx -c Release --no-restore` 成功，生成 Artifacts 中运行 EXE、手动安装 ZIP、安装器、便携载荷和 249 项独立源码包。GitHub 直链曾因证书吊销检查和 codeload 单连接限速受阻；改用 `--ssl-no-revoke`、HTTP/2 和 Range 下载后，`aria2-next` 2.8.3 的 EXE 与 41,412,730 字节源码归档均通过既有 SHA-256，未改变锁定的依赖版本。
- `release/test-third-party-package.ps1` 171 项通过并实测 API 20；`test-native-archives.ps1` 40 项通过；下载集成第一次运行在“断点续传 Range”断言上出现一次瞬时失败，随后同一夹具完整 8 项通过；`test-backend-updater.ps1` 10 项、`test-backend-channel-history.ps1` 5 项、`test-release-gates.ps1` 5 项、安装器、最终 Burn 清理和自更新回滚全部通过。
- 用隐藏 STA 窗口和最终安装目录中的 16 个 DLL 实测 FFF D3D12 API 20：320×180/8 秒 FFV1 素材打开成功，播放位置约 211 万 ticks，暂停状态 4，拖动到约 3051 ms 后继续播放成功。该测试同时确认 Config=112、Snapshot=608/version 23，未使用 Computer Use。
- 后端最终全量包 3,393,999,368 字节、SHA256 `28138451b54da8e6edd7396a8a7207b10c0c314b1a15a9154dfc219ae2479111`，经解压逐文件验证与 `candidate/python` 一致。相对 2026.12.04.1 为 8 加、18 替换、9 删；新补丁 4,211,352 字节、SHA256 `8401a585de9f4c6485106b7b096dacf0b6b3481ba17f3d60d2257cf07cb1f958`，保留 5 段链。`channel.json` 2,951 字节、SHA256 `16192649094b76df398ea4851705370f2a2591e9459f365236489252d33951ca`。
- 最终暂存发布资产：运行 EXE 12,847,973 字节/`901de597c4fdc1f7193fee30ffa4eb6edf5091ffab953748ed6936bba7e2bd17`；安装器 20,604,270 字节/`560a51be27026ad7da4dec569ba8e0c3dc6162c19784262865a87dba8560481a`；手动 ZIP 22,842,279 字节/`b44e6b5318f491a11f9946c9b7079b5b57e74eba66d5daf0069dda90ebe27b03`；源码 ZIP 66,390,574 字节/`01f356f6e31986fb8db6ed8457ebca04943b0954ecc64399909cfd76f5b6cbe4`；stable.json 1,094 字节/`19065f59a0e56d4c1df260da158afc2f5234e2fae12164109b6eafb0118f7ac5`。
- 本机静默安装最终内部载荷到 `C:/Program portable/3FUI/3FUI`。安装期间无 3FUI 进程，旧 DLL `A2008051…13F2` 和旧 CLI `2553D812…0880` 及配置/后端目标备份到 `tmp/local-1.4.0-install-20261211/backup`。安装后插件 DLL `D51D8F3FD56AAB43513272E4831A2D20E7FCCFF3EFA01318753E8912C80EE9F0`、CLI `901DE597C4FDC1F7193FEE30FFA4EB6EDF5091FFAB953748ed6936bba7e2bd17`，CLI `--version` 返回 1.4.0；配置哈希保持 `285474BD…F209`，159 个模型文件保留，FFF 16 个 DLL 就位；后端标记为 2026.12.11.1，使用本地最终 channel 查询为 current。3FUI 已启动为进程 7988，8 秒后 `Responding=True`。
- 未使用 Computer Use，未提交、未打标签、未上传 GitHub/ModelScope，也未发布任何公告。`release/release-notes.txt` 已新增“升级 FFF.Native 2026.12.9 API 20 与 LakeUI 5.508.0”，但当前 dist stable/source 仍是在该行追加前生成，用户核验通过后必须重新运行一次正式发布构建刷新五项资产及 stable notes，再执行提交、标签和双源发布。
- Git 当前 `main` 与 origin 同步，但工作树非干净；`git -c core.whitespace=cr-at-eol diff --check` 通过。根目录仍有先前遗留的空 `$log`。下一步等待用户真机核验插件、预览、图片、视频、HDR 和后端处理。

### 2026-12-11 19:36 冻结 1.4.0 最终资产

- 用户确认本机 1.4.0 真机核验通过并授权继续发布。再次执行 `release/build-modelscope-release.ps1`，确保依赖升级说明进入最终 release notes、stable.json 和独立源码包。后端全量包再次逐文件解压核对，增量补丁与 channel 重新生成。
- 最终发布资产：运行 EXE 12,847,973 字节/`901de597c4fdc1f7193fee30ffa4eb6edf5091ffab953748ed6936bba7e2bd17`；安装器 20,604,286 字节/`a20eaf52eb09beab42d70a87b03290d8ae4e507ade8d211d099a94a871dc7805`；手动 ZIP 22,842,279 字节/`c09c1a7fc484d3dec19dbc213fa9f8e1e72e8825ec577216657b8e6843d1eff1`；源码 ZIP 66,390,630 字节/`003295cfae9c0fe4d25f2fadfeb01f39fcc9777f28000df9a18a1770732956da`；stable.json 1,175 字节/`bad41174d75dfb9afcbcf00c6adba78e72aa279316f3bcc1621a1c5956c53b54`。
- 最终后端资产：完整包 3,393,999,368 字节/`28138451b54da8e6edd7396a8a7207b10c0c314b1a15a9154dfc219ae2479111`；补丁 4,211,358 字节/`cd73ca45dc9d6bc5903d1ffea53857072630c2ba7b50286a1f891f512ede644c`；channel 2,951 字节/`3dcd25ec0a44f2743a15b533ecb63dc568562f03ce7156134acfa512760cdf3e`；审计 SHA256 `412fa9e9833c36edf63f4621871d18caef1015e47683a667bf559c8d25f64b69`。
- 最终 API 20 预览通过：320×180 视频，播放位置约 189 万 ticks，暂停状态 4，拖动约 3047 ms。最终 Burn 清理也通过 success/invalid-root/rollback/plugin-error-log/no-default-log/no-package-cache/no-bundle-cache/no-registration。
- 本机已安装的 EXE/DLL 哈希与最终发布构建相同，配置、159 个模型文件和后端 2026.12.11.1 保持。下一步提交全部源码与记录、推送 `main` 和注释标签 `v1.4.0`，随后按后端完整包、补丁、channel、GitHub 五资产、ModelScope 镜像顺序发布。

### 2026-12-11 19:53 正式发布 1.4.0

- 同工具接续，用户确认本机真机核验通过并授权发布。`main` 发行提交 `95a79a36` 和注释标签 `v1.4.0` 已推送，标签未移动。
- 后端完整包 `Backend/python_20261211_1.7z`、增量包 `Backend/patches/2026.12.04.1_to_2026.12.11.1.7z` 和 `Backend/channel.json` 已上传 ModelScope。远端 channel 与本地文件字节一致，包含完整包、5 段补丁和 5 个旧版基线。完整包与最新增量包均重新下载，大小和 SHA-256 分别为 `28138451…9111`、`cd73ca45…644c`，与冻结记录一致。
- GitHub Release `v1.4.0` 已创建并成为 Latest，五项资产名称、大小和 API `digest` 全部与冻结值一致。源码 ZIP 仅发布在 GitHub；本体运行 EXE、安装器、手动 ZIP 和 `stable.json` 同时上传 [ModelScope Releases](https://www.modelscope.cn/datasets/AerithDream/VideoEnhancer-Releases)，Models 的 `Plugin/videoenhancer.exe` 已同步为同一正式 EXE。
- ModelScope 远端实际下载复核通过：本体 EXE、安装器、手动 ZIP、`stable.json` 和 Models 备用 EXE 均与本地大小及 SHA-256 一致。双源 stable 清单版本为 1.4.0，包路径为 `releases/1.4.0/VideoEnhancer-1.4.0-win-x64.exe`，大小 12,847,973 字节，哈希 `901de597…bd17`。
- 发布验证沿用冻结候选证据：全解决方案与发布构建 0 警告 0 错误；八组 UI 回归、第三方包 171 项、归档安全 40 项、下载集成 8 项、后端更新器 10 项、通道历史 5 项、发布门禁 5 项、安装器、自更新失败回滚、Burn 清理和 API 20 真实 D3D12 预览通过。首次下载集成曾出现一次瞬时 Range 断言失败，同一夹具重跑完整通过，产品代码未改。
- 已知限制：许可证原文保留上游文件已有的空白差异，未改写许可证内容。下一步提交本次 STATUS、中文工作进度和版本迭代记录更新并推送；发布资产与标签不再重建或移动。

### 2026-12-12 13:13 RTX HDR 预设兼容、30 秒调参与手机真机文件

- 同工具接续。基于《缎带英雄》全片抽帧定位到 `00:38:27–00:38:57` 的火灾场景，画面同时包含火焰高光、浓黑结构、暖色天空和多角色动态，作为 30.73 秒 HDR 测试段。源视频为 H.264 8-bit BT.709 SDR、1920×1080、24/1.001 fps。
- 在 RTX 3060 Laptop、驱动 621.47 上比较对比度、饱和度、中灰度和最大亮度的单变量效果。推荐 `100 / 95 / 44 / 1000`：保持预设原生对比度和 NVIDIA 中性中灰度，仅将饱和度收至 95，避免高饱和动画色块过冲；1200 nit 在该片没有带来足够可见增益。多帧 HDR→SDR 复核显示 50 中灰度会整体提亮，故不采用。
- 定位到预设兼容根因：3FUI 硬编预设假设输入是 CUDA 帧，而 RTX HDR sidecar 通过命名管道提供系统内存中的 `x2bgr10le`。`cli/Program.cs` 增加 `NormalizeRtxHostEncoder`，仅在该模式下向用户滤镜链前插入 `hwupload_cuda`，完整保留 `scale_cuda=format=p010le`、编码器、P2/HQ/CQ30、像素格式和音频参数。30 秒正式段全 CUDA 输出保持约 61–66 fps。
- `cli/RtxVideoBackendClient.cs` 增加宿主失败回调：FFmpeg 非零退出时立即取消 sidecar 并回传 stderr；FFmpeg 正常退出码 0 不误判。旧 `x265-params` 缺前导 `-` 的错误样本从无限挂起变为约 18 秒明确报错。
- 预设兼容矩阵各编码 24 帧：`NVENC-HEVC-Fast`、HEVC P7、SVT-AV1 CRF38、SVT-AV1 CRF20、x265 K02/K10/K06 全部通过，输出均为 BT.2020/PQ 且视频位深为 10-bit。RTX 3060 Laptop 无 AV1 NVENC，AV1 硬编预设无法实测。`预设-20261123-120128` 的 `x265-params` 缺少 `-`，属于预设自身语法错误。
- `test_rtx_hdr_controls` 9 项通过；`dotnet build VideoEnhancer.slnx -c Release --no-restore` 0 警告 0 错误；`git diff --check` 通过。安装版单文件 CLI 已替换并验证 `--version` 返回 1.4.0，HEVC 与 SVT-AV1 各 24/24 帧通过。活动配置数值已写入，HDR 总开关保留关闭。
- Android `MEP-AN00` 已通过无线 ADB 配对。6 个参数文件（Neutral、Recommended、MiddleGray50、MaxLum1200、Contrast90、Saturation90）和 `HDR_TEST_GUIDE.txt` 位于手机 `Movies/VideoEnhancer-HDR-Tests`，文件大小与 SHA-256 全部一致，媒体库已触发扫描。未启动或操作播放器，未使用 Computer Use。
- Git 当前 `main` 与 origin 同步，工作树有 `cli/Program.cs`、`cli/RtxVideoBackendClient.cs`、`cli/tests/rtx_nvenc_regression.py`、`cli/tests/test_rtx_hdr_controls.py` 和两份状态记录共六个修改，未提交。下一步等待手机实际观感反馈，再决定是否调整推荐参数并提交。

### 2026-12-12 13:32 更换为 CS 30 秒 HDR 对照片段并推送手机

- 用户否决《缎带英雄》火灾段，指定 CS 录屏文件。源视频 63,539,226 字节、137.166 秒、1920×1080/30 fps、HEVC Main 8-bit BT.709 SDR、AAC 双声道。重新生成 12 帧全片联系表，并用视频理解抽查原片和候选窗口，最终选择原片 `00:01:35–00:02:05`。
- 为避免 MP4 流复制从关键帧提前起切，以 x265 CRF16 精确重建 30 秒 SDR 测试输入，输出 900 帧、1920×1080/30 fps、BT.709。随后用安装版 1.4.0 CLI 和原样 `NVENC-HEVC-Fast` 预设生成 Neutral、Recommended、MiddleGray50、MaxLum1200、Contrast90、Saturation90 六组，全部为 HEVC Main10/P010/BT.2020/PQ、900/900 帧，文件大小约 12.86–13.09 MB。
- 六组文件和 940 字节 `HDR_TEST_GUIDE.txt` 已通过无线 ADB 推送至手机 `MEP-AN00` 的 `Movies/CS-HDR-Tests`，旧 `Movies/VideoEnhancer-HDR-Tests` 保留。逐文件 `toybox sha256sum` 与本地 SHA-256 全部一致，Android MediaStore 已记录 6 个新视频。未启动或操作播放器。
- 推荐参数仍暂定对比度 100、饱和度 95、中灰度 44、最大亮度 1000。本轮只新增 `tmp` 测试素材和两份状态记录，没有新增源码修改；现有六个未提交修改不变。等待用户对该 30 秒 CS 片段的手机观感反馈后再定稿和提交。

### 2026-12-12 13:36 加入 CS 原始 SDR 30 秒片段

- 按用户要求，将 HDR 六组共用的同一 30 秒 SDR 母版复制为 `SOURCE_SDR_095-125.mp4`，推送至手机 `Movies/CS-HDR-Tests`。文件 38,556,276 字节，本地与手机 SHA-256 均为 `886151A3711D14DA4DC986C138C0CDA5CADCDDBAA3D8F399496E454999E851E4`。
- 更新手机端 `HDR_TEST_GUIDE.txt`，将 SDR 母版列为第一项、推荐 HDR 列在其次。Android MediaStore 已扫描到 `Row: 49 SOURCE_SDR_095-125.mp4`。旧目录和其他测试资产保留。

### 2026-12-12 13:58 RTX HDR 观感下降的预设、转换与映射分层诊断

- 用户反馈六组参数实看几乎没有区别，但 HDR 相比原始 SDR 明显放大瑕疵、画质严重下滑，画面从柔和变得锐利。保持 `NVENC-HEVC-Fast` 的 P2/HQ/VBR/CQ30、原始滤镜链、像素格式和音频参数不变，分别增加纯预设、像素转换和色调映射对照。
- 纯预设 SDR CQ30 输出 18,151,798 字节、约 4.835 Mbps，相对精确 SDR 输入的 VMAF 为 99.579 mean / 99.568 harmonic / 93.684 min。该证据表明当前素材上的硬编预设本身没有产生用户描述的明显瑕疵放大或过度锐化。
- 用安装版 CLI 以相同 RTX HDR `100/95/44/1000`、CQ20 和完整 FFmpeg 参数生成无 `scale_cuda` 版本。该版本由系统内存 10-bit RGB 直接交 FFmpeg 软件转换为 P010，输出仍为 HEVC Main10、BT.2020/PQ、900 帧、34,737,652 字节。正常 CUDA 版为 34,733,354 字节；两者在相同 Hable 映射下 VMAF 为 99.582 mean / 99.571 harmonic / 95.220 min，说明 CUDA 转换不是明显画质下降来源，也不需要在预设中删除该滤镜。
- 现有 CQ30 与 CQ20 HDR 在相同 Hable 映射下 VMAF 为 99.377 mean / 99.358 harmonic / 91.317 min。CQ20 与 CQ16 对 SDR 的相似度分别为 57.600 和 57.635 mean，提升仅 0.035，说明把当前 CQ30 大幅降到 CQ20/CQ16 不能解决主要观感差异，反而显著增加体积。
- 生成 `diagnostics/HDR_CQ30_SDRPreview.mp4`，把当前 CQ30 HDR 用与测量一致的 Hable 链转回 SDR/BT.709 H.264，35,319,467 字节，SHA256 `16761F0E8DD48151A7DEB8E5CAD3B03430F776BEB5875586A4B8500A7CD00DCA`。若它比 PQ HDR 明显柔和，手机 HDR 显示处理或 PQ 呈现链路的影响很强；若仍同样锐利，则主要来自 TrueHDR 映射本身。
- 在不改预设的前提下增加两档大跨度合法参数，均保持完整 CUDA 路径、900 帧和 P010/BT.2020/PQ。Soft 为对比度 70、饱和度 80、中灰度 50、最大亮度 800 nit，12,414,633 字节，SHA256 `E9AAEC43E013346851C6DE07F025F905B1577A950E6938736DEB90DB3C2796AB`；Strong 为 130、115、40、1200 nit，13,477,303 字节，SHA256 `2316DA8D143AA586D17A976E83B61680D3297478336969E23AF0EE3E0886F683`。这两组用于判断四个 HDR 数值是否能明显改变观感。
- 手机目录 `Movies/CS-HDR-Diagnostics` 已含 8 个视频和 1 份中文说明，包括原片、纯预设、HDR 转 SDR 预览、CUDA/无滤镜 CQ20、当前 CQ30、Soft、Strong 和 `DIAGNOSTIC_GUIDE.txt`。逐文件远端 SHA-256 全部一致；8 个视频已通过 ffprobe 逐帧核验为 900 帧，媒体扫描已触发。未启动或操作播放器，未使用 Computer Use。
- 收尾重跑 `python -m unittest cli.tests.test_rtx_hdr_controls -v` 9/9 通过；`dotnet build VideoEnhancer.slnx -c Release --no-restore` 为 0 警告 0 错误；`git -c core.whitespace=cr-at-eol diff --check` 通过。
- 当前判断有明确边界：已排除预设和 CUDA 转换造成主要差异，量化显示码率提升不能解决当前观感，但 TrueHDR 与手机端 HDR 处理各自贡献多少仍要等手机对照结果。当前未修改或删除用户预设参数，也未改推荐值；活动配置仍为 `100/95/44/1000`，HDR 总开关关闭。Git `main` 与 origin 同步，6 个既有源码/测试/记录修改未提交，本轮无新增源码修改。

### 2026-12-12 14:26 无字幕古堡片段与柔和暖色 HDR 重调

- 用户反馈 HDR 相比 SDR 不柔和、不温暖，灰部更脏，白部更亮甚至过曝。分析现有推荐 `100/95/44/1000` 与 NVIDIA TrueHDR 默认 `100/100/50/650`：旧值饱和度更低、中灰更暗且峰值高 54%，与用户感受一致。新筛选目标改为降低局部对比、恢复饱和度、维持原片中灰并压低峰值。
- 检查 CS 原片只有视频和音频两流，白色对白字幕已烧进画面。用 `delogo` 遮罩字幕并保持 `100/95/44/1000` 生成 HDR，再排除底部 240 行，与正常 HDR 的同映射 VMAF 为 94.275 mean / 94.164 harmonic。该数值显示可能存在字幕造成的画面级差异，但遮罩源经过 x265 二次编码，不能作为全局自适应影响的定论。用户随后提供无字幕素材，后续手机评估全部改用该源。
- 新素材 `C:\Users\maxzr\Downloads\古堡特有的usp集锦.hvc1.1.6.L123.90.1080P_60帧.mp4` 为 19.300 秒、1440×1080/60 fps、HEVC 8-bit BT.709、AAC 双声道，共 1158 帧。全片包含暗廊、雪地石墙、高光天空、人物战斗和红色击杀回放，不循环拼凑 30 秒。
- 保持 `NVENC-HEVC-Fast` 的 P2/HQ/VBR/CQ30、完整 CUDA 滤镜链和所有音频参数不变，生成并筛选 7 档 HDR。手机最终保留 6 档：旧推荐 `100/95/44/1000`、官方默认 `100/100/50/650`、SoftWarm `80/105/55/650`、WarmPlus `80/125/50/650`、LowPeakWarm `60/115/60/400`、首选候选 `80/125/44/650`。全部 1158 帧、HEVC Main10/P010/BT.2020/PQ，远端 SHA-256 与本地一致。
- 首选候选最终文件 9,080,475 字节，SHA256 `F41D589A37A0DEE04BFD89C1D33029933A1E6ECA4896B938EC7ACF23C9466BB7`。六帧统一 Hable 回看平均值为：原片亮度 81.452、饱和度 0.2316、红蓝差 5.775、梯度 3.985；旧推荐 79.424 / 0.2253 / 6.072 / 2.949；首选候选 80.275 / 0.2359 / 6.707 / 2.770。候选比旧推荐更接近原片亮度、饱和度更足且梯度更低，符合“更暖、更柔和”的方向。指标只用于筛选，不替代手机 HDR 观感。
- 手机目录 `Movies/Castle-HDR-Warm-Tests` 含原片、6 个 HDR 和 `HOW_TO_COMPARE.txt`，总 8 个文件。原片 SHA256 `873A06E5ED079FD55CABEF96DFE2C67DD627054368B217656D7678A48702FAD6`，说明 SHA256 `FB3D4B9A19D423383381BC6696C3BBDDEBD8E291B466587E8C27D22382D0130D`；媒体扫描已触发。未启动或操作播放器，未使用 Computer Use。
- 当前活动配置仍为旧 `100/95/44/1000`，总开关关闭，未擅自采用新候选。下一步等待用户比较原片、06 首选、02 默认和 01 旧推荐后决定。Git `main` 与 origin 同步，6 个既有源码/测试/记录修改未提交；本轮只新增 tmp 测试资产和记录。

### 2026-12-12 14:31 最终参数取舍采用 NVIDIA 中性默认

- 用户反馈无字幕古堡片段上各档已经与原片接近，候选之间仍难凭肉眼稳定区分。结合此前 CS 硬字幕场景的异常观感，可以确认字幕像素是重要干扰来源，但无法从现有证据量化它对自适应映射的全局贡献。
- 在候选无法形成稳定主观优势时，采用最少偏离厂商默认值的 `100/100/50/650`。它保留 TrueHDR 中性对比度、饱和度和中灰度，仅压低旧设置过高的 1000 nit 峰值，对普通动画、实拍、游戏和 HDR 显示器的跨素材风险最低。
- `80/125/44/650` 作为偏好暖色时的可选预设保留，不写默认。`80/105/55/650`、`60/115/60/400` 等提高中灰度的版本会把平均亮度进一步推到原片之上，不再推荐为默认。
- 已将本机 `C:\Program portable\3FUI\3FUI\Plugin\videoenhancer\videoenhancer.plugin.json` 的活动参数写入 `100/100/50/650`，总开关保持关闭。修改前配置 SHA256 `06A9AA90441B20FEE9A44EECB36204A4908F51A7E141BCDAFCBD8EFA5F8F072D`，修改后 `E742CA088FC1D002280E6BED5034AB434B9CB21DB7EEF45C10E31F4845EAFE07`。原配置备份为 `local-config-backup/videoenhancer.plugin-before-neutral-default-20261212.json`，JSON 回读四项值和总开关均正确。Git 工作树状态不变。

### 2026-12-12 14:53 构建并安装 VideoEnhancer 1.4.1 候选

- 用户要求把 `100/100/50/650` 设为默认并准备下一补丁发布。两个项目版本从 1.4.0 升到 1.4.1；`PluginConfig.vb` 默认中灰度改为 50、最大亮度改为 650，HDR 单测契约同步更新。`release-notes.txt` 改为本次四条变更并指向 1.4.1 安装器。
- 按每次发行刷新依赖门禁复查，FFF_Project GitHub Latest 仍为 2026.12.9，LakeUI NuGet 最新仍为 5.508.0，因此依赖无需变化；构建实际解析 FFF API 20 和 LakeUI 5.508.0.0。
- `dotnet build VideoEnhancer.slnx -c Release --no-restore` 为 0 警告 0 错误；`test_rtx_hdr_controls` 9/9；八组 UI 探针 `--appearance`、`--scroll`、`--dpi`、`--image`、`--converter`、`--tooltips`、`--shell` 和默认模式全部通过。
- `build-modelscope-release.ps1 -Version 1.4.1 -DeferBackendPublish` 完成本地正式候选构建。后端以同一 2026.12.11.1 目录做完整审计，结果 0 加、0 替换、0 删。第三方包 171 项/API20、安装器、自更新回滚、发布门禁 5、归档 40、后端更新器 10、通道历史 5、Burn 8 项均通过。
- 下载集成首次在“真实 aria2 断点续传发送正确 Range”出现一次瞬时失败，之前真实下载哈希已通过；未改产品代码，同一夹具完整重跑 `DOWNLOAD_INTEGRATION_PASS|8`，与 1.4.0 发布时的瞬时现象一致。
- 安装后正式 RTX 回归 14/14 通过，覆盖 BT.709→PQ、PQ/HLG 保真、HQ/UHQ、MKV/MP4 DTS、libx264/libx265/libsvtav1、音轨/字幕映射、H.264 10-bit 门禁及低分辨率软解上传。
- 候选资产：运行 EXE 12,848,522 字节/`9AF4A0571CA2A6DA2BF516899C70D78B8470EEB80F8B7E8F03530886F56BDEFC`；安装器 20,605,312/`9E2B0218E847BAFCAAEF2421B5D7C633E1BDBC0648601C54BE41CC6BBDC331DA`；手动 ZIP 22,842,529/`09F544B409C3B6444A79CA00FE950BF69A5AF2B98925016F70CE2FB7AF11A265`；源码 ZIP 66,391,530/`F5C3F0ABE7D141C9E46419165E4546FC320535507F7CE01F06A256EEB82D216E`；stable.json 872/`0EB6751EFD0BAE7DC98A6A82F933AB7FCE8857A197E95AE23ED1DB4BFB26E709`。
- 本机通过内部便携载荷安装到 `C:\Program portable\3FUI\3FUI`。安装前插件 DLL `D51D8F3F…E9F0`、CLI `40B057A6…50F5` 和配置 `E742CA08…FE07` 备份到 `tmp/local-1.4.1-install-20261212/backup`。安装后 DLL `D3FD8D40…3B4C`、CLI `9AF4A057…DEFC`，`--version` 返回 1.4.1；配置哈希未变，159 个模型文件和后端 2026.12.11.1 保留。3FUI 进程 30196 启动后 `Responding=True`。
- 当前阻断仅为用户真机核验。核验通过后再刷新最终候选、提交源码和记录、推送 `main`、创建注释标签 `v1.4.1`，最后按双源流程发布。Git 工作树非干净，未提交或上传。

### 2026-12-12 15:08 4K RTX HDR 任务资源利用率诊断

- 运行中任务为 `缎带英雄` 4K HEVC Main10 源直接 RTX HDR 输出 4K HEVC NVENC，预设为 P2/HQ/VBR/CQ24，未启用传统超分或补帧。任务进程 `27336 ffmpeg`、`31220 vsr_backend`、`35208 videoenhancer` 正常响应。
- 进程采样：ffmpeg 约 1.27 核、vsr_backend 约 0.91 核、videoenhancer 约 0.15 核、3FUI 约 0.11 核，总 CPU 远未占满。物理磁盘 `PercentDiskTime=0`、磁盘队列 0，磁盘不是瓶颈。
- GPU 12 秒采样：SM 38–68%，显存控制器持续 100%，NVENC 0–31%，硬解 4–13%，功耗约 19 W，温度约 60°C。P-State 持续 P5，核心约 690–720/2100 MHz，显存约 810/7001 MHz；所有 SW/HW throttle 标志均未激活。当前电源方案“平衡”，电池状态为交流供电。
- Windows GPU Engine 计数：ffmpeg 3D 约 25%、videoencode 约 22%；RTX 后端 3D 约 20%、videodecode 约 7%。NVENC 会话平均 7–8 fps、延迟约 13 ms。编码器本身没有占满，帧供应和格式/内存搬运才是限制。
- 当前 RTX 架构把 TrueHDR 的 `R10G10B10A2` RGB 帧从 GPU 下载到系统内存，经 4 MiB 命名管道分段由 `videoenhancer` 转发给 ffmpeg，再由 `hwupload_cuda,scale_cuda=format=p010le` 上传回 GPU 并转换。3840×2160 的 `x2bgr10le` 每帧约 31.6 MiB，当前吞吐下形成显著 CPU、PCIe 和显存往返，且各阶段串行等待导致 CPU、SM、NVENC 都显示“不忙”。
- 可行优化按风险从低到高：① NVIDIA 电源管理设为最高性能并在核验 P0/显存高频后再测；② 将 4 MiB 管道缓冲提升到整帧级并加入帧级双缓冲；③ 在 RTX 后端用已验证正确的 compute shader/CUDA 完成 RGB10→P010，使系统内存管道每帧降至约 23.7 MiB；④ D3D11 共享纹理直接交给 FFmpeg，彻底取消 GPU→CPU→GPU 往返。第③层不能复用已知会损坏色度的 D3D11 VideoProcessor 路径，必须做色度与全 CUDA 预设回归。降低中间处理分辨率可立即减少 4K 流量，但会改变最终画质策略。
- 本轮只诊断，没有修改运行中任务或源码。1.4.1 候选仍等待真机核验，Git 工作树非干净。

### 2026-12-12 16:04 增加条件式 NVENC 快速模式并完成本机验证构建

- 用户要求在 RTX HDR 面板提供快速模式开关，默认关闭，启用后条件不满足仍回退现有路径；随后指定开关放在“需要 RTX 20 系及以上显卡”文字右侧。已用 `LakeUI.BooleanSwitch` 放入标准模式标题行，右侧保留 RTX HDR 状态；条件说明挂在带圈感叹号悬停提示上，未在四个画面参数下方新增行。
- 新增 `PluginConfig.RtxHdrFastMode = False`，从配置经 `QueueJobOptions`、`QueueCommandBuilder`、`QueueHook` 传到 CLI `-rtx-hdr-fast-mode`。开关仅在插件总开关和 RTX Video HDR 同时开启时可操作，配置保存失败会回滚 UI。
- 快速模式继续严格使用预设参数。直出判定只接受 `hevc_nvenc` / `av1_nvenc`、10-bit P010、HEVC Main10，以及只含 `hwupload_cuda`、`scale_cuda=format=p010le` 的视频滤镜；其他编码器、额外视频滤镜、`filter_complex` 或复杂映射走通用帧管道并明确记录自动回退。
- 实机烟测发现并修复直出判定顺序错误：原逻辑在识别 `-filter:v` 前就把所有命名为 filter 的选项拒绝，导致合格 NVENC 预设错误回退。修正后同一 `NVENC-HEVC-Fast` 风格设置在关闭时走通用路径、开启时走显存直出；x265、SVT-AV1 在开启时均自动回退并正确输出 BT.2020/PQ、10-bit 8/8 帧。
- `dotnet build VideoEnhancer.slnx -c Release --no-restore` 0 警告 0 错误；`test_rtx_hdr_controls` 10/10、ModelMetadata 参数解析、`--appearance`、`--dpi` 全部通过。`rtx_nvenc_regression.py` 当前脚本新增“默认通用、快速直出、x265 快速回退”覆盖并完整通过旧有 HDR、P7、容器、音频映射、CPU 编码和低分辨率用例。
- 4K 端到端基准复用 `tmp/nvenc-direct-20261212/ribbon-4k-6s.mkv` 和 CQ24/P2/HQ：通用路径 41.13 秒、8.24 fps、7,148,236 字节；快速模式 20.68 秒、16.39 fps、11,170,679 字节。两者均 339/339 帧、HEVC Main10、BT.2020/PQ。快速输出码率更高，不是通过降码率换速度。
- `dotnet publish VideoEnhancer.slnx -c Release --no-restore -p:ArtifactsDirectory=tmp/local-1.4.1-fastmode-20261212/artifacts` 成功。当前开发 EXE 12,851,101 字节/`B4C6D743FF921F00742A18A927B75A5FA21C7A204DE8A2A55CFC8C231739A283`，插件 DLL 391,680 字节/`BF4C8C92484CAF460563511CF56F7D441DB8FA1568F644BF9BAF6094FF8276EE`。安装前旧 DLL、CLI 和配置已备份，安装后 `--version` 返回 1.4.1，3FUI 进程 23824 响应正常。启动后的活动配置记录 `RtxHdrFastMode: true`，新字段写入后配置文件为 1,625 字节、SHA256 `5D77F32C61A0C71E461E19291FF4C7DDA45F62B2950D6798EAC7856236F6916B`。
- 当前工作树非干净。尚未提交、打标签或上传。旧 `release/dist` 中 1.4.1 五项资产哈希已因源码变化失效，用户真机核验 UI 和实际 4K 任务后必须重新运行正式发布构建、重新冻结资产并重跑完整发布门禁。

### 2026-12-12 16:40 整片真机核验和快速模式推广范围审计

- 用户在 3FUI 内用安装版完成整片任务，命令同时包含 `-rtx-hdr` 与 `-rtx-hdr-fast-mode`，预设为 HEVC NVENC P2/HQ/VBR/CQ24。视频后端与 CLI 在约 29 分 35 秒后正常退出，最终文件已原子落盘，没有 RTX 直出临时文件残留。
- ffprobe 对照源片与输出：字节数 8,370,929,215 → 7,157,038,756，时长 6667.87 → 6667.66 秒，视频包均为 159,864。有序 PTS 差值都只有 41/42 ms 两档，出现次数完全相同；输出 DTS 单调、无负值。尾部从 `6665s` seek 解码一帧退出码 0。音轨持续到约 `6667.634s` 并有正常 ending packet。视频为 Main10、3840×2160、BT.2020/PQ。输出只含视频和一路日语音轨，无字幕流，与任务实际生成的 `-map 0:v:0? -map 0:a:0?` 一致；音频按预设转为 stereo Opus。
- GPU 峰值证据：sidecar VideoEncode 98–99%、3D 89–92%、VideoDecode 20–22%，P0，整卡 72–81 W，约 86°C；`SW Thermal Slowdown` 激活，硬件热降频未激活。任务结束后恢复到 1425 MHz、约 30 W。实际平均约 90.1 fps，相对旧路径约 11 倍、相对实时约 3.76 倍。
- 参数矩阵新增验证：P7/UHQ/CQ28/P010 直出 8/8 帧；P7/UHQ + fullres multipass + spatial/temporal AQ + aq-strength + rc-lookahead + GOP 直出 8/8 帧；二者都是 Main10/PQ。`-rc cbr -b:v:0 -maxrate:v:0 -bufsize:v:0` 因解析器把 `b:v:0` 拆错而回退，但没有失败，说明回退保护有效。
- 推广审计确认上游源码硬白名单和本机 5 个 NVENC 预设现状。后续实现顺序为：统一 FFmpeg 流类型/索引解析并扩测现有 14 参数；在 RTX 后端源码中显式区分 AVCodecContext 字段与 NVENC `priv_data` 选项，增加版本能力握手，再扩 B 帧、QP 范围、lookahead、tile 等；把直出函数中的 HDR 参数从写死 `true` 改为实际任务值，以覆盖 VSR-only/SDR NVENC。
- 本轮只研究和真机验证，没有改动已安装文件，也没有提交、打标签或上传。Git 工作树仍非干净。

### 2026-12-12 17:44 快速模式改为忠实预设并在 NVENC 拒绝时明确报错

- 用户确认策略：快速模式严格忠实预设，不修改或删除任何参数。NVENC 无法接受预设时直接失败并提示用户关闭快速模式，由 3FUI FFmpeg 按原预设执行，不做自动回退、不静默改写。
- 根因实测：同一 FFmpeg `git-2026-10-11-edadf711a9` 下，`hevc_nvenc -preset p7 -tune uhq` 不写 `-bf` 时通过并自动产生 4 个 B 帧；`-bf 4` 和 `-bf 5` 通过；`-bf 1/2/3/6/7/8` 全部在首帧报 `Invalid argument`。叠加 `rc=vbr/cbr/constqp`、`multipass fullres`、`b_ref_mode disabled`、`b_adapt 0`、`zerolatency`、`rc-lookahead` 均无法改变结果。`-bf 3 -tf_level 0` 可通过，`-bf 3 -tf_level 4` 失败，确认是 UHQ 时域滤波要求 `frameIntervalP >= 5`。
- FFmpeg 上游 `libavcodec/nvenc.c` 在 HEVC、AV1、H.264 的时域滤波配置处只打印 `Temporal filtering needs at least 4 B-Frames (-bf 4).` 警告后继续，不会自动禁用 B 帧。H.264 Baseline 才有显式禁用 B 帧的分支。因此不能依赖 FFmpeg 自动筛选或纠正组合参数。
- `cli/FfmpegOptionSpec.cs` 改为保留选项名原始大小写，`-init_qpP`、`-init_qpB`、`-init_qpI` 等区分大小写的 NVENC AVOption 可以原样转发；仅控制流比较使用小写。`cli/Program.cs` 的编码参数字典改为使用原始选项名，能力匹配仍大小写不敏感。
- `RunRtxDirectNvenc` 在非取消失败时改走 `FailDirectNvencPreset`，输出“快速模式严格按预设执行，不会修改或删除任何编码参数。若该预设不被 NVENC 接受，请关闭‘NVENC 快速模式’后重试，让 3FUI FFmpeg 按原预设编码。”，并确保部分直出文件被清理。
- `cli/tests/rtx_nvenc_regression.py` 调整：高级直出用例改为合法的 `p7/hq + bf3 + qmin/qmax + b_ref_mode + b_adapt + multipass + AQ + lookahead + GOP`；新增实际 `预设-20260823-004450` 的 `p7/uhq/rc=2/cq28/p010le` 直出；新增 `p7/uhq + bf3` 必须失败、必须出现关闭快速模式提示、不得留下目标文件的断言。原 x265 回退、HQ/UHQ 容器、DTS、选流和低分辨率用例保留。
- `cli/tests/ModelMetadata/Program.cs` 增加 `-init_qpP` 与 `-init_qpP:v:0` 大小写保留断言；`cli/tests/test_rtx_hdr_controls.py` 增加忠实预设失败文案断言。
- 验证：`dotnet build VideoEnhancer.slnx -c Release --no-restore` 0 警告 0 错误；`dotnet run --project cli\tests\ModelMetadata\ModelMetadata.csproj -c Release --no-build` 通过；`python -m unittest cli.tests.test_rtx_hdr_controls -v` 10/10；`ctest --test-dir build/backend-hw -C Release --output-on-failure` 93/93；`python cli\tests\rtx_nvenc_regression.py --core tmp\rtx-fastmode-generalization-20261212\core` 14 组 PASS，包含新增直出与拒绝覆盖。
- 本机安装：CLI 备份 `B4C6D743…A283` 后替换为 12,685,815 字节/`775F9C09FF1704E36A8A461AC7AC7B0BE359245893A885FA372B7F49C56FA07D`；后端备份 `690B0801…6983` 后替换为 966,144 字节/`AD39942E192E17140DCB3B24DF0C70FA0EF0DD4486E1AA06BCB88FD3D5B0F2F1`。备份位于 `tmp/rtx-fastmode-generalization-20261212/install-backup`。安装路径烟测：`uhq` 默认、`uhq + bf4` 全参数、`-b:v:0` CBR、HEVC Fast 均直出通过，`uhq + bf3` 返回明确关闭快速模式提示且不生成目标文件。
- 当前 Git 工作树非干净，未提交、未打标签、未上传。按用户要求等待本机进一步真机确认，不进行发布构建。

### 2026-12-12 17:56 清理 orphan nvngx_update 进程

- 用户反馈有 `ngx updater` 占用约 23 GiB 内存。实测 `nvngx_update.exe` 累计 1,073 个，工作集 35.4 GiB，私有内存 24.92 GiB，系统可用内存只剩 8.89 GiB。
- 命令行显示这些进程由 NVIDIA 驱动目录的 `nvngx_update.exe` 以 `-api update -feature dlss/dlssd/truehdr/vsr -cmsid 0..3 -bootstrap -gpuarch 352` 启动。每个 `vsr_backend.exe` 实例会产生 16 个。父进程大多是已经退出的 `conhost.exe` 或后端进程，说明是短生命周期测试留下的孤儿。
- 时间分布与本地烟测完全一致：17:16 35 个、17:17 144 个、17:34 64 个、17:35 128 个、17:36 128 个、17:37 100 个、17:38 124 个、17:39 112 个、17:40 40 个、17:41 8 个、17:42 64 个、17:43 96 个、17:46 23 个、17:47 9 个。确认是多次启动 `vsr_backend` 触发 NGX bootstrap 后更新进程未退出。
- 编写 `tmp/nvenc-bisect-20261212/cleanup_ngx.ps1`，按进程树判断活动任务链，只清理孤儿。`-Apply` 运行结果：保留 32 个活动进程，停止 1,041 个孤儿，剩余 27 个，系统可用内存回到 34.03 GiB。
- 当前用户任务仍然正常：`videoenhancer.exe` 31752、`vsr_backend.exe` 61068、`ffmpeg.exe` 52560 均在运行，`Responding=True`。后续测试不再短时间反复拉起后端，必须复用实例并检查 NGX 更新子进程。

### 2026-12-12 18:28 正常任务退出后的 NGX 进程复核

- 17:46:51 启动的整片任务已于 17:56:39 正常完成，输出 `C:\Users\maxzr\Videos\缎带英雄.THE RIBBON HERO リボンヒーロー.(2026).1080P.WEB-DL.H.264.EAC3.hevc_nvenc.p2.cq30.mkv`，1,276,472,528 字节，HEVC Main10、1920×1080、24000/1001 fps、6667.661 秒。
- 18:28 复核时 `videoenhancer.exe`、`vsr_backend.exe`、`ffmpeg.exe` 和 `nvngx_update.exe` 均已退出，`nvngx_update.exe` 计数为 0，系统可用内存 32.78 GiB。说明正常单任务结束后，本次后端实例拉起的 16 个 NGX 更新子进程会在后端退出后消失，不会永久残留。
- 结论：正式环境单任务会短暂出现约 16 个 `nvngx_update.exe`，属于 NGX bootstrap 的正常伴随进程。风险集中在短时间内大量启动短任务、失败任务或强制取消，父后端提前退出时子更新进程可能变成孤儿并累积。后续需要评估在后端进程退出时用 Windows Job Object 的 kill-on-close 统一回收，并在任务开始或结束时清理无父进程的 NGX orphan。

### 2026-12-12 18:40 后端增加 Job Object 子进程统一回收

- 新增 `backend/src/platform/process_guard.h` 与 `process_guard.cpp`，提供 `install_child_process_cleanup()` 和 `terminate_child_processes()`。Windows 下创建 `JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE` 作业对象，把当前后端进程加入，并有意不关闭作业句柄，让系统在进程退出、崩溃或被强杀时统一终止全部后代进程。
- `terminate_child_processes()` 通过 Toolhelp 快照建立父进程表，从当前 PID 递归收集后代并按深度逆序 `TerminateProcess`，作为正常退出时的兜底。`install_child_process_cleanup()` 通过 `std::atexit` 注册该兜底。
- `backend/src/app/main.cpp` 在 `initialize_logging` 之后、任何 RTX/NGX 组件创建之前安装清理器。`backend/CMakeLists.txt` 将新源文件加入 `vsr_backend_core`。
- 构建：需要先修正 CMake 缓存中失效的 `GIT_EXECUTABLE`（旧值 `C:/Program Files/Git/mingw64/bin/git.exe` 不存在），改用 `C:/Program Files/Git/cmd/git.exe` 重新配置，随后 `cmake --build build/backend-hw --config Release` 成功。`ctest --test-dir build/backend-hw -C Release --output-on-failure` 93/93 通过。
- 实机验证 1（强制终止）：用新后端跑 900 帧 640×360 RTX HDR 任务，观察到 `vsr_backend` 和 8 个 `nvngx_update.exe` 后执行 `taskkill /F` 杀掉后端，5 秒后 `nvngx_update` 计数从 8 变为 0。没有 Job Object 时同类进程会存活几十分钟。
- 实机验证 2（正常结束）：同一新后端跑 6 帧直出任务，开始前 `nvngx_update=0`，任务成功后 3 秒仍为 0。
- 安装：本机后端替换为 971,264 字节/`17574F13E185687C92A70A24C1D34CAC21B3E0905301303AA898C10DC21312B4`，上一版 `AD39942E…2F1` 备份在 `tmp/rtx-fastmode-generalization-20261212/install-backup/vsr_backend.before-job-cleanup.exe`。安装路径 6 帧任务也验证前后 `nvngx_update=0`。
- 当前无 `nvngx_update`、`vsr_backend`、`videoenhancer` 残留，系统可用内存 32.49 GiB。Git 工作树非干净，未提交、未打标签、未上传。

### 2026-12-13 00:48 同步 SVT 预设到 maxzrb/3fui-presets 并回灌本地

- 承接用户“把 SVT 这几个预设上传并替换到预设仓库、旧的那几个删除，然后把 GitHub 预设同步到本地”的要求。预设仓库为私有 `maxzrb/3fui-presets`（FFmpegFreeUI v6 用户预设合集），克隆到 `tmp/3fui-presets-20261213`。
- 背景：用户确认改用 3FUI 目录下的 SCD 定制版 ffmpeg（`ff-full-20261124-scd+444p10+12\ffmpeg-full-shared-svt420fix-20261115`，SVT-AV1 v4.3.0），`scd-min-keyint` 仅该构建支持；通用 `C:\Program portable\ffmpeg` 的 SVT-AV1 v4.2.0 会报 `Error parsing option scd-min-keyint`（本机双向实测确认）。
- 仓库变更（提交 `10eedd8`，已推送 `origin/main`）：新增 `SVT-AV1平衡点关时域滤波.json`（CRF42）、`SVT-AV1平衡点关时域滤波-SCD特调.json`、`SVT-AV1高画质CRF20.json`（tune=1）、`SVT-AV1高画质CRF20-SCD特调.json`；删除旧的 `SVT-AV1 平衡点 关时域滤波 CRF38.json`、`SVT-AV1 高画质 CRF20.json`；保留 MMD VMAF94×2、自动关键帧、SVT-AV1-HDR 共 4 个 SVT 预设。同步更新 `README.md`/`SOURCES.md`（预设 23→25、SVT 参数与 CRF、SCD 构建要求）。
- 校验：25 个预设 JSON 全部可解析；SVT 由 6 个调整为 8 个（4 保留 + 4 新增）。
- 回灌本地：先备份 `Preset_v6\User` 到 `tmp/preset-sync-backup-20261213/User-before-sync`（15 个文件），再把仓库 25 个预设复制到 `C:\Program portable\3FUI\3FUI\Preset_v6\User`。本地 JSON 14→30：16 新增、9 覆盖（其中 3 个 x265 仅字节格式不同、语义一致）、5 个本地独有保留（`AV1 单文件高画质`、`AV1-NVENC--`、`缎带英雄-V2-中间文件-HEVC-444P10-CQ1`、`预设-20260823-004450`、`预设-20261123-120128`）。25 个仓库预设在本地全部存在且可解析。
- 3FUI（FFmpegFreeUI，PID 60204）仍在运行，尚未重启；需重启或重新加载预设列表后新预设才可见。本轮未使用 Computer Use。
- Git：`maxzrb/3fui-presets` 已干净并同步 `main@10eedd8`；本 VideoEnhancer 工作树仍非干净（仅本次新增 STATUS/工作进度记录及既有未提交改动），未提交。

### 2026-12-13 01:25 去掉编码像素格式白名单，修复 NVENC 4:4:4 10bit 误杀

- 现象：`缎带英雄.fix.mkv`（HEVC Rext / 4:4:4 / 10bit / yuv444p10le）走「缎带英雄-V2-中间文件-HEVC-444P10-CQ1」预设（hevc_nvenc p7/uhq、`-profile rext`、CQ1、`-pix_fmt yuv444p10le`）时，后端 `PixelFormat.high_depth_encoder_args` 报 `编码器 hevc_nvenc 不支持 yuv444p10le`。根因：该函数用“编码器支持列表”白名单做字面匹配，而 NVENC 只登记 msb 变体 yuv444p10msble；裸 FFmpeg（含 SCD 版）用 `hevc_nvenc -profile rext -pix_fmt yuv444p10le` 实际能输出合法的 HEVC Rext / yuv444p10le，本机已实测确认。
- 决策（用户拍板）：白名单难维护且会误伤可等价转换的标准格式，整体移除；等价格式交 FFmpeg 自动转换、不支持的由 FFmpeg 自行降级——即 FFmpeg 的既有行为。另实测：请求 libsvtav1 `yuv444p12le` 时 FFmpeg 会 `Incompatible pixel format … auto-selecting …` 静默降为 4:2:0 10bit，这原本是白名单想防的场景，但代价是误杀，故接受交给 FFmpeg。
- 改动 `cli/third-party/RVE/high-bit-depth/src/utils/PixelFormat.py`：删除 `_encoder_formats`、白名单拒绝与 P010 兜底；保留 8bit→10bit 名称提升、`scale_cuda=format=`→软件 `format=` 改写，以及 ≥10bit 下限校验（与像素格式挂钩的唯一报错）。
- 测试 `cli/tests/test_high_bit_depth_regressions.py`：改写 `test_rgb48_nvenc_preserves_scale_and_later_filters`（未指定 pixfmt 时保留 yuv420p10le 交 FFmpeg 协商），新增 `test_encoder_pixel_format_is_not_whitelisted`（hevc_nvenc + yuv444p10le 原样透传、不报错）。
- 验证：`VIDEOENHANCER_TEST_RVE_BACKEND=<安装后端> VIDEOENHANCER_TEST_FFMPEG=<通用 ffmpeg> python -m unittest cli.tests.test_high_bit_depth_regressions -v` 22/22 通过；独立脚本确认本次失败的确切参数原样通过，yuv444p→yuv444p10le 提升、scale_cuda 改写、默认 10bit 4:2:0 均正常。
- 本机热修：把上面的 `PixelFormat.py` 同步到安装后端 `...\Plugin\videoenhancer\python\backend\src\utils\PixelFormat.py`，测试同样复制到后端 `test_high_bit_depth_regressions.py`（两者哈希一致）。热修仅改本机安装后端运行文件，正式发布仍需按打包流程重建后端包。
- Git：本 VideoEnhancer 工作树仍非干净（既有未提交改动 + 本次 PixelFormat/测试/记录修改），未提交。

### 2026-12-13 12:04 发布后端增量 2026.12.11.1→2026.12.13.1（去像素格式白名单）

- 承接上一条 PixelFormat 白名单修复，按“完整包→增量包→channel”流程把独立后端增量正式发布到 ModelScope `AerithDream/VideoEnhancer-Models`。
- 基线/目标：BaseRoot `tmp/backend-y-20261211/candidate/python`（干净 2026.12.11.1，旧 `PixelFormat.py` 与 git HEAD 一致）；TargetRoot `tmp/backend-y-20261213/target/python`（仅把 `backend/src/utils/PixelFormat.py` 换成修复版）。审计 counts add0/replace1/delete0，唯一变化 `backend/src/utils/PixelFormat.py`。
- 版本：2026.12.11.1 → 2026.12.13.1。
- 产物（本机 `tmp/backend-y-20261213`）：
  - 完整包 `python_20261213_1.7z` 2,792,564,585B / sha256 `26ba0a5b486f3c209ca44621ca60c521a0fc79aecc0226fc552e671f05806309` → `Backend/python_20261213_1.7z`
  - 增量包 `2026.12.11.1_to_2026.12.13.1.7z` 2,541B / sha256 `d7afe618ff123d95916193d2799c41efacc34fc45e023702d9aefc9f6b22be2d` → `Backend/patches/…`
  - `channel.json` 2,950B（latestVersion 2026.12.13.1，保留最近 5 段补丁链 + 对应 legacyBaselines）→ `Backend/channel.json`
- 上传顺序 full→patch→channel，均 `modelscope upload … --repo_type dataset --no-cache` 成功（FULL/PATCH/CHANNEL_EXIT=0）；完整包经本地代理约 1MB/s 上传。
- 远端回读：channel latestVersion=2026.12.13.1；full HEAD 200 且 Content-Length=2,792,564,585；下载增量 sha256 与 manifest 一致；解包增量 `backend-patch.json` 为 base2026.12.11.1→target2026.12.13.1、1 个 replace `backend/src/utils/PixelFormat.py`，payload 文件 sha256 `35325294c6cf9e37283580e902b6f48fa73eb3816dd2961ca25f066899f9c95e` 与修复后源码一致。
- 未执行 `release/test-backend-updater.ps1`；本轮以“完整包逐文件校验 + 增量解包哈希 + 远端回读”为准（单文件替换，风险低）。插件 DLL/CLI 未改、未重打包。
- Git：VideoEnhancer 工作树仍非干净（既有未提交 + 本轮 PixelFormat/测试/记录），未提交。

### 2026-12-13 13:59 后端增量补丁保留窗口扩展到 10 段

- 用户指出频繁发布后端修复时 5 段增量链不够用，要求扩到 10 段。核对 `release/prepare-backend-update.ps1`：默认 `PatchRetentionCount=5`，沿上一版 channel 只保留最近 5 个基础版本到新版本的补丁链及对应哨兵；这正是需要调整的发布链生成入口。
- 将默认值改为 `10`，并同步 `release/发布流程.md` 的发布要求。历史归档和已发布 1.4.0 的 5 段记录保持原样，不追溯改写已发生版本。
- 将 `release/test-backend-channel-history.ps1` 从 5 段测试扩为 10 段测试：构造 v0→v12 的 12 段旧链，新增 v12→v13 后应保留 v3 到 v13 共 10 段；v3 标记应选择 10 段增量，v2 标记应回退完整包。
- 实跑 `pwsh -NoProfile -File release/test-backend-channel-history.ps1 -ArchiveTool .\Artifacts\videoenhancer.exe`，输出 `BACKEND_CHANNEL_HISTORY_TESTS_PASS|10`；另跑 `release/test-backend-updater.ps1`，输出 `BACKEND_UPDATER_TESTS_PASS|10`。两个脚本通过 PowerShell AST 语法解析。
- 未提升产品版本、未重建发布资产、未上传 channel、未提交或推送。Git 当前 `main=origin/main=ce8792d1`，工作树含本轮 3 个源码/文档修改、2 份状态记录修改及既有未提交改动，非干净。

### 2026-12-13 14:23 线上后端增量链回填到 10 段

- 从 ModelScope git 历史和 `Backend/patches` 目录确认，远端实际保留了 11 个历史补丁；线上 channel 此前只引用最近 5 段。
- 回填候选使用 `2026.08.25.1` 到 `2026.12.13.1` 的连续 10 段，包含 10 个补丁和 10 个旧版哨兵基线。十个补丁文件全部下载并核对 SHA256：`d6798294…5259`、`f37aaee3…e456`、`12ccd23c…fdc`、`e264c6ea…c6ba`、`ca02985f…4462`、`48c10631…c7a3`、`26331bf2…fa79`、`d874f962…260d`、`cd73ca45…e644`、`d7afe618…be2d`，大小和远端 tree 一致。
- 上传后 `Backend/channel.json` 远端下载为 5,514 字节，SHA256 `6601ecfd69bf68d6c5bffbe72e3aa162f47103bc5a0e7ffe06245701bbfccf80`，与本地候选逐字节相等。远端 tree 的 channel 大小/哈希同值。
- 逐版本状态验证：`2026.08.25.1` 命中 10 段/4,445,768B，`2026.08.26.1` 命中 9 段/4,434,265B，`2026.09.12.1` 命中 8 段/4,423,426B，`2026.09.19.1` 命中 7 段/4,415,134B，`2026.09.30.1` 命中 6 段/4,401,316B，`2026.11.09.1` 命中 5 段/4,307,313B，`2026.11.09.2` 命中 4 段/4,279,957B，`2026.11.14.1` 命中 3 段/4,255,553B，`2026.12.04.1` 命中 2 段/4,213,899B，`2026.12.11.1` 命中 1 段/2,541B。安装版 `2026.12.11.1` 的 `--backend-status` 同样为 `update-available/patch/1`。
- 只上传并替换了 `Backend/channel.json`，完整包和历史补丁未改动。未提升产品或 CLI 版本，未提交 Git；`main=origin/main=ce8792d1`，工作树仍含既有未提交改动。

### 2026-12-17 23:03 Codex 续接 · 3FUI 6.6.11 适配

- 读取 AGENTS、INDEX、STATUS，git pull 已同步，main=origin/main=ce8792d1。开始时 29 个未提交路径，结束 39 个（含原有 cli/FfmpegOptionSpec.cs 未跟踪），未暂存。用户确认完整适配测试，不安装、不对外发布、不提升版本。
- 核对 Lake1059/FFmpegFreeUI 6.6.11 标签 5a9bdec3 与官方发布摘要。下载超时，改从本机同哈希 x64 单文件 AB5BA192…F4ED4 提取宿主 DLL 和 LakeUI 5.602 至 tmp/host6611。NuGet 5.601 无 UIScale，保留编译基线 5.508，运行时读取宿主倍率。
- Entry、HostRuntime、FfmpegToolResolver、QueueHook、UpscalePage 和插件 README 对接功能分配。使用 0x56454E48 数值枚举键登记 .queue/ffmpeg.exe（单文件 CLI 的同哈希副本），启动刷新，普通任务和质量评测不改全局路径。cli/PortablePaths.cs 识别队列入口，Program.cs 保留显式路径。LakeLayoutPanel、PluginPanel、ModelImportPage、SegmentedUpscalePage 区分界面倍率与 DPI。ModelMetadataUi 的 Program.HostRuntime.cs 和 Program.DpiLayout.cs 增加契约和倍率检查。
- tmp/host6611/check 内 dotnet build 插件 Release 0 警告 0 错误，dotnet publish 仅生成隔离测试单文件。插件 0C95F9E9…72BAA，CLI 及队列副本 13D797A1…6D03F。真实程序集 --host-runtime、--dpi、--scroll、--appearance、--preview-engine 通过，5.508 版无宿主回归 host-runtime、dpi、preview-engine 通过。首轮预览探针默认写系统临时目录，证据移回 tmp/host6611/preview-first，复测重定向 TEMP/TMP。git diff --check 通过。
- 临时 Real.cs 两进程探针见 tmp/host6611/write.log、restore.log。验证中文空格路径、主编码与插件隔离、宿主压缩快照、重启恢复（模拟设置未落盘）、执行 --version 成功、关闭自恢复清除缓存、150% 模型框 300×32 → 450×48 → 300×32。实际视频增强、完整宿主交互与硬件未测。后续关注数值枚举非公开扩展契约，旧版已入队任务未迁移，切换设备前建议分开提交。

### 2026-12-17 23:10 本机安装

已按用户最新指示安装 3FUI 6.6.11 适配版 VideoEnhancer 1.4.1。仅替换 DLL 和 EXE，保留配置、模型和后端。两项 SHA256 与测试产物一致，安装版 --version 返回 1.4.1。未启动宿主或执行视频增强，未发布。 本机 C:/Program portable/3FUI/3FUI/Plugin，Get-Process 未见宿主和编码进程，Copy-Item 备份并校验后原子替换，Get-FileHash 校验 EXE 13D797A1…D03F、DLL 0C95F9E9…2BAA，程序集 1.4.1.0。git pull 已同步，main 工作区含此前未提交改动，建议换设备前提交。下一步为完整宿主实测。 旧版备份位于项目 tmp/host6611/backup-20261217-231026。

### 2026-12-17 23:31 多页面缩放和预览修复

已修复并安装 3FUI 6.6.11 跨页重复缩放、动态分段行放大及预览误报 FFmpeg 缺失。保持 1.4.1。真实 LakeUI 5.602 控件树逐页检查通过，完整宿主文字渲染待目视确认。 本地备份 tmp/host6611/backup-ui-20261217-233038。

- Codex 续接 AGENTS、INDEX、STATUS，git pull 已同步 main=origin/main=ce8792d1，原工作区 39 路径，结束 40 个未提交路径。未发布。git diff --check 通过。
- 本机倍率索引 1 即 125%。144 DPI 下旧插件首屏/其他页左边距 38/56，下拉框高 90 超过行高 79。PluginPanel.vb 将未访问页暂挂隐藏容器，共用初始缩放树。LakeLayoutPanel.vb、Pages/PluginPanel.SegmentedUpscalePage.vb 修复懒加载行重复缩放和右锚点冲突。FfmpegToolResolver.vb 跳过 6.6.11 已移除的获取有效工作目录，PreviewEngine.vb 重进页面重查工具，不再吞掉解析异常。真实宿主程序集无分配时解析到本机 PATH 中的 ffmpeg.exe。
- cli/tests/ModelMetadataUi/Program.DpiLayout.cs 增加冷启动及 11 页往返，100/125/150/175/200%，每轮 51 个可见编辑控件与按钮，动态行 125% 高度 128 → 68。tmp/host6611 隔离 dotnet build 插件 0 警告 0 错误，dotnet publish CLI、真实框架 host-runtime/dpi/scroll/appearance/preview-engine、旧版 5.508 dpi 通过，见 new-*.log 及 audit.log。测试覆盖几何边界，未验证在线教程内容或实际视频预览画面。
- 备份后替换本机 DLL 和 EXE，Get-FileHash 一致，DLL D5CE1148…4863，CLI 13D797A1…D03F 与上次相同，--version 1.4.1。后续真机验收文字和切页，建议换设备前分批提交。

### 2026-12-18 00:06 1.4.1 发布前依赖升级与门禁

- 用户确认本机核验通过并要求发布 Release。Git pull 已同步 origin/main=ce8792d1；发行门禁复查 FFF_Project 最新 2026.12.9/API 20，NuGet LakeUI 最新 5.601.0，故把插件与三组测试探针的 LakeUI 锁定从 5.508.0 升级到 5.601.0，并同步 README、第三方声明、源码说明与发布流程。LakeUI 包 SHA256 `4b564313fc0996545c3017150c2b96c2b5d2d4fa795f434a7bad70d10a02f097`，DLL `dcaab3eb9edd57abda1aa50464caa24c4c0a5c995c6028335eb290ed67035ee2`；NuGet 5.601 不含 `GlobalOptions.UIScale`，插件继续通过运行时反射兼容 3FUI 6.6.11 携带的 LakeUI 5.602。FFF.Native 容器 20,332,605 字节 / `3b14c14804b89b65f7851a90a5e6077336855e98083db6f27792eb545df5f30c`，`runtime.json` 16 个 DLL 哈希由构建自动核对，配置结构 112 字节、快照 608 字节/版本 23。
- `release/release-notes.txt` 更新为 1.4.1 完整用户变更，包含 3FUI 6.6.11 FFmpeg 管理/全局缩放/队列自恢复、RTX HDR 快速模式与默认参数、高色深白名单修复及 LakeUI 5.601.0。运行 `dotnet restore VideoEnhancer.slnx`、`dotnet build ... -c Release`（0 警告 0 错误）和 `dotnet publish ... -c Release`。7 组 ModelMetadataUi 在 5.601.0 与真实宿主 5.602 下通过；PixelPreview 5.601.0 通过；安装器、更新器回滚、归档 40、发布门禁 5、第三方包 171/API20、Burn 8、后端更新器 10、通道历史 10、下载队列 11、组件状态 23 通过。`DownloadQueueUi` 原测试使用已废弃键 `Backend/probe.7z`，已改为产品实际键 `Backend/update` 后全部场景通过。Python 有序后端 9 项、HDR 控制 10 项通过，高色深 22 项因无对应硬件跳过。
- 本次发布阶段沿用已完成的 RTX 真机记录，未重新执行真实 TensorRT/GPU 验收；高色深 22 项在本次 Python 运行中跳过，不把跳过项写成硬件通过。后端审计使用本机已发布且线上最新 `2026.12.13.2` 的 `plugin/videoenhancer/python` 同时作为基线与目标，逐文件 0 变化；本机 CLI `--backend-status` 返回 `BACKEND_STATUS|current|2026.12.13.2|2026.12.13.2|none|0`。`release/build-modelscope-release.ps1` 无发布参数构建成功，生成 `release/dist/modelscope`、`release/dist/github` 和 `Artifacts/modelscope-upload-1.4.1`，候选哈希见顶部快照。尚未提交、打标签、推送或上传；下一步按流程提交并创建 v1.4.1 标签后执行双源发布。

### 2026-12-18 00:24 1.4.1 正式发布

- 用户确认核验通过并要求发布 Release。暂存全部源码、测试、发布说明和状态文档后再次复查：`VideoEnhancerPlugin.vbproj` 与 `VideoEnhancer.csproj` 的 `<Version>` 均为 1.4.1；`git diff --cached --check` 与 `git diff --check` 通过；FFF_Project Latest 仍为 2026.12.9/API 20，NuGet LakeUI 最新仍为 5.601.0，远端无 v1.4.1 标签或 Release。提交 `a463c5a2d8c1f6f235bf056d40d1b21318c2b763`（`release: VideoEnhancer 1.4.1`，48 个文件），创建带注释标签 `v1.4.1`（`fb189b47e1c06f238ad3202f6b1298a3cc74fb36`），并推送 `origin/main` 与 `refs/tags/v1.4.1`，远端口径一致。
- 执行 `release/build-modelscope-release.ps1 -Version 1.4.1 -NotesFile release/release-notes.txt -BackendBaseRoot <本机已发布后端目录> -BackendTargetRoot <同目录> -BackendBaseVersion 2026.12.13.2 -BackendTargetVersion 2026.12.13.2 -BackendSentinelPaths backend/rve-image-backend.py -PublishGithub -PublishModelScope`，完成最终重建并返回 0。后端再次审计 `UNCHANGED`，未上传完整包、补丁或 channel；GitHub Release 创建成功，ModelScope Releases 上传 6 个文件提交完成，ModelScope Models 的 `Plugin/videoenhancer.exe` 同步完成。
- 最终发布哈希：运行 EXE 12,854,499 / `5b89844960c5e9705f9c4503c524b422fd6482110509ac1feb24482d11893801`；安装器 20,623,858 / `b74394d9781f46af1afbd638633d3fae7a11a2c6252439c15c0691462178a6ec`；手动 ZIP 22,850,575 / `40b533d489b211d26d6321d11ba245a3e865079fb7cb0f5409bb582ea9941bfe`；源码 ZIP 66,403,213 / `460b313c4a6c49bee8f438bf123a45d10f5ab913898077663579df991435696c`；stable.json 1,678 / `f7befe6510b84537f27d5bc252e93a284d5a4c35eaaa9315d77a912c5314e0d1`；最终插件 DLL 394,240 / `76f666ca6711d490d53946e12282724dec16262be31ef79c8566cb9f4d7b159c`。最终重建与预构建候选字节数略有差异，以本组发布后资产为准。
- 发布后核对 GitHub API Latest：tag `v1.4.1`、title `VideoEnhancer 1.4.1`、draft=false、prerelease=false、5 项资产及其 size/digest 与本地最终文件逐项一致；Release 正文与 `release/release-notes.txt` 去换行规范化后完全相等，全部非空行符合 `[更改|新增|移除]` 或结尾安装提示标题。
- ModelScope 远端 tree 核对：`releases/1.4.1` 仅 EXE、安装器、手动 ZIP 三项，三个 SHA-256 与 GitHub digest 和本地最终产物一致；根目录 `stable.json`、`release-notes.txt`、`README.md` 的 SHA-256 与本地一致，两站 `stable.json.version=1.4.1`、包路径、大小、SHA-256 完全一致；`VideoEnhancer-Models/Plugin/videoenhancer.exe` 单项大小与 SHA-256 均等于运行 EXE。远端 Backend channel 保持 `2026.12.13.2`、10 段补丁，未被本次改变。实际下载了 GitHub `stable.json` 并核对 digest，随后按用户要求停止大型资产下载，改用两站 API 元数据核对 SHA-256；未完成大文件完整重下回读，不能把哈希比对写成完整下载安装验收。清理 `tmp/release-1.4.1-verify` 临时目录。

### 2026-12-25 23:09 Codex 接续处理 #18 和插件便携化

- 已读取 AGENTS、INDEX、STATUS 和 HandShake 工作流，执行 `git pull --ff-only`、`git status -sb`、`gh issue view 18 -R maxzrb/VideoEnhancer --json body,comments`。用户明确保留手动注册菜单，并在卸载前提示先移除。没有调用 GitHub Actions 或操作真实用户的菜单、正式安装、旧版 AppData。
- 模型转换改动涉及 `PluginPanel.ModelConverterPage.vb`、`PluginPanel.vb`、`PanelProcessLifetime.vb`（原 `DownloadProcessLifetime.vb`）、CLI 的 Program、CliArgumentParser、CliHelp、CliOptions、RveHighBitDepthSupport、`embedded-tools/convert_tensorrt.py` 和 RVE 的 `TensorRTHandler.py`。移除按文件名清理，处理中文引擎路径，识别和预构建都通过 CLI，手动超分与 RIFE 分别使用 Engine-Cache 中的 TensorRT-Personalized 和 RIFE。面板释放时 Job Object 回收转换和下载进程树。对含旧删除逻辑的独立后端，进程内加载安全模块，保留原文件供增量更新校验。
- 便携化涉及 PortableRuntime、PortablePaths、PluginConfig、TutorialPage、ShellPage、ImagePage、ModelImportPage、QueueHook、StopControl、PluginUpdater、SelfUpdateManager 与 RVE 的 FFmpegBuffers。关闭启动时旧配置和教程缓存迁移、选择框最近记录。教程仅允许有主机的绝对 HTTP(S) 链接。重定向工作子进程的环境和缓存，aria2-next 所需的 AppData 子目录位于插件自己的 cache/profile，重启 3FUI 时保持宿主原环境。FFmpeg 日志按渲染阶段隔离并关闭，分段与 RTX 临时文件、停止标记使用 .work。README 和手动安装说明已更新。
- 下载改动涉及 ModelDownloadPage、BackendUpdateManager、DownloadCancellation、ModelDownloadManager、Program。RTX 按请求及实际安装路径清标记，后端包提交后才移除下载副本，手动清理保留中断、待安装的包和运行库。插件及 CLI 的 downloads.log 限 2 MiB。复测发现原断点测试会误命中普通并行分片，查本地 aria2-next 2.8.3 源码后改为稳定 GID 和 .part。真实中断 64 KiB 后，修复前重启 CLI 首个请求从 0 开始，修复后从 65536 开始，最终哈希正确。更新 `release/test-download-integration.ps1`、`release/tests/download-http-fixture.py` 和 `release/test-backend-updater.ps1`。
- 全部测试在 `tmp/issue18` 副本中执行。使用 .NET SDK 11.0.101 和本地还原的 10.0.16 运行包。`dotnet build VideoEnhancer.slnx -c Release --no-restore` 0 警告、0 错误。单独重编 CLI 不含插件资源，首次更新测试报缺嵌入 DLL。重新构建解决方案并用 `dotnet publish cli/VideoEnhancer.csproj -c Release --no-build --no-restore -o ./published` 保留该资源，`release/test-updater.ps1` 的 EXE/DLL 哈希、独立组件和回滚通过。最终下载集成 12/12 连续两次，后端更新器 13/13，ModelMetadataUi 的 --converter、--appearance（96/120/144/192 DPI）、--host-runtime 通过，含旧独立后端、链接协议、超限日志、子进程树与同名标记保护。更新探针 Program、Converter、Appearance、HostRuntime。
- Python 的 test_tensorrt_save、test_tensorrt_onnx_paths、test_high_bit_depth_regressions 增加回归。相同五文件样例旧处理器误删四个，修复后全部保留。TensorRT 9/9（含 GPU ONNX）、高色深 23/23、分段 4/4、RTX 控制 10/10。test_user_model_import 在基线有四项旧 UI 断言不符，按现行控件和便携配置更新后 10/10。此前同轮归档 40 项、下载队列 11 项、下载队列 UI 5 个场景、组件状态 23 项及 FFmpeg 透传 6 项通过。
- 实机 RTX 3060 Laptop GPU 使用独立后端 2026.12.13.2 副本。已实际构建中文外部 PTH、RIFE 4.6 1080p 和加载缓存。最终单文件 EXE 复跑 PTH 编译、RIFE 缓存加载和 6 帧 CUDA 2x，ffprobe 确认 128×128 到 256×256、6 帧，无 ffmpeg_log.txt 残留。外部样例目录和独立后端 TensorRTHandler 哈希未变。未做系统级文件或注册表追踪，未实测正式宿主注册菜单与自动重启。
- 本地覆盖包只含已验证的两文件。SHA-256 为 ZIP `392dc3188692ac56bbec17506db15321db27f042785cbc0fed68c5bb9d3665bc`，EXE `8c744ba0551109ec740b062b32dc1079d43778a115958dace5fffda66bb1f42b`，DLL `8d79f5a4162059fd4477ac5f2e2df7abc65c7349d3013536a1e54b3af94439bb`。ZIP 回读与构建文件逐字节一致。核对隔离副本与工作树变更源码一致、`git diff --check` 通过。未改版本和发行记录。待提交及用户授权后再对外处理。
- 2026-12-25 23:11 收尾核对 ZIP 哈希并保存 `tmp/issue18/download-final.jsonl`、GPU 和视频日志。自动审批策略拒绝递归移除隔离测试目录中的生成物。改用标准 `dotnet clean VideoEnhancer.slnx -c Release` 成功，`tmp/issue18` 仍有约 1.41 GB 测试副本和缓存。它们不受 Git 跟踪，不在本地覆盖包中。

### 2026-12-25 23:46 Codex 接续部署 #18 本机测试版

- 用户明确要求安装到本地测试。重读 AGENTS、INDEX、STATUS，执行 `git pull --ff-only`、`git status -sb`，检查本机进程、安装文件及哈希。3FUI 未运行。本机路径为 `C:/Program portable/3FUI/3FUI`，宿主 6.6.16。队列的 `Plugin/videoenhancer/.queue/ffmpeg.exe` 已确认是旧主程序的副本，两者 SHA-256 均为 `13d797a1e61ee1224a45f1843645c02a0a5d7f4fe611de9c993378653d96d03f`，旧 DLL 为 `d5ce11480c12737f6e387ac9550ed36b97d7483ee79d4440f7270de6a5f84863`。
- 校验上一轮的 ZIP 及两项文件哈希，备份三个原文件到 `tmp/VideoEnhancer-before-issue18-20261225-2341.zip`，逐项解压回读验证。备份 SHA-256 为 `c8d837b3abca6c71cd18301d8dc6dfeacb5f430d55add17e01e67cc74b14b118`。持有后端独占锁期间用 File.Replace 逐项替换并复核。主程序与队列 SHA-256 均为 `8c744ba0551109ec740b062b32dc1079d43778a115958dace5fffda66bb1f42b`，入口 DLL 为 `8d79f5a4162059fd4477ac5f2e2df7abc65c7349d3013536a1e54b3af94439bb`。配置、后端 2026.12.13.2 版本标记和 TensorRTHandler.py 哈希保持不变，未更新模型或操作右键菜单。需回退时退出 3FUI 后将备份按原结构解压至本机 3FUI 根目录。
- 在 `tmp/install-issue18-20261225-2341` 中验证两个已安装入口的 `--version` 和 `--help`，均返回 1.4.1 并包含 `--prepare-upscale-engine`。从本机单文件宿主只读提取测试所需的程序集到上述临时目录，使用 `dotnet build` 构建隔离副本现有的 ModelMetadataUi，指定实际安装的 DLL、FFmpegFreeUI 6.6.16 及 LakeUI 5.606，运行 `--host-runtime`、`--appearance` 和 `--dpi` 全部通过，日志为同目录的 `installed-*.log`。已核对测试副本 DLL 与安装文件一致。未运行正式宿主界面或修改用户队列，GPU 验证复用上轮同哈希覆盖包结果。
- 未更改版本、提交或对外发布。下一步由用户在本机试用，切换环境前建议提交 #18 的代码、测试和记录。

### 2026-12-26 01:14 Codex 接续准备 VideoEnhancer 1.4.2

- 用户授权发布、提交并推送、关闭 #18 不留言，完成后关机。已复查 AGENTS、INDEX、STATUS、发布流程及 Git。复用 12 月 25 日两次记录中的代码和实机测试版，更新 CLI、插件版本、LakeUI 编译引用、检查项目、三方说明、README、手动安装说明和发行正文。
- 通过 `gh release view -R Lake1059/FFF_Project` 与 NuGet flatcontainer 两次核实最新正式依赖。FFF_Project 2026.12.9 / FFF.Native API 20，配置 112 字节，快照 v23 / 608 字节。容器 SHA-256 为 `3b14c14804b89b65f7851a90a5e6077336855e98083db6f27792eb545df5f30c`，16 个 DLL 逐项匹配 [runtime.json](https://github.com/maxzrb/VideoEnhancer/blob/v1.4.2/cli/third-party/fff-native/runtime.json)。LakeUI 5.606.0 NuGet 为 `a137b7a6dc040321d72f4e709a5028287e1ee619d20fd6bcd6240fbb8e9d04f2`，编译 DLL 为 `27363b955795315fe5e73d14bdf4995b2d688c0803776b8c9382c2cb67b8a756`。
- 5.606 的布局属性返回逻辑单位。相同场景在 150% 下模型框从 32 增至 80，改用 Control 读写已换算的像素后为 48，调回 100% 恢复 32。调整 PluginPanel、UpscalePage、SegmentedUpscalePage、ModelImportPage。ShellPage 的卸载提示单独放在标题，注册表提示紧邻操作按钮，避免窄窗换行。Entry 仅在创建面板时为本插件解析宿主已载入的 LakeUI，完成后移除事件。5.601 缺少 LakeUserControl，最低运行版本改为 5.602，文档已标明。用原有 ModelMetadataUi 通过入口验证，旧宿主测试只在临时副本用 5.601 引用编译探针，正式插件始终用 5.606 编译。6.6.11 的 5.602 与 6.6.16 的 5.606 均通过 DPI、外观、滚动检查。宿主接口和转换检查通过，未操作真实右键菜单或进行宿主窗口目视检查。
- 全部在项目 tmp 下运行。`dotnet build VideoEnhancer.slnx -c Release` 零警告、零错误。调度测试恢复临时目录后 Python 74 项通过，见本机 `tmp/release-1.4.2/python2.log`。下载队列 11 项、组件状态 23 项、队列 UI 5 项、像素预览、FFmpeg 透传 6 项通过。独立后端已安装的线上版本 2026.12.13.2 与隔离候选副本逐文件 SHA-256 相同，沿用原通道。变更的 RVE 代码属于本体嵌入修正。用 `build-modelscope-release.ps1` 在隔离源码中构建，检查同一批文件后按脚本拆分上传，避免重复生成安装器和清单。
- release-gates 5 项、backend-updater 13 项、backend-channel-history 10 项、第三方 171 项、归档 40 项、下载 12 项、安装器、更新器和 Burn 绿色安装检查通过。正式 EXE 读取 95 个资源，含 1 个备用程序，无 PotPlayer 或预置 Engine。RTX 3060 Laptop 重新构建外部中文 PTH、加载 RIFE 4.6 1080p 缓存并实跑 6 帧 CUDA 2x。ffprobe 核对 256×256 共 6 帧，源文件及外部后端处理器哈希未变、无 ffmpeg_log 残留。源码包中 243 项项目文件与工作区逐字节相同，ZIP 内 EXE、DLL 与构建产物一致。正式包如下。

| 文件 | 字节数 | SHA-256 |
| --- | ---: | --- |
| VideoEnhancer-1.4.2-manual-install.zip | 22,854,881 | `333af97920c3a4bcbfa73ea6df53f3c5eb8b2dc8f4b2d3049a2da8b927c7f9f4` |
| VideoEnhancer-1.4.2-win-x64.exe | 12,857,847 | `f6934c7219c456e59bf6f1f7223a94d6e7f4fe10304b81d61a0cdf33c2d7b72b` |
| VideoEnhancerInstaller-1.4.2-win-x64.exe | 20,613,870 | `d00936d9299cf954925a3c1ef5204f566a12ceb27be13acb1cd7064aacd3aa79` |
| VideoEnhancer-1.4.2-source.zip | 66,412,295 | `091add095d361485c15d3f2ea8a9a361e347744d408082153b27d9827b6f88f8` |
| stable.json | 2,209 | `a49c8ed1bb005c3837bd9696e3718e306d8059f84db21d3ea45341aaa4430bb7` |
| videoenhancer.3fui.dll | 391,680 | `6c0e6f8d54d1d03a0c184e37001f2a4f1079ccb4192b2770965762387ae6dc59` |

### 2026-12-26 01:24 Codex 完成 1.4.2 发布、本机升级和 #18 关闭

- 已执行 `git commit`、`git tag -a v1.4.2`、`git push --atomic origin HEAD:refs/heads/main refs/tags/v1.4.2:refs/tags/v1.4.2`。发行提交 `12dbc8a020f444e841550edb61218d5f9e290bb3`，标签对象 `7be81e6aa7c3465d1014241605bfc62bffa81023`。未使用 Actions。使用冻结文件执行 `gh release create v1.4.2 --verify-tag --latest`，随后执行两次 `modelscope upload`，对应 [GitHub v1.4.2](https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.4.2)、[ModelScope Releases](https://www.modelscope.cn/datasets/AerithDream/VideoEnhancer-Releases) 和 [Models 备用程序](https://www.modelscope.cn/datasets/AerithDream/VideoEnhancer-Models/resolve/master/Plugin/videoenhancer.exe)。没有重建、改写旧版或更新后端。
- `gh api repos/maxzrb/VideoEnhancer/releases/latest` 确认正式版、非草稿，正文与本地说明一致。下载时 curl 的证书吊销检查不可用，改用 Invoke-WebRequest 回读 GitHub 5 项资产，全部与上一条记录和 API digest 一致。ModelScope tree 核对根目录清单、说明、README 和本版三项文件，版本目录无源码。另行下载 stable.json、镜像 EXE 和 Models 备用 EXE 比对一致。无需重复 gh 下载，已停止该额外进程。
- 使用 `gh issue close 18 --reason completed`，回读 [#18](https://github.com/maxzrb/VideoEnhancer/issues/18) 为 CLOSED / COMPLETED，0 条评论。没有发送 issue 回复。
- 自动审批拦截了手动替换三个文件的命令。改用本版已经过回滚验证的内置更新器。确认宿主已退出，备份并回读验证原文件，持有后端独占锁执行 `--apply-update --wait-pid 0`，返回 UPDATE_COMPLETE|1.4.2。实装 EXE 与 DLL 哈希匹配正式包，配置、后端版本标记和 TensorRTHandler 哈希不变。下一次启动时 Entry 调用 PrepareQueueFeature 刷新 .queue/ffmpeg.exe，目前仍是测试版队列副本。未启动正式宿主或修改菜单。实装 EXE 返回 1.4.2，列出 95 项，唯一备用程序哈希正确。实装 DLL 同 6.6.16 的宿主程序集通过 --host-runtime、--dpi、--appearance、--scroll、--converter。
- 自动审批以策略限制拒绝递归清理本机 `tmp/release-1.4.2/candidate/python`，约 6 GB 隔离后端快照仍在忽略目录中，未进入发行包或 Git。正式归档、回读记录与本机回退包保留在同级测试目录。用户要求在完成后关机，收尾提交推送并核对干净状态后请求 Windows 正常关机，不强制关闭应用。

### 2026-12-26 09:26 Codex 同机接续，1.4.2 后续审查首轮

- 读取 AGENTS.md、docs/codex/INDEX.md 与本文件。运行 git pull --ff-only、git status，核对 v1.4.2 的 EXE SHA256 f6934c7219c456e59bf6f1f7223a94d6e7f4fe10304b81d61a0cdf33c2d7b72b。使用 tmp/audit142/base、src、runtime 复核发布源码、候选代码及隔离运行时。机器为 RTX 3060 Laptop 6 GB，独立后端 2026.12.13.2，.NET SDK 11.0.101。
- 修改 cli/Program.cs、ModelCapabilityCatalog.cs，复用真实补帧识别结果，移除逐权重的超分猜测。cli/tests/ModelMetadataUi/Program.Converter.cs 验证任意命名 PTH 的识别次数和实际架构。--converter 旧版失败、修改通过。Release 构建通过。对照 --json --list-interp-model-catalog -interp-backend cuda，见 tmp/audit142/logs/catalog-pair.txt。
- 添加 cli/tests/model_quality_audit.py，使用 AniDoc 77e0696cea9df7bb1cd2c254ba21639d3a6ab8f8 的四段无声动画。旧样例已停用。python -B -X utf8 src/cli/tests/model_quality_audit.py --root . --series anime142 运行中。前端、后端、模型说明和候选验证待完成。

### 2026-12-26 09:51 Codex 同机接续，目录、渲染与候选验证中

- 改动 ModelCatalogClient、UpscalePage、SegmentedUpscalePage、ModelImportPage、PluginPanel、UserModelCatalog 和 ModelInspectionCache。实测旧版 --catalog 在快速切换中回填过期模型。合并同轮点击，切换和卸载取消旧进程，空目录清理旧选择，删除不区分错误的额外命令和全盘式递归重扫。分段页复用当前目录。LakeUI 兼容提示和检查与 5.602 最低要求一致。批量预检器的退出码 2 保留成功模型，安装后缓存预检，文件变化再检查。--catalog、--converter 新回归均在旧实现失败后通过，--appearance 已通过。test_user_model_import、test_model_capabilities、test_rtx_hdr_controls 分别 10、6、10 项通过。
- RtxVideoBackendClient 使用已确认控制状态，停止请求持续到确认，合并重复进度，cli/tests/ModelMetadata 中的 RtxControlTrace 在旧实现出现 pause,resume,cancel,pause，改后得到 pause,pause,resume,resume,cancel,cancel。rtx_nvenc_regression.py 改用 --input 真实片段。实机待跑。
- RVE 读队列改按 RGB48 字节数限制，2 个队列各为 128 MiB 或至少单帧，复用 FFmpeg 命令。同步独立后端色彩字段，减少 PixelFormat 和 UpscaleONNX 全帧复制。1080p sample3 首帧，25 次单帧中位毫秒，NCHW FP32 29.867→11.553，浮点输出 33.220→24.164，RGB8 21.690→16.111，NCHW FP16 37.910→30.643，四组哈希相同，见 logs/rgb-bench-{before,after2}.log。test_high_bit_depth_regressions 新读队列测试旧版四个尺寸均失败，修改后相关五项通过。RveHighBitDepthSupport 改为只对已知 2026.12.13.2 独立文件的具体哈希使用内嵌模块，进程内导入，保留正式组件文件。
- tmp/audit142/quality/anime142/results.jsonl，正式 1.4.2 有 115 项（98 超分和修复、17 补帧），其中 NCNN RIFE 4.7 的六个新帧全黑，VRAM 6GB 时 FlashVSR FP32 在 pipe.to 时 OOM。RIFE 4.7 同帧直调 CPU 正常，Vulkan 复现 vkQueueSubmit failed -4，不要重复触发。修复版只对 SHA256 为 0136bc753bb4d358cdba0e14f9855061fdc0c21708a6b3fbc07ef225cec6084c 的 flownet.param 使用 CPU，复用画面、跳过切镜推理。修正版 C34BA11C 的 lab/quality/test-rife2 实测 13 帧完整，运动区 MAE 16.4885。lab/quality/flash16 手动 FP16 已能加载，仍在 DiT 前馈层耗尽显存，后续处理。
- 从 GitHub 发行页取 Adore、Fallin、StarSample V2、Archivist 共 13 个权重并核对大小及 SHA256，正式版在 lab/runtime 中全部导入。另取 OpenModelDB 记录的两份 MIT 90s Sonic，哈希相符。PyTorch 仅 weights_only 验证，ONNX 无外置权重。候选实测中。lab/runtime 为测试独立副本，lab/managed 是带源码覆盖的 Python 单元测试副本，runtime 为基线，catalog-perf 为目录耗时测试。正式安装未动。main 689e9c0135，有未提交变动。

### 2026-12-26 10:10 Codex 同机接续，修复 AnimeSR 时序、DITN 缩放并验证低显存路径

- tmp/audit142/logs/rtx-1.log 记录使用 AniDoc sample3 作为实际输入的 14 项 RTX 编解码测试。14 项均通过，覆盖 BT.709、PQ、HLG、MKV/MP4、音轨字幕、精度门禁与低分辨率。两款 90s Sonic 也完成导入和实测，累计 15 个候选。lab/quality/extra 和 candidates01 有逐项记录。
- 更新 cli/embedded-tools/rve-flashvsr-backend.py、Program.cs 和 RveHighBitDepthSupport.cs。低显存机器先在 CPU 加载和包装 DiT，按预算载入，时间窗口补足后回裁。对比 1.4.2 的 FP32 和 FP16 内存不足，lab/quality/flashfp32b 与 flash16b 在 6 GB RTX 3060 Laptop 上均完成 16 帧，进程耗时 68.949 和 43.909 秒，Torch 峰值 4769172992 和 3449292288 字节。仍在试验接缝和速度。
- 修改 rve-ordered-backend.py、UpscaleTorch.py、convert_tensorrt.py。原版 AnimeSR 先推理再进队两帧滞后。改为带前后帧的中心推理，逐块保留状态。原版 DITN 注意力缩放与 neoSR 不同，仅按权重 SHA256 校正。lab/quality/ani1 两项均完成 16 帧，切镜同步且彩噪消失。logs/aniTrt.log 和 ditn-trt.mkv 记录实际编译和运行，CUDA 与 TensorRT 以 OpenCV 解码 BGR8 的逐通道绝对误差均值约 0.000096，最大 1。只更换该权重的自动引擎缓存键。独立组件用脚本 SHA256 匹配，后台文件保持不变。
- 正在对 rve-segmented-backend.py、rve-image-backend.py 补齐时序与释放路径，准备端到端核查。测试仅在 tmp/audit142，git status -sb 为 main 本地未提交变更，未推送。

### 2026-12-26 10:33 Codex 同机续做，目录、文案、组合和多窗口测试

- cli/Program.cs 统一图片与视频 inputMultiple。rve-ordered-backend.py 合并两种顺序的暂停、输出与异常路径，rve-image-backend.py 复用分段的 RGB48 字节，rve-segmented-backend.py 保留独立后端颜色字段，在切换前清除原模型引用。FlashVSR 按像素预算选取分块，按实际重合区作平滑加权，逐帧编码，temporal_video.py 避免逐帧额外字节复制。
- tmp/audit142/lab/quality/ani1 中，五段混合 CUDA、NCNN、ONNX 含单帧尾段共 16 帧；AnimeSR 分块 16 帧，两种顺序各补到 31 帧。142×82 的真实片段跨两窗口输出 2× 与 4× 各 34 帧，无相邻完全重复帧。126×70 图片曾触发 AnimeSR 宽 126 与 128 不匹配，共用视频输入要求后两张图片均为 504×280。DITN、ONNX、NCNN、FlashVSR 图片实测完整。logs/bitdepth-managed.log 26 项、ani2 的 ordered 11 项、segmented 4 项、capabilities 6 项通过。
- cli/ModelInspectionCache.cs、UserModelCatalog.cs、Program.cs 批量识别冷目录，单次枚举 PTH 等权重，导入时保存识别结果。catalog-perf 的 7 CUDA、8 ONNX 项总计从 96.10 秒降至 34.45 秒，旧字段逐项相同，热查询各约 0.5 秒。耗时大头在 StarSample HQ 构建 CPU 推理会话，单改 CPU 线程数或图优化级别未缩短。
- VideoEnhancerPlugin/ModelDescriptionProvider.vb、model-introductions.json、ModelCatalogTypes.vb 和项目文件嵌入 115 项完整 ID 及 15 个导入摘要的中文介绍。cli/tests/ModelMetadataUi/Program.Tooltips.cs 覆盖真实目录、同名导入和菜单生命周期。Release 与 intro1 的 tooltips、catalog、converter、host-runtime 都通过。
- 新候选补帧按 AniDoc sample3 抽帧实测 Sapsan、Open-Frame-gen Nano v17 和 ONNX v16，320×192 的移动区域 MAE 18.86、34.03 和 34.03，RIFE 4.26 为 16.55。日志 vfi-cand2.log。按现有独立后端 ArchDetect 实测两个 GIMM-F 错选 RIFE46，与目录预检不同，之前的两项成绩作废。正在按 flow_estimator 的结构实现 FlowFormer 加载和验证，参考文件位于 tmp/audit142/candidates。

### 2026-12-26 10:54 Codex 复核 GIMM-F 推理、显存及 4K 组合

- 基线外部后端的 ArchDetect 将 F/F-LPIPS 分到 RIFE46。新增 cli/third-party/RVE/high-bit-depth/src/pytorch/InterpolateTorch.py、InterpolateGimmVideo.py、FlowFormer.py。按已读取的注意力层区分，使用完整合成权重中的光流网络严格加载，双向共用特征，各时刻共用双向流。RveHighBitDepthSupport 只给已核对旧工厂哈希的独立后端加载这组模块，后端目录保持原样。同步 LICENSE-SCOPE.md、RVE/Apache-2.0.txt、SOURCE.txt、cli/THIRD-PARTY-NOTICES.txt、Program.cs、项目资源和 release/test-third-party-package.ps1。
- tmp/audit142 下以 GSeanCDAT/GIMM-VFI dbc56449 的 FlowFormer 和组合网络为参考，按原配置加载 GIMM-VFI-F.pth 内的 gimmvfi。参考环境使用隔离 timm 0.9.16、yacs，关闭联网预训练。组合对照共用后端的纯 Torch softsplat。192×128 sample3 第 1、3 帧，光流平均绝对误差 0.00091 像素。logs/gfscale3.log 中四分之一及二分之一时刻，F 与 F-LPIPS 在 highest FP32 下的输出平均绝对差为 0.0000151 和 0.0000159，medium 下为 0.0000684 和 0.0001991。lab/quality/gf1 的四个 GIMM CLI 共 4 项各 13 帧通过，F 运动掩码内三通道 MAE 16.29。
- 原 1080p 卷积申请 540 MiB 失败，4K 全帧三流变形再申请 304 MiB 失败。按感受野保留 17 行、融合层保留 6 行上下文及插值边界，分条卷积和整帧取样。使用真实 sample3 放大测试，直接推理 F/R 的 1080p 与 4K 均完成，4K 峰值 4494543360/4461378048 字节。正在跑整条 CLI，模型质量脚本已加参考方法、多镜头和断点校验。git status -sb 为 main 本地未提交，未对外操作。

### 2026-12-26 11:26 Codex 复核 ONNX、目录与 GIMM 大分辨率

- 独立后端 2026.12.13.2 保持不变。分条卷积扩展到融合前输入，GIMM-F/R 在 4K 直推峰值降至 3417422848/3384350208 字节。tmp/audit142/logs/gfscale4.log 与 CFR-GIMM-{F,R}-{1920x1080,3840x2160}.log 使用 sample3 真实动作的两帧，CLI 15→30 fps 四组均交付三帧 16 位。4K GIMM-R 变帧率样本渲染从 119.75 降到 7.47 秒，原画逐像素相同，补间 8 位最大差 1。此前直接推理的峰值记录已更新。
- cli/embedded-tools/rve-{image,segmented}-backend.py 统一经 ONNX 加载器分块，改前 126×70 截图误向静态 320×240 图传入 272×272，改后六种图片任务正确，五段混合超分 2x/4x 为 512×288 和 1024×576 各 16 帧。高位深 28 项通过。Program.cs 传递原生倍率，任意命名的 StarSample 3 pre1 192×192 FP32 ONNX 真实导入后以 CUDA 输出 512×288 共 16 帧，线条 SSIM 0.98713，渲染 80.13 秒。320 方窗在本机 6 GB 显卡上显存不足。两种原生预览和三种补帧候选的比较数据在 tmp/audit142/candidates。
- Program.cs 合并同一视频的尺寸、帧率和 HDR 读取并排除封面，RTX 在独立中间帧上重新探测，带封面 MP4 24000/1001 的 1080p 6 帧通过。移除与内嵌模块重复的三套文本补丁，脚本写入复用原子安装。ModelInspectionCache.cs、UserModelCatalog.cs、verify_model_catalog_runtime.py 复核导入内容与预检版本，15 个候选冷查询合计 2.789 秒。锁定单个权重时旧目录退出 1，新目录可用，解锁恢复，四项回归均通过。模型导入等五组 Python 检查 41 项、LakeUI 七组探针已过。Git main 与 origin/main 在 689e9c0135，本轮未提交。

### 2026-12-26 11:59 Codex 续做 1.4.2 之后的目录、RTX 和模型验证

- 项目、测试根和环境沿用本机 tmp/audit142，main 与 origin/main 仍在 689e9c0135。实际 1.4.2 安装未改。现有变更都是本轮未提交的改动。
- 修复单个模型独占锁影响整个目录的问题，核对同名权重替换后的摘要。verify_model_catalog_runtime.py --catalog-only 四项通过。修复 LakeUI 首次单击空选择框时异步刷新却未打开菜单、关闭或刷新后旧菜单回写。ModelMetadataUi --catalog 和 --tooltips 重跑通过，已逐条检查 115 个目录编号与 16 个导入摘要。
- RTX 客户端修正本机代理和控制请求失败、诊断解析及停止状态。ModelMetadata 协议测试通过。rtx_nvenc_regression.py --input sample3.mp4 原片回归 15 项通过，组件为本机独立副本，其哈希与公共 20261004 包不同，最后需用新 CLI 再测。
- 对照 FlashVSR 1.1 官方 2aa7e1f3 权重与 0d403ee3 时序，rve-flashvsr-backend.py 识别投影并复用上一组输入末帧。9 帧图像投影 MAE 从 0.047295 改至 0，已通过两项 CPU 回归。模型目录以四份权重识别。另在第三套隔离副本导入三种 Kim 权重。StarSample V3.0 HQ 两次预发行跑过作者 Runner，192×192 固定窗 ONNX 也已走通 CLI。Sapsan、Nano v16/v17 四剪辑两分辨率各测 48 个补间，平均运动误差均高于 GIMM-F 和 RIFE 4.26/4.7。
- ONNX 首尾窗口贴边，在重叠区中间裁接，支持只固定单轴的导入模型。六种分块边界原有五处失败、一处报错，修复后 -k onnx 四组通过。model_quality_audit.py 增加权重校验、原画 RGB48 原值、CSV、复评分及覆盖输入尺寸。v1.4.2 后全目录首次复测 17 个补帧模型均已单独核对 7 帧原画 16 位逐像素一致。正在复测最后一批超分权重。

### 2026-12-26 12:38 Codex 同机接续，模型时序、GMFSS 和倍率复核

- RTX 本机后端实跑第二轮 15 项通过，日志 tmp/audit142/logs/rtx-render2.log。RtxControlTrace 调用序列 pause、resume、cancel 按预期去重和重试。旧检查点的发布、安装、关 issue 和当次关机已经完成。
- 以 98mxr/GMFSS_Fortuna 0fb7ac1d 为参考添加 InterpolateGMFSS.py，去除 CLI 文本改写。修复动态光流在 3 倍补帧的第二个时刻重复放大而崩溃。逐对复用运动和相邻特征，按显存分开匹配、整帧投影后带 64 像素边界分块融合，附上 MIT 声明。tmp/audit142/logs/gmref-strict2.log 的 3 模型 9 个帧对在 IEEE FP32 下与作者参考的整幅 RGB MAE 均 <1e-6，gmseam.log 检查 512×512 纵横接缝。gmem3.log 对 sample3 的两对画面实跑 Union 三倍，1080p 全倍率、4K 0.5 光流峰值分别 3.05 和 4.07 GiB（PyTorch allocated）。
- 修正 CLI 解析小数倍率和 FFmpegBuffers 选帧，7 张原画 15 fps 输入在 2.5 倍回到 16 张 37.5 fps。2、3、4 倍输出帧数正常。补动态光流、切镜与长序列取样回归。隔离后端实跑 test_high_bit_depth_regressions.py 36/36、五组 Python 41/41、LakeUI 七组探针及 135 条悬停文案通过，见 managed-bit-36、finalstat1、ui-135 等日志。
- 本地 12:22:43 事件显示 Explorer.EXE 在 SystemTray.dll 崩溃。按用户要求只恢复当前会话缺失的资源管理器，12:32:47 起桌面和任务栏窗口可见且无挂起，DWM 正常。没有终止测试、重置显示驱动或改系统配置。原因与测试的关系未确定。
- 以项目 tmp/audit142/lab 和隔离后端为测试目录，真实素材只用 AniDoc 四段动画。135 个权重摘要预检通过，统一复测 finalB 已发起。main 仍在 689e9c0135，工作树有当前任务改动。

### 2026-12-26 13:22 Codex 编码参数、分段、预览与模型复核

- 在 `tmp/audit142` 以 `model_quality_audit.py --root lab --series finalB` 实跑 115 个内置项和 20 个导入项。CLI SHA-256 前缀 9ae05f3b，135 项均为自动档，宽高、帧数、RGB16、权重 SHA-256 及短介绍核对通过。发现两版 FlashVSR 都记录 fp32，CLI 提前改写了 auto，已改为 FlashVSR 后端按设备选择，手动精度保留。
- `FfmpegSettings.cs`、`Program.cs`、`VideoEncodingDefaults.cs`、`OutputScale.cs` 和 `temporal_video.py` 合并重复解析与映射，保留中文引号、空参数、过滤链和主视频选项。`quality-quotes/before-one` 原单段被第二次 -vf 覆盖成 256×256，双段遇到 -filter_complex 冲突。改后 512×512、7 帧和中文标题与引号全部正确。运行 `test_segmented_backend.py` 5/5，含同路径、硬链接保护，`ModelMetadata` 编码与控制检查通过。
- 分段读取非封面视频流及显示矩阵，复用 CLI 已逐帧核对的末帧，删除 Python 的第二遍解码计数，错误由 CLI 接收。合并 FFprobe 计数实现并响应队列停止。真实旋转样片在 `SegmentVideoProbeService.vb` 回读 144×256/7 帧，调整 `PreviewEngine.vb`。`logs/anime-preview1-preview-engine.log` 以 224 帧 12 位 4:4:4 AV1 动漫复测，0.5/1/2/3 秒换图间隔 0.56/1.08/2.07/3.07 秒，未封口预览连续显示新关键帧，写入正常结束。
- RTX 预存输出改用 `.work` 临时文件，成功后替换，失败保留旧文件。`logs/rtx-local1.log` 已验证直出配置拒绝与通用路径覆盖成功。公开 20261004 版对高级码率参数按能力回到帧管道，首次用只匹配新运行库的断言中止。新测试区分这两组协议，需分别复测。纯 RTX 任务去掉重复 SDK 启动，普通渲染只解析需要的模型。未变更独立后端和安装。Git main 仍为 689e9c0135。

### 2026-12-26 13:36 Codex 同机接续，RTX 方向、HDR 候选和 NCNN 启动

- `cli/Program.cs` 在 RTX 帧管道用编码尺寸接收像素，显示矩阵交给 FFmpeg 的原始帧输入。实片 256×144、显示 144×256，旧管道按错误宽度读入导致折行，与自动旋转原片的亮度相关系数 -0.08363，修复后 0.99485。CUDA 原生、指定倍率和混合分段逐帧相关系数均大于 0.998。扩展 `cli/tests/rtx_nvenc_regression.py` 覆盖 90°、-90°、180° 和基础 NVENC 公共组件。本机新版组件全套通过。
- 纯 RTX 去掉一次重复 SDK 初始化，在 56 帧 640×384 AniDoc 拼接样例上，完整单次墙时从 16.33 秒降到 9.92 秒。两版运行库及精简后的 RGB48 SHA-256 均为 b1dc1535a0b7139fbf71e8c4496bcd3d9a6027bbf3eb5271298c51c8c97117b8。另完成 HDRTVNet-plus 两个作者权重与 jpneagle/sdr2hdr 两种处理方式的 CPU、CUDA 实跑，详见 `tmp/audit142/logs/hdr-scores2.log`。
- 重新实现 `src/ncnn/UpscaleNCNN.py` 的薄适配，保留 RVE 调用约定，CLI 传已识别倍率，独立调用只追踪 .param 图。借助 NCNN 自身接口读取节点并验证加载结果，修正多点文件名。RIFE 只加载 SWIG 绑定。两模块导入 5.50→0.859 秒，21 个倍率结果摘要相同。独立组件按原始 SHA-256 覆盖，未改原文件。`rve-ordered-backend.py` 单模型跳过初始化卸载重载，组合任务和实际暂停保留。
- `dotnet build` 和 CLI 单文件发布通过。六组 Python 单测共 44 项，43 项通过，分段实机条件项另跑。工作区改动仅本轮，未提交。

### 2026-12-26 14:13 Codex RTX 与 NCNN 实机对照

- 修正 cli/Program.cs 的 RTX 裸管道编码尺寸与显示方向，封装前使用 MP4 时间基，公开版 20261004 仅直传已支持的 NVENC 值。cli/tests/rtx_nvenc_regression.py 使用 AniDoc sample3。90° 的亮度相关系数由 -0.08363 提高至 0.99613，-90° 和 180° 都高于 0.999。两版组件在 MKV 与 MP4 按 24 和 24000/1001 输出各 12 帧，帧率准确。公开版旧路径 10 组无效编码参数均覆盖已有文件，改后全部拒绝并保留文件。logs/rtx-public4.log 中 21 项通过。
- src/ncnn/UpscaleNCNN.py 以模型分支解析和 CLI 原生倍率取代旧模型表，UpscaleFloat.py 按模型输入输出名加载，rve-ordered-backend.py 跳过首次不必要的卸载。lab/quality/finalB 与 ncnnC 的 21 项 NCNN 超分 RGB48 逐帧相同，短片墙时中位数 12.484 → 3.859 秒。模型多点中文路径通过。test_rve_ordered_backend 12 项通过。
- 发现旧 RifeWrapped 自带的独立 Vulkan 运行库在独显进程结束时可能访问冲突。此后实测遇到清理告警即计失败。原始 Windows CPU 公式、采样边界及通道次序已对照，5 款 × 6 个中间帧新旧最大相差 1 个 8 位码值，详见 logs/comparewarp1.log。新补帧实现和高位深实跑待验证。
- FFmpegBuffers.py 改为直接读入帧缓冲，半帧或解码器失败向主进程报错。TorchUtils.py 精简初始化、GPU 流与精度开关。首轮发现 cuDNN RNN 沿用默认 TF32，已同步明确 IEEE，待复测。高位深矩阵改用 sample3 实拍动画原片转 4 帧，5 种尺寸均已核对帧数和低位数据。

### 2026-12-26 14:44 Codex NCNN 浮点补帧、进程收尾和真实动画回归

- InterpolateNCNN.py 用 NCNN 浮点 Mat 执行已核对的五款 v4 计算图。按 Windows 原版通道顺序和补边处理，将位移变换为 GridSample。修正了 Vulkan 对 2×1×1 尺寸的两通道系数广播出错，改用一维通道系数。RIFE 4.7 这份图仅走 CPU。其他旧图按需载入原版 RGB24 接口。CLI、面板及说明同步。两轮每轮五个任务完整结束，均无原生退出告警。四款独显在 320×192、每款 6 个插帧与原版 RifeWrapped CPU 对照，最大差异 1 个 8 位码值；FATE 另核对运动边界、三倍时序和切镜。test_high_bit_depth_regressions.py 的完整 42 项已于 cacheProbe2 通过。
- 并行实验曾见 720p 单帧耗时下降，但三倍补帧复测出现帧内容差异及 vkQueueSubmit -4。系统在 14:39:39 记录 nvlddmkm 153，DWM 和 Explorer 仍正常，未介入桌面。已删除并行实现，最终采用串行。nclong 目录对 640×384 和 1280×720 的 2、2.5、3 倍补帧共 5 组 427 帧与并行试验前的串行结果比对，解码 RGB48 摘要完全相同，见 logs/long-one.log、long-serial.log。不要恢复同一网络并行提取或让 4.7 使用该版 Vulkan。
- VideoInfo.py 对同一文件复用一次探测，缩短单进程重复初始化。实片覆盖 90° 显示矩阵、同名覆盖后重新读取、截取 0.1–0.3 秒在 30 fps 下应为 6 帧。rve-ordered-backend.py 统一每帧排队计数，13 个顺序测试通过。
- Program.cs 的作业对象改用 SafeFileHandle，退出取消回调并移除每秒系统进程扫描。停止时等 FFmpeg 收尾。统一不同后端成功替换、失败保留原文件。StopControl.vb 仅收到本任务确认为残缺的记录后按宿主设置清理 MP4。112 帧循环真实片段下 stop3 共 11 项通过，含新建部分片解码、原文件保护。hoststop-host-runtime 校验无标记、完整、残缺三种状态。移除 NCNN 访问冲突被当成成功的旧分支。
- 本机与公开 RTX 各 21 项通过（rtx-local4 / rtx-public4）。TensorRT 9 项、输出倍率 2 项、带真实 CLI 的分段 5 项、目录 extra3 的 16 项和 final3 的 10 项通过，均在本轮统一写入流程之前。serial1 六组共 46 项，44 通过、两个实机条件项另跑。high_bit_depth_matrix.py 本次只运行 ncnn-interp-rgb48 层 5 项，全部通过。最终整表已启动，实测以终版为准。

### 2026-12-26 15:06 Codex 启动自检、模型短评与候选准备

- VideoEnhancerPlugin/Pages/PluginPanel.UpscalePage.vb 原来自检启停时在 UI 上 Wait 2 至 10 秒，异常退出没有“[缺失]”行时又提示就绪。改为快照后端、异步等待退出、独立作业对象管理后代、取消旧请求及只按项目名区分可选模型。PluginPanel.vb、PluginPanel.ModelDownloadPage.vb 的更新流程先异步等自检退出。cli/tests/ModelMetadataUi/Program.Catalog.cs 覆盖异常退出、CUDA 依赖、缺模型、取消和关闭面板。release/tests/DownloadQueueUi/Program.cs 的成功例保留独占文件到自检退出，检查后端更新时可独占打开。已保留修改前 DLL 于 tmp/audit142/tmp/env-old.dll。Release 生成零警告错误，下载纯队列 11 项通过。界面复核待 GPU 串行主测结束。
- 视频仅使用四段 AniDoc 素材。最终主表已过 100 项。FlashVSR 和 1.1 均为 FP16、16 帧，后者看到 FLASHVSR_PROJECTION|1.1|causal。墙时 62.885 / 63.525 秒、PyTorch 峰值 4,485,054,976 / 4,484,301,312 字节，线条 SSIM 0.88277 / 0.89886，暗部相邻帧稳定区误差 0.85596 / 0.75552。复核高频和有符号偏差后订正 SwinIR 暗部说明，135 条各自唯一。来源说明、两个 CSV 与本机对照待合并。README 及源码包清单已同步。
- 另查 SPEED 5add4bee2a 与 zhZ524/SPEED 06525dc071。权重 SHA-256 abd078f6a1135a84e13f0003e996d121d4adc2c41adf5f67d933c76c958243cd。使用 weights_only=True，训练配置作为元数据处理。117131648 参数严格加载，单线程 CPU 首对 320×192 输入运行成功，见 logs/speed-load.log。GPU 排在主表与运动组之后。SG-RIFE 集成库缺少配套的 FlowNet 与 DINOv3 权重。发现 PyTorch 2.9 的旧精度、meshgrid 和 autocast 弃用提示来源于外部 RVE 的 BaseInterpolate、各架构和 RAFT。未改动独立包或过滤告警。

### 2026-12-26 15:29 Codex 完成逐模型配对并继续排查 LakeUI 阻塞

- 保持 v1.4.2 标签和本地正式安装。tmp/audit142/quality/anime142 与 lab/quality/finalC 使用相同输入、权重和自动精度。4 段 AniDoc 样例及隔离副本的 git hash-object 逐项匹配缓存的 77e0696c 仓库树，未用测试卡。新版 CLI 472486a0f7 通过 115 个内置条目及 20 个导入项，共 2,109 帧。日志见 logs/quality-finalC.log，输出与评分见 lab/quality/finalC/results.jsonl。
- 对照版 f6934c72 有两项异常，NCNN 4.7 黑帧和 FlashVSR 显存耗尽，优化后均通过。113 项正常配对中有 95 份视频的原始 gbrp16le 摘要一致。NCNN 超分 21 项全部逐位相同，墙时中位数 12.898 → 3.879 秒。CUDA 超分 47 项中 45 项逐位相同，AnimeSR 与 DITN 线条 SSIM 分别为 0.83309 → 0.93126 和 0.04712 → 0.96472。GIMM-F 的 sample3 运动误差 33.74778 → 16.28990。用同一评分函数复算其余不同像素的旧输出，和原有测量一致，见 tmp/paired.csv、logs/pairweights.json 与 logs/pixels-v142-finalC.jsonl。
- ModelCatalogClient.vb 统一异步启动、同时读取标准输出和错误、按查询取消。ModelImportPage 异步保存、重检及删除，合并并发刷新。目录和分段调用已切换。ModelMetadataUi 的 Catalog、Converter 与 release/tests/DownloadQueueUi 扩展文件占用、错误管道和保存等待场景。构建无警告错误，6 组单测合计 44 通过、2 项待带实际 CLI 运行。RTX 控制协议与 FFmpeg 设置探针通过，见 logs/rtx-trace-lake3.log。核对两份 README 中 BasicVSR++ 切换确认的说明。
- cli/tests/model_quality_audit.py 增加自选超分尺寸、分块及续跑校验。release/create-source-package.ps1、test-third-party-package.ps1 增加结果 CSV。SPEED 权重仅加载张量，CPU 严格装载通过，GPU 待串行验证。DWM、资源管理器正常响应，14:41 后未见新增 nvlddmkm。当前 main 有本地改动，无新提交和发布。

### 2026-12-26 16:08 Codex 更新 ONNX 识别和分块，补充原始模型入口

- 使用项目 tmp/audit142 中已核对的 AniDoc 片段。CLI 472486a0f7 的 4 个镜头 × 2 个尺寸 × 17 个内置补帧都通过。Sapsan、Nano 16/17、SPEED BF16 与 FP32（4 个种子）在相同输入验证，新候选的运动区误差均高于现有 NCNN 4.6 和 GIMM-VFI-R。
- 旧 DLL 重现依赖缺失误报、导入过程同时编辑、批量导入失败信息不全三项问题。修复后的 catalog 与 DownloadQueueUi 通过。模型导入页补充「实测模型来源」，只提供 13 个原始发布页，覆盖 19 个可直接导入的权重或目录，未包含需要先行转换的 V3 HQ。复用网页协议校验，新增菜单点击和 DPI 断言，尚待复跑完整界面。
- 960×540 输入时 256 和 320 分块均使 Adore、Fallin Soft 触发 /Add_5 形状错误，补测 Strong 一样。用实际裁片验证 37 项 ONNX，3 个 UpCunet 动态图最小边 40、4 对齐，StarSample V2 HQ 要求 16 对齐。更新 inspect_upscale_models.py、ModelCapabilityCatalog、ModelInspectionCache、UserModelCatalog、Program、RveHighBitDepthSupport、UpscaleONNX 及分段脚本，从图推导约束，在动态轴只补右下，尾块借邻区内容，裁回目标大小。独立后端按已知摘要加载内嵌脚本。增加小图、混合尺寸、真实分段及长片原画校验。
- 在 lab/runtime、rtx-public/runtime、catalog-checks/runtime 同步 d76d780f0c82。旧导入清单 SHA-256 保持不变。37 个 ONNX 首查 35.76 秒，缓存查询 0.507 秒。改变 ORT 预检线程数和图优化级别没有稳定收益，保留原设置。D 版本 320×180、分块 273 的 4 项和 960×540、分块 256 的 9 项均完整通过。dotnet build Release 零警告错误，ModelMetadata 控制消息与 FFmpeg 测试通过。Python 非 GPU 6 组中 44 通过，另外 3 个为分段、停止和长片实机入口。
- 本次测试与发布隔离，保留 main 在 689e9c0135，未提交、推送、安装或发布。

### 2026-12-26 16:51 Codex 分块、显示比例、队列和批量图片

- D 的长片测试在 NCNN RIFE 4.6、CUDA GMFSS Union 和 GIMM-VFI-R 三处复现非方形像素被插值。输入来自 AniDoc sample3，14 帧循环 80 次，320×192、SAR 16:15。FFmpegBuffers 原路径先按 SAR 拉宽再缩回，和错误输出的原画像素完全相同。改为保留存储像素，cli/FfmpegSettings.cs、Program.cs 在最终普通、RTX 及固定倍率分段的用户滤镜前恢复比例。候选 E 的 14→27 帧测试全部原画逐位一致，6 个分段测试通过，实机长片三项仍在继续。
- 统一 src/utils/TiledInference.py 的窗口规划和窄带拼接。75,600 种尺寸组合无空隙或三块重复混合。E e056e5045a79 的 9 × 2 个 1080p 测试通过（tmp/audit142/lab/quality/hd256E、hd320E）。与 D 相比，AniToon 256 块在两种输出差图上的边界跳变均值 1.62010 → 0.26649，普通相邻区域 0.28229。实片 34×34、32 分块的 22 款 PyTorch 模型以 CPU 完整入口执行两帧，19 类网络和尺寸组合通过。ONNX 分步计时见 logs/onnx-time.log。Adore 的混合额外约 17 ms，改用原地浮点计算并比对整数结果。
- 解决 GIMM 和其余不支持动态光流的后端仍显示启用、切换后错误保存的问题，CLI 帮助同步。ModelMetadataUi 默认倍率状态和 DPI 测试通过。复核发现图片批处理按尺寸重复持有模型，CUDA 和 TensorRT 分段中的分块固定为 256。修改 rve-image-backend、rve-segmented-backend、图片页、QueueCommandBuilder、NCNN 输出分配、UpscaleTorch 等，8 项 CPU 回归和阶段性构建通过，混合尺寸实机待验。
- GPU 与界面验证轮流执行。CPU 静态模型上下文试验保持一线程。使用项目内 tmp/audit142 的隔离环境和真实动漫输入，本轮未推送或安装。

### 2026-12-26 17:07 Codex 混合尺寸图片、窄窗口与 RGB48

- 继续使用 tmp/audit142 的 AniDoc 实片。开发版 E 的长片第三项 GIMM-VFI-R 完成，共 3 个模型各保留 1,120 帧原画，输出 2,239 帧。F 的 7 项 ONNX 尺寸、分段、图片页和 DPI 检查通过。批处理用同一张图放在首尾，中间穿插不同尺寸，CUDA、NCNN 与 ONNX 共 12 张均符合尺寸、位深、透明度与首尾一致要求。NCNN、ONNX 各从 3 次加载降到 1 次。
- F 的 DITN 32 分块在 98×66、144×96 两种视频上使用同一个 56×56 引擎。继续加入 16×16 的第一张图时，旧逻辑建成 16×16 引擎并在处理首图时报留边不足。cli/Program.cs 让批量图片按实际分块指定引擎，单图按图像和分块的较小值。UpscaleTorch.py 删除重复的最小窗口限制，交给 tile_axis。verify_model_catalog_runtime.py 追加复现用例。候选 G 的 5 项 TensorRT 检查通过，同一小图单独处理和混合尺寸批处理均正常，批次只装载一次引擎，透明通道逐像素一致。另在 test_segmented_backend.py 加入两段相同 AnimeSR 镜头的时序隔离测试。
- 15 轮 RGB48 转换的单项计时见 tmp/bench-rgb48-F.json。3840×2160、FP32 帧转换的额外峰值从 189.84 MiB 降至 142.92 MiB，打包从 2.922 ms 降到 2.622 ms。dotnet build VideoEnhancer.slnx -c Release 和 publish cli 通过。6 组常规验证通过 44 项，另 4 项需配置实机运行。RTX 0°、90°、-90°、180° 的方向与像素比例逐项通过，后续实机验证仍在进行。

### 2026-12-26 17:28 Codex 同机复核 RTX、分段和静态注意力窗口

- tmp/audit142 中 G（59c11effc772）的两套 RTX 组件分别通过 rtx_nvenc_regression.py 的 22 项检查。公开 20261004 使用 --basic-nvenc。包含非方形像素、正负 90°、180°、用户 setsar 优先、24000/1001、编码失败保留原文件、BT.709 转 PQ、PQ 与 HLG 输出、音字幕流和软件编码。记录在 logs/rtx-local5.log 和 rtx-public5.log。模型导入等 16+10、分段 7、停止与兼容 11、TensorRT 9、RVE 输出倍率 2 均通过。新增同一 AnimeSR 权重分两段重复三张原画，两个输出段逐像素相同。47 项高色深回归在同步最新源文件的 lab/managed 下通过。
- 四段原片的固定窗口实测见 tmp/static-halo.json。StarSample V3 HQ、AniSD AC SwinIR、AniSD SwinIR 在分界处各留 10→16 像素时，与中心窗口的平均绝对差从 0.3356、0.5108、0.4568 降至 0.1729、0.1045、0.0804。已核对六份内置 SwinIR ONNX 每份有 24 个 [1, 6, 64, 64] 的注意力偏置。960×240 四镜头、每帧四块，原始起点 0/213/426/640 改为 0/216/424/640。两模型在同一交叠区内的预测差分别为 0.48770→0.00095、0.42459→0.00123。与独立原画的平均误差一升一降，不能直接等同于整图画质提升。
- 改动 cli/model-capabilities.json、ModelInspectionCache.cs、inspect_upscale_models.py、TiledInference.py，ONNX 识别缓存版本改为 7。对固定窗口对齐中间块，保持边缘贴图，TensorRT 单独使用固定引擎约束。CLI 测试调整 test_model_capabilities、test_high_bit_depth_regressions、verify_model_catalog_runtime。横纵网格回归改前 4 个子例失败，改后 9 项切块相关检查通过。121,522 个尺寸组合无漏像素、三重加权或越界。H 6e0ac5c183dd 构建通过，常规检查 44 项通过，5 项需实机。接续同机实片比较、完整目录和本地测试包。

### 2026-12-26 17:48 Codex 收口 1.4.3 本地发布候选

- 以 v1.4.2（12dbc8a020）为基准。用户要求尽快测试并锁定下一版，选用项目下一个补丁号 1.4.3。更新 cli/VideoEnhancer.csproj、VideoEnhancerPlugin/VideoEnhancerPlugin.vbproj、release/release-notes.txt 和版本记录。保留原发布、原安装及独立后端。版本字段已进程序集，本轮未生成线上 stable.json。
- 测试影片来自 AniDoc 项目 77e0696c 下的 sample1–4，每段 14 帧。主表 135 项、2,109 帧均通过分辨率、帧数、异常单色和 RGB48 检查。C 472486a0 对照 v1.4.2 的 115 项中，113 项可完整配对，95 项逐像素相同。另两项旧版 NCNN RIFE 4.7 补间黑帧、FlashVSR 显存不足，已修复。四片段 × 两尺寸 × 17 款内置补帧通过。候选测试和来源、画质与耗时方法见 docs/model-introduction-sources.md 及三份 2026-12-26 CSV。逐项核对 209 个选项与 135 条短评。
- 旧版 1.4.2 的 AniToon 和两款 Waifu2x 跑完 960×540 输入、256/320 分块的 6 组原版对照。开发版 E 对应 9 款 × 2 组，AniToon 256 的边界跳变从 1.62010 降到 0.26649，邻近区域 0.28229。H 6e0ac5c183dd 的两款静态 SwinIR 1080p 实测与 G 同为 57.40/57.92 秒，线条 SSIM 各增 0.00007。G 的 HAT 720×192 辅助实测因脚本最初未接受该尺寸未执行；随后测试脚本增加该尺寸，H 已完成 16 帧，耗时 243.012 秒。未将它作为成对数据。解析测试覆盖 8 项 ONNX 对齐和 10 项目录、文件名与倍率用例。
- 同日复核 [FFF_Project 最新版](https://github.com/Lake1059/FFF_Project/releases/tag/2026.12.9) 2026.12.9。API 20，配置 112 字节，快照 v23 / 608 字节。容器 3b14c14804b89b65f7851a90a5e6077336855e98083db6f27792eb545df5f30c，FFF.Native.dll 5997f633302da5e323cc115a3b64848f903aa63ba964b9460f5e99b1580ddc55，容器和 [全部 16 个 DLL](../../cli/third-party/fff-native/runtime.json) 的 SHA-256 逐一通过。由 NuGet 索引确认 LakeUI 5.606.0 最新并重新下载，nupkg a137b7a6dc040321d72f4e709a5028287e1ee619d20fd6bcd6240fbb8e9d04f2，编译 DLL 27363b955795315fe5e73d14bdf4995b2d688c0803776b8c9382c2cb67b8a756。宿主需要 5.602 及以上的 5.x。GitHub API 直连在本机解析至回环地址，使用上游正式发布页核验版本。
- 命令在 tmp/audit142/src 隔离副本执行。dotnet publish VideoEnhancer.slnx -c Release --no-restore 输出到 locked143，dotnet build 同版本 0 警告 0 错误。test-third-party-package.ps1 188 项、test-release-gates.ps1 5 项、test-ffmpeg-passthrough.py --input sample3.mp4 6 项通过。安装器模拟安装与手动包核对，原生桥读取 API20 成功。源码包 259 个项目文件与工作区相同，手动包内 DLL 与 CLI 同构建文件逐字节相同。完整候选摘要在 tmp/audit142/1.4.3-rc1/SHA256SUMS.txt，逐文件锁定在 candidate.json。
- VideoEnhancer-1.4.3-manual-install.zip SHA-256 cfde01ac052f43d8cfc9c463d977cbee75b61bcf626d6558b92906f3c6789ac9
- VideoEnhancer-1.4.3-win-x64.exe SHA-256 23c30a920ed83fe90d4d7bc01f73a9be084af10fc6b5552f8dddc21f0d3ce8ab
- VideoEnhancerInstaller-1.4.3-win-x64.exe SHA-256 213b7f50fed9ebf50e0aeab834f07102d719e3e42a40cea6b8a58d435526b0bf
- VideoEnhancer-1.4.3-source.zip SHA-256 e7cb1ac4708309a6207544a8491cbe08d2488dcc2b625a739c04835098e5040b
- videoenhancer.3fui.dll SHA-256 690f259f79e10c9eecfbe2bb98f93aba1f8c196936c3f6d8aa909fc6c3b998d0
- release-notes.txt SHA-256 d82a44f84d2a96f10f0d129e1f02b35592138fafa2043738b847ffb93261cf7f
- 末轮 6e0ac5c183dd 的 5 项 TensorRT 检查通过，DITN 在不同画幅复用 56×56 引擎，小图单独处理与批处理都正常。H 与 1.4.3 的生产代码差异为项目版本号。锁定后的实际 1.4.3 DLL 使用 ModelMetadataUi 跑完 11 组，覆盖四档 DPI、工作台、列表、135 条短评、转换、滚动、宿主运行、图片和预览，未封口 AV1 4:4:4 12 位原片已验证。最后把校验通过的 1.4.3 CLI 放入隔离运行目录复测 CUDA、NCNN、ONNX 混合尺寸批量图片。4 项通过，12 张输出尺寸、位深、透明度和首尾一致性正确。
- 本机画面对照 tmp/audit142/report/index.html 包含主表和分镜等共 312 个输出、2,370 张 PNG。发现分块组的旧版选择项缺失后修正本地对照页。jsdom 检查 16 组、1,600 次场景选择、120 组 1.4.2 对照，0 错误。源码和安装包未因对照页变化而改变。校验清单 7 项及 259 项打包源码指纹全部回读通过。git diff --check 采用 core.safecrlf=false 与 core.whitespace=cr-at-eol，保留原有混合换行。
- 用户要求尽快锁定，不再增加候选或排队重跑未影响的组合。未在本机正式 3FUI 覆盖安装，未提交推送、创建远端标签或发版。当前工作区不干净，建议换设备前提交。

### 2026-12-26 18:09 Codex 本地安装 1.4.3 RC1

- 同一台 Windows 主机接续，读取 AGENTS.md、docs/codex/INDEX.md、STATUS.md 和 HandShake。git pull --ff-only 无法连接 GitHub，git status 显示 main 与缓存的 origin/main 一致，安装前已有 81 项修改和 15 个未跟踪文件。未改动候选源码或构建产物。
- 用户明确要求本机安装。核验 tmp/audit142/1.4.3-rc1 下 7 个 SHA-256、手动包 CRC 与锁定指纹后，确认 FFmpegFreeUI 和插件任务已退出。实机为 3FUI 6.6.16，安装前主程序及入口 DLL 为 1.4.2，.queue/ffmpeg.exe 确认为视频增强插件 1.4.1 的副本。备份 10 个原文件，记录 2 个新增许可证路径。tmp/local-1.4.3-rc1-20261226-180709/before-1.4.3-rc1.zip 的 SHA-256 为 899c0f2000500a49d9a73cf14cf2a3d0d93200bbe9b749b0090ad5f942acb143。before.json 记录回退清单。
- 在上述目录内运行与锁定 EXE 同摘要的更新器，--apply-update --update-package 指向锁定程序，--update-target 指向本机 Plugin，--wait-pid 0。返回 UPDATE_COMPLETE|1.4.3。按锁定手动包同步变动的许可证与第三方声明，并更新插件自己的队列副本。77 个包内目标、队列副本及更新结果共 79 项核对通过。主程序与队列均为 23c30a920ed83fe90d4d7bc01f73a9be084af10fc6b5552f8dddc21f0d3ce8ab，入口 DLL 为 690f259f79e10c9eecfbe2bb98f93aba1f8c196936c3f6d8aa909fc6c3b998d0。
- CLI 和队列 --version 都返回 1.4.3。实机 --check -backend tensorrt 全部通过，69 个可用超分模型与 5 个 NCNN 补帧模型。ModelMetadataUi 通过 VIDEOENHANCER_PREVIEW_PLUGIN 读取已安装 DLL，验证宿主运行接口、工作台与 135 条工具提示。初次工具提示检查从日志目录启动而缺少 cli/model-capabilities.json，改在 tmp/audit142/src 运行后三组通过，副本与实机 DLL 摘要相同。没有启动用户的 3FUI 窗口。
- 由已安装的 .queue/ffmpeg.exe 处理校验通过的 AniDoc sample3.mp4 前 6 帧，NCNN Waifu2x 2× 使用 RTX 3060 Laptop，256×144 输出 512×288、gbrp16le 共 6 帧，亮度与帧变化检查通过。安装前后配置、后端版本和清单摘要相同，模型目录 159 个文件与后端代码目录 615 个文件的路径、大小、时间清单一致。日志、样片和安装后摘要位于 tmp/local-1.4.3-rc1-20261226-180709/。未改宿主 FFmpeg、右键菜单或正式发行状态。

### 2026-12-26 18:41 Codex 复查开关与其他页面的外观

- 用户截图显示总开关和分段页两处开关变形。同机接续，核对 AGENTS.md、docs/codex/INDEX.md、STATUS.md、git pull --ff-only 与 git status。RC1 及升级前备份均按 SHA-256 验证后载入既有 ModelMetadataUi，在 tmp/ui-143-review/ 隔离副本中检查。未关闭或操作用户正在运行的宿主。
- 144 DPI、宿主倍率 100% 下，1.4.2 与 RC1 的总开关均为 57×45，分段页两处为 60×45，补帧和 HDR 页同样异常。旧测试隐藏窗体没有创建全部子句柄。创建句柄时，ConfigureDpiSwitch 把已经按 DPI 换算的尺寸赋给 LakeUI 的逻辑 Size，导致双重缩放。VideoEnhancerPlugin/PluginPanel.vb 移除三个尺寸回调；LakeLayoutPanel.vb 让横向布局基于 38×20 DIP 设置居中开关边界，避免跨 DPI 往返累积取整。四档分别为 38×20、48×25、57×30、76×40。
- 两个版本的图片超分页均把 0.5 当成固定列宽，导致 150% 下命名方式框仅 1 像素。Pages/PluginPanel.ImagePage.vb 改成两个等权可伸缩列。Program.DpiLayout.cs 和 Program.Image.cs 复核 11 页切换、9 个开关、输入及按钮的实际中心命中、命名与格式等宽以及参数传递。RC1 在 1.25 倍时复现 75×47 对应预期 71×38；只修开关的中间版复现图片 1 对 1326，最终为 664 对 663。
- 隔离目录 dotnet build / publish VideoEnhancer.slnx -c Release，3FUI 6.6.16 的 LakeUI 5.606 通过 dpi、appearance、scroll、image、catalog、converter、host-runtime、workbench、tooltips。直接换用 5.602 会因探针要求 5.606 而加载失败。将测试探针单独针对 3FUI 6.6.11 的 LakeUI 5.602 编译，经 Entry.CreatePanel 加载同一插件 DLL，dpi、appearance、image、scroll 通过。测试覆盖原生 144 DPI、模拟 96/120/144/192 DPI 及 100/125/150/175/200% 界面倍率。另在独立测试桌面显示四个开关页，9 个开关实测 57×30，放大再恢复后不变。证据见 live-final.log、dpi-ui6616-final.log 与 dpi-ui6611-final.log。
- 发布前复核发现隔离目录的旧版兼容探针混入第一次源码归档，已移出并重新打包。release/test-third-party-package.ps1 188 项通过。与锁定的 RC1 对比，最终源码包只变动上述 5 个文件，手动包仅 DLL 和含内嵌 DLL 的 EXE 变化。测试 DLL 70c455aed28b7090893ad668cde430f5bb69767b77f450a4a38cf6c17b0374c6，手动包 29223e7fcc532b6d9f8f4efde6a96090c52a672d132284024fb5991a12a4114c；见 tmp/ui-143-review/ui-fix/SHA256SUMS.txt。已安装 DLL 仍为 690f259f79e1 开头的 RC1，未覆盖原包、安装、发布或改动用户配置。git diff --check 按既有混合换行设置通过，换设备前建议提交。

### 2026-12-26 18:46 Codex 安装 1.4.3 界面修正版

- 用户明确要求安装。复核 AGENTS.md、docs/codex/INDEX.md、STATUS.md 与 Git 状态。3FUI 和相关任务均已退出，无需停止进程。安装前主程序与队列副本 SHA-256 为 23c30a920ed83fe90d4d7bc01f73a9be084af10fc6b5552f8dddc21f0d3ce8ab，旧 DLL 为 690f259f79e10c9eecfbe2bb98f93aba1f8c196936c3f6d8aa909fc6c3b998d0。已备份三份原文件并逐一回读，备份 tmp/local-143-ui-20261226-184441/before-ui-fix-1.4.3-rc1.zip 的 SHA-256 为 8ef0175fef3ef97f48e7f873ce51c1581e4dd7eb1eaafa40427a23da5dab5634。
- 核对手动包 29223e7fcc532b6d9f8f4efde6a96090c52a672d132284024fb5991a12a4114c、安装器及包内 EXE/DLL，通过 --apply-update --update-package 和 --update-target 指向本机 Plugin，--wait-pid 0 返回 UPDATE_COMPLETE|1.4.3。同步插件 .queue/ffmpeg.exe。77 个安装目标、队列副本和更新结果 79 项均核验一致。新入口 DLL 为 70c455aed28b7090893ad668cde430f5bb69767b77f450a4a38cf6c17b0374c6，主程序及队列为 10c4ab35c0505595d58084645d516f5bdc48fcda69c03c9d384d260fc6135161。
- 实机 CLI、队列均返回 1.4.3。ModelMetadataUi 使用本机已安装 DLL 和 6.6.16 的 LakeUI 运行 --dpi、--appearance、--image、--host-runtime，四组通过。144 DPI 的九个开关均 57×30，图片命名与格式框在该测试宽度下为 532 和 531 像素。配置、后端版本与清单摘要、模型 159 个文件和后端代码 615 个文件的路径、大小与时间均未变化。日志和安装清单位于 tmp/local-143-ui-20261226-184441/。未自动打开真实 3FUI 窗口，未覆盖锁定包。工作区未清洁，切换设备前建议提交。

### 2026-12-26 19:15 Codex 模型分组子菜单位置

- 同机继续，读取 AGENTS.md、docs/codex/INDEX.md 和 STATUS.md，复查 Git 状态。本机已安装 DLL 70c455aed28b。用现有 ModelMetadataUi 的独立桌面、150% 缩放及同一组 15 个模型复现：父项 y=930、高 51，子菜单底边恰为 930，左侧还有 3 像素间隙，无法沿父项水平移入。证据为 tmp/menu-143/tooltips-before.log。
- VideoEnhancerPlugin/PluginPanel.vb 复用 LakeUI 的弹窗和项目几何信息，首次展开时及旧窗释放后按实际工作区定位，处理连划分组和向左展开。Pages/PluginPanel.UpscalePage.vb、PluginPanel.ModelImportPage.vb 统一菜单入口，首行对齐，越界时向上调整，按整屏计算子菜单行高，超出最小可读行高时拆为同级分组。未修改宿主菜单。
- cli/tests/ModelMetadataUi/Program.cs、Program.Tooltips.cs 加入真实弹窗回归。原 15 项菜单改后左侧 x=211 与根菜单右边贴合、y=587 至 1368，箭头所在高度落在可选项内。验证两侧、短列表、快速切换、64 个补帧条目的顺序和末项原始 ID、来源列表展开不打开链接。tmp/menu-143 隔离副本执行 dotnet build/publish -c Release。3FUI 6.6.16 的 LakeUI 5.606 通过 tooltips、dpi、appearance、scroll、catalog、image、workbench、host-runtime。用 6.6.11 的 LakeUI 5.602 编译探针、加载相同插件，tooltips、dpi、appearance、image、scroll 均通过。
- test-third-party-package.ps1 188 项通过。源码包与上一界面修正版只差上述 5 个文件，手动包只差入口 DLL 和内嵌 DLL 的 CLI。新 DLL 为 644499988d1dc854f8525c22aab46d1097d29e7bfaa1577d35282e54f33bd220，EXE 为 af94005f4c387ae7204a188b3dacd8e16f37ab8d00175a025d8be91da4dbf788。测试包在 tmp/menu-143/menu-fix/，摘要见 SHA256SUMS.txt。未安装、发布或改动用户配置。工作树未清洁，未暂存或提交。

### 2026-12-26 19:18 Codex 本机安装菜单修正版

- 同机接续。用户要求安装，核对 AGENTS.md、docs/codex/INDEX.md、STATUS.md 和 Git 工作区。宿主、插件及编码任务均已退出。核对菜单修正版手动包 a6325a6d2b4ca29cad03fb898464d66ccd27d79a5f3df17218419f28395337a3 和安装器校验值，确认原 DLL 70c455aed28b、CLI 与队列 10c4ab35c050。将原三个文件备份至 tmp/local-143-menu-20261226-191651/before-menu-fix-1.4.3-ui.zip，逐文件回读通过，归档 SHA-256 为 00ab281fa610ebdf93977e058f45738fd4c6171a89fb5a63a9ecdeeb25f2735e。
- 使用 --apply-update --update-package --update-target --wait-pid 0 更新插件入口与 CLI，返回 UPDATE_COMPLETE|1.4.3。同步插件自有 .queue/ffmpeg.exe。入口 DLL 为 644499988d1dc854f8525c22aab46d1097d29e7bfaa1577d35282e54f33bd220，主程序和队列均为 af94005f4c387ae7204a188b3dacd8e16f37ab8d00175a025d8be91da4dbf788。主程序和队列 --version 均返回 1.4.3。77 个安装包目标、队列副本与更新结果共 79 项复核通过。配置和后端清单摘要以及模型目录 159 个文件和后端代码目录 615 个文件的路径、大小、时间清单不变。
- 用 VIDEOENHANCER_PREVIEW_PLUGIN 指向已安装 DLL，ModelMetadataUi 在隔离环境运行 --tooltips、--dpi、--appearance、--image、--host-runtime 全部通过。144 DPI 下 SPAN 的 15 项子菜单向左和向右均可从父项水平进入，快速切换和 64 项补帧列表末项选择均通过，九个开关均为 57×30。日志与安装清单位于 tmp/local-143-menu-20261226-191651/。没有自动启动用户的 3FUI 窗口。未发布或提交，工作区保留既有 82 个已修改文件和 15 个未跟踪文件。

### 2026-12-26 19:59 Codex 复查实际画面位深并修复 RTX VSR 帧传输

- 同机接续，核对 AGENTS.md、docs/codex/INDEX.md、STATUS.md 和 git status。用户要求排除 NCNN，修复可避免的画面降位，确认 FlashVSR 内部注意力量化不属于本次目标。未修改独立后端、FlashVSR、前端、相邻 RTX 工程或已安装文件。当前 3FUI 主程序与队列仍为 af94005f4c38，入口 DLL 仍为 644499988d1d。
- 用 tmp/audit142/lab/inputs/sample3.mp4 动漫实片的前 5 帧和首帧 PNG，在 tmp/precision-143 下构造两份 RGB16 样例。552960 个分量分别相差 30/65535，FFV1 回读逐位一致，压成 rgb24 或 gbrp 后两份完全相同。受测 CLI、FFmpeg、RTX 组件和 335 个独立后端 Python 文件与本机一致。原菜单版实测 15 组，包括 CUDA FP32/FP16、ONNX 视频和图片、TensorRT DITN、RIFE CUDA 和 TensorRT、GMFSS、GIMM、AnimeSR、BasicVSR++、FlashVSR、同后端和跨后端组合、混合分段。全部能区分低位差异。单补帧只对新生成的四帧计数，五张原帧透传逐位核对。FlashVSR 同输入复跑零差异，配对差异 93.205%。扫描本机同哈希 28 个 ONNX 文件，23 个 FP32、5 个 FP16 输入输出，未发现 8 位量化节点。证据在 results.jsonl、verified.json、onnx-audit.json 和运行日志。以上是代表路径，未遍历所有模型和外部自定义预设。
- cli/Program.cs 将 RTX 通用帧管道与编码像素格式分开。旧版 Main10 输入转 gbrp16le 时 FFREPORT 证实中途为 nv12。修复后 VSR 传 p010le，HDR 传 x2bgr10le。保留 H.264 NVENC 未指定格式时的 8 位导出和显式请求 P010 的错误提示。VSR 和 HDR 共用 scale_cuda 上传逻辑。更新 cli/README.md、cli/tests/rtx_nvenc_regression.py、cli/tests/test_rtx_hdr_controls.py。RVE 常规跨后端中间帧为 gbrp16le，进入 RTX 前使用 10 位 4:2:0。原始 8 位片源、最终编码器或外部滤镜的限制需分别说明。
- 以 10 位 HEVC 动漫样例运行 verify_frame_pipe，原 CLI 在首项复现失败。修正版使用本机组件 17574f13e185 和公开 20261004 组件 690b0801859e，各通过 RGB16、自动 FFV1、默认 H.264 NVENC、指定 8 位 libx264 四项。自动输出 5 帧共 658 个亮度值。另跑 rA/rB 的 10 位低位配对，VSR 转 RGB16、4:4:4 10 位和 4:2:0 10 位均收到 P010，HDR 收到 RGB10。修复前后原 10 位 VSR、HDR 和 CUDA 对照逐像素一致。新版 ONNX 串联 CUDA 补帧也保留低位。另测 VSR 的 scale_cuda、8 位片源、HDR NVENC 直出、拒绝 H.264 P010 均通过。test_rtx_hdr_controls.py 10 项通过，跳过涉及 NCNN 的停止测试。未运行完整发布矩阵。
- 隔离副本 dotnet restore、build -c Release 零警告零错误，dotnet publish 和 release/test-third-party-package.ps1 188 项通过。手动包与上一版仅 DLL 和 CLI 不同。CLI a218fe763c5e7dd65f98bc22fe11a4d9478ceb37846b1615461eca79f6e76b95，DLL c3f47ad25a6d960cc727898365ab73e27f4aa40e52dce886002e16957f60a166。手动包 47a1628052fb38c2dc2963d83e3a442f14b8aa7f952a1b01a448808626e4a211，安装器 653725c92e3a45e075a0e52256fbdb6c97c90c5fe7d6dd45d539808ec9cb9421。源码包对照只差上述四个文件。版本保持 1.4.3，未发布。git diff --check 通过，工作区包含前序改动，未提交。后续如需安装使用本条修正版，切换设备前建议提交。

### 2026-12-26 20:16 Codex 1.4.3 正式构建和发布前核对

- 同机接续。核对 AGENTS.md、INDEX.md、STATUS.md 和 release/发布流程.md。使用本机已启用的代理临时连接 GitHub，git pull --ff-only 已同步，main 与 origin/main 均为 689e9c0135。两个发布账号正常，线上为 1.4.2，未发现已有 v1.4.3 标签。未变更 hosts 或持久代理。整理 release/release-notes.txt，更新版本记录，确认 97 项源码、测试、授权和文档变动，未收录 tmp 或权重。
- 重新通过 GitHub Releases、NuGet 查询最新稳定版并下载。FFF_Project 2026.12.9，FFF.Native API 20，配置 112 字节，快照 v23 / 608 字节。FFF.Player.exe 3b14c14804b89b65f7851a90a5e6077336855e98083db6f27792eb545df5f30c，FFF.Native.dll 5997f633302da5e323cc115a3b64848f903aa63ba964b9460f5e99b1580ddc55，全部 16 个 DLL 与 [runtime.json](../../cli/third-party/fff-native/runtime.json) 一致。LakeUI 5.606.0 包 a137b7a6dc040321d72f4e709a5028287e1ee619d20fd6bcd6240fbb8e9d04f2、编译 DLL 27363b955795315fe5e73d14bdf4995b2d688c0803776b8c9382c2cb67b8a756 与本机还原文件一致。运行要求宿主提供 5.602 及以后的 5.x。
- 在 tmp/precision-143/src 用 build-modelscope-release.ps1 构建，前版发布快照和本机独立 Python 目录逐文件核验 0 新增、0 替换、0 删除，沿用 2026.12.13.2，无独立后端更新。对正式单文件 EXE 解包，核验其中程序集 SHA-256 41af1d75826fe10b65293175b12593cad323887f26d3251ecac8d4a62b6f26fd。31 个内嵌 Python 资源包含本次变动的全部 22 个脚本，逐文件摘要相同，本机 19 项后端匹配条件全部命中。RTX 传帧在 CLI 内修复。正式主程序和手动包内每个文件均与上一轮位深实测构建一致。源码包内 259 个项目文件与工作区一致。正式包摘要见 version/版本迭代记录.md。
- 复测第三方包 188 项、发布门禁 5 项、归档 40 项、下载集成 12 项、后端更新 13 项、通道历史 10 项、下载队列 11 项、组件状态 23 项、下载界面 5 项、动漫片段 FFmpeg 透传 6 项。安装器、Burn 无残留、升级及回滚均通过。正式 DLL 通过 host-runtime、scroll、dpi、appearance、tooltips、image、catalog。组合后端单测 13 项通过，跳过可选的 1120 帧长片，复用前轮专项证据，未重跑全量模型矩阵。git diff --cached --check 通过。下一步原子推送 main 和标签，再发布双源并校验。

### 2026-12-26 20:29 Codex 发布 VideoEnhancer 1.4.3

- git commit、git tag -a 和 git push --atomic 完成。git ls-remote 确认 main、v1.4.3 解引用均为 034adc335e883b4359688a9d3e4d27c559e09ecf。gh release create v1.4.3 --verify-tag --latest 上传正式构建的 5 个附件。[GitHub v1.4.3](https://github.com/maxzrb/VideoEnhancer/releases/tag/v1.4.3) 于本地时间 20:17 发布，gh api releases/latest 确认非草稿、非预发布、发布说明一致，5 项大小和 SHA-256 与冻结清单相同。GitHub 实际下载 5 项全部通过 SHA-256。ZIP 慢速下载改用 HTTP 分段续传，合并后按完整文件重新核对。回读文件在 tmp/release-1.4.3/gh-verify 与 ms-verify。
- 按流程执行两次 modelscope upload --repo_type dataset --no-cache。[ModelScope Releases](https://www.modelscope.cn/datasets/AerithDream/VideoEnhancer-Releases) 版本目录只有三个运行资产，另有根目录 stable.json、README.md 和 release-notes.txt。回读以上 6 项和 [Models 备用 EXE](https://www.modelscope.cn/datasets/AerithDream/VideoEnhancer-Models/resolve/master/Plugin/videoenhancer.exe)，逐个哈希相符。后端原通道 channel.json SHA-256 44e20c1645e107a46dbf2459c6c73d08f0ec5931abc7a7a39e2faa23f40969bc 与前版一致。未上传模型或改动独立运行库。
- 用户询问后端改动。核对 git diff v1.4.2..v1.4.3，cli/embedded-tools 与 cli/third-party/RVE/high-bit-depth/src 共 22 个 Python 文件变动。发布 EXE 内的脚本已按摘要确认。确认本机 2026.12.13.2 后端匹配，隔离运行目录中能核对 20 个渲染脚本，另两个为模型检查与 TensorRT 转换工具。未改动本机安装或执行关机。发行后仅更新 STATUS 和两份版本记录，收尾核对 main 与工作区。
