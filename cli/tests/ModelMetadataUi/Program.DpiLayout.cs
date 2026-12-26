using System.Collections;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;

partial class Program
{
    static IEnumerable<Control> Descendants(Control parent)
    {
        yield return parent;
        foreach (Control child in parent.Controls)
            foreach (var descendant in Descendants(child)) yield return descendant;
    }

    static void ArrangeTree(Control parent)
    {
        parent.PerformLayout();
        foreach (Control child in parent.Controls) ArrangeTree(child);
    }

    static SizeF LayoutScale(object control) => (SizeF)Get(control, "LayoutScale");
    static int Pixels(int value, float scale) => (int)Math.Round(value * (double)scale);
    static bool OwnVisible(Control control) =>
        (bool)typeof(Control).GetMethod("GetState", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(control, new object[] { 2 })!;

    static int MeasureComboRequiredWidth(LakeUI.ModernComboBox combo)
    {
        var prefixWidth = string.IsNullOrEmpty(combo.PrefixText)
            ? 0
            : TextRenderer.MeasureText(combo.PrefixText, combo.Font, Size.Empty, TextFormatFlags.NoPadding).Width;
        var optionWidth = ((IEnumerable)Get(combo, "Items")).Cast<object>()
            .Select(item => item?.ToString() ?? "")
            .Append((string)Get(combo, "WaterText"))
            .Where(text => !string.IsNullOrEmpty(text))
            .Select(text => TextRenderer.MeasureText(text, combo.Font, Size.Empty, TextFormatFlags.NoPadding).Width)
            .DefaultIfEmpty(0)
            .Max();
        return combo.Padding.Left + prefixWidth + (int)Get(combo, "PrefixGap") + optionWidth +
               combo.Height + combo.Padding.Right + 8;
    }

    static bool LabelContentFits(Control label)
    {
        if (label is not LakeUI.HtmlColorLabel htmlLabel ||
            string.IsNullOrWhiteSpace(htmlLabel.Text) || label.Width <= 0 || label.Height <= 0)
            return true;
        var preferred = htmlLabel.GetPreferredSizeForText(htmlLabel.Text, new Size(label.Width, int.MaxValue));
        return preferred.Height <= label.Height + 1;
    }

    static UserControl CreatePreviewPanel(Assembly plugin, object config)
    {
        // 按宿主顺序先载入 LakeUI，再通过插件入口创建面板。
        Assembly.Load("LakeUI");
        return (UserControl)SharedCall(plugin.GetType("videoenhancer.Entry")!, "CreatePanel", config, true);
    }

    static UserControl CreateLayoutPanel(Assembly plugin)
    {
        var config = Activator.CreateInstance(plugin.GetType("videoenhancer.PluginConfig")!)!;
        var videoConfig = Activator.CreateInstance(plugin.GetType("videoenhancer.SegmentedVideoConfig")!)!;
        Set(videoConfig, "Path", "dpi-layout-test.mp4");
        Set(videoConfig, "BoundaryMode", "frames");
        Set(videoConfig, "FrameCount", 200L);
        var segment = Activator.CreateInstance(plugin.GetType("videoenhancer.SegmentedUpscaleRange")!)!;
        Set(segment, "Start", 1L);
        Set(segment, "End", 100L);
        ((IList)Get(videoConfig, "Segments")).Add(segment);
        var secondSegment = Activator.CreateInstance(plugin.GetType("videoenhancer.SegmentedUpscaleRange")!)!;
        Set(secondSegment, "Start", 101L);
        Set(secondSegment, "End", 200L);
        ((IList)Get(videoConfig, "Segments")).Add(secondSegment);
        ((IList)Get(config, "SegmentedVideos")).Add(videoConfig);
        var panel = CreatePreviewPanel(plugin, config);
        var modelItems = (IList)Get(Field(panel, "_cmbModel"), "Items");
        if (!modelItems.Cast<object>().Any(item => item?.ToString() == "realesr-animevideov3"))
            modelItems.Add("realesr-animevideov3");
        panel.GetType().GetField("_segmentSync", Flags)!.SetValue(panel, true);
        ((IList)Field(panel, "_segmentVideoPaths")).Add("dpi-layout-test.mp4");
        var videoCombo = Field(panel, "_cmbSegmentVideo");
        ((IList)Get(videoCombo, "Items")).Add("DPI 测试视频");
        Set(videoCombo, "SelectedIndex", 0);
        panel.GetType().GetField("_segmentSync", Flags)!.SetValue(panel, false);
        return panel;
    }

    static void RunHostScaleChecks(Assembly plugin, PropertyInfo zoom)
    {
        // 模拟先启动宿主、设置放大倍率，再加载插件并逐页访问。
        var original = (float)zoom.GetValue(null)!;
        try
        {
            zoom.SetValue(null, 1.25f);
            using var host = new Form { AutoScaleMode = AutoScaleMode.None };
            _ = host.Handle;
            using var panel = CreateLayoutPanel(plugin);
            host.Controls.Add(panel);
            _ = panel.Handle;
            var tabs = (Control)Field(panel, "_tabs");
            _ = tabs.Handle;
            var pages = new[] { "Upscale", "Interpolation", "Hdr", "Preview", "Image", "Segmented",
                                "Downloader", "Converter", "Importer", "Shell", "Tutorial" };
            var header = (Control)Field(panel, "_navHeader");
            var footer = (Control)Field(panel, "_statusSection");
            foreach (float ratio in new[] { 1.25f, 1f, 1.5f, 1.75f, 2f, 1.25f })
            {
                zoom.SetValue(null, ratio);
                var scale = panel.DeviceDpi / 96f * ratio;
                host.ClientSize = new Size(Pixels(980, scale), Pixels(620, scale));
                var switches = new HashSet<Control>();
                foreach (var name in pages)
                {
                    Set(tabs, "SelectedIndex", Field(panel, "_tabIndex" + name));
                    Application.DoEvents();
                    ArrangeTree(host);
                    var page = (Control)Field(panel, "_page" + name);
                    if (!tabs.Contains(page)) throw new Exception($"没有切换到 {name}");
                    if (name != "Tutorial" && (Math.Abs(page.Padding.Left - Pixels(20, scale)) > 1 ||
                        Math.Abs(page.Padding.Top - Pixels(8, scale)) > 1))
                        throw new Exception($"{name} 倍率 {ratio} 页边距异常 {page.Padding}");
                    if (name == "Segmented")
                    {
                        Call(panel, "RenderSegmentRows");
                        var rows = (Control)Field(panel, "_segmentRowsPanel");
                        ArrangeTree(rows);
                        var row = rows.Controls[0];
                        Check(Math.Abs(row.Height - Pixels(36, scale)) <= 1 &&
                              Math.Abs(row.Width - Math.Max(Pixels(720, scale), rows.ClientSize.Width - Pixels(24, scale))) <= 1,
                              $"倍率 {ratio} 动态分段行仅缩放一次 {row.Bounds}");
                    }
                    // 隐藏窗体不会自动创建子句柄。按父子顺序创建，覆盖首次切页后的实际大小和命中区域。
                    var roots = new[] { header, page, footer };
                    foreach (var root in roots)
                        foreach (var child in Descendants(root).ToArray()) _ = child.Handle;
                    ArrangeTree(host);
                    var editors = roots.SelectMany(root => Descendants(root).Where(c =>
                    {
                        if (c is not (LakeUI.BooleanSwitch or LakeUI.ModernButton or LakeUI.ModernComboBox or LakeUI.ModernTextBox))
                            return false;
                        for (var p = c; p != root; p = p.Parent!) if (!OwnVisible(p)) return false;
                        return true;
                    })).ToArray();
                    if (name == "Image")
                    {
                        var suffix = (Control)Field(panel, "_cmbImageSuffix");
                        var format = (Control)Field(panel, "_cmbImageFormat");
                        Check(suffix.Parent == format.Parent && Math.Abs(suffix.Width - format.Width) <= 1 &&
                              suffix.Left == 0 && format.Right == format.Parent!.ClientSize.Width &&
                              format.Left - suffix.Right == Pixels(10, scale),
                              $"倍率 {ratio} 命名方式和输出格式等宽并排：{suffix.Bounds}、{format.Bounds}");
                    }
                    foreach (var c in editors)
                    {
                        var parent = c.Parent!;
                        if (c is LakeUI.BooleanSwitch)
                        {
                            switches.Add(c);
                            var expected = new Size(Pixels(38, scale), Pixels(20, scale));
                            if (c.Size != expected)
                                throw new Exception($"{name} 倍率 {ratio} 开关尺寸异常：{c.Bounds}，预期 {expected}");
                        }
                        if (parent.GetChildAtPoint(new Point(c.Left + c.Width / 2, c.Top + c.Height / 2)) != c)
                            throw new Exception($"{name} 倍率 {ratio} 点击中心未命中 {c.GetType().Name} {c.Text} {c.Bounds}");
                        if (c.Left < -1 || c.Top < -1 || c.Right > parent.ClientSize.Width + 1 ||
                            c.Bottom > parent.ClientSize.Height + 1 ||
                            editors.Any(other => other != c && other.Parent == parent && other.Bounds.IntersectsWith(c.Bounds)))
                            throw new Exception($"{name} 倍率 {ratio} 控件裁切或重叠 {c.Text} {c.Bounds} 容器 {parent.ClientSize}");
                    }
                }
                Check(switches.Count == 9, $"首次加载和切页检查通过，11 页，{switches.Count} 个开关，倍率 {ratio}");
            }
        }
        finally { zoom.SetValue(null, original); }
    }

    static void RunDpiLayoutChecks(Assembly plugin)
    {
        // 在实际 WinForms 控件树上执行框架缩放；不改系统 DPI，也不启动宿主或后台任务。
        using var panel = CreateLayoutPanel(plugin);
        Check(panel.AutoScaleMode == AutoScaleMode.Dpi, "插件启用 DPI 自动缩放");
        using var host = new Form { AutoScaleMode = AutoScaleMode.None, ClientSize = new Size(1280, 1000) };
        host.Controls.Add(panel);
        ArrangeTree(host);
        var tabs = Field(panel, "_tabs");
        var navHeader = (Control)Field(panel, "_navHeader");
        var masterSwitch = (Control)Field(panel, "_switchMaster");
        var masterLabel = (Control)Field(panel, "_lblMaster");
        var statusLabel = (Control)Field(panel, "_lblStatus");
        var exePath = (string)Get(Field(panel, "_config"), "ExePath");
        var navItems = ((IEnumerable)Get(tabs, "Items")).Cast<object>().ToArray();
        var selectableIndices = navItems.Select((item, index) => new { item, index })
            .Where(pair => !(bool)Get(pair.item, "IsSeparator") && !(bool)Get(pair.item, "IsDescription"))
            .Select(pair => pair.index).ToArray();
        var workbenchPages = new[]
        {
            ("_tabIndexUpscale", "_pageUpscale"),
            ("_tabIndexInterpolation", "_pageInterpolation"),
            ("_tabIndexHdr", "_pageHdr")
        };
        var descriptionIndices = navItems.Select((item, index) => new { item, index })
            .Where(pair => (bool)Get(pair.item, "IsDescription")).Select(pair => pair.index).ToArray();
        var separatorIndices = navItems.Select((item, index) => new { item, index })
            .Where(pair => (bool)Get(pair.item, "IsSeparator")).Select(pair => pair.index).ToArray();
        Check(navItems.Length == 18 && selectableIndices.Length == 11 &&
              descriptionIndices.SequenceEqual(new[] { 0, 5, 10, 15 }) &&
              separatorIndices.SequenceEqual(new[] { 4, 9, 14 }) &&
              panel.GetType().GetField("_pageWorkbenchOverview", Flags) == null &&
              panel.GetType().GetField("_lblExe", Flags) == null,
            "DPI 布局恢复四组蓝色标题和三条分界线，只包含三个工作台页");
        var originalScale = LayoutScale(((Control)Field(panel, "_cmbBackend")).Parent!).Width;
        Check(Math.Abs(originalScale - panel.DeviceDpi / 96f) < 0.01f,
            $"启动时从 96 DPI 基准缩放一次: field-row={originalScale}, device={panel.DeviceDpi}, baseline={panel.AutoScaleDimensions}");
        foreach (var dpi in new[] { 96, 120, 144, 192, 144, 120, 96 })
        {
            var targetScale = dpi / 96f;
            var ratio = targetScale / originalScale;
            panel.Scale(new SizeF(ratio, ratio));
            originalScale = targetScale;
            host.ClientSize = new Size(Pixels(1280, targetScale), Pixels(1000, targetScale));
            ArrangeTree(host);
            ArrangeTree(panel);
            var idleStatus = (string)Get(statusLabel, "Text");
            Check(((string)Get(masterLabel, "ToolTipText")).Contains(exePath) &&
                  string.IsNullOrEmpty((string)Get(statusLabel, "ToolTipText")) &&
                  (File.Exists(exePath)
                      ? idleStatus.Contains("就绪") && !idleStatus.Contains(exePath)
                      : idleStatus.Contains("处理程序缺失") && idleStatus.Contains(exePath)),
                $"{dpi} DPI 程序路径仅保留在悬停提示，状态栏不显示处理程序就绪");
            if (Math.Abs(targetScale - panel.DeviceDpi / 96f) < 0.01f)
            {
                var nativeNavScale = panel.DeviceDpi / 96f;
                Check(navHeader.Height == Pixels(32, nativeNavScale) &&
                      masterSwitch.Size == new Size(Pixels(38, nativeNavScale), Pixels(20, nativeNavScale)) &&
                      LabelContentFits(masterLabel),
                    $"{dpi} DPI 顶部主开关控件区保持紧凑，状态文字不裁切");
            }
            foreach (var (tabField, pageField) in workbenchPages)
            {
                Set(tabs, "SelectedIndex", (int)Field(panel, tabField));
                ArrangeTree(panel);
                var workbenchPage = (Control)Field(panel, pageField);
                var blocks = workbenchPage.Controls.Cast<Control>().Where(OwnVisible).ToArray();
                Check(Get(workbenchPage, "ScrollBarMode").ToString() == "None" &&
                      !(bool)Get(workbenchPage, "AutoScroll"),
                    $"{dpi} DPI {pageField} 不创建内容滚动");
                Check(blocks.All(control =>
                        control.Bottom + control.Margin.Bottom <= workbenchPage.ClientSize.Height + Pixels(1, targetScale)),
                    $"{dpi} DPI {pageField} 在 1280×1000 视口内无需滚动: content={blocks.Max(control => control.Bottom)}, view={workbenchPage.ClientSize.Height}, blocks=" +
                    string.Join(" | ", blocks.Select(control => $"{control.GetType().Name}:{control.Top}-{control.Bottom}:{control.Height}")));
            }
            var editor = (Control)Field(panel, "_cmbBackend");
            Check(Math.Abs(editor.Top - Pixels(10, targetScale)) <= 1 &&
                  Math.Abs(editor.Height - Pixels(32, targetScale)) <= 1,
                $"{dpi} DPI 工作台参数行编辑器垂直对齐: top={editor.Top}, height={editor.Height}");
            var imageRoot = (Control)Field(panel, "_imageRoot");
            var segmentRoot = (Control)Field(panel, "_segmentRoot");
            var imagePage = (Control)Field(panel, "_pageImage");
            var segmentPage = (Control)Field(panel, "_pageSegmented");
            Set(tabs, "SelectedIndex", (int)Field(panel, "_tabIndexImage"));
            ArrangeTree(panel);
            Check(imageRoot.Height == imagePage.ClientSize.Height - imagePage.Padding.Vertical,
                $"{dpi} DPI 图片页内容容器随页面高度自适应: " +
                $"root={imageRoot.Height}, page={imagePage.ClientSize.Height}, padding={imagePage.Padding.Vertical}");
            var imageStatus = (Control)Field(panel, "_lblImageProgress");
            Check(Math.Abs(imageStatus.Parent!.Height - Pixels(48, targetScale)) <= 2,
                $"{dpi} DPI 图片错误提示保留独立两行区域: parent={imageStatus.Parent!.GetType().Name}, " +
                $"height={imageStatus.Parent.Height}, expected={Pixels(48, targetScale)}, rows=" +
                string.Join(" | ", imageRoot.Controls.Cast<Control>().Select(control =>
                    $"{control.GetType().Name}:{control.Top}-{control.Bottom}:{control.Height}")));
            Set(tabs, "SelectedIndex", (int)Field(panel, "_tabIndexSegmented"));
            ArrangeTree(panel);
            Check(segmentRoot.Height == segmentPage.ClientSize.Height - segmentPage.Padding.Vertical &&
                  ((Control)Field(panel, "_segmentRowsPanel")).Height > Pixels(180, targetScale),
                $"{dpi} DPI 分段页内容容器和表格随页面高度自适应: " +
                $"root={segmentRoot.Height}, page={segmentPage.ClientSize.Height}, padding={segmentPage.Padding.Vertical}, " +
                $"rows={((Control)Field(panel, "_segmentRowsPanel")).Bounds}");
            foreach (var index in selectableIndices)
            {
                Set(tabs, "SelectedIndex", index);
                ArrangeTree(panel);
            }
            Set(tabs, "SelectedIndex", (int)Field(panel, "_tabIndexUpscale"));
            ArrangeTree(panel);
            var convertButton = (Control)Field(panel, "_btnPickPth");
            Check(convertButton.Width == Pixels(140, targetScale) && convertButton.Height == Pixels(28, targetScale),
                $"{dpi} DPI 网格固定行列按相同基准缩放: {convertButton.Bounds}, margin={convertButton.Margin}, parent={convertButton.Parent!.Bounds}, rowScale={LayoutScale(convertButton.Parent!)}, rootScale={LayoutScale(convertButton.Parent!.Parent!)}");
            var layouts = Descendants(panel).Where(c => c.GetType().FullName == "videoenhancer.ModernHorizontalPanel").ToArray();
            Check(layouts.Length > 0 && layouts.All(layout => Math.Abs(LayoutScale(layout).Width - targetScale) < 0.01f),
                $"{dpi} DPI 横向布局缩放一致");
            var field = editor.Parent!;
            Check(editor.Bottom <= field.ClientSize.Height + 1 && editor.Top > 0,
                $"{dpi} DPI 编辑器完整处于字段内部: editor={editor.Bounds}, row={field.ClientRectangle}");
            var page = (Control)Field(panel, "_pageUpscale");
            Check(field.Right <= page.ClientSize.Width, $"{dpi} DPI 内容不会越过页面右边缘");
            var workbenchCompactNames = new[] { "_cmbBackend", "_cmbModel", "_cmbTileSize", "_cmbOutputScale",
                "_cmbRtxTarget", "_cmbRtxQuality", "_cmbInterpBackend", "_cmbInterp", "_cmbFactor",
                "_cmbProcessOrder", "_cmbRtxHdrMode", "_numRtxHdrContrast", "_numRtxHdrMaxLuminance" };
            var regularEditorNames = new[] { "_cmbSegmentVideo", "_cmbSegmentMode", "_cmbImageOutputScale",
                "_cmbTask", "_cmbRate" };
            var regularButtonNames = new[] { "_btnSegmentRefresh", "_btnSegmentAdd",
                "_btnOpenEngineCache", "_btnCheckUpdates", "_btnImageFiles", "_btnImageOutput", "_btnImageStart",
                "_btnRefreshDownloads", "_btnDownloadPluginUpdate", "_btnPickImportFile", "_btnPickImportFolder",
                "_btnTestedModelSources", "_btnImportModel", "_btnPickPth", "_btnConvert", "_btnShellAdd", "_btnShellApply" };
            var workbenchHeightMismatches = workbenchCompactNames
                .Where(name => ((Control)Field(panel, name)).Height != Pixels(32, targetScale)).ToArray();
            var regularEditorHeightMismatches = regularEditorNames
                .Where(name => ((Control)Field(panel, name)).Height != Pixels(32, targetScale)).ToArray();
            var regularButtonHeightMismatches = regularButtonNames
                .Where(name => ((Control)Field(panel, name)).Height != Pixels(28, targetScale)).ToArray();
            Check(workbenchHeightMismatches.Length == 0,
                $"{dpi} DPI 工作台参数控件统一 32px 高度: " + string.Join(", ", workbenchHeightMismatches.Select(name => $"{name}={((Control)Field(panel, name)).Height}")));
            var workbenchEditors = workbenchCompactNames.Select(name => (Control)Field(panel, name)).ToArray();
            var editorWidths = workbenchEditors.Select(control => control.Width).Distinct().OrderBy(width => width).ToArray();
            Check(editorWidths.Length == 1 && editorWidths[0] == Pixels(300, targetScale),
                $"{dpi} DPI 工作台选择控件与外宽统一为 300 DIP: " + string.Join(", ", workbenchEditors.Select(c => $"{c.Name}={c.Width}")));
            if (Math.Abs(targetScale - panel.DeviceDpi / 96f) < 0.01f)
            {
                var textClippedCombos = workbenchCompactNames
                    .Select(name => new { name, control = (Control)Field(panel, name) })
                    .Where(pair => pair.control is LakeUI.ModernComboBox)
                    .Select(pair => new { pair.name, combo = (LakeUI.ModernComboBox)pair.control })
                    .Where(pair => pair.combo.Width < MeasureComboRequiredWidth(pair.combo))
                    .Select(pair => $"{pair.name}={pair.combo.Width}<{MeasureComboRequiredWidth(pair.combo)}")
                    .ToArray();
                Check(textClippedCombos.Length == 0,
                    $"{dpi} DPI 工作台下拉框完整容纳中文前缀和最长选项: " + string.Join(", ", textClippedCombos));
            }
            Check(regularEditorHeightMismatches.Length == 0,
                $"{dpi} DPI 其他页面字段编辑器统一 32px 高度: " +
                string.Join(", ", regularEditorHeightMismatches.Select(name => $"{name}={((Control)Field(panel, name)).Height}")));
            Check(regularButtonHeightMismatches.Length == 0,
                $"{dpi} DPI 其他页面动作按钮保持 28px 高度: " +
                string.Join(", ", regularButtonHeightMismatches.Select(name => $"{name}={((Control)Field(panel, name)).Height}")));
            Check(workbenchCompactNames.Concat(regularEditorNames).Concat(regularButtonNames).All(name => {
                    var control = (Control)Field(panel, name);
                    return control.Height >= Math.Ceiling(control.Font.GetHeight(dpi)) + Pixels(4, targetScale);
                }), $"{dpi} DPI 紧凑控件仍为原字号保留字高和留白");
            var videoEditor = (Control)Field(panel, "_cmbSegmentVideo");
            var refresh = (Control)Field(panel, "_btnSegmentRefresh");
            Check(ReferenceEquals(videoEditor.Parent, refresh.Parent) &&
                  Math.Abs((videoEditor.Top + videoEditor.Height / 2) - (refresh.Top + refresh.Height / 2)) <= 1 &&
                  refresh.Parent.Left + refresh.Left - videoEditor.Parent.Left - videoEditor.Right == Pixels(10, targetScale),
                $"{dpi} DPI 视频框与刷新按钮同列居中且只有单一列间距: " +
                $"editor={videoEditor.Bounds}, button={refresh.Bounds}, row={videoEditor.Parent!.ClientRectangle}");
            var switchSize = new Size(Pixels(38, targetScale), Pixels(20, targetScale));
            var switchHosts = workbenchPages.Select(p => (Control)Field(panel, p.Item2))
                .Append(navHeader).Append(segmentPage);
            var toggles = switchHosts.SelectMany(Descendants).Where(c => c is LakeUI.BooleanSwitch).ToArray();
            Check(toggles.Length == 9 && toggles.All(control => control.Size == switchSize),
                $"{dpi} DPI 下九个开关随屏幕缩放回到 {switchSize}");
            var primarySwitchRow = ((Control)Field(panel, "_switchSegmented")).Parent!;
            var mixedSwitchRow = ((Control)Field(panel, "_switchMixedSegmentBackends")).Parent!;
            Check(primarySwitchRow.Height == Pixels(32, targetScale) &&
                  mixedSwitchRow.Top == primarySwitchRow.Bottom,
                $"{dpi} DPI 分段开关行紧凑且无大块空白");
            Call(panel, "RenderSegmentRows");
            var rows = (Control)Field(panel, "_segmentRowsPanel");
            ArrangeTree(rows);
            var row = rows.Controls[0];
            Check(Math.Abs(LayoutScale(row).Width - targetScale) < 0.01f &&
                  row.Top == Pixels(8, targetScale) && row.Height == Pixels(36, targetScale),
                $"{dpi} DPI 动态分段行使用当前缩放比例");
            Check(rows.Controls[1].Top == Pixels(48, targetScale) && row.Controls.Cast<Control>()
                    .All(control => control.Height == Pixels(28, targetScale)),
                $"{dpi} DPI 分段数据行高度和行距一致");

            foreach (var clientSize in new[] { new Size(960, 640), new Size(1280, 1000) })
            {
                host.ClientSize = new Size(Pixels(clientSize.Width, targetScale), Pixels(clientSize.Height, targetScale));
                var clipped = new List<string>();
                foreach (var index in selectableIndices)
                {
                    Set(tabs, "SelectedIndex", index);
                    ArrangeTree(panel);
                    var selectedTab = Get(tabs, "SelectedTabPage");
                    var activePage = (Control)Get(selectedTab, "BoundControl");
                    var activeControls = Descendants(activePage).ToHashSet();
                    foreach (var name in workbenchCompactNames
                                 .Concat(regularEditorNames)
                                 .Concat(regularButtonNames))
                    {
                        var control = (Control)Field(panel, name);
                        if (!activeControls.Contains(control) || !OwnVisible(control) ||
                            !OwnVisible(control.Parent!) ||
                            control.Parent!.ClientRectangle.Contains(control.Bounds))
                            continue;
                        clipped.Add($"{name}={control.Bounds}/{control.Parent!.ClientRectangle}");
                    }
                }
                var clippedTexts = new List<string>();
                foreach (var (tabField, pageField) in workbenchPages)
                {
                    Set(tabs, "SelectedIndex", (int)Field(panel, tabField));
                    ArrangeTree(panel);
                    var workbenchPage = (Control)Field(panel, pageField);
                    var contentBottom = workbenchPage.Controls.Cast<Control>().Where(OwnVisible)
                        .Select(control => control.Bottom + control.Margin.Bottom).DefaultIfEmpty(0).Max();
                    Check(contentBottom <= workbenchPage.ClientSize.Height,
                        $"{dpi} DPI {clientSize.Width}×{clientSize.Height} {pageField} 无需内容滚动: content={contentBottom}, view={workbenchPage.ClientSize.Height}");
                    var clippedLabels = Descendants(workbenchPage).OfType<LakeUI.HtmlColorLabel>()
                        .Where(OwnVisible)
                        .Where(label => label.Parent?.GetType().Name == "ModernHorizontalPanel")
                        .Where(label => !LabelContentFits(label))
                        .Select(label => $"{pageField}: {Regex.Replace(label.Text, "<[^>]+>", "")}={label.Bounds}/" +
                                         $"{label.GetPreferredSizeForText(label.Text, new Size(label.Width, int.MaxValue))}")
                        .ToArray();
                    clippedTexts.AddRange(clippedLabels);
                    var clippedHeadings = Descendants(workbenchPage).OfType<LakeUI.HtmlColorLabel>()
                        .Where(OwnVisible)
                        .Where(label => label.Text.Contains("font-size:13; color:Silver", StringComparison.Ordinal))
                        .Where(label => !LabelContentFits(label))
                        .Select(label => $"{pageField}: {Regex.Replace(label.Text, "<[^>]+>", "")}={label.Bounds}/" +
                                         $"{label.GetPreferredSizeForText(label.Text, new Size(label.Width, int.MaxValue))}")
                        .ToArray();
                    clippedTexts.AddRange(clippedHeadings);
                }
                if (Math.Abs(targetScale - panel.DeviceDpi / 96f) < 0.01f)
                {
                    Check(clippedTexts.Count == 0,
                        $"{dpi} DPI {clientSize.Width}×{clientSize.Height} 工作台文字完整显示: " +
                        string.Join(" | ", clippedTexts));
                }
                Check(clipped.Count == 0,
                    $"{dpi} DPI {clientSize.Width}×{clientSize.Height} 窗口常规控件不越过容器: " +
                    string.Join(", ", clipped));
            }
            Set(tabs, "SelectedIndex", (int)Field(panel, "_tabIndexUpscale"));
            ArrangeTree(panel);
        }

        foreach (var (name, fixedWidths) in new[] {
                     ("_shellModelList", new[] { 130, 100 }),
                     ("_importModelList", new[] { 150, 110, 80, 210, 100 }) })
        {
            var list = (Control)Field(panel, name);
            _ = list.Handle;
            var columns = ((IEnumerable)Get(list, "Columns")).Cast<object>().ToArray();
            var scale = list.DeviceDpi / 96f;
            Check(columns.Skip(1).Select(column => (int)Get(column, "Width"))
                    .SequenceEqual(fixedWidths.Select(width => Pixels(width, scale))),
                $"本机 {list.DeviceDpi} DPI 模型列表固定列只缩放一次: {name}");
            var widths = columns.Skip(1).Select(column => (int)Get(column, "Width")).ToArray();
            list.Width += 120;
            list.Width -= 120;
            Check(columns.Skip(1).Select(column => (int)Get(column, "Width")).SequenceEqual(widths),
                $"模型列表窗口拉伸不会重复缩放固定列: {name}");
        }

        // 在 6.6.11 实际提供的 LakeUI 上验证全局倍率与系统 DPI 的叠加和还原。
        if (typeof(LakeUI.GlobalOptions).GetProperty("UIScale") is PropertyInfo zoom)
        {
            var original = (float)zoom.GetValue(null)!;
            var editor = (Control)Field(panel, "_cmbModel");
            var initial = editor.Size;
            try
            {
                foreach (float ratio in new[] { 1.5f, 1f })
                {
                    zoom.SetValue(null, ratio);
                    Application.DoEvents();
                    ArrangeTree(host);
                    Check(Math.Abs(editor.Width - Pixels(initial.Width, ratio)) <= 1 &&
                          Math.Abs(editor.Height - Pixels(initial.Height, ratio)) <= 1,
                          $"宿主界面倍率 {ratio} 下模型框宽高同步变化 {initial} -> {editor.Size}");
                }
            }
            finally { zoom.SetValue(null, original); }
            RunHostScaleChecks(plugin, zoom);
        }

        Check(!plugin.GetManifestResourceNames().Contains("videoenhancer-layout.json"), "插件不再依赖布局 JSON 资源");
        Console.WriteLine($"DPI_LAYOUT_TESTS_PASS|native-startup-{panel.DeviceDpi}|96|120|144|192|top-master-switch|blue-nav-titles|group-dividers|narrower-nav|merged-page-headings|lead-heading-top|path-tooltip-only|uniform-300|module-field-rows|responsive-module-pages|text-fit|round-trip");
    }
}
