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

    ''' <summary>"视频超分"插件页面：插件总开关 + 超分/补帧两行开关与模型选择 + 状态信息。</summary>
    Public Partial Class PluginPanel
        Inherits UserControl

        ' 关闭状态的选项框不应因鼠标滚轮经过显示区域而悄悄改变配置。
        ' LakeUI 的下拉列表使用独立窗口，拦截这里的消息不会影响打开列表后的滚动。
        Private NotInheritable Class WheelLockedComboBox
            Inherits LakeComboBox

            Private Const WmMouseWheel As Integer = &H20A
            Private Const WmMouseHWheel As Integer = &H20E

            Protected Overrides Sub WndProc(ByRef m As Message)
                If m.Msg = WmMouseWheel OrElse m.Msg = WmMouseHWheel Then
                    If m.Msg = WmMouseWheel Then
                        SmoothScrollPanel.ForwardWheelToScrollHost(Me, SmoothScrollPanel.WheelDelta(m.WParam))
                    End If
                    Return
                End If
                MyBase.WndProc(m)
            End Sub
        End Class

        ' RTX HDR 参数只允许直接输入整数；关闭 LakeUI 数字框默认的滚轮、方向键和隐藏按钮步进。
        Private NotInheritable Class RtxHdrNumericUpDown
            Inherits ModernNumericUpDown

            Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
                ' 不修改 HDR 参数；将滚轮交回工作台视口，避免经过数字框时滚动中断。
                SmoothScrollPanel.ForwardWheelToScrollHost(Me, e.Delta)
            End Sub

            Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
                Select Case e.KeyCode
                    Case Keys.Up, Keys.Down, Keys.PageUp, Keys.PageDown
                        e.Handled = True
                        Return
                End Select
                MyBase.OnKeyDown(e)
            End Sub

            Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
                ' ButtonAreaWidth 最小为 1；再拦截末端少量像素，确保不可见区域也不会触发步进。
                If e.Button = MouseButtons.Left AndAlso
                   e.X >= Math.Max(0, DirectCast(Me, Control).ClientSize.Width - 6) Then
                    Focus()
                    Return
                End If
                MyBase.OnMouseDown(e)
            End Sub

            ' LakeUI 左对齐文本在控件由窄变宽时不会主动清除旧的横向滚动偏移。
            ' 临时使用居中对齐让基类在尺寸/字体变化时执行“文本未溢出则归零”，
            ' 再恢复左对齐，避免四位数的第一位在启动布局期间被裁掉。
            Protected Overrides Sub OnSizeChanged(e As EventArgs)
                ResetViewportDuringLayout(Sub() MyBase.OnSizeChanged(e))
            End Sub

            Protected Overrides Sub OnFontChanged(e As EventArgs)
                ResetViewportDuringLayout(Sub() MyBase.OnFontChanged(e))
            End Sub

            Private Sub ResetViewportDuringLayout(action As Action)
                Dim originalAlign = TextAlign
                If originalAlign = ModernNumericUpDown.TextAlignMode.Left Then
                    TextAlign = ModernNumericUpDown.TextAlignMode.Center
                End If
                Try
                    action.Invoke()
                Finally
                    If originalAlign = ModernNumericUpDown.TextAlignMode.Left Then
                        TextAlign = originalAlign
                    End If
                End Try
            End Sub
        End Class

        ' 与官方 API 示例插件保持一致：#181818 背景、半透明灰控件、低饱和文字和单一蓝色强调。
        Private Shared ReadOnly UiCanvas As Color = Color.FromArgb(24, 24, 24)
        Private Shared ReadOnly UiSurface As Color = Color.FromArgb(40, 220, 220, 220)
        Private Shared ReadOnly UiSurfaceRaised As Color = Color.FromArgb(40, 220, 220, 220)
        Private Shared ReadOnly UiSurfaceHover As Color = Color.FromArgb(60, 220, 220, 220)
        Private Shared ReadOnly UiSurfaceDark As Color = Color.FromArgb(40, 0, 0, 0)
        Private Shared ReadOnly UiSeparator As Color = Color.FromArgb(80, 220, 220, 220)
        Private Shared ReadOnly UiScrollThumb As Color = Color.FromArgb(80, 220, 220, 220)
        Private Shared ReadOnly UiScrollThumbHover As Color = Color.FromArgb(120, 220, 220, 220)
        Private Shared ReadOnly UiStrokeSoft As Color = Color.Transparent
        Private Shared ReadOnly UiAccent As Color = Color.FromArgb(71, 156, 255)
        Private Shared ReadOnly UiAccentHover As Color = Color.FromArgb(110, 71, 156, 255)
        Private Shared ReadOnly UiAccentPressed As Color = Color.FromArgb(140, 71, 156, 255)
        Private Shared ReadOnly UiSuccess As Color = Color.FromArgb(63, 205, 135)
        Private Shared ReadOnly UiDanger As Color = Color.FromArgb(235, 93, 93)
        Private Shared ReadOnly UiText As Color = Color.FromArgb(220, 220, 220)
        Private Shared ReadOnly UiTextSecondary As Color = Color.FromArgb(176, 220, 220, 220)
        Private Shared ReadOnly UiTextMuted As Color = Color.FromArgb(120, 255, 255, 255)
        ' 统一的 96 DPI 紧凑尺寸；字体保持不变，由布局容器负责换算实际 DPI。
        Private Const UiControlHeight As Integer = 28
        Private Const UiFieldHeight As Integer = 56
        Private Const UiFieldCaptionHeight As Integer = 20
        Private Const UiFieldEditorTop As Integer = 23
        Private Const UiRowHeight As Integer = 36
        Private Const UiColumnGap As Integer = 8
        Private Const UiCornerRadius As Integer = 6
        Private Const NavDescriptionHeightStandard As Integer = 30
        Private Const NavDescriptionHeightCompact As Integer = 18

        Private ReadOnly _config As PluginConfig
        Friend ReadOnly Property Configuration As PluginConfig
            Get
                Return _config
            End Get
        End Property

        Private _uiReady As Boolean = False
        Private _statusSection As ModernGridPanel
        Private _statusCleanupColumn As ColumnStyle
        ' ── 页内纵向导航：把工作台参数按任务拆开，与其他功能分区 ──
        Private ReadOnly _tabs As New ModernTabListControl()
        Private ReadOnly _navHeader As New ModernPanel()
        ' 3FUI 通过字段名和控件名 ModernPanel1 绑定 LakeUI 背景穿透缓存。
        Private ReadOnly ModernPanel1 As New ModernPanel()
        Private ReadOnly _pageUpscale As New ModernPanel()
        Private ReadOnly _pageInterpolation As New ModernPanel()
        Private ReadOnly _pageHdr As New ModernPanel()
        Private ReadOnly _pagePreview As New ModernPanel()
        Private ReadOnly _pageDownloader As New ModernPanel()
        Private ReadOnly _pageConverter As New ModernPanel()
        Private ReadOnly _pageImporter As New ModernPanel()
        Private ReadOnly _panelProcessLifetime As New PanelProcessLifetime()
        Private ReadOnly _pageShell As New ModernPanel()
        Private ReadOnly _pageTutorial As New ModernPanel()
        Private ReadOnly _markdownSources As New Dictionary(Of ModernPanel, String)()
        Private ReadOnly _markdownReady As New HashSet(Of ModernPanel)()
        ' 页签懒加载钩子索引：构建页签时按实际顺序捕获，插入新页后不再依赖固定数字。
        Private _tabIndexUpscale As Integer = -1
        Private _tabIndexInterpolation As Integer = -1
        Private _tabIndexHdr As Integer = -1
        Private _tabIndexPreview As Integer = -1
        Private _tabIndexImage As Integer = -1
        Private _tabIndexSegmented As Integer = -1
        Private _tabIndexDownloader As Integer = -1
        Private _tabIndexConverter As Integer = -1
        Private _tabIndexImporter As Integer = -1
        Private _tabIndexShell As Integer = -1
        Private _tabIndexTutorial As Integer = -1
        ' ModernContextMenu 的菜单项不是 WinForms 控件，使用 LakeUI 的浮动提示窗显示当前悬停模型说明。
        Private NotInheritable Class ModelMenuToolTipController
            Private ReadOnly _menus As New HashSet(Of ModernContextMenu)()
            Private ReadOnly _tooltips As Dictionary(Of ModernContextMenu.ModernMenuItem, String)
            Private ReadOnly _timer As New Timer() With {.Interval = 100}
            Private _tipForm As FloatingToolTipForm
            Private _tipOwner As Form
            Private ReadOnly _tipStyle As FloatingToolTipStyle
            Private _hoveredItem As ModernContextMenu.ModernMenuItem
            Private _shownItem As ModernContextMenu.ModernMenuItem
            Private _hoverSinceUtc As DateTime
            Private _closed As Boolean

            Public Sub New(rootMenu As ModernContextMenu,
                           tooltips As Dictionary(Of ModernContextMenu.ModernMenuItem, String))
                _tooltips = If(tooltips,
                    New Dictionary(Of ModernContextMenu.ModernMenuItem, String)())
                RegisterMenu(rootMenu)
                _tipStyle = New FloatingToolTipStyle() With {
                    .Font = New Font("Microsoft YaHei UI", 9.0F, FontStyle.Regular),
                    .BackColor = Color.FromArgb(245, 42, 42, 42),
                    .ForeColor = UiText,
                    .BorderColor = Color.FromArgb(96, 96, 96),
                    .BorderSize = 1,
                    .BorderRadius = 8,
                    .Padding = New Padding(10, 8, 10, 8),
                    .MaxWidth = 360
                }
                AddHandler _timer.Tick, AddressOf OnTimerTick
            End Sub

            Public Sub Start()
                If _closed Then Return
                _timer.Start()
            End Sub

            Public Sub Close()
                If _closed Then Return
                _closed = True
                Try
                    _timer.Stop()
                    RemoveHandler _timer.Tick, AddressOf OnTimerTick
                    _timer.Dispose()
                Catch
                End Try
                HideTip()
                Try
                    If _tipForm IsNot Nothing Then _tipForm.Dispose()
                Catch
                End Try
                Try
                    If _tipStyle.Font IsNot Nothing Then _tipStyle.Font.Dispose()
                Catch
                End Try
            End Sub

            Private Sub RegisterMenu(menu As ModernContextMenu)
                If menu Is Nothing OrElse Not _menus.Add(menu) Then Return
                For Each item As ModernContextMenu.ModernMenuItem In menu.Items
                    If item IsNot Nothing AndAlso item.SubMenu IsNot Nothing Then
                        RegisterMenu(item.SubMenu)
                    End If
                Next
            End Sub

            Private Sub OnTimerTick(sender As Object, e As EventArgs)
                If _closed Then Return
                Try
                    Dim popup As Form = Nothing
                    Dim item As ModernContextMenu.ModernMenuItem = Nothing
                    Dim itemBounds As Rectangle
                    If Not TryGetHoveredItem(popup, item, itemBounds) Then
                        ResetHover()
                        Return
                    End If

                    Dim tooltipText As String = Nothing
                    If Not _tooltips.TryGetValue(item, tooltipText) OrElse
                       String.IsNullOrWhiteSpace(tooltipText) Then
                        ResetHover()
                        Return
                    End If

                    If Not Object.ReferenceEquals(_hoveredItem, item) Then
                        _hoveredItem = item
                        _shownItem = Nothing
                        _hoverSinceUtc = DateTime.UtcNow
                        HideTip()
                        Return
                    End If
                    If Object.ReferenceEquals(_shownItem, item) AndAlso
                       _tipForm IsNot Nothing AndAlso Not _tipForm.IsDisposed AndAlso _tipForm.Visible Then Return
                    If (DateTime.UtcNow - _hoverSinceUtc).TotalMilliseconds < 350 Then Return

                    ShowTip(popup, itemBounds, item, tooltipText)
                Catch
                    ResetHover()
                End Try
            End Sub

            Private Function TryGetHoveredItem(ByRef popup As Form,
                                               ByRef item As ModernContextMenu.ModernMenuItem,
                                               ByRef itemBounds As Rectangle) As Boolean
                Dim cursorPoint As Point = Cursor.Position
                Try
                    For index = Application.OpenForms.Count - 1 To 0 Step -1
                        Dim candidate = Application.OpenForms(index)
                        If candidate Is Nothing OrElse candidate.IsDisposed OrElse Not candidate.Visible OrElse
                           Not candidate.Bounds.Contains(cursorPoint) OrElse
                           Not String.Equals(candidate.GetType().FullName,
                               "LakeUI.ModernContextMenu+MenuPopupForm", StringComparison.Ordinal) Then
                            Continue For
                        End If

                        Dim menu = GetPopupMenu(candidate)
                        If menu Is Nothing OrElse Not _menus.Contains(menu) Then Continue For
                        Dim location = candidate.PointToClient(cursorPoint)
                        Dim itemIndex = GetPopupItemIndex(candidate, location)
                        If itemIndex < 0 OrElse itemIndex >= menu.Items.Count Then Continue For
                        Dim candidateItem = menu.Items(itemIndex)
                        If candidateItem Is Nothing OrElse candidateItem.IsSeparator OrElse candidateItem.IsDescription Then
                            Continue For
                        End If

                        popup = candidate
                        item = candidateItem
                        itemBounds = GetPopupItemBounds(candidate, itemIndex, location)
                        Return True
                    Next
                Catch
                End Try
                Return False
            End Function

            Private Shared Function GetPopupMenu(popup As Form) As ModernContextMenu
                Try
                    Dim field = popup.GetType().GetField("菜单",
                        BindingFlags.Instance Or BindingFlags.NonPublic)
                    If field Is Nothing Then
                        field = popup.GetType().GetFields(
                            BindingFlags.Instance Or BindingFlags.NonPublic).
                            FirstOrDefault(Function(candidate) GetType(ModernContextMenu).IsAssignableFrom(candidate.FieldType))
                    End If
                    If field Is Nothing Then Return Nothing
                    Return TryCast(field.GetValue(popup), ModernContextMenu)
                Catch
                    Return Nothing
                End Try
            End Function

            Private Shared Function GetPopupItemIndex(popup As Form, location As Point) As Integer
                Try
                    Dim method = popup.GetType().GetMethod("获取项目索引",
                        BindingFlags.Instance Or BindingFlags.NonPublic)
                    If method Is Nothing Then Return -1
                    Dim result = method.Invoke(popup, New Object() {location, True})
                    Return If(result Is Nothing, -1, CInt(result))
                Catch
                    Return -1
                End Try
            End Function

            Private Shared Function GetPopupItemBounds(popup As Form,
                                                       itemIndex As Integer,
                                                       location As Point) As Rectangle
                Try
                    Dim field = popup.GetType().GetField("项目区域列表",
                        BindingFlags.Instance Or BindingFlags.NonPublic)
                    Dim areas = If(field Is Nothing, Nothing,
                        TryCast(field.GetValue(popup), System.Collections.IList))
                    If areas IsNot Nothing AndAlso itemIndex >= 0 AndAlso itemIndex < areas.Count AndAlso
                       TypeOf areas(itemIndex) Is Rectangle Then
                        Return DirectCast(areas(itemIndex), Rectangle)
                    End If
                Catch
                End Try
                Return New Rectangle(location, New Size(1, 1))
            End Function

            Private Sub ShowTip(popup As Form,
                                itemBounds As Rectangle,
                                item As ModernContextMenu.ModernMenuItem,
                                text As String)
                Dim screenBounds = popup.RectangleToScreen(itemBounds)
                Dim workingArea = Screen.FromRectangle(screenBounds).WorkingArea
                Dim side As FloatingToolTipSide
                Dim anchor As Point
                If workingArea.Right - screenBounds.Right >= 380 Then
                    side = FloatingToolTipSide.Right
                    anchor = New Point(screenBounds.Right,
                                       screenBounds.Top + Math.Max(1, screenBounds.Height \ 2))
                Else
                    side = FloatingToolTipSide.Left
                    anchor = New Point(screenBounds.Left,
                                       screenBounds.Top + Math.Max(1, screenBounds.Height \ 2))
                End If
                ' 提示窗随当前菜单弹窗创建，避免宿主失活或子菜单关闭后复用已释放的窗体。
                If _tipForm Is Nothing OrElse _tipForm.IsDisposed OrElse Not Object.ReferenceEquals(_tipOwner, popup) Then
                    If _tipForm IsNot Nothing Then _tipForm.Dispose()
                    _tipOwner = popup
                    _tipForm = New FloatingToolTipForm(popup)
                End If
                _tipForm.ShowTip(text, anchor, _tipStyle, 8, side)
                _shownItem = If(_tipForm.Visible, item, Nothing)
            End Sub

            Private Sub ResetHover()
                _hoveredItem = Nothing
                _shownItem = Nothing
                _hoverSinceUtc = DateTime.MinValue
                HideTip()
            End Sub

            Private Sub HideTip()
                Try
                    If _tipForm IsNot Nothing AndAlso Not _tipForm.IsDisposed Then _tipForm.Hide()
                Catch
                End Try
            End Sub
        End Class

        Private NotInheritable Class ModelImportResponse
            Public Property Success As Boolean
            Public Property Source As String = ""
            Public Property Id As String = ""
            Public Property InstalledPath As String = ""
            Public Property Task As String = ""
            Public Property Architecture As String = ""
            Public Property Purpose As String = ""
            Public Property Scale As Integer
            Public Property Backends As String() = Array.Empty(Of String)()
            Public Property [Error] As String = ""
        End Class
        Private ReadOnly _statusClearTimer As New Timer() With {.Interval = 5000}
        Private _statusHasTransientMessage As Boolean
        ''' <summary>插件面板实例（编码队列右键「预览输出」等外部入口使用）。</summary>
        Friend Shared Current As PluginPanel

        Public Sub New(config As PluginConfig, Optional previewOnly As Boolean = False)
            _config = If(config, New PluginConfig())
            Current = Me
            SuspendLayout()
            AutoScaleMode = AutoScaleMode.None
            Try
                If Not LakeUiScrollTransactionsAvailable() Then
                    InitializeCompatibilityErrorUi()
                    Return
                End If
                InitializeUi()
                AddHandler _config.Saved, AddressOf OnConfigurationSaved
                If previewOnly Then
                    _uiReady = True
                    RefreshUi()
                Else
                    AddHandler Load, AddressOf OnPanelLoad
                End If
            Finally
                ' 页面和全部子控件完成 96 DPI 布局后再统一缩放，避免构建途中发生字体缩放。
                AutoScaleMode = AutoScaleMode.Dpi
                AutoScaleDimensions = New SizeF(96.0F, 96.0F)
                ResumeLayout(True)
            End Try
        End Sub

        Protected Overrides Sub ScaleControl(factor As SizeF, specified As BoundsSpecified)
            MyBase.ScaleControl(factor, specified)
            ' LakeUI 只把已访问的页加入控件树，未访问页也必须参与本次缩放。
            If _tabs Is Nothing OrElse _tabs.Items.Count = 0 Then Return
            Dim pageFactor = New SizeF(
                If((specified And BoundsSpecified.Width) <> 0, factor.Width, 1.0F),
                If((specified And BoundsSpecified.Height) <> 0, factor.Height, 1.0F))
            If pageFactor = New SizeF(1.0F, 1.0F) Then Return
            For Each page In PluginPages()
                If page IsNot Nothing AndAlso Not page.IsDisposed AndAlso Not Contains(page) Then
                    page.Scale(pageFactor)
                End If
            Next
        End Sub

        Private Function PluginPages() As ModernPanel()
            Return New ModernPanel() {_pageUpscale, _pageInterpolation, _pageHdr,
                _pageImage, _pagePreview, _pageDownloader, _pageConverter, _pageImporter,
                _pageSegmented, _pageShell, _pageTutorial}
        End Function

        Public ReadOnly Property IsEnabled As Boolean
            Get
                Return _config.Enabled
            End Get
        End Property

        Private Sub OnPanelLoad(sender As Object, e As EventArgs)
            _uiReady = True
            RefreshUi()
            Dim updateResult = PluginUpdater.ConsumeUpdateResult()
            If updateResult.StartsWith("OK|", StringComparison.Ordinal) Then
                ShowStatus("VideoEnhancer 已更新至 v" & updateResult.Substring(3), False)
            ElseIf updateResult.StartsWith("ERROR|", StringComparison.Ordinal) Then
                ShowStatus("上次更新失败：" & updateResult.Substring(6), True)
            End If
            ' 状态提示定时清除（红色错误 5 秒后自动消失）
            AddHandler _statusClearTimer.Tick, AddressOf OnStatusClearTick
            AddHandler _tabs.SelectedIndexChanged, AddressOf OnTabChanged
            ' 实时预览引擎：与插件总开关无关，任何编码队列任务都可用
            If _engine Is Nothing Then
                _engine = New PreviewEngine(_config, Me)
                AddHandler _engine.FrameReady, AddressOf OnPreviewFrameReady
                AddHandler _engine.StatusChanged, AddressOf OnPreviewStatusChanged
                AddHandler _engine.TasksChanged, AddressOf OnPreviewTasksChanged
                _engine.PreviewVisible = (_tabs.SelectedIndex = _tabIndexPreview)
                _engine.Start()
            End If
            ' 上次退出时已启用且 exe 存在 → 自动恢复启用状态
            If _config.Enabled AndAlso File.Exists(_config.ExePath) Then
                TryEnable(_config.ExePath, True)
            Else
                HostSettings.ClearPluginProcessOverride(_config.ExePath)
            End If
            ' 「预览输出」右键菜单与插件总开关无关：启动即挂，并定期同步
            QueueHook.AttachQueueMenu()
            AddHandler _queueMenuTimer.Tick, AddressOf OnQueueMenuTick
            _queueMenuTimer.Start()
            If _config.AutoCheckUpdates Then StartAutomaticUpdateCheck()
        End Sub

        Private Sub OnQueueMenuTick(sender As Object, e As EventArgs)
            QueueHook.AttachQueueMenu()
            If _config.Enabled Then QualityAssessmentCompatibility.Poll(_config.ExePath)
        End Sub

        Private Async Sub StartAutomaticUpdateCheck()
            Await Task.Delay(1500)
            If IsDisposed Then Return
            Await CheckForUpdatesAsync(True)
        End Sub

        Private Async Sub OnCheckUpdates(sender As Object, e As EventArgs)
            Await CheckForUpdatesAsync(False)
        End Sub

        ''' <summary>检查独立稳定版；自动检查失败时保持安静，发现新版本仍由用户确认。</summary>
        Private Async Function CheckForUpdatesAsync(silent As Boolean) As Task
            If _updateCheckBusy Then Return
            _updateCheckBusy = True
            Dim userAccepted = False
            _btnCheckUpdates.Enabled = False
            _btnDownloadPluginUpdate.Enabled = False
            If Not silent Then ShowStatus("正在从 GitHub 检查更新…", False)
            Try
                Dim manifest = Await PluginUpdater.FetchLatestManifestAsync()
                If Not PluginUpdater.HasUpdate(manifest) Then
                    If Not silent Then ShowStatus("当前已是最新稳定版 v" & PluginUpdater.CurrentVersion, False)
                    Return
                End If

                Dim message = "VideoEnhancer " & manifest.Version & " 可用" &
                    Environment.NewLine & "当前版本：" & PluginUpdater.CurrentVersion &
                    Environment.NewLine & "更新包：" & FormatDownloadSize(manifest.Package.Size)
                message &= Environment.NewLine & Environment.NewLine &
                    "下载完成并校验后会再次询问是否关闭 3FUI 并由 VideoEnhancer 自行更新。" & Environment.NewLine &
                    "现在下载更新包吗？"
                If Not ShowLakeConfirm(Me, message, "发现新版本", defaultYes:=True) Then Return
                userAccepted = True

                Dim installedExe = PluginConfig.ResolveInstalledExePath()
                If String.IsNullOrWhiteSpace(installedExe) OrElse Not File.Exists(installedExe) Then
                    Throw New FileNotFoundException("找不到已安装的 videoenhancer.exe")
                End If
                Dim targetDirectory = PluginConfig.PluginRoot
                If String.IsNullOrWhiteSpace(targetDirectory) OrElse
                    Not File.Exists(Path.Combine(targetDirectory, "videoenhancer.3fui.dll")) Then
                    Throw New InvalidOperationException("自动更新无法确定承载插件 DLL 的 Plugin 目录")
                End If
                ShowStatus("正在下载 VideoEnhancer v" & manifest.Version & "…", False)
                Dim packagePath = Await PluginUpdater.DownloadPackageAsync(manifest,
                    Sub(percent) ShowStatus("正在下载更新：" & percent & "%", False))
                ShowStatus("更新包已下载并校验，等待确认更新…", False)
                Dim restartMessage = "VideoEnhancer " & manifest.Version & " 已下载并通过校验。" &
                    Environment.NewLine & Environment.NewLine &
                    "现在将关闭 3FUI，由 VideoEnhancer 更新自身并重新打开 3FUI。" & Environment.NewLine &
                    "请先停止编码与视频处理任务，并保存尚未完成的操作。" & Environment.NewLine & Environment.NewLine &
                    "确定现在更新吗？"
                If Not ShowLakeConfirm(Me, restartMessage, "确认安装更新", defaultYes:=False) Then
                    ShowStatus("更新包已下载；已取消本次更新", False)
                    Return
                End If
                ShowStatus("用户已确认，正在启动 VideoEnhancer 更新器…", False)
                If Not StopEnvironmentCheck(10000) Then
                    Throw New InvalidOperationException("启动环境检查未能及时停止，请稍后重试")
                End If
                PluginUpdater.StartUpdate(packagePath, targetDirectory,
                    Process.GetCurrentProcess().Id, Application.ExecutablePath)
                Application.Exit()
            Catch ex As Exception
                If Not silent OrElse userAccepted Then ShowStatus("检查或执行更新失败：" & ex.Message, True)
            Finally
                _updateCheckBusy = False
                If Not IsDisposed Then
                    _btnCheckUpdates.Enabled = True
                    _btnDownloadPluginUpdate.Enabled = True
                End If
            End Try
        End Function

        ' ────────────────────────── 插件总开关 ──────────────────────────

        ''' <summary>尝试启用（供主开关与测试共用）。silent 时不在失败时弹窗。</summary>
        Private Sub InitializeUi()
            ' 不透明画布是背景映射尚未完成时的兜底，避免恢复窗口时短暂穿透到桌面/壁纸。
            BackColor = UiCanvas
            Dock = DockStyle.Fill
            MinimumSize = New Size(800, 520)
            Font = New Font("Microsoft YaHei UI", 10.0F)

            ' 保持宿主插件契约，由 3FUI 将主窗体设置为 BackgroundSource。
            ModernPanel1.Name = "ModernPanel1"
            ModernPanel1.Dock = DockStyle.Fill
            ModernPanel1.Margin = Padding.Empty
            ' 3FUI 透明窗口样式的页面根内边距为 10 DIP；插件纵列紧贴宿主一级纵列。
            ModernPanel1.Padding = New Padding(
                LakeParameterFormStandard.NavigationInset, LakeParameterFormStandard.NavigationInset,
                LakeParameterFormStandard.NavigationInset, LakeParameterFormStandard.NavigationInset)
            ModernPanel1.BackColor = Color.Transparent
            ModernPanel1.BackColor1 = Color.Transparent
            ModernPanel1.BorderSize = 0
            ModernPanel1.BorderRadius = 0
            Dim root As New ModernGridPanel With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 1,
                .RowCount = 2,
                .Margin = Padding.Empty,
                .Padding = Padding.Empty,
                .BackColor = Color.Transparent
            }
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            ' 状态栏给按钮保留稳定的下边距，避免矮窗口中按钮白底贴住宿主底边。
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))

            _tabs.SuspendLayout()
            Try
                BuildTabs()
            Finally
                _tabs.ResumeLayout(False)
            End Try
            root.AddAt(_tabs, 0, 0)

            Dim sectionStatus As New ModernGridPanel With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 4,
                .RowCount = 1,
                .BackColor = Color.Transparent,
                .Margin = Padding.Empty,
                .Padding = Padding.Empty
            }
            _statusSection = sectionStatus
            sectionStatus.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            sectionStatus.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 128.0F))
            _statusCleanupColumn = New ColumnStyle(SizeType.Absolute, 0.0F)
            sectionStatus.ColumnStyles.Add(_statusCleanupColumn)
            sectionStatus.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 152.0F))
            sectionStatus.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            _lblStatus.AutoSize = False
            _lblStatus.Dock = DockStyle.Fill
            _lblStatus.Margin = Padding.Empty
            _lblStatus.ForeColor = UiTextMuted
            _lblStatus.TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft
            SetIdleStatus()
            sectionStatus.AddAt(_lblStatus, 0, 0)
            _btnCheckUpdates.Text = "检查更新 v" & PluginUpdater.CurrentVersion
            _btnCheckUpdates.Dock = DockStyle.Fill
            _btnCheckUpdates.AutoSize = False
            _btnCheckUpdates.Margin = New Padding(UiColumnGap, 4, 0, 4)
            ConfigureSecondaryButton(_btnCheckUpdates)
            AddHandler _btnCheckUpdates.Click, AddressOf OnCheckUpdates
            sectionStatus.AddAt(_btnCheckUpdates, 3, 0)
            _btnCleanArchives.Text = "清理临时文件"
            _btnCleanArchives.Dock = DockStyle.Fill
            _btnCleanArchives.Margin = New Padding(UiColumnGap, 4, 0, 4)
            ConfigureSecondaryButton(_btnCleanArchives)
            _btnCleanArchives.ForeColor = Color.White
            _btnCleanArchives.BackColor1 = Color.FromArgb(150, 190, 48, 48)
            _btnCleanArchives.BackColor2 = Color.FromArgb(150, 190, 48, 48)
            _btnCleanArchives.HoverBackColor1 = Color.FromArgb(190, 220, 64, 64)
            _btnCleanArchives.HoverBackColor2 = Color.FromArgb(190, 220, 64, 64)
            _btnCleanArchives.PressedBackColor1 = Color.FromArgb(220, 160, 36, 36)
            _btnCleanArchives.PressedBackColor2 = Color.FromArgb(220, 160, 36, 36)
            _btnCleanArchives.Visible = False
            AddHandler _btnCleanArchives.Click, AddressOf OnCleanDownloadArchives
            sectionStatus.AddAt(_btnCleanArchives, 2, 0)
            _btnOpenEngineCache.Text = "打开引擎缓存"
            _btnOpenEngineCache.Dock = DockStyle.Fill
            _btnOpenEngineCache.AutoSize = False
            _btnOpenEngineCache.Margin = New Padding(UiColumnGap, 4, 0, 4)
            ConfigureSecondaryButton(_btnOpenEngineCache)
            AddHandler _btnOpenEngineCache.Click, AddressOf OnOpenEngineCache
            sectionStatus.AddAt(_btnOpenEngineCache, 1, 0)
            root.AddAt(sectionStatus, 0, 1)
            ModernPanel1.Controls.Add(root)
            Controls.Add(ModernPanel1)
            AddHandler _tabs.ClientSizeChanged, Sub(sender, e) ApplyNavDensity()
            AddHandler _tabs.DpiChangedAfterParent, Sub(sender, e) ApplyNavDensity()
            ApplyNavDensity()
            BindScrollableGpuBackgroundSources(root, ModernPanel1)
        End Sub

        ' ────────────────────────── 选项卡分栏 ──────────────────────────

        Private Sub BuildTabs()
            _tabs.Dock = DockStyle.Fill
            _tabs.ContentBackColor = Color.Transparent
            _tabs.ContentBorderColor = Color.Transparent
            _tabs.ContentBorderWidth = 0
            _tabs.BackColor = Color.Transparent
            _tabs.TabSide = ModernTabListControl.TabSideEnum.Left
            _tabs.TabStripWidth = 196
            _tabs.TabStripBackColor = Color.Transparent
            _tabs.TabStripOverlayColor = Color.Transparent
            _tabs.BackgroundSource = ModernPanel1
            _tabs.TabStripPadding = New Padding(10, 10, 4, 10)
            _tabs.TabItemHeight = 32
            _tabs.DescriptionItemHeight = NavDescriptionHeightStandard
            _tabs.DescriptionForeColor = Color.CornflowerBlue
            _tabs.TabItemTextPadding = 10
            _tabs.TabItemSpacing = 0
            _tabs.TabItemSelectedBackColor = Color.FromArgb(80, 200, 200, 200)
            _tabs.TabItemHoverBackColor = Color.FromArgb(40, 200, 200, 200)
            ' 蓝色分组标题恢复旧版导航层级；空间不足时由 ApplyNavDensity 压缩标题高度。
            _tabs.SeparatorHeight = 12
            _tabs.SeparatorColor = Color.FromArgb(80, 200, 200, 200)
            _tabs.ScrollBarWidth = 8
            _tabs.ScrollBarTrackColor = Color.FromArgb(20, 200, 200, 200)
            _tabs.ScrollBarThumbColor = Color.FromArgb(40, 200, 200, 200)
            _tabs.ScrollBarThumbHoverColor = Color.FromArgb(80, 200, 200, 200)
            _tabs.Font = New Font("Microsoft YaHei UI", 10.0F)
            _tabs.AnimationDuration = 0
            _tabs.AnimationFPS = 30

            BuildOfficialWorkbenchPages()
            BuildOfficialImagePage()
            BuildOfficialPreviewPage()
            BuildOfficialModelDownloadPage()
            BuildOfficialConverterPage()
            BuildOfficialImporterPage()
            BuildOfficialSegmentedPage()
            BuildOfficialShellPage()
            BuildMarkdownPage(_pageTutorial, BeginnerTutorialMarkdown())
            BuildNavHeader()

            For Each page As ModernPanel In PluginPages()
                page.BackColor = Color.Transparent
                page.BackColor1 = Color.Transparent
                ' ModernPanel 默认带 1px 灰色边框；页面根节点属于 TabControl 内容面，必须显式关闭，
                ' 否则会在插件外沿绘制一圈亮线并遮住背景映射。
                page.BorderColor = Color.Transparent
                page.BorderSize = 0
                page.BorderRadius = 0
                page.BackgroundSource = ModernPanel1
            Next

            AddNavDescription("超分工作台")
            _tabIndexUpscale = AddNavPage("超分参数", _pageUpscale)
            _tabIndexInterpolation = AddNavPage("补帧参数", _pageInterpolation)
            _tabIndexHdr = AddNavPage("HDR 映射", _pageHdr)
            AddNavSeparator()

            AddNavDescription("媒体处理")
            _tabIndexPreview = AddNavPage("实时预览", _pagePreview)
            _tabIndexImage = AddNavPage("图片超分", _pageImage)
            _tabIndexSegmented = AddNavPage("分段超分", _pageSegmented)
            AddNavSeparator()

            AddNavDescription("模型管理")
            _tabIndexDownloader = AddNavPage("模型下载", _pageDownloader)
            _tabIndexConverter = AddNavPage("模型转换", _pageConverter)
            _tabIndexImporter = AddNavPage("模型导入", _pageImporter)
            AddNavSeparator()

            AddNavDescription("扩展工具")
            _tabIndexShell = AddNavPage("右键超分", _pageShell)
            _tabIndexTutorial = AddNavPage("使用教程", _pageTutorial)
            ' 主开关固定在纵列顶部，打开插件直接进入超分参数。
            _tabs.SelectedIndex = _tabIndexUpscale

            ' 5.602 首次挂入独立页面时会再次套用系统 DPI。让尚未打开的页面与
            ' 首屏一起加入宿主缩放树，切页时由选项卡把页面移入内容区。
            If DpiLayoutPanel.HasUiScale Then
                Dim pendingPages As New Panel With {.Visible = False, .TabStop = False}
                Controls.Add(pendingPages)
                For Each page In PluginPages()
                    If page.Parent Is Nothing Then pendingPages.Controls.Add(page)
                Next
            End If
        End Sub

        Private Sub BuildNavHeader()
            _navHeader.SuspendLayout()
            Try
                _navHeader.Name = "navHeader"
                _navHeader.Dock = DockStyle.None
                _navHeader.Margin = Padding.Empty
                _navHeader.Padding = Padding.Empty
                _navHeader.BackColor = Color.Transparent
                _navHeader.BackColor1 = Color.Transparent
                _navHeader.BorderColor = Color.Transparent
                _navHeader.BorderSize = 0
                _navHeader.BorderRadius = 0
                _navHeader.LayoutMode = ModernPanel.LayoutModeEnum.Absolute
                _navHeader.ScrollBarMode = ModernPanel.ScrollMode.None
                _navHeader.TransparentRenderMode = ModernPanel.TransparentRenderModeEnum.SkipWhenFullyTransparent
                _navHeader.BackgroundSource = ModernPanel1
                _navHeader.Text = String.Empty

                Dim row As New ModernHorizontalPanel(62.0F, 4.0F, 38.0F, 6.0F, 72.0F, 0.0F, -1.0F) With {
                    .Dock = DockStyle.Fill,
                    .Margin = Padding.Empty,
                    .Padding = Padding.Empty,
                    .ContentTop = 0
                }
                Dim caption = CreateTextLabel("插件总开关", 9.0F, FontStyle.Regular, UiText)
                caption.AutoSize = False
                caption.Margin = Padding.Empty
                caption.TextAlign = ContentAlignment.MiddleLeft

                ConfigureDpiSwitch(_switchMaster)
                _switchMaster.Checked = _config.Enabled
                _switchMaster.Anchor = AnchorStyles.None
                _switchMaster.Margin = Padding.Empty
                AddHandler _switchMaster.CheckedChanged, AddressOf OnMasterSwitchChanged

                _lblMaster.AutoSize = False
                _lblMaster.Font = New Font("Microsoft YaHei UI", 9.0F, FontStyle.Regular)
                _lblMaster.Margin = Padding.Empty
                _lblMaster.Padding = Padding.Empty
                _lblMaster.TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft
                _lblMaster.InfoIconSizeRatio = 0.65F
                _lblMaster.InfoIconTextGap = 2

                row.AddColumn(caption, 0)
                row.AddColumn(_switchMaster, 2)
                row.AddColumn(_lblMaster, 4)
                Dim spacer As New DpiLayoutPanel With {
                    .BackColor = Color.Transparent,
                    .BackColor1 = Color.Transparent,
                    .BorderSize = 0,
                    .Margin = Padding.Empty,
                    .Padding = Padding.Empty
                }
                row.AddColumn(spacer, 6)
                _navHeader.Controls.Add(row)
            Finally
                _navHeader.ResumeLayout(True)
            End Try

            ' SearchBoxControl 是 LakeUI 的纵列顶部固定槽；这里只承载主开关，Text 保持为空，不参与导航过滤。
            _tabs.SearchBoxControl = _navHeader
            _tabs.SearchBoxHeight = LakeParameterFormStandard.NavigationHeaderHeight
            BindScrollableGpuBackgroundSources(_navHeader, ModernPanel1)
        End Sub

        Private Sub AddNavDescription(text As String)
            _tabs.Items.Add(New ModernTabListControl.ModernTabPage(text) With {.IsDescription = True})
        End Sub

        Private Sub AddNavSeparator()
            _tabs.Items.Add(New ModernTabListControl.ModernTabPage() With {.IsSeparator = True})
        End Sub

        Private Function AddNavPage(text As String, page As Control) As Integer
            _tabs.Items.Add(New ModernTabListControl.ModernTabPage(text) With {.BoundControl = page})
            Return _tabs.Items.Count - 1
        End Function

        ''' <summary>窗口足够高时使用标准蓝色标题；最小视口下压缩标题与上下留白以保持不滚动。</summary>
        Private Sub ApplyNavDensity()
            If _tabs Is Nothing OrElse _tabs.IsDisposed OrElse DirectCast(_tabs, Control).ClientSize.Height <= 0 Then Return
            Dim selectableCount = _tabs.Items.Where(
                Function(item) Not item.IsSeparator AndAlso Not item.IsDescription).Count()
            Dim descriptionCount = _tabs.Items.Where(Function(item) item.IsDescription).Count()
            Dim separatorCount = _tabs.Items.Where(Function(item) item.IsSeparator).Count()
            If selectableCount = 0 OrElse descriptionCount = 0 Then Return

            Dim scale = CDbl(LakeUI.D3D_D2DInterop.GetCurrentDpiScale(_tabs))
            Dim standardPadding = 10
            Dim standardTotal = (standardPadding + descriptionCount * NavDescriptionHeightStandard +
                separatorCount * _tabs.SeparatorHeight + selectableCount * 32 + standardPadding) * scale
            Dim standardViewport = DirectCast(_tabs, Control).ClientSize.Height -
                (standardPadding + LakeParameterFormStandard.NavigationHeaderHeight) * scale
            Dim useCompact = standardTotal > standardViewport
            Dim descriptionHeight = If(useCompact, NavDescriptionHeightCompact, NavDescriptionHeightStandard)
            Dim itemHeight = If(useCompact, 28, 32)
            Dim verticalPadding = If(useCompact, 0, standardPadding)

            If _tabs.TabItemHeight <> itemHeight Then
                _tabs.TabItemHeight = itemHeight
            End If
            If _tabs.DescriptionItemHeight <> descriptionHeight Then
                _tabs.DescriptionItemHeight = descriptionHeight
            End If
            Dim padding = New Padding(standardPadding, verticalPadding, 4, verticalPadding)
            If _tabs.TabStripPadding <> padding Then
                _tabs.TabStripPadding = padding
            End If
        End Sub

        ' ────────────────────────── 超分主界面页 ──────────────────────────

        Private Shared Function CreateOfficialValueBox(valueControl As Control) As ModernPanel
            Dim box As New ModernPanel With {
                .Dock = DockStyle.Fill,
                .Margin = New Padding(0, 4, 0, 4),
                .Padding = New Padding(8, 0, 8, 0),
                .BackColor = Color.Transparent,
                .BackColor1 = UiSurface,
                .BorderColor = Color.Transparent,
                .BorderSize = 0,
                .BorderRadius = UiCornerRadius
            }
            valueControl.Dock = DockStyle.Fill
            valueControl.Margin = Padding.Empty
            box.Controls.Add(valueControl)
            ' 文字应采样文件框的半透明底色，不能直接采样宿主背景而挖空框内区域。
            Dim label = TryCast(valueControl, HtmlColorLabel)
            If label IsNot Nothing Then
                label.BackgroundSource = box
            End If
            Return box
        End Function

        Private Shared Sub ConfigureOfficialTextBox(textBox As ModernTextBox, waterText As String)
            textBox.Dock = DockStyle.Fill
            textBox.Margin = New Padding(0, 4, 0, 4)
            textBox.Padding = New Padding(8, 0, 8, 0)
            textBox.Font = New Font("Microsoft YaHei UI", 10.0F)
            textBox.BackColor1 = UiSurfaceRaised
            textBox.ForeColor = UiText
            textBox.WaterText = waterText
            textBox.WaterTextForeColor = UiTextMuted
            textBox.CaretColor = UiText
            textBox.SelectionColor = UiSurfaceHover
            textBox.BorderColor = Color.Transparent
            textBox.BorderColorFocus = Color.FromArgb(80, 220, 220, 220)
            textBox.BorderSize = 0
            textBox.BorderRadius = UiCornerRadius
            textBox.MultiLine = False
        End Sub

        Private Shared Function CreateOfficialSeparator() As Control
            Dim host As New ModernPanel With {
                .Margin = Padding.Empty,
                .Padding = Padding.Empty,
                .BackColor = Color.Transparent,
                .BackColor1 = Color.Transparent,
                .BorderSize = 0
            }
            Dim line As New ModernPanel With {
                .BackColor = Color.Transparent,
                .BackColor1 = Color.FromArgb(58, 220, 220, 220),
                .BorderSize = 0
            }
            line.Anchor = AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top
            host.Controls.Add(line)
            AddHandler host.Layout,
                Sub(sender, e)
                    Dim size = DirectCast(host, Control).ClientSize
                    DirectCast(line, Control).SetBounds(0, Math.Max(0, (size.Height - 1) \ 2),
                        size.Width, 1)
                End Sub
            Return host
        End Function

        Private Shared Function BuildOfficialModeHeader(title As String, description As String,
                                                        switchControl As LakeUI.BooleanSwitch,
                                                        stateControl As Control,
                                                        Optional halfSwitch As LakeUI.BooleanSwitch = Nothing,
                                                        Optional stateWidth As Single = 112.0F,
                                                        Optional trailingSwitch As LakeUI.BooleanSwitch = Nothing,
                                                        Optional trailingLabel As HtmlColorLabel = Nothing) As Control
            Dim titleLabel = CreateTextLabel(title, 12.0F, FontStyle.Regular, UiText)
            titleLabel.Margin = Padding.Empty
            titleLabel.TextAlign = ContentAlignment.MiddleLeft
            Dim titleWidth = Math.Max(84, MeasureTextWidth96(title, titleLabel.Font) + 4)
            Dim row As ModernHorizontalPanel
            Dim halfLabel As LakeTextLabel = Nothing
            If trailingSwitch IsNot Nothing Then
                If trailingLabel Is Nothing Then
                    trailingLabel = CreateWorkbenchHint("快速模式")
                End If
                trailingLabel.AutoSize = False
                trailingLabel.Dock = DockStyle.Fill
                trailingLabel.Margin = Padding.Empty
                trailingLabel.Padding = Padding.Empty
                trailingLabel.TextAlign = HtmlColorLabel.TextAlignEnum.MiddleRight
                trailingLabel.InfoIconPosition = HtmlColorLabel.InfoIconPositionEnum.End
                trailingLabel.InfoIconTextGap = 6
                Dim trailingLabelWidth = Math.Max(80,
                    MeasureTextWidth96(trailingLabel.Text, trailingLabel.Font) + 34)
                row = New ModernHorizontalPanel(
                    CSng(titleWidth), CSng(UiColumnGap), 40.0F, -1.0F, 10.0F,
                    CSng(trailingLabelWidth), 6.0F, 40.0F, 12.0F, CSng(stateWidth))
            ElseIf halfSwitch Is Nothing Then
                row = New ModernHorizontalPanel(
                    CSng(titleWidth), CSng(UiColumnGap), 40.0F, -1.0F, CSng(stateWidth))
            Else
                halfLabel = CreateTextLabel("半精度推理", 11.0F, FontStyle.Regular, UiTextSecondary)
                halfLabel.AutoSize = False
                halfLabel.Dock = DockStyle.Fill
                halfLabel.TextAlign = ContentAlignment.MiddleCenter
                halfLabel.Margin = Padding.Empty
                halfLabel.InfoIconPosition = HtmlColorLabel.InfoIconPositionEnum.End
                halfLabel.InfoIconColor = UiTextSecondary
                halfLabel.InfoIconTextGap = 6
                halfLabel.ToolTipMaxWidth = 480
                halfLabel.ToolTipText = title & "精度说明" & Environment.NewLine &
                    "开启：优先 FP16，速度更快，可处理高位深输入/输出，但不等于完整 16bit 计算精度。" & Environment.NewLine &
                    "关闭：使用 FP32，适合尽量保留 12bit/16bit 细节，或半精度模型不稳定的情况。" & Environment.NewLine &
                    "超分与补帧分别设置；组合任务需要高精度时，应同时关闭两处半精度。" & Environment.NewLine &
                    "10bit/12bit 输出还需高位深后端及对应编码格式；仅改变输出位深不能恢复已丢失的信息。" & Environment.NewLine &
                    "固定精度 ONNX/预构建 Engine 受模型限制，需使用对应精度的模型或重新构建。"
                Dim halfLabelWidth = Math.Max(96,
                    MeasureTextWidth96(halfLabel.Text, halfLabel.Font) + 34)
                row = New ModernHorizontalPanel(
                    CSng(titleWidth), CSng(UiColumnGap), 40.0F, 12.0F, CSng(halfLabelWidth), 6.0F, 40.0F, -1.0F,
                    CSng(stateWidth))
            End If
            switchControl.Anchor = AnchorStyles.None
            switchControl.Margin = Padding.Empty
            Dim descriptionLabel = CreateOfficialCaption(description)
            descriptionLabel.TextAlign = ContentAlignment.MiddleLeft
            descriptionLabel.Margin = New Padding(14, 0, 0, 0)
            Dim stateLabel = TryCast(stateControl, HtmlColorLabel)
            If stateLabel IsNot Nothing Then
                stateLabel.Dock = DockStyle.Fill
                stateLabel.Margin = Padding.Empty
                stateLabel.Padding = Padding.Empty
                stateLabel.AutoSize = False
                stateLabel.TextAlign = HtmlColorLabel.TextAlignEnum.MiddleRight
            Else
                Dim stateButton = TryCast(stateControl, ModernButton)
                If stateButton IsNot Nothing Then
                    ' ModernButton 的单行绘制路径默认不启用 wordWrap；透明化后只作为右侧状态文本使用。
                    stateButton.Dock = DockStyle.Fill
                    stateButton.Margin = Padding.Empty
                    stateButton.Padding = Padding.Empty
                    stateButton.AutoSize = False
                    stateButton.Font = New Font("Microsoft YaHei UI", 10.0F, FontStyle.Bold)
                    stateButton.TextAlign = ModernButton.TextAlignEnum.Right
                    stateButton.BackColor = Color.Transparent
                    stateButton.BackColor1 = Color.Transparent
                    stateButton.BackColor2 = Color.Transparent
                    stateButton.HoverBackColor1 = Color.Transparent
                    stateButton.HoverBackColor2 = Color.Transparent
                    stateButton.PressedBackColor1 = Color.Transparent
                    stateButton.PressedBackColor2 = Color.Transparent
                    stateButton.BorderColor = Color.Transparent
                    stateButton.HoverBorderColor = Color.Transparent
                    stateButton.PressedBorderColor = Color.Transparent
                    stateButton.BorderSize = 0
                    stateButton.BorderRadius = 0
                    stateButton.RippleEnabled = False
                    stateButton.HoldClickEnabled = False
                    stateButton.TabStop = False
                End If
            End If
            row.AddColumn(titleLabel, 0)
            row.AddColumn(switchControl, 2)
            If trailingSwitch IsNot Nothing Then
                trailingSwitch.Anchor = AnchorStyles.None
                trailingSwitch.Margin = Padding.Empty
                row.AddColumn(descriptionLabel, 3)
                row.AddColumn(trailingLabel, 5)
                row.AddColumn(trailingSwitch, 7)
                row.AddColumn(stateControl, 9)
            ElseIf halfSwitch Is Nothing Then
                row.AddColumn(descriptionLabel, 3)
                row.AddColumn(stateControl, 4)
            Else
                halfSwitch.Anchor = AnchorStyles.None
                halfSwitch.Margin = Padding.Empty
                row.AddColumn(halfLabel, 4)
                row.AddColumn(halfSwitch, 6)
                row.AddColumn(descriptionLabel, 7)
                row.AddColumn(stateControl, 8)
            End If
            Return row
        End Function

        Private Shared Sub AddWorkbenchControl(root As DpiLayoutPanel, control As Control,
                                               top As Integer, height As Integer,
                                               leftRatio As Single, rightRatio As Single,
                                               Optional leftOffset As Integer = 0,
                                               Optional rightOffset As Integer = 0)
            control.Dock = DockStyle.None
            control.Anchor = AnchorStyles.Top Or AnchorStyles.Left
            Dim arrange =
                Sub()
                    Dim width = DirectCast(root, Control).ClientSize.Width
                    Dim left = CInt(Math.Round(width * leftRatio)) + root.ScaleX(leftOffset)
                    Dim right = CInt(Math.Round(width * rightRatio)) + root.ScaleX(rightOffset)
                    control.SetBounds(left, root.ScaleY(top), Math.Max(0, right - left), root.ScaleY(height))
                End Sub
            root.Controls.Add(control)
            AddHandler root.Layout, Sub(sender, e) arrange()
            arrange()
        End Sub

        Private Shared Sub AddWorkbenchRow(root As DpiLayoutPanel, control As Control,
                                           top As Integer, height As Integer)
            AddWorkbenchControl(root, control, top, height, 0.0F, 1.0F)
        End Sub

        ''' <summary>参照 3FUI 编码队列：固定列按 DPI 换算，首列使用视口的剩余宽度。</summary>
        Private Shared Sub ConfigureDpiListColumns(list As UltraDetailListView, minimumFirstWidth As Integer)
            Dim lastScale As Double = 1.0R
            Dim arrange As Action =
                Sub()
                    If list.IsDisposed OrElse list.Columns.Count = 0 Then Return
                    Dim scale = If(list.IsHandleCreated, CDbl(LakeUI.D3D_D2DInterop.GetCurrentDpiScale(list)), 1.0R)
                    list.BeginUpdate()
                    Try
                        Dim fixedWidth = 0
                        For index = 1 To list.Columns.Count - 1
                            ' 保留用户拖动后的宽度，只在 DPI 改变时按比例换算。
                            If Math.Abs(scale - lastScale) > 0.001R Then
                                list.Columns(index).Width = CInt(Math.Round(list.Columns(index).Width * scale / lastScale))
                            End If
                            fixedWidth += list.Columns(index).Width
                        Next
                        lastScale = scale
                        Dim pixels As Control = list
                        list.Columns(0).Width = Math.Max(CInt(Math.Round(minimumFirstWidth * scale)),
                            pixels.ClientSize.Width - pixels.Padding.Horizontal - CInt(Math.Round(18 * scale)) - fixedWidth)
                    Finally
                        list.EndUpdate()
                    End Try
                End Sub
            AddHandler list.HandleCreated, Sub(sender, e) arrange()
            AddHandler list.ClientSizeChanged, Sub(sender, e) arrange()
            AddHandler list.DpiChangedAfterParent, Sub(sender, e) arrange()
            arrange()
        End Sub

        ''' <summary>对齐 3FUI 准备文件页的半透明列表；保留各页面的列、行高和交互配置。</summary>
        Private Sub ConfigureTransparentListAppearance(list As UltraDetailListView)
            list.BackColor = Color.Transparent
            list.BackgroundColor = UiSurface
            list.BackgroundSource = ModernPanel1
            list.BorderColor = Color.Transparent
            list.BorderSize = 0
            list.BorderRadius = 10
            list.HeaderBackColor = Color.Transparent
            list.HeaderForeColor = UiTextSecondary
            list.HeaderBorderColor = UiSurface
            list.HeaderBorderWidth = 2
            list.ItemForeColor = UiTextSecondary
            list.ItemHoverBackColor = UiSurfaceHover
            list.ItemSelectedBackColor = UiSurface
            list.ItemCornerRadius = 10
            ' 准备文件页不使用分组；下载页的分组也不能沿用 LakeUI 的不透明默认值。
            list.GroupBackColor = UiSurfaceDark
            list.GroupForeColor = UiText
            list.GroupBorderColor = UiSurface
            list.ScrollBarWidth = 10
            list.ScrollBarTrackColor = UiSurface
            list.ScrollBarThumbColor = UiScrollThumb
            list.ScrollBarThumbHoverColor = UiScrollThumbHover
        End Sub

        ''' <summary>
        ''' 按 LakeUI V5 的显式 BackgroundSource 语义，为滚动页内的每个 GPU 控件
        ''' 注册同一个稳定背景源，减少嵌套层级之间的取景差异。滚动时仍需通过
        ''' 渲染事务同步位置变化和子表面的背景提交。
        ''' </summary>
        Private Shared Sub BindScrollableGpuBackgroundSources(root As Control, source As Control)
            If root Is Nothing OrElse source Is Nothing Then Return

            Dim provider = TryCast(root, D3D_IBackgroundSourceProvider)
            If provider IsNot Nothing Then
                Dim currentSource As Control = Nothing
                If Not provider.TryGetBackgroundSource(currentSource) OrElse currentSource Is Nothing Then
                    Dim sourceProperty = root.GetType().GetProperty(
                        "BackgroundSource", BindingFlags.Instance Or BindingFlags.Public)
                    If sourceProperty IsNot Nothing AndAlso sourceProperty.CanWrite AndAlso
                       sourceProperty.PropertyType.IsAssignableFrom(source.GetType()) Then
                        sourceProperty.SetValue(root, source)
                    End If
                End If
            End If

            For Each child As Control In root.Controls
                BindScrollableGpuBackgroundSources(child, source)
            Next
        End Sub

        ''' <summary>BooleanSwitch 按宿主窗口的实际 DPI 重新计算尺寸（96 DPI 基准为 38×20）。</summary>
        Private Shared Sub ConfigureDpiSwitch(switchControl As LakeUI.BooleanSwitch)
            switchControl.TrackColorOn = UiAccent
            switchControl.HoverTrackColorOn = UiAccentHover
            switchControl.PressedTrackColorOn = UiAccentPressed
            switchControl.TrackColorOff = Color.FromArgb(63, 73, 86)
            switchControl.HoverTrackColorOff = Color.FromArgb(76, 88, 103)
            switchControl.PressedTrackColorOff = Color.FromArgb(52, 62, 74)
            switchControl.KnobColor = Color.FromArgb(245, 248, 251)
            switchControl.HoverKnobColor = Color.White
            switchControl.PressedKnobColor = Color.FromArgb(225, 232, 240)
            switchControl.BorderColor = Color.Transparent
            switchControl.BorderSize = 0
            Dim applySize As Action =
                Sub()
                    Dim ancestor = switchControl.Parent
                    While ancestor IsNot Nothing AndAlso Not TypeOf ancestor Is DpiLayoutPanel
                        ancestor = ancestor.Parent
                    End While
                    Dim layout = TryCast(ancestor, DpiLayoutPanel)
                    If layout IsNot Nothing Then
                        switchControl.Size = New Size(layout.ScaleX(38), layout.ScaleY(20))
                    Else
                        switchControl.Size = New Size(38, 20)
                    End If
                End Sub
            AddHandler switchControl.HandleCreated, Sub(sender, e) applySize()
            AddHandler switchControl.DpiChangedAfterParent, Sub(sender, e) applySize()
            AddHandler switchControl.ParentChanged, Sub(sender, e) applySize()
            applySize()
        End Sub

        ''' <summary>统一动作按钮：按文字实际宽度决定按钮宽度，避免中文按钮被裁切。</summary>
        Friend Shared Function ConfigureActionButton(button As ModernButton, text As String,
                                                     primary As Boolean,
                                                     Optional minimumWidth As Integer =
                                                         LakeParameterFormStandard.ButtonMinWidth,
                                                     Optional height As Integer = UiControlHeight) As Integer
            button.AutoSize = False
            button.Text = text
            button.Font = New Font("Microsoft YaHei UI", 10.0F, FontStyle.Regular)
            If primary Then
                ConfigurePrimaryButton(button)
            Else
                ConfigureSecondaryButton(button)
            End If
            Dim width = LakeParameterFormStandard.MeasureButtonWidth(text, button.Font, minimumWidth)
            button.MinimumSize = New Size(width, height)
            button.Size = New Size(width, height)
            Return width
        End Function

        Private Shared Function EscapeHtml(text As String) As String
            If String.IsNullOrEmpty(text) Then
                Return text
            End If
            Return text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
        End Function

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                RemoveHandler _config.Saved, AddressOf OnConfigurationSaved
                CloseModelMenuToolTip()
                CloseUserModelContextMenu()
                CloseDownloadModelContextMenu()
                _panelProcessLifetime.Dispose()
                StopEnvironmentCheck(5000)
                ' LakeUI 5.x 在 TabControl 隐藏时会重新显示当前绑定页。
                ' 先解除绑定，避免父窗体销毁期间访问已经 Dispose 的 ModernPanel。
                Try
                    For Each tab In _tabs.Items
                        tab.BoundControl = Nothing
                    Next
                Catch
                End Try
                If Current Is Me Then
                    Current = Nothing
                End If
                Try
                    _statusClearTimer.Stop()
                    _statusClearTimer.Dispose()
                Catch
                End Try
                Try
                    _queueMenuTimer.Stop()
                    _queueMenuTimer.Dispose()
                Catch
                End Try
                If _engine IsNot Nothing Then
                    Try
                        _engine.Dispose()
                    Catch
                    End Try
                    _engine = Nothing
                End If
                If _lastPreviewImage IsNot Nothing Then
                    Try
                        PixelPreviewImage.SetImage(_picPreview, Nothing)
                        _lastPreviewImage.Dispose()
                    Catch
                    End Try
                    _lastPreviewImage = Nothing
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        Private Sub ShowStatus(text As String, error_ As Boolean)
            If Not _uiReady Then
                Return
            End If
            Try
                If IsHandleCreated Then
                    BeginInvoke(New Action(Sub() SetStatus(text, error_)))
                Else
                    SetStatus(text, error_)
                End If
            Catch
            End Try
        End Sub

        Private Sub SetStatus(text As String, error_ As Boolean)
            _statusHasTransientMessage = True
            If error_ Then
                _lblStatus.Text = "<font color=#E07878>" & EscapeHtml(text) & "</font>"
            Else
                _lblStatus.Text = "<font color=#96D2A0>" & EscapeHtml(text) & "</font>"
            End If
            ' 错误提示（如"超分和补帧不能同时开启"）5 秒后自动消失
            If error_ Then
                Try
                    _statusClearTimer.Stop()
                    _statusClearTimer.Start()
                Catch
                End Try
            End If
        End Sub

        ''' <summary>状态栏空闲时恢复简洁状态；处理程序缺失时才显示路径，临时提示优先。</summary>
        Private Sub SetIdleStatus()
            Dim programMissing = Not File.Exists(_config.ExePath)
            If programMissing Then
                _lblStatus.Text = "<font color=#E07878>处理程序缺失：" &
                    EscapeHtml(_config.ExePath) & "</font>"
            Else
                _lblStatus.Text = "<font color=#888888>就绪</font>"
            End If
        End Sub

    End Class

End Namespace
