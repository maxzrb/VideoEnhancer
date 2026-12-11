using System.Reflection;
using Microsoft.Win32;

partial class Program
{
    static void RunShellMenuChecks(Assembly plugin)
    {
        var menuType = plugin.GetType("videoenhancer.ShellUpscaleMenu")!;
        var modelType = plugin.GetType("videoenhancer.ShellUpscaleModel")!;
        var listType = typeof(List<>).MakeGenericType(modelType);
        var entries = Activator.CreateInstance(listType)!;
        var add = listType.GetMethod("Add")!;
        var expected = new[]
        {
            ("cuda", "PTH/model-cuda.pth"),
            ("tensorrt", "PTH/model-tensorrt.pth"),
            ("onnx", "ONNX/model-onnx.onnx"),
        };
        foreach (var (backend, model) in expected)
        {
            var entry = Activator.CreateInstance(modelType)!;
            Set(entry, "Backend", backend);
            Set(entry, "Model", model);
            Set(entry, "DisplayName", backend + " example");
            add.Invoke(entries, new[] { entry });
        }

        var menuKey = @"Software\VideoEnhancerTests\ShellMenu_" + Guid.NewGuid().ToString("N");
        try
        {
            menuType.GetMethod("Apply", Flags)!.Invoke(null, new object[]
            {
                Environment.ProcessPath!, entries, menuKey
            });
            using var root = Registry.CurrentUser.OpenSubKey(menuKey);
            Check(root is not null && root.GetValue("MUIVerb") as string == "超分辨率",
                "隔离右键菜单写入超分辨率主菜单");
            using var shell = root!.OpenSubKey("shell");
            var names = shell!.GetSubKeyNames().Order(StringComparer.Ordinal).ToArray();
            Check(names.SequenceEqual(new[] { "001", "002", "003" }),
                "同一右键菜单可同时存在 CUDA、TensorRT、ONNX 三个后端项");
            for (var i = 0; i < expected.Length; i++)
            {
                using var commandKey = shell.OpenSubKey(names[i] + @"\command");
                var command = commandKey?.GetValue("") as string;
                Check(command is not null &&
                      command.Contains($"-backend \"{expected[i].Item1}\"", StringComparison.Ordinal) &&
                      command.Contains($"-modelpath \"{expected[i].Item2}\"", StringComparison.Ordinal),
                    $"右键菜单项保留独立后端：{expected[i].Item1}");
            }
        }
        finally
        {
            menuType.GetMethod("Remove", Flags)!.Invoke(null, new object[] { menuKey });
            using var testParent = Registry.CurrentUser.OpenSubKey(@"Software\VideoEnhancerTests", true);
            if (testParent is not null && testParent.GetSubKeyNames().Length == 0)
                Registry.CurrentUser.DeleteSubKeyTree(@"Software\VideoEnhancerTests", false);
        }
        Check(Registry.CurrentUser.OpenSubKey(menuKey) is null,
            "隔离右键菜单测试项已清理，不影响正式菜单");
        Console.WriteLine("SHELL_MULTI_BACKEND_TESTS_PASS");
    }
}
