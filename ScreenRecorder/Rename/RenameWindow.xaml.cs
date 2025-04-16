using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using Notifications.Wpf;
using ScreenRecorder.Extension;

namespace ScreenRecorder.Rename
{
    public partial class RenameWindow
    {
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
            FileInfo file = new FileInfo(AppManager.Instance.FileName);
            Instance.tbxFileName.Text = file.Name;
            Instance.tbxFileName.Focus();
            Instance.tbxFileName.SelectAll();

        }

        void Renameit(object sender, RoutedEventArgs e)
        {

            FileInfo file = new FileInfo(AppManager.Instance.FileName);
            string directoryName = file.DirectoryName;
            string newName = directoryName + "\\" + tbxFileName.Text;
            if (!tbxFileName.Text.EndsWith("." + AppConfig.Instance.SelectedRecordFormat))
            {
                newName += "." + AppConfig.Instance.SelectedRecordFormat;
            }
            File.Move(AppManager.Instance.FileName, newName);
            AppManager.Instance.FileName = newName;
            var content = new NotificationContent
            {
                Title = "重命名",
                Message = "视频最新路径为\n" + newName ,
                Type = NotificationType.Success,
               
            };
            AppManager.Instance._notificationManager.Show(content,onClick:() => Process.Start("PotPlayerMini64.exe", AppManager.Instance.FileName));
            Close();
        }
        void CloseRename(object Sender, RoutedEventArgs E)
        {
            Close();
        }

    }
}
