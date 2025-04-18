using System.IO;

namespace ScreenRecorder.Rename
{
    public class RenameWindowModel : NotifyPropertyBase
    {

        public static RenameWindowModel _instance;
        private static readonly object SyncRoot = new object();

        private RenameWindowModel()
        {
        }
        public static RenameWindowModel Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (SyncRoot)
                    {
                        if (_instance == null)
                        {
                            _instance = new RenameWindowModel();
                        }
                    }
                }

                return _instance;
            }
        }
        public string FileName
        {
            get
            {

                if(AppManager.Instance.FileName == null || AppManager.Instance.FileName.Length == 0)
                {
                    return "";
                }
                FileInfo file = new FileInfo(AppManager.Instance.FileName);
                return file.Name;
            }
        }


    }
}
