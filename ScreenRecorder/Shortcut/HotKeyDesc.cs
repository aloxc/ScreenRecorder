using System;

namespace ScreenRecorder.Shortcut
{
    public class HotKeyDesc
    {
        private static int _index = 0;
        public HotKeyDesc(String key,String desc)
        {
            Key = key;
            Desc = desc;
            Index = ++_index + ".";
            DescExt = key + "\t" + desc;
        }

        public string Index { get; }
        public string Key { get; }
        public string Desc { get; }
        public string DescExt { get; }
    }
}
