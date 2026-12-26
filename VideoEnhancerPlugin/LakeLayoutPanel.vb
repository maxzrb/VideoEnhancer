Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Reflection
Imports System.Windows.Forms
Imports LakeUI

Namespace videoenhancer

    ''' <summary>兼容旧 ContentAlignment 调用点的 LakeUI 文本标签。</summary>
    Friend Class LakeTextLabel
        Inherits HtmlColorLabel

        Public Shadows Property TextAlign As ContentAlignment
            Get
                Select Case MyBase.TextAlign
                    Case HtmlColorLabel.TextAlignEnum.TopLeft : Return ContentAlignment.TopLeft
                    Case HtmlColorLabel.TextAlignEnum.TopRight : Return ContentAlignment.TopRight
                    Case HtmlColorLabel.TextAlignEnum.MiddleLeft : Return ContentAlignment.MiddleLeft
                    Case HtmlColorLabel.TextAlignEnum.Center : Return ContentAlignment.MiddleCenter
                    Case HtmlColorLabel.TextAlignEnum.MiddleRight : Return ContentAlignment.MiddleRight
                    Case HtmlColorLabel.TextAlignEnum.BottomLeft : Return ContentAlignment.BottomLeft
                    Case HtmlColorLabel.TextAlignEnum.BottomRight : Return ContentAlignment.BottomRight
                    Case Else : Return ContentAlignment.MiddleLeft
                End Select
            End Get
            Set(value As ContentAlignment)
                Dim mapped As HtmlColorLabel.TextAlignEnum
                Select Case value
                    Case ContentAlignment.TopLeft : mapped = HtmlColorLabel.TextAlignEnum.TopLeft
                    Case ContentAlignment.TopRight : mapped = HtmlColorLabel.TextAlignEnum.TopRight
                    Case ContentAlignment.MiddleLeft : mapped = HtmlColorLabel.TextAlignEnum.MiddleLeft
                    Case ContentAlignment.MiddleCenter : mapped = HtmlColorLabel.TextAlignEnum.Center
                    Case ContentAlignment.MiddleRight : mapped = HtmlColorLabel.TextAlignEnum.MiddleRight
                    Case ContentAlignment.BottomLeft : mapped = HtmlColorLabel.TextAlignEnum.BottomLeft
                    Case ContentAlignment.BottomRight : mapped = HtmlColorLabel.TextAlignEnum.BottomRight
                    Case Else : mapped = HtmlColorLabel.TextAlignEnum.MiddleLeft
                End Select
                MyBase.TextAlign = mapped
            End Set
        End Property
    End Class

    ''' <summary>
    ''' 修正 LakeUI 5.1+ ModernComboBox 在控件先以默认窄尺寸选中项目、随后由布局
    ''' 扩宽时保留旧横向滚动偏移的问题。只读下拉框应始终从文本开头显示选项。
    ''' </summary>
    Friend Class LakeComboBox
        Inherits ModernComboBox

        Private Shared ReadOnly TextRendererField As FieldInfo =
            GetType(ModernComboBox).GetField("_textRenderer",
                BindingFlags.Instance Or BindingFlags.NonPublic)

        Public Sub New()
            AddHandler SelectedIndexChanged, Sub(sender, e) ResetTextViewport()
            AddHandler TextChanged, Sub(sender, e) ResetTextViewport()
        End Sub

        Protected Overrides Sub OnSizeChanged(e As EventArgs)
            MyBase.OnSizeChanged(e)
            ResetTextViewport()
        End Sub

        Protected Overrides Sub OnFontChanged(e As EventArgs)
            MyBase.OnFontChanged(e)
            ResetTextViewport()
        End Sub

        Private Sub ResetTextViewport()
            If Editable Then Return
            Try
                If TextRendererField Is Nothing Then Return
                Dim renderer = TextRendererField.GetValue(Me)
                If renderer Is Nothing Then Return
                Dim scrollField = renderer.GetType().GetField("_scrollXOffset",
                    BindingFlags.Instance Or BindingFlags.NonPublic)
                If scrollField IsNot Nothing Then scrollField.SetValue(renderer, 0)
            Catch
                ' LakeUI 内部字段变化时不影响下拉框的正常交互。
            End Try
        End Sub
    End Class

    ''' <summary>记录框架实际缩放比例，供手动布局从 96 DPI 设计尺寸重新计算边界。</summary>
    Friend Class DpiLayoutPanel
        Inherits ModernPanel

        Private _layoutScale As New SizeF(1.0F, 1.0F)

        ' 5.602 的界面倍率独立于 WinForms DPI，旧框架没有这个属性。
        Friend Shared ReadOnly HasUiScale As Boolean = GetType(GlobalOptions).GetProperty("UIScale") IsNot Nothing
        Private Shared ReadOnly ReadUiScale As Func(Of Single) = CreateUiScaleReader()

        Private Shared Function CreateUiScaleReader() As Func(Of Single)
            Dim getter = GetType(GlobalOptions).GetProperty("UIScale")?.GetMethod
            If getter Is Nothing Then Return Function() 1.0F
            Return getter.CreateDelegate(Of Func(Of Single))()
        End Function

        Friend ReadOnly Property DpiFactor As SizeF
            Get
                Return _layoutScale
            End Get
        End Property

        Friend ReadOnly Property LayoutScale As SizeF
            Get
                Dim zoom = ReadUiScale()
                Return New SizeF(_layoutScale.Width * zoom, _layoutScale.Height * zoom)
            End Get
        End Property

        Friend Sub PrepareDynamicRow(dpi As SizeF, owner As Control)
            ' 新版 LakeUI 在挂到已创建窗口时自动处理子控件，仅同步手工列宽所需的 DPI。
            If HasUiScale AndAlso owner.FindForm()?.IsHandleCreated = True Then
                _layoutScale = dpi
            Else
                Scale(dpi)
            End If
        End Sub

        Friend Function ScaleX(value As Integer) As Integer
            Return CInt(Math.Round(value * CDbl(LayoutScale.Width)))
        End Function

        Friend Function ScaleY(value As Integer) As Integer
            Return CInt(Math.Round(value * CDbl(LayoutScale.Height)))
        End Function

        Protected Overrides Sub ScaleControl(factor As SizeF, specified As BoundsSpecified)
            ' 必须在基类触发布局之前更新比例；窗口拉伸不会调用 DPI 缩放。
            ' WinForms 可能分开缩放位置与尺寸，只累计尺寸轴，避免同一轮缩放被计算两次。
            _layoutScale = New SizeF(
                _layoutScale.Width * If((specified And BoundsSpecified.Width) <> 0, factor.Width, 1.0F),
                _layoutScale.Height * If((specified And BoundsSpecified.Height) <> 0, factor.Height, 1.0F))
            MyBase.ScaleControl(factor, specified)
        End Sub
    End Class

    Friend Module LayoutMeasurements
        Friend Function MeasureTextWidth96(text As String, font As Font) As Integer
            Using bitmap As New Bitmap(1, 1)
                bitmap.SetResolution(96.0F, 96.0F)
                Using measureGraphics = Graphics.FromImage(bitmap)
                    Return CInt(Math.Ceiling(measureGraphics.MeasureString(text, font).Width))
                End Using
            End Using
        End Function
    End Module

    ''' <summary>
    ''' LakeUI 原生网格容器。它只计算子控件边界，不绘制任何内容，
    ''' 因此背景、滚动条和 GPU 表面仍由 ModernPanel 统一处理。
    ''' </summary>
    Friend Class ModernGridPanel
        Inherits DpiLayoutPanel

        Private NotInheritable Class Placement
            Public Property Column As Integer
            Public Property Row As Integer
            Public Property ColumnSpan As Integer = 1
            Public Property RowSpan As Integer = 1
        End Class

        Private ReadOnly _placements As New Dictionary(Of Control, Placement)()

        Public Sub New()
            LayoutMode = ModernPanel.LayoutModeEnum.Absolute
            BackColor = Color.Transparent
            BackColor1 = Color.Transparent
            BorderSize = 0
            ' 纯布局容器不建立自己的GPU表面，子控件继续使用宿主背景源。
            TransparentRenderMode = ModernPanel.TransparentRenderModeEnum.SkipWhenFullyTransparent
            Margin = Padding.Empty
            Padding = Padding.Empty
        End Sub

        Public Property ColumnCount As Integer = 1
        Public Property RowCount As Integer = 1
        Public ReadOnly Property ColumnStyles As New List(Of ColumnStyle)()
        Public ReadOnly Property RowStyles As New List(Of RowStyle)()

        Public Sub AddAt(control As Control, column As Integer, row As Integer)
            If control Is Nothing Then Return
            Dim placement = GetOrCreatePlacement(control)
            placement.Column = Math.Max(0, column)
            placement.Row = Math.Max(0, row)
            control.Dock = DockStyle.None
            If Not Controls.Contains(control) Then Controls.Add(control)
            PerformLayout()
        End Sub

        Public Sub SetColumnSpan(control As Control, span As Integer)
            If control Is Nothing Then Return
            Dim placement = GetOrCreatePlacement(control)
            placement.ColumnSpan = Math.Max(1, span)
            If Not Controls.Contains(control) Then Controls.Add(control)
            PerformLayout()
        End Sub

        Public Sub SetRowSpan(control As Control, span As Integer)
            If control Is Nothing Then Return
            Dim placement = GetOrCreatePlacement(control)
            placement.RowSpan = Math.Max(1, span)
            If Not Controls.Contains(control) Then Controls.Add(control)
            PerformLayout()
        End Sub

        Private Function GetOrCreatePlacement(control As Control) As Placement
            Dim placement As Placement = Nothing
            If Not _placements.TryGetValue(control, placement) Then
                placement = New Placement()
                _placements(control) = placement
            End If
            Return placement
        End Function

        Protected Overrides Sub OnControlRemoved(e As ControlEventArgs)
            If e.Control IsNot Nothing AndAlso _placements IsNot Nothing Then _placements.Remove(e.Control)
            MyBase.OnControlRemoved(e)
        End Sub

        Private Shared Function ResolveColumnSizes(styles As List(Of ColumnStyle), count As Integer,
                                                   available As Integer, scale As Single) As Integer()
            Dim actualCount = Math.Max(1, count)
            Dim sizes(actualCount - 1) As Integer
            Dim fixedTotal As Single = 0
            Dim percentTotal As Single = 0
            For i As Integer = 0 To actualCount - 1
                Dim style = If(i < styles.Count, styles(i), New ColumnStyle(SizeType.Percent, 100.0F / actualCount))
                If style.SizeType = SizeType.Absolute Then
                    fixedTotal += Math.Max(0, style.Width * scale)
                ElseIf style.SizeType = SizeType.Percent Then
                    percentTotal += Math.Max(0, style.Width)
                Else
                    percentTotal += 1.0F
                End If
            Next
            Dim remaining = Math.Max(0, available - CInt(Math.Round(fixedTotal)))
            Dim used As Integer = 0
            For i As Integer = 0 To actualCount - 1
                Dim style = If(i < styles.Count, styles(i), New ColumnStyle(SizeType.Percent, 100.0F / actualCount))
                Dim size As Integer
                If style.SizeType = SizeType.Absolute Then
                    size = Math.Max(0, CInt(Math.Round(style.Width * scale)))
                Else
                    Dim weight = If(style.SizeType = SizeType.Percent, Math.Max(0, style.Width), 1.0F)
                    size = If(percentTotal > 0, CInt(Math.Round(remaining * weight / percentTotal)), 0)
                End If
                If i = actualCount - 1 Then size = Math.Max(0, available - used)
                sizes(i) = size
                used += size
            Next
            Return sizes
        End Function

        Private Shared Function ResolveRowSizes(styles As List(Of RowStyle), count As Integer,
                                                 available As Integer, scale As Single) As Integer()
            Dim actualCount = Math.Max(1, count)
            Dim sizes(actualCount - 1) As Integer
            Dim fixedTotal As Single = 0
            Dim percentTotal As Single = 0
            For i As Integer = 0 To actualCount - 1
                Dim style = If(i < styles.Count, styles(i), New RowStyle(SizeType.Percent, 100.0F / actualCount))
                If style.SizeType = SizeType.Absolute Then
                    fixedTotal += Math.Max(0, style.Height * scale)
                ElseIf style.SizeType = SizeType.Percent Then
                    percentTotal += Math.Max(0, style.Height)
                Else
                    percentTotal += 1.0F
                End If
            Next
            Dim remaining = Math.Max(0, available - CInt(Math.Round(fixedTotal)))
            Dim used As Integer = 0
            For i As Integer = 0 To actualCount - 1
                Dim style = If(i < styles.Count, styles(i), New RowStyle(SizeType.Percent, 100.0F / actualCount))
                Dim size As Integer
                If style.SizeType = SizeType.Absolute Then
                    size = Math.Max(0, CInt(Math.Round(style.Height * scale)))
                Else
                    Dim weight = If(style.SizeType = SizeType.Percent, Math.Max(0, style.Height), 1.0F)
                    size = If(percentTotal > 0, CInt(Math.Round(remaining * weight / percentTotal)), 0)
                End If
                If i = actualCount - 1 Then size = Math.Max(0, available - used)
                sizes(i) = size
                used += size
            Next
            Return sizes
        End Function

        Protected Overrides Sub OnLayout(levent As LayoutEventArgs)
            MyBase.OnLayout(levent)
            ' ModernPanel 的基类构造函数可能在派生字段初始化前触发布局。
            If _placements Is Nothing OrElse _placements.Count = 0 Then Return

            Dim display = DisplayRectangle
            Dim columns = ResolveColumnSizes(ColumnStyles, ColumnCount, display.Width, LayoutScale.Width)
            Dim rows = ResolveRowSizes(RowStyles, RowCount, display.Height, LayoutScale.Height)
            Dim columnOffsets(Math.Max(0, columns.Length - 1)) As Integer
            Dim rowOffsets(Math.Max(0, rows.Length - 1)) As Integer
            For i As Integer = 1 To columns.Length - 1
                columnOffsets(i) = columnOffsets(i - 1) + columns(i - 1)
            Next
            For i As Integer = 1 To rows.Length - 1
                rowOffsets(i) = rowOffsets(i - 1) + rows(i - 1)
            Next

            For Each pair In _placements
                Dim control = pair.Key
                If control.IsDisposed Then Continue For
                Dim placement = pair.Value
                Dim c = Math.Min(Math.Max(0, placement.Column), columns.Length - 1)
                Dim r = Math.Min(Math.Max(0, placement.Row), rows.Length - 1)
                Dim cEnd = Math.Min(columns.Length, c + Math.Max(1, placement.ColumnSpan))
                Dim rEnd = Math.Min(rows.Length, r + Math.Max(1, placement.RowSpan))
                Dim bounds = New Rectangle(display.Left + columnOffsets(c),
                                           display.Top + rowOffsets(r),
                                           Math.Max(0, columnOffsets(cEnd - 1) + columns(cEnd - 1) - columnOffsets(c)),
                                           Math.Max(0, rowOffsets(rEnd - 1) + rows(rEnd - 1) - rowOffsets(r)))
                Dim margin = control.Margin
                bounds = New Rectangle(bounds.Left + margin.Left,
                                       bounds.Top + margin.Top,
                                       Math.Max(0, bounds.Width - margin.Horizontal),
                                       Math.Max(0, bounds.Height - margin.Vertical))
                control.SetBounds(bounds.Left, bounds.Top, bounds.Width, bounds.Height)
            Next
        End Sub
    End Class

    ''' <summary>固定/比例列布局，用于 LakeUI 控件之间的横向字段行。</summary>
    Friend Class ModernHorizontalPanel
        Inherits DpiLayoutPanel

        Public Property ContentTop As Integer = 0

        Private ReadOnly _columns As Single()
        Private ReadOnly _columnByControl As New Dictionary(Of Control, Integer)()

        Public Sub New(ParamArray columns As Single())
            _columns = If(columns, Array.Empty(Of Single)())
            LayoutMode = ModernPanel.LayoutModeEnum.Absolute
            BackColor = Color.Transparent
            BackColor1 = Color.Transparent
            BorderSize = 0
            ' 纯布局容器不建立自己的GPU表面，子控件继续使用宿主背景源。
            TransparentRenderMode = ModernPanel.TransparentRenderModeEnum.SkipWhenFullyTransparent
            Margin = Padding.Empty
            Padding = Padding.Empty
        End Sub

        Public Sub AddColumn(control As Control, columnIndex As Integer)
            If control Is Nothing Then Return
            control.Dock = DockStyle.None
            _columnByControl(control) = Math.Max(0, columnIndex)
            If Not Controls.Contains(control) Then Controls.Add(control)
            PerformLayout()
        End Sub

        Protected Overrides Sub OnLayout(levent As LayoutEventArgs)
            MyBase.OnLayout(levent)
            ' ModernPanel 的基类构造函数可能在派生字段初始化前触发布局。
            If _columns Is Nothing OrElse _columns.Length = 0 OrElse
               _columnByControl Is Nothing OrElse _columnByControl.Count = 0 Then Return
            Dim availableWidth = Math.Max(0, DisplayRectangle.Width)
            If availableWidth = 0 Then Return
            Dim fixedWidth As Single = 0
            Dim totalWeight As Single = 0
            For Each column In _columns
                If column >= 0 Then fixedWidth += column * LayoutScale.Width Else totalWeight += -column
            Next
            Dim remaining = Math.Max(0.0F, availableWidth - fixedWidth)
            Dim widths(_columns.Length - 1) As Integer
            Dim used As Integer = 0
            For i As Integer = 0 To _columns.Length - 1
                Dim width = If(_columns(i) >= 0, _columns(i) * LayoutScale.Width,
                              If(totalWeight > 0, remaining * (-_columns(i)) / totalWeight, 0.0F))
                If i = _columns.Length - 1 Then
                    widths(i) = Math.Max(0, availableWidth - used)
                Else
                    widths(i) = Math.Max(0, CInt(Math.Round(width)))
                End If
                used += widths(i)
            Next
            For Each pair In _columnByControl
                Dim index = Math.Min(Math.Max(0, pair.Value), widths.Length - 1)
                Dim left = DisplayRectangle.Left
                For i As Integer = 0 To index - 1
                    left += widths(i)
                Next
                Dim margin = pair.Key.Margin
                Dim width = Math.Max(0, widths(index) - margin.Horizontal)
                Dim scaledContentTop = CInt(Math.Round(ContentTop * LayoutScale.Height))
                Dim contentHeight = Math.Max(0, DisplayRectangle.Height - scaledContentTop)
                Dim height = Math.Max(0, contentHeight - margin.Vertical)
                If pair.Key.Anchor = AnchorStyles.None Then
                    ' 开关始终从设计尺寸计算，避免切换 DPI 时再次缩放上次取整后的像素值。
                    Dim desired = If(TypeOf pair.Key Is BooleanSwitch,
                                     New Size(ScaleX(38), ScaleY(20)), pair.Key.Size)
                    width = Math.Min(width, desired.Width)
                    height = Math.Min(height, desired.Height)
                    pair.Key.SetBounds(left + margin.Left + Math.Max(0, (widths(index) - width - margin.Horizontal) \ 2),
                                       DisplayRectangle.Top + scaledContentTop + margin.Top +
                                           Math.Max(0, (contentHeight - height - margin.Vertical) \ 2),
                                       width, height)
                Else
                    pair.Key.SetBounds(left + margin.Left, DisplayRectangle.Top + scaledContentTop + margin.Top,
                                       width, height)
                End If
            Next
        End Sub
    End Class

    ''' <summary>参数名的语义色，避免在页面代码里散落颜色常量。</summary>
    Friend Enum LakeParameterTone
        Inference
        Transform
        Temporal
        Hdr
    End Enum

    ''' <summary>
    ''' 3FUI 参数面板的 LakeUI 布局基准。页面留白、字段行高、顶部留白、
    ''' 分组标题间距和控件间隙直接沿用其 96 DPI 设计值；控件宽度按中文前缀
    ''' 与最长的可见选项测量，不再照搬适合短英文参数的 180 DIP。
    ''' </summary>
    Friend NotInheritable Class LakeParameterFormStandard
        Friend Const PagePadding As Integer = 20
        ' 3FUI 各模块页首标题统一从内容顶端 8 DIP 开始，保持紧凑单行。
        Friend Const PageTopInset As Integer = 8
        Friend Const PageLeadHeight As Integer = 32
        Friend Const ButtonMinWidth As Integer = 84
        Friend Const ButtonTextPadding As Integer = 24
        Friend Const ControlHeight As Integer = 32
        Friend Const FieldRowHeight As Integer = 42
        Friend Const FieldTop As Integer = 10
        Friend Const ColumnGap As Integer = 10
        Friend Const SectionTopPadding As Integer = 20
        Friend Const SectionHeight As Integer = 52
        ' 3FUI 在透明窗口样式下把内容根面板内边距收到 10 DIP。
        Friend Const NavigationInset As Integer = 10
        ' 顶部主开关状态使用 9 pt 文字；32 DIP 可容纳真实 HTML 行高，同时保持单行密度。
        Friend Const NavigationHeaderHeight As Integer = 32
        ' 前缀、间隔、文本、左右内边距和下拉箭头合计后向上取整到 4 DIP。
        Friend Const EditorWidth As Integer = 300

        Private Sub New()
        End Sub

        Friend Shared Function ToneColor(tone As LakeParameterTone) As Color
            Select Case tone
                Case LakeParameterTone.Inference : Return Color.Orange
                Case LakeParameterTone.Transform : Return Color.YellowGreen
                Case LakeParameterTone.Temporal : Return Color.MediumPurple
                Case LakeParameterTone.Hdr : Return Color.Violet
                Case Else : Return Color.Silver
            End Select
        End Function

        ''' <summary>
        ''' 计算下拉框至少需要的外宽。LakeUI 的非编辑下拉框把约一个控件高度
        ''' 留给箭头，以及前缀文本、PrefixGap、左右 Padding 和文字安全余量。
        ''' </summary>
        Friend Shared Function MeasureSelectionWidth(prefix As String,
                                                     optionTexts As IEnumerable(Of String),
                                                     font As Font) As Integer
            Dim prefixWidth = If(String.IsNullOrEmpty(prefix), 0,
                TextRenderer.MeasureText(prefix, font, Size.Empty, TextFormatFlags.NoPadding).Width)
            Dim optionWidth = 0
            If optionTexts IsNot Nothing Then
                For Each optionText In optionTexts
                    If String.IsNullOrEmpty(optionText) Then Continue For
                    optionWidth = Math.Max(optionWidth,
                        TextRenderer.MeasureText(optionText, font, Size.Empty, TextFormatFlags.NoPadding).Width)
                Next
            End If
            Dim required = 10 + prefixWidth + 10 + optionWidth + ControlHeight + 10 + 8
            Return ((required + 3) \ 4) * 4
        End Function

        ''' <summary>按 96 DPI 设计字号测量按钮文字，返回含左右留白的 DIP 宽度。</summary>
        Friend Shared Function MeasureButtonWidth(text As String, font As Font,
                                                  Optional minimumWidth As Integer = ButtonMinWidth) As Integer
            If String.IsNullOrEmpty(text) OrElse font Is Nothing Then Return minimumWidth
            Dim designFont As Font = Nothing
            Try
                Dim pixelSize = font.SizeInPoints * 96.0F / 72.0F
                designFont = New Font(font.FontFamily, pixelSize, font.Style, GraphicsUnit.Pixel)
                Dim textWidth = TextRenderer.MeasureText(text, designFont, Size.Empty,
                    TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine).Width
                Return Math.Max(minimumWidth, textWidth + ButtonTextPadding)
            Finally
                If designFont IsNot Nothing Then designFont.Dispose()
            End Try
        End Function
    End Class

End Namespace
