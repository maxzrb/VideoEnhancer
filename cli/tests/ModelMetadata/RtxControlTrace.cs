using System.Diagnostics;
using System.Net;
using System.Text.Json;
using VideoEnhancer;

internal sealed class RtxControlTrace : HttpMessageHandler
{
    private readonly List<string> _commands = [];
    private int _poll;
    private int _capabilities;

    // 复现暂停被拒、恢复时连接断开和仅出现一次的停止信号。
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var path = request.RequestUri!.AbsolutePath;
        if (path == "/api/jobs") return Reply(new { id = "a b" });
        if (path == "/api/capabilities")
            return ++_capabilities switch
            {
                1 => Reply(new { error = "设备忙" }, HttpStatusCode.ServiceUnavailable),
                2 => Reply(new { error = new { message = "GPU 初始化失败", details = "驱动" } }, HttpStatusCode.BadRequest),
                _ => Reply(new { status = "busy" }, HttpStatusCode.ServiceUnavailable)
            };
        if (path == "/api/app/shutdown") return Reply(new { accepted = true });
        if (path == "/api/jobs/a%20b")
        {
            _poll++;
            return Reply(new { state = _poll == 7 ? "canceled" : "running", framesDone = 2,
                framesTotal = 8, fps = 12.5, etaSeconds = 1, warnings = new[] { "test" } });
        }
        if (request.Method != HttpMethod.Post || !path.StartsWith("/api/jobs/a%20b/"))
            throw new InvalidOperationException(path);
        var command = path.Split('/').Last();
        _commands.Add(command);
        if (command == "resume" && _poll == 2) throw new HttpRequestException("连接中断");
        if (_poll is 0 or 4) return Reply(new { error = "busy" }, HttpStatusCode.ServiceUnavailable);
        return Reply(new { accepted = true });
    }

    private static Task<HttpResponseMessage> Reply(object payload, HttpStatusCode code = HttpStatusCode.OK) =>
        Task.FromResult(new HttpResponseMessage(code) { Content = new StringContent(JsonSerializer.Serialize(payload)) });

    internal static async Task Verify()
    {
        var handler = new RtxControlTrace();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://127.0.0.1") };
        using var process = new Process();
        using var client = new RtxVideoBackendClient(process, http);
        var original = Console.Out;
        using var progress = new StringWriter();
        RtxVideoBackendClient.JobResult result;
        try
        {
            Console.SetOut(progress);
            result = await client.RunAsync("in.mkv", "out.mkv", false, 1, 1, true, 100, 100, 50, 1000,
                "hevc", "matroska", "none", "p010le", new Dictionary<string, string>(), [], [], null,
                () => handler._poll == 4, null, () => handler._poll is 0 or 1 or 6, CancellationToken.None);
        }
        finally { Console.SetOut(original); }
        var actual = string.Join(",", handler._commands);
        if (actual != "pause,pause,resume,resume,cancel,cancel" || result.Succeeded || !result.Canceled ||
            !result.Warnings.SequenceEqual(["test"]))
            throw new Exception("RTX 控制序列错误 " + actual);
        var lines = progress.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length != 2 || lines[0] != "Total Output Frames: 8" ||
            !lines[1].StartsWith("FPS: 12.5 Current Frame: 2 ETA: "))
            throw new Exception("RTX 进度缺失或重复 " + progress);
        foreach (var expected in new[] { "设备忙", "GPU 初始化失败：驱动", "HTTP 503" })
        {
            try
            {
                await client.GetCapabilitiesAsync(CancellationToken.None);
                throw new Exception("RTX 错误响应被当成成功");
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains(expected, StringComparison.Ordinal))
            {
                // 真实错误原因应保留，未识别的正文应包含 HTTP 状态。
            }
        }
        Console.WriteLine("RTX_CONTROL_PASS|" + actual);
    }
}
