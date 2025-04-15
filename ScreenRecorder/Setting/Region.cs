using System.Drawing;

namespace ScreenRecorder.Setting
{
    public class Region : NotifyPropertyBase
    {

        public Region(string regionName, int left, int top, int width, int height)
        {
            Left = left;
            Top = top;
            Width = width;
            Height = height;
            RegionName = regionName;
        }

        public string RegionName
        {
            get => Get("配置名称");
            private set { Set(value); }
        }
        public int Left
        {
            get => Get(200);
            private set { Set(value); }
        }
        public int Top
        {
            get => Get(150);
            private set { Set(value); }
        }
        public int Width
        {
            get => Get(500);
            private set { Set(value); }
        }
        public int Height
        {
            get => Get(400);
            private set { Set(value); }
        }

        public override string ToString()
        {
            return string.Format(
                "[n:{0},l:{1},t:{2},w:{3},h:{4}]",
                RegionName,
                Left,
                Top,
                Width,
                Height
            );
        }

        public static Rectangle ToRectangle(Region region) =>
            new Rectangle(region.Left, region.Top, region.Width, region.Height);
    }
}
