using System.Text;

namespace VideoEnhancer;

/// <summary>由插件在便携工作目录写入取消标记；安装事务开始后不再中断。</summary>
internal static class DownloadCancellation
{
    private static readonly CancellationTokenSource Source = new();
    private static readonly string? Marker = Environment.GetEnvironmentVariable("VIDEOENHANCER_CANCEL_FILE");
    private static readonly Timer Watcher = new(_ =>
    {
        if (Marker is not null && File.Exists(Marker)) Source.Cancel();
    }, null, Marker is null ? Timeout.Infinite : 0, Marker is null ? Timeout.Infinite : 100);

    internal static CancellationToken Token
    {
        get
        {
            if (Marker is not null && File.Exists(Marker)) Source.Cancel();
            return Source.Token;
        }
    }

    internal static void Check() => Source.Token.ThrowIfCancellationRequested();

    internal static void Log(string operation, Exception error)
    {
        try
        {
            var folder = Path.Combine(PortablePaths.CoreRoot, "logs");
            Directory.CreateDirectory(folder);
            // 插件和 CLI 共用同一文件，独占写入期间检查长度并按整条记录截断。
            const int limit = 2 * 1024 * 1024;
            var entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {operation}{Environment.NewLine}{error}{Environment.NewLine}";
            if (Encoding.UTF8.GetByteCount(entry) > limit)
                entry = entry[..(limit / 3 - 32)] + "…[日志已截断]" + Environment.NewLine;
            var bytes = Encoding.UTF8.GetBytes(entry);
            using var stream = new FileStream(Path.Combine(folder, "downloads.log"),
                FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read);
            if (stream.Length + bytes.Length > limit) stream.SetLength(0);
            stream.Seek(0, SeekOrigin.End);
            stream.Write(bytes);
        }
        catch (Exception logError) { System.Diagnostics.Trace.WriteLine(logError); }
    }
}
