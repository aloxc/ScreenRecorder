using System.Windows;
using ScreenRecorder.Rename;
using ScreenRecorder.Shortcut;

namespace ScreenRecorder
{
    /// <summary>
    /// MainWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded ;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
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
            }
            else
            {
                if (IsVisible)
                {
                    WindowState = WindowState.Normal;
                }
                Show();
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
        }

        void MenuExit_Click(object Sender, RoutedEventArgs Args) => Close();

    }
}
