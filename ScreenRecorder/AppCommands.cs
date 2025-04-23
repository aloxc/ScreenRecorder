using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Threading;
using GalaSoft.MvvmLight.Command;
using Microsoft.VisualBasic.FileIO;
using Notifications.Wpf;
using ScreenRecorder.Encoder;
using ScreenRecorder.Extension;
using ScreenRecorder.Notifications;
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
        private static readonly string FfmpegPath = "ffmpeg";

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
        private ICommand _removeAllBackgroundSoundCommand;
        private ICommand _openFolderAutoRenameCommand;
        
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
                string pythonScriptPath =
                    "uvr5.py  -model_path uvr5_weights/HP5_only_main_vocal.pth -model_params 4band_v2 -device cuda -audio_path "
                    + vpath;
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
                            Message = "视频路径为\n" + vpath,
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
                string tempVideoPath = "temp_no_audio.mp4";
                RemoveAudioFromVideo(vpath, tempVideoPath);
                MergeVideoAndAudio(tempVideoPath, vpath.Replace(".mp4", ".wav"), vpath);
                File.Delete(vpath.Replace(".mp4", ".wav"));
            }).Start();
        }

        public ICommand RemoveBackgroundSoundCommand =>
            _removeBackgroundSoundCommand
            ?? (
                _removeBackgroundSoundCommand = new RelayCommand<object>(o =>
                {
                    RemoveBackgroundSound();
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

        /// <summary>
        /// 删除视频中的音频轨道
        /// </summary>
        /// <param name="inputVideoPath">输入视频文件路径</param>
        /// <param name="outputVideoPath">输出视频文件路径</param>
        public static void RemoveAudioFromVideo(string inputVideoPath, string outputVideoPath)
        {
            if (!File.Exists(inputVideoPath))
            {
                throw new FileNotFoundException("输入视频文件不存在", inputVideoPath);
            }

            string arguments = $"-y -i \"{inputVideoPath}\" -c:v copy -an \"{outputVideoPath}\"";

            ExecuteFfmpegCommand(arguments);
        }

        /// <summary>
        /// 合并视频和音频
        /// </summary>
        /// <param name="videoPath">视频文件路径（无音频）</param>
        /// <param name="audioPath">音频文件路径</param>
        /// <param name="outputPath">输出文件路径</param>
        /// <param name="audioDelay">音频延迟（秒）</param>
        public static void MergeVideoAndAudio(
            string videoPath,
            string audioPath,
            string outputPath,
            double audioDelay = 0
        )
        {
            if (!File.Exists(videoPath))
            {
                AppManager.Instance._notificationManager.Show(
                    "视频文件不存在,无法进一步处理\n" + videoPath
                );
                return;
            }

            if (!File.Exists(audioPath))
            {
                AppManager.Instance._notificationManager.Show(
                    "音频文件不存在,无法进一步处理\n" + audioPath
                );
                return;
            }

            string delayOption =
                audioDelay != 0
                    ? $"-itsoffset {audioDelay} -i \"{audioPath}\""
                    : $"-i \"{audioPath}\"";
            string arguments =
                $"-y -i \"{videoPath}\" {delayOption} -c:v copy -c:a aac -map 0:v:0 -map 1:a:0 -shortest \"{outputPath}\"";

            ExecuteFfmpegCommand(arguments);
        }

        /// <summary>
        /// 执行FFmpeg命令
        /// </summary>
        /// <param name="arguments">命令行参数</param>
        private static void ExecuteFfmpegCommand(string arguments)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = FfmpegPath,
                Arguments = arguments,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };

            using (Process process = new Process { StartInfo = startInfo })
            {
                process.Start();

                // 读取输出（可选）
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    throw new Exception($"FFmpeg执行失败: {error}");
                }
            }
        }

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
