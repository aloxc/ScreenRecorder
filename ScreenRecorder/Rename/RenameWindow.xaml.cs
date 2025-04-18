using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Xml.XPath;
using Notifications.Wpf;
using ScreenRecorder.Extension;

namespace ScreenRecorder.Rename
{
    public partial class RenameWindow
    {
        private string fpath = null;
        RenameWindow()
        {
            InitializeComponent();
            tbxFileName.Focus();
            tbxFileName.SelectAll();
            
        }

        public static RenameWindow Instance;
        public static bool HasWindow = false;

        public static void ShowInstance(string path = null)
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
            Instance.fpath = path == null ? AppManager.Instance.FileName : path;
            FileInfo file = new FileInfo(Instance.fpath);
            Instance.tbxFileName.Text = file.Name;
            Instance.tbxFileName.Focus();
            Instance.tbxFileName.SelectAll();

        }

        void Renameit(object sender, RoutedEventArgs e)
        {

            FileInfo file = new FileInfo(fpath);
            string directoryName = file.DirectoryName;
            string newName = directoryName + "\\" + tbxFileName.Text;
            if (!tbxFileName.Text.EndsWith("." + AppConfig.Instance.SelectedRecordFormat))
            {
                newName += "." + AppConfig.Instance.SelectedRecordFormat;
            }
            File.Move(fpath, newName);
            var index = AppConfig.Instance.Recents.IndexOf(fpath);
            if(fpath.Equals(AppManager.Instance.FileName))
            {
                AppManager.Instance.FileName = newName;
            }
            fpath = newName;
            var content = new NotificationContent
            {
                Title = "重命名",
                Message = "视频最新路径为\n" + newName + "\n点击播放",
                Type = NotificationType.Success,
               
            };
            AppConfig.Instance.Recents[index] = newName;
            AppConfig.Instance.Save();
            AppManager.Instance._notificationManager.Show(content,onClick:() => Process.Start("PotPlayerMini64.exe", fpath));
            Close();
        }
        void CloseRename(object Sender, RoutedEventArgs E)
        {
            Close();
        }

    }
}
