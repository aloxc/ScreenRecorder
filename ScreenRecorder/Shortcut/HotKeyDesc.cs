using System;
using System.Collections.Generic;
using System.Windows.Documents;
using System.Windows.Input;
using ScreenRecorder.Extension;

namespace ScreenRecorder.Shortcut
{
    public class HotKeyDesc : NotifyPropertyBase
    {

        private static volatile HotKeyDesc _instance;
        private static object _syncRoot = new object();

        private static int _index = 0;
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
        private HotKeyDesc(String key, String desc)
        {
            Key = key;
            Desc = desc;
            Index = ++_index + "";
            DescExt = key + "\t" + desc;
        }

        public string Index { get; }
        public string Key { get; }
        public string Desc { get; }
        public string DescExt { get; }
        public List<HotKeyDesc> HotKeys
        {
            get
            {
                List<HotKeyDesc> hotKeys = new List<HotKeyDesc>();
                foreach (var hs in HotKeySetup.Instance.AllHotKeys)
                {
                    string kdesc = "";
                    if (hs.Modifiers != ModifierKeys.None)
                    {
                        kdesc = Enum.GetName(typeof(ModifierKeys), hs.Modifiers);
                        kdesc += "+";
                        if (hs.Key.ToString().Length > 1)
                        {
                            kdesc += hs.Key.ToString().Replace("D", "");
                        }
                        else
                        {
                            kdesc += hs.Key.ToString();
                        }
                    }
                    else
                    {
                        kdesc = hs.Key.ToString();
                        if (kdesc.Length > 1)
                        {
                            kdesc = kdesc.Replace("D", "");
                        }
                    }
                    hotKeys.Add(new HotKeyDesc(kdesc, hs.ServiceName.Description()));
                }
                return hotKeys;
            }
        }
    }
}
