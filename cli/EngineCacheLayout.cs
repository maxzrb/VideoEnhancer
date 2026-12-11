using System.Security.Cryptography;
using System.Text;

namespace VideoEnhancer;

/// <summary>
/// 统一管理各类推理引擎产物。缓存只按新布局读取，不迁移或复用旧目录。
/// </summary>
internal static class EngineCacheLayout
{
    internal const string RootName = "Engine-Cache";
    internal const string TensorRtAutoName = "TensorRT-Auto";
    internal const string TensorRtPersonalizedName = "TensorRT-Personalized";
    internal const string RifeName = "RIFE";
    private const string ReadmeName = "README.txt";

    internal static string Root(string modelsDirectory) =>
        Path.Combine(modelsDirectory, RootName);

    internal static string TensorRtAuto(string modelsDirectory) =>
        Path.Combine(Root(modelsDirectory), TensorRtAutoName);

    internal static string TensorRtPersonalized(string modelsDirectory) =>
        Path.Combine(Root(modelsDirectory), TensorRtPersonalizedName);

    internal static string Rife(string modelsDirectory) =>
        Path.Combine(Root(modelsDirectory), RifeName);

    /// <summary>创建固定缓存目录和说明文件；旧缓存目录不参与迁移。</summary>
    internal static void Ensure(string modelsDirectory)
    {
        Directory.CreateDirectory(TensorRtAuto(modelsDirectory));
        Directory.CreateDirectory(TensorRtPersonalized(modelsDirectory));
        Directory.CreateDirectory(Rife(modelsDirectory));
        var readme = Path.Combine(Root(modelsDirectory), ReadmeName);
        if (!File.Exists(readme))
        {
            File.WriteAllText(readme,
                "3FUI 引擎缓存\r\n" +
                "================\r\n" +
                "全部推理引擎集中在此目录；缓存可整体删除，下次任务会自动重建。\r\n\r\n" +
                "TensorRT-Auto\\          超分任务按显卡、尺寸和参数自动构建的 Engine\r\n" +
                "TensorRT-Personalized\\  模型转换页手动生成的 Engine\r\n" +
                "RIFE\\                   RIFE 补帧 flow/encode Engine，按模型分目录\r\n",
                new UTF8Encoding(false));
        }
    }

    /// <summary>
    /// RIFE 的 Engine 文件名已经包含权重、尺寸、显卡和运行时指纹；
    /// 这里再按模型路径分出稳定子目录，避免多个 RIFE 模型的缓存互相清理。
    /// </summary>
    internal static string RifeModel(string modelPath, string modelsDirectory)
    {
        var fullModelPath = Path.GetFullPath(modelPath);
        var fullModelsDirectory = Path.GetFullPath(modelsDirectory);
        var relative = Path.GetRelativePath(fullModelsDirectory, fullModelPath);
        var identity = relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal)
            || Path.IsPathRooted(relative)
            ? fullModelPath
            : relative;
        var hash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(identity.ToUpperInvariant())))[..12].ToLowerInvariant();
        var baseName = SafeComponent(Path.GetFileNameWithoutExtension(fullModelPath), 48);
        return Path.Combine(Rife(modelsDirectory), baseName + "__" + hash);
    }

    /// <summary>创建并返回指定模型所属的 RIFE Engine 目录。</summary>
    internal static string PrepareRife(string modelPath, string modelsDirectory)
    {
        var directory = RifeModel(modelPath, modelsDirectory);
        Directory.CreateDirectory(directory);
        return directory;
    }

    private static string SafeComponent(string value, int maxLength)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var builder = new StringBuilder(value.Length);
        foreach (var ch in value.Trim())
            builder.Append(char.IsWhiteSpace(ch) || invalid.Contains(ch) ? '-' : ch);
        var result = builder.ToString().Trim('-', '.');
        if (result.Length == 0) result = "model";
        return result.Length <= maxLength ? result : result[..maxLength];
    }
}
