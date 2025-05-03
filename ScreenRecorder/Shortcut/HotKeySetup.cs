using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using GlobalHotKey;
using ScreenRecorder.Extension;
using Keys = System.Windows.Input.Key;
using Modifiers = System.Windows.Input.ModifierKeys;

namespace ScreenRecorder.Shortcut
{
    public class HotKeySetup : IDisposable
    {
        public List<HotkeyModel> AllHotKeys = new List<HotkeyModel>();

        private static HotKeySetup _instance;
        private static readonly object SyncRoot = new object();
        private static AppCommands cmd;

        private HotKeySetup()
        {
            cmd = AppCommands.Instance;
        }

        public static HotKeySetup Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (SyncRoot)
                    {
                        if (_instance == null)
                        {
                            _instance = new HotKeySetup();
                            _instance.AllHotKeys.AddRange(
                                new[]
                                {
                                    new HotkeyModel(
                                        ServiceName.Recording,
                                        Keys.F3,
                                        Modifiers.None,
                                        true,
                                        cmd.StartScreenRecordCommand,
                                        "Icon_Start"
                                    ),
                                    new HotkeyModel(
                                        ServiceName.Pause,
                                        Keys.F4,
                                        Modifiers.None,
                                        true,
                                        cmd.PauseScreenRecordCommand,
                                        "Icon_Pause"
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig1,
                                        Keys.D1,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand,
                                        "Icon_d1",
                                        (int)Keys.D1
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig2,
                                        Keys.D2,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand,
                                        "Icon_d2",
                                        (int)Keys.D2
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig3,
                                        Keys.D3,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand,
                                        "Icon_d3",
                                        (int)Keys.D3
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig4,
                                        Keys.D4,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand,
                                        "Icon_d4",
                                        (int)Keys.D4
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig5,
                                        Keys.D5,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand,
                                        "Icon_d5",
                                        (int)Keys.D5
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig6,
                                        Keys.D6,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand,
                                        "Icon_d6",
                                        (int)Keys.D6
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig7,
                                        Keys.D7,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand,
                                        "Icon_d7",
                                        (int)Keys.D7
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig8,
                                        Keys.D8,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand,
                                        "Icon_d8",
                                        (int)Keys.D8
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig9,
                                        Keys.D9,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand,
                                        "Icon_d9",
                                        (int)Keys.D9
                                    ),
                                    new HotkeyModel(
                                        ServiceName.OpenFolder,
                                        Keys.O,
                                        Modifiers.Alt,
                                        true,
                                        cmd.OpenFolderInWindowExplorerCommand,
                                        "Icon_FolderOpen"
                                    ),
                                    new HotkeyModel(
                                        ServiceName.OpenFile,
                                        Keys.F,
                                        Modifiers.Alt,
                                        true,
                                        cmd.OpenFileCommand,
                                        "Icon_FileOpen"
                                    ),
                                    new HotkeyModel(
                                        ServiceName.DeleteVideo,
                                        Keys.D,
                                        Modifiers.Alt,
                                        true,
                                        cmd.DeleteVideoCommand,
                                        "Icon_Delete"
                                    ),
                                    new HotkeyModel(
                                        ServiceName.Rename,
                                        Keys.R,
                                        Modifiers.Alt,
                                        true,
                                        cmd.OpenRenameWindowCommand,
                                        "Icon_Rename"
                                    ),
                                    new HotkeyModel(
                                        ServiceName.SelectRegion,
                                        Keys.A,
                                        Modifiers.Alt,
                                        true,
                                        cmd.SelectRegionCommand,
                                        "Icon_CursorClick"
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ShowHideUI,
                                        Keys.Q,
                                        Modifiers.Alt,
                                        true,
                                        cmd.WindowExpandCommand,
                                        "Icon_Expand"
                                    ),
                                    new HotkeyModel(
                                        ServiceName.CloseApp,
                                        Keys.C,
                                        Modifiers.Alt,
                                        true,
                                        cmd.WindowCloseCommand,
                                        "Icon_Close"
                                    ),
                                    new HotkeyModel(
                                        ServiceName.RemoveSubtitle,
                                        Keys.S,
                                        Modifiers.Alt,
                                        true,
                                        cmd.OpenRemoveSubtitleCommand,
                                        "Icon_Subtitle"
                                    ),
                                }
                            );
                        }
                    }
                }

                return _instance;
            }
        }

        public string RegisteHotKey()
        {
            HotKeyManager _hotKeyManager = new HotKeyManager();
            _hotKeyManager.KeyPressed += HotKeyManager_KeyPressed;
            bool failure = false;
            var message = "下列快捷键已被注册\n\n";
            foreach (var item in AllHotKeys)
            {
                var hk = new HotKey(item.Key, item.Modifiers);
                try
                {
                    _hotKeyManager.Register(hk);
                }
                catch (Win32Exception exp) when (exp.NativeErrorCode == 1409)
                {
                    failure = true;
                    HotKeyDesc desc = new HotKeyDesc(item);
                    message += desc.Key + "\t" + desc.Desc + "\n";
                }
            }
            if (!failure)
                return null;
            AppManager.Instance._notificationManager.Show(message);
            return message;
        }

        private void HotKeyManager_KeyPressed(object sender, KeyPressedEventArgs e)
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                HotKey hotKey = e.HotKey;
                foreach (var item in AllHotKeys)
                {
                    if (hotKey.Key == item.Key && hotKey.Modifiers == item.Modifiers)
                    {
                        item.Command.ExecuteIfCan(item.Param);
                    }
                }
            });
        }

        public void Dispose()
        {
            HotKeyManager _hotKeyManager = new HotKeyManager();

            foreach (var item in AllHotKeys)
            {
                var hk = new HotKey(item.Key, item.Modifiers);
                try
                {
                    _hotKeyManager.Unregister(hk);
                }
                catch (Win32Exception exp) when (exp.NativeErrorCode == 1409) { }
            }
        }
    }
}
