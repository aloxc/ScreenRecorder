using System;
using System.ComponentModel;
using ScreenRecorder.Config;

namespace ScreenRecorder.Regionor
{
    public class SuperRegionSelectorViewModel : NotifyPropertyBase
    {
        int _left = 50,
            _top = 50,
            _width = 500,
            _height = 500;
        string _regionName;

        const int MinWidth = 10,
            MinHeight = 10;

        public const int BorderSize = 3;
        public static SuperRegionSelectorViewModel _instance;
        private static readonly object SyncRoot = new object();
        public static SuperRegionSelectorViewModel Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (SyncRoot)
                    {
                        if (_instance == null)
                        {
                            _instance = new SuperRegionSelectorViewModel();
                        }
                    }
                }
                _instance.SetRegion();
                _instance.setMainWindowPosition();
                return _instance;
            }
        }
        public void SetRegion()
        {
            int currentRegion = AppConfig.Instance.CurrentRegion;
            Region Region = AppConfig.Instance.Regions[currentRegion - 1];
            Top = Region.Top;
            Left = Region.Left;

            Width = Region.Width;
            Height = Region.Height;
            RegionName = Region.RegionName;
        }

        public void setMainWindowPosition()
        {
            double topDip = TopDip;
            double heightDip = HeightDip;
            double leftDip = LeftDip;
            double top = topDip - 75;
            if (top < 10)
            {
                top = topDip + heightDip + 2;
            }
            MainWindow.Instance.Left = leftDip;
            MainWindow.Instance.Top = top;
        }

        public SuperRegionSelectorViewModel()
        {
        }

        public int Left
        {
            get => _left;
            set
            {
                Set(ref _left, value);
                OnPropertyChanged(nameof(LeftDip));
            }
        }
        public string RegionName
        {
            get => _regionName;
            set
            {
                Set(ref _regionName, value);
            }
        }
        public double LeftDip
        {
            get => Left / Dpi.X - BorderSize;
            set => Left = (int)Math.Round((value + BorderSize) * Dpi.X);
        }

        public int Top
        {
            get => _top;
            set
            {
                Set(ref _top, value);
                OnPropertyChanged(nameof(TopDip));
            }
        }

        public double TopDip
        {
            get => Top / Dpi.Y - BorderSize;
            set => Top = (int)Math.Round((value + BorderSize) * Dpi.Y);
        }

        public int Width
        {
            get => _width;
            set
            {
                Set(ref _width, value);
                OnPropertyChanged(nameof(WidthDip));
            }
        }

        public double WidthDip
        {
            get => Width / Dpi.X + 2 * BorderSize;
            set => Width = (int)Math.Round((value - 2 * BorderSize) * Dpi.X);
        }

        public int Height
        {
            get => _height;
            set
            {
                Set(ref _height, value);
                OnPropertyChanged(nameof(HeightDip));
            }
        }

        public double HeightDip
        {
            get => Height / Dpi.Y + 2 * BorderSize;
            set => Height = (int)Math.Round((value - 2 * BorderSize) * Dpi.Y);
        }

        public Region SelectedRegion
        {
            get => new Region(RegionName, Left, Top, Width, Height);
            set
            {
                Left = value.Left;
                Top = value.Top;
                Width = value.Width;
                Height = value.Height;
                RegionName = value.RegionName;
            }
        }

        public void ResizeFromTop(double VerticalChangeDip)
        {
            var verticalChange = (int)(VerticalChangeDip * Dpi.Y);

            var oldBottom = Top + Height;
            var top = Top + verticalChange;

            if (top <= 0)
            {
                Top = 0;
                Height = oldBottom;
                return;
            }

            var height = Height - verticalChange;

            if (height > MinHeight)
            {
                Top = top;
                Height = height;
            }
            else
            {
                Height = MinHeight;
                Top = oldBottom - MinHeight;
            }
        }

        public void ResizeFromLeft(double HorizontalChangeDip)
        {
            var horizontalChange = (int)(HorizontalChangeDip * Dpi.X);

            var oldRight = Left + Width;
            var left = Left + horizontalChange;

            if (left <= 0)
            {
                Left = 0;
                Width = oldRight;
                return;
            }

            var width = Width - horizontalChange;

            if (width > MinWidth)
            {
                Left = left;
                Width = width;
            }
            else
            {
                Width = MinWidth;
                Left = oldRight - MinWidth;
            }
        }

    }
}
