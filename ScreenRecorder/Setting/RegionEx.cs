using System.Drawing;

namespace ScreenRecorder.Setting
{
    public class RegionEx
    {
        public RegionEx(string regionName, int left, int top, int width, int height)
        {
            Left = left;
            Top = top;
            Width = width;
            Height = height;
            RegionName = regionName;
        }

        public string RegionName { get; set; }
        public int Left { get; set; }
        public int Top { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        public static Rectangle ToRectangle(Region region) =>
            new Rectangle(region.Left, region.Top, region.Width, region.Height);
    }
}
