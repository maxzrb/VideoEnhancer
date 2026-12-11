using System.Collections;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

partial class Program
{
    static void RunScrollChecks(Assembly plugin)
    {
        // 工作台按页承载全部参数，不进入 LakeUI 或插件自绘滚动链路。
        var nativeConfig = Activator.CreateInstance(plugin.GetType("videoenhancer.PluginConfig")!)!;
        using (var nativePanel = (UserControl)Activator.CreateInstance(
                   plugin.GetType("videoenhancer.PluginPanel")!, nativeConfig, true)!)
        using (var nativeHost = new Form { AutoScaleMode = AutoScaleMode.None })
        {
            var nativeScale = nativePanel.DeviceDpi / 96f;
            nativeHost.ClientSize = new Size(Pixels(800, nativeScale), Pixels(520, nativeScale));
            nativeHost.Controls.Add(nativePanel);
            ArrangeTree(nativeHost);
            var nativeTabs = Field(nativePanel, "_tabs");
            Call(nativeTabs, "确保布局缓存");
            Check(!(bool)Field(nativeTabs, "_布局有滚动条"),
                $"本机 {nativePanel.DeviceDpi} DPI 左侧纵向导航在 800×520 DIP 视口内无需滚动: " +
                $"total={Field(nativeTabs, "_布局总高度")}, viewport={Field(nativeTabs, "_布局视口高度")}, " +
                $"tab={((Control)nativeTabs).Height}, description={Get(nativeTabs, "DescriptionItemHeight")}");
            Check((int)Get(nativeTabs, "DescriptionItemHeight") == 18 &&
                  (int)Get(nativeTabs, "TabItemHeight") == 28,
                $"本机 {nativePanel.DeviceDpi} DPI 最小视口自动压缩蓝色分组标题高度");
            foreach (var (tabField, pageField) in new[]
                     {
                         ("_tabIndexUpscale", "_pageUpscale"),
                         ("_tabIndexInterpolation", "_pageInterpolation"),
                         ("_tabIndexHdr", "_pageHdr")
                     })
            {
                Set(nativeTabs, "SelectedIndex", (int)Field(nativePanel, tabField));
                ArrangeTree(nativeHost);
                var page = (Control)Field(nativePanel, pageField);
                var lead = page.Controls.Cast<Control>().Where(OwnVisible)
                    .OrderBy(control => control.Top).First();
                var contentBottom = page.Controls.Cast<Control>().Where(OwnVisible)
                    .Select(control => control.Bottom + control.Margin.Bottom).DefaultIfEmpty(0).Max();
                Check(contentBottom <= page.ClientSize.Height,
                    $"本机 {nativePanel.DeviceDpi} DPI {pageField} 在 800×520 DIP 视口内完整显示: " +
                    $"content={contentBottom}, view={page.ClientSize.Height}");
                Check(lead.Top == page.Padding.Top && lead.Height == Pixels(32, nativeScale),
                    $"本机 {nativePanel.DeviceDpi} DPI {pageField} 首组标题从内容顶端开始");
            }
            nativeHost.ClientSize = new Size(Pixels(960, nativeScale), Pixels(640, nativeScale));
            ArrangeTree(nativeHost);
            Call(nativeTabs, "确保布局缓存");
            Check((int)Get(nativeTabs, "DescriptionItemHeight") == 30 &&
                  (int)Get(nativeTabs, "TabItemHeight") == 32 &&
                  !(bool)Field(nativeTabs, "_布局有滚动条"),
                $"本机 {nativePanel.DeviceDpi} DPI 较高窗口恢复标准蓝色分组标题且仍无需滚动");
        }
        var workbenchPages = new[]
        {
            ("_tabIndexUpscale", "_pageUpscale"),
            ("_tabIndexInterpolation", "_pageInterpolation"),
            ("_tabIndexHdr", "_pageHdr")
        };
        var modulePages = new[]
        {
            ("_tabIndexUpscale", "_pageUpscale", "超分引擎"),
            ("_tabIndexInterpolation", "_pageInterpolation", "补帧引擎"),
            ("_tabIndexHdr", "_pageHdr", "HDR 映射"),
            ("_tabIndexPreview", "_pagePreview", "实时预览"),
            ("_tabIndexImage", "_pageImage", "图片超分"),
            ("_tabIndexSegmented", "_pageSegmented", "分段超分设置"),
            ("_tabIndexDownloader", "_pageDownloader", "模型资源库"),
            ("_tabIndexConverter", "_pageConverter", "模型转换"),
            ("_tabIndexImporter", "_pageImporter", "模型导入"),
            ("_tabIndexShell", "_pageShell", "资源管理器右键超分")
        };
        foreach (var dpi in new[] { 96, 120, 144, 192 })
        {
            var targetScale = dpi / 96f;
            var config = Activator.CreateInstance(plugin.GetType("videoenhancer.PluginConfig")!)!;
            using var panel = (UserControl)Activator.CreateInstance(plugin.GetType("videoenhancer.PluginPanel")!, config, true)!;
            using var host = new Form { AutoScaleMode = AutoScaleMode.None, ClientSize = new Size(1280, 1000) };
            host.Controls.Add(panel);
            ArrangeTree(host);
            var tabs = Field(panel, "_tabs");
            var row = ((Control)Field(panel, "_cmbBackend")).Parent!;
            panel.Scale(new SizeF(targetScale / LayoutScale(row).Width, targetScale / LayoutScale(row).Width));
            host.ClientSize = new Size(Pixels(960, targetScale), Pixels(640, targetScale));
            ArrangeTree(host);
            foreach (var (tabField, pageField) in workbenchPages)
            {
                Set(tabs, "SelectedIndex", (int)Field(panel, tabField));
                ArrangeTree(panel);
                var page = (Control)Field(panel, pageField);
                var lead = page.Controls.Cast<Control>().Where(OwnVisible)
                    .OrderBy(control => control.Top).First();
                var contentBottom = page.Controls.Cast<Control>().Where(OwnVisible)
                    .Select(control => control.Bottom + control.Margin.Bottom).DefaultIfEmpty(0).Max();
                Check(page.GetType().FullName == "LakeUI.ModernPanel" &&
                      Get(page, "ScrollBarMode").ToString() == "None" &&
                      !(bool)Get(page, "AutoScroll"),
                    $"{dpi} DPI {pageField} 使用原生无滚动页面");
                Check(contentBottom <= page.ClientSize.Height,
                    $"{dpi} DPI {pageField} 在 960×640 视口内完整显示: content={contentBottom}, view={page.ClientSize.Height}, blocks=" +
                    string.Join(" | ", page.Controls.Cast<Control>().Where(OwnVisible)
                        .Select(control => $"{control.GetType().Name}:{control.Top}-{control.Bottom}:{control.Height}")));
                Check(lead.Top == page.Padding.Top && lead.Height == Pixels(32, targetScale),
                    $"{dpi} DPI {pageField} 首组标题从内容顶端开始");
            }
            var moduleHeadingClipped = new List<string>();
            foreach (var (tabField, pageField, headingText) in modulePages)
            {
                Set(tabs, "SelectedIndex", (int)Field(panel, tabField));
                ArrangeTree(panel);
                var page = (Control)Field(panel, pageField);
                var heading = Descendants(page).OfType<LakeUI.HtmlColorLabel>()
                    .First(label => label.Text.Contains("font-size:13; color:Silver") &&
                                    label.Text.Contains(headingText));
                var top = 0;
                for (var current = (Control)heading; current != null && current != page; current = current.Parent)
                    top += current.Top;
                Check(top == Pixels(8, targetScale) && heading.Height == Pixels(32, targetScale),
                    $"{dpi} DPI {pageField} 模块页首标题统一从 8 DIP 开始并使用 32 DIP 高度: " +
                    $"top={top}, height={heading.Height}, expected={Pixels(8, targetScale)}/{Pixels(32, targetScale)}");
                var headingPreferred = heading.GetPreferredSizeForText(
                    heading.Text, new Size(heading.Width, int.MaxValue));
                var headingSingleLine = heading.GetPreferredSizeForText(
                    heading.Text, new Size(int.MaxValue, int.MaxValue));
                if (headingPreferred.Height > headingSingleLine.Height + 1)
                    moduleHeadingClipped.Add(
                        $"{pageField}: preferred={headingPreferred}, singleLine={headingSingleLine}, bounds={heading.Bounds}");
            }
            Check(moduleHeadingClipped.Count == 0,
                $"{dpi} DPI 模块页首说明保持单行、不换行裁切: " +
                string.Join(" | ", moduleHeadingClipped));

            Set(tabs, "SelectedIndex", (int)Field(panel, "_tabIndexUpscale"));
            ArrangeTree(panel);
            var combo = (Control)Field(panel, "_cmbBackend");
            var selectedIndex = Get(combo, "SelectedIndex");
            var backend = Get(config, "Backend");
            var message = Message.Create(IntPtr.Zero, 0x20A,
                new IntPtr(unchecked((int)((ushort)-120 << 16))), IntPtr.Zero);
            combo.GetType().GetMethod("WndProc", Flags)!.Invoke(combo, new object[] { message });
            Check(Equals(selectedIndex, Get(combo, "SelectedIndex")) &&
                  Equals(backend, Get(config, "Backend")),
                $"{dpi} DPI 滚轮经过下拉框不修改工作台参数");

            Set(tabs, "SelectedIndex", (int)Field(panel, "_tabIndexHdr"));
            ArrangeTree(panel);
            var numeric = (Control)Field(panel, "_numRtxHdrContrast");
            var numericValue = Get(numeric, "Value");
            Call(numeric, "OnMouseWheel", new MouseEventArgs(MouseButtons.None, 0, 0, 0, -120));
            Check(Equals(numericValue, Get(numeric, "Value")),
                $"{dpi} DPI HDR 数字框不响应滚轮改值");
        }

        var viewportType = plugin.GetType("videoenhancer.SmoothScrollPanel")!;
        foreach (var delta in new[] { -120, -30, -1, 1, 30, 120 })
        {
            var wParam = new IntPtr(unchecked((int)((ushort)delta << 16)));
            Check((int)viewportType.GetMethod("WheelDelta", Flags)!.Invoke(null, new object[] { wParam })! == delta,
                $"WM_MOUSEWHEEL 正确解码有符号 delta {delta}");
        }
        var contentType = plugin.GetType("videoenhancer.GpuScrollContentPanel")!;
        var flagsMethod = contentType.GetMethod("ScrollMoveFlags", Flags)!;
        Check((uint)flagsMethod.Invoke(null, new object[] { 0x15u })! == 0x115u,
            "旧滚动页仍保留 SWP_NOCOPYBITS 且不破坏其他窗口标志");
        Check((uint)flagsMethod.Invoke(null, new object[] { 0x17u })! == 0x17u,
            "旧滚动页没有移动时不改变窗口重绘策略");
        Console.WriteLine("WORKBENCH_NO_SCROLL_TESTS_PASS|96|120|144|192|native-pages|top-master-switch|blue-nav-titles|group-dividers|narrower-nav|adaptive-nav-density|lead-heading-top|unified-page-tops|module-field-rows|responsive-module-pages|nav-native-800x520-fit|workbench-native-800x520-fit|scaled-960x640-fit|wheel-lock|legacy-scroll-preserved");
    }
}
