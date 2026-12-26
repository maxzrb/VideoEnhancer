using System.Reflection;
using System.Text.Json;

namespace VideoEnhancer;

/// <summary>随程序发布的模型能力清单，避免从文件名猜测已知模型的倍率和输入约束。</summary>
internal static class ModelCapabilityCatalog
{
    private const string ResourceName = "VideoEnhancer.Embedded.model-capabilities.json";
    private static readonly Lazy<CatalogDocument> Document = new(Load);

    internal static IReadOnlyList<ModelCapability> Models => Document.Value.Models;

    internal static bool TryGet(string modelPath, string modelsDirectory, out ModelCapability capability)
    {
        if (!string.IsNullOrWhiteSpace(modelsDirectory)
            && UserModelCatalog.TryGet(modelPath, modelsDirectory, out var user))
        {
            var path = Path.IsPathRooted(modelPath) ? modelPath : Path.Combine(modelsDirectory, user.RelativePath);
            var inspected = user.Task == "interpolation" ? null : Program.InspectModelCached(path, user);
            capability = new ModelCapability
            {
                Model = user.RelativePath,
                Scale = user.Task == "interpolation" ? user.Scale :
                    inspected?.Scale ?? NcnnModelSignatures.Get(path)?.Scale ?? user.Scale,
                Architecture = user.Architecture,
                Backends = user.Backends,
                InputMultiple = InputAlignment(user, inspected),
                MinimumSize = inspected?.MinimumSize ?? user.MinimumSize,
                InferenceScales = user.Backends.Contains("flashvsr", StringComparer.OrdinalIgnoreCase) ? [2, 4] : [],
            };
            return true;
        }
        if (TryGetBuiltIn(modelPath, modelsDirectory, out capability)) return true;
        // 手动放入 ONNX 目录的文件和转换页选择的文件也需要图本身的输入约束。
        if (Path.IsPathFullyQualified(modelPath) && Path.GetExtension(modelPath).Equals(".onnx", StringComparison.OrdinalIgnoreCase)
            && Program.InspectModelCached(modelPath) is { } model)
        {
            capability = new ModelCapability
            {
                Model = modelPath, Architecture = model.Architecture, Scale = model.Scale,
                Backends = model.Backends, InputMultiple = model.InputMultiple, MinimumSize = model.MinimumSize,
            };
            return true;
        }
        return false;
    }

    // 旧清单可能把动态 ONNX 的尺寸倍数记录为 1。保留用户设置中满足原生约束的倍数。
    internal static int InputAlignment(UserModelRecord? user, ModelImportInspection? inspected)
    {
        var declared = Math.Max(1, user?.InputMultiple ?? 1);
        if (user is not null && inspected?.Format != "onnx") return declared;
        var native = Math.Max(1, inspected?.InputMultiple ?? 1);
        return declared % native == 0 ? declared : native;
    }

    internal static bool TryGetBuiltIn(string modelPath, string modelsDirectory, out ModelCapability capability)
    {
        var key = NormalizeKey(modelPath, modelsDirectory);
        if (Document.Value.ByModel.TryGetValue(key, out capability!))
        {
            return true;
        }
        // TensorRT 自动缓存文件以源模型名开头，后接 __input-* 等构建参数。
        var tensorRtAutoPrefix = EngineCacheLayout.RootName + "/" + EngineCacheLayout.TensorRtAutoName + "/";
        if (key.StartsWith(tensorRtAutoPrefix, StringComparison.OrdinalIgnoreCase))
        {
            var cacheStem = key[(key.LastIndexOf('/') + 1)..];
            var separator = cacheStem.IndexOf("__", StringComparison.Ordinal);
            if (separator > 0)
            {
                return Document.Value.ByModel.TryGetValue("PTH/" + cacheStem[..separator], out capability!);
            }
        }
        capability = null!;
        return false;
    }

    internal static string NormalizeKey(string modelPath, string modelsDirectory)
    {
        var value = (modelPath ?? string.Empty).Trim().Trim('"');
        if (Path.IsPathRooted(value) && !string.IsNullOrWhiteSpace(modelsDirectory))
        {
            try
            {
                var relative = Path.GetRelativePath(Path.GetFullPath(modelsDirectory), Path.GetFullPath(value));
                if (!relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal)
                    && !relative.Equals("..", StringComparison.Ordinal))
                {
                    value = relative;
                }
            }
            catch
            {
                // 路径格式异常时保留原值，交给后续文件名回退逻辑处理。
            }
        }

        value = value.Replace('\\', '/').Trim('/');
        var extension = Path.GetExtension(value);
        if (extension.Equals(".pth", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".pt", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".pkl", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".ckpt", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".safetensors", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".onnx", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".engine", StringComparison.OrdinalIgnoreCase))
        {
            value = value[..^extension.Length];
        }
        return value;
    }

    private static CatalogDocument Load()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException("内置模型能力清单不存在：" + ResourceName);
        using var json = JsonDocument.Parse(stream);
        var root = json.RootElement;
        var schemaVersion = root.GetProperty("schemaVersion").GetInt32();
        if (schemaVersion != 1)
        {
            throw new InvalidOperationException("不支持的模型能力清单版本：" + schemaVersion);
        }

        var models = new List<ModelCapability>();
        foreach (var item in root.GetProperty("models").EnumerateArray())
        {
            models.Add(new ModelCapability
            {
                Model = item.GetProperty("model").GetString() ?? string.Empty,
                Scale = item.GetProperty("scale").GetInt32(),
                Architecture = item.GetProperty("architecture").GetString() ?? string.Empty,
                Backends = item.GetProperty("backends").EnumerateArray()
                    .Select(value => value.GetString() ?? string.Empty).ToArray(),
                InputMultiple = item.TryGetProperty("inputMultiple", out var multiple)
                    ? multiple.GetInt32() : 1,
                InferenceScales = item.TryGetProperty("inferenceScales", out var scales)
                    ? scales.EnumerateArray().Select(value => value.GetInt32()).ToArray() : [],
            });
        }
        var byModel = new Dictionary<string, ModelCapability>(StringComparer.OrdinalIgnoreCase);
        foreach (var capability in models)
        {
            capability.Model = NormalizeKey(capability.Model, string.Empty);
            capability.InputMultiple = Math.Max(1, capability.InputMultiple);
            if (capability.Model.Length == 0 || capability.Scale < 1 || capability.Backends.Length == 0)
            {
                throw new InvalidOperationException("模型能力清单包含无效条目：" + capability.Model);
            }
            if (!byModel.TryAdd(capability.Model, capability))
            {
                throw new InvalidOperationException("模型能力清单包含重复条目：" + capability.Model);
            }
        }
        return new CatalogDocument(models, byModel);
    }

    private sealed record CatalogDocument(
        IReadOnlyList<ModelCapability> Models,
        IReadOnlyDictionary<string, ModelCapability> ByModel);
}

internal sealed class ModelCapability
{
    public string Model { get; set; } = string.Empty;
    public int Scale { get; set; }
    public string Architecture { get; set; } = string.Empty;
    public string[] Backends { get; set; } = [];
    public int InputMultiple { get; set; } = 1;
    public int MinimumSize { get; set; }

    public int AlignSize(int length)
    {
        var size = Math.Max(length, MinimumSize);
        return (size + InputMultiple - 1) / InputMultiple * InputMultiple;
    }
    public int[] InferenceScales { get; set; } = [];
}
