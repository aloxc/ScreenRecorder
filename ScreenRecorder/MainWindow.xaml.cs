using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Notifications.Wpf;
using ScreenRecorder.Extension;
using ScreenRecorder.LogView;
using ScreenRecorder.Regionor;
using ScreenRecorder.RemoveSubtitle;
using ScreenRecorder.Rename;
using ScreenRecorder.Shortcut;
using SharpDX;

namespace ScreenRecorder
{
    public partial class MainWindow : Window
    {
        public static MainWindow Instance;
        private readonly ColorAnimation _colorAnimation;
        private DispatcherTimer changeIconTimer;
        private FileSystemWatcher renameWatch;

        public MainWindow()
        {
            InitializeComponent();
            string rootPath = Directory.GetCurrentDirectory();
            DirectoryInfo root = new DirectoryInfo(rootPath);
            FileInfo[] files = root.GetFiles();
            foreach (FileInfo f in files)
            {
                string fName = f.Name;
                if (fName.StartsWith(RemoveSubtitleWindow.imageFileStart))
                {
                    File.Delete("./" + fName);
                }
            }
            Loaded += MainWindow_Loaded;

            Instance = this;

            // 创建颜色动画
            _colorAnimation = new ColorAnimation
            {
                From = Colors.Fuchsia,
                To = Colors.SpringGreen,
                Duration = TimeSpan.FromSeconds(0.5),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
            };

            // 启动动画
            StartColorAnimation();
            if (
                !string.IsNullOrWhiteSpace(AppConfig.Instance.AutoRenameDirectory)
                && !string.IsNullOrWhiteSpace(AppConfig.Instance.AutoRenameRemoveString)
            )
            {
                StartWatching();
            }
        }

        public Border WindowArea
        {
            get => windowArea;
        }
        public Border MainArea
        {
            get => mainArea;
        }

        private void StopWatching()
        {
            if (renameWatch != null)
            {
                renameWatch.EnableRaisingEvents = false;
                renameWatch.Created -= OnFileCreated;
                renameWatch.Dispose();
                renameWatch = null;
            }
        }

        private void Mp4File_DragOver(object sender, DragEventArgs e)
        {
            // 检查拖拽内容是否为文件
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                // 设置拖拽效果为复制
                e.Effects = DragDropEffects.Copy;
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    AppManager.Instance._notificationManager.Show(
                        $"只允许拖入文件,不支持文件夹！"
                    );
                });
                return;
            }
            e.Handled = true;
        }

        private void Mp4File_Drop(object sender, DragEventArgs e)
        {
            bool isAltPressed = (e.KeyStates & DragDropKeyStates.ShiftKey) == DragDropKeyStates.ShiftKey;
            string[] filePaths = e.Data.GetData(DataFormats.FileDrop) as string[];
            filePaths = filePaths.Where(x => x.EndsWith(".mp4")).ToArray();
            if (isAltPressed)
            {
                if (filePaths.Length != 1)
                {
                    Dispatcher.Invoke(() =>
                    {
                        AppManager.Instance._notificationManager.Show(
                            $"只支持单文件移除字幕！"
                        );
                    });
                }
                AppCommands.Instance.OpenRemoveSubtitleCommand.ExecuteIfCan(filePaths[0]);
            }
            else
            {
                foreach (var filePath in filePaths)
                {
                    // 示例：仅处理图片文件
                    if (filePath.EndsWith(".mp4"))
                    {
                        Console.WriteLine($"拖入文件: {filePath}");
                        AppCommands.Instance.RemoveBackgroundSoundCommand.ExecuteIfCan(filePath);
                    }
                }
            }
        }

        private void Mp4File_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                this.Background = Brushes.LightBlue;
            }
        }

        private void Window_DragLeave(object sender, DragEventArgs e)
        {
            this.Background = Brushes.White;
        }

        private void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            // 确保 RemoveString 不为空
            if (string.IsNullOrWhiteSpace(AppConfig.Instance.AutoRenameDirectory))
                return;

            string fileName = System.IO.Path.GetFileName(e.FullPath);
            string newFileName = fileName;
            var index = fileName.IndexOf(AppConfig.Instance.AutoRenameRemoveString);
            if (index != -1)
            {
                newFileName = fileName.Substring(0, index) + ".mp4";
            }
            // 如果文件名有变化，则重命名
            if (newFileName != fileName)
            {
                try
                {
                    Thread.Sleep(500); //有可能文件还没完成写入
                    string newPath = System.IO.Path.Combine(
                        AppConfig.Instance.AutoRenameDirectory,
                        newFileName
                    );
                    File.Move(e.FullPath, newPath);
                }
                catch (Exception ex)
                {
                    Dispatcher.Invoke(() =>
                    {
                        AppManager.Instance._notificationManager.Show(
                            $"重命名失败: \n{ex.Message}"
                        );
                    });
                }
            }
        }

        private void AutoRenameDirectory_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (
                !string.IsNullOrWhiteSpace(AppConfig.Instance.AutoRenameDirectory)
                && !string.IsNullOrWhiteSpace(AppConfig.Instance.AutoRenameRemoveString)
            )
            {
                StartWatching();
            }
            else
            {
                StopWatching();
            }
        }

        private void AutoRenameRemoveString_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (
                !string.IsNullOrWhiteSpace(AppConfig.Instance.AutoRenameDirectory)
                && !string.IsNullOrWhiteSpace(AppConfig.Instance.AutoRenameRemoveString)
            )
            {
                StartWatching();
            }
            else
            {
                StopWatching();
            }
        }

        private void StartWatching()
        {
            // 如果已经在监控，先停止
            StopWatching();

            if (!Directory.Exists(AppConfig.Instance.AutoRenameDirectory))
            {
                return;
            }

            renameWatch = new FileSystemWatcher
            {
                Path = AppConfig.Instance.AutoRenameDirectory,
                NotifyFilter = NotifyFilters.FileName,
                Filter = "*.mp4", // 监控所有文件
                EnableRaisingEvents = true,
            };

            renameWatch.Created += OnFileCreated;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            SuperRegionSelectorWindow.Instance.ShowAndFocus();
            SuperRegionSelectorWindow.Instance.Visibility = Visibility.Visible;
            SuperRegionSelectorWindow.Instance.Activate();
            SuperRegionSelectorWindow.Instance.Owner = this;
            HotKeySetup.Instance.RegisteHotKey();
        }

        private void StartColorAnimation()
        {
            var iconBrush = new SolidColorBrush(Colors.Red);
            iconBrush.BeginAnimation(SolidColorBrush.ColorProperty, _colorAnimation);

            // 使用DispatcherTimer定期更新图标
            changeIconTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };

            changeIconTimer.Tick += (s, e) =>
            {
                AppTaskbarIcon.IconSource = CreateColoredIcon(iconBrush.Color);
                //LogViewerUI.WriteLine("新内容",StringStyleEnum.errorText);
            };

            changeIconTimer.Start();
        }
        
        private ImageSource CreateColoredIcon(System.Windows.Media.Color color)
        {
            var drawing = new GeometryDrawing(
                new SolidColorBrush(color),
                null,
                ((GeometryDrawing)((DrawingImage)Resources["TrayIconBase"]).Drawing).Geometry
            );
            var drawingGroup = new DrawingGroup();
            drawingGroup.Children.Add(drawing);

            return new DrawingImage(drawingGroup);
        }

        void ShowHideMainWindow(object Sender, RoutedEventArgs Args)
        {
            if (Visibility == Visibility.Visible)
            {
                Hide();

                if (RenameWindow.Instance != null && RenameWindow.HasWindow)
                {
                    RenameWindow.Instance.Close();
                }
                if (SuperRegionSelectorWindow.Instance != null)
                {
                    SuperRegionSelectorWindow.Instance.Hide();
                }
            }
            else
            {
                if (IsVisible)
                {
                    WindowState = WindowState.Normal;
                }
                Show();
                if (SuperRegionSelectorWindow.Instance != null)
                {
                    SuperRegionSelectorWindow.Instance.Show();
                    SuperRegionSelectorWindow.Instance.Activate();
                }
                Activate();
            }
        }

        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            e.Handled = true;
        }

        void CloseButton_Click(object Sender, RoutedEventArgs Args) => CloseApp();

        public void CloseApp()
        {
            if (RemoveSubtitleWindow.Instance != null && RemoveSubtitleWindow.HasWindow)
            {
                RemoveSubtitleWindow.Instance.Close();
            }
            if (RenameWindow.Instance != null && RenameWindow.HasWindow)
            {
                RenameWindow.Instance.Close();
            }

            if (SuperRegionSelectorWindow.Instance != null)
            {
                SuperRegionSelectorWindow.Instance.Close();
            }
            if (changeIconTimer != null && changeIconTimer.IsEnabled)
            {
                changeIconTimer.Stop();
            }
            StopWatching();
            AppTaskbarIcon.Dispose();
            Application.Current.Shutdown();

            Close();
        }

        void OpenThisVideoOrRename(object Sender, MouseButtonEventArgs e)
        {
            TextBlock tb = Sender as TextBlock;
            string path = tb.ToolTip as string;
            bool pressAlt = Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt);
            bool pressCtrl = Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl);
            bool pressShift =
                Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift);
            if (!File.Exists(path))
            {
                AppManager.Instance._notificationManager.Show(
                    pressAlt ? "文件已被删除,无法重命名" : "文件已被删除,无法播放\n" + path
                );
                AppConfig.Instance.Recents.Remove(path);
                AppConfig.Instance.Save();
                return;
            }
            if (pressAlt)
            {
                //RemoveSubtitleWindow.ShowInstance(path);
                RenameWindow.ShowInstance(path);
            }
            else if (pressCtrl)
            {
                AppCommands.Instance.RemoveBackgroundSoundCommand.ExecuteIfCan(path);
            }
            else if (pressShift)
            {
                RemoveSubtitleWindow.ShowInstance(path);
                //AppCommands.Instance.RemoveSubtitleCommand.ExecuteIfCan(path);
            }
            else
            {
                Process.Start("PotPlayerMini64.exe", AppManager.Instance.FileName);
            }
        }

        void SelectTargetFolder(object Sender, MouseButtonEventArgs E)
        {
            AppCommands.Instance.OpenFolderInWindowExplorerCommand.ExecuteIfCan();
        }

        void SelectAutoRenameTargetFolder(object Sender, MouseButtonEventArgs E)
        {
            AppCommands.Instance.OpenFolderAutoRenameCommand.ExecuteIfCan();
        }

        void MenuExit_Click(object Sender, RoutedEventArgs Args) => CloseApp();
    }
}
