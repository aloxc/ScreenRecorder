using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.Input;
using Microsoft.VisualBasic.FileIO;
using Notifications.Wpf;
using ScreenRecorder.Encoder;
using ScreenRecorder.Extension;
using ScreenRecorder.LogView;
using ScreenRecorder.Notifications;
using ScreenRecorder.Regionor;
using ScreenRecorder.RemoveSubtitle;
using ScreenRecorder.Rename;
using SharpDX.DXGI;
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
        private static SolidColorBrush OrangeBrush = new SolidColorBrush(Colors.Orange);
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
        private ICommand _removeBackgroundSoundCommand;
        private ICommand _removeSubtitleCommand;
        private ICommand _OpenRemoveSubtitleCommand;
        private ICommand _removeAllBackgroundSoundCommand;
        private ICommand _openFolderAutoRenameCommand;

        public ICommand OpenRemoveSubtitleCommand =>
            _OpenRemoveSubtitleCommand
            ?? (
                _OpenRemoveSubtitleCommand = new RelayCommand<object>(o =>
                {
                    RemoveSubtitleWindow.ShowInstance();
                })
            );

        public ICommand RemoveAllBackgroundSoundCommand =>
            _removeAllBackgroundSoundCommand
            ?? (
                _removeAllBackgroundSoundCommand = new RelayCommand<object>(o =>
                {
                    for (int i = AppConfig.Instance.Recents.Count - 1; i >= 0; i--)
                    {
                        RemoveBackgroundSound(AppConfig.Instance.Recents[i]);
                    }
                })
            );

        private void RemoveBackgroundSound(string vpath = null)
        {
            string curPath = System.Environment.CurrentDirectory;
            var uvr5Path = Path.Combine(curPath, "uvr5.py");
            new Thread(() =>
            {
                if (vpath == null)
                {
                    vpath = AppManager.Instance.FileName;
                }

                var MainBackground = AppManager.Instance.MainBackground;
                var WindowBackground = AppManager.Instance.WindowBackground;
                var BorderBrush = AppManager.Instance.BorderBrush;
                AppManager.Instance.MainBackground = OrangeBrush;
                AppManager.Instance.WindowBackground = OrangeBrush;
                AppManager.Instance.BorderBrush = OrangeBrush;

                string pythonScriptPath =
                    "uvr5.py  -model_path uvr5_weights/HP5_only_main_vocal.pth -model_params 4band_v2 -device cuda -audio_path \""
                    + vpath
                    + "\"";
                string PythonExePath = @"python.exe"; //Python 解释器路径
                ProcessStartInfo startInfo = new ProcessStartInfo(PythonExePath, pythonScriptPath)
                {
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };
                using (Process process = new Process())
                {
                    process.StartInfo = startInfo;
                    process.Start();
                    //读取 Python 脚本的输出
                    string output = process.StandardOutput.ReadToEnd();
                    process.WaitForExit();
                    Console.WriteLine($"Output from Python script: {output}");
                    string ax = "程序执行耗时：";
                    if (output.Contains(ax))
                    {
                        var content = new NotificationContent
                        {
                            Title = "背景音乐已删除",
                            Message =
                                "耗时："
                                + output.Substring(output.IndexOf(ax) + ax.Length)
                                + "视频路径为\n"
                                + vpath,
                            Type = NotificationType.Success,
                        };
                        AppManager.Instance._notificationManager.Show(
                            content,
                            onClick: () => Process.Start("PotPlayerMini64.exe", vpath)
                        );
                    }
                    else if (output.Contains("Error"))
                    {
                        AppManager.Instance._notificationManager.Show(
                            "删除背景音乐异常：\n" + output
                        );
                        return;
                    }
                }
                AppManager.Instance.MainBackground = MainBackground;
                AppManager.Instance.WindowBackground = WindowBackground;
                AppManager.Instance.BorderBrush = BorderBrush;
            }).Start();
        }

        public ICommand RemoveBackgroundSoundCommand =>
            _removeBackgroundSoundCommand
            ?? (
                _removeBackgroundSoundCommand = new RelayCommand<object>(o =>
                {
                    RemoveBackgroundSound(o as string);
                })
            );

        private void RemoveSubtitle(object o)
        {
            string curPath = System.Environment.CurrentDirectory;
            new Thread(() =>
            {
                if (o == null)
                    return;
                List<object> list = (List<object>)o;
                string vpath = list[0] as string;
                if (vpath == null)
                {
                    vpath = AppManager.Instance.FileName;
                }
                tempFilePath = vpath;
                int xmin = (int)list[1];
                int ymin = (int)list[2];
                int xmax = (int)list[3] + xmin;
                int ymax = (int)list[4] + ymin;

                var MainBackground = AppManager.Instance.MainBackground;
                var WindowBackground = AppManager.Instance.WindowBackground;
                var BorderBrush = AppManager.Instance.BorderBrush;
                AppManager.Instance.MainBackground = OrangeBrush;
                AppManager.Instance.WindowBackground = OrangeBrush;
                AppManager.Instance.BorderBrush = OrangeBrush;
                string pythonScriptPath =
                    $"D:\\greensoft\\vsr\\resources\\backend\\main1.py --xmin {xmin} --xmax {xmax} --ymin {ymin} --ymax {ymax}  --remove_file \"{vpath}\"";
                string PythonExePath = @"d:\greensoft\vsr\Python\python.exe"; //Python 解释器路径
                ProcessStartInfo startInfo = new ProcessStartInfo(PythonExePath, pythonScriptPath)
                {
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardError = true,
                };
                using (Process process = new Process())
                {
                    process.EnableRaisingEvents = true;
                    process.StartInfo = startInfo;
                    process.Exited += new EventHandler(p_Exited);
                    process.OutputDataReceived += new DataReceivedEventHandler(
                        p_OutputDataReceived
                    );
                    process.ErrorDataReceived += new DataReceivedEventHandler(p_ErrorDataReceived);

                    process.Start();
                    //开始异步读取输出
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        MainWindow.Instance.ActionAreaGrid.Visibility = Visibility.Hidden;
                        MainWindow.Instance.RegionAreaGrid.Visibility = Visibility.Hidden;
                        MainWindow.Instance.LogAreaGrid.Visibility = Visibility.Visible;
                    });
                    ////读取 Python 脚本的输出
                    //string output = process.StandardOutput.ReadToEnd();
                    //process.WaitForExit();
                    //Console.WriteLine($"Output from Python script: {output}");
                    //string ax = "去字幕处理完成";
                    //if (output.Contains(ax))
                    //{
                    //    var content = new NotificationContent
                    //    {
                    //        Title = "字幕已删除",
                    //        Message =
                    //            "视频路径为\n"
                    //            + vpath,
                    //        Type = NotificationType.Success,
                    //    };
                    //    AppManager.Instance._notificationManager.Show(
                    //        content,
                    //        onClick: () => Process.Start("PotPlayerMini64.exe", vpath)
                    //    );
                    //}
                    //else if (output.Contains("Error"))
                    //{
                    //    AppManager.Instance._notificationManager.Show("删除字幕异常：\n" + output);
                    //    return;
                    //}
                }
                AppManager.Instance.MainBackground = MainBackground;
                AppManager.Instance.WindowBackground = WindowBackground;
                AppManager.Instance.BorderBrush = BorderBrush;
            }).Start();
        }
        private string tempFilePath = null;
        private void p_ErrorDataReceived(object sender, DataReceivedEventArgs e)
        {
            //Console.WriteLine("Error" + e.Data + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
        }

        private void p_OutputDataReceived(object sender, DataReceivedEventArgs e)
        {
            string msg = e.Data;
            if (msg != null)
            {
                if (msg.Contains("耗时"))
                {
                    //结束
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        MainWindow.Instance.LogViewerUI.WriteLine(msg, StringStyleEnum.errorText);
                        MainWindow.Instance.ActionAreaGrid.Visibility = Visibility.Visible;
                        MainWindow.Instance.RegionAreaGrid.Visibility = Visibility.Visible;
                        MainWindow.Instance.LogAreaGrid.Visibility = Visibility.Hidden;
                        var content = new NotificationContent
                        {
                            Title = "字幕已删除",
                            Message =
                                "视频路径为\n"
                                + tempFilePath,
                            Type = NotificationType.Success,
                        };
                        AppManager.Instance._notificationManager.Show(
                            content,
                            onClick: () => Process.Start("PotPlayerMini64.exe", tempFilePath)
                        );
                    });
                }
                else
                {
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        MainWindow.Instance.LogViewerUI.WriteLine(msg, StringStyleEnum.errorText);
                    });
                }
            }
            else { }
        }

        private void p_Exited(object sender, EventArgs e)
        {
            //Console.WriteLine("Exit!" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
        }

        public ICommand RemoveSubtitleCommand =>
            _removeSubtitleCommand
            ?? (
                _removeSubtitleCommand = new RelayCommand<object>(o =>
                {
                    RemoveSubtitle(o);
                })
            );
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
                    var content = new NotificationContent
                    {
                        Title = "已删除",
                        Message = "文件已删除到回收站\n" + AppManager.Instance.FileName,
                        Type = NotificationType.Success,
                    };
                    AppManager.Instance._notificationManager.Show(content);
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
                    else if (param is int key)
                    {
                        _region = key - (int)System.Windows.Input.Key.D0;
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
                        "最小录屏区域100*100像素",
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
                                    "录屏失败",
                                    AppConstants.AppName,
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error
                                );
                            }
                        }
                    }
                    else if (
                        AppManager.Instance.ScreenEncoder.Status == Encoder.EncoderStatus.Start
                        || AppManager.Instance.ScreenEncoder.Status == Encoder.EncoderStatus.Pause
                    )
                    {
                        AppManager.Instance.ScreenEncoder.Stop();

                        AppConfig.Instance.Recents.Add(AppManager.Instance.FileName);
                        AppConfig.Instance.Save();
                        NotificationContent content = null;
                        if (AppConfig.Instance.AutoRemoveBackgroundSound)
                        {
                            RemoveBackgroundSound();
                            content = new NotificationContent
                            {
                                Title = "已保存",
                                Message = "视频路径为\n" + AppManager.Instance.FileName,
                                Type = NotificationType.Success,
                            };
                        }
                        else
                        {
                            content = new SaveNotificationContent
                            {
                                Title = "已保存",
                                Message = "视频路径为\n" + AppManager.Instance.FileName,
                                Type = NotificationType.Success,
                            };
                        }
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
                    else if (AppManager.Instance.ScreenEncoder.Status == EncoderStatus.Pause)
                    {
                        AppManager.Instance.ScreenEncoder.Resume();
                    }
                })
            );

        public ICommand SelectRecordDirectory =>
            _selectRecordDirectory
            ?? (
                _selectRecordDirectory = new RelayCommand<object>(o =>
                {
                    var folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
                    folderBrowserDialog.Description = "设置保存路径";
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
                                    "未设置保存路径",
                                    "请设置一个保存目录",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error
                                );
                            else
                                System.Windows.MessageBox.Show(
                                    "保存目录不存在",
                                    "请设置一个保存目录",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error
                                );
                        }
                    }
                    catch { }
                })
            );

        public ICommand OpenFolderAutoRenameCommand =>
            _openFolderAutoRenameCommand
            ?? (
                _openFolderAutoRenameCommand = new RelayCommand<object>(param =>
                {
                    string currentFolder = null;

                    try
                    {
                        currentFolder = AppConfig.Instance.AutoRenameDirectory;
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
                            AppConfig.Instance.AutoRenameDirectory = dlg.SelectedPath;
                        }
                    }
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
                    if (RemoveSubtitleWindow.Instance != null && RemoveSubtitleWindow.HasWindow)
                    {
                        RemoveSubtitleWindow.Instance.Close();
                    }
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
