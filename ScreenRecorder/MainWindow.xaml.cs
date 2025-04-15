using System.Windows;
using ScreenRecorder.Extension;
using ScreenRecorder.Regionor;
using ScreenRecorder.Rename;
using ScreenRecorder.Shortcut;

namespace ScreenRecorder
{
    public partial class MainWindow : Window
    {
        public static MainWindow Instance;
        public MainWindow()
        {
            InitializeComponent();
            
            Loaded += MainWindow_Loaded ;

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

        void MenuExit_Click(object Sender, RoutedEventArgs Args) => Close();

    }
}
