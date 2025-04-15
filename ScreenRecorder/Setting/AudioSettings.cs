using MediaEncoder;

namespace ScreenRecorder.Setting
{
    public class AudioSettings : NotifyPropertyBase
    {
        public bool RecordMicrophone
        {
            get => Get(false);
            set => Set(value);
        }

        public AudioCodec AudioCodec
        {
            get => Get(AudioCodec.Aac);
            set => Set(value);
        }
        public int AudioBitrate
        {
            get => Get(160000);
            set => Set(value);
        }
    }
}
