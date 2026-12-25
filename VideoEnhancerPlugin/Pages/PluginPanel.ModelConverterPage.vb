Imports System
Imports System.Diagnostics
Imports System.Drawing
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Text.Json
Imports System.Text.RegularExpressions
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports LakeUI

Namespace videoenhancer

    Public Partial Class PluginPanel

        ' ── 模型转换器页 ──
        Private ReadOnly _lblConvertInput As New HtmlColorLabel()
        Private ReadOnly _lblConvertOutput As New HtmlColorLabel()
        Private ReadOnly _lblConvertStatus As New HtmlColorLabel()
        Private ReadOnly _btnPickPth As New ModernButton()
        Private ReadOnly _btnConvert As New ModernButton()
        Private _convertInputPath As String = ""
        Private _convertIsInterpolation As Boolean = False
        Private _convertArchitecture As String = ""
        Private _conversionRunning As Boolean = False
        ' ────────────────────────── 模型转换器页 ──────────────────────────

        Private Sub BuildOfficialConverterPage()
            _pageConverter.Dock = DockStyle.Fill
            _pageConverter.BackColor = Color.Transparent
            _pageConverter.Padding = New Padding(LakeParameterFormStandard.PagePadding,
                LakeParameterFormStandard.PageTopInset, LakeParameterFormStandard.PagePadding, 0)
            _pageConverter.AllowDrop = True
            AddHandler _pageConverter.DragEnter, AddressOf OnConverterDragEnter
            AddHandler _pageConverter.DragDrop, AddressOf OnConverterDragDrop

            Dim root As New ModernGridPanel With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 1,
                .RowCount = 5,
                .BackColor = Color.Transparent,
                .Margin = Padding.Empty,
                .Padding = Padding.Empty,
                .AllowDrop = True
            }
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(LakeParameterFormStandard.PageLeadHeight)))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(LakeParameterFormStandard.FieldRowHeight)))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(LakeParameterFormStandard.FieldRowHeight)))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(LakeParameterFormStandard.FieldRowHeight)))
            AddHandler root.DragEnter, AddressOf OnConverterDragEnter
            AddHandler root.DragDrop, AddressOf OnConverterDragDrop
            root.AddAt(CreateOfficialSectionHeading(
                "模型转换", "超分与 RIFE 补帧分别构建 TensorRT"), 0, 0)

            Dim inputRow = CreateModuleRow(
                140.0F, CSng(LakeParameterFormStandard.ColumnGap), -1.0F)
            inputRow.AllowDrop = True
            ConfigureActionButton(_btnPickPth, "选择或拖入权重", False, 140)
            _btnPickPth.Dock = DockStyle.None
            _btnPickPth.Anchor = AnchorStyles.None
            _btnPickPth.Margin = Padding.Empty
            AddHandler _btnPickPth.Click, AddressOf OnPickPthClick
            _lblConvertInput.Text = "<font color=#888888>支持 .pth / .pt / .pkl / .onnx</font>"
            _lblConvertInput.AutoSize = False
            _lblConvertInput.TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft
            inputRow.AddColumn(_btnPickPth, 0)
            inputRow.AddColumn(CreateWorkbenchValueBox(_lblConvertInput), 2)
            AddHandler inputRow.DragEnter, AddressOf OnConverterDragEnter
            AddHandler inputRow.DragDrop, AddressOf OnConverterDragDrop
            root.AddAt(inputRow, 0, 1)

            Dim outputRow = CreateModuleRow(
                140.0F, CSng(LakeParameterFormStandard.ColumnGap), -1.0F)
            Dim outputCaption = CreateOfficialCaption("输出目录")
            outputCaption.TextAlign = ContentAlignment.MiddleLeft
            outputCaption.Padding = New Padding(10, 0, 0, 0)
            _lblConvertOutput.Text = "<font color=#888888>选择模型后自动确定</font>"
            _lblConvertOutput.AutoSize = False
            _lblConvertOutput.TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft
            outputRow.AddColumn(outputCaption, 0)
            outputRow.AddColumn(CreateWorkbenchValueBox(_lblConvertOutput), 2)
            root.AddAt(outputRow, 0, 2)

            Dim information As New HtmlColorLabel With {
                .Dock = DockStyle.Fill,
                .Margin = New Padding(0, 12, 0, 8),
                .Padding = Padding.Empty,
                .BackColor1 = Color.Transparent,
                .BorderSize = 0,
                .ForeColor = UiTextMuted,
                .AutoSize = False,
                .LineSpacing = 7,
                .TextAlign = HtmlColorLabel.TextAlignEnum.TopLeft,
                .Text = "<font color=#DCDCDC><b>PyTorch / ONNX → TensorRT Engine</b></font><br/>" &
                        "<font color=#888888>超分 Engine 输出到 Engine-Cache\TensorRT-Personalized；RIFE 使用 flow/encode 专用流程。</font><br/>" &
                        "<font color=#888888>转换完全在本机进行，不会上传模型；复杂模型可能需要数分钟。</font><br/>" &
                        "<font color=#888888>Engine 与显卡、TensorRT 和 CUDA 版本绑定，换设备后建议重新转换。</font>"
            }
            root.AddAt(information, 0, 3)

            Dim actionRow = CreateModuleRow(
                148.0F, CSng(LakeParameterFormStandard.ColumnGap), -1.0F)
            ConfigureActionButton(_btnConvert, "开始离线转换", True, 148)
            _btnConvert.Dock = DockStyle.None
            _btnConvert.Anchor = AnchorStyles.None
            _btnConvert.Margin = Padding.Empty
            _btnConvert.Enabled = False
            AddHandler _btnConvert.Click, AddressOf OnConvertModelClick
            _lblConvertStatus.Text = "<font color=#888888>等待选择模型…</font>"
            _lblConvertStatus.AutoSize = False
            _lblConvertStatus.Dock = DockStyle.Fill
            _lblConvertStatus.Margin = Padding.Empty
            _lblConvertStatus.TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft
            actionRow.AddColumn(_btnConvert, 0)
            actionRow.AddColumn(_lblConvertStatus, 2)
            root.AddAt(actionRow, 0, 4)
            _pageConverter.Controls.Add(root)
        End Sub

        Private Sub OnConverterDragEnter(sender As Object, e As DragEventArgs)
            If Not _conversionRunning AndAlso e.Data IsNot Nothing AndAlso e.Data.GetDataPresent(DataFormats.FileDrop) Then
                Dim paths = TryCast(e.Data.GetData(DataFormats.FileDrop), String())
                If paths IsNot Nothing AndAlso paths.Length > 0 AndAlso
                    IsTensorRtSourceExtension(paths(0)) Then
                    e.Effect = DragDropEffects.Copy
                    Return
                End If
            End If
            e.Effect = DragDropEffects.None
        End Sub

        Private Sub OnConverterDragDrop(sender As Object, e As DragEventArgs)
            Dim paths = TryCast(e.Data.GetData(DataFormats.FileDrop), String())
            If paths IsNot Nothing AndAlso paths.Length > 0 Then
                SelectConverterInput(paths(0))
            End If
        End Sub

        Private Sub OnPickPthClick(sender As Object, e As EventArgs)
            Using dialog As New OpenFileDialog With {
                .AddToRecent = False, .RestoreDirectory = True,
                .Title = "选择超分 ONNX 模型或 PyTorch 权重",
                .Filter = "模型 (*.pth;*.pt;*.pkl;*.onnx)|*.pth;*.pt;*.pkl;*.onnx|所有文件 (*.*)|*.*",
                .CheckFileExists = True,
                .Multiselect = False
            }
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    SelectConverterInput(dialog.FileName)
                End If
            End Using
        End Sub

        Private Async Sub SelectConverterInput(modelPath As String)
            If _conversionRunning Then Return
            If Not File.Exists(modelPath) OrElse Not IsTensorRtSourceExtension(modelPath) Then
                SetConverterStatus("只支持有效的 .pth、.pt、.pkl 或 .onnx 模型文件。", True)
                Return
            End If
            Dim inputPath = Path.GetFullPath(modelPath)
            _convertInputPath = inputPath
            _convertIsInterpolation = False
            _convertArchitecture = ""
            _btnConvert.Enabled = False
            SetConverterStatus("正在读取权重结构并识别模型架构…", False)

            Dim isOnnx = String.Equals(Path.GetExtension(_convertInputPath), ".onnx", StringComparison.OrdinalIgnoreCase)
            Dim inspection As Tuple(Of Boolean, String, String)
            Try
                inspection = If(isOnnx, New Tuple(Of Boolean, String, String)(False, "", ""),
                                Await Task.Run(Function() InspectConverterModel(inputPath)))
            Catch ex As Exception
                If Not IsDisposed AndAlso Not Disposing AndAlso _convertInputPath = inputPath Then
                    SetConverterStatus(ex.Message, True)
                End If
                Return
            End Try
            If IsDisposed OrElse Disposing OrElse _convertInputPath <> inputPath Then Return
            If inspection.Item1 Then
                _convertIsInterpolation = True
                _convertArchitecture = inspection.Item2
            ElseIf Not String.IsNullOrWhiteSpace(inspection.Item3) AndAlso
                Not String.Equals(Path.GetExtension(_convertInputPath), ".pth", StringComparison.OrdinalIgnoreCase) Then
                SetConverterStatus(inspection.Item3, True)
                Return
            End If

            Dim outputDir = ConverterOutputDirectory(_convertIsInterpolation)
            _lblConvertInput.Text = "<font color=#DCDCDC>" & EscapeHtml(_convertInputPath) & "</font>"
            _lblConvertOutput.Text = "<font color=#DCDCDC>" & EscapeHtml(outputDir) & "</font>"
            _btnConvert.Enabled = Not _conversionRunning
            If _convertIsInterpolation Then
                _btnConvert.Text = "预构建 1080p RIFE Engine"
                SetConverterStatus("已识别 " & _convertArchitecture & "；将使用 RVE flow/encode 专用构建流程。", False)
            Else
                _btnConvert.Text = "开始转换  →"
                SetConverterStatus("超分模型已就绪，点击「开始转换」。", False)
            End If
        End Sub

        Private Shared Function IsTensorRtSourceExtension(filePath As String) As Boolean
            Dim extension = Path.GetExtension(filePath)
            Return String.Equals(extension, ".pth", StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(extension, ".pt", StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(extension, ".pkl", StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(extension, ".onnx", StringComparison.OrdinalIgnoreCase)
        End Function

        Private Async Sub OnConvertModelClick(sender As Object, e As EventArgs)
            If _conversionRunning OrElse Not File.Exists(_convertInputPath) Then Return
            Dim inputPath = _convertInputPath
            Dim isRife = _convertIsInterpolation
            Dim outputDir = ConverterOutputDirectory(isRife)
            _conversionRunning = True
            _btnConvert.Enabled = False
            _btnPickPth.Enabled = False
            SetConverterStatus("正在离线编译 TensorRT Engine；复杂模型可能需要数分钟，请勿关闭程序…", False)
            Try
                Dim progress = Sub(line As String)
                                   Dim match = Regex.Match(line.Trim(), "^VIDEOENHANCER_TRT_PROGRESS\|[^|]+\|(\d+)\|?(.*)$", RegexOptions.IgnoreCase)
                                   If Not match.Success Then Return
                                   Dim percent As Integer
                                   If Not Integer.TryParse(match.Groups(1).Value, percent) Then Return
                                   percent = Math.Max(0, Math.Min(100, percent))
                                   Dim detail = match.Groups(2).Value.Trim()
                                   Dim statusText = "构建 TensorRT Engine " & percent.ToString() & "%" & If(String.IsNullOrWhiteSpace(detail), "", "：" & detail)
                                   Try
                                       If Not IsDisposed AndAlso IsHandleCreated Then
                                           BeginInvoke(New Action(Sub() SetConverterStatus(statusText, False)))
                                       End If
                                   Catch ex As InvalidOperationException
                                   End Try
                               End Sub
                Dim operation = If(isRife, "--prepare-interp-engine", "--prepare-upscale-engine")
                Dim result = Await Task.Run(Function() RunConverterProcess(operation, inputPath, progress))
                If IsDisposed OrElse Disposing Then Return
                If result.Item1 = 0 Then
                    Dim enginePath = LastEnginePath(result.Item2)
                    If isRife Then
                        SetConverterStatus("RIFE Engine 已就绪；实际任务分辨率不同时会自动构建对应缓存。", False)
                        If _config.InterpBackend = "tensorrt" Then RefreshInterpModels()
                    Else
                        SetConverterStatus("转换完成：" & If(String.IsNullOrWhiteSpace(enginePath), outputDir, enginePath), False)
                        If _config.Backend = "tensorrt" Then RefreshUpscaleModels()
                    End If
                Else
                    SetConverterStatus("转换失败：" & LastNonEmptyLine(result.Item2), True)
                End If
            Catch ex As Exception
                If Not IsDisposed AndAlso Not Disposing Then SetConverterStatus("转换失败：" & ex.Message, True)
            Finally
                _conversionRunning = False
                If Not IsDisposed AndAlso Not Disposing Then
                    _btnPickPth.Enabled = True
                    _btnConvert.Enabled = File.Exists(_convertInputPath)
                End If
            End Try
        End Sub

        Private Function RunConverterProcess(operation As String, inputPath As String,
                                             progress As Action(Of String)) As Tuple(Of Integer, String)
            Dim psi As New ProcessStartInfo With {
                .FileName = _config.ExePath,
                .WorkingDirectory = ResolveCoreRoot(),
                .UseShellExecute = False,
                .CreateNoWindow = True,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True,
                .StandardOutputEncoding = Encoding.UTF8,
                .StandardErrorEncoding = Encoding.UTF8
            }
            PortableRuntime.ConfigureProcess(psi)
            psi.ArgumentList.Add(operation)
            psi.ArgumentList.Add(inputPath)
            Using child As New Process With {.StartInfo = psi}
                _panelProcessLifetime.Start(child)
                Dim errors = child.StandardError.ReadToEndAsync()
                Dim output As New StringBuilder()
                While True
                    Dim line = child.StandardOutput.ReadLine()
                    If line Is Nothing Then Exit While
                    output.AppendLine(line)
                    progress?.Invoke(line)
                End While
                child.WaitForExit()
                output.Append(errors.GetAwaiter().GetResult())
                Return Tuple.Create(child.ExitCode, output.ToString())
            End Using
        End Function

        Private Function ResolveCoreRoot() As String
            Return PluginConfig.ApplicationRoot
        End Function

        Private Function ConverterOutputDirectory(isRife As Boolean) As String
            Return Path.Combine(ResolveCoreRoot(), "models", "Engine-Cache", If(isRife, "RIFE", "TensorRT-Personalized"))
        End Function

        Private Sub SetConverterStatus(text As String, isError As Boolean)
            Dim color = If(isError, "#F4707A", "#53D2A2")
            _lblConvertStatus.Text = "<font color=" & color & ">" & EscapeHtml(If(text, "")) & "</font>"
        End Sub

        Friend Shared Function LastNonEmptyLine(text As String) As String
            If String.IsNullOrWhiteSpace(text) Then Return "未返回详细信息"
            Dim lines = text.Replace(Convert.ToChar(13), Convert.ToChar(10)).Split(Convert.ToChar(10))
            For i As Integer = lines.Length - 1 To 0 Step -1
                If Not String.IsNullOrWhiteSpace(lines(i)) Then Return lines(i).Trim()
            Next
            Return "未返回详细信息"
        End Function

        Private Shared Function LastEnginePath(text As String) As String
            If Not String.IsNullOrWhiteSpace(text) Then
                Dim lines = text.Replace(Convert.ToChar(13), Convert.ToChar(10)).Split(Convert.ToChar(10))
                For i As Integer = lines.Length - 1 To 0 Step -1
                    Dim line = lines(i).Trim()
                    If line.EndsWith(".engine", StringComparison.OrdinalIgnoreCase) AndAlso Not line.Contains("|"c) Then
                        Return line
                    End If
                Next
            End If
            Return LastNonEmptyLine(text)
        End Function

        ''' <summary>从 CLI 标准错误中提取可直接展示给用户的错误正文。</summary>
        Private Shared Function CliErrorMessage(text As String, fallback As String) As String
            If String.IsNullOrWhiteSpace(text) Then Return fallback
            Dim lines = text.Replace(Convert.ToChar(13), Convert.ToChar(10)).Split(Convert.ToChar(10))
            For Each rawLine In lines
                Dim line = rawLine.Trim()
                If line.StartsWith("[错误]", StringComparison.Ordinal) Then
                    Return line.Substring(4).Trim()
                End If
            Next
            For Each rawLine In lines
                Dim line = rawLine.Trim()
                If line.Length > 0 AndAlso Not line.Contains("|") Then Return line
            Next
            Return fallback
        End Function

        Private Function InspectConverterModel(modelPath As String) As Tuple(Of Boolean, String, String)
            Dim capture = RunConverterProcess("--inspect-interp-model", modelPath, Nothing)
            Dim jsonLine = capture.Item2.Replace(Convert.ToChar(13).ToString(), "").
                Split(Convert.ToChar(10)).
                Select(Function(line) line.Trim()).LastOrDefault(Function(line) line.StartsWith("{"))
            If String.IsNullOrWhiteSpace(jsonLine) Then
                Return New Tuple(Of Boolean, String, String)(False, "", LastNonEmptyLine(capture.Item2))
            End If
            Try
                Using document = JsonDocument.Parse(jsonLine)
                    Dim item = document.RootElement
                    Dim architecture = item.GetProperty("architecture").GetString()
                    Dim canTensorRt = item.GetProperty("tensorrt").GetBoolean()
                    Dim modelError = item.GetProperty("error").GetString()
                    If canTensorRt Then Return New Tuple(Of Boolean, String, String)(True, architecture, "")
                    If Not String.IsNullOrWhiteSpace(architecture) Then
                        Return New Tuple(Of Boolean, String, String)(False, architecture,
                            architecture & " 当前只支持 CUDA/PyTorch 补帧，不支持 TensorRT。")
                    End If
                    Return New Tuple(Of Boolean, String, String)(False, "", modelError)
                End Using
            Catch ex As Exception
                Return New Tuple(Of Boolean, String, String)(False, "", "模型架构检查失败：" & ex.Message)
            End Try
        End Function

    End Class

End Namespace
