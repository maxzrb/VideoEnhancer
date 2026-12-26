using System.Collections;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Forms;

partial class Program
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern IntPtr CreateDesktopW(string name, IntPtr device, IntPtr mode, uint flags, uint access, IntPtr security);
    [DllImport("user32.dll", SetLastError = true)]
    static extern bool SetThreadDesktop(IntPtr desktop);

    static void UseTestDesktop()
    {
        // 独立测试桌面不切到前台，不移动用户鼠标，不启动3FUI。
        var desktop = CreateDesktopW("VideoEnhancerTooltips-" + Guid.NewGuid().ToString("N"), IntPtr.Zero, IntPtr.Zero, 0, 0x01FF, IntPtr.Zero);
        if (desktop == IntPtr.Zero || !SetThreadDesktop(desktop))
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
    }

    static void RunSubmenuPlacementChecks(Assembly plugin)
    {
        // 在独立桌面打开真正的模型菜单。固定的 SPAN 用例复现底部父项和十五个模型。
        var config = Activator.CreateInstance(plugin.GetType("videoenhancer.PluginConfig")!)!;
        using var panel = CreatePreviewPanel(plugin, config);
        var catalog = (IList)Field(panel, "_modelCatalog");
        var entryType = plugin.GetType("videoenhancer.ModelCatalogItem")!;
        var screen = Screen.PrimaryScreen!.WorkingArea;
        using var host = new Form { FormBorderStyle = FormBorderStyle.None, StartPosition = FormStartPosition.Manual,
            ShowInTaskbar = false, ClientSize = new Size(180, 48) };
        using var anchor = new LakeUI.ModernComboBox { Dock = DockStyle.Fill };
        host.Controls.Add(anchor);
        host.Show();
        static Rectangle[] Rows(Form popup) =>
            ((IReadOnlyList<Rectangle>)Field(popup, "项目区域列表")).Select(popup.RectangleToScreen).ToArray();
        static void Hover(Form popup, int index)
        {
            var area = ((IReadOnlyList<Rectangle>)Field(popup, "项目区域列表"))[index];
            Call(popup, "OnMouseMove", new MouseEventArgs(MouseButtons.None, 0,
                area.Left + area.Width / 2, area.Top + area.Height / 2, 0));
        }
        void Verify(LakeUI.ModernContextMenu menu, int index, bool left, string scenario)
        {
            var parent = (Form)Field(menu, "当前弹出窗口");
            var expected = menu.Items[index].SubMenu;
            Hover(parent, index);
            PumpUntil(() => Field(parent, "子菜单弹窗") is Form f && f.Visible && ReferenceEquals(Field(f, "菜单"), expected));
            Application.DoEvents();
            var child = (Form)Field(parent, "子菜单弹窗");
            var row = Rows(parent)[index];
            var items = Rows(child);
            var middle = row.Top + row.Height / 2;
            Check((left ? child.Right == parent.Left : child.Left == parent.Right) &&
                  screen.Contains(child.Bounds) && items.Length == expected.Items.Count &&
                  items.All(item => child.Bounds.Contains(item)) &&
                  items.Any(item => item.Top <= middle && middle < item.Bottom),
                  $"{scenario} 可从父项水平进入且末项可见，父项 {row}，子菜单 {child.Bounds}");
            if (row.Top + child.Height <= screen.Bottom)
                Check(items[0].Top == row.Top, $"{scenario} 首行对齐");
            else
                Check(child.Bottom == screen.Bottom, $"{scenario} 只上移超出工作区的高度");
        }
        void AddGroup(string name, int count)
        {
            for (int i = 0; i < count; i++)
            {
                var entry = Activator.CreateInstance(entryType)!;
                Set(entry, "Id", name + "/" + i);
                Set(entry, "DisplayName", name == "SPAN" && i == 0
                    ? "AnimeJaNai-HD-V3.1Sharp1-Performance-SPANF3-b5f48-unshuffle-fp16-2x"
                    : $"{name} test {i:D3}");
                Set(entry, "ArchitectureGroup", name);
                Set(entry, "Scale", 2);
                catalog.Add(entry);
            }
        }
        var original = LakeUI.GlobalOptions.UIScale;
        try
        {
            foreach (var left in new[] { false, true })
            {
                host.Location = new Point(left ? screen.Right - host.Width - 8 : screen.Left + 8,
                                          screen.Top + screen.Height / 3);
                catalog.Clear();
                foreach (var name in new[] { "Compact", "DAT", "DITN", "ESRGAN", "GRL", "HAT", "OmniSR", "RealPLKSR", "SPAN", "SPANPlus", "SwinIR" })
                    AddGroup(name, name == "SPAN" ? 15 : 2);
                Call(panel, "ShowModelMenu", anchor, catalog, false);
                var menu = (LakeUI.ModernContextMenu)Field(panel, "_modelMenu");
                var parent = (Form)Field(menu, "当前弹出窗口");
                var index = menu.Items.ToList().FindIndex(item => item.Text == "SPAN");
                Verify(menu, index, left, "SPAN 十五项");
                Verify(menu, 0, left, "短菜单");
                Hover(parent, index - 1);
                Verify(menu, index, left, "快速切换到 SPAN");
                Call(panel, "CloseModelMenu");
                PumpUntil(() => parent.IsDisposed);
            }

            host.Location = new Point(screen.Left + 8, screen.Top + 12);
            LakeUI.GlobalOptions.UIScale = 1.5f;
            catalog.Clear();
            AddGroup("RIFE", 64);
            Call(panel, "ShowModelMenu", anchor, catalog, true);
            var large = (LakeUI.ModernContextMenu)Field(panel, "_modelMenu");
            var labels = large.Items.SelectMany(g => g.SubMenu.Items).Select(i => i.Text).ToArray();
            Check(labels.SequenceEqual(Enumerable.Range(0, 64).Select(i => $"RIFE test {i:D3}")),
                "超长补帧分组保留全部模型和顺序");
            for (var i = 0; i < large.Items.Count; i++) Verify(large, i, false, $"补帧分组 {i + 1}");
            Call(large.Items.Last().SubMenu.Items.Last(), "PerformClick");
            Check((string)Get(config, "InterpModel") == "RIFE/63", "选择最后一组的末项仍使用原始模型标识");
            Call(panel, "CloseModelMenu");

            LakeUI.GlobalOptions.UIScale = original;
            var selection = new List<string>();
            using var sources = (LakeUI.ModernContextMenu)SharedCall(panel.GetType(), "BuildTestedModelMenu",
                new Action<string>(selection.Add));
            SharedCall(panel.GetType(), "ShowGroupedMenu", sources, anchor);
            Verify(sources, 0, false, "实测模型来源");
            Check(selection.Count == 0, "展开来源子菜单不触发链接");
            sources.Close();
        }
        finally { LakeUI.GlobalOptions.UIScale = original; }
    }

    static void RunTooltipChecks(Assembly plugin)
    {
        var lake = Assembly.Load("LakeUI");
        if (LakeUI.GlobalOptions.ActiveBackend is null &&
            LakeUI.GlobalOptions.RequestedBackend is null)
        {
            LakeUI.GlobalOptions.SetRenderBackendAsync(LakeUI.RenderBackend.Direct3D11)
                .GetAwaiter().GetResult();
        }
        RunSubmenuPlacementChecks(plugin);
        var menuType = lake.GetType("LakeUI.ModernContextMenu")!;
        var itemType = menuType.GetNestedType("ModernMenuItem")!;
        var controllerType = plugin.GetType("videoenhancer.PluginPanel")!.GetNestedType("ModelMenuToolTipController", Flags)!;
        for (var pass = 1; pass <= 3; pass++)
        {
            var menu = Activator.CreateInstance(menuType)!;
            var item = Activator.CreateInstance(itemType, "模型介绍测试")!;
            var group = Activator.CreateInstance(itemType, "另一分组")!;
            var childMenu = Activator.CreateInstance(menuType)!;
            var child = Activator.CreateInstance(itemType, "模型介绍测试")!;
            ((IList)Get(childMenu, "Items")).Add(child);
            Set(childMenu, "AnimationDuration", 0);
            Set(group, "SubMenu", childMenu);
            var menuItems = (IList)Get(menu, "Items");
            menuItems.Add(item);
            menuItems.Add(group);
            Set(menu, "AnimationDuration", 0);
            menuType.GetMethod("Show", new[] { typeof(int), typeof(int) })!.Invoke(menu, new object[] { 100, 100 });
            Application.DoEvents();
            using var popup = (Form)Field(menu, "当前弹出窗口");
            var tips = (IDictionary)Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(itemType, typeof(string)))!;
            tips.Add(item, "动画线稿修复；原生 4x");
            var controller = Activator.CreateInstance(controllerType, menu, tips)!;
            Call(controller, "Start");
            // 用 LakeUI 布局的真实坐标核对命中项。独立桌面内直接派发控件事件，保持系统鼠标不动。
            static Rectangle Area(Form form, int index) => ((IReadOnlyList<Rectangle>)Field(form, "项目区域列表"))[index];
            static Point Center(Rectangle r) => new(r.Left + r.Width / 2, r.Top + r.Height / 2);
            void CheckHover(Form form, object expected, int index)
            {
                var bounds = Area(form, index);
                var args = new object[] { form.PointToScreen(Center(bounds)), null!, null!, Rectangle.Empty };
                Check((bool)Call(controller, "TryGetHoveredItem", args) && ReferenceEquals(args[1], form) &&
                    ReferenceEquals(args[2], expected) && bounds.Equals(args[3]), "菜单提示命中当前层级的模型及位置");
            }
            CheckHover(popup, item, 0);
            Check(!(bool)Call(controller, "TryGetHoveredItem", new Point(-5000, -5000), null!, null!, Rectangle.Empty),
                "光标移出菜单后不保留模型提示");
            Call(controller, "ShowTip", popup, new Rectangle(0, 0, 100, 30), item, "动画线稿修复；原生 4x");
            var first = (Form)Field(controller, "_tipForm");
            Check(first.Visible && !first.IsDisposed, $"第{pass}次打开菜单显示介绍");
            first.Close();
            Check(first.IsDisposed, "模拟提示窗自行关闭并释放");
            Call(controller, "ShowTip", popup, new Rectangle(0, 0, 100, 30), item, "动画线稿修复；原生 4x");
            var second = (Form)Field(controller, "_tipForm");
            Check(second.Visible && !second.IsDisposed && !ReferenceEquals(first, second), "同一菜单重新创建已释放提示窗");
            var center = Center(Area(popup, 1));
            Call(popup, "OnMouseMove", new MouseEventArgs(MouseButtons.None, 0, center.X, center.Y, 0));
            Application.DoEvents();
            using var submenuOwner = (Form)Field(popup, "子菜单弹窗");
            Check(submenuOwner is { Visible: true }, "指向分组后展开子菜单");
            CheckHover(submenuOwner!, child, 0);
            Call(controller, "ShowTip", submenuOwner!, Area(submenuOwner!, 0), child, "另一分组模型");
            Check(ReferenceEquals(Field(controller, "_tipOwner"), submenuOwner) && ((Form)Field(controller, "_tipForm")).Visible,
                  "切换分组后提示窗关联当前弹窗");
            Call(controller, "Close");
            Check(((Form)Field(controller, "_tipForm")).IsDisposed, "菜单关闭释放提示窗");
            Call(menu, "Close");
            Application.DoEvents();
        }
        var provider = plugin.GetType("videoenhancer.ModelDescriptionProvider")!;
        var modelType = plugin.GetType("videoenhancer.ModelCatalogItem")!;
        string Description(string id, string architecture = "Compact", bool interpolation = false,
            string source = "builtin", string digest = "")
        {
            var model = Activator.CreateInstance(modelType)!;
            Set(model, "Id", id);
            Set(model, "DisplayName", id[(id.LastIndexOf('/') + 1)..]);
            Set(model, "Architecture", architecture);
            Set(model, "Scale", 2);
            Set(model, "Source", source);
            Set(model, "ContentSha256", digest);
            return (string)provider.GetMethod("ModelIntroduction", Flags)!.Invoke(null, new[] { model, (object)interpolation })!;
        }
        const string ditn = "PTH/AniScale2-DITN-i16-75K-2x";
        const string db = "PTH/AniSD-DB-i2-SPAN-85K-1x";
        var generic = Description("PTH/Unknown", source: "user");
        Check(Description("PTH/OpenProteus-Compact-i2-2x-70K").Contains("实拍"), "OpenProteus 的适用素材");
        Check(Description(db).Contains("溢色") && Description(db.Replace('/', '\\')) == Description(db), "完整路径和分隔符");
        Check(Description(ditn, "DITN") != generic, "DITN 有实测介绍");
        Check(Description(ditn, source: "user") == generic && Description(ditn + "-custom") == generic,
            "同名用户权重没有套用内置说明");
        Check(Description("改名后的文件", source: "user", digest:
            "f91f29c70d46a85ea886d97f2e504867845f25f556d2e544bd2dceae1411db08").Contains("暗部"),
            "按导入时的内容识别改名后的 StarSample Lite NS");
        Check(Description("GIMM-VFI/GIMM-VFI-F", "GIMM", true).Contains("FlowFormer"), "GIMM F 说明光流算法");
        var results = new List<object>();
        using var catalog = JsonDocument.Parse(File.ReadAllText("cli/model-capabilities.json", System.Text.Encoding.UTF8));
        var ids = catalog.RootElement.GetProperty("models").EnumerateArray()
            .Select(item => item.GetProperty("model").GetString()!).ToList();
        var motion = new string[]
        {
            "GIMM-VFI/GIMM-VFI-F", "GIMM-VFI/GIMM-VFI-F-LPIPS", "GIMM-VFI/GIMM-VFI-R", "GIMM-VFI/GIMM-VFI-R-LPIPS",
            "GMFSS/GMFSS-Fortuna-Base", "GMFSS/GMFSS-Fortuna-Union", "GMFSS/GMFSS-Fortuna-Union-AnimeRun",
            "RIFE/rife4.25", "RIFE/rife4.26", "RIFE/rife4.26.heavy", "RIFE/rife4.6", "RIFE/rife4.7",
            "RIFE/rife-v4.25", "RIFE/rife-v4.26", "RIFE/rife-v4.26-heavy", "RIFE/rife-v4.6", "RIFE/rife-v4.7"
        };
        var introductions = new HashSet<string>(StringComparer.Ordinal);
        void Verify(string id, string text)
        {
            if (text.Length is 0 or > 40 || !text.EndsWith('。') || !introductions.Add(text) ||
                new[] { "未核实", "待复核", "先测试", "不推荐", "建议先", "以实际", "可能", "仅供" }.Any(text.Contains))
                throw new Exception("介绍重复、缺失或措辞不合适：" + id + " " + text);
            results.Add(new { id, introduction = text });
        }
        foreach (var id in ids.Concat(motion))
        {
            var interpolation = motion.Contains(id);
            var text = Description(id, interpolation: interpolation, source: interpolation ? "discovered" : "builtin");
            Check(text != Description("unknown", interpolation: interpolation), "内置目录说明 " + id);
            Verify(id, text);
        }
        Check(results.Count == 115, "98 项超分与修复、17 项补帧均有独立介绍");
        using var descriptions = JsonDocument.Parse(File.ReadAllText("VideoEnhancerPlugin/model-introductions.json"));
        var entries = descriptions.RootElement.EnumerateObject().ToList();
        foreach (var entry in entries.Where(item => item.Name.StartsWith("sha256:", StringComparison.Ordinal)))
        {
            var hash = entry.Name[7..];
            Check(hash.Length == 64 && hash.All(Uri.IsHexDigit), "导入模型摘要格式");
            var text = Description("User/已改名", source: "user", digest: hash.ToUpperInvariant());
            Check(text != generic && text == entry.Value.GetString(), "按实测权重显示介绍 " + hash[..8]);
            Verify(entry.Name, text);
        }
        Check(results.Count == entries.Count, "没有遗留的旧模型介绍");
        Directory.CreateDirectory("Artifacts/model-audit");
        File.WriteAllText("Artifacts/model-audit/model-introductions.json", JsonSerializer.Serialize(results,
            new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }), System.Text.Encoding.UTF8);
        Console.WriteLine($"菜单提示生命周期和 {results.Count} 条模型介绍通过，使用独立测试桌面");
    }
}
