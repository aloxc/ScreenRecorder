using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using ScreenRecorder.Extension;

namespace ScreenRecorder.Shortcut
{
    public class HotKeyDesc : NotifyPropertyBase
    {

        private static volatile HotKeyDesc _instance;
        private static object _syncRoot = new object();
        private readonly static Path Blank = Application.Current.Resources["Icon_Blank"] as Path;

        public static HotKeyDesc Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_syncRoot)
                    {
                        if (_instance == null)
                        {
                            _instance = new HotKeyDesc();
                        }

                    }
                }
                return _instance;
            }
        }
        private HotKeyDesc() { }
        public HotKeyDesc(HotkeyModel model)
        {
            string kdesc = "";
            if (model.Modifiers != ModifierKeys.None)
            {
                kdesc = Enum.GetName(typeof(ModifierKeys), model.Modifiers);
                kdesc += "+";
                if (model.Key.ToString().Length > 1)
                {
                    kdesc += model.Key.ToString().Replace("D", "");
                }
                else
                {
                    kdesc += model.Key.ToString();
                }
            }
            else
            {
                kdesc = model.Key.ToString();
                if (kdesc.Length > 1)
                {
                    kdesc = kdesc.Replace("D", "");
                }
            }
            Geometry iconData = null;
            if (model.IconName != null)
            {
                Path p = Application.Current.Resources[model.IconName] as Path;
                iconData = p.Data.Clone();
            }
            else
            {
                iconData = Blank.Data.Clone();
            }
            this.Key = kdesc;
            this.Desc = model.ServiceName.Description();
            this.IconData = iconData;
            this.DescExt = kdesc + "\t" + model.ServiceName.Description();
        }


        public string Key { get; }
        public string Desc { get; }
        public Geometry IconData { get; }
        public string DescExt { get; }
        public List<HotKeyDesc> HotKeys
        {
            get
            {
                var Blank = Application.Current.Resources["Icon_Blank"] as Path;

                List<HotKeyDesc> hotKeys = new List<HotKeyDesc>();
                foreach (var hs in HotKeySetup.Instance.AllHotKeys)
                {
                    hotKeys.Add(new HotKeyDesc(hs));
                }
                
                return hotKeys;
            }
        }
    }
}
