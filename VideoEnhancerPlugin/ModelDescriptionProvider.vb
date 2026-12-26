Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text.Json

Namespace videoenhancer
    Friend NotInheritable Class ModelDescriptionProvider
        Private Shared ReadOnly Introductions As Dictionary(Of String, String) = LoadIntroductions()

        Private Shared Function LoadIntroductions() As Dictionary(Of String, String)
            Using stream = GetType(ModelDescriptionProvider).Assembly.GetManifestResourceStream("VideoEnhancer.ModelIntroductions")
                Dim descriptions = JsonSerializer.Deserialize(Of Dictionary(Of String, String))(stream)
                Return New Dictionary(Of String, String)(descriptions, StringComparer.OrdinalIgnoreCase)
            End Using
        End Function

        ' 内置权重按目录中的完整编号匹配，导入权重按当前文件的内容摘要匹配。
        Friend Shared Function ModelIntroduction(entry As ModelCatalogItem, interpolation As Boolean) As String
            If entry Is Nothing Then Return ""
            Dim imported = String.Equals(entry.Source, "user", StringComparison.OrdinalIgnoreCase)
            Dim key = If(imported OrElse Not String.IsNullOrEmpty(entry.ContentSha256), "sha256:" & entry.ContentSha256, If(entry.Id, "").Replace("\"c, "/"c))
            Dim introduction As String = Nothing
            If Introductions.TryGetValue(key, introduction) Then Return introduction

            If interpolation Then Return "根据前后两帧的运动补出中间画面。"
            If entry.Scale = 1 Then Return "按原尺寸修复画面，保持像素大小。"
            If entry.Scale > 1 Then Return $"把画面的宽和高分别放大到原来的 {entry.Scale} 倍。"
            Return "逐帧处理画面，按所选尺寸输出。"
        End Function

        Friend Shared Function ModelTooltipText(entry As ModelCatalogItem,
                                                  interpolation As Boolean) As String
            If entry Is Nothing Then Return ""
            Dim lines As New List(Of String)()
            Dim source = If(String.Equals(entry.Source, "user", StringComparison.OrdinalIgnoreCase), "用户导入", "")
            lines.Add(If(entry.DisplayName, "") & If(source.Length > 0, " · " & source, ""))
            lines.Add(ModelIntroduction(entry, interpolation))
            Dim details As New List(Of String)()
            If Not String.IsNullOrWhiteSpace(entry.Architecture) Then details.Add(entry.Architecture)
            If Not interpolation AndAlso entry.Scale > 0 Then details.Add("原生 " & entry.Scale.ToString() & "x")
            If details.Count > 0 Then lines.Add(String.Join(" · ", details))
            If entry.Backends IsNot Nothing AndAlso entry.Backends.Length > 0 Then
                lines.Add("支持 " & String.Join(" / ", entry.Backends.Select(Function(value) BackendDisplayName(value))))
            End If
            Return String.Join(Environment.NewLine, lines.Where(Function(line) Not String.IsNullOrWhiteSpace(line)))
        End Function

        Friend Shared Function BackendDisplayName(value As String) As String
            Select Case If(value, "").Trim().ToLowerInvariant()
                Case "ncnn"
                    Return "NCNN"
                Case "cuda"
                    Return "CUDA"
                Case "tensorrt"
                    Return "TensorRT"
                Case "onnx"
                    Return "ONNX"
                Case "flashvsr"
                    Return "FlashVSR"
                Case "basicvsrpp"
                    Return "BasicVSR++"
                Case Else
                    Return If(value, "").Trim()
            End Select
        End Function

    End Class
End Namespace
