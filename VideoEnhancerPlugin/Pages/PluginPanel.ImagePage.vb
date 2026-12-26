Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Drawing
Imports System.IO
Imports System.Linq
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.Json
Imports System.Text.RegularExpressions
Imports System.Reflection
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports LakeUI

Namespace videoenhancer

    Public Partial Class PluginPanel

        ' ── 图片超分页（独立选项卡，沿用超分工作台的超分引擎与模型）──
        Private ReadOnly _pageImage As New ModernPanel()
        Private _imageRoot As DpiLayoutPanel
        Private ReadOnly _btnImageFiles As New ModernButton()
        Private ReadOnly _btnImageFolder As New ModernButton()
        Private ReadOnly _btnImageOutput As New ModernButton()
        Private ReadOnly _btnImageStart As New ModernButton()
        Private ReadOnly _btnImageClear As New ModernButton()
        Private ReadOnly _btnImageErrorDetails As New ModernButton()
        Private ReadOnly _switchImageOriginal As New LakeUI.BooleanSwitch()
        Private ReadOnly _switchImagePng As New LakeUI.BooleanSwitch()
        Private ReadOnly _txtImageOutput As New ModernTextBox()
        Private ReadOnly _cmbImageSuffix As New WheelLockedComboBox()
        Private ReadOnly _cmbImageFormat As New WheelLockedComboBox()
        Private ReadOnly _cmbImageOutputScale As New WheelLockedComboBox()
        Private _imageOutputScaleHint As LakeTextLabel
        Private ReadOnly _lblImageInputs As New HtmlColorLabel()
        Private ReadOnly _lblImageOutput As New HtmlColorLabel()
        Private ReadOnly _lblImageProgress As New HtmlColorLabel()
        Private ReadOnly _imageProgress As New ExcellentProgressBar()
        Private ReadOnly _imageFiles As New List(Of String)()
        Private ReadOnly _imageFolders As New List(Of String)()
        Private _imageProcess As Process
        Private _imageRunning As Boolean
        Private _imageCompleteReceived As Boolean
        Private _imageErrorDetails As String = ""
        Private _imageErrorLogPath As String = ""
        ' ────────────────────────── 图片超分页 ──────────────────────────

        Private Sub BuildOfficialImagePage()
            ConfigureWorkbenchPage(_pageImage)
            Dim root As New ModernGridPanel With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 1,
                .RowCount = 8,
                .BackColor = Color.Transparent,
                .Margin = Padding.Empty,
                .Padding = Padding.Empty
            }
            _imageRoot = root
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(LakeParameterFormStandard.PageLeadHeight)))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(LakeParameterFormStandard.FieldRowHeight)))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(LakeParameterFormStandard.FieldRowHeight)))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(LakeParameterFormStandard.FieldRowHeight)))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(LakeParameterFormStandard.FieldRowHeight)))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(LakeParameterFormStandard.FieldRowHeight)))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 48.0F))
            root.AddAt(CreateOfficialSectionHeading(
                "图片超分", "沿用超分工作台模型，可拖入文件或文件夹"),
                0, 0)

            Dim filesWidth = ConfigureImageButton(_btnImageFiles, "选择图片", 112)
            Dim folderWidth = ConfigureImageButton(_btnImageFolder, "选择文件夹", 132)
            Dim clearWidth = ConfigureImageButton(_btnImageClear, "移除所有", 96)
            Dim imageInputRow = CreateModuleRow(
                CSng(filesWidth), CSng(LakeParameterFormStandard.ColumnGap),
                CSng(folderWidth), CSng(LakeParameterFormStandard.ColumnGap),
                CSng(clearWidth), CSng(LakeParameterFormStandard.ColumnGap), -1.0F)
            imageInputRow.AllowDrop = True
            For Each button In New ModernButton() {_btnImageFiles, _btnImageFolder, _btnImageClear}
                button.Dock = DockStyle.None
                button.Anchor = AnchorStyles.None
                button.Margin = Padding.Empty
            Next
            AddHandler _btnImageFiles.Click, AddressOf OnPickImageFiles
            AddHandler _btnImageFolder.Click, AddressOf OnPickImageFolder
            AddHandler _btnImageClear.Click, AddressOf OnClearImages
            _lblImageInputs.AutoSize = False
            _lblImageInputs.TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft
            _lblImageInputs.Text = "<font color=#888888>尚未选择图片</font>"
            imageInputRow.AddColumn(_btnImageFiles, 0)
            imageInputRow.AddColumn(_btnImageFolder, 2)
            imageInputRow.AddColumn(_btnImageClear, 4)
            imageInputRow.AddColumn(CreateWorkbenchValueBox(_lblImageInputs), 6)
            AddHandler imageInputRow.DragEnter, AddressOf OnImageDragEnter
            AddHandler imageInputRow.DragDrop, AddressOf OnImageDragDrop
            root.AddAt(imageInputRow, 0, 1)

            Dim outputWidth = ConfigureImageButton(_btnImageOutput, "选择输出目录", 132)
            Dim imageOutputRow = CreateModuleRow(
                CSng(outputWidth), CSng(LakeParameterFormStandard.ColumnGap), -1.0F)
            _btnImageOutput.Dock = DockStyle.None
            _btnImageOutput.Anchor = AnchorStyles.None
            _btnImageOutput.Margin = Padding.Empty
            AddHandler _btnImageOutput.Click, AddressOf OnPickImageOutput
            ConfigureOfficialTextBox(_txtImageOutput, "留空即输出到源目录")
            _txtImageOutput.Margin = Padding.Empty
            Dim initialOutput = If(_config.ImageOutputOriginal, "", _config.ImageOutput)
            _txtImageOutput.Text = initialOutput
            _config.ImageOutput = initialOutput
            _config.ImageOutputOriginal = String.IsNullOrWhiteSpace(initialOutput)
            AddHandler _txtImageOutput.TextChanged, AddressOf OnImageOutputTextChanged
            imageOutputRow.AddColumn(_btnImageOutput, 0)
            imageOutputRow.AddColumn(CreateWorkbenchValueBox(_txtImageOutput), 2)
            root.AddAt(imageOutputRow, 0, 2)

            Dim imageOptionsRow = CreateModuleRow(-1.0F, CSng(LakeParameterFormStandard.ColumnGap), -1.0F)

            _cmbImageSuffix.Items.Add("处理时间戳")
            _cmbImageSuffix.Items.Add("模型名称")
            _cmbImageSuffix.SelectedIndex = If(String.Equals(_config.ImageSuffix, "model", StringComparison.OrdinalIgnoreCase), 1, 0)
            _cmbImageSuffix.WaterText = "选择命名方式…"
            ConfigureWorkbenchCombo(_cmbImageSuffix, "命名方式", LakeParameterTone.Transform)
            _cmbImageSuffix.Editable = False
            _cmbImageSuffix.Dock = DockStyle.Fill
            _cmbImageSuffix.Margin = Padding.Empty
            AddHandler _cmbImageSuffix.SelectedIndexChanged, AddressOf OnImageSuffixChanged

            _cmbImageFormat.Items.Add("无损 PNG")
            _cmbImageFormat.Items.Add("保留 PNG / TIFF")
            _cmbImageFormat.SelectedIndex = If(_config.ImagePng, 0, 1)
            _cmbImageFormat.WaterText = "选择输出格式…"
            ConfigureWorkbenchCombo(_cmbImageFormat, "输出格式", LakeParameterTone.Transform)
            _cmbImageFormat.Editable = False
            _cmbImageFormat.Dock = DockStyle.Fill
            _cmbImageFormat.Margin = Padding.Empty
            AddHandler _cmbImageFormat.SelectedIndexChanged, AddressOf OnImageFormatChanged

            Dim startWidth = ConfigureActionButton(_btnImageStart, "开始增强", True, 96)
            AddHandler _btnImageStart.Click, AddressOf OnStartImageProcessing

            imageOptionsRow.AddColumn(_cmbImageSuffix, 0)
            imageOptionsRow.AddColumn(_cmbImageFormat, 2)
            root.AddAt(imageOptionsRow, 0, 3)

            ConfigureOutputScaleCombo(_cmbImageOutputScale)
            ConfigureWorkbenchComboStyle(
                _cmbImageOutputScale, "输出倍率",
                LakeParameterFormStandard.ToneColor(LakeParameterTone.Transform))
            _cmbImageOutputScale.Margin = Padding.Empty
            _imageOutputScaleHint = CreateOfficialCaption("原生推理倍率", UiTextMuted)
            _imageOutputScaleHint.TextAlign = ContentAlignment.MiddleLeft
            _imageOutputScaleHint.Padding = New Padding(10, 0, 0, 0)
            _imageOutputScaleHint.Margin = Padding.Empty
            _btnImageStart.Dock = DockStyle.None
            _btnImageStart.Anchor = AnchorStyles.None
            _btnImageStart.Margin = Padding.Empty
            Dim scaleRow = CreateModuleRow(
                CSng(LakeParameterFormStandard.EditorWidth),
                CSng(LakeParameterFormStandard.ColumnGap), -1.0F,
                CSng(LakeParameterFormStandard.ColumnGap), CSng(startWidth))
            scaleRow.AddColumn(_cmbImageOutputScale, 0)
            scaleRow.AddColumn(_imageOutputScaleHint, 2)
            scaleRow.AddColumn(_btnImageStart, 4)
            root.AddAt(scaleRow, 0, 4)
            SyncOutputScaleControls()

            Dim progressRow = CreateModuleRow(-1.0F)
            _imageProgress.Minimum = 0
            _imageProgress.Maximum = 1000
            _imageProgress.Dock = DockStyle.Fill
            _imageProgress.Margin = New Padding(0, 7, 0, 7)
            _imageProgress.TrackColor = Color.FromArgb(40, 220, 220, 220)
            _imageProgress.FillColor = UiAccent
            _imageProgress.FillGradientColor = Color.FromArgb(120, 204, 255)
            _imageProgress.FillGradientMode = ExcellentProgressBar.FillGradientModeEnum.WithinProgress
            _imageProgress.BackColor1 = Color.Transparent
            _imageProgress.BorderColor = Color.Transparent
            _imageProgress.BorderSize = 0
            _imageProgress.BorderRadius = 8
            _lblImageProgress.AutoSize = False
            _lblImageProgress.Dock = DockStyle.Fill
            _lblImageProgress.Margin = Padding.Empty
            _lblImageProgress.TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft
            _lblImageProgress.Text = "<font color=#888888>等待开始</font>"
            progressRow.AddColumn(_imageProgress, 0)
            root.AddAt(progressRow, 0, 5)
            Dim statusRow As New ModernHorizontalPanel(
                -1.0F, 12.0F, CSng(ConfigureActionButton(_btnImageErrorDetails, "查看错误详情", False, 128))) With {
                .Dock = DockStyle.Top,
                .Margin = Padding.Empty,
                .Padding = Padding.Empty,
                .ContentTop = 8
            }
            statusRow.AddColumn(_lblImageProgress, 0)
            _btnImageErrorDetails.Dock = DockStyle.None
            _btnImageErrorDetails.Anchor = AnchorStyles.None
            _btnImageErrorDetails.Margin = Padding.Empty
            _btnImageErrorDetails.Enabled = False
            AddHandler _btnImageErrorDetails.Click, AddressOf OnImageErrorDetails
            statusRow.AddColumn(_btnImageErrorDetails, 2)
            root.AddAt(statusRow, 0, 7)
            _pageImage.Controls.Add(root)
            BindScrollableGpuBackgroundSources(root, ModernPanel1)
        End Sub

        Private Shared Function ConfigureImageButton(button As ModernButton, text As String,
                                                     width As Integer) As Integer
            Return ConfigureActionButton(button, text, False, width, 28)
        End Function

        Private Sub OnPickImageFiles(sender As Object, e As EventArgs)
            Using dialog As New OpenFileDialog With {
                .AddToRecent = False, .RestoreDirectory = True,
                .Title = "选择要超分的图片", .Multiselect = True,
                .Filter = "图片文件|*.png;*.jpg;*.jpeg;*.webp;*.bmp;*.tif;*.tiff;*.avif|所有文件|*.*"
            }
                If dialog.ShowDialog() = DialogResult.OK Then AddImagePaths(dialog.FileNames)
            End Using
        End Sub

        Private Sub OnPickImageFolder(sender As Object, e As EventArgs)
            Using dialog As New FolderBrowserDialog With {.AddToRecent = False, .Description = "选择图片文件夹（将递归处理子目录）", .ShowNewFolderButton = False}
                If dialog.ShowDialog() = DialogResult.OK Then AddImagePaths(New String() {dialog.SelectedPath})
            End Using
        End Sub

        Private Sub OnPickImageOutput(sender As Object, e As EventArgs)
            Using dialog As New FolderBrowserDialog With {.AddToRecent = False, .Description = "选择图片输出文件夹", .ShowNewFolderButton = True}
                Dim currentOutput = _txtImageOutput.Text.Trim()
                If Directory.Exists(currentOutput) Then dialog.SelectedPath = currentOutput
                If dialog.ShowDialog() = DialogResult.OK Then
                    _txtImageOutput.Text = dialog.SelectedPath
                End If
            End Using
        End Sub

        Private Sub OnImageOutputTextChanged(sender As Object, e As EventArgs)
            Dim outputPath = _txtImageOutput.Text.Trim()
            _config.ImageOutput = outputPath
            _config.ImageOutputOriginal = String.IsNullOrWhiteSpace(outputPath)
            _config.Save()
        End Sub

        Private Sub OnImageDragEnter(sender As Object, e As DragEventArgs)
            If e.Data.GetDataPresent(DataFormats.FileDrop) Then e.Effect = DragDropEffects.Copy
        End Sub

        Private Sub OnImageDragDrop(sender As Object, e As DragEventArgs)
            Dim paths = TryCast(e.Data.GetData(DataFormats.FileDrop), String())
            If paths IsNot Nothing Then AddImagePaths(paths)
        End Sub

        Private Sub AddImagePaths(paths As IEnumerable(Of String))
            Dim supported = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {".png", ".jpg", ".jpeg", ".webp", ".bmp", ".tif", ".tiff", ".avif"}
            For Each path In paths
                If Directory.Exists(path) Then
                    If Not _imageFolders.Contains(path, StringComparer.OrdinalIgnoreCase) Then _imageFolders.Add(path)
                ElseIf File.Exists(path) AndAlso supported.Contains(IO.Path.GetExtension(path)) Then
                    If Not _imageFiles.Contains(path, StringComparer.OrdinalIgnoreCase) Then _imageFiles.Add(path)
                End If
            Next
            _lblImageInputs.Text = "<font color=#DCDCDC>已选择 " & _imageFiles.Count & " 个文件、" & _imageFolders.Count & " 个递归文件夹</font>"
        End Sub

        Private Sub OnClearImages(sender As Object, e As EventArgs)
            If _imageRunning Then
                ShowStatus("图片任务运行中，暂不能清空输入", True)
                Return
            End If
            _imageFiles.Clear()
            _imageFolders.Clear()
            _lblImageInputs.Text = "<font color=#888888>尚未选择图片</font>"
        End Sub

        Private Sub OnImageOriginalChanged(sender As Object, e As EventArgs)
            _config.ImageOutputOriginal = _switchImageOriginal.Checked
            _config.Save()
            RefreshImageOutputLabel()
        End Sub

        Private Sub OnImagePngChanged(sender As Object, e As EventArgs)
            _config.ImagePng = _switchImagePng.Checked
            _config.Save()
        End Sub

        Private Sub OnImageSuffixChanged(sender As Object, e As EventArgs)
            _config.ImageSuffix = If(_cmbImageSuffix.SelectedIndex = 1, "model", "timestamp")
            _config.Save()
        End Sub

        Private Sub OnImageFormatChanged(sender As Object, e As EventArgs)
            _config.ImagePng = _cmbImageFormat.SelectedIndex <> 1
            _config.Save()
        End Sub

        Private Sub RefreshImageOutputLabel()
            _btnImageOutput.Enabled = Not _switchImageOriginal.Checked
            Dim text = If(_switchImageOriginal.Checked, "原图片所在目录", If(String.IsNullOrWhiteSpace(_config.ImageOutput), "尚未指定输出文件夹", _config.ImageOutput))
            _lblImageOutput.Text = If(String.IsNullOrWhiteSpace(_config.ImageOutput) AndAlso Not _switchImageOriginal.Checked,
                "<font color=#888888>" & EscapeHtml(text) & "</font>",
                "<font color=#DCDCDC>" & EscapeHtml(text) & "</font>")
        End Sub

        Private Sub OnStartImageProcessing(sender As Object, e As EventArgs)
            If _imageRunning Then Return
            If _config.Backend = "rtxvsr" Then
                ShowStatus("RTX VSR 只处理视频；图片增强请选择其他超分后端。", True)
                Return
            End If
            If _imageFiles.Count = 0 AndAlso _imageFolders.Count = 0 Then
                ShowStatus("请先选择或拖入图片/文件夹", True) : Return
            End If
            If Not File.Exists(_config.ExePath) Then
                ShowStatus("请先指定有效的 videoenhancer.exe", True) : Return
            End If
            If String.IsNullOrWhiteSpace(_config.Model) Then
                ShowStatus("请先在上方选择放大模型", True) : Return
            End If
            Dim outputPath = _txtImageOutput.Text.Trim()
            _config.ImageOutput = outputPath
            _config.ImageOutputOriginal = String.IsNullOrWhiteSpace(outputPath)
            _config.ImageSuffix = If(_cmbImageSuffix.SelectedIndex = 1, "model", "timestamp")
            _config.ImagePng = _cmbImageFormat.SelectedIndex <> 1
            _config.Save()

            Dim psi = CreateImageStartInfo(outputPath)
            _imageProcess = New Process With {.StartInfo = psi, .EnableRaisingEvents = True}
            Dim errors As New StringBuilder()
            AddHandler _imageProcess.OutputDataReceived, Sub(s, ev) If ev.Data IsNot Nothing Then HandleImageProgressLine(ev.Data)
            AddHandler _imageProcess.ErrorDataReceived, Sub(s, ev) If ev.Data IsNot Nothing Then SyncLock errors : errors.AppendLine(ev.Data) : End SyncLock
            _imageRunning = True
            _imageCompleteReceived = False
            _btnImageStart.Enabled = False
            _btnImageErrorDetails.Enabled = False
            _imageErrorDetails = ""
            _imageProgress.Value = 0
            _lblImageProgress.Text = "<font color=#D8D8D8>正在加载模型…</font>"
            Try
                _imageProcess.Start()
                _imageProcess.BeginOutputReadLine()
                _imageProcess.BeginErrorReadLine()
                Task.Run(Sub()
                    _imageProcess.WaitForExit()
                    Dim code = _imageProcess.ExitCode
                    Dim errorText As String
                    SyncLock errors : errorText = errors.ToString() : End SyncLock
                    If IsHandleCreated Then BeginInvoke(New Action(Sub()
                        _imageRunning = False
                        _btnImageStart.Enabled = True
                        If code = 0 OrElse _imageCompleteReceived Then
                            _imageProgress.Value = 1000
                            _lblImageProgress.Text = "<font color=#96D2A0>处理完成</font>"
                        Else
                            SetImageFailure(errorText, code, psi)
                        End If
                    End Sub))
                End Sub)
            Catch ex As Exception
                _imageRunning = False
                _btnImageStart.Enabled = True
                SetImageFailure(ex.ToString(), -1, psi)
            End Try
        End Sub

        Private Function CreateImageStartInfo(outputPath As String) As ProcessStartInfo
            Dim args As New List(Of String)()
            For Each path In _imageFiles : args.Add("--image-input") : args.Add(path) : Next
            For Each path In _imageFolders : args.Add("--image-folder") : args.Add(path) : Next
            If String.IsNullOrWhiteSpace(outputPath) Then
                args.Add("--image-output-original")
            Else
                args.Add("--image-output") : args.Add(outputPath)
            End If
            args.Add("--image-suffix") : args.Add(_config.ImageSuffix)
            args.Add(If(_config.ImagePng, "--image-png", "--image-source-format"))
            args.Add("-backend") : args.Add(_config.Backend)
            args.Add("-modelpath") : args.Add(_config.Model)
            If _config.UpscaleTileSize > 0 AndAlso QueueCommandBuilder.SupportsTileSize(_config.Backend) Then
                args.Add("-tile-size") : args.Add(_config.UpscaleTileSize.ToString(Globalization.CultureInfo.InvariantCulture))
            End If
            If _config.OutputScale > 0 Then
                args.Add("-output-scale") : args.Add(_config.OutputScale.ToString())
            End If
            args.Add("-upscale-precision") : args.Add(If(_config.UpscaleHalfPrecision, "float16", "float32"))

            Dim psi As New ProcessStartInfo With {
                .FileName = _config.ExePath, .WorkingDirectory = Path.GetDirectoryName(_config.ExePath),
                .UseShellExecute = False, .CreateNoWindow = True,
                .RedirectStandardOutput = True, .RedirectStandardError = True,
                .StandardOutputEncoding = Encoding.UTF8, .StandardErrorEncoding = Encoding.UTF8
            }
            ' 逐参数交给系统转义，避免 Z:\ 或目录末尾反斜杠吞掉后续后端和模型参数。
            For Each value In args : psi.ArgumentList.Add(value) : Next
            PortableRuntime.ConfigureProcess(psi)
            Return psi
        End Function

        Private Sub SetImageFailure(errorText As String, exitCode As Integer, startInfo As ProcessStartInfo)
            Dim message = CliErrorMessage(errorText, "处理程序未返回详细原因，退出码 " & exitCode.ToString())
            Dim summary = If(message.Length > 60, message.Substring(0, 60) & "…", message)
            _lblImageProgress.Text = "<font color=#E07878>处理失败：" & EscapeHtml(summary) & "</font>"
            _imageErrorDetails = "时间：" & DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") & Environment.NewLine &
                "退出码：" & exitCode.ToString() & Environment.NewLine &
                "程序：" & startInfo.FileName & Environment.NewLine &
                "参数（每行一项）：" & Environment.NewLine & String.Join(Environment.NewLine, startInfo.ArgumentList) &
                Environment.NewLine & Environment.NewLine & "完整错误输出：" & Environment.NewLine & errorText
            _imageErrorLogPath = ""
            Try
                Dim folder = Path.Combine(PortableRuntime.ApplicationRoot, "logs")
                Directory.CreateDirectory(folder)
                Dim logPath = Path.Combine(folder, "image-last-error.txt")
                File.WriteAllText(logPath, _imageErrorDetails, New UTF8Encoding(False))
                _imageErrorLogPath = logPath
            Catch ex As Exception
                _imageErrorDetails &= Environment.NewLine & "错误详情未能写入文件：" & ex.Message
            End Try
            _btnImageErrorDetails.Enabled = True
        End Sub

        Private Sub OnImageErrorDetails(sender As Object, e As EventArgs)
            If _imageErrorDetails.Length = 0 Then Return
            If _imageErrorLogPath.Length > 0 Then
                Try
                    Process.Start(New ProcessStartInfo(_imageErrorLogPath) With {.UseShellExecute = True})
                    Return
                Catch ex As Exception
                    Trace.WriteLine("[VideoEnhancer] 无法打开图片错误详情：" & ex.Message)
                End Try
            End If
            ShowLakeInfo(Me, _imageErrorDetails, "图片超分错误详情")
        End Sub

        Private Sub HandleImageProgressLine(line As String)
            If line.StartsWith("IMAGE_COMPLETE|", StringComparison.Ordinal) Then
                _imageCompleteReceived = True
                Return
            End If
            If Not line.StartsWith("IMAGE_PROGRESS|", StringComparison.Ordinal) Then Return
            Dim parts = line.Split("|"c)
            If parts.Length < 6 Then Return
            Dim current, total As Integer
            Dim elapsed, eta As Double
            If Not Integer.TryParse(parts(1), current) OrElse Not Integer.TryParse(parts(2), total) OrElse total <= 0 Then Return
            Double.TryParse(parts(3), Globalization.NumberStyles.Float, Globalization.CultureInfo.InvariantCulture, elapsed)
            Double.TryParse(parts(4), Globalization.NumberStyles.Float, Globalization.CultureInfo.InvariantCulture, eta)
            If IsHandleCreated Then BeginInvoke(New Action(Sub()
                _imageProgress.Value = Math.Max(0, Math.Min(1000, CInt(current * 1000.0 / total)))
                _lblImageProgress.Text = "<font color=#D8D8D8>" & current & "/" & total & "　已用 " & FormatDuration(elapsed) & "　ETA " & FormatDuration(eta) & "</font>"
            End Sub))
        End Sub

        Private Shared Function FormatDuration(seconds As Double) As String
            Dim value = TimeSpan.FromSeconds(Math.Max(0, seconds))
            Return value.ToString(If(value.TotalHours >= 1, "hh\:mm\:ss", "mm\:ss"))
        End Function

    End Class

End Namespace
