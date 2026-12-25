Imports System
Imports System.Diagnostics
Imports System.IO

Namespace videoenhancer

    ''' <summary>插件的固定便携目录；根目录由插件 DLL 的实际位置唯一确定。</summary>
    Friend NotInheritable Class PortableRuntime

        Private Sub New()
        End Sub

        Friend Shared ReadOnly Property PluginRoot As String = ResolvePluginRoot()
        Friend Shared ReadOnly Property ApplicationRoot As String =
            Path.Combine(PluginRoot, "videoenhancer")
        Friend Shared ReadOnly Property CacheRoot As String =
            Path.Combine(ApplicationRoot, "cache")
        Friend Shared ReadOnly Property WorkRoot As String =
            Path.Combine(ApplicationRoot, ".work")
        Friend Shared ReadOnly Property UpdateRoot As String =
            Path.Combine(ApplicationRoot, ".update")

        Friend Shared Function OpenBackendUse(coreRoot As String) As FileStream
            ' 与 CLI 共用同一安装目录下的后端使用锁。
            Dim folder = Path.Combine(coreRoot, ".videoenhancer-backend-update")
            Directory.CreateDirectory(folder)
            Try
                Return New FileStream(Path.Combine(folder, "activity.lock"), FileMode.OpenOrCreate,
                                      FileAccess.Read, FileShare.Read)
            Catch ex As IOException When (ex.HResult And &HFFFF) = 32 OrElse (ex.HResult And &HFFFF) = 33
                Throw New IOException("此安装正在更新后端。请等待更新结束后重试任务。", ex)
            End Try
        End Function

        Friend Shared Function CreateWorkFilePath(purpose As String, extension As String) As String
            Directory.CreateDirectory(WorkRoot)
            Dim safePurpose = If(String.IsNullOrWhiteSpace(purpose), "task", Path.GetFileName(purpose))
            Dim safeExtension = If(extension.StartsWith(".", StringComparison.Ordinal), extension, "." & extension)
            Return Path.Combine(WorkRoot, safePurpose & "-" & Guid.NewGuid().ToString("N") & safeExtension)
        End Function

        ''' <summary>把子进程的临时文件和常见计算缓存限制在插件便携目录内。</summary>
        Friend Shared Sub ConfigureProcess(startInfo As ProcessStartInfo)
            If startInfo Is Nothing OrElse startInfo.UseShellExecute Then Return

            Dim temporaryRoot = Path.Combine(WorkRoot, "tmp")
            Directory.CreateDirectory(temporaryRoot)
            ' 只修改子进程环境，3FUI 和其他插件仍使用宿主自己的配置。
            Dim profile = Path.Combine(CacheRoot, "profile")
            Dim local = Directory.CreateDirectory(Path.Combine(profile, "AppData", "Local"))
            Dim roaming = Directory.CreateDirectory(Path.Combine(profile, "AppData", "Roaming"))
            startInfo.Environment("USERPROFILE") = profile
            startInfo.Environment("HOME") = profile
            startInfo.Environment("LOCALAPPDATA") = local.FullName
            startInfo.Environment("APPDATA") = roaming.FullName
            startInfo.Environment("PYTHONNOUSERSITE") = "1"
            startInfo.Environment("TMPDIR") = temporaryRoot

            startInfo.Environment("TEMP") = temporaryRoot
            startInfo.Environment("TMP") = temporaryRoot
            startInfo.Environment("VIDEOENHANCER_WORK_DIR") = WorkRoot
            startInfo.Environment("XDG_CACHE_HOME") = CacheRoot
            startInfo.Environment("HF_HOME") = Path.Combine(CacheRoot, "huggingface")
            startInfo.Environment("TORCH_HOME") = Path.Combine(CacheRoot, "torch")
            startInfo.Environment("PIP_CACHE_DIR") = Path.Combine(CacheRoot, "pip")
            startInfo.Environment("UV_CACHE_DIR") = Path.Combine(CacheRoot, "uv")
            startInfo.Environment("CUDA_CACHE_PATH") = Path.Combine(CacheRoot, "cuda")
            startInfo.Environment("NUMBA_CACHE_DIR") = Path.Combine(CacheRoot, "numba")
            startInfo.Environment("MPLCONFIGDIR") = Path.Combine(CacheRoot, "matplotlib")
            startInfo.Environment("PYTHONPYCACHEPREFIX") = Path.Combine(CacheRoot, "pycache")
        End Sub

        Private Shared Function ResolvePluginRoot() As String
            Dim location = GetType(PortableRuntime).Assembly.Location
            If String.IsNullOrWhiteSpace(location) Then
                Throw New InvalidOperationException("无法确定 videoenhancer.3fui.dll 所在目录")
            End If
            Dim directory = Path.GetDirectoryName(Path.GetFullPath(location))
            If String.IsNullOrWhiteSpace(directory) Then
                Throw New InvalidOperationException("无法确定 videoenhancer.3fui.dll 所在目录")
            End If
            Return directory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
        End Function

    End Class

End Namespace
