using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using System.Windows.Forms;

partial class Program
{
    // 用同一探针充当目录命令，等到父进程明确放行后再交回第一份结果。
    static bool RunCatalogFixture(string[] args)
    {
        var check = args.Contains("--check");
        if (Path.GetFileName(Environment.ProcessPath) != "videoenhancer.exe" || (!check && !args.Contains("--json"))) return false;
        var directory = AppContext.BaseDirectory;
        if (args.Contains("--delete-user-model"))
        {
            // 若先同步读完标准输出，这里的标准错误会在子进程退出前写满。
            Console.OutputEncoding = new System.Text.UTF8Encoding(false);
            Console.Error.WriteLine(new string('X', 256 * 1024));
            Console.WriteLine(new string('Y', 256 * 1024));
            Console.Error.WriteLine("模型正在使用");
            Environment.ExitCode = 1;
            return true;
        }
        if (args.Contains("--import-model"))
        {
            using var gate = EventWaitHandle.OpenExisting(File.ReadAllText(Path.Combine(directory, "import.block")));
            File.WriteAllText(Path.Combine(directory, "import.ready"), "");
            if (!gate.WaitOne(TimeSpan.FromSeconds(15))) return true;
            Console.WriteLine(JsonSerializer.Serialize(new object[] {
                new { success = true, architecture = "RCAN", backends = new[] { "cuda" } },
                new { success = false, source = Path.Combine(directory, "补帧.pth"), error = "无效权重" }
            }));
            Environment.ExitCode = 2;
            return true;
        }
        if (args.Contains("--update-user-model"))
        {
            File.WriteAllText(Path.Combine(directory, "saved.json"), JsonSerializer.Serialize(args));
            using var gate = EventWaitHandle.OpenExisting(File.ReadAllText(Path.Combine(directory, "save.block")));
            gate.WaitOne(TimeSpan.FromSeconds(10));
            return true;
        }
        if (args.Contains("--list-user-models"))
        {
            Console.WriteLine("[]");
            return true;
        }
        var backend = args.Last();
        var kind = check ? "check" : args.Contains("-interp-backend") ? "interp" : "upscale";
        var key = $"{kind}-{backend}";
        File.WriteAllText(Path.Combine(directory, $"{key}-{Environment.ProcessId}.call"), string.Join(" ", args));
        if (File.Exists(Path.Combine(directory, key + ".block")))
        {
            using var release = EventWaitHandle.OpenExisting(File.ReadAllText(Path.Combine(directory, key + ".block")));
            release.WaitOne(TimeSpan.FromSeconds(20));
        }
        if (check)
        {
            Console.OutputEncoding = new System.Text.UTF8Encoding(false);
            if (backend == "cuda") Console.Error.WriteLine("  [缺失] 推理后端依赖 : cuda  (ImportError)");
            if (backend == "onnx") Console.Error.WriteLine("  [缺失] 模型库 : models");
            if (backend == "rtxvsr") Console.Error.WriteLine("sidecar startup failed");
            Environment.ExitCode = backend == "ncnn" ? 0 : 1;
            return true;
        }
        if (backend == "onnx") Console.WriteLine("[]");
        else Console.WriteLine(JsonSerializer.Serialize(new[] { new {
            id = key, displayName = key, scale = kind == "interp" ? 1 : 2, architecture = "Probe", source = "discovered"
        }}));
        return true;
    }

    static void RunCatalogChecks(Assembly assembly)
    {
        if (LakeUI.GlobalOptions.ActiveBackend is null && LakeUI.GlobalOptions.RequestedBackend is null)
            LakeUI.GlobalOptions.SetRenderBackendAsync(LakeUI.RenderBackend.Direct3D11).GetAwaiter().GetResult();
        var config = Activator.CreateInstance(assembly.GetType("videoenhancer.PluginConfig")!)!;
        var core = Directory.CreateDirectory(Path.GetDirectoryName((string)Get(config, "ExePath"))!).FullName;
        foreach (var file in Directory.GetFiles(AppContext.BaseDirectory, "ModelMetadataUi.*"))
            File.Copy(file, Path.Combine(core, file.EndsWith(".exe") ? "videoenhancer.exe" : Path.GetFileName(file)));
        using var panel = (Control)Activator.CreateInstance(assembly.GetType("videoenhancer.PluginPanel")!, config, true)!;
        using var host = new Form { Width = 1120, Height = 740 };
        host.Controls.Add(panel);
        host.Show();
        panel.CreateControl();
        string[] Calls(string key) => Directory.GetFiles(core, key + "-*.call");
        object[] Entries(string field) => ((IEnumerable)Field(panel, field)).Cast<object>().ToArray();
        var gate = "ve-" + Guid.NewGuid().ToString("N");
        using var release = new EventWaitHandle(false, EventResetMode.ManualReset, gate);
        var exe = (string)Get(config, "ExePath");
        string Status() => (string)Get(Field(panel, "_lblStatus"), "Text");
        string CheckBackend(string backend)
        {
            Set(config, "Backend", backend);
            Call(panel, "RunEnvironmentCheck", exe);
            Application.DoEvents();
            PumpUntil(() => Calls("check-" + backend).Length != 0 && !Status().Contains("正在检查运行环境"), 10000);
            return Status();
        }
        var missing = CheckBackend("cuda");
        Check(missing.Contains("环境检测未通过") && missing.Contains("推理后端依赖"), "CUDA 依赖缺失不能误报为就绪");
        var crash = CheckBackend("rtxvsr");
        Check(crash.Contains("未通过") && crash.Contains("sidecar startup failed"), "显示自检进程的失败原因");
        Check(CheckBackend("onnx").Contains("基础环境已就绪"), "只缺模型时仍可进入下载页");
        Check(CheckBackend("ncnn").Contains("环境检测通过"), "自检成功");
        File.WriteAllText(Path.Combine(core, "check-ncnn.block"), gate);
        var initial = Calls("check-ncnn").Single();
        Call(panel, "RunEnvironmentCheck", exe);
        PumpUntil(() => Calls("check-ncnn").Length == 2, 10000);
        using var blocked = Process.GetProcessById(int.Parse(Path.GetFileNameWithoutExtension(
            Calls("check-ncnn").Single(f => f != initial)).Split('-').Last()));
        var stop = (Task<bool>)Call(panel, "StopEnvironmentCheckAsync");
        PumpUntil(() => stop.IsCompleted, 10000);
        Check(stop.Result && blocked.HasExited, "更新前已异步停止被阻塞的自检");
        File.WriteAllText(Path.Combine(core, "upscale-ncnn.block"), gate);
        File.WriteAllText(Path.Combine(core, "interp-cuda.block"), gate);
        Set(config, "Backend", "ncnn");
        Set(config, "InterpBackend", "cuda");
        Call(panel, "RefreshModels");
        PumpUntil(() => Calls("upscale-ncnn").Length == 1 && Calls("interp-cuda").Length == 1, 10000);
        var children = new[] { "upscale-ncnn", "interp-cuda" }.Select(key =>
            Process.GetProcessById(int.Parse(Path.GetFileNameWithoutExtension(Calls(key).Single()).Split('-').Last()))).ToList();
        try
        {
            Call(panel, "OnModelComboClicked", panel, EventArgs.Empty);
            Set(config, "Backend", "cuda");
            Set(config, "InterpBackend", "ncnn");
            Call(panel, "RefreshUpscaleModels");
            Call(panel, "RefreshInterpModels");
            release.Set();
            PumpUntil(() => (bool)Field(panel, "_modelsLoaded") && (bool)Field(panel, "_interpModelsLoaded"), 10000);
            Check((string)Get(config, "Model") == "upscale-cuda" && (string)Get(config, "InterpModel") == "interp-ncnn",
                "快速切换两个后端只应用最新结果");
            Check(children.All(child => child.WaitForExit(5000)) && Calls("upscale-ncnn").Length == 1,
                "重复点击合并查询，过期目录进程退出");
        }
        finally
        {
            release.Set();
            foreach (var child in children) child.Dispose();
        }
        // 空列表的 ModernComboBox 只触发 Click。第一次点击应在查询返回后直接打开分组菜单。
        Call(panel, "RefreshUpscaleModels");
        Call(panel, "OnModelComboClicked", Field(panel, "_cmbModel"), EventArgs.Empty);
        PumpUntil(() => (bool)Field(panel, "_modelsLoaded"), 10000);
        Application.DoEvents();
        Check(Field(panel, "_modelMenu") is not null, "点击空模型框后显示分组菜单");
        var popup = (Form)Field(Field(panel, "_modelMenu"), "当前弹出窗口");
        Check(popup.Visible, "模型菜单可见");
        Set(config, "Backend", "onnx");
        Call(panel, "RefreshUpscaleModels");
        var combo = Field(panel, "_cmbModel");
        PumpUntil(() => ((string)Get(combo, "WaterText")).Contains("未找到"), 10000);
        Check(Calls("upscale-onnx").Length == 1 && Entries("_modelCatalog").Length == 0 &&
              ((IEnumerable)Get(combo, "Items")).Cast<object>().Count() == 0, "空目录只读一次并清除旧选择");
        Check(Field(panel, "_modelMenu") is null, "切换后端释放原菜单引用");
        PumpUntil(() => !popup.Visible);
        Check(!popup.Visible, "切换后端关闭原菜单");
        var previous = Calls("upscale-ncnn").Single();
        release.Reset();
        Set(config, "Backend", "ncnn");
        Call(panel, "RefreshUpscaleModels");
        PumpUntil(() => Calls("upscale-ncnn").Length == 2, 10000);
        var next = Calls("upscale-ncnn").Single(file => file != previous);
        var pid = int.Parse(Path.GetFileNameWithoutExtension(next).Split('-').Last());
        using var pending = Process.GetProcessById(pid);
        var checks = Calls("check-ncnn");
        Call(panel, "RunEnvironmentCheck", exe);
        PumpUntil(() => Calls("check-ncnn").Length == checks.Length + 1, 10000);
        using var checking = Process.GetProcessById(int.Parse(Path.GetFileNameWithoutExtension(
            Calls("check-ncnn").Except(checks).Single()).Split('-').Last()));
        panel.Dispose();
        Check(pending.WaitForExit(5000), "销毁面板终止查询");
        Check(checking.WaitForExit(5000), "销毁面板终止自检");
        release.Set();
        RunCatalogEditChecks(assembly, config, core, host);
        Console.WriteLine("CATALOG_TESTS_PASS");
    }

    static void RunCatalogEditChecks(Assembly assembly, object config, string core, Form host)
    {
        var run = (Task<string>)SharedCall(assembly.GetType("videoenhancer.ModelCatalogClient")!,
            "CheckedOutputAsync", Path.Combine(core, "videoenhancer.exe"),
            new[] { "--delete-user-model", "模拟删除" }, null, CancellationToken.None, 10000);
        PumpUntil(() => run.IsCompleted, 12000);
        Check(run.Exception?.GetBaseException().Message == "模型正在使用", "大量诊断输出下仍返回删除失败原因");
        using var panel = (Control)Activator.CreateInstance(assembly.GetType("videoenhancer.PluginPanel")!, config, true)!;
        host.Controls.Add(panel);
        panel.CreateControl();
        // 用收集地址的委托验证真实菜单点击，不启动浏览器。
        var openedPages = new List<string>();
        var sourceMenu = SharedCall(panel.GetType(), "BuildTestedModelMenu", new Action<string>(openedPages.Add));
        var groups = ((IEnumerable)Get(sourceMenu, "Items")).Cast<object>().ToArray();
        Check(groups.Length == 4 && openedPages.Count == 0, "模型来源只在用户点击后打开");
        var pages = new Dictionary<string, Uri>();
        foreach (var group in groups)
        {
            var choices = Get(group, "SubMenu");
            var items = choices == null ? new[] { group } : ((IEnumerable)Get(choices, "Items")).Cast<object>();
            foreach (var item in items)
            {
                var count = openedPages.Count;
                Call(item, "PerformClick");
                if (openedPages.Count != count + 1) throw new Exception("来源菜单未打开对应页面");
                pages.Add((string)Get(item, "Text"), new Uri(openedPages.Last()));
            }
        }
        Check(pages.Count == 13 && openedPages.Distinct().Count() == 13 &&
              pages.Values.All(uri => uri.Scheme == "https" && uri.Host is "github.com" or "huggingface.co" or "openmodeldb.info") &&
              pages.Single(p => p.Key.StartsWith("StarSample V2 Lite ·")).Value.AbsolutePath.EndsWith("/tag/v2.0_Lite") &&
              pages.Single(p => p.Key.StartsWith("AnimeSharpV4")).Value.AbsolutePath.EndsWith("/tag/2x-AnimeSharpV4") &&
              pages.Single(p => p.Key.StartsWith("FlashVSR 1.1")).Value.AbsolutePath.StartsWith("/JunhaoZhuang/FlashVSR-v1.1/tree/"),
              "按模型和版本打开对应发布页");
        var model = Activator.CreateInstance(assembly.GetType("videoenhancer.UserModelItem")!)!;
        Set(model, "Id", "sample");
        Set(model, "DisplayName", "测试模型");
        Set(model, "Task", "upscale");
        Set(model, "Architecture", "RCAN 轻量");
        Set(model, "Scale", 2);
        Set(model, "Backends", new string[] { "cuda" });
        var list = Field(panel, "_importModelList");
        var row = new LakeUI.UltraDetailListView.ListItem { Tag = model };
        var click = new LakeUI.UltraDetailListView.ListItemEventArgs(row, 0);
        void Edit() => Call(panel, "OnImportModelDoubleClick", list, click);

        // 后台导入或删除尚未落盘时，双击旧列表不能再打开写入同一份清单的窗口。
        var importGate = "ve-import-" + Guid.NewGuid().ToString("N");
        using var imported = new EventWaitHandle(false, EventResetMode.ManualReset, importGate);
        File.WriteAllText(Path.Combine(core, "import.block"), importGate);
        Call(panel, "SetImportSource", core);
        Call(panel, "OnImportModelClick", panel, EventArgs.Empty);
        PumpUntil(() => File.Exists(Path.Combine(core, "import.ready")), 10000);
        var opened = false;
        panel.BeginInvoke(new Action(() =>
        {
            var editor = Application.OpenForms.Cast<Form>().SingleOrDefault(f => f.Text == "修正模型能力 - 测试模型");
            opened = editor != null;
            editor?.Close();
        }));
        Edit();
        Application.DoEvents();
        imported.Set();
        PumpUntil(() => !(bool)Field(panel, "_modelImportBusy"), 10000);
        Check(!opened, "模型清单更新期间不能同时修正能力");
        var status = (string)Get(Field(panel, "_lblImportStatus"), "Text");
        Check(status.Contains("已导入 1 个，1 个失败") && status.Contains("补帧.pth") &&
              status.Contains("无效权重"), "部分导入成功时同时保留安装数量、失败文件和原因");

        var signal = "ve-save-" + Guid.NewGuid().ToString("N");
        using var release = new EventWaitHandle(false, EventResetMode.ManualReset, signal);
        File.WriteAllText(Path.Combine(core, "save.block"), signal);
        bool responsive = false;
        panel.BeginInvoke(new Action(() =>
        {
            var dialog = Application.OpenForms.Cast<Form>().Single(f => f.Text == "修正模型能力 - 测试模型");
            var save = Descendants(dialog).Single(button => button.Text == "保存修正");
            typeof(Control).GetMethod("OnClick", Flags)!.Invoke(save, new object[] { EventArgs.Empty });
            // 模拟保存进程等待放行时，窗口仍需处理下一条消息。
            dialog.BeginInvoke(new Action(() =>
            {
                responsive = !save.Enabled && save.Text == "保存中…";
                release.Set();
            }));
        }));
        Edit();
        var args = JsonSerializer.Deserialize<string[]>(File.ReadAllText(Path.Combine(core, "saved.json")))!;
        Check(responsive && args.Contains("RCAN 轻量") && args.Contains("cuda") &&
              args[Array.IndexOf(args, "--user-scale") + 1] == "2", "保存修正时窗口响应且参数完整");
    }
}
