using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace VideoEnhancer;

/// <summary>按文件路径、大小和修改时间缓存权重预检，不改写用户能力清单。</summary>
internal static class ModelInspectionCache
{
    private static int Revision(string path) => Path.GetExtension(path).ToLowerInvariant() switch
    {
        ".onnx" => 7,
        ".pth" or ".pt" or ".ckpt" or ".safetensors" => 4,
        _ => 0,
    };

    // 只对预检时的原始能力复用清单。手改倍率、架构或后端都必须重新读取权重。
    internal static string InspectionKey(string path, ModelTraits traits)
    {
        var revision = Revision(path);
        if (revision == 0 || traits.Task == "interpolation") return "";
        var bytes = JsonSerializer.SerializeToUtf8Bytes(traits, ModelInspectionJsonContext.Default.ModelTraits);
        return $"v{revision}:" + Convert.ToHexString(SHA256.HashData(bytes));
    }

    private static string? CachePath(string path)
    {
        static string Stamp(string filePath)
        {
            var file = new FileInfo(filePath);
            return $"{file.FullName}|{file.Length}|{file.LastWriteTimeUtc.Ticks}";
        }

        var revision = Revision(path);
        string key;
        if (revision != 0 && File.Exists(path))
            key = $"v{revision}|{Stamp(path)}";
        else if (ModelImportManager.IsFlashVsrPackage(path))
            key = "flashvsr|" + string.Join("|", ModelImportManager.FlashVsrWeights(path).Select(Stamp));
        else
            return null;
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
        var directory = Path.Combine(PortablePaths.CacheRoot, "model-inspections");
        return Path.Combine(directory, hash + ".json");
    }

    private static ModelImportInspection? Read(string cache)
    {
        if (!File.Exists(cache)) return null;
        try
        {
            // 其他目录查询可在读取期间原子替换缓存，当前读取仍使用原文件句柄。
            using var input = new FileStream(cache, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
            return JsonSerializer.Deserialize(input, ModelInspectionJsonContext.Default.ModelImportInspection);
        }
        catch (JsonException)
        {
            // 中断写入的旧缓存由本次预检重建。
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine("[警告] 无法读取模型预检缓存：" + ex.Message);
            return null;
        }
    }

    internal static ModelImportInspection? Get(string path, ModelImportManager manager, UserModelRecord? user) =>
        GetMany([(path, user)], manager).GetValueOrDefault(path);

    // 冷启动按内容核对导入时的预检版本，避免为未改动的文件重新载入整张 ONNX 图。
    // 热查询只读路径、大小、修改时间对应的缓存，只有未识别的权重才进入批量预检。
    internal static Dictionary<string, ModelImportInspection> GetMany(
        IEnumerable<(string Path, UserModelRecord? User)> candidates, ModelImportManager manager)
    {
        var results = new Dictionary<string, ModelImportInspection>(StringComparer.OrdinalIgnoreCase);
        var missing = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (path, user) in candidates)
        {
            var cache = CachePath(path);
            if (cache is null) continue;
            var item = Read(cache);
            var digest = item?.Sha256 ?? "";
            var package = item is null && Directory.Exists(path);
            if ((user is not null || package) && digest.Length == 0)
            {
                try
                {
                    digest = ModelImportManager.ComputeContentHash(path);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    // 文件被占用时仍展示导入清单，不缓存本次结果，解锁后重新识别。
                    Console.Error.WriteLine($"[警告] 无法核对模型 {path}：{ex.Message}");
                    continue;
                }
                if (package)
                    item = manager.Inspect(path);
                else if (item is null && user is not null && user.InspectionKey.Length != 0
                    && digest.Equals(user.Sha256, StringComparison.OrdinalIgnoreCase)
                    && user.InspectionKey == InspectionKey(path, user))
                    item = new ModelImportInspection(user) { Path = path };
                if (item is not null)
                {
                    item.Sha256 = digest;
                    Store(path, item);
                }
            }
            if (item is null) missing[path] = digest;
            else results[path] = item;
        }
        foreach (var item in manager.InspectFiles(missing.Keys))
        {
            if (!string.IsNullOrWhiteSpace(item.Error)) continue;
            item.Sha256 = missing[item.Path];
            results[item.Path] = item;
            Store(item.Path, item);
        }
        return results;
    }

    internal static void Store(string path, ModelImportInspection inspection)
    {
        var cache = CachePath(path);
        if (cache is null || inspection.Task == "interpolation" || !string.IsNullOrEmpty(inspection.Error)) return;
        var staged = cache + "." + Guid.NewGuid().ToString("N");
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(cache)!);
            File.WriteAllText(staged, JsonSerializer.Serialize(inspection, ModelInspectionJsonContext.Default.ModelImportInspection), new UTF8Encoding(false));
            File.Move(staged, cache, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // 能力清单已经保存，缓存失败时保留已导入模型。
            Console.Error.WriteLine("[警告] 无法缓存模型预检结果：" + ex.Message);
            try { File.Delete(staged); }
            catch (Exception cleanup) when (cleanup is IOException or UnauthorizedAccessException)
            { Console.Error.WriteLine("[警告] " + cleanup.Message); }
        }
    }
}

[JsonSerializable(typeof(ModelTraits))]
[JsonSerializable(typeof(ModelImportInspection))]
internal partial class ModelInspectionJsonContext : JsonSerializerContext;
