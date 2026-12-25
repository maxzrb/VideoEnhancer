Imports System
Imports System.Reflection
Imports System.Windows.Forms

Namespace videoenhancer

    ''' <summary>
    ''' FFmpegFreeUI (3fui) 插件入口。宿主约定：
    ''' 程序集名 + ".Entry" 的类，注入 SetHost_* 回调后调用静态 Entry() 方法。
    ''' </summary>
    Public Class Entry

        Private Shared _addCustomWinformPanel As Action(Of String, Control)
        Private Shared _subscribeQueueEvents As Action(Of String, Object)

        ' 旧版 3FUI 已加载较早的 LakeUI，默认加载器会拒绝插件编译时引用的较高版本。
        ' 仅在创建本插件面板期间接受宿主已加载的兼容 5.x，不从磁盘另载一份。
        Private Shared Function ResolveHostLakeUi(sender As Object, args As ResolveEventArgs) As Assembly
            If args.RequestingAssembly IsNot GetType(Entry).Assembly OrElse
               New AssemblyName(args.Name).Name <> "LakeUI" Then Return Nothing
            For Each loaded In AppDomain.CurrentDomain.GetAssemblies()
                Dim identity = loaded.GetName()
                If identity.Name = "LakeUI" AndAlso identity.Version.Major = 5 AndAlso
                   identity.Version.Minor >= 602 Then Return loaded
            Next
            Return Nothing
        End Function

        Friend Shared Function CreatePanel(config As PluginConfig, Optional previewOnly As Boolean = False) As UserControl
            AddHandler AppDomain.CurrentDomain.AssemblyResolve, AddressOf ResolveHostLakeUi
            Try
                Return New PluginPanel(config, previewOnly)
            Finally
                RemoveHandler AppDomain.CurrentDomain.AssemblyResolve, AddressOf ResolveHostLakeUi
            End Try
        End Function

        Public Shared Sub SetHost_AddCustomWinformPanel(callback As Action(Of String, Control))
            _addCustomWinformPanel = callback
        End Sub

        Public Shared Sub SetHost_AddCustomWpfPanel(callback As Action(Of String, System.Windows.UIElement))
            ' 本插件只使用 WinForms 面板，忽略 WPF 注入
        End Sub

        Public Shared Sub SetHost_AddMissionToQueueWithArgs(callback As Action(Of String, String, String, String))
            QueueHook.HostAddMissionToQueueWithArgs = callback
        End Sub

        Public Shared Sub SetHost_AddMissionToQueueWith3fuiFile(callback As Action(Of String, String, String, String))
            ' 本插件使用命令行任务，不使用预设文件任务
        End Sub

        Public Shared Sub SetHost_MediaStreamVisualSelector(callback As Action(Of String, Object, Object, Object, String, String, String, String))
            ' 未使用
        End Sub

        Public Shared Sub SetHost_SubscribeQueueEvents(callback As Action(Of String, Object))
            _subscribeQueueEvents = callback
        End Sub

        ''' <summary>宿主在注入回调后调用此方法完成初始化。</summary>
        Public Shared Sub Entry()
            Try
                Dim config = PluginConfig.Load()
                ' 主开关已关闭时也清除旧会话保存的插件替代路径，避免原生工具继续走中转器。
                If Not config.Enabled OrElse HostSettings.EncodingFeature() IsNot Nothing Then HostSettings.ClearPluginProcessOverride(config.ExePath)
                Try
                    QueueHook.PrepareQueueFeature(config.ExePath, restoring:=True)
                Catch ex As Exception
                    System.Diagnostics.Trace.WriteLine("[VideoEnhancer] 恢复队列入口失败：" & ex.Message)
                End Try
                BackendProgress.Attach(_subscribeQueueEvents)
                Dim panel = CreatePanel(config)
                If _addCustomWinformPanel IsNot Nothing Then
                    _addCustomWinformPanel("视频超分", panel)
                End If
            Catch ex As Exception
                System.Diagnostics.Debug.WriteLine("[videoenhancer] 初始化失败: " & ex.ToString())
            End Try
        End Sub

    End Class

End Namespace
