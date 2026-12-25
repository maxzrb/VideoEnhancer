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

        ' ── 资源管理器右键超分页 ──
        Private ReadOnly _lblShellWorkbench As New HtmlColorLabel()
        Private ReadOnly _btnShellAdd As New ModernButton()
        Private ReadOnly _btnShellClear As New ModernButton()
        Private ReadOnly _btnShellApply As New ModernButton()
        Private ReadOnly _btnShellRemove As New ModernButton()
        Private ReadOnly _shellModelList As New UltraDetailListView()
        Private Shared ReadOnly ShellImageBackends As String() = {
            "ncnn", "cuda", "tensorrt", "onnx", "flashvsr", "basicvsrpp"
        }

        Private Sub BuildOfficialShellPage()
            ConfigureWorkbenchPage(_pageShell)
            Dim root As New ModernGridPanel With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 1,
                .RowCount = 5,
                .BackColor = Color.Transparent,
                .Margin = Padding.Empty,
                .Padding = Padding.Empty
            }
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(LakeParameterFormStandard.PageLeadHeight)))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(LakeParameterFormStandard.FieldRowHeight)))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(LakeParameterFormStandard.FieldRowHeight)))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(LakeParameterFormStandard.FieldRowHeight)))
            root.AddAt(CreateOfficialSectionHeading(
                "资源管理器右键超分", "删除插件前请先移除右键菜单"), 0, 0)

            _lblShellWorkbench.AutoSize = False
            _lblShellWorkbench.Dock = DockStyle.Fill
            _lblShellWorkbench.TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft
            _lblShellWorkbench.Font = New Font("Microsoft YaHei UI", 9.0F, FontStyle.Regular)
            _lblShellWorkbench.Text = "<font color=#888888>先在超分工作台选择模型</font>"
            Dim fieldRow = CreateModuleRow(
                140.0F, CSng(LakeParameterFormStandard.ColumnGap), -1.0F)
            Dim workbenchCaption = CreateTextLabel("工作台模型", 9.6F, FontStyle.Regular, UiTextSecondary)
            workbenchCaption.TextAlign = ContentAlignment.MiddleLeft
            fieldRow.AddColumn(workbenchCaption, 0)
            fieldRow.AddColumn(CreateWorkbenchValueBox(_lblShellWorkbench), 2)
            root.AddAt(fieldRow, 0, 1)

            Dim addWidth = ConfigureActionButton(_btnShellAdd, "加入当前工作台模型", False, 172)
            Dim clearWidth = ConfigureActionButton(_btnShellClear, "清空模型列表", False, 132)
            Dim actionRow = CreateModuleRow(
                CSng(addWidth), CSng(LakeParameterFormStandard.ColumnGap),
                CSng(clearWidth), -1.0F)
            For Each button In New ModernButton() {_btnShellAdd, _btnShellClear}
                button.Dock = DockStyle.None
                button.Anchor = AnchorStyles.None
                button.Margin = Padding.Empty
            Next
            AddHandler _btnShellAdd.Click, AddressOf OnShellAdd
            AddHandler _btnShellClear.Click, AddressOf OnShellClear
            actionRow.AddColumn(_btnShellAdd, 0)
            actionRow.AddColumn(_btnShellClear, 2)
            root.AddAt(actionRow, 0, 2)

            ConfigureShellModelList()
            _shellModelList.Margin = New Padding(0, 8, 0, 8)
            root.AddAt(_shellModelList, 0, 3)

            Dim applyWidth = ConfigureActionButton(_btnShellApply, "注册右键菜单", True, 132)
            Dim removeWidth = ConfigureActionButton(_btnShellRemove, "移除右键菜单", False, 132)
            Dim applyRow = CreateModuleRow(
                CSng(applyWidth), CSng(LakeParameterFormStandard.ColumnGap),
                CSng(removeWidth), -1.0F)
            For Each button In New ModernButton() {_btnShellApply, _btnShellRemove}
                button.Dock = DockStyle.None
                button.Anchor = AnchorStyles.None
                button.Margin = Padding.Empty
            Next
            AddHandler _btnShellApply.Click, AddressOf OnShellApply
            AddHandler _btnShellRemove.Click, AddressOf OnShellRemove
            applyRow.AddColumn(_btnShellApply, 0)
            applyRow.AddColumn(_btnShellRemove, 2)
            applyRow.AddColumn(CreateWorkbenchHint("注册会写入当前用户注册表"), 3)
            root.AddAt(applyRow, 0, 4)
            _pageShell.Controls.Add(root)
            RefreshShellWorkbenchSummary()
            RefreshShellSummary()
        End Sub

        Private Shared Function ShellBackendLabel(backend As String) As String
            Select Case If(backend, "").Trim().ToLowerInvariant()
                Case "cuda" : Return "CUDA"
                Case "tensorrt" : Return "TensorRT"
                Case "onnx" : Return "ONNX"
                Case "flashvsr" : Return "FlashVSR"
                Case "basicvsrpp" : Return "BasicVSR++"
                Case "ncnn" : Return "NCNN"
                Case "rtxvsr" : Return "RTX VSR"
                Case Else : Return If(String.IsNullOrWhiteSpace(backend), "未选择", backend)
            End Select
        End Function

        Private Sub RefreshShellWorkbenchSummary()
            Dim backend = If(_config.Backend, "").Trim().ToLowerInvariant()
            Dim modelId = If(_config.Model, "").Trim()
            If backend = "rtxvsr" Then
                _lblShellWorkbench.Text = "<font color=#F4707A>RTX VSR 仅支持视频，不能加入右键超分</font>"
            ElseIf Array.IndexOf(ShellImageBackends, backend) < 0 Then
                _lblShellWorkbench.Text = "<font color=#F4707A>当前工作台后端不支持图片右键超分</font>"
            ElseIf modelId.Length = 0 Then
                _lblShellWorkbench.Text = "<font color=#888888>先在超分工作台选择模型</font>"
            Else
                _lblShellWorkbench.Text = "<font color=#DCDCDC>" & EscapeHtml(ShellBackendLabel(backend)) &
                    " · " & EscapeHtml(ShellWorkbenchDisplayName(modelId)) & "</font>"
            End If
        End Sub

        Private Function ShellWorkbenchDisplayName(modelId As String) As String
            Dim normalized = modelId.Replace("\"c, "/"c)
            Dim entry = _modelCatalog.FirstOrDefault(Function(item)
                Return String.Equals(item.Id, normalized, StringComparison.OrdinalIgnoreCase)
            End Function)
            Dim displayName = If(entry IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(entry.DisplayName),
                entry.DisplayName, Path.GetFileNameWithoutExtension(normalized.Replace("/"c, "\"c)))
            Dim separator = normalized.IndexOf("/"c)
            If separator > 0 Then
                Dim source = normalized.Substring(0, separator)
                If source.Equals("PTH", StringComparison.OrdinalIgnoreCase) OrElse
                   source.Equals("ONNX", StringComparison.OrdinalIgnoreCase) OrElse
                   source.Equals("Param-Bin", StringComparison.OrdinalIgnoreCase) OrElse
                   source.Equals("User", StringComparison.OrdinalIgnoreCase) Then
                    Return source & " · " & displayName
                End If
            End If
            Return displayName
        End Function

        Private Sub OnShellAdd(sender As Object, e As EventArgs)
            Dim backend = If(_config.Backend, "").Trim().ToLowerInvariant()
            Dim modelId = If(_config.Model, "").Trim()
            If backend = "rtxvsr" Then
                ShowStatus("RTX VSR 仅支持视频，不能加入图片右键超分", True) : Return
            End If
            If Array.IndexOf(ShellImageBackends, backend) < 0 Then
                ShowStatus("当前工作台后端不支持图片右键超分", True) : Return
            End If
            If modelId.Length = 0 Then
                ShowStatus("请先在超分工作台选择要加入的模型", True) : Return
            End If
            If _config.ShellModels Is Nothing Then _config.ShellModels = New List(Of ShellUpscaleModel)()
            Dim existing = _config.ShellModels.FirstOrDefault(Function(item)
                Return String.Equals(item.Backend, backend, StringComparison.OrdinalIgnoreCase) AndAlso
                    String.Equals(item.Model, modelId, StringComparison.OrdinalIgnoreCase)
            End Function)
            If existing Is Nothing Then
                Dim displayName = ShellWorkbenchDisplayName(modelId)
                _config.ShellModels.Add(New ShellUpscaleModel With {
                    .Backend = backend, .Model = modelId, .DisplayName = displayName
                })
                _config.Save()
                ShowStatus("已从超分工作台加入 " & ShellBackendLabel(backend) & " · " & displayName &
                    "；点击「注册右键菜单」后更新资源管理器右键菜单", False)
            Else
                ShowStatus("当前工作台模型已在右键列表中，无需重复添加", False)
            End If
            RefreshShellSummary()
        End Sub

        Private Sub OnShellClear(sender As Object, e As EventArgs)
            If _config.ShellModels Is Nothing Then _config.ShellModels = New List(Of ShellUpscaleModel)()
            _config.ShellModels.Clear() : _config.Save() : RefreshShellSummary()
        End Sub

        Private Sub ConfigureShellModelList()
            If _shellModelList.Columns.Count > 0 Then Return
            _shellModelList.Dock = DockStyle.Fill
            _shellModelList.Margin = Padding.Empty
            _shellModelList.AutoScroll = False
            _shellModelList.Font = New Font("Microsoft YaHei UI", 9.2F)
            ConfigureTransparentListAppearance(_shellModelList)
            _shellModelList.HeaderVisible = True
            _shellModelList.HeaderHeight = 30
            _shellModelList.MultiSelect = False
            _shellModelList.AllowDragReorder = False
            _shellModelList.ItemPadding = New Padding(10, 5, 8, 5)
            _shellModelList.ItemSpacing = 2
            _shellModelList.ContentPadding = New Padding(0, 4, 0, 4)
            _shellModelList.Columns.AddRange(New UltraDetailListView.ListColumn() {
                New UltraDetailListView.ListColumn("模型", 560),
                New UltraDetailListView.ListColumn("后端", 130),
                New UltraDetailListView.ListColumn("操作", 100)
            })
            AddHandler _shellModelList.ItemClick, AddressOf OnShellModelItemClick
            ConfigureDpiListColumns(_shellModelList, 260)
        End Sub

        Private Sub OnShellModelItemClick(sender As Object, e As UltraDetailListView.ListItemEventArgs)
            If e Is Nothing OrElse e.ColumnIndex <> 2 OrElse e.Item Is Nothing Then Return
            Dim target = TryCast(e.Item.Tag, ShellUpscaleModel)
            If target Is Nothing OrElse _config.ShellModels Is Nothing Then Return
            _config.ShellModels.Remove(target)
            _config.Save()
            RefreshShellSummary()
            ShowStatus("已从右键超分列表删除模型；点击「注册右键菜单」后更新资源管理器菜单", False)
        End Sub

        Private Sub OnShellApply(sender As Object, e As EventArgs)
            Try
                ShellUpscaleMenu.Apply(_config.ExePath, If(_config.ShellModels, New List(Of ShellUpscaleModel)()))
                ShowStatus("右键超分菜单已应用；资源管理器刷新后生效", False)
            Catch ex As Exception
                ShowStatus("应用右键菜单失败：" & ex.Message, True)
            End Try
        End Sub

        Private Sub OnShellRemove(sender As Object, e As EventArgs)
            Try
                ShellUpscaleMenu.Remove()
                ShowStatus("已移除右键超分菜单", False)
            Catch ex As Exception
                ShowStatus("移除右键菜单失败：" & ex.Message, True)
            End Try
        End Sub

        Private Sub RefreshShellSummary()
            Dim entries = If(_config.ShellModels, New List(Of ShellUpscaleModel)())
            _shellModelList.Items.Clear()
            If entries.Count = 0 Then
                _shellModelList.Items.Add(New UltraDetailListView.ListItem(New UltraDetailListView.ListSubItem() {
                    New UltraDetailListView.ListSubItem("尚未添加模型。先在超分工作台选好模型，再点上方「加入当前工作台模型」。", Nothing, UiTextMuted),
                    New UltraDetailListView.ListSubItem(""),
                    New UltraDetailListView.ListSubItem("")
                }))
                Return
            End If
            For Each entry In entries
                _shellModelList.Items.Add(New UltraDetailListView.ListItem(New UltraDetailListView.ListSubItem() {
                    New UltraDetailListView.ListSubItem(entry.DisplayName, Nothing, UiText),
                    New UltraDetailListView.ListSubItem(entry.Backend, Nothing, UiAccent),
                    New UltraDetailListView.ListSubItem("删除", Nothing, UiDanger)
                }) With {.Tag = entry})
            Next
        End Sub

    End Class

End Namespace
