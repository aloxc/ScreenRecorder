using System.Drawing;
using System.Windows;

namespace ScreenRecorder.Config
{
    public class Region : NotifyPropertyBase
    {

        public Region(int left, int top, int width, int height)
        {
            Left = left;
            Top = top;
            Width = width;
            Height = height;
        }


        public int Left
        {
            get => Get(200);
            set { Set(value); }
        }
        public int Top
        {
            get => Get(150);
            set { Set(value); }
        }
        public int Width
        {
            get => Get(500);
            set { Set(value); }
        }
        public int Height
        {
            get => Get(400);
            set { Set(value); }
        }

        public override string ToString()
        {
            return string.Format(
                "[l:{0},t:{1},w:{2},h:{3}]",
                Left,
                Top,
                Width,
                Height
            );
        }

    }
}
