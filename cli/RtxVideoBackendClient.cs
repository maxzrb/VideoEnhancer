using System.Diagnostics;
using System.Globalization;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace VideoEnhancer;

/// <summary>管理 RTXHDR-RTXVSR 本地 sidecar，并按其稳定 HTTP 协议执行任务。</summary>
internal sealed class RtxVideoBackendClient : IDisposable
{
    internal sealed record Capabilities(
        bool D3d11Available,
        bool RtxSdkFound,
        bool VsrAvailable,
        bool TruehdrAvailable,
        bool NvencH264Available,
        bool NvencHevcMain10Available,
        bool NvencAv1Available,
        IReadOnlyDictionary<string, string[]> DirectNvencEncoderOptions,
        string[] Messages);

    internal sealed record JobResult(bool Succeeded, bool Canceled, string Error, IReadOnlyList<string> Warnings);

    private readonly Process _process;
    private readonly HttpClient _http;
    private volatile string _lastDiagnostic = "无诊断信息";

    internal RtxVideoBackendClient(Process process, HttpClient http)
    {
        _process = process;
        _http = http;
    }

    internal static string FindBackend(string coreRoot)
    {
        var candidates = new[]
        {
            Path.Combine(coreRoot, "bin", "rtx-video", "vsr_backend.exe"),
            Path.Combine(coreRoot, "bin", "rtx-video", "runtime", "vsr_backend.exe"),
        };
        return candidates.FirstOrDefault(File.Exists) ?? candidates[0];
    }

    internal static async Task<RtxVideoBackendClient> StartAsync(string backendPath, CancellationToken token)
    {
        if (!File.Exists(backendPath))
            throw new FileNotFoundException("未安装 RTX Video 运行组件", backendPath);

        var port = ReservePort();
        var sessionId = Guid.NewGuid().ToString("N");
        var start = new ProcessStartInfo
        {
            FileName = backendPath,
            WorkingDirectory = Path.GetDirectoryName(backendPath)!,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        PortablePaths.ConfigureChildProcess(start);
        start.ArgumentList.Add("--port");
        start.ArgumentList.Add(port.ToString(CultureInfo.InvariantCulture));
        start.ArgumentList.Add("--app-session-id");
        start.ArgumentList.Add(sessionId);

        var process = new Process { StartInfo = start, EnableRaisingEvents = true };
        if (!process.Start()) throw new InvalidOperationException("无法启动 RTX Video sidecar");
        // 控制请求只发往本机子进程，避免继承系统代理。
        var http = new HttpClient(new SocketsHttpHandler { UseProxy = false })
        {
            BaseAddress = new Uri($"http://127.0.0.1:{port}"),
            Timeout = TimeSpan.FromSeconds(15)
        };
        http.DefaultRequestHeaders.Add("X-App-Session-Id", sessionId);
        var client = new RtxVideoBackendClient(process, http);
        process.OutputDataReceived += (_, e) => client.AppendDiagnostic(e.Data);
        process.ErrorDataReceived += (_, e) => client.AppendDiagnostic(e.Data);
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        try
        {
            var deadline = DateTime.UtcNow.AddSeconds(20);
            while (DateTime.UtcNow < deadline)
            {
                token.ThrowIfCancellationRequested();
                if (process.HasExited)
                    throw new InvalidOperationException("RTX Video sidecar 启动后立即退出：" + client._lastDiagnostic);
                try
                {
                    using var response = await http.GetAsync("/api/health", token);
                    if (response.IsSuccessStatusCode) return client;
                }
                catch (HttpRequestException)
                {
                    // sidecar 尚未开始监听，继续等待。
                }
                catch (TaskCanceledException) when (!token.IsCancellationRequested)
                {
                    // 单次健康检查超时，继续使用总启动期限。
                }
                await Task.Delay(150, token);
            }
            throw new TimeoutException("RTX Video sidecar 在 20 秒内未就绪：" + client._lastDiagnostic);
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    internal async Task<Capabilities> GetCapabilitiesAsync(CancellationToken token)
    {
        using var response = await _http.GetAsync("/api/capabilities", token);
        var text = await response.Content.ReadAsStringAsync(token);
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(ApiError(text, response.StatusCode));
        using var document = JsonDocument.Parse(text);
        var root = document.RootElement;
        return new Capabilities(
            ReadBoolean(root, "d3d11Available"),
            ReadBoolean(root, "rtxSdkFound"),
            ReadBoolean(root, "vsrAvailable"),
            ReadBoolean(root, "truehdrAvailable"),
            ReadBoolean(root, "nvencH264Available"),
            ReadBoolean(root, "nvencHevcMain10Available"),
            ReadBoolean(root, "nvencAv1Available"),
            ReadDirectEncoderOptions(root),
            root.TryGetProperty("messages", out var messages) && messages.ValueKind == JsonValueKind.Array
                ? messages.EnumerateArray().Select(item => item.GetString() ?? "").Where(value => value.Length > 0).ToArray()
                : Array.Empty<string>());
    }

    private static IReadOnlyDictionary<string, string[]> ReadDirectEncoderOptions(JsonElement root)
    {
        var result = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        if (!root.TryGetProperty("directNvencEncoderOptions", out var options)
            || options.ValueKind != JsonValueKind.Object)
            return result;

        foreach (var property in options.EnumerateObject())
        {
            if (property.Value.ValueKind != JsonValueKind.Array) continue;
            result[property.Name] = property.Value.EnumerateArray()
                .Where(item => item.ValueKind == JsonValueKind.String)
                .Select(item => item.GetString() ?? "")
                .Where(value => value.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }
        return result;
    }

    private async Task<bool> SendControlAsync(string jobPath, string command, CancellationToken token)
    {
        try
        {
            using var content = JsonContent("{}");
            using var response = await _http.PostAsync($"{jobPath}/{command}", content, token);
            if (!response.IsSuccessStatusCode)
            {
                AppendDiagnostic($"RTX Video {command} HTTP {(int)response.StatusCode}");
                return false;
            }
            return true;
        }
        catch (HttpRequestException ex)
        {
            AppendDiagnostic(ex.Message);
            return false;
        }
        catch (OperationCanceledException ex) when (!token.IsCancellationRequested)
        {
            AppendDiagnostic(ex.Message);
            return false;
        }
    }

    internal async Task<JobResult> RunAsync(
        string inputPath,
        string outputPath,
        bool vsrEnabled,
        int quality,
        double scale,
        bool hdrEnabled,
        int hdrContrast,
        int hdrSaturation,
        int hdrMiddleGray,
        int hdrMaxLuminance,
        string codec,
        string container,
        string audioMode,
        string pixelFormat,
        IReadOnlyDictionary<string, string> encoderOptions,
        IReadOnlyList<int>? audioStreamIndices,
        IReadOnlyList<int>? subtitleStreamIndices,
        string? framePipePath,
        Func<bool> stopRequested,
        Func<bool>? hostEncoderFailed,
        Func<bool>? isPaused,
        CancellationToken token)
    {
        using var createContent = JsonContent(CreateJobJson(inputPath, outputPath, vsrEnabled, quality, scale, hdrEnabled, hdrContrast, hdrSaturation, hdrMiddleGray, hdrMaxLuminance, codec, container, audioMode, pixelFormat, encoderOptions, audioStreamIndices, subtitleStreamIndices, framePipePath));
        using var create = await _http.PostAsync("/api/jobs", createContent, token);
        var createText = await create.Content.ReadAsStringAsync(token);
        if (!create.IsSuccessStatusCode) return new JobResult(false, false, ApiError(createText, create.StatusCode), Array.Empty<string>());
        using var createDocument = JsonDocument.Parse(createText);
        var id = ReadText(createDocument.RootElement, "id");
        if (string.IsNullOrWhiteSpace(id)) return new JobResult(false, false, "RTX Video sidecar 未返回任务 ID", Array.Empty<string>());

        var jobPath = "/api/jobs/" + Uri.EscapeDataString(id);
        var cancelRequested = false;
        var cancelSent = false;
        var warnings = new List<string>();
        var totalFrames = 0L;
        bool? lastPause = false;
        (long Frame, double Fps, long Eta)? previousProgress = null;
        while (true)
        {
            token.ThrowIfCancellationRequested();
            if (hostEncoderFailed?.Invoke() == true)
            {
                return new JobResult(
                    false,
                    true,
                    "3FUI FFmpeg 宿主进程提前退出",
                    warnings);
            }
            // 停止可能只维持一个轮询周期。收到确认之前继续请求，并停止发送暂停或恢复。
            cancelRequested = cancelRequested || stopRequested();
            if (cancelRequested)
            {
                if (!cancelSent) cancelSent = await SendControlAsync(jobPath, "cancel", token);
            }
            else if (isPaused is not null)
            {
                var paused = isPaused();
                if (paused != lastPause)
                {
                    // 连接断开时服务端可能已经执行，下次以宿主的最新状态重新同步。
                    var acknowledged = await SendControlAsync(jobPath, paused ? "pause" : "resume", token);
                    lastPause = acknowledged ? paused : null;
                }
            }

            using var response = await _http.GetAsync(jobPath, token);
            if (!response.IsSuccessStatusCode)
                return new JobResult(false, cancelSent, ApiError(await response.Content.ReadAsStringAsync(token), response.StatusCode), warnings);
            using var document = JsonDocument.Parse(await response.Content.ReadAsByteArrayAsync(token));
            var root = document.RootElement;
            var state = root.TryGetProperty("state", out var stateElement) ? stateElement.GetString() ?? "" : "";
            var framesDone = root.TryGetProperty("framesDone", out var framesElement) && framesElement.TryGetInt64(out var parsedFrames)
                ? parsedFrames
                : 0;
            var fps = root.TryGetProperty("fps", out var fpsElement) && fpsElement.TryGetDouble(out var parsedFps)
                ? parsedFps
                : 0.0;
            var eta = root.TryGetProperty("etaSeconds", out var etaElement) && etaElement.TryGetInt64(out var parsedEta)
                ? parsedEta
                : 0;

            // 输出 3FUI 插件 BackendProgress 可直接解析的原生进度行：
            // "Total Output Frames: N" + "FPS: … Current Frame: … ETA: H:MM:SS"。
            if (root.TryGetProperty("framesTotal", out var totalElement) && totalElement.TryGetInt64(out var parsedTotal) && parsedTotal > 0)
            {
                if (parsedTotal != totalFrames)
                {
                    totalFrames = parsedTotal;
                    Console.WriteLine("Total Output Frames: " + totalFrames.ToString(CultureInfo.InvariantCulture));
                }
            }
            var progress = (framesDone, Math.Round(fps, 1), eta);
            if (previousProgress != progress)
            {
                previousProgress = progress;
                Console.WriteLine($"FPS: {fps.ToString("0.0", CultureInfo.InvariantCulture)} Current Frame: {framesDone.ToString(CultureInfo.InvariantCulture)} ETA: {FormatEtaSeconds(eta)}");
            }

            if (root.TryGetProperty("warnings", out var warningsElement) && warningsElement.ValueKind == JsonValueKind.Array)
            {
                warnings = warningsElement.EnumerateArray()
                    .Select(item => item.GetString() ?? "")
                    .Where(item => item.Length > 0)
                    .ToList();
            }

            if (state == "succeeded") return new JobResult(true, false, "", warnings);
            if (state is "failed" or "canceled")
            {
                var error = ErrorMessage(root);
                if (string.IsNullOrWhiteSpace(error)) error = _lastDiagnostic;
                return new JobResult(false, state == "canceled" || cancelSent, error, warnings);
            }
            await Task.Delay(500, token);
        }
    }

    private static int ReservePort()
    {
        var listener = new TcpListener(System.Net.IPAddress.Loopback, 0);
        listener.Start();
        var port = ((System.Net.IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private static string CreateJobJson(string inputPath, string outputPath, bool vsrEnabled,
        int quality, double scale, bool hdrEnabled, int hdrContrast, int hdrSaturation,
        int hdrMiddleGray, int hdrMaxLuminance, string codec, string container, string audioMode,
        string pixelFormat, IReadOnlyDictionary<string, string> encoderOptions,
        IReadOnlyList<int>? audioStreamIndices, IReadOnlyList<int>? subtitleStreamIndices,
        string? framePipePath)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();
            writer.WriteString("inputPath", inputPath);
            writer.WriteString("outputPath", outputPath);
            writer.WritePropertyName("processing");
            writer.WriteStartObject();
            writer.WritePropertyName("vsr");
            writer.WriteStartObject();
            writer.WriteBoolean("enabled", vsrEnabled);
            writer.WriteNumber("quality", quality);
            writer.WriteNumber("scale", scale);
            writer.WriteEndObject();
            writer.WritePropertyName("hdr");
            writer.WriteStartObject();
            writer.WriteBoolean("enabled", hdrEnabled);
            writer.WriteNumber("contrast", hdrContrast);
            writer.WriteNumber("saturation", hdrSaturation);
            writer.WriteNumber("middleGray", hdrMiddleGray);
            writer.WriteNumber("maxLuminance", hdrMaxLuminance);
            writer.WriteEndObject();
            writer.WriteEndObject();
            writer.WritePropertyName("output");
            writer.WriteStartObject();
            writer.WriteString("container", container);
            writer.WriteString("videoCodec", codec);
            writer.WriteString("audioMode", string.IsNullOrWhiteSpace(framePipePath) ? audioMode : "none");
            writer.WriteString("pixelFormat", pixelFormat);
            writer.WriteString("subtitleMode", string.IsNullOrWhiteSpace(framePipePath) ? "copy-compatible" : "none");
            if (!string.IsNullOrWhiteSpace(framePipePath)) writer.WriteString("framePipePath", framePipePath);
            WriteOptionalIndexArray(writer, "audioStreamIndices", audioStreamIndices);
            WriteOptionalIndexArray(writer, "subtitleStreamIndices", subtitleStreamIndices);
            if (encoderOptions.Count > 0)
            {
                writer.WritePropertyName("encoderOptions");
                writer.WriteStartObject();
                foreach (var option in encoderOptions)
                {
                    writer.WriteString(option.Key, option.Value);
                }
                writer.WriteEndObject();
            }
            writer.WriteEndObject();
            writer.WriteEndObject();
        }
        return Encoding.UTF8.GetString(stream.ToArray());
    }

    private static void WriteOptionalIndexArray(Utf8JsonWriter writer, string name, IReadOnlyList<int>? values)
    {
        if (values is null) return;
        writer.WritePropertyName(name);
        writer.WriteStartArray();
        foreach (var value in values) writer.WriteNumberValue(value);
        writer.WriteEndArray();
    }

    private static StringContent JsonContent(string json) => new(json, Encoding.UTF8, "application/json");

    /// <summary>ETA 格式与 rve-backend 一致：H:MM:SS（小时不补零，分/秒补零）。</summary>
    private static string FormatEtaSeconds(long seconds)
    {
        if (seconds < 0)
        {
            seconds = 0;
        }
        var h = seconds / 3600;
        var mm = (seconds % 3600) / 60;
        var ss = seconds % 60;
        return h.ToString(CultureInfo.InvariantCulture) + ":" +
               mm.ToString("00", CultureInfo.InvariantCulture) + ":" +
               ss.ToString("00", CultureInfo.InvariantCulture);
    }

    private static bool ReadBoolean(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.True;

    private static string ReadText(JsonElement element, string property) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(property, out var field)
            && field.ValueKind == JsonValueKind.String ? field.GetString()! : "";

    private static string ErrorMessage(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("error", out var error)) return "";
        if (error.ValueKind == JsonValueKind.String) return error.GetString()!;
        var message = ReadText(error, "message");
        var details = ReadText(error, "details");
        if (message.Length == 0) return details;
        return details.Length == 0 ? message : message + "：" + details;
    }

    private static string ApiError(string text, System.Net.HttpStatusCode status)
    {
        try
        {
            using var document = JsonDocument.Parse(text);
            var error = ErrorMessage(document.RootElement);
            if (!string.IsNullOrWhiteSpace(error)) return error;
        }
        catch (JsonException)
        {
            // 纯文本响应和未知结构保留状态码与原文。
        }
        return $"RTX Video sidecar 返回 HTTP {(int)status}：{text}";
    }

    private void AppendDiagnostic(string? line)
    {
        // 标准输出和错误分别异步回调，错误提示只取最后一条非空诊断。
        if (!string.IsNullOrWhiteSpace(line)) _lastDiagnostic = line;
    }

    public void Dispose()
    {
        try
        {
            using var content = JsonContent("{}");
            using var response = _http.PostAsync("/api/app/shutdown", content).GetAwaiter().GetResult();
        }
        catch { }
        _http.Dispose();
        try
        {
            if (!_process.HasExited && !_process.WaitForExit(3000)) _process.Kill(entireProcessTree: true);
        }
        catch { }
        _process.Dispose();
    }
}
