using System.Globalization;

namespace VideoEnhancer;

/// <summary>输出倍率独立于推理倍率；超分结果先落实尺寸，编码滤镜兜底最终尺寸。</summary>
internal static class OutputScale
{
    internal static int Parse(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return 0;
        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var scale)
            && scale is >= 1 and <= 8) return scale;
        throw new ArgumentException("-output-scale 必须是 1–8 的整数");
    }

    internal static void Apply(List<string> encoder, int width, int height, int targetScale)
    {
        if (targetScale == 0) return;
        if (width <= 0 || height <= 0) throw new ArgumentException("无法探测输入尺寸，不能设置目标输出倍率");
        // 只处理视频参数，避免把元数据里的 -s 或 -vf 当成选项。
        var filterIndex = -1;
        for (var i = 0; i + 1 < encoder.Count; i++)
        {
            if (encoder[i] is "-s" or "-s:0" or "-s:v" or "-s:v:0" or "-s:V" or "-s:V:0")
            {
                encoder.RemoveRange(i--, 2);
                continue;
            }
            if (FfmpegSettings.IsVideoFilter(encoder[i])) filterIndex = ++i;
        }
        var filter = $"scale={checked(width * targetScale)}:{checked(height * targetScale)}:flags=lanczos";
        if (filterIndex >= 0)
            encoder[filterIndex] += "," + filter;
        else
            encoder.AddRange(["-vf", filter]);
    }
}
