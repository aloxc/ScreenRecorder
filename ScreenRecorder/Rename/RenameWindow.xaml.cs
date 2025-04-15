using System.IO;
using System.Windows;
using ScreenRecorder.Extension;

namespace ScreenRecorder.Rename
{
    public partial class RenameWindow
    {
        private static string tempName = "";
        RenameWindow()
        {
            InitializeComponent();
            tbxFileName.Focus();
            tbxFileName.SelectAll();
            
        }

        public static RenameWindow _instance;
        public static bool HasWindow = false;

        public static void ShowInstance()
        {
            if (_instance == null)
            {
                _instance = new RenameWindow();
                _instance.Closed += (S, E) =>
                {
                    _instance = null;
                    HasWindow = false;
                };
            }
            HasWindow = true;
            _instance.ShowAndFocus();
        }

        void Renameit(object sender, RoutedEventArgs e)
        {
            FileInfo file = new FileInfo(tempName);
            string directoryName = file.DirectoryName;
            string newName = directoryName + "\\" + tbxFileName.Text;
            if (!tbxFileName.Text.EndsWith(".mp4"))
            {
                newName += ".mp4";
            }
            File.Move(tempName, newName);
            tempName = newName;
            Close();
        }
        void CloseRename(object Sender, RoutedEventArgs E)
        {
            Close();
        }

    }
}
