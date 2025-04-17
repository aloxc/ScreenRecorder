using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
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
        private DispatcherTimer timer;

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
                RepeatBehavior = RepeatBehavior.Forever
            };

            // 启动动画
            StartColorAnimation();
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            SuperRegionSelectorWindow.Instance.ShowAndFocus();
            SuperRegionSelectorWindow.Instance.Visibility = Visibility.Visible;
            SuperRegionSelectorWindow.Instance.Activate();
            SuperRegionSelectorWindow.Instance.Owner = this;
            HotKeySetup.Instance.RegisteHotKey();
            InitRegions();
        }

        private void InitRegions()
        {
            //var changes = HotKeySetup.Instance.AllHotKeys
            //    .Where(x => x.Command == AppCommands.Instance.ChangeConfigCommand);
            ////RegionButtonContainer.Children.Clear();
            //for(int i = 1; i<=9;i++)
            //{
            //    var path = (Path)FindResource("Icon_d" + i);

            //}
            //foreach (var ch in changes)
            //{

            //}
            //Console.WriteLine(changes);
        }
        private void StartColorAnimation()
        {
            var iconBrush = new SolidColorBrush(Colors.Red);
            iconBrush.BeginAnimation(SolidColorBrush.ColorProperty, _colorAnimation);

            // 使用DispatcherTimer定期更新图标
            timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(100)
            };

            timer.Tick += (s, e) =>
            {
                AppTaskbarIcon.IconSource = CreateColoredIcon(iconBrush.Color);
            };

            timer.Start();
        }

        private ImageSource CreateColoredIcon(System.Windows.Media.Color color)
        {
            var drawing = new GeometryDrawing(
                new SolidColorBrush(color),
                null,
                ((GeometryDrawing)((DrawingImage)Resources["TrayIconBase"]).Drawing).Geometry);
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

        void CloseButton_Click(object Sender, RoutedEventArgs Args) =>CloseApp();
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
            if(timer != null && timer.IsEnabled)
            {
                timer.Stop();
            }
            AppTaskbarIcon.Dispose();
            Application.Current.Shutdown();

            Close();
        }

        void SelectTargetFolder(object Sender, MouseButtonEventArgs E)
        {
            AppCommands.Instance.OpenFolderInWindowExplorerCommand.ExecuteIfCan();
        }

        void MenuExit_Click(object Sender, RoutedEventArgs Args) => CloseApp();

    }
}
