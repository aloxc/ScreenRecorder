using MediaEncoder;

namespace ScreenRecorder.Setting
{
    public class VideoSettings : NotifyPropertyBase
    {
        public bool CursorVisible
        {
            get => Get(false);
            set => Set(value);
        }
        public string VideoFormat
        {
            get => Get("mp4");
            set => Set(value);
        }
        public VideoCodec VideoCodec
        {
            get => Get(VideoCodec.H264);
            set => Set(value);
        }
        public int VideoBitrate
        {
            get => Get(5000000);
            set => Set(value);
        }
        public int FrameRate
        {
            get => Get(24);
            set
            {
                if (value > 30)
                {
                    Set(30);
                }
                Set(value);
            }
        }
    }
}
