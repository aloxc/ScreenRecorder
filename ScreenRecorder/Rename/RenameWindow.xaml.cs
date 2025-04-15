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

        public static RenameWindow Instance;
        public static bool HasWindow = false;

        public static void ShowInstance()
        {
            if (Instance == null)
            {
                Instance = new RenameWindow();
                Instance.Closed += (S, E) =>
                {
                    Instance = null;
                    HasWindow = false;
                };
            }
            HasWindow = true;
            Instance.ShowAndFocus();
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
