using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using GalaSoft.MvvmLight.Command;
using ScreenRecorder.Command;
using ScreenRecorder.Encoder;

namespace ScreenRecorder
{
    public sealed class AppCommands : IDisposable
    {
        private static volatile AppCommands _instance;
        private static readonly object SyncRoot = new object();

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
        private ICommand _stopScreenRecordCommand;
        private ICommand _openFolderInWindowExplorerCommand;
        private ICommand _openRecordDirecotryCommand;
        private ICommand _selectRecordDirectory;
        public ICommand _windowCloseCommand { get; private set; }
        private ICommand _windowExpandCommand;
        private ICommand _openRenameWindowCommand;
        private ICommand _changeConfigCommand;
        private ICommand _openFileCommand;
        private ICommand _deleteVideoCommand;
        public ICommand DeleteVideoCommand =>
            _deleteVideoCommand ?? (_deleteVideoCommand = new RelayCommand<object>(o => { }));
        public ICommand OpenFileCommand =>
            _openFileCommand ?? (_openFileCommand = new RelayCommand<object>(o => { }));

        public ICommand ChangeConfigCommand =>
            _changeConfigCommand ?? (_changeConfigCommand = new RelayCommand<object>(o => { }));
        public ICommand OpenRenameWindowCommand =>
            _openRenameWindowCommand ?? (_openRenameWindowCommand = new RelayCommand<object>(o => { }));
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

                        if (!Directory.Exists(AppConfig.Instance.RecordDirectory))
                        {
                            if (string.IsNullOrWhiteSpace(AppConfig.Instance.RecordDirectory))
                                MessageBox.Show(
                                    ScreenRecorder.Properties.Resources.TheRecordingPathIsNotSet,
                                    ScreenRecorder
                                        .Properties
                                        .Resources
                                        .OpenEncodingFolderInFileExplorer,
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error
                                );
                            else
                                MessageBox.Show(
                                    ScreenRecorder.Properties.Resources.RecordingPathDoesNotExist,
                                    ScreenRecorder
                                        .Properties
                                        .Resources
                                        .OpenEncodingFolderInFileExplorer,
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error
                                );
                        }
                        else
                        {
                            string ext = ".";
                            string[] exts = encodeFormat.Extensions?.Split(',');
                            if (exts != null && exts.Length > 0)
                                ext += exts[0];

                            DateTime now = DateTime.Now;

                            AppManager.Instance.FileName =
                                $"{AppConfig.Instance.RecordDirectory}\\{AppConstants.AppName}-{DateTime.Now.ToString("yyyyMMdd-HHmmss.fff")}{ext}";

                            if (!System.IO.File.Exists(AppManager.Instance.FileName))
                            {
                                /// Only when the Advanced Settings menu is enabled, the settings in the Advanced Settings apply.
                                var videoCodec = AppConfig.Instance.SelectedRecordVideoCodec;
                                var audioCodec = AppConfig.Instance.SelectedRecordAudioCodec;
                                var displayDeviceName = o is string target
                                    ? target
                                    : AppConfig.Instance.ScreenCaptureMonitor;
                                var region = new Rect(0, 0, double.MaxValue, double.MaxValue);

                                switch (displayDeviceName)
                                {
                                    case CaptureTarget.PrimaryCaptureTargetDeviceName:
                                        displayDeviceName = System
                                            .Windows
                                            .Forms
                                            .Screen
                                            .PrimaryScreen
                                            .DeviceName;

                                        break;
                                    case CaptureTarget.ByUserChoiceTargetDeviceName:
                                        var regionSelectorWindow =
                                            new Regionor.RegionSelectorWindow()
                                            {
                                                RegionSelectionMode = AppConfig
                                                    .Instance
                                                    .RegionSelectionMode,
                                            };
                                        try
                                        {
                                            if (!regionSelectorWindow.ShowDialog().Value)
                                            {
                                                return;
                                            }

                                            var result = regionSelectorWindow.RegionSelectionResult;
                                            if (result != null)
                                            {
                                                displayDeviceName = result.DeviceName;
                                                region = result.Region;

                                                region.Width = ((int)region.Width) & (~0x01);
                                                region.Height = ((int)region.Height) & (~0x01);

                                                if (region.Width < 100 || region.Height < 100)
                                                {
                                                    MessageBox.Show(
                                                        ScreenRecorder
                                                            .Properties
                                                            .Resources
                                                            .RegionSizeError,
                                                        AppConstants.AppName,
                                                        MessageBoxButton.OK,
                                                        MessageBoxImage.Error
                                                    );
                                                    return;
                                                }
                                            }
                                        }
                                        finally
                                        {
                                            AppConfig.Instance.RegionSelectionMode =
                                                regionSelectorWindow.RegionSelectionMode;
                                        }
                                        break;
                                }

                                // Start Record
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
                                catch
                                {
                                    MessageBox.Show(
                                        Properties.Resources.FailedToStartRecording,
                                        AppConstants.AppName,
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Error
                                    );
                                }
                            }
                        }
                    }
                    else
                    {
                        AppManager.Instance.ScreenEncoder.Resume();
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

        public ICommand StopScreenRecordCommand =>
            _stopScreenRecordCommand
            ?? (
                _stopScreenRecordCommand = new RelayCommand<object>(o =>
                {
                    if (AppManager.Instance.ScreenEncoder.Status != EncoderStatus.Stop)
                    {
                        AppManager.Instance.ScreenEncoder.Stop();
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
                                MessageBox.Show(
                                    Properties.Resources.TheRecordingPathIsNotSet,
                                    Properties.Resources.OpenEncodingFolderInFileExplorer,
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error
                                );
                            else
                                MessageBox.Show(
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
                _openFolderInWindowExplorerCommand = new RelayCommand<object>(
                    o =>
                    {
                        if (o is string folder)
                        {
                            try
                            {
                                System.Diagnostics.Process.Start("explorer.exe", $"\"{folder}\"");
                            }
                            catch { }
                        }
                    },
                    o =>
                    {
                        if (o is string folder)
                        {
                            return System.IO.Directory.Exists(folder);
                        }
                        return false;
                    }
                )
            );

        public ICommand WindowCloseCommand =>
           _windowCloseCommand
           ?? (
               _windowCloseCommand = new RelayCommand<object>(param => {
                   MainWindow.Instance.Close();
               })
           );
        public ICommand WindowExpandCommand =>
            _windowExpandCommand
            ?? (
                _windowExpandCommand = new RelayCommand<object>(
                    o =>
                    {
                        if (o is Window window)
                        {
                            window.Hide();
                        }
                    },
                    o => o is Window
                )
            );
    }
}
