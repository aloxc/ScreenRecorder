namespace ScreenRecorder
{
    public interface ICaptureTarget
    {
        string DeviceName { get; }
        string Description { get; }
    }

    public class CaptureTarget : ICaptureTarget
    {
        public const string PrimaryCaptureTargetDeviceName = "primary_display";
        public const string ByUserChoiceTargetDeviceName = "user_region";

        public static readonly CaptureTarget PrimaryDisplay = new CaptureTarget(PrimaryCaptureTargetDeviceName, "主显示器");
        public static readonly CaptureTarget ByUserChoiceCaptureTarget = new CaptureTarget(ByUserChoiceTargetDeviceName, "框选区域");

        public string DeviceName { get; }
        public string Description { get; }

        public CaptureTarget(string deviceName, string description)
        {
            DeviceName = deviceName;
            Description = description;
        }
    }
}
