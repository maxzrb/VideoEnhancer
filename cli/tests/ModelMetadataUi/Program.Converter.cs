using System.Diagnostics;
using System.Reflection;
using System.Text.Json;

partial class Program
{
    // 复用探针模拟耗时的 Python 编译器，回读实际穿过插件和 CLI 的参数。
    static bool RunConverterFixture(string[] args)
    {
        if (Path.GetFileName(Environment.ProcessPath) != "python.exe") return false;
        if (args.Any(arg => arg.EndsWith("waiting.pth")))
        {
            Console.WriteLine(Environment.ProcessId);
            using var stop = new ManualResetEventSlim();
            stop.Wait(TimeSpan.FromSeconds(30));
            return true;
        }
        var core = Directory.GetParent(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar))!.Parent!.FullName;
        foreach (var name in new[] { "TEMP", "TMP", "USERPROFILE", "HOME", "LOCALAPPDATA", "APPDATA",
                                     "VIDEOENHANCER_WORK_DIR", "TORCH_HOME", "PYTHONPYCACHEPREFIX", "CUDA_CACHE_PATH" })
            Check(Environment.GetEnvironmentVariable(name)?.StartsWith(core + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase) == true, name + " 位于插件内");
        if (args.Any(path => path.EndsWith("catalog-test.onnx")))
        {
            File.AppendAllText(Path.Combine(core, "import-checks.log"), (args.Length - 1) + "\n");
            var items = args.Skip(1).Select(path => new {
                path, format = "onnx", architecture = "Probe", purpose = "SR", scale = File.ReadAllText(path).Length,
                input_channels = 3, output_channels = 3, supports_half = false, supports_bfloat16 = false,
                input_multiple = 1, minimum_size = 0, square = false, tiling = "SUPPORTED", backends = new[] { "onnx" },
                error = File.ReadAllText(path) == "bad" ? "无效的模型" : ""
            }).ToArray();
            Console.WriteLine(JsonSerializer.Serialize(items));
            if (items.Any(item => item.error.Length > 0)) Environment.ExitCode = 2;
            return true;
        }
        if (args.Any(path => path.EndsWith("catalog-motion.pth")))
        {
            File.AppendAllText(Path.Combine(core, "inspection.log"), Path.GetFileName(args[0]) + "\n");
            if (Path.GetFileName(args[0]) == "inspect_interpolation_models.py")
                Console.WriteLine(JsonSerializer.Serialize(args.Skip(1).Select(path => new {
                    path, architecture = "GMFSS", base_architecture = "gmfss", cuda = true,
                    tensorrt = false, error = ""
                })));
            return true;
        }
        Console.WriteLine(JsonSerializer.Serialize(args));
        return true;
    }

    static void RunConverterChecks(Assembly assembly, string root)
    {
        var config = Activator.CreateInstance(assembly.GetType("videoenhancer.PluginConfig")!)!;
        using var panel = (System.Windows.Forms.Control)Activator.CreateInstance(
            assembly.GetType("videoenhancer.PluginPanel")!, config, true)!;
        var core = Path.GetDirectoryName((string)Get(config, "ExePath"))!;
        var python = Directory.CreateDirectory(Path.Combine(core, "python/python")).FullName;
        var backend = Directory.CreateDirectory(Path.Combine(core, "python/backend")).FullName;
        var cli = Path.Combine(root, "cli/bin/Release/net10.0-windows/win-x64");
        foreach (var file in Directory.GetFiles(cli))
            File.Copy(file, Path.Combine(core, Path.GetFileName(file)));
        foreach (var file in Directory.GetFiles(AppContext.BaseDirectory, "ModelMetadataUi.*"))
            File.Copy(file, Path.Combine(python, file.EndsWith(".exe") ? "python.exe" : Path.GetFileName(file)));
        Directory.CreateDirectory(Path.Combine(backend, "src/utils"));
        File.WriteAllText(Path.Combine(backend, "src/utils/PixelFormat.py"), "FRAME_PROTOCOL = 'rgb48-v1'");
        foreach (var name in new[] { "rve-backend.py", "rve-ordered-backend.py", "rve-segmented-backend.py",
                                     "rve-image-backend.py", "rve_output_scale.py", "convert_tensorrt.py",
                                     "prepare_rife_tensorrt.py", "inspect_interpolation_models.py", "inspect_upscale_models.py" })
            File.WriteAllText(Path.Combine(backend, name), "");
        var models = Path.Combine(core, "models");
        Directory.CreateDirectory(Path.Combine(models, "User"));
        File.WriteAllText(Path.Combine(models, "User/model-catalog.json"), """
            {"schemaVersion":1,"models":[{"id":"user","relativePath":"User/upscale/用户模型.onnx",
             "displayName":"用户模型","task":"upscale","architecture":"HAT","purpose":"SR","scale":2,
             "format":"onnx","inputMultiple":32,"sha256":"","size":0,"importedAtUtc":"","backends":["tensorrt"]}]}
            """);
        // 两个任意命名的权重只需一次批量补帧检查，重复打开目录直接命中缓存。
        var motion = Directory.CreateDirectory(Path.Combine(models, "Frame-Interpolation", "Other")).FullName;
        foreach (var name in new[] { "a-catalog-motion.pth", "b-catalog-motion.pth" })
            File.WriteAllText(Path.Combine(motion, name), "fixture");
        object[] ReadCatalog(string backendName, bool interpolation)
        {
            var pending = (Task)SharedCall(assembly.GetType("videoenhancer.ModelCatalogClient")!, "RunModelCatalogAsync",
                Path.Combine(core, "videoenhancer.exe"), backendName, interpolation, Field(panel, "_panelProcessLifetime"), CancellationToken.None);
            PumpUntil(() => pending.IsCompleted, 10000);
            pending.GetAwaiter().GetResult();
            return ((System.Collections.IEnumerable)Get(pending, "Result")).Cast<object>().ToArray();
        }
        for (var attempt = 0; attempt < 2; attempt++)
        {
            var rows = ReadCatalog("cuda", true);
            Check(File.ReadAllLines(Path.Combine(core, "inspection.log")).SequenceEqual(new[] {
                    "inspect_interpolation_models.py" }), "补帧列表仅批量检查一次，不调用超分检查器");
            Check(rows.Length == 2 && rows.All(row => (int)Get(row, "Scale") == 1 &&
                    (string)Get(row, "Architecture") == "GMFSS"),
                  "补帧列表使用权重识别结果并保持原始尺寸");
        }

        // 预检器以退出码 2 报告部分失败。有效项仍应保留，内容变化后重新检查。
        var sources = Directory.CreateDirectory(Path.Combine(Path.GetDirectoryName(core)!, "weights")).FullName;
        File.WriteAllText(Path.Combine(sources, "a-catalog-test.onnx"), "xx");
        File.WriteAllText(Path.Combine(sources, "b-catalog-test.onnx"), "xxxx");
        File.WriteAllText(Path.Combine(sources, "c-catalog-test.onnx"), "bad");
        var imported = (Tuple<int, string>)Call(panel, "RunConverterProcess", "--import-model", sources, null);
        object[] Catalog() => ReadCatalog("onnx", false);
        int[] Scales() => Catalog().Select(row => (int)Get(row, "Scale")).Order().ToArray();
        var checks = Path.Combine(core, "import-checks.log");
        Check(imported.Item1 == 2 && Scales().SequenceEqual(new[] { 2, 4 }) &&
            !Directory.EnumerateFiles(models, "c-catalog-test.onnx", SearchOption.AllDirectories).Any(),
            "批量导入只安装通过检查的模型");
        Check(File.ReadAllLines(checks).SequenceEqual(new[] { "3" }), "三个权重共享一次预检，导入后打开目录直接复用结果");
        var installed = Directory.EnumerateFiles(models, "a-catalog-test.onnx", SearchOption.AllDirectories).Single();
        File.AppendAllText(installed, "x");
        Check(Scales().SequenceEqual(new[] { 3, 4 }) && File.ReadAllLines(checks).SequenceEqual(new[] { "3", "1" }),
            "模型被替换时只重新检查变化的文件");

        string[] ConvertModel(string input, bool rife)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(input)!);
            File.WriteAllText(input, "fixture");
            var result = (Tuple<int, string>)Call(panel, "RunConverterProcess",
                rife ? "--prepare-interp-engine" : "--prepare-upscale-engine", input, null);
            if (result.Item1 != 0) throw new Exception(result.Item2);
            return JsonSerializer.Deserialize<string[]>(result.Item2.Trim().Split('\n').Last())!;
        }

        foreach (var pair in new[] { ("ONNX/RealHatGAN-JP-Illustration-2x-fix1.onnx", "16"),
                                     ("User/upscale/用户模型.onnx", "32"), ("../未登记 模型.onnx", "1") })
        {
            var input = Path.GetFullPath(Path.Combine(models, pair.Item1));
            var actual = ConvertModel(input, false);
            Check(actual.Skip(1).SequenceEqual(new[] { input, "--output-dir",
                      VideoEnhancer.EngineCacheLayout.TensorRtPersonalized(models), "--input-multiple", pair.Item2 }),
                  "中文路径与 ONNX 尺寸约束 " + pair.Item1);
        }
        var outside = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(core)!)!, "外部 权重");
        var pth = Path.Combine(outside, "model.pth");
        Check(!ConvertModel(pth, false).Contains("--input-multiple"), "PTH 不附加 ONNX 专用参数");
        var rife = Path.Combine(outside, "rife.pkl");
        var expectedCache = VideoEnhancer.EngineCacheLayout.RifeModel(rife, models);
        Check(ConvertModel(rife, true).Skip(1).SequenceEqual(new[] {
            rife, "--width", "1920", "--height", "1080", "--cache-dir", expectedCache })
            && Directory.Exists(expectedCache) && !Directory.EnumerateDirectories(outside).Any(),
            "RIFE 与实际任务共享插件内的模型缓存");

        // 独立后端的旧处理器不能原地覆盖，否则下一次增量更新会校验失败。
        var legacyHandler = Path.Combine(backend, "src/pytorch/TensorRTHandler.py");
        Directory.CreateDirectory(Path.GetDirectoryName(legacyHandler)!);
        const string oldCode = "os.remove(model_path)";
        File.WriteAllText(legacyHandler, oldCode);
        var patched = ConvertModel(pth, false);
        var overrides = Path.GetFullPath(patched[3]);
        Check(patched[0] == "-c" && patched[2] == backend
              && overrides.StartsWith(Path.Combine(core, "bin", "embedded-tools") + Path.DirectorySeparatorChar)
              && patched[4] == "src.pytorch.TensorRTHandler"
            && !File.ReadAllText(Path.Combine(overrides, patched[4], "TensorRTHandler.py")).Contains(oldCode)
              && File.Exists(patched[5]) && Path.GetFileName(patched[5]) == "convert_tensorrt.py"
              && patched[5] != Path.Combine(backend, "convert_tensorrt.py")
              && patched.Skip(6).SequenceEqual(new[] { pth, "--output-dir",
                  VideoEnhancer.EngineCacheLayout.TensorRtPersonalized(models) })
              && File.ReadAllText(legacyHandler) == oldCode,
              "旧版独立后端仅在转换进程中改用插件内的安全脚本，原文件保持不变");

        var target = panel.GetType().GetMethod("WebLinkTarget", Flags)!;
        foreach (var link in new[] { @"C:\test.txt", @"\\server\share", "file:///C:/test", "javascript:alert(1)",
                                     "ms-settings:display", "//host/path", "relative", "https://", "" })
            Check(target.Invoke(null, new object[] { link }) is null, "拒绝教程链接 " + link);
        foreach (var link in new[] { "https://example.org/doc", "http://example.org/doc" })
            Check((string)target.Invoke(null, new object[] { link })! == link, "允许教程链接 " + link);

        var log = Path.Combine(core, "logs/downloads.log");
        Directory.CreateDirectory(Path.GetDirectoryName(log)!);
        File.WriteAllBytes(log, new byte[2 * 1024 * 1024]);
        panel.GetType().GetMethod("WriteDownloadLog", Flags)!.Invoke(null, new object[] { "新记录" });
        Check(File.ReadAllText(log) == "新记录", "插件清理超限下载日志");

        var waiting = Path.Combine(outside, "waiting.pth");
        File.WriteAllText(waiting, "fixture");
        var ready = new TaskCompletionSource<int>();
        var task = Task.Run(() => Call(panel, "RunConverterProcess", "--prepare-upscale-engine", waiting,
            new Action<string>(line => ready.TrySetResult(int.Parse(line)))));
        Check(ready.Task.Wait(TimeSpan.FromSeconds(10)), "编译子进程已启动");
        using var compiler = Process.GetProcessById(ready.Task.Result);
        panel.Dispose();
        Check(compiler.WaitForExit(5000) && task.Wait(5000), "释放面板后 CLI 和编译子进程全部退出");
        Console.WriteLine("CONVERTER_TESTS_PASS");
    }
}
