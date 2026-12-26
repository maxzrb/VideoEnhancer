using VideoEnhancer;

static void Equal<T>(T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
        throw new Exception($"预期 {expected}，实际 {actual}");
}

static string ScaledEncoder(string value, int width, int height, int scale)
{
    var args = FfmpegSettings.Tokenize(value);
    OutputScale.Apply(args, width, height, scale);
    return FfmpegSettings.Format(args);
}

Equal(0, OutputScale.Parse(""));
Equal(3, OutputScale.Parse("3"));
Equal(8, OutputScale.Parse("8"));
foreach (var value in new[] { "0", "9", "16", "17", "2.5", "wrong" })
{
    try { OutputScale.Parse(value); throw new Exception("应拒绝无效倍率"); }
    catch (ArgumentException) { }
}
Equal("-c:v ffv1", ScaledEncoder("-c:v ffv1", 96, 64, 0));
Equal("-c:v ffv1 -vf scale=288:192:flags=lanczos", ScaledEncoder("-c:v ffv1", 96, 64, 3));
Equal("-c:v ffv1 -vf scale=288:192:flags=lanczos", ScaledEncoder("-s 1920x1080 -c:v ffv1", 96, 64, 3));
Equal("-vf crop=64:48:0:0,scale=288:192:flags=lanczos -c:v ffv1",
    ScaledEncoder("-vf crop=64:48:0:0 -c:v ffv1", 96, 64, 3));
Equal("-filter:v:0 eq=contrast=1.1,scale=288:192:flags=lanczos",
    ScaledEncoder("-filter:v:0 \"eq=contrast=1.1\"", 96, 64, 3));
Equal("""
    -metadata "title=原画 -s 5x4 -vf null" -vf null -filter:v:0 "hflip, vflip,scale=288:192:flags=lanczos"
    """, ScaledEncoder("""
    -metadata "title=原画 -s 5x4 -vf null" -s:v 32x32 -vf null -filter:v:0 "hflip, vflip"
    """, 96, 64, 3));
var split = FfmpegSettings.Parse("""
    -map 0:v -map 0:a:1? -map_metadata 0:g -map_chapters 0 -map_metadata:s:v 10:s:v -c:v ffv1
    -metadata title="动漫 混合片段" -metadata "comment=第 ""3"" 镜" -vf "eq=contrast=1.0, drawbox=w=1:h=1" "测试 片段.mkv" -y
    """);
Equal("测试 片段.mkv", split.OutputFile);
Equal(true, split.Overwrite);
Equal("0:v|0:a:1?", string.Join('|', split.Maps));
Equal("""
    -map_metadata 1:g -map_chapters 1 -map_metadata:s:v 10:s:v -c:v ffv1 -metadata "title=动漫 混合片段" -metadata "comment=第 ""3"" 镜" -vf "eq=contrast=1.0, drawbox=w=1:h=1"
    """, FfmpegSettings.Format(split.EncoderArguments));
var (direct, suffix) = FfmpegSettings.ForDirectSegments(split.EncoderArguments);
Equal(",eq=contrast=1.0, drawbox=w=1:h=1", suffix);
Equal("""-map_metadata|0:g|-map_chapters|0|-map_metadata:s:v|10:s:v|-c:v|ffv1|-metadata|title=动漫 混合片段|-metadata|comment=第 "3" 镜""", string.Join('|', direct));
string[] special = ["", " ", "\"", @"C:\片 段\结尾\", "一\t二", "'字幕'", "drawtext=text='hello world'"];
Equal(true, special.SequenceEqual(FfmpegSettings.Tokenize(FfmpegSettings.Format(special))));
foreach (var invalid in new[] { "-map out.mkv", "-c:v ffv1 \"title.mkv", "-y", "-c:v ffv1 \"\"" })
{
    try { FfmpegSettings.Parse(invalid); throw new Exception("应拒绝残缺参数"); }
    catch (ArgumentException) { }
}
Equal("libx264", VideoEncodingDefaults.VideoEncoder(["-vcodec", "av1_nvenc", "-c:v", "libx264", "-c:v:1", "ffv1", "-metadata", "title=av1"]));
Equal("p010le", VideoEncodingDefaults.PixelFormat(["-pix_fmt", "nv12", "-pix_fmt:v:0", "p010le", "-pix_fmt:1", "yuv420p"]));
var rotated = new List<string> { "-filter:v:0", "crop=640:480,setsar=1", "-metadata", "title=横屏" };
FfmpegSettings.RestoreSampleAspectRatio(rotated, "16:15", -90);
Equal("setsar=15/16:max=16,crop=640:480,setsar=1", rotated[1]);
var anamorphic = new List<string> { "-c:v", "ffv1" };
foreach (var ratio in new[] { "N/A", "1:1", "0:1", null })
    FfmpegSettings.RestoreSampleAspectRatio(anamorphic, ratio, 0);
Equal(2, anamorphic.Count);
FfmpegSettings.RestoreSampleAspectRatio(anamorphic, "1440:1081", 180);
Equal("-c:v ffv1 -vf setsar=1440/1081:max=1440", FfmpegSettings.Format(anamorphic));
Console.WriteLine("FFMPEG_SETTINGS_PASS|quoted-args|metadata|filter-chain|stream-selection|sample-aspect-ratio");
foreach (var architecture in new[] { "ESRGAN", "RRDBNet", "ESRGAN-Lite" })
    Equal("ESRGAN / RRDB", ModelArchitectureGroups.Get(architecture));
foreach (var architecture in new[] { "Compact", "RealESRGAN Compact", "realesr-compact", "SRVGGNetCompact", "ESRGAN-Refiner" })
    Equal("Compact", ModelArchitectureGroups.Get(architecture));
Equal("其他模型", ModelArchitectureGroups.Get("ONNX"));
Equal("SwinIR", ModelArchitectureGroups.Get("SwinIR"));
var options = CliArgumentParser.Parse(["-scale", "4", "-output-scale", "3"]);
Equal("4", options.ScaleOverride);
Equal("3", options.OutputScale);
Equal(true, options.HasScaleOverride);
var fastModeOptions = CliArgumentParser.Parse(["-rtx-hdr", "-rtx-hdr-fast-mode"]);
Equal(true, fastModeOptions.RtxHdr);
Equal(true, fastModeOptions.RtxHdrFastMode);
foreach (var (token, normalized, streamType, streamIndex) in new[]
         {
             ("-b:v:0", "b", "v", "0"),
             ("-maxrate:v:0", "maxrate", "v", "0"),
             ("-preset:v:0", "preset", "v", "0"),
             ("-preset", "preset", "", ""),
             ("-init_qpP", "init_qpP", "", ""),
             ("-init_qpP:v:0", "init_qpP", "v", "0"),
         })
{
    Equal(true, FfmpegOptionSpec.TryParse(token, out var spec));
    Equal(normalized, spec.OptionName);
    Equal(streamType, spec.StreamType);
    Equal(streamIndex, spec.StreamIndex);
}
Equal(true, FfmpegOptionSpec.TryParse("-b:v:0=2500000", out var inlineOption));
Equal("b", inlineOption.OptionName);
Equal("2500000", inlineOption.InlineValue);
// 数字第 0 路已明确指定视频编码器时，不能追加 SVT；仅指定音频时仍须兜底视频。
foreach (var option in new[] { "-c:0", "-codec:0", "-c:v:0", "-codec:v:0", "-vcodec" })
{
    Equal(true, VideoEncodingDefaults.HasVideoEncoder([option, "ffv1", "-c:a", "copy"]));
    Equal(false, VideoEncodingDefaults.RequiresSvtY412([option, "ffv1", "-pix_fmt:v", "yuv444p12le"]));
    Equal(true, VideoEncodingDefaults.RequiresSvtY412([option, "libsvtav1", "-pix_fmt:v", "yuv444p12le"]));
}
Equal(false, VideoEncodingDefaults.HasVideoEncoder(["-c:1", "aac"]));
Equal(false, VideoEncodingDefaults.HasVideoEncoder(["-codec:1", "copy"]));
Equal(false, VideoEncodingDefaults.HasVideoEncoder(["-c:a", "copy"]));
Equal(false, VideoEncodingDefaults.HasVideoEncoder([]));
Equal(false, VideoEncodingDefaults.RequiresSvtY412(["-c:0", "libsvtav1", "-c:v", "ffv1", "-pix_fmt:v", "yuv444p12le"]));
Equal(true, VideoEncodingDefaults.Arguments.Contains("-pix_fmt:v yuv420p10le"));
Equal(true, VideoEncodingDefaults.Arguments.Contains("-profile:v main"));
Equal(false, VideoEncodingDefaults.RequiresSvtY412(VideoEncodingDefaults.Arguments.Split(' ')));
Console.WriteLine("VIDEO_ENCODING_DEFAULTS_TESTS_PASS|numeric-video|audio-only|last-option|main10");
Console.WriteLine("模型分组、输出滤镜与参数解析验证通过");
await RtxControlTrace.Verify();
