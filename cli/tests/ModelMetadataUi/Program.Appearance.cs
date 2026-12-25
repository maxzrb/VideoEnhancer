using System.Collections;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;

partial class Program
{
    static void RunAppearanceChecks(Assembly plugin)
    {
        // 检查真实控件的 GPU 外观属性；不显示窗口、不联网加载教程、不启动业务任务。
        var config = Activator.CreateInstance(plugin.GetType("videoenhancer.PluginConfig")!)!;
        using var panel = CreatePreviewPanel(plugin, config);
        var source = (Control)Field(panel, "ModernPanel1");
        var workbench = (Control)Field(panel, "_pageUpscale");
        var tutorial = (Control)Field(panel, "_pageTutorial");
        var nav = (Control)Field(panel, "_tabs");
        var navHeader = (Control)Field(panel, "_navHeader");
        var masterSwitch = (Control)Field(panel, "_switchMaster");
        var masterLabel = (Control)Field(panel, "_lblMaster");
        var masterCaption = Descendants(navHeader)
            .First(control => control.GetType().Name == "LakeTextLabel" &&
                              control.Text == "插件总开关");
        var previewPicture = (Control)Field(panel, "_picPreview");
        var statusLabel = (Control)Field(panel, "_lblStatus");
        var engineCacheButton = (Control)Field(panel, "_btnOpenEngineCache");
        var checkUpdateButton = (Control)Field(panel, "_btnCheckUpdates");
        var exePath = (string)Get(config, "ExePath");
        var shellPage = (Control)Field(panel, "_pageShell");
        var shellWorkbench = (LakeUI.HtmlColorLabel)Field(panel, "_lblShellWorkbench");
        var shellAdd = (Control)Field(panel, "_btnShellAdd");
        var shellWorkbenchCaption = Descendants(shellPage)
            .First(control => control.GetType().Name == "LakeTextLabel" && control.Text == "工作台模型");
        Set(config, "Backend", "cuda");
        Set(config, "Model", "PTH/sample-2x.pth");
        Call(panel, "RefreshShellWorkbenchSummary");
        Call(panel, "OnShellAdd", new object(), EventArgs.Empty);
        var shellModels = (IList)Get(config, "ShellModels");
        Set(config, "Backend", "tensorrt");
        Set(config, "Model", "ONNX/sample-2x.onnx");
        Call(panel, "RefreshShellWorkbenchSummary");
        Call(panel, "OnShellAdd", new object(), EventArgs.Empty);
        Call(panel, "OnShellAdd", new object(), EventArgs.Empty);
        var firstShellModel = shellModels[0]!;
        var secondShellModel = shellModels[1]!;
        Check(panel.GetType().GetField("_cmbShellBackend", Flags) == null &&
              panel.GetType().GetField("_cmbShellModel", Flags) == null &&
              shellAdd.Text == "加入当前工作台模型" &&
              shellWorkbenchCaption.Font.Size > shellWorkbench.Font.Size &&
              Regex.Replace(shellWorkbench.Text, "<[^>]+>", "").Contains("TensorRT · ONNX · sample-2x") &&
              shellModels.Count == 2 &&
              (string)Get(firstShellModel, "Backend") == "cuda" &&
              (string)Get(firstShellModel, "Model") == "PTH/sample-2x.pth" &&
              (string)Get(secondShellModel, "Backend") == "tensorrt" &&
              (string)Get(secondShellModel, "Model") == "ONNX/sample-2x.onnx" &&
              Descendants(shellPage).OfType<LakeUI.HtmlColorLabel>()
                  .Any(label => Regex.Replace(label.Text, "<[^>]+>", "").Contains("删除插件前请先移除右键菜单")) &&
              Descendants(shellPage).OfType<LakeUI.HtmlColorLabel>()
                  .Any(label => label.Text.Contains("注册会写入当前用户注册表")),
            "右键超分复用工作台当前模型，标题字号大于内容并可直接加入不同后端");
        Call(panel, "OnShellClear", new object(), EventArgs.Empty);
        Call(panel, "ClearStatus");
        var allPluginPages = ((Array)Call(panel, "PluginPages")).Cast<Control>().ToArray();
        var navItems = ((IEnumerable)Get(nav, "Items")).Cast<object>().ToArray();
        var uiScale = panel.DeviceDpi / 96f;
        var expectedNavInset = (int)Math.Round(10 * uiScale);
        Check(nav.GetType().FullName == "LakeUI.ModernTabListControl" &&
              Get(nav, "TabSide").ToString() == "Left" &&
              ReferenceEquals(Get(nav, "SearchBoxControl"), navHeader) &&
              (int)Get(nav, "SearchBoxHeight") == 32 &&
              (int)Get(nav, "TabStripWidth") == 196 &&
              new[] { 28, 32 }.Contains((int)Get(nav, "TabItemHeight")) &&
              (int)Get(nav, "TabItemTextPadding") == 10 &&
              new[] { 18, 30 }.Contains((int)Get(nav, "DescriptionItemHeight")) &&
              (Color)Get(nav, "DescriptionForeColor") == Color.CornflowerBlue &&
              (int)Get(nav, "TabItemSpacing") == 0 &&
              (int)Get(nav, "ScrollBarWidth") == 8 &&
              ((Color)Get(nav, "TabStripBackColor")).A == 0 &&
              ReferenceEquals(Get(nav, "BackgroundSource"), source) &&
              source.Padding.Left == expectedNavInset && source.Padding.Top == expectedNavInset &&
              source.Padding.Right == expectedNavInset && source.Padding.Bottom == expectedNavInset,
            "区域导航使用透明左侧纵向选项卡，顶部仅承载主开关控件区");
        Check(navHeader.GetType().FullName == "LakeUI.ModernPanel" &&
              ReferenceEquals(navHeader.Parent, nav) &&
              ((Color)Get(navHeader, "BackColor1")).A == 0 &&
              ReferenceEquals(Get(navHeader, "BackgroundSource"), source) &&
              !Descendants(navHeader).OfType<TextBoxBase>().Any(),
            "纵列顶部控件区保持透明且没有恢复搜索输入框");
        var selectableItems = navItems.Where(item =>
            !(bool)Get(item, "IsSeparator") && !(bool)Get(item, "IsDescription")).ToArray();
        var separatorIndices = navItems.Select((item, index) => new { item, index })
            .Where(pair => (bool)Get(pair.item, "IsSeparator")).Select(pair => pair.index).ToArray();
        var descriptionItems = navItems.Select((item, index) => new { item, index })
            .Where(pair => (bool)Get(pair.item, "IsDescription")).ToArray();
        Check(navItems.Length == 18 &&
              selectableItems.Length == 11 &&
              separatorIndices.SequenceEqual(new[] { 4, 9, 14 }) &&
              descriptionItems.Select(pair => pair.index).SequenceEqual(new[] { 0, 5, 10, 15 }) &&
              descriptionItems.Select(pair => (string)Get(pair.item, "Text"))
                  .SequenceEqual(new[] { "超分工作台", "媒体处理", "模型管理", "扩展工具" }) &&
              selectableItems.Take(3).Select(item => (string)Get(item, "Text"))
                  .SequenceEqual(new[] { "超分参数", "补帧参数", "HDR 映射" }) &&
              (string)Get(selectableItems[3], "Text") == "实时预览" &&
              selectableItems.All(item => (string)Get(item, "Text") is not ("工作台总览" or "处理程序")),
            "纵列恢复四组蓝色标题和三条模块分界线，工作台三页与其他功能分组清楚");
        var workbenchPages = new[]
        {
            ("_tabIndexUpscale", "_pageUpscale", "超分引擎"),
            ("_tabIndexInterpolation", "_pageInterpolation", "补帧引擎"),
            ("_tabIndexHdr", "_pageHdr", "HDR 映射")
        };
        var allModulePages = new[]
        {
            ("_tabIndexUpscale", "_pageUpscale"),
            ("_tabIndexInterpolation", "_pageInterpolation"),
            ("_tabIndexHdr", "_pageHdr"),
            ("_tabIndexPreview", "_pagePreview"),
            ("_tabIndexImage", "_pageImage"),
            ("_tabIndexSegmented", "_pageSegmented"),
            ("_tabIndexDownloader", "_pageDownloader"),
            ("_tabIndexConverter", "_pageConverter"),
            ("_tabIndexImporter", "_pageImporter"),
            ("_tabIndexShell", "_pageShell")
        };
        Check(panel.GetType().GetField("_pageWorkbenchOverview", Flags) == null &&
              panel.GetType().GetField("_tabIndexWorkbenchOverview", Flags) == null &&
              panel.GetType().GetField("_lblExe", Flags) == null,
            "总览页、处理程序占位页和独立路径控件均已从面板结构移除");
        var masterState = (string)Get(masterLabel, "Text");
        var programMissing = !File.Exists(exePath);
        var idleStatus = (string)Get(statusLabel, "Text");
        Check(((string)Get(masterLabel, "ToolTipText")).Contains(exePath) &&
              string.IsNullOrEmpty((string)Get(statusLabel, "ToolTipText")) &&
              (programMissing
                  ? idleStatus.Contains("处理程序缺失") && idleStatus.Contains(exePath)
                  : idleStatus.Contains("就绪") && !idleStatus.Contains(exePath)) &&
              new[] { "已启用", "已关闭", "程序缺失" }.Any(masterState.Contains),
            "处理程序状态进入顶部主开关，完整路径由悬停提示承载，状态栏空闲时只显示就绪");
        var sampleExe = Path.Combine(Path.GetTempPath(), "VideoEnhancer", "videoenhancer.exe");
        var expectedEngineCache = Path.Combine(Path.GetDirectoryName(sampleExe)!,
            "models", "Engine-Cache");
        Check(engineCacheButton.Text == "打开引擎缓存" &&
              ReferenceEquals(engineCacheButton.Parent, checkUpdateButton.Parent) &&
              engineCacheButton.Left < checkUpdateButton.Left &&
              Math.Abs(engineCacheButton.Top + engineCacheButton.Height / 2 -
                       (checkUpdateButton.Top + checkUpdateButton.Height / 2)) <= 1 &&
              (string)Call(panel, "ResolveEngineCacheFolder", sampleExe) == expectedEngineCache,
            "状态栏在检查更新左侧提供打开引擎缓存按钮并解析 models\\Engine-Cache");
        var layoutRoot = Path.Combine(Path.GetTempPath(), "VideoEnhancer", "engine-cache-layout");
        VideoEnhancer.EngineCacheLayout.Ensure(layoutRoot);
        var autoCache = VideoEnhancer.EngineCacheLayout.TensorRtAuto(layoutRoot);
        var personalizedCache = VideoEnhancer.EngineCacheLayout.TensorRtPersonalized(layoutRoot);
        var rifeCache = VideoEnhancer.EngineCacheLayout.Rife(layoutRoot);
        var rifeModel = Path.Combine(layoutRoot, "Frame-Interpolation", "RIFE", "rife4.25.pkl");
        var rifeModelCache = VideoEnhancer.EngineCacheLayout.RifeModel(rifeModel, layoutRoot);
        Check(Directory.Exists(autoCache) && Directory.Exists(personalizedCache) &&
              Directory.Exists(rifeCache) && File.Exists(Path.Combine(layoutRoot, "Engine-Cache", "README.txt")) &&
              autoCache.EndsWith(Path.Combine("Engine-Cache", "TensorRT-Auto"), StringComparison.OrdinalIgnoreCase) &&
              personalizedCache.EndsWith(Path.Combine("Engine-Cache", "TensorRT-Personalized"), StringComparison.OrdinalIgnoreCase) &&
              rifeCache.EndsWith(Path.Combine("Engine-Cache", "RIFE"), StringComparison.OrdinalIgnoreCase) &&
              rifeModelCache.StartsWith(rifeCache + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) &&
              Path.GetFileName(rifeModelCache).StartsWith("rife4.25__", StringComparison.Ordinal) &&
              !Directory.Exists(Path.Combine(layoutRoot, "TensorRT-Cache")),
            "引擎缓存统一到 Engine-Cache 三分区，RIFE 按模型建立稳定子目录");
        Check(previewPicture.BackColor == Color.Black &&
              (Color)Get(previewPicture, "BackColor1") == Color.Black &&
              Get(previewPicture, "BackgroundSource") == null &&
              previewPicture.Parent != null &&
              (Color)Get(previewPicture.Parent, "BackColor1") == Color.Black,
            "实时预览播放区使用黑色不透明衬底");
        Set(nav, "SelectedIndex", (int)Field(panel, "_tabIndexSegmented"));
        ArrangeTree(panel);
        var segmentCombo = (LakeUI.ModernComboBox)Field(panel, "_cmbSegmentVideo");
        var segmentRefresh = (Control)Field(panel, "_btnSegmentRefresh");
        var segmentPage = (Control)Field(panel, "_pageSegmented");
        var segmentHeading = Descendants(segmentPage).OfType<LakeUI.HtmlColorLabel>()
            .First(label => label.Text.Contains("分段超分设置"));
        Check(segmentCombo.PrefixText == "准备文件" &&
              segmentCombo.WaterText.Contains("3FUI「准备文件」") &&
              segmentRefresh.Text == "刷新准备文件" &&
              Regex.Replace(segmentHeading.Text, "<[^>]+>", "").Contains("3FUI「准备文件」"),
            "分段超分明确标注视频来源为 3FUI 准备文件页");
        Check(!allPluginPages.SelectMany(Descendants).OfType<LakeUI.HtmlColorLabel>()
                .Where(label => label.Text.Contains("font-size:13; color:Silver"))
                .Select(label => Regex.Replace(label.Text, "<[^>]+>", "").TrimEnd())
                .Any(text => text.EndsWith("。")),
            "分组说明末尾不显示句号");
        foreach (var (tabField, pageField, heading) in workbenchPages)
        {
            Set(nav, "SelectedIndex", (int)Field(panel, tabField));
            ArrangeTree(panel);
            var page = (Control)Field(panel, pageField);
            var sectionHeadingCount = Descendants(page).OfType<LakeUI.HtmlColorLabel>()
                .Count(label => label.Text.Contains("font-size:13; color:Silver"));
            Check(page.Visible &&
                  page.GetType().FullName == "LakeUI.ModernPanel" &&
                  Get(page, "ScrollBarMode").ToString() == "None" &&
                  !(bool)Get(page, "AutoScroll") &&
                  Descendants(page).OfType<LakeUI.HtmlColorLabel>().Any(label => label.Text.Contains(heading)) &&
                  sectionHeadingCount >= 2 && sectionHeadingCount <= 3,
                $"{heading}取消重复页面标题并合并为首个分组标题");
        }
        Set(nav, "SelectedIndex", (int)Field(panel, "_tabIndexUpscale"));
        ArrangeTree(panel);
        var backendCombo = (LakeUI.ModernComboBox)Field(panel, "_cmbBackend");
        Check(backendCombo.PrefixText == "推理后端" &&
              backendCombo.PrefixForeColor == Color.Orange &&
              ((LakeUI.ModernComboBox)Field(panel, "_cmbModel")).PrefixForeColor == Color.Orange &&
              ((LakeUI.ModernComboBox)Field(panel, "_cmbTileSize")).PrefixForeColor == Color.YellowGreen &&
              ((LakeUI.ModernComboBox)Field(panel, "_cmbOutputScale")).PrefixForeColor == Color.YellowGreen &&
              ((LakeUI.ModernComboBox)Field(panel, "_cmbInterpBackend")).PrefixForeColor == Color.MediumPurple &&
              ((LakeUI.ModernComboBox)Field(panel, "_cmbSceneThreshold")).PrefixForeColor == Color.MediumPurple &&
              ((LakeUI.ModernComboBox)Field(panel, "_cmbRtxHdrMode")).PrefixForeColor == Color.Violet,
            "参数名沿用 3FUI 的 Orange/YellowGreen/MediumPurple/Violet 前缀色");
        var hdrFastModeSwitch = (LakeUI.BooleanSwitch)Field(panel, "_switchRtxHdrFastMode");
        var hdrFastModeLabel = (LakeUI.HtmlColorLabel)Field(panel, "_lblRtxHdrFastMode");
        var hdrRequirementLabel = Descendants(panel).OfType<LakeUI.HtmlColorLabel>()
            .Single(label => label.Text == "需要 RTX 20 系及以上显卡");
        Check(hdrFastModeSwitch.Parent == hdrRequirementLabel.Parent &&
              hdrFastModeLabel.Left >= hdrRequirementLabel.Right &&
              hdrFastModeSwitch.Left > hdrFastModeLabel.Left,
            "RTX HDR 快速模式位于显卡要求文字右侧并沿用标准开关行");
        Check(!hdrFastModeSwitch.Checked &&
              hdrFastModeLabel.InfoIconPosition == LakeUI.HtmlColorLabel.InfoIconPositionEnum.End &&
              hdrFastModeLabel.ToolTipText.Contains("HEVC NVENC 或 AV1 NVENC") &&
              hdrFastModeLabel.ToolTipText.Contains("自动回退当前通用帧管道"),
            "RTX HDR 快速模式默认关闭，条件由带圈感叹号悬停说明");
        var layouts = Descendants(panel).OfType<LakeUI.ModernPanel>()
            .Where(control => control.GetType().Name is "ModernGridPanel" or "ModernHorizontalPanel").ToArray();
        Check(layouts.Length > 0 && layouts.All(control => control.TransparentRenderMode ==
            LakeUI.ModernPanel.TransparentRenderModeEnum.SkipWhenFullyTransparent), "纯布局容器启用原生透明免绘制模式");
        var transparentLayout = layouts.First(control => control.IsTransparentNoRenderActive);
        var layoutBackground = transparentLayout.BackColor1;
        transparentLayout.BackColor1 = Color.FromArgb(32, 48, 64);
        Check(!transparentLayout.IsTransparentNoRenderActive, "布局容器增加底色时自动恢复绘制");
        transparentLayout.BackColor1 = layoutBackground;
        Check(transparentLayout.IsTransparentNoRenderActive, "布局容器恢复透明后重新免绘制");
        Check(((LakeUI.ModernPanel)source).TransparentRenderMode == LakeUI.ModernPanel.TransparentRenderModeEnum.Normal &&
            ((LakeUI.ModernPanel)workbench).TransparentRenderMode == LakeUI.ModernPanel.TransparentRenderModeEnum.Normal,
            "宿主背景根节点和滚动面板保留自身呈现");
        var surface = Color.FromArgb(40, 220, 220, 220);
        var darkSurface = Color.FromArgb(40, 0, 0, 0);
        var separator = Color.FromArgb(80, 220, 220, 220);
        var thumb = Color.FromArgb(80, 220, 220, 220);
        var hoverThumb = Color.FromArgb(120, 220, 220, 220);
        var workbenchRow = backendCombo.Parent!;
        var markdown = "# 透明背景教程\n\n普通正文与 **粗体**、`inline code`。\n\n" +
            "[链接](https://example.invalid/tutorial)\n\n```vb\nDim scale = 2\n```\n\n" +
            "| 模型 | 倍率 |\n| --- | --- |\n| 示例 | 2x |\n\n> 引用\n\n---\n";
        var lists = new[] { ("_downloadList", 4), ("_importModelList", 6), ("_shellModelList", 3) };

        foreach (var dpi in new[] { 96, 120, 144, 192 })
        {
            var scale = dpi / 96f;
            var ratio = scale / LayoutScale(workbenchRow).Width;
            panel.Scale(new SizeF(ratio, ratio));
            panel.Size = new Size(Pixels(1280, scale), Pixels(820, scale));
            ArrangeTree(panel);
            var currentIdleStatus = (string)Get(statusLabel, "Text");
            Check(((string)Get(masterLabel, "ToolTipText")).Contains(exePath) &&
                  string.IsNullOrEmpty((string)Get(statusLabel, "ToolTipText")) &&
                  (File.Exists(exePath)
                      ? currentIdleStatus.Contains("就绪") && !currentIdleStatus.Contains(exePath)
                      : currentIdleStatus.Contains("处理程序缺失") && currentIdleStatus.Contains(exePath)),
                $"{dpi} DPI 路径仅保留在悬停提示，状态栏空闲时不重复显示处理程序就绪");
            if (Math.Abs(scale - panel.DeviceDpi / 96f) < 0.01f)
            {
                var nativeNavScale = panel.DeviceDpi / 96f;
                var masterLabelPreferred = ((LakeUI.HtmlColorLabel)masterLabel).GetPreferredSizeForText(
                    ((LakeUI.HtmlColorLabel)masterLabel).Text, new Size(masterLabel.Width, int.MaxValue));
                var originalMasterText = ((LakeUI.HtmlColorLabel)masterLabel).Text;
                var masterCaptionTextWidth = TextRenderer.MeasureText(
                    masterCaption.Text, masterCaption.Font, Size.Empty, TextFormatFlags.NoPadding).Width;
                var stateWidthMismatches = new List<string>();
                foreach (var state in new[]
                         {
                             "<font color=#3FCD87><b>已启用</b></font>",
                             "<font color=#888888><b>已关闭</b></font>",
                             "<font color=#F4707A><b>程序缺失</b></font>"
                         })
                {
                    ((LakeUI.HtmlColorLabel)masterLabel).Text = state;
                    var stateWidth = ((LakeUI.HtmlColorLabel)masterLabel).GetPreferredSizeForText(
                        state, new Size(masterLabel.Width, int.MaxValue)).Width;
                    if (stateWidth > masterLabel.Width + 1)
                        stateWidthMismatches.Add($"{state}={stateWidth}>{masterLabel.Width}");
                }
                ((LakeUI.HtmlColorLabel)masterLabel).Text = originalMasterText;
                Check(navHeader.Height == Pixels(32, nativeNavScale) &&
                      masterSwitch.Size == new Size(Pixels(38, nativeNavScale), Pixels(20, nativeNavScale)) &&
                      masterSwitch.Bottom <= navHeader.ClientSize.Height &&
                      masterCaption.Width >= masterCaptionTextWidth + Pixels(2, nativeNavScale) &&
                      masterSwitch.Left - (masterCaption.Left + masterCaptionTextWidth) >= Pixels(5, nativeNavScale) &&
                      masterSwitch.Left - (masterCaption.Left + masterCaptionTextWidth) <= Pixels(7, nativeNavScale) &&
                      masterLabel.Left - masterSwitch.Right >= Pixels(5, nativeNavScale) &&
                      masterLabel.Left - masterSwitch.Right <= Pixels(7, nativeNavScale) &&
                      stateWidthMismatches.Count == 0 &&
                      LabelContentFits(masterLabel) &&
                      ((LakeUI.HtmlColorLabel)masterLabel).GetPreferredSizeForText(
                          ((LakeUI.HtmlColorLabel)masterLabel).Text,
                          new Size(masterLabel.Width, int.MaxValue)).Width <= masterLabel.Width + 1,
                    $"{dpi} DPI 纵列顶部主开关保持紧凑且状态文字不裁切: " +
                    $"header={navHeader.Bounds}, switch={masterSwitch.Bounds}, label={masterLabel.Bounds}, " +
                    $"labelPreferred={masterLabelPreferred}, stateMismatches={string.Join(",", stateWidthMismatches)}");
            }
            foreach (var (name, columnCount) in lists)
            {
                var list = (Control)Field(panel, name);
                Check(list.BackColor.A == 0 && (Color)Get(list, "BackgroundColor") == surface &&
                    ReferenceEquals(Get(list, "BackgroundSource"), source), $"{dpi} DPI {name} 使用原生半透明列表底色与宿主背景源");
                Check(((Color)Get(list, "HeaderBackColor")).A == 0 && (Color)Get(list, "HeaderBorderColor") == surface &&
                    (int)Get(list, "HeaderBorderWidth") == 2, $"{dpi} DPI {name} 表头和分隔线适配透明背景");
                Check((int)Get(list, "BorderSize") == 0 && (int)Get(list, "BorderRadius") == 10 &&
                    (int)Get(list, "ItemCornerRadius") == 10, $"{dpi} DPI {name} 采用准备文件页的圆角而无不透明外框");
                Check((Color)Get(list, "GroupBackColor") == darkSurface && (Color)Get(list, "GroupBorderColor") == surface &&
                    ((Color)Get(list, "ItemHoverBackColor")).A < 255 && (Color)Get(list, "ItemSelectedBackColor") == surface,
                    $"{dpi} DPI {name} 分组、悬停与选中状态保留背景穿透");
                Check((Color)Get(list, "ScrollBarTrackColor") == surface && (Color)Get(list, "ScrollBarThumbColor") == thumb &&
                    (Color)Get(list, "ScrollBarThumbHoverColor") == hoverThumb, $"{dpi} DPI {name} 滚动条使用半透明颜色");
                Check(((IList)Get(list, "Columns")).Count == columnCount && (int)Get(list, "HeaderHeight") == 30 &&
                    !(bool)Get(list, "MultiSelect") && !(bool)Get(list, "AllowDragReorder"),
                    $"{dpi} DPI {name} 保持列定义、紧凑表头高度和原有选择方式");
            }
            Check(Get(workbench, "ScrollBarMode").ToString() == "None" &&
                !(bool)Get(workbench, "AutoScroll"),
                $"{dpi} DPI 工作台不启用内容滚动");

            using var viewer = (Control)Call(panel, "CreateMarkdownViewer", markdown);
            tutorial.Controls.Add(viewer);
            Check(viewer.GetType().BaseType!.FullName == "LakeUI.MarkdownViewerCore" &&
                viewer.BackColor.A == 0 && (Color)Get(viewer, "BackColor1") == darkSurface &&
                ReferenceEquals(Get(viewer, "BackgroundSource"), source),
                $"{dpi} DPI 教程使用 Agent 相同渲染内核与半透明 GPU 底色");
            Check((Color)Get(viewer, "InlineCodeBackColor") == Color.FromArgb(120, 0, 0, 0) &&
                (Color)Get(viewer, "CodeBlockBackColor") == Color.FromArgb(120, 0, 0, 0),
                $"{dpi} DPI 教程行内代码与代码块采用 Agent 的半透明默认样式");
            Check((Color)Get(viewer, "TableHeaderBackColor") == surface && (Color)Get(viewer, "TableBorderColor") == separator &&
                (Color)Get(viewer, "HeadingSeparatorColor") == separator && (Color)Get(viewer, "HorizontalRuleColor") == separator,
                $"{dpi} DPI 教程表格、标题分隔线和水平线适配透明背景");
            Check((Color)Get(viewer, "ScrollBarTrackColor") == surface && (Color)Get(viewer, "ScrollBarColor") == thumb &&
                (Color)Get(viewer, "ScrollBarHoverColor") == hoverThumb && (Color)Get(viewer, "SelectionColor") == surface,
                $"{dpi} DPI 教程滚动条和文本选区保持半透明");
            Check(viewer.Text == markdown, $"{dpi} DPI 教程源文保留正文、链接、代码与表格");
            var reloaded = markdown + "\n**重新加载教程**";
            Call(viewer, "SetMarkdownImmediate", reloaded, false, false, false);
            Check(viewer.Text == reloaded && (Color)Get(viewer, "BackColor1") == darkSurface &&
                (Color)Get(viewer, "TableHeaderBackColor") == surface, $"{dpi} DPI 重载 Markdown 不恢复不透明默认样式");
            Check((int)Get(Field(panel, "_markdownReady"), "Count") == 0,
                $"{dpi} DPI 外观检查不触发在线教程加载或修改惰性页签状态");
        }
        var clippedButtons = new List<string>();
        foreach (var (tabField, pageField) in allModulePages)
        {
            Set(nav, "SelectedIndex", (int)Field(panel, tabField));
            ArrangeTree(panel);
            ArrangeTree(panel);
            var page = (Control)Field(panel, pageField);
            if (pageField == "_pageDownloader")
            {
                var refreshButton = (Control)Field(panel, "_btnRefreshDownloads");
                var downloadButton = (Control)Field(panel, "_btnDownloadPluginUpdate");
                Check(downloadButton.Left - refreshButton.Right >= Pixels(8, uiScale),
                    "模型下载页刷新与下载按钮之间保留独立间距");
            }
            foreach (var button in Descendants(page).OfType<LakeUI.ModernButton>().Where(OwnVisible))
            {
                if (string.IsNullOrWhiteSpace(button.Text) || button.Text.Contains('\n')) continue;
                var measured = TextRenderer.MeasureText(button.Text, button.Font, Size.Empty,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;
                if (measured + Pixels(12, uiScale) > button.ClientSize.Width)
                    clippedButtons.Add($"{pageField}:{button.Text}={button.Width}<{measured}");
            }
        }
        Check(clippedButtons.Count == 0,
            "十个模块的按钮文字均完整显示: " + string.Join(" | ", clippedButtons));
        Set(nav, "SelectedIndex", (int)Field(panel, "_tabIndexUpscale"));
        ArrangeTree(panel);
        Set(config, "Enabled", true);
        Set(config, "Backend", "basicvsrpp");
        Set(config, "UpscaleEnabled", true);
        Set(config, "InterpEnabled", false);
        Call(panel, "SyncInterpSwitchFromConfig");
        var interpolationSwitch = (Control)Field(panel, "_switchInterp");
        var upscaleSwitch = (Control)Field(panel, "_switchUpscale");
        var confirmField = panel.GetType().GetField("_basicVsrConflictConfirm", Flags)!;
        var prompts = new List<string>();
        confirmField.SetValue(panel, new Func<string, bool>(prompt => { prompts.Add(prompt); return false; }));
        var interpCancelled = Convert.ToInt32(Call(panel, "ResolveBasicVsrInterpConflict", true));
        Check(interpCancelled == 2 && (bool)Get(interpolationSwitch, "Enabled") &&
              (bool)Get(config, "UpscaleEnabled") && !(bool)Get(config, "InterpEnabled") &&
              prompts[^1].Contains("关闭「视频超分」") && prompts[^1].Contains("补帧"),
            "BasicVSR++ 开启补帧时弹出阻塞确认；取消后视频超分保持开启");
        confirmField.SetValue(panel, new Func<string, bool>(_ => true));
        var interpConfirmed = Convert.ToInt32(Call(panel, "ResolveBasicVsrInterpConflict", true));
        Check(interpConfirmed == 1 && !(bool)Get(config, "UpscaleEnabled") &&
              !(bool)Get(upscaleSwitch, "Checked"),
            "确认关闭视频超分后补帧才继续启用");
        Set(config, "UpscaleEnabled", false);
        Set(config, "InterpEnabled", true);
        Call(panel, "SyncInterpSwitchFromConfig");
        confirmField.SetValue(panel, new Func<string, bool>(_ => false));
        var upscaleCancelled = Convert.ToInt32(Call(panel, "ResolveBasicVsrUpscaleConflict", true));
        Check(upscaleCancelled == 2 && !(bool)Get(config, "UpscaleEnabled") &&
              (bool)Get(config, "InterpEnabled"),
            "BasicVSR++ 开启视频超分时取消确认，补帧保持开启");
        confirmField.SetValue(panel, new Func<string, bool>(_ => true));
        var upscaleConfirmed = Convert.ToInt32(Call(panel, "ResolveBasicVsrUpscaleConflict", true));
        Check(upscaleConfirmed == 1 && !(bool)Get(config, "InterpEnabled") &&
              !(bool)Get(interpolationSwitch, "Checked"),
            "确认关闭补帧后视频超分才继续启用");
        Set(config, "Enabled", false);
        Set(config, "Backend", "ncnn");
        Set(config, "UpscaleEnabled", false);
        Set(config, "InterpEnabled", false);
        Call(panel, "SyncInterpSwitchFromConfig");
        Console.WriteLine("TRANSPARENT_APPEARANCE_TESTS_PASS|96|120|144|192|transparent-vertical-nav|top-master-switch|blue-nav-titles|group-dividers|narrower-nav|three-workbench-pages|merged-page-headings|path-tooltip-only|basicvsr-confirm|button-text-fit|page-insets|module-field-rows|responsive-module-pages|native-pages|no-workbench-scroll|reference-prefix|three-lists|tutorial-markdown|no-network");
    }
}
