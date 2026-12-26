Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Linq
Imports System.Text
Imports System.Text.Json
Imports System.Threading
Imports System.Threading.Tasks

Namespace videoenhancer
    Friend NotInheritable Class ModelCatalogClient
        Private Shared ReadOnly JsonOptions As New JsonSerializerOptions With {.PropertyNameCaseInsensitive = True}

        ' 查询跟随面板取消。导入、保存和删除会同时改动清单与文件，让 CLI 完成写入或回滚。
        Friend Shared Async Function RunAsync(exePath As String, arguments As String(),
                                              Optional lifetime As PanelProcessLifetime = Nothing,
                                              Optional cancellation As CancellationToken = Nothing,
                                              Optional timeoutMs As Integer = Timeout.Infinite) As Task(Of (Output As String, Errors As String, Code As Integer))
            Dim psi As New ProcessStartInfo With {
                .FileName = exePath, .UseShellExecute = False, .CreateNoWindow = True,
                .RedirectStandardOutput = True, .RedirectStandardError = True,
                .StandardOutputEncoding = Encoding.UTF8, .StandardErrorEncoding = Encoding.UTF8
            }
            PortableRuntime.ConfigureProcess(psi)
            psi.ArgumentList.Add("--json")
            For Each argument In arguments
                psi.ArgumentList.Add(argument)
            Next
            Using child As New Process With {.StartInfo = psi}
                Await Task.Run(Sub()
                                   If lifetime IsNot Nothing Then
                                       lifetime.Start(child)
                                   ElseIf Not child.Start() Then
                                       Throw New InvalidOperationException("无法启动模型管理进程")
                                   End If
                               End Sub, cancellation).ConfigureAwait(False)
                ' 大量诊断信息会写满管道。两个流并行读，超时覆盖进程和管道的整个等待过程。
                Dim output = child.StandardOutput.ReadToEndAsync()
                Dim errors = child.StandardError.ReadToEndAsync()
                Try
                    Await Task.WhenAll(child.WaitForExitAsync(), output, errors).
                        WaitAsync(TimeSpan.FromMilliseconds(timeoutMs), cancellation).ConfigureAwait(False)
                Catch ex As Exception When TypeOf ex Is OperationCanceledException OrElse TypeOf ex Is TimeoutException
                    Try
                        child.Kill(entireProcessTree:=True)
                    Catch exited As InvalidOperationException
                        ' 面板关闭时，进程可能已经随作业对象退出。
                    End Try
                    cancellation.ThrowIfCancellationRequested()
                    Throw New TimeoutException("模型目录查询超时", ex)
                End Try
                Return (Await output, Await errors, child.ExitCode)
            End Using
        End Function

        Friend Shared Async Function CheckedOutputAsync(exePath As String, arguments As String(),
                                                        Optional lifetime As PanelProcessLifetime = Nothing,
                                                        Optional cancellation As CancellationToken = Nothing,
                                                        Optional timeoutMs As Integer = Timeout.Infinite) As Task(Of String)
            Dim response = Await RunAsync(exePath, arguments, lifetime, cancellation, timeoutMs).ConfigureAwait(False)
            If response.Code <> 0 Then
                Dim detail = If(String.IsNullOrWhiteSpace(response.Errors), response.Output, response.Errors)
                Throw New InvalidOperationException(PluginPanel.LastNonEmptyLine(detail))
            End If
            Return response.Output
        End Function

        ' 目录由 CLI 以单行 JSON 返回。空数组和读取失败含义不同。
        Private Shared Async Function QueryAsync(Of T As Class)(exePath As String, arguments As String(),
                                                                lifetime As PanelProcessLifetime, cancellation As CancellationToken,
                                                                timeoutMs As Integer) As Task(Of List(Of T))
            Dim output = Await CheckedOutputAsync(exePath, arguments, lifetime, cancellation, timeoutMs).ConfigureAwait(False)
            Return ParseItems(Of T)(output)
        End Function

        Friend Shared Function ParseItems(Of T As Class)(output As String) As List(Of T)
            Dim line = output.Split(Convert.ToChar(10)).LastOrDefault(Function(value) value.TrimStart().StartsWith("["c))
            If line Is Nothing Then Throw New JsonException("模型管理进程缺少 JSON 数组")
            Return JsonSerializer.Deserialize(Of List(Of T))(line, JsonOptions).Where(Function(item) item IsNot Nothing).ToList()
        End Function

        Friend Shared Async Function RunModelCatalogAsync(exePath As String, backend As String, interpolation As Boolean,
                                                         lifetime As PanelProcessLifetime, cancellation As CancellationToken) As Task(Of List(Of ModelCatalogItem))
            Dim args = {If(interpolation, "--list-interp-model-catalog", "--list-model-catalog"),
                        If(interpolation, "-interp-backend", "-backend"), backend}
            Dim items = Await QueryAsync(Of ModelCatalogItem)(exePath, args, lifetime, cancellation, 180000).ConfigureAwait(False)
            Return items.Where(Function(item) Not String.IsNullOrWhiteSpace(item.Id)).
                DistinctBy(Function(item) item.Id, StringComparer.OrdinalIgnoreCase).ToList()
        End Function

        Friend Shared Function RunUserModelListAsync(exePath As String, lifetime As PanelProcessLifetime) As Task(Of List(Of UserModelItem))
            Return QueryAsync(Of UserModelItem)(exePath, {"--list-user-models"}, lifetime, CancellationToken.None, 30000)
        End Function
    End Class
End Namespace
