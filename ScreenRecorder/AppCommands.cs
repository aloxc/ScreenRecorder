using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using GalaSoft.MvvmLight.Command;
using Microsoft.VisualBasic.FileIO;
using Notifications.Wpf;
using ScreenRecorder.Encoder;
using ScreenRecorder.Extension;
using ScreenRecorder.Regionor;
using ScreenRecorder.Rename;
using mb = System.Windows.Media.Brush;
using mbs = System.Windows.Media.Brushes;

namespace ScreenRecorder
{
    public sealed class AppCommands : IDisposable
    {
        private static volatile AppCommands _instance;
        private static readonly object SyncRoot = new object();
        private static mb RedBrush = mbs.Red;
        private static mb DarkGrayBrush = mbs.DarkGray;
        public static AppCommands Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (SyncRoot)
                    {
                        if (_instance == null)
                        {
                            _instance = new AppCommands();
                        }
                    }
                }

                return _instance;
            }
        }

        private volatile bool _isDisposed;

        private AppCommands() { }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;
        }

        private ICommand _startScreenRecordCommand;
        private ICommand _pauseScreenRecordCommand;
        private ICommand _openFolderInWindowExplorerCommand;
        private ICommand _openRecordDirecotryCommand;
        private ICommand _selectRecordDirectory;
        private ICommand _windowCloseCommand;
        private ICommand _windowExpandCommand;
        private ICommand _openRenameWindowCommand;
        private ICommand _changeConfigCommand;
        private ICommand _openFileCommand;
        private ICommand _deleteVideoCommand;
        private ICommand _selectRegionCommand;
        private ICommand _deleteAllRecentsCommand;
        private ICommand _deleteNotExistsRecentsCommand;
        private ICommand _deleteRecentCommand;
        public ICommand DeleteRecentCommand =>
            _deleteRecentCommand
            ?? (
                _deleteRecentCommand = new RelayCommand<object>(o =>
                {
                    AppConfig.Instance.Recents.Remove(o as string);
                    AppConfig.Instance.Save();
                })
            );
        public ICommand DeleteAllRecentsCommand =>
            _deleteAllRecentsCommand
            ?? (
                _deleteAllRecentsCommand = new RelayCommand<object>(o =>
                {
                    for (int i = AppConfig.Instance.Recents.Count - 1; i >= 0; i--)
                    {
                        AppConfig.Instance.Recents.RemoveAt(i);
                    }
                    AppConfig.Instance.Save();
                })
            );
        public ICommand DeleteNotExistsRecentsCommand =>
            _deleteNotExistsRecentsCommand
            ?? (
                _deleteNotExistsRecentsCommand = new RelayCommand<object>(o =>
                {
                    for (int i = AppConfig.Instance.Recents.Count - 1; i >= 0; i--)
                    {
                        if (!File.Exists(AppConfig.Instance.Recents[i]))
                        {
                            AppConfig.Instance.Recents.RemoveAt(i);
                        }
                    }
                    AppConfig.Instance.Save();
                })
            );
        public ICommand DeleteVideoCommand =>
            _deleteVideoCommand
            ?? (
                _deleteVideoCommand = new RelayCommand<object>(o =>
                {
                    if (
                        AppManager.Instance.ScreenEncoder.Status == Encoder.EncoderStatus.Start
                        || AppManager.Instance.ScreenEncoder.Status == Encoder.EncoderStatus.Pause
                        || AppManager.Instance.FileName == null
                        || AppManager.Instance.FileName.Length == 0
                    )
                    {
                        return;
                    }
                    FileInfo file = new FileInfo(AppManager.Instance.FileName);
                    if (!file.Exists)
                    {
                        return;
                    }
                    FileSystem.DeleteFile(
                        AppManager.Instance.FileName,
                        UIOption.OnlyErrorDialogs,
                        RecycleOption.SendToRecycleBin
                    );
                    AppManager.Instance.FileName = string.Empty;
                })
            );
        public ICommand OpenFileCommand =>
            _openFileCommand
            ?? (
                _openFileCommand = new RelayCommand<object>(o =>
                {
                    if (
                        AppManager.Instance.ScreenEncoder.Status == Encoder.EncoderStatus.Start
                        || AppManager.Instance.ScreenEncoder.Status == Encoder.EncoderStatus.Pause
                        || AppManager.Instance.FileName == null
                        || AppManager.Instance.FileName.Length == 0
                    )
                    {
                        return;
                    }
                    if (!File.Exists(AppManager.Instance.FileName))
                    {
                        System.Windows.MessageBox.Show("文件已被删除", "无法播放");
                        return;
                    }
                    Process.Start("PotPlayerMini64.exe", AppManager.Instance.FileName);
                })
            );

        public ICommand ChangeConfigCommand =>
            _changeConfigCommand
            ?? (
                _changeConfigCommand = new RelayCommand<object>(param =>
                {
                    Config.Region oldPos = AppConfig.Instance.Regions[
                        AppConfig.Instance.CurrentRegion - 1
                    ];
                    oldPos.Left = SuperRegionSelectorViewModel.Instance.Left;
                    oldPos.Top = SuperRegionSelectorViewModel.Instance.Top;
                    oldPos.Width = SuperRegionSelectorViewModel.Instance.Width;
                    oldPos.Height = SuperRegionSelectorViewModel.Instance.Height;

                    int _region = 1;
                    var children = MainWindow.Instance.RegionButtonContainer.Children;
                    if (param is System.Windows.Controls.Button btn)
                    {
                        for (int i = 0; i < children.Count; i++)
                        {
                            if (children[i] is System.Windows.Controls.Button btn2)
                            {
                                if (btn2 == btn)
                                {
                                    _region = i + 1;
                                    break;
                                }
                            }
                        }
                    }
                    else if (param is int region)
                    {
                        _region = region;
                    }
                    if (
                        AppManager.Instance.ScreenEncoder.Status == EncoderStatus.Start
                        || AppManager.Instance.ScreenEncoder.Status == EncoderStatus.Pause
                    )
                    {
                        return;
                    }
                    System.Windows.Controls.Button ch;
                    foreach (var child in children)
                    {
                        ch = child as System.Windows.Controls.Button;
                        ch.Width = 20;
                        ch.Height = 20;
                        (ch.Content as System.Windows.Shapes.Path).Fill = DarkGrayBrush;
                    }
                    ch = children[_region - 1] as System.Windows.Controls.Button;
                    (ch.Content as System.Windows.Shapes.Path).Fill = RedBrush;
                    ch.Width = 25;
                    ch.Height = 25;
                    AppConfig.Instance.CurrentRegion = _region;
                    Config.Region pos = AppConfig.Instance.Regions[
                        AppConfig.Instance.CurrentRegion - 1
                    ];
                    SuperRegionSelectorViewModel srs = SuperRegionSelectorViewModel.Instance;
                    srs.SetRegion();
                })
            );

        private RegionSelectionResult SelectRegion()
        {
            //新选择区域
            var regionSelectorWindow = new RegionSelectorWindow();
            if (!regionSelectorWindow.ShowDialog().Value)
            {
                return null;
            }
            var result = regionSelectorWindow.RegionSelectionResult;
            if (result != null)
            {
                var displayDeviceName = result.DeviceName;

                var region = result.Region;

                region.Width = ((int)region.Width) & (~0x01);
                region.Height = ((int)region.Height) & (~0x01);

                if (region.Width < 100 || region.Height < 100)
                {
                    System.Windows.MessageBox.Show(
                        ScreenRecorder.Properties.Resources.RegionSizeError,
                        AppConstants.AppName,
                        MessageBoxButton.OK,
                        MessageBoxImage.Error
                    );
                    return null;
                }
                AppConfig config = AppConfig.Instance;
                Config.Region pos = config.Regions[config.CurrentRegion - 1];
                pos.Left = (int)region.Left;
                pos.Top = (int)region.Top;
                pos.Width = (int)region.Width;
                pos.Height = (int)region.Height;
                SuperRegionSelectorViewModel srs = SuperRegionSelectorViewModel.Instance;
                srs.SetRegion();
                return result;
            }
            return null;
        }

        public ICommand SelectRegionCommand =>
            _selectRegionCommand
            ?? (
                _selectRegionCommand = new RelayCommand<object>(param =>
                {
                    SelectRegion();
                })
            );
        public ICommand OpenRenameWindowCommand =>
            _openRenameWindowCommand
            ?? (
                _openRenameWindowCommand = new RelayCommand<object>(o =>
                {
                    if (
                        AppManager.Instance.ScreenEncoder.Status == Encoder.EncoderStatus.Start
                        || AppManager.Instance.ScreenEncoder.Status == Encoder.EncoderStatus.Pause
                        || AppManager.Instance.FileName == null
                        || AppManager.Instance.FileName.Length == 0
                    )
                    {
                        return;
                    }
                    RenameWindow.ShowInstance();
                })
            );
        public ICommand StartScreenRecordCommand =>
            _startScreenRecordCommand
            ?? (
                _startScreenRecordCommand = new RelayCommand<object>(o =>
                {
                    if (AppManager.Instance.ScreenEncoder.Status == Encoder.EncoderStatus.Stop)
                    {
                        var encodeFormat = AppManager.Instance.EncoderFormats.FirstOrDefault(
                            (
                                x =>
                                    x.Format.Equals(
                                        AppConfig.Instance.SelectedRecordFormat,
                                        StringComparison.OrdinalIgnoreCase
                                    )
                            )
                        );
                        if (encodeFormat == null)
                            return;

                        string ext = ".";
                        string[] exts = encodeFormat.Extensions?.Split(',');
                        if (exts != null && exts.Length > 0)
                            ext += exts[0];

                        DateTime now = DateTime.Now;

                        AppManager.Instance.FileName =
                            $"{AppConfig.Instance.RecordDirectory}\\{AppConstants.AppName}-{DateTime.Now.ToString("yyyyMMdd-HHmmss")}{ext}";

                        if (!System.IO.File.Exists(AppManager.Instance.FileName))
                        {
                            /// Only when the Advanced Settings menu is enabled, the settings in the Advanced Settings apply.
                            var videoCodec = AppConfig.Instance.SelectedRecordVideoCodec;
                            var audioCodec = AppConfig.Instance.SelectedRecordAudioCodec;
                            var displayDeviceName = o is string target
                                ? target
                                : AppConfig.Instance.ScreenCaptureMonitor;
                            var region = new Rect(0, 0, double.MaxValue, double.MaxValue);
                            AppConfig config = AppConfig.Instance;
                            if (o == null)
                            {
                                //直接点击录制按钮
                                region = config.Regions[config.CurrentRegion - 1].ToRect();
                                displayDeviceName = System
                                    .Windows
                                    .Forms
                                    .Screen
                                    .PrimaryScreen
                                    .DeviceName;
                            }
                            else
                            {
                                //新选择区域
                                RegionSelectionResult result = SelectRegion();
                                if (result == null)
                                {
                                    return;
                                }
                                displayDeviceName = result.DeviceName;
                                region = result.Region;
                            }
                            try
                            {
                                AppManager.Instance.ScreenEncoder.Start(
                                    encodeFormat.Format,
                                    AppManager.Instance.FileName,
                                    videoCodec,
                                    AppConfig.Instance.SelectedRecordVideoBitrate,
                                    audioCodec,
                                    AppConfig.Instance.SelectedRecordAudioBitrate,
                                    displayDeviceName,
                                    region,
                                    AppConfig.Instance.ScreenCaptureCursorVisible,
                                    AppConfig.Instance.RecordMicrophone
                                );
                            }
                            catch (Exception ex)
                            {
                                System.Windows.MessageBox.Show(
                                    Properties.Resources.FailedToStartRecording,
                                    AppConstants.AppName,
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error
                                );
                            }
                        }
                    }
                    else if (
                        AppManager.Instance.ScreenEncoder.Status == Encoder.EncoderStatus.Pause
                    )
                    {
                        AppManager.Instance.ScreenEncoder.Resume();
                    }
                    else if (
                        AppManager.Instance.ScreenEncoder.Status == Encoder.EncoderStatus.Start
                    )
                    {
                        AppManager.Instance.ScreenEncoder.Stop();
                        var content = new NotificationContent
                        {
                            Title = "已保存",
                            Message = "视频路径为\n" + AppManager.Instance.FileName,
                            Type = NotificationType.Success,
                        };
                        AppConfig.Instance.Recents.Add(AppManager.Instance.FileName);
                        AppConfig.Instance.Save();
                        AppManager.Instance._notificationManager.Show(
                            content,
                            onClick: () =>
                                Process.Start("PotPlayerMini64.exe", AppManager.Instance.FileName)
                        );
                    }
                })
            );

        public ICommand PauseScreenRecordCommand =>
            _pauseScreenRecordCommand
            ?? (
                _pauseScreenRecordCommand = new RelayCommand<object>(o =>
                {
                    if (AppManager.Instance.ScreenEncoder.Status == EncoderStatus.Start)
                    {
                        AppManager.Instance.ScreenEncoder.Pause();
                    }
                })
            );

        public ICommand SelectRecordDirectory =>
            _selectRecordDirectory
            ?? (
                _selectRecordDirectory = new RelayCommand<object>(o =>
                {
                    var folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
                    folderBrowserDialog.Description = Properties.Resources.SetsTheRecordingPath;
                    folderBrowserDialog.SelectedPath = AppConfig.Instance.RecordDirectory;
                    if (folderBrowserDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        AppConfig.Instance.RecordDirectory = folderBrowserDialog.SelectedPath;
                    }
                })
            );

        public ICommand OpenRecordDirecotryCommand =>
            _openRecordDirecotryCommand
            ?? (
                _openRecordDirecotryCommand = new RelayCommand<object>(o =>
                {
                    try
                    {
                        if (Directory.Exists(AppConfig.Instance.RecordDirectory))
                        {
                            Process.Start(
                                "explorer.exe",
                                $"\"{AppConfig.Instance.RecordDirectory}\""
                            );
                        }
                        else
                        {
                            if (string.IsNullOrWhiteSpace(AppConfig.Instance.RecordDirectory))
                                System.Windows.MessageBox.Show(
                                    Properties.Resources.TheRecordingPathIsNotSet,
                                    Properties.Resources.OpenEncodingFolderInFileExplorer,
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error
                                );
                            else
                                System.Windows.MessageBox.Show(
                                    Properties.Resources.RecordingPathDoesNotExist,
                                    Properties.Resources.OpenEncodingFolderInFileExplorer,
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error
                                );
                        }
                    }
                    catch { }
                })
            );

        public ICommand OpenFolderInWindowExplorerCommand =>
            _openFolderInWindowExplorerCommand
            ?? (
                _openFolderInWindowExplorerCommand = new RelayCommand<object>(param =>
                {
                    string currentFolder = null;

                    try
                    {
                        currentFolder = AppConfig.Instance.RecordDirectory;
                    }
                    catch
                    {
                        // Error can happen if current folder is inaccessible
                    }
                    using (
                        var dlg = new FolderBrowserDialog
                        {
                            SelectedPath = currentFolder,
                            Description = "选择输出目录",
                        }
                    )
                    {
                        if (dlg.ShowDialog() == DialogResult.OK)
                        {
                            AppConfig.Instance.RecordDirectory = dlg.SelectedPath;
                        }
                    }
                })
            );

        public ICommand WindowCloseCommand =>
            _windowCloseCommand
            ?? (
                _windowCloseCommand = new RelayCommand<object>(param =>
                {
                    MainWindow.Instance.CloseApp();
                })
            );
        public ICommand WindowExpandCommand =>
            _windowExpandCommand
            ?? (
                _windowExpandCommand = new RelayCommand<object>(param =>
                {
                    if (RenameWindow.Instance != null && RenameWindow.HasWindow)
                    {
                        RenameWindow.Instance.Close();
                    }
                    if (MainWindow.Instance.Visibility == Visibility.Visible)
                    {
                        MainWindow.Instance.Hide();
                        if (SuperRegionSelectorWindow.Instance != null)
                        {
                            SuperRegionSelectorWindow.Instance.Hide();
                        }
                    }
                    else
                    {
                        if (MainWindow.Instance.IsVisible)
                        {
                            MainWindow.Instance.WindowState = WindowState.Normal;
                        }
                        MainWindow.Instance.Show();
                        if (SuperRegionSelectorWindow.Instance != null)
                        {
                            SuperRegionSelectorWindow.Instance.Show();
                            SuperRegionSelectorWindow.Instance.Activate();
                        }
                        MainWindow.Instance.Activate();
                    }
                })
            );
    }
}
