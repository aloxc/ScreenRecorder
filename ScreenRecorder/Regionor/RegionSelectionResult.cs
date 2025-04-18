using System.Windows;

namespace ScreenRecorder.Regionor
{
    public class RegionSelectionResult
    {
        public string DeviceName { get; private set; }
        public Rect Region { get; private set; }

        public RegionSelectionResult(string deviceName, Rect region)
        {
            DeviceName = deviceName;
            Region = region;
        }
    }
}
