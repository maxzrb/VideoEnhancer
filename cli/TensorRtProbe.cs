using System.Diagnostics;
using System.Text;

namespace VideoEnhancer;

/// <summary>在同一便携 Python 进程中探测运行时，并在取得缓存锁后校验命中的引擎。</summary>
internal sealed class TensorRtProbe : IDisposable
{
    private readonly Process process;
    private readonly Task<string> stderr;
    private bool disposed;

    internal TensorRtProbe(string python, string validator, int width, int height)
    {
        const string script = """
            import runpy, sys
            from pathlib import Path
            import torch, tensorrt, torch_tensorrt
            assert torch.cuda.is_available(), 'CUDA is unavailable'
            print('TRT_ENV|' + '|'.join([torch.cuda.get_device_name(0).replace('|','/'), str(tensorrt.__version__), str(torch_tensorrt.__version__)]), flush=True)
            request = sys.stdin.readline()
            if request:
                validate = runpy.run_path(sys.argv[1])['validate']
                valid, detail = validate(Path(request.rstrip('\r\n')), 0, int(sys.argv[2]), int(sys.argv[3]))
                print(('TRT_OK|' if valid else 'TRT_INVALID|') + str(detail).replace('\n', ' '), flush=True)
            """;
        var start = new ProcessStartInfo(python) { UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(false), StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8 };
        PortablePaths.ConfigureChildProcess(start);
        start.Environment["PYTHONUTF8"] = "1";
        foreach (var arg in new[] { "-u", "-c", script, validator, width.ToString(), height.ToString() }) start.ArgumentList.Add(arg);
        process = Process.Start(start) ?? throw new IOException("无法启动 TensorRT 探测进程");
        stderr = process.StandardError.ReadToEndAsync();
    }

    internal string ReadReply(TimeSpan timeout, params string[] prefixes)
    {
        using var limit = new CancellationTokenSource(timeout);
        while (process.StandardOutput.ReadLineAsync(limit.Token).AsTask().GetAwaiter().GetResult() is { } line)
            if (prefixes.Any(p => line.StartsWith(p, StringComparison.Ordinal))) return line;
        throw new IOException("TensorRT 探测进程提前退出：" + stderr.GetAwaiter().GetResult().Trim());
    }

    internal bool Validate(string path)
    {
        process.StandardInput.WriteLine(path);
        process.StandardInput.Flush();
        var reply = ReadReply(TimeSpan.FromSeconds(120), "TRT_OK|", "TRT_INVALID|");
        if (reply.StartsWith("TRT_OK|", StringComparison.Ordinal)) return true;
        Console.Error.WriteLine("[TensorRT 不兼容] " + reply[12..]);
        return false;
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        if (!process.HasExited)
        {
            process.StandardInput.Close();
            if (!process.WaitForExit(1500))
            {
                process.Kill(entireProcessTree: true);
                process.WaitForExit();
            }
        }
        process.Dispose();
    }
}
