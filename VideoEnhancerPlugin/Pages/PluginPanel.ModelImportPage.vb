Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Linq
Imports System.Text.Json
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports LakeUI

Namespace videoenhancer

    Public Partial Class PluginPanel

        ' ── 用户模型导入页 ──
        Private ReadOnly _btnTestedModelSources As New ModernButton()
        Private ReadOnly _btnPickImportFile As New ModernButton()
        Private ReadOnly _btnPickImportFolder As New ModernButton()
        Private ReadOnly _btnImportModel As New ModernButton()
        Private ReadOnly _lblImportSource As New HtmlColorLabel()
        Private ReadOnly _lblImportStatus As New HtmlColorLabel()
        Private ReadOnly _importModelList As New UltraDetailListView()
        Private _userModelContextMenu As ModernContextMenu
        Private _contextUserModel As UserModelItem
        Private _importSourcePath As String = ""
        Private _modelImportBusy As Boolean = False
        Private _userModelsLoading As Boolean
        Private _reloadUserModels As Boolean
        Private _importModelListConfigured As Boolean = False
        Private Sub BuildOfficialImporterPage()
            _pageImporter.Dock = DockStyle.Fill
            _pageImporter.BackColor = Color.Transparent
            _pageImporter.Padding = New Padding(LakeParameterFormStandard.PagePadding,
                LakeParameterFormStandard.PageTopInset, LakeParameterFormStandard.PagePadding, 0)
            _pageImporter.AllowDrop = True
            AddHandler _pageImporter.DragEnter, AddressOf OnModelImportDragEnter
            AddHandler _pageImporter.DragDrop, AddressOf OnModelImportDragDrop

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
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 56.0F))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(LakeParameterFormStandard.FieldRowHeight)))
            AddHandler root.DragEnter, AddressOf OnModelImportDragEnter
            AddHandler root.DragDrop, AddressOf OnModelImportDragDrop
            Dim sourcesWidth = ConfigureActionButton(_btnTestedModelSources, "实测模型来源", False, 124)
            _btnTestedModelSources.Anchor = AnchorStyles.None
            _btnTestedModelSources.Margin = Padding.Empty
            AddHandler _btnTestedModelSources.Click, AddressOf OnTestedModelSourcesClick
            Dim heading As New ModernHorizontalPanel(-1.0F, CSng(LakeParameterFormStandard.ColumnGap), CSng(sourcesWidth)) With {
                .Dock = DockStyle.Fill
            }
            heading.AddColumn(CreateOfficialSectionHeading("模型导入", "存放在插件内的 models\User"), 0)
            heading.AddColumn(_btnTestedModelSources, 2)
            root.AddAt(heading, 0, 0)

            Dim fileButtonWidth = ConfigureActionButton(_btnPickImportFile, "选择模型或压缩包", False, 148)
            Dim folderButtonWidth = ConfigureActionButton(_btnPickImportFolder, "选择模型文件夹", False, 148)
            _btnPickImportFile.Dock = DockStyle.None
            _btnPickImportFolder.Dock = DockStyle.None
            _btnPickImportFile.Anchor = AnchorStyles.None
            _btnPickImportFolder.Anchor = AnchorStyles.None
            _btnPickImportFile.Margin = Padding.Empty
            _btnPickImportFolder.Margin = Padding.Empty
            AddHandler _btnPickImportFile.Click, AddressOf OnPickImportFile
            AddHandler _btnPickImportFolder.Click, AddressOf OnPickImportFolder
            Dim sourceRow = CreateModuleRow(
                CSng(fileButtonWidth), CSng(LakeParameterFormStandard.ColumnGap),
                CSng(folderButtonWidth), CSng(LakeParameterFormStandard.ColumnGap), -1.0F)
            sourceRow.AllowDrop = True
            _lblImportSource.Text = "<font color=#888888>可拖入文件、文件夹或压缩包</font>"
            _lblImportSource.AutoSize = False
            _lblImportSource.TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft
            sourceRow.AddColumn(_btnPickImportFile, 0)
            sourceRow.AddColumn(_btnPickImportFolder, 2)
            sourceRow.AddColumn(CreateWorkbenchValueBox(_lblImportSource), 4)
            root.AddAt(sourceRow, 0, 1)

            Dim formats As New HtmlColorLabel With {
                .Dock = DockStyle.Fill,
                .Margin = New Padding(0, 8, 0, 4),
                .Padding = New Padding(10, 0, 10, 0),
                .BackColor1 = UiSurface,
                .BorderSize = 0,
                .BorderRadius = UiCornerRadius,
                .AutoSize = False,
                .LineSpacing = 5,
                .TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft,
                .Text = "<font color=#DCDCDC><b>支持格式</b></font>　" &
                        "<font color=#A8A8A8>PTH / PT / PKL / CKPT / safetensors / ONNX / NCNN / 压缩包</font><br/>" &
                        "<font color=#888888>补帧支持 RIFE、GMFSS 和 GIMM。双击模型可修正能力，按 Delete 或右键可删除。</font>"
            }
            root.AddAt(formats, 0, 2)

            ConfigureImportModelList()
            root.AddAt(_importModelList, 0, 3)

            Dim importButtonWidth = ConfigureActionButton(_btnImportModel, "预检并导入模型", False, 148)
            ConfigureOfficialImportButton(_btnImportModel, UiSuccess)
            _btnImportModel.Dock = DockStyle.None
            _btnImportModel.Anchor = AnchorStyles.None
            _btnImportModel.Margin = Padding.Empty
            AddHandler _btnImportModel.Click, AddressOf OnImportModelClick
            _lblImportStatus.Text = "<font color=#888888>等待选择模型…</font>"
            _lblImportStatus.AutoSize = False
            _lblImportStatus.Dock = DockStyle.Fill
            _lblImportStatus.Margin = Padding.Empty
            _lblImportStatus.Padding = New Padding(0, 0, 10, 0)
            _lblImportStatus.TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft
            Dim actionRow = CreateModuleRow(
                -1.0F, CSng(LakeParameterFormStandard.ColumnGap), CSng(importButtonWidth))
            actionRow.AddColumn(_lblImportStatus, 0)
            actionRow.AddColumn(_btnImportModel, 2)
            root.AddAt(actionRow, 0, 4)
            _pageImporter.Controls.Add(root)
        End Sub

        Private Shared Function BuildTestedModelMenu(openPage As Action(Of String)) As ModernContextMenu
            ' 只列出能直接导入的发布文件。用户选择后打开作者页面，不在加载面板时联网。
            Dim sources As (Group As String, Title As String, Url As String)() = {
                ("2× 动画超分 · ONNX", "StarSample V2 Lite · 快速清理",
                 "https://github.com/Derpiesaurus/models/releases/tag/v2.0_Lite"),
                ("2× 动画超分 · ONNX", "StarSample V2 · 线稿与色块",
                 "https://github.com/Derpiesaurus/models/releases/tag/v2.0"),
                ("2× 动画超分 · ONNX", "StarSample V2 HQ · 精细发丝",
                 "https://github.com/Derpiesaurus/models/releases/tag/v2.0_HQ"),
                ("2× 动画超分 · ONNX", "Adore · 暗部降噪",
                 "https://github.com/renarchi/Re-SISR/releases/tag/Adore"),
                ("2× 动画超分 · ONNX", "Fallin Soft / Strong · 渐变与轮廓",
                 "https://github.com/renarchi/Re-SISR/releases/tag/Fallin"),
                ("1× 画面修复", "StarSample V2 NS · 修正色渗 · ONNX",
                 "https://github.com/Derpiesaurus/models/releases/tag/v2.0_NS"),
                ("1× 画面修复", "StarSample V2 Lite NS · 暗场降噪 · ONNX",
                 "https://github.com/Derpiesaurus/models/releases/tag/v2.0_Lite_NS"),
                ("1× 画面修复", "Archivist · 清理老片横纹和彩噪 · PTH",
                 "https://github.com/Loganavter/Archivist-Project-Denoiser/releases/tag/v1.0"),
                ("2× / 4× 超分 · CUDA", "AnimeSharpV4 / Fast · 2× 眼线和发梢",
                 "https://github.com/Kim2091/Kim2091-Models/releases/tag/2x-AnimeSharpV4"),
                ("2× / 4× 超分 · CUDA", "90s Sonic Small · 2× 手绘线条",
                 "https://openmodeldb.info/models/2x-90s-Sonic"),
                ("2× / 4× 超分 · CUDA", "90s Sonic Large · 2× 背景笔触",
                 "https://openmodeldb.info/models/2x-90s-Sonic-LG"),
                ("2× / 4× 超分 · CUDA", "UltraSharp V2 · 4× 插画纹理",
                 "https://huggingface.co/Kim2091/UltraSharpV2"),
                ("连续画面 · FlashVSR", "FlashVSR 1.1 · 选择整套模型文件夹",
                 "https://huggingface.co/JunhaoZhuang/FlashVSR-v1.1/tree/2aa7e1f3ab50e743537d1eca243fb0bff442b336")
            }
            Dim menu As New ModernContextMenu()
            ConfigureModelMenu(menu, reserveIconColumn:=False)
            For Each category In sources.GroupBy(Function(source) source.Group)
                Dim choices = menu
                If category.Count() > 1 Then
                    choices = New ModernContextMenu()
                    ConfigureModelMenu(choices, reserveIconColumn:=False)
                    menu.Items.Add(New ModernContextMenu.ModernMenuItem(category.Key) With {
                        .SubMenu = choices, .CloseOnClick = False
                    })
                End If
                For Each source In category
                    Dim item As New ModernContextMenu.ModernMenuItem(source.Title) With {.CloseOnClick = True}
                    AddHandler item.Click, Sub(sender, e) openPage(source.Url)
                    choices.Items.Add(item)
                Next
            Next
            Return menu
        End Function

        Private Sub OnTestedModelSourcesClick(sender As Object, e As EventArgs)
            CloseUserModelContextMenu()
            Dim menu = BuildTestedModelMenu(
                Sub(url)
                    If Not TryOpenWebLink(url) Then
                        ShowStatus("无法打开模型页面，请检查默认浏览器。", True)
                    End If
                End Sub)
            _userModelContextMenu = menu
            AddHandler menu.MenuClosed,
                Sub(s, args)
                    If _userModelContextMenu Is menu Then _userModelContextMenu = Nothing
                End Sub
            ShowGroupedMenu(menu, _btnTestedModelSources)
        End Sub

        Private Shared Sub ConfigureOfficialImportButton(button As ModernButton, Optional textColor As Color = Nothing)
            ' 严格对齐 3FUI 官方 Designer 的 ModernButton 用法，不叠加渐变或子控件。
            button.AnimationDuration = 0
            button.BackColor = Color.Transparent
            button.BackColor1 = Color.FromArgb(40, 220, 220, 220)
            button.BackColor2 = Color.Transparent
            button.HoverBackColor1 = Color.FromArgb(60, 220, 220, 220)
            button.HoverBackColor2 = Color.Transparent
            button.PressedBackColor1 = Color.FromArgb(80, 220, 220, 220)
            button.PressedBackColor2 = Color.Transparent
            button.BorderRadius = UiCornerRadius
            button.BorderSize = 0
            button.Margin = New Padding(2)
            button.Padding = Padding.Empty
            button.Icon = Nothing
            button.SubText = ""
            button.TextAlign = ModernButton.TextAlignEnum.Center
            button.ForeColor = If(textColor = Nothing, UiText, textColor)
        End Sub

        Private Sub ConfigureImportModelList()
            If _importModelListConfigured Then Return
            _importModelListConfigured = True
            _importModelList.Dock = DockStyle.Fill
            _importModelList.Margin = New Padding(0, 10, 0, 6)
            _importModelList.AutoScroll = False
            _importModelList.Font = New Font("Microsoft YaHei UI", 9.0F)
            ConfigureTransparentListAppearance(_importModelList)
            _importModelList.HeaderVisible = True
            _importModelList.HeaderHeight = 30
            _importModelList.AllowColumnResize = True
            _importModelList.MultiSelect = False
            _importModelList.AllowDragReorder = False
            _importModelList.ItemPadding = New Padding(10, 5, 8, 5)
            _importModelList.ItemSpacing = 2
            _importModelList.ContentPadding = New Padding(0, 4, 0, 4)
            _importModelList.Columns.AddRange(New UltraDetailListView.ListColumn() {
                New UltraDetailListView.ListColumn("用户模型（双击修正 / Delete 删除）", 300),
                New UltraDetailListView.ListColumn("架构", 150),
                New UltraDetailListView.ListColumn("用途", 110),
                New UltraDetailListView.ListColumn("原生倍率", 80),
                New UltraDetailListView.ListColumn("后端", 210),
                New UltraDetailListView.ListColumn("格式", 100)
            })
            AddHandler _importModelList.ItemDoubleClick, AddressOf OnImportModelDoubleClick
            AddHandler _importModelList.KeyDown, AddressOf OnImportModelListKeyDown
            AddHandler _importModelList.PreviewKeyDown, AddressOf OnImportModelListPreviewKeyDown
            AddHandler _importModelList.MouseDown, AddressOf OnImportModelListMouseDown
            ConfigureDpiListColumns(_importModelList, 210)
        End Sub

        Private Async Sub LoadUserModels()
            If _userModelsLoading Then
                ' 导入完成时，旧清单可能还在读取。等当前请求收尾后重新读取一次。
                _reloadUserModels = True
                Return
            End If
            Dim exePath = PluginConfig.ResolveInstalledExePath()
            _importModelList.Items.Clear()
            If String.IsNullOrWhiteSpace(exePath) OrElse Not File.Exists(exePath) Then
                AddImportModelMessage("找不到 videoenhancer.exe，请先在超分工作台指定处理程序")
                Return
            End If
            _userModelsLoading = True
            AddImportModelMessage("正在读取用户模型能力清单…")
            Try
                Dim models = Await ModelCatalogClient.RunUserModelListAsync(exePath, _panelProcessLifetime)
                If IsDisposed OrElse Disposing OrElse _reloadUserModels Then Return
                _importModelList.Items.Clear()
                If models.Count = 0 Then
                    AddImportModelMessage("尚未导入用户模型；可从上方选择文件、文件夹或压缩包")
                    Return
                End If
                For Each model In models
                    Dim item = New UltraDetailListView.ListItem(New UltraDetailListView.ListSubItem() {
                        New UltraDetailListView.ListSubItem(model.DisplayName),
                        New UltraDetailListView.ListSubItem(model.Architecture),
                        New UltraDetailListView.ListSubItem(DisplayUserModelPurpose(model)),
                        New UltraDetailListView.ListSubItem(If(model.Scale > 0, model.Scale.ToString() & "x", "-")),
                        New UltraDetailListView.ListSubItem(String.Join(" / ", model.Backends)),
                        New UltraDetailListView.ListSubItem(model.Format.ToUpperInvariant())
                    }) With {.Tag = model}
                    item.SubItems(0).ForeColor = UiText
                    item.SubItems(4).ForeColor = UiAccent
                    _importModelList.Items.Add(item)
                Next
            Catch ex As Exception
                If IsDisposed OrElse Disposing Then Return
                _importModelList.Items.Clear()
                AddImportModelMessage("能力清单读取失败：" & ex.Message)
            Finally
                _userModelsLoading = False
                If _reloadUserModels AndAlso Not IsDisposed AndAlso Not Disposing Then
                    _reloadUserModels = False
                    LoadUserModels()
                End If
            End Try
        End Sub

        Private Sub AddImportModelMessage(message As String)
            _importModelList.Items.Add(New UltraDetailListView.ListItem(New UltraDetailListView.ListSubItem() {
                New UltraDetailListView.ListSubItem(message, Nothing, UiTextMuted),
                New UltraDetailListView.ListSubItem(""), New UltraDetailListView.ListSubItem(""),
                New UltraDetailListView.ListSubItem(""), New UltraDetailListView.ListSubItem(""),
                New UltraDetailListView.ListSubItem("")
            }))
        End Sub

        Private Shared Function DisplayUserModelPurpose(model As UserModelItem) As String
            Select Case model.Task.ToLowerInvariant()
                Case "interpolation" : Return "补帧"
                Case "restoration" : Return "修复"
                Case Else : Return If(model.Purpose.Equals("Restoration", StringComparison.OrdinalIgnoreCase), "修复", "超分")
            End Select
        End Function

        Private Sub OnImportModelDoubleClick(sender As Object, e As UltraDetailListView.ListItemEventArgs)
            If _modelImportBusy OrElse e.Item Is Nothing Then Return
            Dim model = TryCast(e.Item.Tag, UserModelItem)
            If model Is Nothing Then Return
            ShowUserModelCapabilityEditor(model)
        End Sub

        Private Sub OnImportModelListPreviewKeyDown(sender As Object, e As PreviewKeyDownEventArgs)
            If e.KeyCode = Keys.Delete Then e.IsInputKey = True
        End Sub

        Private Sub OnImportModelListKeyDown(sender As Object, e As KeyEventArgs)
            If e.KeyCode <> Keys.Delete OrElse e.Modifiers <> Keys.None Then Return
            e.Handled = True
            e.SuppressKeyPress = True
            Dim item = _importModelList.SelectedItem
            Dim model = TryCast(If(item Is Nothing, Nothing, item.Tag), UserModelItem)
            If model Is Nothing Then Return
            DeleteUserModelWithConfirmation(model)
        End Sub

        Private Sub OnImportModelListMouseDown(sender As Object, e As MouseEventArgs)
            If e.Button <> MouseButtons.Right OrElse _modelImportBusy Then Return
            Dim item = _importModelList.GetItemAt(e.X, e.Y)
            Dim model = TryCast(If(item Is Nothing, Nothing, item.Tag), UserModelItem)
            If model Is Nothing Then
                CloseUserModelContextMenu()
                Return
            End If
            Dim index = _importModelList.Items.IndexOf(item)
            If index >= 0 Then _importModelList.SelectedIndex = index
            ShowUserModelContextMenu(model, e.Location)
        End Sub

        Private Sub CloseUserModelContextMenu()
            Dim menu = _userModelContextMenu
            _userModelContextMenu = Nothing
            _contextUserModel = Nothing
            If menu IsNot Nothing Then
                Try
                    menu.Close()
                Catch
                End Try
            End If
        End Sub

        Private Sub ShowUserModelContextMenu(model As UserModelItem, location As Point)
            If model Is Nothing Then Return
            CloseUserModelContextMenu()
            Dim menu As New ModernContextMenu()
            ConfigureModelMenu(menu, reserveIconColumn:=False)
            Dim deleteItem As New ModernContextMenu.ModernMenuItem("删除用户模型") With {
                .CloseOnClick = True,
                .ForeColor = UiDanger
            }
            AddHandler deleteItem.Click,
                Sub(sender As Object, e As EventArgs)
                    Dim target = _contextUserModel
                    CloseUserModelContextMenu()
                    DeleteUserModelWithConfirmation(target)
                End Sub
            If model.Task <> "interpolation" Then
                Dim inspectItem As New ModernContextMenu.ModernMenuItem("重新检测原生能力…") With {.CloseOnClick = True}
                AddHandler inspectItem.Click,
                    Sub(sender, e)
                        Dim target = _contextUserModel
                        CloseUserModelContextMenu()
                        ReinspectUserModel(target)
                    End Sub
                menu.Items.Add(inspectItem)
            End If
            menu.Items.Add(deleteItem)
            _contextUserModel = model
            _userModelContextMenu = menu
            menu.Show(_importModelList, location)
        End Sub

        Private Async Sub ReinspectUserModel(model As UserModelItem)
            If model Is Nothing OrElse _modelImportBusy Then Return
            _modelImportBusy = True
            _lblImportStatus.Text = "<font color=#479CFF>正在重新检测权重原生能力…</font>"
            Try
                Dim detected = Await ReadUserModelInspectionAsync(model)
                If IsDisposed OrElse Disposing Then Return
                Dim differences = "架构：" & model.Architecture & " → " & detected.Architecture & Environment.NewLine &
                    "原生倍率：" & model.Scale.ToString() & "x → " & detected.Scale.ToString() & "x" & Environment.NewLine &
                    "输入尺寸倍数：" & model.InputMultiple.ToString() & " → " & detected.InputMultiple.ToString() & Environment.NewLine &
                    "用途：" & model.Purpose & " → " & detected.Purpose & Environment.NewLine &
                    "后端：" & String.Join(" / ", model.Backends) & " → " & String.Join(" / ", detected.Backends)
                _lblImportStatus.Text = "<font color=#3FCD87>重新检测完成；现有清单尚未修改</font>"
                If ShowLakeConfirm(Me, differences & Environment.NewLine & Environment.NewLine &
                    "是否将检测值载入修正窗口？点击保存后才写入清单。", "重新检测结果", defaultYes:=False) Then
                    ShowUserModelCapabilityEditor(detected)
                End If
            Catch ex As Exception
                If IsDisposed OrElse Disposing Then Return
                _lblImportStatus.Text = "<font color=#EB5D5D>重新检测失败：" & EscapeHtml(ex.Message) & "</font>"
            Finally
                _modelImportBusy = False
            End Try
        End Sub

        Private Async Function ReadUserModelInspectionAsync(model As UserModelItem) As Task(Of UserModelItem)
            Dim path = IO.Path.Combine(PluginConfig.ApplicationRoot, "models", model.RelativePath)
            Dim output = Await ModelCatalogClient.CheckedOutputAsync(PluginConfig.ResolveInstalledExePath(),
                {"--inspect-upscale-model", path}, _panelProcessLifetime, timeoutMs:=180000)
            Dim line = output.Split(New Char() {Convert.ToChar(10)}, StringSplitOptions.RemoveEmptyEntries).
                Last(Function(value) value.Trim().StartsWith("{"c))
            Dim options As New JsonSerializerOptions With {.PropertyNameCaseInsensitive = True}
            Dim detected = JsonSerializer.Deserialize(Of UserModelItem)(line, options)
            detected.Id = model.Id
            detected.DisplayName = model.DisplayName
            detected.RelativePath = model.RelativePath
            detected.Task = model.Task
            detected.Sha256 = model.Sha256
            detected.Size = model.Size
            detected.ImportedAtUtc = model.ImportedAtUtc
            Return detected
        End Function

        Private Async Sub DeleteUserModelWithConfirmation(model As UserModelItem)
            If model Is Nothing OrElse _modelImportBusy Then Return
            Dim question = "确定删除用户模型“" & model.DisplayName & "”？" & Environment.NewLine &
                "将删除 models\\User 中的安装文件/目录和能力清单记录。" & Environment.NewLine &
                "删除后无法通过本页恢复。" & Environment.NewLine & Environment.NewLine &
                "路径：" & model.RelativePath
            If Not ShowLakeConfirm(Me, question, "删除用户模型", defaultYes:=False) Then Return

            Dim exePath = PluginConfig.ResolveInstalledExePath()
            If String.IsNullOrWhiteSpace(exePath) OrElse Not File.Exists(exePath) Then
                _lblImportStatus.Text = "<font color=#EB5D5D>删除失败：找不到 videoenhancer.exe</font>"
                Return
            End If
            _modelImportBusy = True
            _lblImportStatus.Text = "<font color=#479CFF>正在删除用户模型…</font>"
            Try
                Await ModelCatalogClient.CheckedOutputAsync(exePath, {"--delete-user-model", model.Id})
                If IsDisposed OrElse Disposing Then Return
                RefreshModels()
                LoadUserModels()
                _lblImportStatus.Text = "<font color=#3FCD87>已删除用户模型，并刷新工作台模型列表</font>"
                ShowStatus("已删除用户模型：" & model.DisplayName, False)
            Catch ex As Exception
                If IsDisposed OrElse Disposing Then Return
                _lblImportStatus.Text = "<font color=#EB5D5D>删除失败：" & EscapeHtml(ex.Message) & "</font>"
                ShowStatus("用户模型删除失败：" & ex.Message, True)
            Finally
                _modelImportBusy = False
            End Try
        End Sub

        Private Sub ShowUserModelCapabilityEditor(model As UserModelItem)
            Using dialog As New Form With {
                .AutoScaleMode = AutoScaleMode.None,
                .Text = "修正模型能力 - " & model.DisplayName,
                .StartPosition = FormStartPosition.CenterParent,
                .FormBorderStyle = FormBorderStyle.None,
                .MaximizeBox = False,
                .MinimizeBox = False,
                .ShowInTaskbar = False,
                .BackColor = Color.FromArgb(24, 24, 24),
                .ForeColor = UiText,
                .ClientSize = New Size(820, 660),
                .Font = New Font("Microsoft YaHei UI", 9.0F)
            }
                dialog.SuspendLayout()
                Dim chrome As New ThisIsYourWindow With {
                    .BorderColor = Color.FromArgb(72, 72, 72),
                    .BorderSize = 1,
                    .CaptionBackColor = Color.FromArgb(30, 30, 30),
                    .CaptionOverlayColor = Color.Transparent,
                    .TitleForeColor = UiText,
                    .CaptionHeight = 34,
                    .ShowFullScreenButton = False
                }
                Dim grid As New ModernGridPanel With {
                    .Dock = DockStyle.Fill,
                    .ColumnCount = 2,
                    .RowCount = 11,
                    .Padding = New Padding(20, 16, 20, 16),
                    .BackColor = Color.Transparent,
                    .BackColor1 = Color.Transparent,
                    .BackgroundSource = ModernPanel1,
                    .BorderSize = 0
                }
                grid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 180.0F))
                grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
                ' 固定保留长字段、说明和按钮高度，避免剩余空间不足时裁切。
                Dim rowHeights = New Single() {96, 96, 42, 42, 42, 42, 42, 42, 96, 56, 60}
                For Each rowHeight As Single In rowHeights
                    grid.RowStyles.Add(New RowStyle(SizeType.Absolute, rowHeight))
                Next

                Dim addCaption As Action(Of String, Integer) =
                    Sub(text, row)
                        Dim label = CreateTextLabel(text, 9.0F, FontStyle.Regular, UiTextSecondary)
                        label.Dock = DockStyle.None
                        label.Margin = Padding.Empty
                        label.TextAlign = ContentAlignment.MiddleLeft
                        grid.AddAt(label, 0, row)
                    End Sub
                Dim readonlyValue As Func(Of String, LakeTextLabel) =
                    Function(text) CreateTextLabel(text, 9.0F, FontStyle.Regular, UiTextMuted)

                ' 长路径和连续校验值使用字符换行的只读文本框，完整原文可选择复制。
                Dim readonlyDetails As Func(Of String, ModernTextBox) =
                    Function(text)
                        Dim box As New ModernTextBox With {.Text = text}
                        ConfigureOfficialTextBox(box, "")
                        box.Font = New Font("Microsoft YaHei UI", 9.0F)
                        box.Margin = New Padding(0, 4, 0, 4)
                        box.Padding = New Padding(8, 4, 8, 4)
                        box.ReadOnly = True
                        box.MultiLine = True
                        box.WordWrap = True
                        Return box
                    End Function

                Dim architectureBox As New ModernTextBox With {.Text = model.Architecture}
                Dim purposeBox As New ModernTextBox With {.Text = model.Purpose}
                ConfigureOfficialTextBox(architectureBox, "模型架构")
                ConfigureOfficialTextBox(purposeBox, "模型用途")

                Dim scaleBox As New ModernNumericUpDown With {
                    .Minimum = 1D,
                    .Maximum = 16D,
                    .Value = Math.Max(1, Math.Min(16, model.Scale)),
                    .Increment = 1D,
                    .DecimalPlaces = 0,
                    .Editable = True,
                    .Dock = DockStyle.Left,
                    .Width = 150,
                    .Height = 34,
                    .BackColor1 = UiSurfaceRaised,
                    .ForeColor = UiText,
                    .BorderColor = Color.Transparent,
                    .BorderSize = 0,
                    .BorderRadius = 8
                }
                Dim multipleBox As New ModernNumericUpDown With {
                    .Minimum = 1D,
                    .Maximum = 1024D,
                    .Value = Math.Max(1, Math.Min(1024, model.InputMultiple)),
                    .Increment = 1D,
                    .DecimalPlaces = 0,
                    .Editable = True,
                    .Dock = DockStyle.Left,
                    .Width = 150,
                    .Height = 34,
                    .BackColor1 = UiSurfaceRaised,
                    .ForeColor = UiText,
                    .BorderColor = Color.Transparent,
                    .BorderSize = 0,
                    .BorderRadius = 8
                }
                If model.Task.Equals("interpolation", StringComparison.OrdinalIgnoreCase) OrElse
                    model.Task.Equals("restoration", StringComparison.OrdinalIgnoreCase) Then scaleBox.Enabled = False

                Dim backendPanel As New ModernPanel With {
                    .Dock = DockStyle.Fill,
                    .BackColor = Color.Transparent,
                    .BackColor1 = Color.Transparent,
                    .BackgroundSource = ModernPanel1,
                    .BorderSize = 0,
                    .LayoutMode = ModernPanel.LayoutModeEnum.Flow,
                    .FlowDirection = ModernPanel.FlowDirectionEnum.LeftToRight,
                    .WrapContents = True,
                    .ScrollBarMode = ModernPanel.ScrollMode.None,
                    .Padding = New Padding(0, 2, 0, 2)
                }
                Dim backendChecks As New List(Of ModernCheckBox)()
                Dim backendNames = New String() {"ncnn", "cuda", "tensorrt", "onnx", "flashvsr", "basicvsrpp"}
                For Each backendName In backendNames
                    Dim check = New ModernCheckBox With {
                        .Text = backendName,
                        .Checked = model.Backends.Contains(backendName, StringComparer.OrdinalIgnoreCase),
                        .AutoSize = False,
                        .Width = 150,
                        .Height = 32,
                        .Margin = New Padding(0, 2, 8, 2),
                        .ForeColor = UiText,
                        .BackColor = Color.Transparent,
                        .BackgroundSource = ModernPanel1,
                        .ClickAnywhere = True
                    }
                    backendChecks.Add(check)
                    backendPanel.Controls.Add(check)
                Next

                addCaption("模型文件", 0) : grid.AddAt(readonlyDetails(model.RelativePath), 1, 0)
                addCaption("格式 / SHA-256", 1) : grid.AddAt(readonlyDetails(model.Format.ToUpperInvariant() & "  ·  " & model.Sha256), 1, 1)
                addCaption("任务类别（只读）", 2) : grid.AddAt(readonlyValue(DisplayUserModelPurpose(model) & "  [" & model.Task & "]"), 1, 2)
                addCaption("架构", 3) : grid.AddAt(architectureBox, 1, 3)
                addCaption("用途", 4) : grid.AddAt(purposeBox, 1, 4)
                addCaption("原生倍率", 5) : grid.AddAt(scaleBox, 1, 5)
                addCaption("输入尺寸倍数", 6) : grid.AddAt(multipleBox, 1, 6)
                Dim sizeRequirement = If(model.MinimumSize > 0, "最小 " & model.MinimumSize.ToString() & " px", "无额外最小值") &
                    If(model.Square, "；要求正方形", "") & If(String.IsNullOrWhiteSpace(model.Tiling), "", "；切片 " & model.Tiling)
                addCaption("其他尺寸要求（只读）", 7) : grid.AddAt(readonlyValue(sizeRequirement), 1, 7)
                addCaption("可用后端", 8) : grid.AddAt(backendPanel, 1, 8)

                Dim hint = readonlyValue("此处修正模型原生能力；目标输出倍率请在工作台设置。可用重新检测核对权重。")
                hint.ForeColor = UiTextMuted
                grid.AddAt(hint, 0, 9)
                grid.SetColumnSpan(hint, 2)
                Dim buttons As New ModernPanel With {
                    .Dock = DockStyle.Fill,
                    .BackColor = Color.Transparent,
                    .BackColor1 = Color.Transparent,
                    .BackgroundSource = ModernPanel1,
                    .BorderSize = 0,
                    .LayoutMode = ModernPanel.LayoutModeEnum.Flow,
                    .FlowDirection = ModernPanel.FlowDirectionEnum.LeftToRight,
                    .WrapContents = False
                }
                Dim saveButton As New ModernButton With {.Text = "保存修正", .Size = New Size(130, 40), .Margin = New Padding(8, 4, 0, 4)}
                Dim cancelButton As New ModernButton With {.Text = "取消", .Size = New Size(100, 40), .Margin = New Padding(8, 4, 0, 4)}
                ConfigurePrimaryButton(saveButton)
                ConfigureSecondaryButton(cancelButton)
                AddHandler cancelButton.Click, Sub(sender, args) dialog.Close()
                Dim saving As Boolean
                AddHandler dialog.FormClosing,
                    Sub(sender, args)
                        If saving AndAlso args.CloseReason = CloseReason.UserClosing Then args.Cancel = True
                    End Sub
                AddHandler saveButton.Click,
                    Async Sub(sender, args)
                        If saving Then Return
                        Dim selectedBackends = backendChecks.Where(Function(check) check.Checked).
                            Select(Function(check) check.Text).ToArray()
                        Dim arguments = {"--update-user-model", model.Id, "--user-architecture", architectureBox.Text,
                            "--user-purpose", purposeBox.Text, "--user-scale", CInt(Math.Round(scaleBox.Value)).ToString(),
                            "--user-input-multiple", CInt(Math.Round(multipleBox.Value)).ToString(),
                            "--user-backends", String.Join(",", selectedBackends)}
                        saving = True
                        grid.Enabled = False
                        saveButton.Text = "保存中…"
                        Try
                            Await ModelCatalogClient.CheckedOutputAsync(PluginConfig.ResolveInstalledExePath(), arguments)
                        Catch ex As Exception
                            If Not dialog.IsDisposed AndAlso Not IsDisposed Then ShowLakeInfo(dialog, ex.Message, "能力修正失败")
                            Return
                        Finally
                            saving = False
                            If Not dialog.IsDisposed Then
                                grid.Enabled = True
                                saveButton.Text = "保存修正"
                            End If
                        End Try
                        If dialog.IsDisposed Then Return
                        dialog.DialogResult = DialogResult.OK
                        dialog.Close()
                    End Sub
                buttons.Controls.Add(saveButton)
                buttons.Controls.Add(cancelButton)
                grid.AddAt(buttons, 0, 10)
                grid.SetColumnSpan(buttons, 2)
                ' 小屏可滚动查看全部内容；窗口高度包含自绘标题栏占用。
                Dim content As New ModernPanel With {
                    .Dock = DockStyle.Fill,
                    .BackColor = Color.Transparent,
                    .BackColor1 = Color.Transparent,
                    .BackgroundSource = ModernPanel1,
                    .BorderSize = 0,
                    .ScrollBarMode = ModernPanel.ScrollMode.Vertical
                }
                grid.Dock = DockStyle.Top
                grid.Height = CInt(rowHeights.Sum()) + grid.Padding.Vertical
                content.Controls.Add(grid)
                dialog.Controls.Add(content)
                dialog.AutoScaleMode = AutoScaleMode.Dpi
                dialog.AutoScaleDimensions = New SizeF(96.0F, 96.0F)
                dialog.ResumeLayout(True)
                chrome.Attach(dialog)
                Dim fitDialog As Action =
                    Sub()
                        If dialog.IsDisposed OrElse dialog.Disposing Then Return
                        Dim workingArea = Screen.FromControl(dialog).WorkingArea
                        Dim chromeHeight = CInt(Math.Round((chrome.CaptionHeight + chrome.BorderSize * 2) * CDbl(LakeUI.D3D_D2DInterop.GetCurrentDpiScale(dialog))))
                        dialog.ClientSize = New Size(Math.Min(grid.ScaleX(820), workingArea.Width - grid.ScaleX(16)),
                            Math.Min(DirectCast(grid, Control).Height + Math.Max(chromeHeight, dialog.Padding.Vertical), workingArea.Height - grid.ScaleY(16)))
                    End Sub
                fitDialog()
                AddHandler dialog.DpiChanged, Sub(sender, args) dialog.BeginInvoke(fitDialog)
                Try
                    If dialog.ShowDialog(Me) = DialogResult.OK Then
                        LoadUserModels()
                        RefreshModels()
                        _lblImportStatus.Text = "<font color=#3FCD87>已保存能力修正，并刷新工作台模型列表</font>"
                    End If
                Finally
                    chrome.Detach(dialog)
                End Try
            End Using
        End Sub
        Private Sub OnPickImportFile(sender As Object, e As EventArgs)
            If _modelImportBusy Then Return
            Using dialog As New OpenFileDialog With {
                .AddToRecent = False, .RestoreDirectory = True,
                .Title = "选择要预检并导入的模型",
                .Filter = "支持的模型|*.pth;*.pt;*.pkl;*.ckpt;*.safetensors;*.onnx;*.param;*.bin;*.zip;*.7z;*.rar;*.tar;*.gz;*.xz;*.zst|所有文件|*.*",
                .CheckFileExists = True,
                .Multiselect = False
            }
                If dialog.ShowDialog(Me) = DialogResult.OK Then SetImportSource(dialog.FileName)
            End Using
        End Sub

        Private Sub OnPickImportFolder(sender As Object, e As EventArgs)
            If _modelImportBusy Then Return
            Using dialog As New FolderBrowserDialog With {.AddToRecent = False, .Description = "选择模型文件夹或 NCNN param/bin 目录"}
                If dialog.ShowDialog(Me) = DialogResult.OK Then SetImportSource(dialog.SelectedPath)
            End Using
        End Sub

        Private Sub OnModelImportDragEnter(sender As Object, e As DragEventArgs)
            If e.Data IsNot Nothing AndAlso e.Data.GetDataPresent(DataFormats.FileDrop) Then
                e.Effect = DragDropEffects.Copy
            Else
                e.Effect = DragDropEffects.None
            End If
        End Sub

        Private Sub OnModelImportDragDrop(sender As Object, e As DragEventArgs)
            If _modelImportBusy Then Return
            Dim paths = TryCast(If(e.Data Is Nothing, Nothing, e.Data.GetData(DataFormats.FileDrop)), String())
            If paths IsNot Nothing AndAlso paths.Length > 0 Then SetImportSource(paths(0))
        End Sub

        Private Sub SetImportSource(path As String)
            _importSourcePath = If(path, "").Trim()
            _lblImportSource.Text = "<font color=#D0D0D0>" & EscapeHtml(_importSourcePath) & "</font>"
            _lblImportStatus.Text = "<font color=#888888>准备进行元数据与兼容性预检</font>"
        End Sub

        Private Async Sub OnImportModelClick(sender As Object, e As EventArgs)
            If _modelImportBusy Then Return
            If String.IsNullOrWhiteSpace(_importSourcePath) Then
                _lblImportStatus.Text = "<font color=#E0A45C>请先选择要导入的模型、文件夹或压缩包</font>"
                Return
            End If
            If Not File.Exists(_config.ExePath) Then
                ShowStatus("请先指定 videoenhancer.exe", True)
                Return
            End If
            _modelImportBusy = True
            _btnImportModel.Text = "正在预检并导入…"
            _lblImportStatus.Text = "<font color=#479CFF>正在识别模型架构、倍率和后端…</font>"
            Try
                Dim response = Await ModelCatalogClient.RunAsync(_config.ExePath, {"--import-model", _importSourcePath})
                If IsDisposed OrElse Disposing Then Return
                ' 批量预检有部分失败时 CLI 以 2 退出，数组里同时包含已安装项和失败原因。
                If response.Code <> 0 AndAlso response.Code <> 2 Then
                    Throw New InvalidOperationException(LastNonEmptyLine(If(String.IsNullOrWhiteSpace(response.Errors), response.Output, response.Errors)))
                End If
                Dim results = ModelCatalogClient.ParseItems(Of ModelImportResponse)(response.Output)
                If results.Count = 0 Then Throw New InvalidOperationException("没有找到可导入的模型")
                Dim succeeded = results.Where(Function(item) item.Success).ToList()
                Dim failed = results.Count - succeeded.Count
                If succeeded.Count > 0 Then
                    RefreshModels()
                    LoadUserModels()
                End If
                If failed = 0 Then
                    Dim first = succeeded(0)
                    _lblImportStatus.Text = "<font color=#3FCD87>已导入 " & succeeded.Count.ToString() & " 个模型：" &
                        EscapeHtml(first.Architecture) & "，可用后端 " & EscapeHtml(String.Join(" / ", first.Backends)) & "</font>"
                    ShowStatus("模型已安装到 models\User，并刷新工作台模型列表", False)
                Else
                    Dim failure = results.First(Function(item) Not item.Success)
                    Dim name = IO.Path.GetFileName(failure.Source)
                    Dim summary = $"已导入 {succeeded.Count} 个，{failed} 个失败"
                    Dim message = summary & "：" & If(String.IsNullOrEmpty(name), "", name & " · ") & failure.Error
                    _lblImportStatus.Text = "<font color=#EB5D5D>" & EscapeHtml(message) & "</font>"
                    ShowStatus(message, True)
                End If
            Catch ex As Exception
                If IsDisposed OrElse Disposing Then Return
                _lblImportStatus.Text = "<font color=#EB5D5D>导入失败：" & EscapeHtml(ex.Message) & "</font>"
                ShowStatus("模型导入失败：" & ex.Message, True)
            Finally
                _modelImportBusy = False
                If Not IsDisposed AndAlso Not Disposing Then _btnImportModel.Text = "预检并导入模型"
            End Try
        End Sub
    End Class

End Namespace
