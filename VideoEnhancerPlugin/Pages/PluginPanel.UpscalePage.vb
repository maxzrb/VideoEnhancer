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

        Private Const WorkbenchControlHeight As Integer = LakeParameterFormStandard.ControlHeight
        Private Const WorkbenchRowHeight As Integer = LakeParameterFormStandard.FieldRowHeight
        Private Const WorkbenchFieldTop As Integer = LakeParameterFormStandard.FieldTop
        Private Const WorkbenchColumnGap As Integer = LakeParameterFormStandard.ColumnGap
        Private Const WorkbenchEditorWidth As Integer = LakeParameterFormStandard.EditorWidth
        Private _environmentCheckCompleted As Boolean = False
        Private ReadOnly _environmentCheckSync As New Object()
        Private _environmentCheckCancellation As System.Threading.CancellationTokenSource
        Private _environmentCheckTask As Task
        Private ReadOnly _switchMaster As New LakeUI.BooleanSwitch()
        Private ReadOnly _lblMaster As New HtmlColorLabel()
        Private ReadOnly _cmbModel As New WheelLockedComboBox()
        Private ReadOnly _cmbInterp As New WheelLockedComboBox()
        Private ReadOnly _lblStatus As New HtmlColorLabel()
        Private ReadOnly _switchUpscale As New LakeUI.BooleanSwitch()
        Private ReadOnly _switchUpscaleHalf As New LakeUI.BooleanSwitch()
        Private ReadOnly _lblSwitch As New HtmlColorLabel()
        Private ReadOnly _switchInterp As New LakeUI.BooleanSwitch()
        Private ReadOnly _switchInterpHalf As New LakeUI.BooleanSwitch()
        Private ReadOnly _lblSwitchInterp As New HtmlColorLabel()
        Private ReadOnly _cmbBackend As New WheelLockedComboBox()
        Private ReadOnly _lblBackend As New HtmlColorLabel()
        Private ReadOnly _cmbInterpBackend As New WheelLockedComboBox()
        Private ReadOnly _cmbFactor As New WheelLockedComboBox()
        Private ReadOnly _cmbDynamicOpticalFlow As New WheelLockedComboBox()
        Private ReadOnly _cmbSceneThreshold As New WheelLockedComboBox()
        Private ReadOnly _cmbTileSize As New WheelLockedComboBox()
        Private ReadOnly _lblFactor As New HtmlColorLabel()
        Private ReadOnly _cmbProcessOrder As New WheelLockedComboBox()
        Private ReadOnly _lblProcessOrder As New HtmlColorLabel()
        Private ReadOnly _switchRtxHdr As New LakeUI.BooleanSwitch()
        ' RTX HDR 状态使用无换行的 LakeUI 文本按钮，避免 HtmlColorLabel 按空格拆成两行。
        Private ReadOnly _lblSwitchRtxHdr As New ModernButton()
        Private ReadOnly _switchRtxHdrFastMode As New LakeUI.BooleanSwitch()
        Private ReadOnly _lblRtxHdrFastMode As New HtmlColorLabel()
        Private ReadOnly _cmbRtxHdrMode As New WheelLockedComboBox()
        Private ReadOnly _numRtxHdrContrast As New RtxHdrNumericUpDown()
        Private ReadOnly _numRtxHdrSaturation As New RtxHdrNumericUpDown()
        Private ReadOnly _numRtxHdrMiddleGray As New RtxHdrNumericUpDown()
        Private ReadOnly _numRtxHdrMaxLuminance As New RtxHdrNumericUpDown()
        Private ReadOnly _cmbOutputScale As New WheelLockedComboBox()
        Private _outputScaleField As Control
        Private _outputScaleHint As LakeTextLabel
        Private _syncingOutputScale As Boolean
        Private ReadOnly _cmbRtxTarget As New WheelLockedComboBox()
        Private ReadOnly _cmbRtxQuality As New WheelLockedComboBox()
        Private _upscaleModelField As Control
        Private _upscaleTileField As Control
        Private _rtxTargetField As Control
        Private _rtxQualityField As Control
        Private _rtxSectionHeading As HtmlColorLabel
        Private _syncingMaster As Boolean = False
        Private _syncingBackend As Boolean = False
        Private _syncingInterpBackend As Boolean = False
        Private _syncingFactor As Boolean = False
        Private _syncingDynamicOpticalFlow As Boolean = False
        Private _syncingSceneThreshold As Boolean = False
        Private _syncingTileSize As Boolean = False
        Private _syncingProcessOrder As Boolean = False
        Private _syncingSwitch As Boolean = False
        Private _syncingInterpSwitch As Boolean = False
        ' 探针可注入确认结果；正常运行始终使用阻塞式 LakeUI 确认框。
        Private _basicVsrConflictConfirm As Func(Of String, Boolean)
        Private _syncingUpscaleHalfSwitch As Boolean = False
        Private _syncingInterpHalfSwitch As Boolean = False
        Private _syncingRtxHdrSwitch As Boolean = False
        Private _syncingRtxHdrFastMode As Boolean = False
        Private _syncingRtxHdrParameters As Boolean = False
        Private _modelsLoaded As Boolean = False
        Private _loadingModels As Boolean = False
        Private _interpModelsLoaded As Boolean = False
        Private _loadingInterpModels As Boolean = False
        Private _syncingModelSelection As Boolean = False
        Private _syncingInterpModelSelection As Boolean = False
        Private _showModelMenuAfterLoad As Boolean = False
        Private _showInterpMenuAfterLoad As Boolean = False
        Private ReadOnly _modelCatalog As New List(Of ModelCatalogItem)()
        Private ReadOnly _interpModelCatalog As New List(Of ModelCatalogItem)()
        Private _modelMenu As ModernContextMenu
        Private _interpModelMenu As ModernContextMenu
        Private _modelMenuToolTipController As ModelMenuToolTipController

        Public Function TryEnable(exePath As String, Optional silent As Boolean = False) As Boolean
            Try
                Dim canonicalExe = PluginConfig.ResolveInstalledExePath()
                If Not Path.GetFullPath(exePath).Equals(
                    Path.GetFullPath(canonicalExe), StringComparison.OrdinalIgnoreCase) Then
                    If Not silent Then ShowStatus("处理程序路径固定为：" & canonicalExe, True)
                    Return False
                End If
                If Not File.Exists(exePath) Then
                    If Not silent Then
                        ShowStatus("videoenhancer.exe 不存在：" & exePath, True)
                    End If
                    Return False
                End If
                _config.Enabled = True
                _config.Save()
                RefreshUi()
                UpdateHookState()
                RunEnvironmentCheck(exePath)
                RefreshModels()
                Return True
            Catch ex As Exception
                If Not silent Then
                    ShowStatus("启用失败：" & ex.Message, True)
                End If
                Return False
            End Try
        End Function

        Public Sub Disable()
            StopEnvironmentCheck(2000)
            Try
                QueueHook.Uninstall()
                HostSettings.ClearPluginProcessOverride(_config.ExePath)
            Catch
            End Try
            _config.Enabled = False
            _config.Save()
            RefreshUi()
            ShowStatus("已停用：编码队列恢复为直接执行 ffmpeg", False)
            QueueHostParameterRefresh()
        End Sub

        ''' <summary>"插件总开关"切换：开 → 使用固定便携 EXE；关 → 停止对参数面板的 hook。</summary>
        Private Sub OnMasterSwitchChanged(sender As Object, e As EventArgs)
            If _syncingMaster Then
                Return
            End If
            If _switchMaster.Checked Then
                Dim exePath = _config.ExePath
                If Not File.Exists(exePath) Then
                    ShowStatus("固定位置缺少 videoenhancer.exe：" & exePath, True)
                    _syncingMaster = True
                    _switchMaster.Checked = False
                    _syncingMaster = False
                    Return
                End If
                If Not TryEnable(exePath) Then
                    _syncingMaster = True
                    _switchMaster.Checked = False
                    _syncingMaster = False
                End If
            Else
                Disable()
            End If
        End Sub

        ' ────────────────────────── 超分 / 补帧开关 ──────────────────────────

        ''' <summary>"超分开关"切换：开 → 需主开关开启；随后按状态挂载/卸载 hook。</summary>
        Private Sub OnUpscaleSwitchChanged(sender As Object, e As EventArgs)
            If _syncingSwitch Then
                Return
            End If
            If _switchUpscale.Checked AndAlso Not _config.Enabled Then
                _syncingSwitch = True
                _switchUpscale.Checked = False
                _syncingSwitch = False
                ShowStatus("请先开启「插件总开关」", True)
                Return
            End If
            Dim conflictResolution = ResolveBasicVsrUpscaleConflict(_switchUpscale.Checked)
            If conflictResolution = BasicVsrConflictResolution.Cancelled Then
                _syncingSwitch = True
                _switchUpscale.Checked = False
                _syncingSwitch = False
                ShowStatus("已取消切换：补帧保持开启。", False)
                Return
            End If
            _config.UpscaleEnabled = _switchUpscale.Checked
            ' 开启超分：CUDA 模式下放大模型列表切换为 models 下的 .pth 模型（空列表时自动回退 ncnn）
            If _switchUpscale.Checked AndAlso (_config.Backend = "cuda" OrElse _config.Backend = "tensorrt" OrElse _config.Backend = "onnx" OrElse _config.Backend = "flashvsr") Then
                RefreshUpscaleModels()
            End If
            _config.Save()
            UpdateModeStateLabels()
            UpdateProcessOrderState()
            UpdateAdvancedControlState()
            UpdateHookState()
        End Sub

        ''' <summary>"补帧开关"切换：开 → 需主开关开启；随后按状态挂载/卸载 hook。</summary>
        Private Sub OnInterpSwitchChanged(sender As Object, e As EventArgs)
            If _syncingInterpSwitch Then
                Return
            End If
            If _switchInterp.Checked AndAlso Not _config.Enabled Then
                _syncingInterpSwitch = True
                _switchInterp.Checked = False
                _syncingInterpSwitch = False
                ShowStatus("请先开启「插件总开关」", True)
                Return
            End If
            Dim conflictResolution = ResolveBasicVsrInterpConflict(_switchInterp.Checked)
            If conflictResolution = BasicVsrConflictResolution.Cancelled Then
                _syncingInterpSwitch = True
                _switchInterp.Checked = False
                _syncingInterpSwitch = False
                ShowStatus("已取消切换：视频超分保持开启。", False)
                Return
            End If
            _config.InterpEnabled = _switchInterp.Checked
            If _switchInterp.Checked Then
                RefreshInterpModels()
            End If
            _config.Save()
            UpdateModeStateLabels()
            UpdateProcessOrderState()
            UpdateAdvancedControlState()
            UpdateHookState()
            If _config.InterpEnabled AndAlso
               String.Equals(_config.InterpBackend, "ncnn", StringComparison.OrdinalIgnoreCase) Then
                ShowStatus("NCNN 补帧为8bit兼容模式；需要保留高位深时请选择 CUDA 或 TensorRT", True)
            End If
        End Sub

        Private Sub OnRtxHdrSwitchChanged(sender As Object, e As EventArgs)
            If _syncingRtxHdrSwitch Then Return
            If _switchRtxHdr.Checked AndAlso Not _config.Enabled Then
                _switchRtxHdr.Checked = False
                ShowStatus("请先开启「插件总开关」", True)
                Return
            End If
            Dim previous = _config.RtxHdrEnabled
            _config.RtxHdrEnabled = _switchRtxHdr.Checked
            If Not _config.TrySave() Then
                _config.RtxHdrEnabled = previous
                _syncingRtxHdrSwitch = True
                _switchRtxHdr.Checked = previous
                _syncingRtxHdrSwitch = False
                ShowStatus("HDR 开关保存失败，已恢复原状态；请检查配置文件是否被占用或不可写。", True)
                Return
            End If
            UpdateModeStateLabels()
            UpdateAdvancedControlState()
            UpdateHookState()
        End Sub

        Private Sub OnRtxHdrFastModeSwitchChanged(sender As Object, e As EventArgs)
            If _syncingRtxHdrFastMode Then Return
            If _switchRtxHdrFastMode.Checked AndAlso
               (Not _config.Enabled OrElse Not _config.RtxHdrEnabled) Then
                _switchRtxHdrFastMode.Checked = False
                ShowStatus("请先开启「插件总开关」和「RTX Video HDR」", True)
                Return
            End If
            Dim previous = _config.RtxHdrFastMode
            _config.RtxHdrFastMode = _switchRtxHdrFastMode.Checked
            If Not _config.TrySave() Then
                _config.RtxHdrFastMode = previous
                _syncingRtxHdrFastMode = True
                _switchRtxHdrFastMode.Checked = previous
                _syncingRtxHdrFastMode = False
                ShowStatus("快速模式保存失败，已恢复原状态；请检查配置文件是否被占用或不可写。", True)
                Return
            End If
            UpdateAdvancedControlState()
            UpdateHookState()
        End Sub

        Private Sub OnRtxHdrContrastChanged(sender As Object, e As EventArgs)
            If _syncingRtxHdrParameters Then Return
            _config.RtxHdrContrast = PluginConfig.ClampRtxHdrContrast(CInt(_numRtxHdrContrast.Value))
            _config.Save()
        End Sub

        Private Sub OnRtxHdrSaturationChanged(sender As Object, e As EventArgs)
            If _syncingRtxHdrParameters Then Return
            _config.RtxHdrSaturation = PluginConfig.ClampRtxHdrSaturation(CInt(_numRtxHdrSaturation.Value))
            _config.Save()
        End Sub

        Private Sub OnRtxHdrMiddleGrayChanged(sender As Object, e As EventArgs)
            If _syncingRtxHdrParameters Then Return
            _config.RtxHdrMiddleGray = PluginConfig.ClampRtxHdrMiddleGray(CInt(_numRtxHdrMiddleGray.Value))
            _config.Save()
        End Sub

        Private Sub OnRtxHdrMaxLuminanceChanged(sender As Object, e As EventArgs)
            If _syncingRtxHdrParameters Then Return
            _config.RtxHdrMaxLuminance = PluginConfig.ClampRtxHdrMaxLuminance(CInt(_numRtxHdrMaxLuminance.Value))
            _config.Save()
        End Sub

        Private Sub OnRtxTargetSelected(sender As Object, e As EventArgs)
            If _cmbRtxTarget.SelectedItem Is Nothing Then Return
            _config.RtxTarget = _cmbRtxTarget.SelectedItem.ToString().Split(" "c)(0).Trim()
            _config.Save()
        End Sub

        Private Sub OnRtxQualitySelected(sender As Object, e As EventArgs)
            If _cmbRtxQuality.SelectedIndex < 0 Then Return
            _config.RtxQuality = _cmbRtxQuality.SelectedIndex + 1
            _config.Save()
        End Sub

        ''' <summary>超分精度开关：开启时优先半精度，关闭时强制 FP32。</summary>
        Private Sub OnUpscaleHalfSwitchChanged(sender As Object, e As EventArgs)
            If _syncingUpscaleHalfSwitch Then Return
            _config.UpscaleHalfPrecision = _switchUpscaleHalf.Checked
            _config.Save()
            ShowStatus(If(_switchUpscaleHalf.Checked,
                "超分使用 FP16 加速（不能保留完整16bit细节）；关闭后使用 FP32",
                "超分已强制使用 FP32"), False)
        End Sub

        ''' <summary>补帧精度开关：开启时优先半精度，关闭时强制 FP32。</summary>
        Private Sub OnInterpHalfSwitchChanged(sender As Object, e As EventArgs)
            If _syncingInterpHalfSwitch Then Return
            _config.InterpHalfPrecision = _switchInterpHalf.Checked
            _config.Save()
            ShowStatus(If(_switchInterpHalf.Checked,
                "补帧使用 FP16 加速（不能保留完整16bit细节）；关闭后使用 FP32",
                "补帧已强制使用 FP32"), False)
        End Sub

        ''' <summary>按主开关 + 超分/补帧开关状态统一挂载/卸载"加入编码队列"hook。</summary>
        Private Sub UpdateHookState()
            Dim wantHook As Boolean = _config.Enabled AndAlso File.Exists(_config.ExePath) AndAlso
                (_config.UpscaleEnabled OrElse _config.InterpEnabled OrElse _config.RtxHdrEnabled OrElse HasEnabledSegmentedVideo())
            If wantHook Then
                If Not QueueHook.Install() Then
                    ShowStatus("未能挂载""加入编码队列""按钮，请确认 3FUI 版本兼容", True)
                    Return
                End If
                If HostSettings.EncodingFeature() Is Nothing Then
                    HostSettings.AlternativeProcessPath = _config.ExePath
                Else
                    HostSettings.ClearPluginProcessOverride(_config.ExePath)
                End If
                ShowStatus("已启用：编码队列将通过 videoenhancer.exe 中转执行", False)
            Else
                Try
                    QueueHook.Uninstall()
                    HostSettings.ClearPluginProcessOverride(_config.ExePath)
                Catch
                End Try
                ShowStatus("已停用：编码队列恢复为直接执行 ffmpeg", False)
            End If
            QueueHostParameterRefresh()
        End Sub

        ' ────────────────────────── 模型下拉框 ──────────────────────────

        Private Sub OnModelDropDownOpened(sender As Object, e As EventArgs)
            _cmbModel.DroppedDown = False
            If _modelsLoaded Then
                ShowModelMenu(_cmbModel, _modelCatalog, False)
                Return
            End If
            _showModelMenuAfterLoad = True
            StartModelLoad()
        End Sub

        ''' <summary>下拉框点击兜底：空列表时 ModernComboBox 不触发 DropDownOpened，用 Click 补一次加载。</summary>
        Private Sub OnModelComboClicked(sender As Object, e As EventArgs)
            If _modelsLoaded OrElse _cmbModel.Items.Count > 0 Then
                Return
            End If
            StartModelLoad()
        End Sub

        Private Sub OnInterpDropDownOpened(sender As Object, e As EventArgs)
            _cmbInterp.DroppedDown = False
            If _interpModelsLoaded Then
                ShowModelMenu(_cmbInterp, _interpModelCatalog, True)
                Return
            End If
            _showInterpMenuAfterLoad = True
            StartInterpModelLoad()
        End Sub

        Private Sub OnInterpComboClicked(sender As Object, e As EventArgs)
            If _interpModelsLoaded OrElse _cmbInterp.Items.Count > 0 Then
                Return
            End If
            StartInterpModelLoad()
        End Sub

        ''' <summary>重新读取模型列表（启用 / 下拉重试共用）。</summary>
        Public Sub RefreshModels()
            _modelsLoaded = False
            _interpModelsLoaded = False
            StartModelLoad()
            StartInterpModelLoad()
        End Sub

        Private Sub StartModelLoad()
            If _loadingModels Then
                Return
            End If
            If Not File.Exists(_config.ExePath) Then
                ShowStatus("请先启用并指定 videoenhancer.exe", True)
                Return
            End If
            _loadingModels = True
            _cmbModel.WaterText = "正在读取模型列表…"
            Dim exePath = _config.ExePath
            Dim backend = If(String.IsNullOrWhiteSpace(_config.Backend), "ncnn", _config.Backend)
            Task.Run(Sub()
                         Dim catalog = ModelCatalogClient.RunModelCatalog(exePath, "--list-model-catalog", "-backend", backend)
                         Dim models As List(Of String) = Nothing
                         If catalog.Count = 0 Then
                             models = ModelCatalogClient.RunListModels(exePath, "--search-models", "-backend", backend)
                         End If
                         Try
                             If Me.IsHandleCreated Then
                                 Me.BeginInvoke(New Action(Sub()
                                                               If catalog.Count > 0 Then
                                                                   ApplyModelCatalog(catalog, False)
                                                               Else
                                                                   ApplyModelList(If(models, New List(Of String)()))
                                                               End If
                                                               _loadingModels = False
                                                           End Sub))
                             Else
                                 If catalog.Count > 0 Then
                                     ApplyModelCatalog(catalog, False)
                                 Else
                                     ApplyModelList(If(models, New List(Of String)()))
                                 End If
                                 _loadingModels = False
                             End If
                         Catch
                             _loadingModels = False
                         End Try
                     End Sub)
        End Sub

        Private Sub StartInterpModelLoad()
            If _loadingInterpModels Then
                Return
            End If
            If Not File.Exists(_config.ExePath) Then
                Return
            End If
            _loadingInterpModels = True
            _cmbInterp.WaterText = "正在读取补帧模型…"
            Dim exePath = _config.ExePath
            Dim backend = If(String.IsNullOrWhiteSpace(_config.InterpBackend), "cuda", _config.InterpBackend)
            Task.Run(Sub()
                         Dim catalog = ModelCatalogClient.RunModelCatalog(exePath, "--list-interp-model-catalog", "-interp-backend", backend)
                         Dim models As List(Of String) = Nothing
                         If catalog.Count = 0 Then
                             models = ModelCatalogClient.RunListModels(exePath, "--list-interp-models", "-interp-backend", backend)
                         End If
                         Try
                             If Me.IsHandleCreated Then
                                 Me.BeginInvoke(New Action(Sub()
                                                               _loadingInterpModels = False
                                                               If catalog.Count > 0 Then
                                                                   ApplyModelCatalog(catalog, True)
                                                               Else
                                                                   ApplyInterpModelList(If(models, New List(Of String)()))
                                                               End If
                                                           End Sub))
                             Else
                                 _loadingInterpModels = False
                                 If catalog.Count > 0 Then
                                     ApplyModelCatalog(catalog, True)
                                 Else
                                     ApplyInterpModelList(If(models, New List(Of String)()))
                                 End If
                             End If
                         Catch
                             _loadingInterpModels = False
                         End Try
                     End Sub)
        End Sub

        Private Sub ApplyModelCatalog(catalog As List(Of ModelCatalogItem), interpolation As Boolean)
            Dim targetCatalog = If(interpolation, _interpModelCatalog, _modelCatalog)
            targetCatalog.Clear()
            targetCatalog.AddRange(catalog.Where(Function(item) item IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(item.Id)))
            Dim configured = If(interpolation, _config.InterpModel, _config.Model)
            Dim selected = targetCatalog.FirstOrDefault(
                Function(item) String.Equals(item.Id, configured, StringComparison.OrdinalIgnoreCase))
            Dim matchedConfigured = selected IsNot Nothing
            If selected Is Nothing AndAlso targetCatalog.Count > 0 Then selected = targetCatalog(0)
            If selected IsNot Nothing Then
                SetCatalogSelection(selected, interpolation, saveConfig:=Not matchedConfigured)
            End If
            If interpolation Then
                _interpModelsLoaded = targetCatalog.Count > 0
                _cmbInterp.WaterText = If(targetCatalog.Count > 0, "选择补帧模型…", "未找到补帧模型")
                If _showInterpMenuAfterLoad AndAlso targetCatalog.Count > 0 Then
                    _showInterpMenuAfterLoad = False
                    BeginInvoke(New Action(Sub() ShowModelMenu(_cmbInterp, _interpModelCatalog, True)))
                End If
            Else
                _modelsLoaded = targetCatalog.Count > 0
                _cmbModel.WaterText = If(targetCatalog.Count > 0, "选择放大模型…", "未找到放大模型")
                If _showModelMenuAfterLoad AndAlso targetCatalog.Count > 0 Then
                    _showModelMenuAfterLoad = False
                    BeginInvoke(New Action(Sub() ShowModelMenu(_cmbModel, _modelCatalog, False)))
                End If
            End If
            If targetCatalog.Count > 0 Then
                ShowStatus("已读取 " & targetCatalog.Count.ToString() & " 个" & If(interpolation, "补帧", "超分") & "模型，已按架构分组", False)
            End If
        End Sub

        ''' <summary>插件固定使用 LakeUI 5.501 的渲染事务和透明布局呈现。</summary>
        Private Shared Function LakeUiScrollTransactionsAvailable() As Boolean
            Try
                Dim version = GetType(ModernPanel).Assembly.GetName().Version
                Return version IsNot Nothing AndAlso version.Major = 5 AndAlso version.Minor >= 501
            Catch
                Return False
            End Try
        End Function

        Private Sub InitializeCompatibilityErrorUi()
            BackColor = UiCanvas
            Dock = DockStyle.Fill
            MinimumSize = New Size(640, 220)
            ModernPanel1.Name = "ModernPanel1"
            ModernPanel1.Dock = DockStyle.Fill
            ModernPanel1.BackColor = Color.Transparent
            ModernPanel1.BackColor1 = Color.Transparent
            ModernPanel1.BorderSize = 0
            Dim message As New HtmlColorLabel With {
                .Dock = DockStyle.Fill,
                .BackColor = Color.Transparent,
                .BackColor1 = Color.Transparent,
                .BorderSize = 0,
                .Padding = New Padding(24),
                .Font = New Font("Microsoft YaHei UI", 12.0F, FontStyle.Regular),
                .ForeColor = UiDanger,
                .TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft,
                .Text = "<font color=#EB5D5D><b>无法加载视频超分插件</b></font><br/>" &
                        "<font color=#C0C0C0>需要升级 3FUI/LakeUI 5.501 或更新的 5.x 版本后才能继续使用。</font>"
            }
            ModernPanel1.Controls.Add(message)
            Controls.Add(ModernPanel1)
        End Sub

        Private Shared Sub ConfigureModelMenu(menu As ModernContextMenu,
                                              Optional reserveIconColumn As Boolean = True)
            menu.BackColor = Color.FromArgb(42, 42, 42)
            menu.BackColor1 = Color.FromArgb(42, 42, 42)
            menu.BorderColor = Color.FromArgb(72, 72, 72)
            menu.BorderSize = 1
            menu.MenuForeColor = UiText
            menu.HoverBackColor = UiSurfaceHover
            menu.PressedBackColor = UiAccentPressed
            menu.ArrowColor = UiTextSecondary
            menu.ItemHeight = 34
            ' 一级分类没有勾选框或图标，关闭图标列；二级模型项保留图标列承载勾选标记。
            menu.IconSize = If(reserveIconColumn, 24, 0)
            menu.ItemPadding = New Padding(12, 0, 12, 0)
            menu.MenuPadding = New Padding(4)
            menu.SubMenuHorizontalOffset = 2
        End Sub

        ''' <summary>按锚点下方的实际可用空间压缩根菜单，避免 LakeUI 因菜单过高而翻到屏幕顶端。</summary>
        Private Shared Sub FitModelMenuBelowAnchor(menu As ModernContextMenu, anchor As Control)
            If menu Is Nothing OrElse anchor Is Nothing OrElse menu.Items.Count = 0 Then Return
            Dim popupPoint = anchor.PointToScreen(New Point(0, anchor.Height + 2))
            Dim workingArea = Screen.FromPoint(popupPoint).WorkingArea
            Dim dpiScale = Math.Max(1.0R, CDbl(LakeUI.D3D_D2DInterop.GetCurrentDpiScale(anchor)))
            Dim availableLogicalHeight = Math.Max(0.0R,
                (workingArea.Bottom - popupPoint.Y - 12) / dpiScale)
            Dim fixedLogicalHeight = menu.MenuPadding.Vertical + 4
            Dim fittingItemHeight = CInt(Math.Floor(
                (availableLogicalHeight - fixedLogicalHeight) / menu.Items.Count))
            menu.ItemHeight = Math.Max(22, Math.Min(menu.ItemHeight, fittingItemHeight))
        End Sub

        Private Sub CloseModelMenuToolTip()
            Dim controller = _modelMenuToolTipController
            _modelMenuToolTipController = Nothing
            If controller IsNot Nothing Then controller.Close()
        End Sub

        Private Sub ShowModelMenu(anchor As ModernComboBox, catalog As List(Of ModelCatalogItem), interpolation As Boolean)
            If catalog.Count = 0 OrElse anchor.IsDisposed Then Return
            CloseModelMenuToolTip()
            Dim root As New ModernContextMenu()
            ConfigureModelMenu(root, reserveIconColumn:=False)
            Dim tooltipEntries As New Dictionary(Of ModernContextMenu.ModernMenuItem, String)()
            For Each group In catalog.GroupBy(Function(item) If(String.IsNullOrWhiteSpace(item.ArchitectureGroup), If(String.IsNullOrWhiteSpace(item.Architecture), "其他模型", item.Architecture), item.ArchitectureGroup)).
                    OrderBy(Function(item) item.Key, StringComparer.CurrentCultureIgnoreCase)
                Dim submenu As New ModernContextMenu()
                ConfigureModelMenu(submenu, reserveIconColumn:=True)
                For Each entry In group.OrderBy(Function(item) item.DisplayName, StringComparer.CurrentCultureIgnoreCase)
                    Dim selectedEntry = entry
                    Dim suffix = If(entry.Scale > 0 AndAlso Not interpolation AndAlso Not entry.DisplayName.EndsWith("2/3/4x", StringComparison.Ordinal), "  · " & entry.Scale.ToString() & "x", "")
                    If String.Equals(entry.Source, "user", StringComparison.OrdinalIgnoreCase) Then suffix &= "  [用户]"
                    Dim child As New ModernContextMenu.ModernMenuItem(entry.DisplayName & suffix) With {
                        .Checked = String.Equals(entry.Id, If(interpolation, _config.InterpModel, _config.Model), StringComparison.OrdinalIgnoreCase),
                        .CloseOnClick = True
                    }
                    AddHandler child.Click, Sub(sender, e) SetCatalogSelection(selectedEntry, interpolation, saveConfig:=True)
                    tooltipEntries(child) = ModelDescriptionProvider.ModelTooltipText(selectedEntry, interpolation)
                    submenu.Items.Add(child)
                Next
                root.Items.Add(New ModernContextMenu.ModernMenuItem(group.Key) With {.SubMenu = submenu, .CloseOnClick = False})
            Next
            FitModelMenuBelowAnchor(root, anchor)
            If interpolation Then
                _interpModelMenu = root
            Else
                _modelMenu = root
            End If
            Dim tooltipController = New ModelMenuToolTipController(root, tooltipEntries)
            _modelMenuToolTipController = tooltipController
            AddHandler root.MenuClosed,
                Sub(sender As Object, e As EventArgs)
                    If Object.ReferenceEquals(_modelMenuToolTipController, tooltipController) Then
                        _modelMenuToolTipController = Nothing
                    End If
                    tooltipController.Close()
                End Sub
            tooltipController.Start()
            root.Show(anchor, New Point(0, DirectCast(anchor, Control).Height + 2))
        End Sub

        Private Sub SetCatalogSelection(entry As ModelCatalogItem, interpolation As Boolean, saveConfig As Boolean)
            Dim combo = If(interpolation, _cmbInterp, _cmbModel)
            If interpolation Then _syncingInterpModelSelection = True Else _syncingModelSelection = True
            Try
                combo.Items.Clear()
                combo.Items.Add(entry.DisplayName)
                combo.SelectedIndex = 0
            Finally
                If interpolation Then _syncingInterpModelSelection = False Else _syncingModelSelection = False
            End Try
            If saveConfig Then
                If interpolation Then
                    SaveInterpModelSelection(entry.Id)
                Else
                    _config.Model = entry.Id
                    _config.OutputScale = 0
                    _config.Save()
                End If
            End If
            SyncOutputScaleControls()
        End Sub

        Private Sub ApplyModelList(models As List(Of String))
            ' CLI 版本不一致或旧进程缓存时，从候选 models 目录补扫 TensorRT PTH/Engine。
            If models.Count = 0 AndAlso String.Equals(_config.Backend, "tensorrt", StringComparison.OrdinalIgnoreCase) Then
                Try
                    Dim dirs = New List(Of String) From {
                        Path.Combine(PluginConfig.ApplicationRoot, "models")
                    }
                    For Each modelDir In dirs.Distinct(StringComparer.OrdinalIgnoreCase)
                        If Not Directory.Exists(modelDir) Then Continue For
                        For Each pattern In New String() {"*.engine", "*.pth", "*.pt", "*.pkl"}
                            For Each p In Directory.GetFiles(modelDir, pattern, SearchOption.AllDirectories)
                                Dim relative = Path.GetRelativePath(modelDir, p).Replace(Convert.ToChar(92), "/"c)
                                If relative.StartsWith("Frame-Interpolation/", StringComparison.OrdinalIgnoreCase) OrElse
                                   relative.StartsWith("RIFE/", StringComparison.OrdinalIgnoreCase) Then Continue For
                                If relative.StartsWith("Engine-Cache/", StringComparison.OrdinalIgnoreCase) OrElse
                                   relative.StartsWith("TensorRT-Cache/", StringComparison.OrdinalIgnoreCase) OrElse
                                   relative.StartsWith("TensorRT-Personalized/", StringComparison.OrdinalIgnoreCase) Then Continue For
                                Dim n = Path.ChangeExtension(relative, Nothing)
                                If Not String.IsNullOrWhiteSpace(n) AndAlso Not models.Contains(n, StringComparer.OrdinalIgnoreCase) Then models.Add(n)
                            Next
                        Next
                    Next
                Catch
                End Try
            End If
            _cmbModel.Items.Clear()
            _modelCatalog.Clear()
            For Each modelId In models
                _modelCatalog.Add(New ModelCatalogItem With {
                    .Id = modelId,
                    .DisplayName = Path.GetFileName(modelId.Replace("/"c, Convert.ToChar(92))),
                    .Architecture = ModelDescriptionProvider.FallbackArchitecture(modelId),
                    .Purpose = "SR",
                    .Source = "discovered"
                })
            Next
            If models.Count > 0 Then
                _cmbModel.Items.AddRange(models)
                _modelsLoaded = True
                Dim selected As String = Nothing
                If Not String.IsNullOrEmpty(_config.Model) Then
                    selected = models.FirstOrDefault(Function(m) String.Equals(m, _config.Model, StringComparison.OrdinalIgnoreCase))
                End If
                If selected IsNot Nothing Then
                    _cmbModel.SelectedIndex = Math.Max(0, models.IndexOf(selected))
                Else
                    _cmbModel.SelectedIndex = 0
                End If
                Dim modeText = If(_config.Backend = "basicvsrpp",
                    "（BasicVSR++，官方 .pth 或 config.py/chkpts.pth 优化目录）",
                    If(_config.Backend = "tensorrt",
                    "（TensorRT，PTH/ONNX 首次使用自动构建 Engine）",
                    If(_config.Backend = "onnx",
                    "（ONNX Runtime，models 下的 .onnx 文件）",
                    If(_config.Backend = "flashvsr",
                    "（FlashVSR，连续视频帧专用模型目录）",
                    If(_config.Backend = "cuda",
                    "（CUDA，models 下的 .pth/.pt/.pkl/.ckpt/.safetensors 文件）",
                    "（models 目录，.param/.bin 文件夹）")))))
                ShowStatus($"已从 videoenhancer.exe 读取 {models.Count} 个可用模型 " & modeText, False)
            Else
                If Not _environmentCheckCompleted Then
                    _cmbModel.WaterText = "正在读取模型列表…"
                    ShowStatus("正在检查环境并读取模型列表…", False)
                    Return
                End If
                If (_config.Backend = "cuda" OrElse _config.Backend = "tensorrt" OrElse _config.Backend = "onnx" OrElse _config.Backend = "flashvsr" OrElse _config.Backend = "basicvsrpp") AndAlso _config.UpscaleEnabled Then
                    Dim missingExt = If(_config.Backend = "basicvsrpp", "BasicVSR++ .pth 或优化目录", If(_config.Backend = "flashvsr", "FlashVSR 完整模型目录", If(_config.Backend = "tensorrt", "PTH/ONNX 源模型", If(_config.Backend = "onnx", ".onnx", ".pth"))))
                    _cmbModel.WaterText = "未找到 " & missingExt & " 放大模型"
                    ShowStatus("未找到 " & missingExt & " 放大模型，请确认 models 目录", True)
                    ' 保留用户选择的 TensorRT，不因一次扫描失败自动改回 NCNN。
                    _loadingModels = False
                Else
                    _cmbModel.WaterText = "未找到可用模型"
                    ShowStatus("未在 models 目录找到含 .param/.bin 的模型", True)
                End If
            End If
        End Sub

        Private Sub ApplyInterpModelList(models As List(Of String))
            _cmbInterp.Items.Clear()
            _interpModelCatalog.Clear()
            For Each modelId In models
                _interpModelCatalog.Add(New ModelCatalogItem With {
                    .Id = modelId,
                    .DisplayName = Path.GetFileName(modelId.Replace("/"c, Convert.ToChar(92))),
                    .Architecture = ModelDescriptionProvider.FallbackArchitecture(modelId),
                    .Purpose = "Interpolation",
                    .Scale = 1,
                    .Source = "discovered"
                })
            Next
            If models.Count > 0 Then
                _cmbInterp.Items.AddRange(models)
                _interpModelsLoaded = True
                Dim selected As String = Nothing
                If Not String.IsNullOrEmpty(_config.InterpModel) Then
                    selected = models.FirstOrDefault(Function(m) String.Equals(m, _config.InterpModel, StringComparison.OrdinalIgnoreCase))
                End If
                If selected IsNot Nothing Then
                    _cmbInterp.SelectedIndex = Math.Max(0, models.IndexOf(selected))
                Else
                    _cmbInterp.SelectedIndex = 0
                End If
                Dim modeText = If(_config.InterpBackend = "tensorrt",
                    "（TensorRT，RIFE 权重首次使用自动构建 Engine）",
                    If(_config.InterpBackend = "cuda",
                    "（CUDA/PyTorch，Frame-Interpolation）",
                    "（NCNN，Frame-Interpolation 下的模型目录）"))
                ShowStatus($"已读取 {models.Count} 个补帧模型 " & modeText, False)
            Else
                If Not _environmentCheckCompleted Then
                    _cmbInterp.WaterText = "正在读取补帧模型…"
                    ShowStatus("正在检查环境并读取补帧模型…", False)
                    Return
                End If
                If _config.InterpBackend = "cuda" OrElse _config.InterpBackend = "tensorrt" Then
                    _cmbInterp.WaterText = "未找到兼容的补帧模型"
                    ShowStatus("未在 models" & Convert.ToChar(92) & "Frame-Interpolation 找到与 " & If(_config.InterpBackend = "tensorrt", "TensorRT", "CUDA/PyTorch") & " 兼容的补帧模型", _config.InterpEnabled)
                Else
                    _cmbInterp.WaterText = "未找到补帧模型"
                    ShowStatus("未在 models" & Convert.ToChar(92) & "Frame-Interpolation 找到含 .param/.bin 的补帧模型；旧 models" & Convert.ToChar(92) & "RIFE 仍可读取", True)
                End If
            End If
        End Sub

        Private Sub OnModelSelected(sender As Object, e As EventArgs)
            If _syncingModelSelection Then Return
            Dim model = _cmbModel.SelectedItem
            If String.IsNullOrWhiteSpace(model) Then
                Return
            End If
            _config.Model = model.Trim()
            _config.OutputScale = 0
            _config.Save()
            SyncOutputScaleControls()
        End Sub

        Private Sub OnInterpModelSelected(sender As Object, e As EventArgs)
            If _syncingInterpModelSelection Then Return
            Dim model = _cmbInterp.SelectedItem
            If String.IsNullOrWhiteSpace(model) Then
                Return
            End If
            Dim selectedModel = model.Trim()
            SaveInterpModelSelection(selectedModel)
        End Sub

        Private Sub SaveInterpModelSelection(selectedModel As String)
            If (selectedModel.StartsWith("GIMM-VFI/", StringComparison.OrdinalIgnoreCase) OrElse
                selectedModel.StartsWith("GMFSS/", StringComparison.OrdinalIgnoreCase)) AndAlso
               Not String.Equals(_config.InterpBackend, "cuda", StringComparison.OrdinalIgnoreCase) Then
                _config.InterpBackend = "cuda"
                _syncingInterpBackend = True
                SyncInterpBackendCombo()
                _syncingInterpBackend = False
                UpdateAdvancedControlState()
                ShowStatus("该补帧模型仅支持 CUDA/PyTorch，已自动切换后端", False)
            End If
            _config.InterpModel = selectedModel
            _config.Save()
        End Sub

        ''' <summary>"选择推理方式"：ncnn（Vulkan，默认）或 cuda（PyTorch，超分/补帧均需 .pth 模型）。</summary>
        Private Sub OnBackendSelected(sender As Object, e As EventArgs)
            If _syncingBackend Then
                Return
            End If
            Dim backend = BackendValue(_cmbBackend.SelectedItem)
            If backend = _config.Backend Then
                SyncInterpSwitchFromConfig()
                Return
            End If
            Dim closesInterp = False
            If backend = "basicvsrpp" AndAlso _config.UpscaleEnabled AndAlso _config.InterpEnabled Then
                Dim prompt = "BasicVSR++ 不支持视频超分与补帧同时开启。" & Environment.NewLine &
                    "要关闭「补帧」并切换到 BasicVSR++ 吗？"
                If Not ConfirmBasicVsrConflict(prompt) Then
                    _syncingBackend = True
                    Try
                        SyncBackendCombo()
                    Finally
                        _syncingBackend = False
                    End Try
                    ShowStatus("已取消切换：保留当前后端与补帧。", False)
                    Return
                End If
                closesInterp = True
            End If
            _config.Backend = backend
            If closesInterp Then
                _config.InterpEnabled = False
            ElseIf backend = "rtxvsr" AndAlso _config.InterpEnabled Then
                _config.ProcessOrder = "interp-first"
            End If
            _config.Save()
            SyncInterpSwitchFromConfig()
            ' 切换后端后重新读取两个模型列表（CUDA 需要 .pth 模型；活动模式无 .pth 时由 Apply*List 自动回退）
            If backend <> "rtxvsr" Then RefreshUpscaleModels()
            RefreshInterpModels()
            UpdateModeStateLabels()
            UpdateProcessOrderState()
            UpdateAdvancedControlState()
            Dim modeText = If(backend = "rtxvsr",
                "RTX VSR（NVIDIA RTX Video）：无需模型；可选倍率或目标分辨率，与补帧组合时固定先补帧",
                If(backend = "basicvsrpp",
                "BasicVSR++（NVIDIA）：官方 x4 权重或 1x 优化目录；图片通过单帧视频桥处理",
                If(backend = "tensorrt",
                "TensorRT（NVIDIA）：超分与 RIFE 补帧均按实际输入尺寸自动构建 Engine",
                If(backend = "onnx",
                "ONNX Runtime：超分用 .onnx；补帧可独立选择 CUDA 或 TensorRT",
                If(backend = "flashvsr",
                "FlashVSR（NVIDIA）：连续视频帧扩散超分；组合补帧会自动分两阶段",
                If(backend = "cuda",
                "CUDA（PyTorch）：超分用 models 下的权重，补帧用 Frame-Interpolation 下的权重",
                "NCNN（Vulkan）"))))))
            ShowStatus("推理方式：" & modeText & If(closesInterp, "；已关闭冲突的补帧", ""), False)
        End Sub

        ''' <summary>"补帧倍率"选择：保存倍率，后端会按该倍率直接生成目标帧率。</summary>
        Private Sub OnFactorSelected(sender As Object, e As EventArgs)
            If _syncingFactor Then
                Return
            End If
            Dim factor = FactorValue(_cmbFactor.SelectedItem)
            If factor <= 1 Then
                Return
            End If
            _config.InterpFactor = factor
            _config.Save()
        End Sub

        Private Shared Function BackendValue(item As Object) As String
            Dim text = If(item Is Nothing, "", item.ToString())
            If text.Contains("RTX VSR") Then
                Return "rtxvsr"
            End If
            If text.Contains("BasicVSR++") Then
                Return "basicvsrpp"
            End If
            If text.Contains("FlashVSR") Then
                Return "flashvsr"
            End If
            If text.Contains("TensorRT") Then
                Return "tensorrt"
            End If
            If text.Contains("ONNX") Then
                Return "onnx"
            End If
            If text.Contains("CUDA") Then
                Return "cuda"
            End If
            Return "ncnn"
        End Function

        Private Shared Function InterpBackendValue(item As Object) As String
            Dim text = If(item Is Nothing, "", item.ToString())
            If text.Contains("TensorRT", StringComparison.OrdinalIgnoreCase) Then Return "tensorrt"
            If text.Contains("CUDA", StringComparison.OrdinalIgnoreCase) Then Return "cuda"
            Return "ncnn"
        End Function

        Private Shared Function FactorValue(item As Object) As Double
            Dim text = If(item Is Nothing, "", item.ToString())
            Dim digits = New String(text.TakeWhile(Function(c) Char.IsDigit(c)).ToArray())
            Dim v As Double = 0
            If Double.TryParse(digits, v) Then
                Return v
            End If
            Return 0
        End Function

        Private Shared Function DynamicOpticalFlowValue(item As Object) As Boolean
            Return String.Equals(If(item Is Nothing, "", item.ToString()), "开启", StringComparison.OrdinalIgnoreCase)
        End Function

        Private Shared Function SceneThresholdValue(item As Object) As Double
            Dim text = If(item Is Nothing, "", item.ToString())
            Dim match = Regex.Match(text, "([0-9]+(?:\.[0-9]+)?)")
            Dim value As Double = 0
            If match.Success AndAlso Double.TryParse(match.Groups(1).Value, Globalization.NumberStyles.Float, Globalization.CultureInfo.InvariantCulture, value) Then
                Return value
            End If
            Return 0
        End Function

        Private Shared Function TileSizeValue(item As Object) As Integer
            Dim text = If(item Is Nothing, "", item.ToString())
            Dim match = Regex.Match(text, "([0-9]+)")
            If match.Success Then
                Dim value As Integer
                If Integer.TryParse(match.Groups(1).Value, value) Then Return value
            End If
            Return 0
        End Function

        ''' <summary>按当前推理后端重新读取补帧模型列表（cuda → .pth，ncnn → 文件夹）。</summary>
        Private Sub RefreshInterpModels()
            _interpModelsLoaded = False
            StartInterpModelLoad()
        End Sub

        ''' <summary>按当前推理后端重新读取放大模型列表（cuda → models 下 .pth，ncnn → 文件夹）。</summary>
        Private Sub RefreshUpscaleModels()
            _modelsLoaded = False
            StartModelLoad()
        End Sub

        ' ────────────────────────── 环境检查 ──────────────────────────

        Private Sub RunEnvironmentCheck(exePath As String)
            StopEnvironmentCheck(0)
            _environmentCheckCompleted = False
            ShowStatus("正在检查运行环境…", False)
            Dim cancellation As New System.Threading.CancellationTokenSource()
            SyncLock _environmentCheckSync
                _environmentCheckCancellation = cancellation
            End SyncLock
            Dim checkTask = Task.Run(Sub()
                         Try
                             cancellation.Token.ThrowIfCancellationRequested()
                             Dim psi As New ProcessStartInfo With {
                                 .FileName = exePath,
                                 .UseShellExecute = False,
                                 .RedirectStandardOutput = True,
                                 .RedirectStandardError = True,
                                 .CreateNoWindow = True,
                                 .StandardOutputEncoding = Encoding.UTF8,
                                 .StandardErrorEncoding = Encoding.UTF8
                             }
                             PortableRuntime.ConfigureProcess(psi)
                             psi.ArgumentList.Add("--check")
                             psi.ArgumentList.Add("-backend")
                             psi.ArgumentList.Add(_config.Backend)
                             Using p = Process.Start(psi)
                                 If p Is Nothing Then
                                     Return
                                 End If
                                 Using cancellation.Token.Register(
                                     Sub()
                                         Try
                                             If Not p.HasExited Then p.Kill(entireProcessTree:=True)
                                         Catch
                                         End Try
                                     End Sub)
                                     Dim stdoutTask = p.StandardOutput.ReadToEndAsync()
                                     Dim stderrTask = p.StandardError.ReadToEndAsync()
                                     Dim exited = p.WaitForExit(120000)
                                     If Not exited Then
                                         Try
                                             p.Kill(entireProcessTree:=True)
                                             p.WaitForExit()
                                         Catch
                                         End Try
                                         cancellation.Token.ThrowIfCancellationRequested()
                                         ShowStatus("环境检查耗时较长，模型列表仍在加载…", False)
                                         Return
                                     End If
                                     cancellation.Token.ThrowIfCancellationRequested()
                                     Dim stdout = stdoutTask.GetAwaiter().GetResult()
                                     Dim stderr = stderrTask.GetAwaiter().GetResult()
                                     Dim lines = (stdout & Environment.NewLine & stderr).Split(
                                         {Convert.ToChar(13), Convert.ToChar(10)}, StringSplitOptions.RemoveEmptyEntries)
                                     Dim ok = p.ExitCode = 0
                                     ' --check 的最终汇总行也会提到“[缺失]”，不能把它本身当作缺失项。
                                     ' 模型库、补帧库和设备专用 TensorRT Engine 属于可选运行资源，不阻断插件启动。
                                     Dim missingLines = lines.Where(Function(l) l.TrimStart().StartsWith("[缺失]", StringComparison.Ordinal)).ToList()
                                     Dim infrastructureMissing = missingLines.FirstOrDefault(
                                         Function(l)
                                             Dim normalized = l.Trim().ToLowerInvariant()
                                             Return Not normalized.Contains("模型库") AndAlso
                                                 Not normalized.Contains("补帧模型库") AndAlso
                                                 Not normalized.Contains("tensorrt engine") AndAlso
                                                 Not normalized.Contains("gpu") AndAlso
                                                 Not normalized.Contains("cuda")
                                         End Function)
                                     Dim text As String
                                     Dim isError As Boolean
                                     If ok Then
                                         text = "环境检测通过：基础组件与模型库就绪"
                                         isError = False
                                     ElseIf Not String.IsNullOrWhiteSpace(infrastructureMissing) Then
                                         text = "环境检测未通过：" & infrastructureMissing.Trim()
                                         isError = True
                                     Else
                                         ' 启动时模型目录可能仍由宿主/下载器准备中；这不是基础环境故障。
                                         text = "基础环境已就绪，模型列表仍在加载…"
                                         isError = False
                                     End If
                                     Try
                                         Me.BeginInvoke(New Action(Sub() ShowStatus(text, isError)))
                                     Catch
                                     End Try
                                 End Using
                              End Using
                          Catch ex As OperationCanceledException
                          Catch
                          End Try
                          SyncLock _environmentCheckSync
                              If Object.ReferenceEquals(_environmentCheckCancellation, cancellation) Then
                                  _environmentCheckCancellation = Nothing
                                  _environmentCheckTask = Nothing
                                  _environmentCheckCompleted = True
                              End If
                          End SyncLock
                          cancellation.Dispose()
                       End Sub)
            SyncLock _environmentCheckSync
                If Object.ReferenceEquals(_environmentCheckCancellation, cancellation) Then
                    _environmentCheckTask = checkTask
                End If
            End SyncLock
        End Sub

        ''' <summary>只停止插件自身的启动自检；真实视频任务仍由后端更新器单独拦截。</summary>
        Private Function StopEnvironmentCheck(timeoutMilliseconds As Integer) As Boolean
            Dim cancellation As System.Threading.CancellationTokenSource
            Dim checkTask As Task
            SyncLock _environmentCheckSync
                cancellation = _environmentCheckCancellation
                checkTask = _environmentCheckTask
            End SyncLock
            If cancellation Is Nothing Then Return True

            Try
                cancellation.Cancel()
            Catch ex As ObjectDisposedException
                Return True
            End Try
            If checkTask Is Nothing OrElse checkTask.IsCompleted Then Return True
            If timeoutMilliseconds <= 0 Then Return False
            Try
                Return checkTask.Wait(timeoutMilliseconds)
            Catch ex As AggregateException
                Return ex.InnerExceptions.All(Function(inner) TypeOf inner Is OperationCanceledException)
            End Try
        End Function

        ' ────────────────────────── UI ──────────────────────────

        Private Shared Function CreateTextLabel(text As String, fontSize As Single, style As FontStyle,
                                                 color As Color) As LakeTextLabel
            Return New LakeTextLabel() With {
                .Text = text, .ForeColor = color, .BackColor = Color.Transparent,
                .Font = New Font("Microsoft YaHei UI", fontSize, style),
                .TextAlign = ContentAlignment.MiddleLeft, .AutoSize = False
            }
        End Function

        Private Shared Function CreateOfficialSectionHeading(title As String, description As String) As HtmlColorLabel
            Dim headingText = $"<span style=""font-size:13; color:Silver"">{EscapeHtml(title)}</span>"
            If Not String.IsNullOrWhiteSpace(description) Then
                headingText &= "   " & EscapeHtml(TrimDescriptionPeriod(description))
            End If
            Return New HtmlColorLabel With {
                .Dock = DockStyle.Fill,
                .Margin = Padding.Empty,
                .Padding = Padding.Empty,
                .BackColor = Color.Transparent,
                .BackColor1 = Color.Transparent,
                .BorderSize = 0,
                .ForeColor = UiTextMuted,
                .Text = headingText,
                .TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft,
                .AutoSize = False
            }
        End Function

        Private Shared Function CreateOfficialField(caption As String, editor As Control,
                                                      Optional rightMargin As Integer = UiColumnGap) As Control
            Dim layout As New DpiLayoutPanel With {
                .Margin = New Padding(0, 0, rightMargin, 0),
                .Padding = Padding.Empty,
                .BackColor = Color.Transparent,
                .BackColor1 = Color.Transparent,
                .BorderSize = 0
            }
            Dim label As LakeTextLabel = CreateTextLabel(caption, 9.0F, FontStyle.Regular, UiTextMuted)
            label.Dock = DockStyle.None
            label.Margin = New Padding(2, 0, 2, 0)
            label.TextAlign = ContentAlignment.BottomLeft
            editor.Dock = DockStyle.None
            editor.AutoSize = False
            editor.MinimumSize = New Size(0, UiControlHeight)
            editor.Margin = Padding.Empty
            layout.Controls.Add(label)
            layout.Controls.Add(editor)
            Dim arrange =
                Sub()
                    Dim width = DirectCast(layout, Control).ClientSize.Width
                    DirectCast(label, Control).SetBounds(layout.ScaleX(2), 0, Math.Max(0, width - layout.ScaleX(4)), layout.ScaleY(UiFieldCaptionHeight))
                    editor.SetBounds(0, layout.ScaleY(UiFieldEditorTop), width, layout.ScaleY(UiControlHeight))
                End Sub
            AddHandler layout.Layout, Sub(sender, e) arrange()
            arrange()
            Return layout
        End Function

        Private Shared Function CreateOfficialCaption(text As String, Optional color As Color = Nothing) As LakeTextLabel
            Dim actualColor = If(color = Nothing, UiTextMuted, color)
            Dim label = CreateTextLabel(text, 9.0F, FontStyle.Regular, actualColor)
            label.Dock = DockStyle.Fill
            label.Margin = Padding.Empty
            Return label
        End Function

        Private Shared Sub ConfigurePrimaryButton(button As ModernButton)
            button.Font = New Font("Microsoft YaHei UI", 10.0F, FontStyle.Regular)
            button.ForeColor = UiText
            button.BorderRadius = UiCornerRadius
            button.BorderSize = 0
            button.BorderColor = Color.Transparent
            button.HoverBorderColor = Color.Transparent
            button.PressedBorderColor = Color.Transparent
            button.BackColor1 = Color.FromArgb(80, UiAccent)
            button.BackColor2 = Color.FromArgb(80, UiAccent)
            button.HoverBackColor1 = UiAccentHover
            button.HoverBackColor2 = UiAccentHover
            button.PressedBackColor1 = UiAccentPressed
            button.PressedBackColor2 = UiAccentPressed
        End Sub

        ''' <summary>保存组合处理顺序；默认画质优先（先超分，再补帧）。</summary>
        Private Sub OnProcessOrderSelected(sender As Object, e As EventArgs)
            If _syncingProcessOrder Then Return
            Dim order = ProcessOrderValue(_cmbProcessOrder.SelectedItem)
            _config.ProcessOrder = order
            _config.Save()
            UpdateProcessOrderState()
            ShowStatus(If(order = "interp-first",
                "速度/算力优先：先补帧，再超分。",
                "画质优先：先超分，再补帧。"), False)
        End Sub

        Private Shared Function ProcessOrderValue(item As Object) As String
            Dim text = If(item Is Nothing, "", item.ToString())
            Return If(text.Contains("先补帧", StringComparison.Ordinal), "interp-first", "upscale-first")
        End Function

        Private Shared Sub ConfigureSecondaryButton(button As ModernButton)
            button.Font = New Font("Microsoft YaHei UI", 10.0F, FontStyle.Regular)
            button.ForeColor = UiText
            button.BorderRadius = UiCornerRadius
            button.BorderSize = 0
            button.BorderColor = Color.Transparent
            button.HoverBorderColor = Color.Transparent
            button.PressedBorderColor = Color.Transparent
            button.BackColor1 = UiSurfaceRaised
            button.BackColor2 = UiSurfaceRaised
            button.HoverBackColor1 = UiSurfaceHover
            button.HoverBackColor2 = UiSurfaceHover
            button.PressedBackColor1 = Color.FromArgb(80, 220, 220, 220)
            button.PressedBackColor2 = Color.FromArgb(80, 220, 220, 220)
        End Sub

        ''' <summary>插件确认提示统一使用 LakeUI 5.1 消息框；系统文件选择器仍保留原生对话框。</summary>
        Friend Shared Function ShowLakeConfirm(owner As IWin32Window, prompt As String, title As String,
                                                Optional defaultYes As Boolean = False) As Boolean
            Dim buttons As New List(Of ExMsgBoxModule.ExMsgBoxButton)()
            If defaultYes Then
                buttons.Add(New ExMsgBoxModule.ExMsgBoxButton("是", True))
                buttons.Add(New ExMsgBoxModule.ExMsgBoxButton("否", False))
            Else
                buttons.Add(New ExMsgBoxModule.ExMsgBoxButton("否", False))
                buttons.Add(New ExMsgBoxModule.ExMsgBoxButton("是", True))
            End If
            Dim result = ExMsgBoxModule.ExMsgBox(prompt, buttons, title, 0, owner)
            Return result = If(defaultYes, 0, 1)
        End Function

        Friend Shared Sub ShowLakeInfo(owner As IWin32Window, prompt As String, title As String)
            Dim buttons As New List(Of ExMsgBoxModule.ExMsgBoxButton) From {
                New ExMsgBoxModule.ExMsgBoxButton("确定", True)
            }
            ExMsgBoxModule.ExMsgBox(prompt, buttons, title, 0, owner)
        End Sub

        Private Shared Sub ConfigureCombo(combo As ModernComboBox)
            ' 统一紧凑高度，保留字体与箭头的可读空间；下拉列表仍使用宿主 Overlay 模式。
            combo.AutoSize = False
            combo.MinimumSize = New Size(0, UiControlHeight)
            combo.Dock = DockStyle.Fill
            combo.DropDownMode = ModernComboBox.DropDownDisplayMode.Overlay
            combo.Font = New Font("Microsoft YaHei UI", 10.0F)
            combo.ForeColor = UiText
            combo.WaterTextForeColor = UiTextMuted
            ' 组合框右侧由 LakeUI 固定保留箭头区域；缩小左右内边距，避免窄列中
            ' 选项文本在箭头前被截断，同时仍保留足够的视觉留白。
            combo.Padding = New Padding(6, 0, 6, 0)
            combo.BackColor1 = UiSurfaceRaised
            combo.BackColor2 = UiSurfaceRaised
            combo.HoverBackColor1 = UiSurfaceHover
            combo.HoverBackColor2 = UiSurfaceHover
            combo.PressedBackColor1 = Color.FromArgb(80, 220, 220, 220)
            combo.PressedBackColor2 = Color.FromArgb(80, 220, 220, 220)
            combo.BorderColor = Color.Transparent
            combo.BorderColorFocus = Color.FromArgb(80, 220, 220, 220)
            combo.HoverBorderColor = Color.Transparent
            combo.ArrowColor = UiTextMuted
            combo.HoverArrowColor = UiText
            combo.BorderRadius = UiCornerRadius
            combo.BorderSize = 0
            ' 与 3FUI 的选项型下拉框一致：只能选择既有项目，不能自由修改文本。
            combo.Editable = False
            combo.MaxDropDownItems = 12
            combo.DropDownBackColor = Color.FromArgb(48, 48, 48)
            combo.DropDownBorderColor = Color.Transparent
            combo.DropDownHoverColor = UiSurfaceHover
            combo.DropDownSelectedColor = Color.FromArgb(80, UiAccent)
            combo.DropDownSelectedForeColor = UiText
            combo.DropDownScrollBarColor = UiAccent
            combo.DropDownScrollBarTrackColor = Color.Transparent
        End Sub

        ''' <summary>配置 RTX HDR 数字控件：整数、可编辑，并保留 LakeUI 统一外观。</summary>
        Private Shared Sub ConfigureRtxHdrNumeric(control As ModernNumericUpDown,
                                                   minimum As Integer, maximum As Integer,
                                                   value As Integer, increment As Integer)
            ' LakeUI 文本内核会在 Value/DecimalPlaces 设置时按当时的控件宽度计算横向滚动偏移。
            ' 数字框尚未加入工作台时可能仍是很窄的默认尺寸；四位最大亮度会因此缓存偏移，
            ' 后续布局变宽后左对齐不会自动清零，导致启动时首位被裁掉（1000 显示为 000）。
            ' 先给控件一个足够容纳初始值的临时宽度，再设置文本相关属性，Dock=Fill 后仍使用最终布局宽度。
            control.AutoSize = False
            control.Font = New Font("Microsoft YaHei UI", 10.0F)
            control.Size = New Size(320, UiControlHeight)
            control.MinimumSize = New Size(0, UiControlHeight)
            control.Minimum = CDec(minimum)
            control.Maximum = CDec(maximum)
            control.Value = CDec(Math.Max(minimum, Math.Min(maximum, value)))
            control.Increment = CDec(increment)
            control.DecimalPlaces = 0
            control.Editable = True
            control.Dock = DockStyle.Fill
            ' 隐藏默认上下按钮并取消右侧预留，避免按钮覆盖最后几位数值；文本两侧保留明确内边距。
            control.ButtonAreaWidth = 1
            control.DividerSize = 0
            control.ButtonBackColor1 = Color.Transparent
            control.ButtonBackColor2 = Color.Transparent
            control.HoverButtonBackColor1 = Color.Transparent
            control.HoverButtonBackColor2 = Color.Transparent
            control.PressedButtonBackColor1 = Color.Transparent
            control.PressedButtonBackColor2 = Color.Transparent
            control.ArrowColor = Color.Transparent
            control.HoverArrowColor = Color.Transparent
            control.PressedArrowColor = Color.Transparent
            control.Padding = New Padding(10, 0, 10, 0)
            control.TextAlign = ModernNumericUpDown.TextAlignMode.Left
            control.BackColor1 = UiSurfaceRaised
            control.ForeColor = UiText
            control.BorderColor = Color.Transparent
            control.BorderSize = 0
            control.BorderRadius = UiCornerRadius
        End Sub

        Private Shared Sub ConfigureModelSelector(combo As ModernComboBox)
            ConfigureCombo(combo)
            ' 模型框的 DropDownOpened 会立即关闭 LakeUI 原生列表并打开自定义模型菜单。
            ' LakeUI 默认的 300ms Overlay 关闭动画会把当前模型项短暂绘制在锚点上，
            ' 因此这里关闭原生动画，避免自定义菜单出现前闪出一层浅灰蓝色模型框。
            combo.DropDownAnimationDuration = 0
        End Sub

        Private Sub OnInterpBackendSelected(sender As Object, e As EventArgs)
            If _syncingInterpBackend Then Return
            Dim backend = InterpBackendValue(_cmbInterpBackend.SelectedItem)
            If backend = _config.InterpBackend Then Return
            _config.InterpBackend = backend
            _config.InterpModel = ""
            _config.Save()
            RefreshInterpModels()
            UpdateAdvancedControlState()
            Dim backendText = If(backend = "tensorrt",
                "TensorRT（RIFE 权重自动构建 Engine）",
                If(backend = "cuda", "CUDA（PyTorch 权重）", "NCNN（Vulkan，8bit兼容）"))
            ShowStatus("补帧后端：" & backendText, backend = "ncnn")
        End Sub

        Private Sub OnDynamicOpticalFlowSelected(sender As Object, e As EventArgs)
            If _syncingDynamicOpticalFlow Then Return
            _config.InterpDynamicScaledOpticalFlow = DynamicOpticalFlowValue(_cmbDynamicOpticalFlow.SelectedItem)
            _config.Save()
            UpdateAdvancedControlState()
        End Sub

        Private Sub OnSceneThresholdSelected(sender As Object, e As EventArgs)
            If _syncingSceneThreshold Then Return
            Dim value = SceneThresholdValue(_cmbSceneThreshold.SelectedItem)
            If value <= 0 Then Return
            _config.SceneDetectThreshold = value
            _config.Save()
        End Sub

        Private Sub OnTileSizeSelected(sender As Object, e As EventArgs)
            If _syncingTileSize Then Return
            _config.UpscaleTileSize = TileSizeValue(_cmbTileSize.SelectedItem)
            _config.Save()
            UpdateAdvancedControlState()
        End Sub

        Private Shared Function CreateWorkbenchSectionHeading(title As String, description As String) As HtmlColorLabel
            Return New HtmlColorLabel With {
                .AutoSize = False,
                .Dock = DockStyle.Top,
                .Height = LakeParameterFormStandard.SectionHeight,
                .Margin = New Padding(2),
                .Padding = New Padding(0, LakeParameterFormStandard.SectionTopPadding, 0, 0),
                .BackColor = Color.Transparent,
                .BackColor1 = Color.Transparent,
                .BorderSize = 0,
                .ForeColor = Color.FromArgb(120, 255, 255, 255),
                .TextAlign = HtmlColorLabel.TextAlignEnum.TopLeft,
                .Text = $"<span style=""font-size:13; color:Silver"">{EscapeHtml(title)}</span>" &
                        If(String.IsNullOrWhiteSpace(description), "",
                           "   <span style=""color:#B1BCCA"">" &
                           EscapeHtml(TrimDescriptionPeriod(description)) & "</span>")
            }
        End Function

        Private Shared Function TrimDescriptionPeriod(text As String) As String
            If String.IsNullOrEmpty(text) Then Return ""
            Return text.TrimEnd("。"c)
        End Function

        ''' <summary>每页首组标题从内容顶端开始，不再沿用后续分组的 20 DIP 顶部留白。</summary>
        Private Shared Function CreateWorkbenchLeadHeading(title As String, description As String) As HtmlColorLabel
            Dim heading = CreateWorkbenchSectionHeading(title, description)
            heading.Height = LakeParameterFormStandard.PageLeadHeight
            heading.Padding = Padding.Empty
            Return heading
        End Function

        Private Shared Function CreateWorkbenchHint(text As String) As HtmlColorLabel
            Return New HtmlColorLabel With {
                .AutoSize = False,
                .Dock = DockStyle.None,
                .Margin = Padding.Empty,
                .Padding = New Padding(10, 0, 0, 0),
                .Font = New Font("Microsoft YaHei UI", 9.0F),
                .BackColor = Color.Transparent,
                .BackColor1 = Color.Transparent,
                .BorderSize = 0,
                .ForeColor = Color.FromArgb(120, 255, 255, 255),
                .TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft,
                .Text = text
            }
        End Function

        Private Shared Sub AddWorkbenchStack(page As ModernPanel, ParamArray blocks As Control())
            If page Is Nothing OrElse blocks Is Nothing Then Return
            page.SuspendLayout()
            Try
                For index = blocks.Length - 1 To 0 Step -1
                    Dim block = blocks(index)
                    If block Is Nothing Then Continue For
                    block.Dock = DockStyle.Top
                    page.Controls.Add(block)
                Next
            Finally
                page.ResumeLayout(True)
            End Try
        End Sub

        Private Shared Sub StabilizeWorkbenchRow(row As ModernHorizontalPanel)
            If row Is Nothing Then Return
            Dim apply =
                Sub()
                    Dim desired = CInt(Math.Round(WorkbenchRowHeight * CDbl(row.LayoutScale.Height)))
                    ' LakeUI 5.606 的 Height 使用逻辑单位，已换算的像素要交给 WinForms。
                    Dim pixels As Control = row
                    If pixels.Height <> desired Then pixels.Height = desired
                End Sub
            AddHandler row.SizeChanged, Sub(sender, e) apply()
            AddHandler row.DpiChangedAfterParent, Sub(sender, e) apply()
            AddHandler row.ParentChanged, Sub(sender, e) apply()
            apply()
        End Sub

        Private Shared Function CreateWorkbenchFieldRow(editor As Control, hintControl As HtmlColorLabel,
                                                       hintText As String,
                                                       Optional editorWidth As Integer = WorkbenchEditorWidth) As ModernHorizontalPanel
            ' 3FUI 的说明文字紧跟控件单元格，只靠 2 DIP Margin 与 10 DIP Padding 留白。
            Dim row As New ModernHorizontalPanel(CSng(editorWidth), 0.0F, -1.0F) With {
                .Dock = DockStyle.Top,
                .Height = WorkbenchRowHeight,
                .Margin = Padding.Empty,
                .Padding = Padding.Empty,
                .ContentTop = WorkbenchFieldTop
            }
            editor.AutoSize = False
            editor.Dock = DockStyle.None
            editor.MinimumSize = New Size(0, WorkbenchControlHeight)
            editor.Margin = Padding.Empty
            If hintControl Is Nothing Then
                hintControl = CreateWorkbenchHint(hintText)
            Else
                hintControl.Text = hintText
            End If
            hintControl.AutoSize = False
            hintControl.Dock = DockStyle.None
            hintControl.Margin = New Padding(2, 0, 0, 0)
            hintControl.Padding = New Padding(10, 0, 0, 0)
            hintControl.TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft
            row.AddColumn(editor, 0)
            row.AddColumn(hintControl, 2)
            StabilizeWorkbenchRow(row)
            Return row
        End Function

        Private Shared Function CreateWorkbenchFullWidthRow(editor As Control) As ModernHorizontalPanel
            Dim row As New ModernHorizontalPanel(-1.0F) With {
                .Dock = DockStyle.Top,
                .Height = WorkbenchRowHeight,
                .Margin = Padding.Empty,
                .Padding = Padding.Empty,
                .ContentTop = WorkbenchFieldTop
            }
            editor.AutoSize = False
            editor.Dock = DockStyle.None
            editor.MinimumSize = New Size(0, WorkbenchControlHeight)
            editor.Margin = Padding.Empty
            row.AddColumn(editor, 0)
            StabilizeWorkbenchRow(row)
            Return row
        End Function

        ''' <summary>
        ''' 非工作台模块共用 42 DIP 字段/操作行。内容从 10 DIP 开始，
        ''' 32 DIP 编辑器与 28 DIP 动作按钮都在同一垂直基线上对齐。
        ''' </summary>
        Private Shared Function CreateModuleRow(ParamArray columns As Single()) As ModernHorizontalPanel
            Dim row As New ModernHorizontalPanel(columns) With {
                .Dock = DockStyle.Top,
                .Height = LakeParameterFormStandard.FieldRowHeight,
                .Margin = Padding.Empty,
                .Padding = Padding.Empty,
                .ContentTop = LakeParameterFormStandard.FieldTop
            }
            StabilizeWorkbenchRow(row)
            Return row
        End Function

        Private Shared Sub ConfigureWorkbenchCombo(combo As ModernComboBox, prefix As String,
                                                   tone As LakeParameterTone)
            ConfigureCombo(combo)
            ConfigureWorkbenchComboStyle(combo, prefix, LakeParameterFormStandard.ToneColor(tone))
        End Sub

        Private Shared Sub ConfigureWorkbenchModelSelector(combo As ModernComboBox, prefix As String,
                                                           tone As LakeParameterTone)
            ConfigureModelSelector(combo)
            ConfigureWorkbenchComboStyle(combo, prefix, LakeParameterFormStandard.ToneColor(tone))
            combo.DropDownAnimationDuration = 0
        End Sub

        Private Shared Sub ConfigureWorkbenchComboStyle(combo As ModernComboBox, prefix As String,
                                                        prefixColor As Color)
            combo.PrefixText = prefix
            combo.PrefixForeColor = prefixColor
            combo.PrefixGap = 10
            combo.Padding = New Padding(10, 0, 10, 0)
            combo.BackColor1 = Color.FromArgb(40, 220, 220, 220)
            combo.BackColor2 = Color.FromArgb(40, 220, 220, 220)
            combo.HoverBackColor1 = Color.FromArgb(60, 220, 220, 220)
            combo.HoverBackColor2 = Color.FromArgb(60, 220, 220, 220)
            combo.PressedBackColor1 = Color.FromArgb(80, 220, 220, 220)
            combo.PressedBackColor2 = Color.FromArgb(80, 220, 220, 220)
            combo.BorderSize = 0
            combo.BorderColorFocus = Color.FromArgb(80, 220, 220, 220)
            combo.DropDownMode = ModernComboBox.DropDownDisplayMode.Overlay
            combo.DropDownPadding = New Padding(10)
            combo.DropDownBackdropMode = PopupBackdropMode.Auto
            combo.DropDownBackdropBlurRadius = 30
            combo.DropDownBackdropBlurPasses = 2
            combo.DropDownHoverColor = Color.FromArgb(20, 220, 220, 220)
            combo.DropDownSelectedColor = Color.FromArgb(40, 220, 220, 220)
            combo.DropDownSelectedForeColor = Color.White
            combo.WaterTextForeColor = Color.FromArgb(120, 255, 255, 255)
            combo.ToolTipPadding = New Padding(15)
        End Sub

        Private Shared Function CreateWorkbenchValueBox(valueControl As Control) As ModernPanel
            Dim box As New ModernPanel With {
                .Dock = DockStyle.None,
                .Margin = Padding.Empty,
                .Padding = New Padding(10, 0, 10, 0),
                .BackColor = Color.Transparent,
                .BackColor1 = Color.FromArgb(40, 220, 220, 220),
                .BorderColor = Color.Transparent,
                .BorderSize = 0,
                .BorderRadius = 10
            }
            valueControl.Dock = DockStyle.Fill
            valueControl.Margin = Padding.Empty
            box.Controls.Add(valueControl)
            Dim label = TryCast(valueControl, HtmlColorLabel)
            If label IsNot Nothing Then label.BackgroundSource = box
            Return box
        End Function

        Private Shared Sub ConfigureWorkbenchPage(page As ModernPanel)
            If page Is Nothing Then Return
            page.Dock = DockStyle.Fill
            page.BackColor = Color.Transparent
            page.BackColor1 = Color.Transparent
            page.BorderColor = Color.Transparent
            page.BorderSize = 0
            page.Padding = New Padding(LakeParameterFormStandard.PagePadding,
                LakeParameterFormStandard.PageTopInset,
                LakeParameterFormStandard.PagePadding,
                LakeParameterFormStandard.PagePadding)
            page.AutoScroll = False
            page.LayoutMode = ModernPanel.LayoutModeEnum.Absolute
            page.ScrollBarMode = ModernPanel.ScrollMode.None
            page.ScrollBarWidth = 8
            page.ScrollBarTrackColor = Color.Transparent
            page.ScrollBarThumbColor = Color.Transparent
            page.ScrollBarThumbHoverColor = Color.Transparent
        End Sub

        Private Shared Function CreateWorkbenchModeRow(title As String, description As String,
                                                       switchControl As LakeUI.BooleanSwitch,
                                                       stateControl As Control,
                                                       Optional halfSwitch As LakeUI.BooleanSwitch = Nothing,
                                                       Optional stateWidth As Single = 112.0F,
                                                       Optional trailingSwitch As LakeUI.BooleanSwitch = Nothing,
                                                       Optional trailingLabel As HtmlColorLabel = Nothing) As Control
            Dim row = DirectCast(BuildOfficialModeHeader(title, description, switchControl, stateControl,
                                                        halfSwitch, stateWidth, trailingSwitch, trailingLabel), ModernHorizontalPanel)
            row.Dock = DockStyle.Top
            row.Height = WorkbenchRowHeight
            row.Margin = Padding.Empty
            row.Padding = Padding.Empty
            row.ContentTop = WorkbenchFieldTop
            StabilizeWorkbenchRow(row)
            Return row
        End Function

        Private Sub BuildOfficialWorkbenchPages()
            BuildUpscaleSettingsPage()
            BuildInterpolationSettingsPage()
            BuildHdrSettingsPage()
            UpdateModeStateLabels()
            UpdateAdvancedControlState()
        End Sub

        Private Sub BuildUpscaleSettingsPage()
            ConfigureWorkbenchPage(_pageUpscale)
            ConfigureDpiSwitch(_switchUpscale)
            ConfigureDpiSwitch(_switchUpscaleHalf)
            _switchUpscale.Checked = _config.UpscaleEnabled
            _switchUpscaleHalf.Checked = _config.UpscaleHalfPrecision
            _switchUpscale.Enabled = _config.Enabled
            AddHandler _switchUpscale.CheckedChanged, AddressOf OnUpscaleSwitchChanged
            AddHandler _switchUpscaleHalf.CheckedChanged, AddressOf OnUpscaleHalfSwitchChanged
            Dim modeRow = CreateWorkbenchModeRow(
                "视频超分", "可独立于补帧开启", _switchUpscale, _lblSwitch, _switchUpscaleHalf)

            _cmbBackend.WaterText = "选择推理方式…"
            ConfigureWorkbenchCombo(_cmbBackend, "推理后端", LakeParameterTone.Inference)
            ' 参考页的控件只显示稳定短名，后端说明由分组标题和背板提示承载。
            _cmbBackend.Items.Add("NCNN")
            _cmbBackend.Items.Add("CUDA")
            _cmbBackend.Items.Add("TensorRT")
            _cmbBackend.Items.Add("ONNX Runtime")
            _cmbBackend.Items.Add("FlashVSR")
            _cmbBackend.Items.Add("BasicVSR++")
            _cmbBackend.Items.Add("RTX VSR")
            AddHandler _cmbBackend.SelectedIndexChanged, AddressOf OnBackendSelected
            Dim backendRow = CreateWorkbenchFieldRow(
                _cmbBackend, Nothing, "默认 NCNN")

            _cmbModel.WaterText = "选择放大模型…"
            ConfigureWorkbenchModelSelector(_cmbModel, "放大模型", LakeParameterTone.Inference)
            AddHandler _cmbModel.DropDownOpened, AddressOf OnModelDropDownOpened
            AddHandler _cmbModel.Click, AddressOf OnModelComboClicked
            AddHandler _cmbModel.SelectedIndexChanged, AddressOf OnModelSelected
            _upscaleModelField = CreateWorkbenchFieldRow(
                _cmbModel, Nothing, "悬停可查看完整模型标识")

            _cmbTileSize.WaterText = "RVE 默认（0）"
            ConfigureWorkbenchCombo(_cmbTileSize, "分块尺寸", LakeParameterTone.Transform)
            _cmbTileSize.Items.Add("RVE 默认（0）")
            _cmbTileSize.Items.Add("128 px")
            _cmbTileSize.Items.Add("256 px")
            _cmbTileSize.Items.Add("384 px")
            _cmbTileSize.Items.Add("512 px")
            _cmbTileSize.Items.Add("768 px")
            _cmbTileSize.Items.Add("1024 px")
            AddHandler _cmbTileSize.SelectedIndexChanged, AddressOf OnTileSizeSelected
            _upscaleTileField = CreateWorkbenchFieldRow(
                _cmbTileSize, Nothing, "越小越省显存")

            ConfigureOutputScaleCombo(_cmbOutputScale)
            ConfigureWorkbenchComboStyle(
                _cmbOutputScale, "输出倍率", LakeParameterFormStandard.ToneColor(LakeParameterTone.Transform))
            _outputScaleHint = CreateOfficialCaption("原生推理倍率", UiTextSecondary)
            _outputScaleField = CreateWorkbenchFieldRow(_cmbOutputScale, _outputScaleHint, "原生推理倍率")

            _cmbRtxTarget.WaterText = "选择目标分辨率…"
            ConfigureWorkbenchCombo(_cmbRtxTarget, "RTX 规格", LakeParameterTone.Hdr)
            For Each target In New String() {"1x 原尺寸", "1.5x", "2x", "3x", "4x", "1080p", "1440p", "2160p", "4320p"}
                _cmbRtxTarget.Items.Add(target)
            Next
            AddHandler _cmbRtxTarget.SelectedIndexChanged, AddressOf OnRtxTargetSelected
            _rtxTargetField = CreateWorkbenchFieldRow(
                _cmbRtxTarget, Nothing, "仅 RTX VSR 生效")

            _cmbRtxQuality.WaterText = "质量 3"
            ConfigureWorkbenchCombo(_cmbRtxQuality, "RTX 质量", LakeParameterTone.Hdr)
            For quality = 1 To 4 : _cmbRtxQuality.Items.Add("质量 " & quality) : Next
            AddHandler _cmbRtxQuality.SelectedIndexChanged, AddressOf OnRtxQualitySelected
            _rtxQualityField = CreateWorkbenchFieldRow(
                _cmbRtxQuality, Nothing, "越高越慢")

            _rtxSectionHeading = CreateWorkbenchSectionHeading(
                "RTX VSR", "仅在推理后端选择 RTX VSR 时生效")
            AddWorkbenchStack(_pageUpscale,
                CreateWorkbenchLeadHeading(
                    "超分引擎", "模型按后端过滤；输出倍率与 RTX VSR 在下方设置"),
                modeRow,
                backendRow,
                _upscaleModelField,
                CreateWorkbenchSectionHeading("输出与显存", "分块影响显存占用，输出倍率决定最终画面尺寸"),
                _upscaleTileField,
                _outputScaleField,
                _rtxSectionHeading,
                _rtxTargetField,
                _rtxQualityField)
        End Sub

        Private Sub BuildInterpolationSettingsPage()
            ConfigureWorkbenchPage(_pageInterpolation)
            ConfigureDpiSwitch(_switchInterp)
            ConfigureDpiSwitch(_switchInterpHalf)
            _switchInterpHalf.Checked = _config.InterpHalfPrecision
            If String.Equals(_config.Backend, "basicvsrpp", StringComparison.OrdinalIgnoreCase) AndAlso
               _config.UpscaleEnabled AndAlso _config.InterpEnabled Then
                _config.InterpEnabled = False
                _config.InterpModel = ""
            End If
            SyncInterpSwitchFromConfig()
            AddHandler _switchInterp.CheckedChanged, AddressOf OnInterpSwitchChanged
            AddHandler _switchInterpHalf.CheckedChanged, AddressOf OnInterpHalfSwitchChanged
            Dim modeRow = CreateWorkbenchModeRow(
                "运动补帧", "可独立于超分开启", _switchInterp, _lblSwitchInterp, _switchInterpHalf)

            _cmbInterpBackend.WaterText = "选择后端…"
            ConfigureWorkbenchCombo(_cmbInterpBackend, "补帧后端", LakeParameterTone.Temporal)
            _cmbInterpBackend.Items.Add("CUDA")
            _cmbInterpBackend.Items.Add("TensorRT")
            _cmbInterpBackend.Items.Add("NCNN（8bit 兼容）")
            AddHandler _cmbInterpBackend.SelectedIndexChanged, AddressOf OnInterpBackendSelected
            Dim backendRow = CreateWorkbenchFieldRow(
                _cmbInterpBackend, Nothing, "自动构建 RIFE Engine")

            _cmbInterp.WaterText = "选择补帧模型…"
            ConfigureWorkbenchModelSelector(_cmbInterp, "补帧模型", LakeParameterTone.Temporal)
            AddHandler _cmbInterp.DropDownOpened, AddressOf OnInterpDropDownOpened
            AddHandler _cmbInterp.Click, AddressOf OnInterpComboClicked
            AddHandler _cmbInterp.SelectedIndexChanged, AddressOf OnInterpModelSelected
            Dim modelRow = CreateWorkbenchFieldRow(
                _cmbInterp, Nothing, "RIFE / GMFSS / GIMM")

            _cmbFactor.WaterText = "选择倍率…"
            ConfigureWorkbenchCombo(_cmbFactor, "补帧倍率", LakeParameterTone.Temporal)
            _cmbFactor.Items.Add("2 倍")
            _cmbFactor.Items.Add("3 倍")
            _cmbFactor.Items.Add("4 倍")
            _cmbFactor.Items.Add("8 倍")
            AddHandler _cmbFactor.SelectedIndexChanged, AddressOf OnFactorSelected
            Dim factorRow = CreateWorkbenchFieldRow(
                _cmbFactor, Nothing, "2 / 3 / 4 / 8 倍")

            _cmbSceneThreshold.WaterText = "标准 4.0"
            ConfigureWorkbenchCombo(_cmbSceneThreshold, "转场阈值", LakeParameterTone.Temporal)
            _cmbSceneThreshold.Items.Add("敏感 1.0")
            _cmbSceneThreshold.Items.Add("较敏感 2.0")
            _cmbSceneThreshold.Items.Add("官方默认 3.5")
            _cmbSceneThreshold.Items.Add("标准 4.0")
            _cmbSceneThreshold.Items.Add("宽松 6.0")
            _cmbSceneThreshold.Items.Add("很宽松 8.0")
            _cmbSceneThreshold.Items.Add("极宽松 10.0")
            AddHandler _cmbSceneThreshold.SelectedIndexChanged, AddressOf OnSceneThresholdSelected
            Dim thresholdRow = CreateWorkbenchFieldRow(
                _cmbSceneThreshold, Nothing, "越高越宽松")

            _cmbDynamicOpticalFlow.WaterText = "关闭"
            ConfigureWorkbenchCombo(_cmbDynamicOpticalFlow, "动态光流", LakeParameterTone.Temporal)
            _cmbDynamicOpticalFlow.Items.Add("关闭")
            _cmbDynamicOpticalFlow.Items.Add("开启")
            AddHandler _cmbDynamicOpticalFlow.SelectedIndexChanged, AddressOf OnDynamicOpticalFlowSelected
            Dim flowRow = CreateWorkbenchFieldRow(
                _cmbDynamicOpticalFlow, Nothing, "仅 CUDA 可用")

            _cmbProcessOrder.Items.Add("先超分，再补帧")
            _cmbProcessOrder.Items.Add("先补帧，再超分")
            _cmbProcessOrder.WaterText = "选择组合处理顺序…"
            ConfigureWorkbenchCombo(_cmbProcessOrder, "组合顺序", LakeParameterTone.Transform)
            _cmbProcessOrder.Editable = False
            Dim processOrderIndex = If(String.Equals(_config.ProcessOrder, "interp-first", StringComparison.OrdinalIgnoreCase), 1, 0)
            _cmbProcessOrder.SelectedIndex = -1
            _cmbProcessOrder.SelectedIndex = processOrderIndex
            AddHandler _cmbProcessOrder.SelectedIndexChanged, AddressOf OnProcessOrderSelected
            _lblProcessOrder.AutoSize = False
            _lblProcessOrder.TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft
            Dim orderRow = CreateWorkbenchFieldRow(_cmbProcessOrder, _lblProcessOrder, "当前处理顺序")
            AddWorkbenchStack(_pageInterpolation,
                CreateWorkbenchLeadHeading(
                    "补帧引擎", "补帧后端、模型与倍率；NCNN 为 8bit 兼容"),
                modeRow,
                backendRow,
                modelRow,
                factorRow,
                CreateWorkbenchSectionHeading("场景与组合", "转场阈值、动态光流与超分/补帧执行顺序"),
                thresholdRow,
                flowRow,
                orderRow)
        End Sub

        Private Sub BuildHdrSettingsPage()
            ConfigureWorkbenchPage(_pageHdr)
            ConfigureDpiSwitch(_switchRtxHdr)
            _syncingRtxHdrSwitch = True
            _switchRtxHdr.Checked = _config.RtxHdrEnabled
            _syncingRtxHdrSwitch = False
            _switchRtxHdr.Enabled = _config.Enabled
            AddHandler _switchRtxHdr.CheckedChanged, AddressOf OnRtxHdrSwitchChanged

            ConfigureDpiSwitch(_switchRtxHdrFastMode)
            _syncingRtxHdrFastMode = True
            _switchRtxHdrFastMode.Checked = _config.RtxHdrFastMode
            _syncingRtxHdrFastMode = False
            _switchRtxHdrFastMode.Enabled = _config.Enabled AndAlso _config.RtxHdrEnabled
            AddHandler _switchRtxHdrFastMode.CheckedChanged, AddressOf OnRtxHdrFastModeSwitchChanged
            _lblRtxHdrFastMode.AutoSize = False
            _lblRtxHdrFastMode.Font = New Font("Microsoft YaHei UI", 10.0F, FontStyle.Regular)
            _lblRtxHdrFastMode.ForeColor = LakeParameterFormStandard.ToneColor(LakeParameterTone.Hdr)
            _lblRtxHdrFastMode.InfoIconPosition = HtmlColorLabel.InfoIconPositionEnum.End
            _lblRtxHdrFastMode.InfoIconColor = UiTextSecondary
            _lblRtxHdrFastMode.InfoIconSizeRatio = 0.85F
            _lblRtxHdrFastMode.InfoIconTextGap = 6
            _lblRtxHdrFastMode.ToolTipMaxWidth = 620
            _lblRtxHdrFastMode.ToolTipText =
                "启用后，只有当前输出预设满足下列条件时才会走 NVENC 显存直出：" & Environment.NewLine &
                "1. 输出编码器为 HEVC NVENC 或 AV1 NVENC。" & Environment.NewLine &
                "2. 输出为 10-bit P010，且视频滤镜只包含 hwupload_cuda 与 scale_cuda=format=p010le。" & Environment.NewLine &
                "3. 不包含其他视频滤镜或复杂 filter_complex。" & Environment.NewLine &
                "H.264、x265、SVT-AV1 或条件不满足时会自动回退当前通用帧管道；预设、音轨和字幕参数不会被删除或改写。"
            _lblRtxHdrFastMode.Text = "快速模式"
            Dim modeRow = CreateWorkbenchModeRow(
                "RTX Video HDR", "需要 RTX 20 系及以上显卡", _switchRtxHdr, _lblSwitchRtxHdr,
                stateWidth:=170.0F, trailingSwitch:=_switchRtxHdrFastMode,
                trailingLabel:=_lblRtxHdrFastMode)

            _cmbRtxHdrMode.Items.Add("RTX Video HDR")
            _cmbRtxHdrMode.SelectedIndex = 0
            ConfigureWorkbenchCombo(_cmbRtxHdrMode, "处理方式", LakeParameterTone.Hdr)
            _cmbRtxHdrMode.Enabled = _config.Enabled AndAlso _config.RtxHdrEnabled
            Dim modeFieldRow = CreateWorkbenchFieldRow(
                _cmbRtxHdrMode, Nothing, "当前使用 RTX Video HDR 原生映射")

            ConfigureRtxHdrNumeric(_numRtxHdrContrast, 0, 200, _config.RtxHdrContrast, 1)
            ConfigureRtxHdrNumeric(_numRtxHdrSaturation, 0, 200, _config.RtxHdrSaturation, 1)
            ConfigureRtxHdrNumeric(_numRtxHdrMiddleGray, 10, 100, _config.RtxHdrMiddleGray, 1)
            ConfigureRtxHdrNumeric(_numRtxHdrMaxLuminance, 400, 2000, _config.RtxHdrMaxLuminance, 10)
            AddHandler _numRtxHdrContrast.ValueChanged, AddressOf OnRtxHdrContrastChanged
            AddHandler _numRtxHdrSaturation.ValueChanged, AddressOf OnRtxHdrSaturationChanged
            AddHandler _numRtxHdrMiddleGray.ValueChanged, AddressOf OnRtxHdrMiddleGrayChanged
            AddHandler _numRtxHdrMaxLuminance.ValueChanged, AddressOf OnRtxHdrMaxLuminanceChanged
            Dim contrastRow = CreateWorkbenchFieldRow(
                _numRtxHdrContrast, Nothing,
                "<span style=""color:Violet"">对比度</span>   0–200")
            Dim saturationRow = CreateWorkbenchFieldRow(
                _numRtxHdrSaturation, Nothing,
                "<span style=""color:Violet"">饱和度</span>   0–200")
            Dim middleGrayRow = CreateWorkbenchFieldRow(
                _numRtxHdrMiddleGray, Nothing,
                "<span style=""color:Violet"">中灰度</span>   10–100")
            Dim maxLuminanceRow = CreateWorkbenchFieldRow(
                _numRtxHdrMaxLuminance, Nothing,
                "<span style=""color:Violet"">最大亮度</span>   400–2000 nit")
            AddWorkbenchStack(_pageHdr,
                CreateWorkbenchLeadHeading(
                    "HDR 映射", "RTX Video HDR 开关与画面参数"),
                modeRow,
                modeFieldRow,
                CreateWorkbenchSectionHeading("画面参数", "解析范围和亮度参数会直接改变 HDR 输出观感"),
                contrastRow,
                saturationRow,
                middleGrayRow,
                maxLuminanceRow)
        End Sub
        Private Sub UpdateModeStateLabels()
            Dim programMissing = Not File.Exists(_config.ExePath)
            _lblMaster.Text = If(programMissing,
                "<font color=#F4707A><b>程序缺失</b></font>",
                If(_config.Enabled,
                   "<font color=#3FCD87><b>已启用</b></font>",
                   "<font color=#888888><b>已关闭</b></font>"))
            Dim programTip = If(programMissing,
                "处理程序缺失：" & _config.ExePath,
                "处理程序：" & _config.ExePath)
            _lblMaster.ToolTipText = programTip
            If Not _statusHasTransientMessage Then SetIdleStatus()
            _lblSwitch.Text = If(_config.UpscaleEnabled,
                "<font color=#479CFF><b>已开启</b></font>",
                "<font color=#888888>关闭</font>")
            _lblSwitchInterp.Text = If(_config.InterpEnabled,
                "<font color=#3FCD87><b>已开启</b></font>",
                "<font color=#888888>关闭</font>")
            _lblSwitchRtxHdr.Text = If(_config.RtxHdrEnabled, "RTX Video HDR", "关闭")
            _lblSwitchRtxHdr.ForeColor = If(_config.RtxHdrEnabled,
                Color.FromArgb(212, 169, 255),
                Color.FromArgb(136, 136, 136))
        End Sub

        ''' <summary>后端切换后同步补帧开关的可用状态；只有 BasicVSR++ 不支持组合补帧。</summary>
        Private Sub UpdateInterpSwitchState()
            SyncInterpSwitchFromConfig()
        End Sub

        ''' <summary>集中同步补帧配置、开关外观和状态标签，避免后端切换后出现状态分裂。</summary>
        Private Sub SyncInterpSwitchFromConfig()
            If _switchInterp Is Nothing OrElse _switchInterp.IsDisposed Then
                Return
            End If
            Dim previousSync = _syncingInterpSwitch
            _syncingInterpSwitch = True
            Try
                ' LakeUI 在 Enabled=False 时会停止动画但保留当前进度；同步后端时必须立即落到目标位置，
                ' 否则 Checked=False 可能仍绘制成右侧滑块。
                Dim animationDuration = _switchInterp.AnimationDuration
                _switchInterp.AnimationDuration = 0
                Try
                    _switchInterp.Checked = _config.InterpEnabled
                    _switchInterp.Enabled = _config.Enabled
                Finally
                    _switchInterp.AnimationDuration = animationDuration
                End Try
            Finally
                _syncingInterpSwitch = previousSync
            End Try
            ' LakeUI 的开关由自绘渲染器负责外观；仅写 Checked 在后端切换时可能留下旧的 GPU 绘制帧。
            ' 强制刷新控件，确保视觉状态与配置同步。
            _switchInterp.Invalidate(True)
            _switchInterp.Refresh()
            _switchInterp.Update()
            UpdateModeStateLabels()
        End Sub

        Private Enum BasicVsrConflictResolution
            NoConflict
            Confirmed
            Cancelled
        End Enum

        Private Function ConfirmBasicVsrConflict(prompt As String) As Boolean
            Dim injected = _basicVsrConflictConfirm
            If injected IsNot Nothing Then Return injected(prompt)
            Return ShowLakeConfirm(Me, prompt, "BasicVSR++ 组合限制", defaultYes:=False)
        End Function

        ''' <summary>BasicVSR++ 下开启补帧时，必须由用户确认是否关闭冲突的视频超分。</summary>
        Private Function ResolveBasicVsrInterpConflict(interpolationRequested As Boolean) As BasicVsrConflictResolution
            If Not interpolationRequested OrElse Not _config.UpscaleEnabled OrElse
               Not String.Equals(_config.Backend, "basicvsrpp", StringComparison.OrdinalIgnoreCase) Then
                Return BasicVsrConflictResolution.NoConflict
            End If
            Dim prompt = "BasicVSR++ 不支持视频超分与补帧同时开启。" & Environment.NewLine &
                "要关闭「视频超分」并启用「补帧」吗？"
            If Not ConfirmBasicVsrConflict(prompt) Then Return BasicVsrConflictResolution.Cancelled
            _config.UpscaleEnabled = False
            Dim previousSync = _syncingSwitch
            _syncingSwitch = True
            Try
                _switchUpscale.Checked = False
            Finally
                _syncingSwitch = previousSync
            End Try
            Return BasicVsrConflictResolution.Confirmed
        End Function

        ''' <summary>BasicVSR++ 下开启视频超分时，必须由用户确认是否关闭冲突的补帧。</summary>
        Private Function ResolveBasicVsrUpscaleConflict(upscaleRequested As Boolean) As BasicVsrConflictResolution
            If Not upscaleRequested OrElse Not _config.InterpEnabled OrElse
               Not String.Equals(_config.Backend, "basicvsrpp", StringComparison.OrdinalIgnoreCase) Then
                Return BasicVsrConflictResolution.NoConflict
            End If
            Dim prompt = "BasicVSR++ 不支持视频超分与补帧同时开启。" & Environment.NewLine &
                "要关闭「补帧」并启用「视频超分」吗？"
            If Not ConfirmBasicVsrConflict(prompt) Then Return BasicVsrConflictResolution.Cancelled
            _config.InterpEnabled = False
            Dim previousSync = _syncingInterpSwitch
            _syncingInterpSwitch = True
            Try
                _switchInterp.Checked = False
            Finally
                _syncingInterpSwitch = previousSync
            End Try
            Return BasicVsrConflictResolution.Confirmed
        End Function

        Private Sub UpdateProcessOrderState()
            Dim combined = _config.UpscaleEnabled AndAlso _config.InterpEnabled
            Dim forceInterpFirst = combined AndAlso String.Equals(_config.Backend, "rtxvsr", StringComparison.OrdinalIgnoreCase)
            If forceInterpFirst Then _config.ProcessOrder = "interp-first"
            _cmbProcessOrder.Enabled = _config.Enabled AndAlso combined AndAlso Not forceInterpFirst
            Dim interpFirst = String.Equals(_config.ProcessOrder, "interp-first", StringComparison.OrdinalIgnoreCase)
            If interpFirst Then
                _lblProcessOrder.Text = "<font color=#B1BCCA>当前：先补帧，再超分</font>"
            Else
                _config.ProcessOrder = "upscale-first"
                _lblProcessOrder.Text = "<font color=#B1BCCA>当前：先超分，再补帧</font>"
            End If
            If _cmbProcessOrder.Items.Count >= 2 Then
                Dim index = If(interpFirst, 1, 0)
                Dim previousSync = _syncingProcessOrder
                _syncingProcessOrder = True
                ' LakeUI 通过 SelectedIndex 变化同步内部 SingleLineTextBoxRenderer；
                ' 同索引赋值会被短路，因此先清空再选中，而不是直接写 Text。
                _cmbProcessOrder.SelectedIndex = -1
                _cmbProcessOrder.SelectedIndex = index
                _syncingProcessOrder = previousSync
            End If
            _lblProcessOrder.Visible = combined
        End Sub

        Private Sub ConfigureOutputScaleCombo(combo As WheelLockedComboBox)
            ConfigureCombo(combo)
            combo.Items.Add("原生")
            For outputFactor As Integer = 1 To 8 : combo.Items.Add(outputFactor.ToString() & "x") : Next
            combo.SelectedIndex = Math.Max(0, Math.Min(8, _config.OutputScale))
            AddHandler combo.SelectedIndexChanged,
                Sub(sender, e)
                    If _syncingOutputScale Then Return
                    _config.OutputScale = Math.Max(0, combo.SelectedIndex)
                    _config.Save()
                    SyncOutputScaleControls()
                End Sub
        End Sub

        Private Sub SyncOutputScaleControls()
            _syncingOutputScale = True
            Try
                For Each combo In New WheelLockedComboBox() {_cmbOutputScale, _cmbImageOutputScale}
                    If combo.Items.Count > 0 Then combo.SelectedIndex = Math.Max(0, Math.Min(8, _config.OutputScale))
                    combo.Enabled = _config.Enabled AndAlso _config.UpscaleEnabled AndAlso _config.Backend <> "rtxvsr"
                Next
                Dim selected = _modelCatalog.FirstOrDefault(Function(item) String.Equals(item.Id, _config.Model, StringComparison.OrdinalIgnoreCase))
                Dim nativeScale = If(selected Is Nothing, 0, selected.Scale)
                Dim text = If(nativeScale > 0, "原生 " & nativeScale.ToString() & "x", "原生倍率以模型为准")
                If _config.OutputScale > 0 AndAlso _config.OutputScale <> nativeScale Then
                    text &= " → 输出 " & _config.OutputScale.ToString() & "x"
                End If
                If _outputScaleHint IsNot Nothing Then _outputScaleHint.Text = text
                If _imageOutputScaleHint IsNot Nothing Then _imageOutputScaleHint.Text = text
            Finally
                _syncingOutputScale = False
            End Try
        End Sub

        Private Sub RefreshUi()
            If Not _uiReady Then
                Return
            End If
            ' 插件总开关：同步配置状态
            _syncingMaster = True
            _switchMaster.Checked = _config.Enabled
            _syncingMaster = False
            ' 超分开关：仅主开关开启时可操作
            _syncingSwitch = True
            _switchUpscale.Checked = _config.UpscaleEnabled
            _switchUpscale.Enabled = _config.Enabled
            _syncingSwitch = False
            _syncingUpscaleHalfSwitch = True
            _switchUpscaleHalf.Checked = _config.UpscaleHalfPrecision
            _syncingUpscaleHalfSwitch = False
            _syncingRtxHdrSwitch = True
            _switchRtxHdr.Checked = _config.RtxHdrEnabled
            _syncingRtxHdrSwitch = False
            _switchRtxHdr.Enabled = _config.Enabled
            _syncingRtxHdrFastMode = True
            _switchRtxHdrFastMode.Checked = _config.RtxHdrFastMode
            _syncingRtxHdrFastMode = False
            _switchRtxHdrFastMode.Enabled = _config.Enabled AndAlso _config.RtxHdrEnabled
            SyncRtxHdrNumericControls()
            ' 补帧开关：仅主开关开启时可操作
            If String.Equals(_config.Backend, "basicvsrpp", StringComparison.OrdinalIgnoreCase) AndAlso
               _config.UpscaleEnabled AndAlso _config.InterpEnabled Then
                _config.InterpEnabled = False
                _config.InterpModel = ""
            End If
            SyncInterpSwitchFromConfig()
            _syncingInterpHalfSwitch = True
            _switchInterpHalf.Checked = _config.InterpHalfPrecision
            _syncingInterpHalfSwitch = False
            ' 推理方式 / 补帧倍率：仅主开关开启时可操作
            _syncingBackend = True
            SyncBackendCombo()
            _syncingBackend = False
            _syncingFactor = True
            SyncFactorCombo()
            _syncingFactor = False
            _syncingInterpBackend = True
            SyncInterpBackendCombo()
            _syncingInterpBackend = False
            _syncingDynamicOpticalFlow = True
            SyncDynamicOpticalFlowCombo()
            _syncingDynamicOpticalFlow = False
            _syncingSceneThreshold = True
            SyncSceneThresholdCombo()
            _syncingSceneThreshold = False
            _syncingTileSize = True
            SyncTileSizeCombo()
            _syncingTileSize = False
            If _cmbRtxTarget.Items.Count > 0 Then
                Dim targetIndex = 2
                For i = 0 To _cmbRtxTarget.Items.Count - 1
                    If _cmbRtxTarget.Items(i).ToString().StartsWith(_config.RtxTarget, StringComparison.OrdinalIgnoreCase) Then targetIndex = i : Exit For
                Next
                _cmbRtxTarget.SelectedIndex = targetIndex
            End If
            _cmbRtxQuality.SelectedIndex = Math.Max(0, Math.Min(3, _config.RtxQuality - 1))
            UpdateAdvancedControlState()
            _syncingProcessOrder = True
            If _cmbProcessOrder.Items.Count > 0 Then
                _cmbProcessOrder.SelectedIndex = If(String.Equals(_config.ProcessOrder, "interp-first", StringComparison.OrdinalIgnoreCase), 1, 0)
            End If
            _syncingProcessOrder = False
            UpdateModeStateLabels()
            UpdateProcessOrderState()
        End Sub

        ''' <summary>把配置的推理后端同步到下拉框（6=RTX VSR）。</summary>
        Private Sub SyncBackendCombo()
            If _cmbBackend.Items.Count = 0 Then
                Return
            End If
            _cmbBackend.SelectedIndex = If(_config.Backend = "rtxvsr", 6, If(_config.Backend = "basicvsrpp", 5, If(_config.Backend = "flashvsr", 4, If(_config.Backend = "onnx", 3, If(_config.Backend = "tensorrt", 2, If(_config.Backend = "cuda", 1, 0))))))
        End Sub

        ''' <summary>把配置的补帧倍率同步到下拉框（2/3/4/8）。</summary>
        Private Sub SyncFactorCombo()
            If _cmbFactor.Items.Count = 0 Then
                Return
            End If
            Dim factor = If(_config.InterpFactor <= 1, 2.0, _config.InterpFactor)
            Dim idx = 0
            For i As Integer = 0 To _cmbFactor.Items.Count - 1
                If FactorValue(_cmbFactor.Items(i)) = factor Then
                    idx = i
                    Exit For
                End If
            Next
            _cmbFactor.SelectedIndex = idx
        End Sub

        Private Sub SyncInterpBackendCombo()
            If _cmbInterpBackend.Items.Count = 0 Then Return
            _cmbInterpBackend.SelectedIndex = If(_config.InterpBackend = "tensorrt", 1,
                If(_config.InterpBackend = "cuda", 0, 2))
        End Sub

        Private Sub SyncDynamicOpticalFlowCombo()
            If _cmbDynamicOpticalFlow.Items.Count = 0 Then Return
            _cmbDynamicOpticalFlow.SelectedIndex = If(_config.InterpDynamicScaledOpticalFlow, 1, 0)
        End Sub

        Private Sub SyncSceneThresholdCombo()
            If _cmbSceneThreshold.Items.Count = 0 Then Return
            Dim value = If(_config.SceneDetectThreshold <= 0, 4.0, Math.Min(10.0, _config.SceneDetectThreshold))
            Dim best = 3
            For i As Integer = 0 To _cmbSceneThreshold.Items.Count - 1
                If Math.Abs(SceneThresholdValue(_cmbSceneThreshold.Items(i)) - value) < 0.001 Then
                    best = i
                    Exit For
                End If
            Next
            _cmbSceneThreshold.SelectedIndex = best
        End Sub

        Private Sub SyncTileSizeCombo()
            If _cmbTileSize.Items.Count = 0 Then Return
            Dim value = Math.Max(0, _config.UpscaleTileSize)
            Dim best = 0
            For i As Integer = 0 To _cmbTileSize.Items.Count - 1
                If TileSizeValue(_cmbTileSize.Items(i)) = value Then
                    best = i
                    Exit For
                End If
            Next
            _cmbTileSize.SelectedIndex = best
        End Sub

        Private Sub UpdateAdvancedControlState()
            _cmbBackend.Enabled = _config.Enabled AndAlso _config.UpscaleEnabled
            ' 补帧关闭时也允许先选后端，避免无效旧配置形成无法解除的门禁。
            _cmbInterpBackend.Enabled = _config.Enabled
            _cmbFactor.Enabled = _config.Enabled AndAlso _config.InterpEnabled
            Dim rtxVsr = String.Equals(_config.Backend, "rtxvsr", StringComparison.OrdinalIgnoreCase)
            SyncOutputScaleControls()
            If _outputScaleField IsNot Nothing Then _outputScaleField.Visible = Not rtxVsr
            If _outputScaleHint IsNot Nothing Then _outputScaleHint.Visible = Not rtxVsr
            If _upscaleModelField IsNot Nothing Then _upscaleModelField.Visible = Not rtxVsr
            If _upscaleTileField IsNot Nothing Then _upscaleTileField.Visible = Not rtxVsr
            If _rtxSectionHeading IsNot Nothing Then _rtxSectionHeading.Visible = rtxVsr
            If _rtxTargetField IsNot Nothing Then _rtxTargetField.Visible = rtxVsr
            If _rtxQualityField IsNot Nothing Then _rtxQualityField.Visible = rtxVsr
            _cmbRtxTarget.Enabled = _config.Enabled AndAlso _config.UpscaleEnabled AndAlso rtxVsr
            _cmbRtxQuality.Enabled = _config.Enabled AndAlso _config.UpscaleEnabled AndAlso rtxVsr
            Dim hdrParametersEnabled = _config.Enabled AndAlso _config.RtxHdrEnabled
            _cmbRtxHdrMode.Enabled = hdrParametersEnabled
            _numRtxHdrContrast.Enabled = hdrParametersEnabled
            _numRtxHdrSaturation.Enabled = hdrParametersEnabled
            _numRtxHdrMiddleGray.Enabled = hdrParametersEnabled
            _numRtxHdrMaxLuminance.Enabled = hdrParametersEnabled
            _switchRtxHdrFastMode.Enabled = hdrParametersEnabled
            _cmbModel.Enabled = _config.Enabled AndAlso _config.UpscaleEnabled AndAlso Not rtxVsr
            _cmbInterp.Enabled = _config.Enabled AndAlso _config.InterpEnabled
            _cmbDynamicOpticalFlow.Enabled = _config.Enabled AndAlso _config.InterpEnabled AndAlso String.Equals(_config.InterpBackend, "cuda", StringComparison.OrdinalIgnoreCase)
            _cmbSceneThreshold.Enabled = _config.Enabled AndAlso _config.InterpEnabled
            Dim tileBackend = String.Equals(_config.Backend, "ncnn", StringComparison.OrdinalIgnoreCase) OrElse
                String.Equals(_config.Backend, "cuda", StringComparison.OrdinalIgnoreCase) OrElse
                String.Equals(_config.Backend, "tensorrt", StringComparison.OrdinalIgnoreCase) OrElse
                String.Equals(_config.Backend, "onnx", StringComparison.OrdinalIgnoreCase)
            _cmbTileSize.Enabled = _config.Enabled AndAlso _config.UpscaleEnabled AndAlso tileBackend
            Dim upscalePrecisionBackend = String.Equals(_config.Backend, "cuda", StringComparison.OrdinalIgnoreCase) OrElse
                String.Equals(_config.Backend, "tensorrt", StringComparison.OrdinalIgnoreCase)
            _switchUpscaleHalf.Enabled = _config.Enabled AndAlso _config.UpscaleEnabled AndAlso upscalePrecisionBackend
            Dim interpPrecisionBackend = String.Equals(_config.InterpBackend, "cuda", StringComparison.OrdinalIgnoreCase) OrElse
                String.Equals(_config.InterpBackend, "tensorrt", StringComparison.OrdinalIgnoreCase)
            _switchInterpHalf.Enabled = _config.Enabled AndAlso _config.InterpEnabled AndAlso interpPrecisionBackend
        End Sub

        Private Sub SyncRtxHdrNumericControls()
            If _numRtxHdrContrast Is Nothing Then Return
            Dim previous = _syncingRtxHdrParameters
            _syncingRtxHdrParameters = True
            Try
                _numRtxHdrContrast.Value = CDec(PluginConfig.ClampRtxHdrContrast(_config.RtxHdrContrast))
                _numRtxHdrSaturation.Value = CDec(PluginConfig.ClampRtxHdrSaturation(_config.RtxHdrSaturation))
                _numRtxHdrMiddleGray.Value = CDec(PluginConfig.ClampRtxHdrMiddleGray(_config.RtxHdrMiddleGray))
                _numRtxHdrMaxLuminance.Value = CDec(PluginConfig.ClampRtxHdrMaxLuminance(_config.RtxHdrMaxLuminance))
            Finally
                _syncingRtxHdrParameters = previous
            End Try
        End Sub

    End Class

End Namespace
