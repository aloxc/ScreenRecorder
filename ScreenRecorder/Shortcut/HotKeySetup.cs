using System;
using System.Collections.Generic;
using System.ComponentModel;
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
                                        cmd.StartScreenRecordCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.Pause,
                                        Keys.F4,
                                        Modifiers.None,
                                        true,
                                        cmd.PauseScreenRecordCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig1,
                                        Keys.D1,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig2,
                                        Keys.D2,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig3,
                                        Keys.D3,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig4,
                                        Keys.D4,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig5,
                                        Keys.D5,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig6,
                                        Keys.D6,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig7,
                                        Keys.D7,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig8,
                                        Keys.D8,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ChangeConfig9,
                                        Keys.D9,
                                        Modifiers.Alt,
                                        true,
                                        cmd.ChangeConfigCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.OpenFolder,
                                        Keys.O,
                                        Modifiers.Alt,
                                        true,
                                        cmd.OpenFolderInWindowExplorerCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.OpenFile,
                                        Keys.F,
                                        Modifiers.Alt,
                                        true,
                                        cmd.OpenFileCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.DeleteVideo,
                                        Keys.D,
                                        Modifiers.Alt,
                                        true,
                                        cmd.DeleteVideoCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.Rename,
                                        Keys.R,
                                        Modifiers.Alt,
                                        true,
                                        cmd.OpenRenameWindowCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.ShowHideUI,
                                        Keys.Q,
                                        Modifiers.Alt,
                                        true,
                                        cmd.WindowExpandCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.CloseApp,
                                        Keys.C,
                                        Modifiers.Alt,
                                        true,
                                        cmd.WindowCloseCommand
                                    ),
                                    new HotkeyModel(
                                        ServiceName.SelectRegion,
                                        Keys.A,
                                        Modifiers.Alt,
                                        true,
                                        cmd.SelectRegionCommand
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
                    message += item.ServiceName.Description();
                }
            }
            if (!failure)
                return null;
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
                        if (hotKey.Key > Keys.D0 && hotKey.Key <= Keys.D9)
                        {
                            cmd.ChangeConfigCommand.Execute(hotKey.Key - Keys.D0);
                        }
                        else
                        {
                            item.Command.ExecuteIfCan();
                        }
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
