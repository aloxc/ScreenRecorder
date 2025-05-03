using System.ComponentModel;

namespace ScreenRecorder.Shortcut
{
    public enum ServiceName
    {
        [Description("傻了吧唧")]
        None = -1,
        [Description("切换配置1")]
        ChangeConfig1 = 1,
        [Description("切换配置2")]
        ChangeConfig2 = 2,
        [Description("切换配置3")]
        ChangeConfig3 = 3,
        [Description("切换配置4")]
        ChangeConfig4 = 4,
        [Description("切换配置5")]
        ChangeConfig5 = 5,
        [Description("切换配置6")]
        ChangeConfig6 = 6,
        [Description("切换配置7")]
        ChangeConfig7 = 7,
        [Description("切换配置8")]
        ChangeConfig8 = 8,
        [Description("切换配置9")]
        ChangeConfig9 = 9,
        [Description("开始/停止录屏")]
        Recording,
        [Description("暂停录屏")]
        Pause,
        [Description("打开输出目录")]
        OpenFolder,
        [Description("显示/隐藏界面")]
        ShowHideUI,
        [Description("打开录制视频")]
        OpenFile,
        [Description("重命名")]
        Rename,
        [Description("删除视频")]
        DeleteVideo,
        [Description("关闭屏幕录像机")]
        CloseApp,
        [Description("选择区域")]
        SelectRegion,
        [Description("删除字幕")]
        RemoveSubtitle
    }
}
