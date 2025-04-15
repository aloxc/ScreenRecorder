using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Shapes;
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

        public MainWindow()
        {
            InitializeComponent();

            Loaded += MainWindow_Loaded;

            Instance = this;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            SuperRegionSelectorWindow.Instance.ShowAndFocus();
            SuperRegionSelectorWindow.Instance.Visibility = Visibility.Visible;
            SuperRegionSelectorWindow.Instance.Activate();
            SuperRegionSelectorWindow.Instance.Owner = this;
            string message = HotKeySetup.Instance.RegisteHotKey();
            if (message != null)
            {
                System.Windows.Forms.MessageBox.Show(message);
            }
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

        void CloseButton_Click(object Sender, RoutedEventArgs Args)
        {
            if (RenameWindow.Instance != null && RenameWindow.HasWindow)
            {
                RenameWindow.Instance.Close();
            }
            Close();
            if (SuperRegionSelectorWindow.Instance != null)
            {
                SuperRegionSelectorWindow.Instance.Close();
            }
        }

        void SelectTargetFolder(object Sender, MouseButtonEventArgs E)
        {
            AppCommands.Instance.OpenFolderInWindowExplorerCommand.ExecuteIfCan();
        }

        void MenuExit_Click(object Sender, RoutedEventArgs Args) => Close();
    }
}
