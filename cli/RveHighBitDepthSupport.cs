using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace VideoEnhancer;

/// <summary>在启动推理前同步与入口脚本配套的 RGB48 核心，避免混用帧协议。</summary>
internal static class RveHighBitDepthSupport
{
    private const string ResourcePrefix = "VideoEnhancer.Embedded.RveHighBitDepth/";
    private const string ManagedMarker = ".videoenhancer-rgb48-owner";

    internal static bool IsManaged(string backendDirectory)
    {
        var marker = Path.Combine(backendDirectory, ManagedMarker);
        return File.Exists(marker) && File.ReadAllText(marker, Encoding.UTF8).Trim() == "cli";
    }

    internal static void MarkManaged(string backendDirectory)
    {
        var marker = Path.Combine(backendDirectory, ManagedMarker);
        if (!File.Exists(marker)) File.WriteAllText(marker, "cli\n", new UTF8Encoding(false));
    }

    internal static void ValidateExternal(string backendDirectory)
    {
        var protocol = File.ReadAllText(Path.Combine(backendDirectory, "src", "utils", "PixelFormat.py"), Encoding.UTF8);
        if (!Regex.IsMatch(protocol, "FRAME_PROTOCOL\\s*=\\s*['\"]rgb48-v1['\"]"))
            throw new InvalidOperationException("独立高位深后端缺少配套的 rgb48-v1 修订标记，请完整安装修订后端；现有脚本未改动");
        foreach (var file in new[] { "rve-backend.py", "rve-ordered-backend.py", "rve-segmented-backend.py",
                                    "rve-image-backend.py", "rve_output_scale.py", "convert_tensorrt.py" })
            if (!File.Exists(Path.Combine(backendDirectory, file)))
                throw new FileNotFoundException("独立高位深后端不完整，现有脚本未改动：" + file);
    }

    // 独立后端会核对增量更新前的文件哈希。只对已核对过的版本启用进程内替换，
    // 后续独立组件带有自己的改动时，直接使用新组件，保留原目录的完整性。
    private static readonly (string Module, string Hash)[] RenderModules =
    [
        ("src.temporal_video", "5B7D77F87953F34A49A8221888E06CACBA6C5EBA97AA339DDD47D56E6E8C59F0"),
        ("src.FFmpegBuffers", "6CDE4F07FC479D3A5C63A081EE505435869FE3AABEF3DC007055051F04C6B660"),
        ("src.utils.VideoInfo", "ADE233206E7478F57F9C8DBE4ADECB4EF4AABA270729889683AD36D1FD08F54D"),
        ("src.utils.Frame", "7127C7DAD71D4021E4AB491C78A35AE2F55DA01D011B047253AAF80AE0060A27"),
        ("src.utils.PixelFormat", "35325294C6CF9E37283580E902B6F48FA73EB3816DD2961CA25F066899F9C95E"),
        ("src.onnx.UpscaleONNX", "37DA8C1229F84761D275EC10966583121023CFEF9D046B2822F206FC75706CD5"),
        ("src.pytorch.TorchUtils", "C644E87425C7E596D531023E4EA8205CC91FFCDDDC4041CCE6A898DDD3FB6540"),
        ("src.pytorch.InterpolateGMFSS", "E9B635C66932088C89B7DB3F612F9C3E9CD9E3F13D029D214404FC252EEBE0D8"),
        ("src.ncnn.UpscaleNCNN", "B1DABD203C32FB41783EACFC85829C8E68878BEEE48B434C1F99027FB1679F89"),
        ("src.ncnn.UpscaleFloat", "195C1C45D63988D97985A8D0C3C10FBEA0B2E763DD7BC6F21306755D37252086"),
        ("src.ncnn.InterpolateNCNN", "C3C943D77D120E916FBDF1080AD30CDF962F4BCE8D5BC036EEB81DE6DEC257AA"),
    ];

    private const string UpscaleTorch = "src.pytorch.UpscaleTorch";
    private const string UpscaleTorchHash = "11616A8B429F7221C74A02935F1063686B8EF48392237F5253882E5ADB4E777E";

    private static bool Matches(string path, string hash)
    {
        if (!File.Exists(path)) return false;
        using var file = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(file)) == hash;
    }

    internal static bool UseBundledRunner(string path)
    {
        return Path.GetFileName(path) switch
        {
            "rve-segmented-backend.py" => Matches(path, "FCAAA170A7C4DAA51EB2B3D85676620FA9D4DAE41A9ADF0E16C509484C9B970A")
                && UseBundledRunner(Path.Combine(Path.GetDirectoryName(path)!, "rve-image-backend.py")),
            "rve-image-backend.py" => Matches(path, "C3BD09A6DDD463D98FF02CBE48D6BC29BFF2EEA2C75CA9581FD3B5EF4101FB4C"),
            "rve-ordered-backend.py" => Matches(path, "380D44C7C4D9F9E232810EE29DD0BE1BFE2C9E47834F0F282444D96A58D0005B"),
            "rve-flashvsr-backend.py" => Matches(path, "1B3A4E5D3E42D644FBAC92F73E9A07A15D4C67B2BBA4DBD6F5671D6C4FC90109"),
            "inspect_upscale_models.py" => Matches(path, "13DBCD2DC2096E2DF2BE245FC533BB3374D3EABC6E34940190EF2A5036B83BB6"),
            "convert_tensorrt.py" => Matches(path, "AEF19870FB8425D6EE3D7A7345798569F37639F581126F0E5F5794D8C23E93C1"),
            _ => false
        };
    }

    internal static bool PrepareModules(ProcessStartInfo start, string version, bool rendering, bool tensorRt)
    {
        var backend = Path.Combine(PortablePaths.CoreRoot, "python", "backend");
        if (IsManaged(backend)) return false;
        var modules = new List<string>();
        if (rendering)
        {
            if (Matches(Path.Combine(backend, "src/pytorch/InterpolateTorch.py"),
                    "C7EEF8551C75B5B2BF0A650EC430B7C2456F75E313D7AD2CF352D1EBE0896061"))
            {
                modules.Add("src.pytorch.InterpolateTorch");
                modules.Add("src.pytorch.InterpolateGimmVideo");
                modules.Add("src.pytorch.FlowFormer");
            }
            foreach (var (module, hash) in RenderModules)
            {
                var path = Path.Combine(backend, module.Replace('.', '/') + ".py");
                if (Matches(path, hash)) modules.Add(module);
            }
        }
        if (Matches(Path.Combine(backend, "src/pytorch/UpscaleTorch.py"), UpscaleTorchHash))
            modules.Add(UpscaleTorch);
        if (modules.Contains(UpscaleTorch) || modules.Contains("src.onnx.UpscaleONNX"))
            modules.Add("src.utils.TiledInference");

        const string tensorRtModule = "src.pytorch.TensorRTHandler";
        if (tensorRt)
        {
            var path = Path.Combine(backend, "src/pytorch/TensorRTHandler.py");
            if (File.Exists(path) && File.ReadAllText(path).Contains("os.remove(model_path)", StringComparison.Ordinal))
                modules.Add(tensorRtModule);
        }
        if (modules.Count == 0) return false;

        var assembly = Assembly.GetExecutingAssembly();
        var resources = assembly.GetManifestResourceNames();
        var directory = Path.Combine(PortablePaths.EmbeddedToolsRoot(version), "rve");
        foreach (var module in modules)
        {
            var relative = module.Replace('.', '/') + ".py";
            var resource = resources.Single(name => name.Replace('\\', '/') == ResourcePrefix + relative);
            // 每个模块独占一个搜索目录，旧缓存里的相邻文件不能遮住新版后端。
            InstallModule(assembly, resource, Path.Combine(directory, module, Path.GetFileName(relative)));
        }
        start.ArgumentList.Add("-c");
        start.ArgumentList.Add("""
            import importlib, os, runpy, sys
            sys.path.insert(0, sys.argv[1])
            for module in sys.argv[3].split(','):
                package = importlib.import_module(module.rpartition('.')[0])
                package.__path__ = [os.path.join(sys.argv[2], module), *package.__path__]
            sys.argv = sys.argv[4:]
            runpy.run_path(sys.argv[0], run_name="__main__")
            """);
        start.ArgumentList.Add(backend);
        start.ArgumentList.Add(directory);
        start.ArgumentList.Add(string.Join(',', modules));
        return modules.Contains(tensorRtModule);
    }

    internal static void Install(string backendDirectory)
    {
        if (!File.Exists(Path.Combine(backendDirectory, "rve-backend.py"))) return;
        var versionFile = Path.Combine(backendDirectory, "src", "version.py");
        if (!File.Exists(versionFile) || !File.ReadAllText(versionFile, Encoding.UTF8)
                .Contains("2.4.1-dev17", StringComparison.Ordinal))
            throw new InvalidOperationException("16bit核心补丁需要配套的 RVE 2.4.1-dev17 后端，请先更新后端组件");

        // 先记录所有权；若中途写入失败，下次启动仍会重试完整同步。
        MarkManaged(backendDirectory);
        var assembly = Assembly.GetExecutingAssembly();
        foreach (var resourceName in assembly.GetManifestResourceNames()
                     .Where(name => name.StartsWith(ResourcePrefix, StringComparison.Ordinal))
                     .Order(StringComparer.Ordinal))
        {
            var relative = resourceName[ResourcePrefix.Length..].Replace('\\', '/');
            var destination = Path.Combine(backendDirectory, relative.Replace('/', Path.DirectorySeparatorChar));
            InstallModule(assembly, resourceName, destination);
        }
    }

    internal static void InstallModule(Assembly assembly, string resourceName, string destination)
    {
        using var resource = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException("内置工具资源不存在：" + resourceName);
        if (File.Exists(destination))
        {
            using var existing = new FileStream(destination, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
            var matches = SHA256.HashData(resource).AsSpan().SequenceEqual(SHA256.HashData(existing));
            if (matches) return;
            resource.Position = 0;
        }
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        var staged = destination + ".rgb48-" + Guid.NewGuid().ToString("N");
        try
        {
            using (var output = File.Create(staged)) resource.CopyTo(output);
            File.Move(staged, destination, true);
        }
        finally
        {
            File.Delete(staged);
        }
    }
}
