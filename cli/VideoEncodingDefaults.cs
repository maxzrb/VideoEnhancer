namespace VideoEnhancer;

/// <summary>缺少视频编码器时使用 SVT-AV1 10bit 4:2:0 超分预设，避免 FFmpeg 静默选择默认编码器。</summary>
internal static class VideoEncodingDefaults
{
    internal const string Arguments = "-c:v libsvtav1 -preset:v 6 -profile:v main -crf:v 12 -pix_fmt:v yuv420p10le "
        + "-svtav1-params tune=1:lp=4";

    internal static bool HasVideoEncoder(IReadOnlyList<string> tokens) => VideoEncoder(tokens) is not null;

    internal static bool RequiresSvtY412(IReadOnlyList<string> tokens)
    {
        if (!string.Equals(VideoEncoder(tokens), "libsvtav1", StringComparison.OrdinalIgnoreCase)) return false;
        var pixelFormat = PixelFormat(tokens);
        return pixelFormat?.TrimStart('+') == "yuv444p12le";
    }

    internal static string? VideoEncoder(IReadOnlyList<string> tokens) =>
        LastVideoValue(tokens, "c", "codec", "vcodec");

    internal static string? PixelFormat(IReadOnlyList<string> tokens) =>
        LastVideoValue(tokens, "pix_fmt");

    private static string? LastVideoValue(IReadOnlyList<string> tokens, params ReadOnlySpan<string> names)
    {
        for (var i = tokens.Count - 1; i >= 0; i--)
        {
            if (!FfmpegOptionSpec.TryParse(tokens[i], out var spec)
                || !spec.AppliesToFirstVideo || !names.Contains(spec.OptionName)) continue;
            if (spec.InlineValue.Length > 0) return spec.InlineValue;
            if (i + 1 < tokens.Count) return tokens[i + 1];
        }
        return null;
    }

    internal static bool SupportsY412(string encoderHelp)
    {
        foreach (var line in encoderHelp.Split('\n'))
        {
            const string label = "Supported pixel formats:";
            var text = line.Trim();
            if (text.StartsWith(label, StringComparison.Ordinal))
                return text[label.Length..].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Contains("yuv444p12le");
        }
        return false;
    }
}
