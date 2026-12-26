using System.Text;

namespace VideoEnhancer;

/// <summary>只拆一次宿主编码参数，保留每个参数的边界与原始映射目标。</summary>
internal sealed record FfmpegSettings(
    List<string> EncoderArguments, IReadOnlyList<string> Maps, string OutputFile, bool Overwrite)
{
    internal static FfmpegSettings Parse(string settings)
    {
        var tokens = Tokenize(settings);
        if (tokens.Count == 0)
        {
            throw new ArgumentException("-ffmpeg-settings 为空，请提供编码参数与输出路径");
        }

        var overwrite = false;
        while (tokens.Count > 0 && tokens[^1].Equals("-y", StringComparison.OrdinalIgnoreCase))
        {
            overwrite = true;
            tokens.RemoveAt(tokens.Count - 1);
        }

        if (tokens.Count == 0)
        {
            throw new ArgumentException("-ffmpeg-settings 中缺少输出文件路径");
        }

        var output = tokens[^1];
        if (output.StartsWith('-'))
        {
            throw new ArgumentException(
                "输出文件路径必须是 -ffmpeg-settings 的最后一个参数，当前末项以 \"-\" 开头：" + output);
        }

        if (!output.Contains('\\') && !output.Contains('/') && Path.GetExtension(output).Length == 0)
        {
            throw new ArgumentException(
                "输出文件路径应为带扩展名或包含目录的路径（如 \"out.mp4\"），当前末项不像文件路径：" + output);
        }

        tokens.RemoveAt(tokens.Count - 1);

        // rve-backend 写进程自带输入映射（0=原始帧管道，1=源文件）：
        //   -map 0:v -map 1:a? -map 1:s?
        // 3fui 模板里的 -map 流映射会与自带映射冲突（例如双份视频流导致输出失败），
        // 这里统一剥除；-map_metadata / -map_chapters 的输入索引 0（3fui 中的源文件）
        // 改写为 1（rve-backend 写进程中的源文件）。
        var maps = new List<string>();
        var cleaned = new List<string>();
        for (var k = 0; k < tokens.Count; k++)
        {
            var tok = tokens[k];
            if (tok.Equals("-map", StringComparison.OrdinalIgnoreCase))
            {
                if (++k >= tokens.Count) throw new ArgumentException("-map 缺少流选择表达式");
                maps.Add(tokens[k]);
                continue;
            }
            cleaned.Add(tok);
        }
        RebaseMetadata(cleaned, "0", "1");
        if (!VideoEncodingDefaults.HasVideoEncoder(cleaned))
        {
            cleaned.AddRange(Tokenize(VideoEncodingDefaults.Arguments));
            Console.Error.WriteLine("[编码兜底] 未指定视频编码器，使用 SVT-AV1 10bit 4:2:0 超分预设（p6 / CRF12 / yuv420p10le）；不支持的 FFmpeg 将直接报错。");
        }
        return new FfmpegSettings(cleaned, maps, output, overwrite);
    }

    private static void RebaseMetadata(List<string> args, string from, string to)
    {
        for (var i = 0; i + 1 < args.Count; i++)
        {
            if (args[i] is not ("-map_metadata" or "-map_chapters")
                && !args[i].StartsWith("-map_metadata:", StringComparison.Ordinal)) continue;
            var value = args[++i];
            if (value == from || value.StartsWith(from + ":", StringComparison.Ordinal))
                args[i] = to + value[from.Length..];
        }
    }

    internal static bool IsVideoFilter(string option) =>
        option is "-vf" or "-filter" or "-filter:v" or "-filter:v:0" or "-filter:0" or "-filter:V" or "-filter:V:0";

    // rawvideo 不承载像素宽高比。把源片的比例放在宿主滤镜之前，让用户的 setsar / setdar 继续生效。
    internal static void RestoreSampleAspectRatio(List<string> encoder, string? ratio, int rotation)
    {
        if (ratio?.Split(':') is not [var first, var second] ||
            !int.TryParse(first, out var x) || !int.TryParse(second, out var y) || x <= 0 || y <= 0 || x == y)
            return;
        if (rotation % 180 is 90 or -90) (x, y) = (y, x);
        var filter = $"setsar={x}/{y}:max={Math.Max(x, y)}";
        for (var i = encoder.Count - 2; i >= 0; i--)
        {
            if (!IsVideoFilter(encoder[i])) continue;
            encoder[i + 1] = filter + "," + encoder[i + 1];
            return;
        }
        encoder.AddRange(["-vf", filter]);
    }

    // 分段直连用第 0 路读取源片。用户的最后一个视频滤镜应接在分段处理后，
    // 单独传 -vf 会覆盖缩放，或与多段的 -filter_complex 冲突。
    internal static (List<string> Arguments, string FilterSuffix) ForDirectSegments(IReadOnlyList<string> encoder)
    {
        var result = new List<string>(encoder.Count);
        var suffix = "";
        for (var i = 0; i < encoder.Count; i++)
        {
            if (i + 1 < encoder.Count && IsVideoFilter(encoder[i]))
                suffix = "," + encoder[++i];
            else
                result.Add(encoder[i]);
        }
        RebaseMetadata(result, "1", "0");
        return (result, suffix);
    }

    // 只有 RVE 的字符串入口需要重新加引号，交给 split_encoder_args 还原。
    internal static string Format(IEnumerable<string> args) => string.Join(' ', args.Select(value =>
        value.Length == 0 || value.Any(char.IsWhiteSpace) || value.Contains('"') || value.StartsWith('\'')
            ? "\"" + value.Replace("\"", "\"\"") + "\"" : value));

    /// <summary>Windows 风格按空白拆分，双引号包裹的空格保留在令牌内（支持 "" 转义）。</summary>
    internal static List<string> Tokenize(string line)
    {
        var tokens = new List<string>();
        var sb = new StringBuilder();
        var inQuotes = false;
        var started = false;
        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (c == '"')
            {
                started = true;
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    sb.Append('"');
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (char.IsWhiteSpace(c) && !inQuotes)
            {
                if (started)
                {
                    tokens.Add(sb.ToString());
                    sb.Clear();
                    started = false;
                }
            }
            else
            {
                started = true;
                sb.Append(c);
            }
        }
        if (inQuotes) throw new ArgumentException("-ffmpeg-settings 的双引号未闭合");
        if (started)
        {
            tokens.Add(sb.ToString());
        }
        return tokens;
    }
}
