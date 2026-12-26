namespace VideoEnhancer;

/// <summary>
/// 解析 FFmpeg 选项及其流类型、流索引。例如 -b:v:0 的选项名是 b，
/// 流类型是视频、流序是 0；-preset:v:0 的选项名是 preset。规范化只供
/// 内部能力匹配，绝不改写通用路径收到的原始参数和参数值。
/// </summary>
internal readonly record struct FfmpegOptionSpec(
    string OptionName,
    string StreamType,
    string StreamIndex,
    string InlineValue)
{
    internal bool IsVideoScoped => StreamType == "v";

    // 插件固定将处理后的视频作为输出第 0 路，排除音频、字幕和其他视频流。
    internal bool AppliesToFirstVideo =>
        StreamType is "" or "v" && StreamIndex is "" or "0";

    internal static bool TryParse(string token, out FfmpegOptionSpec spec)
    {
        spec = default;
        if (string.IsNullOrWhiteSpace(token) || !token.StartsWith('-')) return false;

        var raw = token.TrimStart('-');
        if (raw.Length == 0) return false;
        var inlineValue = "";
        var equals = raw.IndexOf('=');
        if (equals >= 0)
        {
            inlineValue = raw[(equals + 1)..];
            raw = raw[..equals];
        }

        var parts = raw.Split(':');
        // 保留选项名原始大小写。NVENC 的 init_qpP/init_qpB/init_qpI 等
        // AVOption 区分大小写，转发给后端时必须原样使用。
        var name = parts[0];
        if (name.Length == 0) return false;

        var streamType = "";
        var streamIndex = "";
        if (parts.Length > 1)
        {
            var second = parts[1].ToLowerInvariant();
            if (second is "v" or "a" or "s" or "d" or "t")
            {
                streamType = second;
                if (parts.Length > 2) streamIndex = parts[2];
            }
            else
            {
                streamIndex = parts[1];
            }
        }

        spec = new FfmpegOptionSpec(name, streamType, streamIndex, inlineValue);
        return true;
    }
}
