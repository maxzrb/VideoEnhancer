using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace VideoEnhancer;

internal sealed class BackendBusyException(string message, BackendProcess? process = null) : IOException(message)
{
    internal BackendProcess? Process { get; } = process;
}

internal sealed record BackendProcess(int Id, long Started, string Path)
{
    internal string Name => System.IO.Path.GetFileName(Path);
    internal string Token => FormattableString.Invariant($"{Id}:{Started}");
}

internal static class BackendActivity
{
    private const int QueryLimitedInformation = 0x1000;
    private const int Terminate = 0x0001;
    private const int Synchronize = 0x00100000;
    private const uint WaitTimeout = 258;

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern SafeProcessHandle OpenProcess(int access, bool inheritHandle, int processId);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool QueryFullProcessImageName(
        SafeProcessHandle process, int flags, StringBuilder executable, ref int size);

    [DllImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetProcessTimes(
        SafeProcessHandle process, out long creation, out long exit, out long kernel, out long user);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool TerminateProcess(SafeProcessHandle process, uint exitCode);

    [DllImport("kernel32.dll")]
    private static extern uint WaitForSingleObject(SafeProcessHandle handle, uint milliseconds);

    internal static FileStream Open(string coreRoot, bool updating)
    {
        // 锁文件留在后端目录之外，整包替换及进程异常退出都不会留下占用状态。
        var stateRoot = BackendUpdateManager.StateRoot(coreRoot);
        Directory.CreateDirectory(stateRoot);
        try
        {
            return new FileStream(Path.Combine(stateRoot, "activity.lock"), FileMode.OpenOrCreate,
                updating ? FileAccess.ReadWrite : FileAccess.Read, updating ? FileShare.None : FileShare.Read);
        }
        catch (IOException ex) when (IsSharingViolation(ex))
        {
            throw new BackendBusyException(updating
                ? "此安装的后端任务或更新正在进行。请等待现有操作结束后重试。"
                : "此安装正在更新后端。请等待更新结束后重试任务。");
        }
    }

    internal static bool IsSharingViolation(IOException error) => (error.HResult & 0xffff) is 32 or 33;

    internal static void EnsureIdle(string coreRoot, CancellationToken cancellationToken = default)
    {
        var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(BackendUpdateManager.PythonRoot(coreRoot)))
            + Path.DirectorySeparatorChar;
        var start = Stopwatch.GetTimestamp();
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var blocker = FindPython(root);
            if (blocker is null) return;
            if (Stopwatch.GetElapsedTime(start) >= TimeSpan.FromSeconds(2))
                throw new BackendBusyException(
                    $"后端正在使用（{blocker.Name}，PID {blocker.Id}）。请关闭占用程序后重试。",
                    CanForceStop(coreRoot, blocker) ? blocker : null);
            cancellationToken.WaitHandle.WaitOne(200);
        }
    }

    internal static void StopConfirmedPython(string coreRoot, string token)
    {
        var fields = token.Split(':');
        if (fields.Length != 2 ||
            !int.TryParse(fields[0], NumberStyles.None, CultureInfo.InvariantCulture, out var pid) || pid <= 0 ||
            !long.TryParse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture, out var started) || started <= 0)
            throw new ArgumentException("无效的后端进程确认信息，请重新检查占用。");

        // 同一个句柄用于核验和结束，避免 PID 在核验后被 Windows 复用。
        using var handle = OpenProcess(QueryLimitedInformation | Terminate | Synchronize, false, pid);
        if (handle.IsInvalid)
        {
            const int invalidParameter = 87;
            var error = Marshal.GetLastWin32Error();
            if (error == invalidParameter) return; // 确认后进程已退出。
            throw new BackendBusyException("无法打开选定的进程。请手动关闭占用程序后重试。");
        }
        if (WaitForSingleObject(handle, 0) == 0) return;
        var process = ReadProcess(handle, pid);
        if (process is null || process.Started != started) return;
        if (!CanForceStop(coreRoot, process))
            throw new BackendBusyException("选定进程仍由运行中的任务使用，或无法确认归属。请关闭相关程序后重试。");

        DownloadCancellation.Check();
        if (!TerminateProcess(handle, 1) && WaitForSingleObject(handle, 0) != 0)
            throw new BackendBusyException("无法结束选定的进程。请手动关闭占用程序后重试。");
        if (WaitForSingleObject(handle, 5000) != 0)
            throw new BackendBusyException("选定进程尚未退出，请稍后重试。");
        Console.WriteLine($"BACKEND_PROCESS_STOPPED|{pid}");
    }

    private static bool CanForceStop(string coreRoot, BackendProcess process)
    {
        var interpreter = Path.Combine(BackendUpdateManager.PythonRoot(coreRoot), "python");
        if (!process.Path.Equals(Path.Combine(interpreter, "python.exe"), StringComparison.OrdinalIgnoreCase) &&
            !process.Path.Equals(Path.Combine(interpreter, "pythonw.exe"), StringComparison.OrdinalIgnoreCase))
            return false;
        return !Program.HasActiveBackendOwner(coreRoot, process);
    }

    internal static BackendProcess? ReadProcess(int pid)
    {
        using var handle = OpenProcess(QueryLimitedInformation | Synchronize, false, pid);
        return ReadProcess(handle, pid);
    }

    private static BackendProcess? ReadProcess(SafeProcessHandle handle, int pid)
    {
        if (handle.IsInvalid || WaitForSingleObject(handle, 0) != WaitTimeout ||
            !GetProcessTimes(handle, out var started, out _, out _, out _))
            return null;
        var buffer = new StringBuilder(32768);
        var size = buffer.Capacity;
        return QueryFullProcessImageName(handle, 0, buffer, ref size)
            ? new BackendProcess(pid, started, Path.GetFullPath(buffer.ToString()))
            : null;
    }

    private static BackendProcess? FindPython(string root)
    {
        // 按安装目录确认占用。文件位置无法确认时不凭进程名判断归属。
        foreach (var name in new[] { "python", "pythonw" })
        {
            foreach (var process in Process.GetProcessesByName(name))
            {
                using (process)
                {
                    var candidate = ReadProcess(process.Id);
                    if (candidate is not null && candidate.Path.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                        return candidate;
                }
            }
        }
        return null;
    }
}
