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
using ScreenRecorder.Regionor;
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
            if (!string.IsNullOrWhiteSpace(AppConfig.Instance.AutoRenameDirectory) && !string.IsNullOrWhiteSpace(AppConfig.Instance.AutoRenameRemoveString))
            {
                StartWatching();
            }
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
                    Thread.Sleep(900);//有可能文件还没完成写入
                    string newPath = System.IO.Path.Combine(AppConfig.Instance.AutoRenameDirectory, newFileName);
                    File.Move(e.FullPath, newPath);
                }
                catch (Exception ex)
                {
                    Dispatcher.Invoke(() =>
                    {
                        AppManager.Instance._notificationManager.Show($"重命名失败: \n{ex.Message}");
                    });
                }
            }
        }
        private void AutoRenameDirectory_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(AppConfig.Instance.AutoRenameDirectory) &&
                       !string.IsNullOrWhiteSpace(AppConfig.Instance.AutoRenameRemoveString))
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
            if (!string.IsNullOrWhiteSpace(AppConfig.Instance.AutoRenameDirectory) &&
                !string.IsNullOrWhiteSpace(AppConfig.Instance.AutoRenameRemoveString))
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
                EnableRaisingEvents = true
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
            if (!File.Exists(path))
            {
                AppManager.Instance._notificationManager.Show(pressAlt? "文件已被删除,无法重命名" : "文件已被删除,无法播放\n" + path);
                AppConfig.Instance.Recents.Remove(path);
                AppConfig.Instance.Save();
                return;
            }
            if (pressAlt)
            {
                RenameWindow.ShowInstance(path);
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
