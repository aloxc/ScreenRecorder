using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using ScreenRecorder.Config;

namespace ScreenRecorder.Regionor
{
    public partial class SuperRegionSelectorWindow
    {
        private static SuperRegionSelectorWindow _instance;
        private static readonly object SyncRoot = new object();
        private SuperRegionSelectorViewModel _viewModel;
        public SuperRegionSelectorWindow(SuperRegionSelectorViewModel viewModel)
        {

            InitializeComponent();
            // Prevent Closing by User
            Closing += (S, E) => E.Cancel = true;
            Loaded += RegionSelector_Loaded;
            _viewModel = viewModel;
        }
        public static SuperRegionSelectorWindow Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (SyncRoot)
                    {
                        if (_instance == null)
                        {
                            _instance = new SuperRegionSelectorWindow(SuperRegionSelectorViewModel.Instance);
                        }
                    }
                }

                return _instance;
            }
        }
        private void RegionSelector_Loaded(object sender, RoutedEventArgs e)
        {
            Region pos = AppConfig.Instance.Regions[AppConfig.Instance.CurrentRegion - 1];
            double topDip = _viewModel.TopDip;
            double heightDip = _viewModel.HeightDip;
            double leftDip = _viewModel.LeftDip;
            double top = topDip - 75;
            if (top < 10)
            {
                top = topDip + heightDip + 2;
            }
            MainWindow.Instance.Left = leftDip;
            MainWindow.Instance.Top = top;
        }

        // Prevent Maximizing
        protected override void OnStateChanged(EventArgs E)
        {
            if (WindowState != WindowState.Normal)
                WindowState = WindowState.Normal;

            base.OnStateChanged(E);
        }

        protected override void OnRenderSizeChanged(SizeChangedInfo SizeInfo)
        {

            base.OnRenderSizeChanged(SizeInfo);
        }

        public IntPtr Handle => new WindowInteropHelper(this).Handle;

        void UIElement_OnPreviewMouseLeftButtonDown(object Sender, MouseButtonEventArgs E)
        {
            DragMove();
            _viewModel.setMainWindowPosition();
        }

        

        void Thumb_OnDragDelta(object Sender, DragDeltaEventArgs E)
        {
            void DoTop()
            {
                _viewModel.ResizeFromTop(E.VerticalChange);
                _viewModel.setMainWindowPosition();
            }

            void DoLeft()
            {
                _viewModel.ResizeFromLeft(E.HorizontalChange);
                _viewModel.setMainWindowPosition();
            }

            void DoBottom()
            {
                var height = Region.Height + E.VerticalChange;

                if (height > 0)
                    Region.Height = height;

                _viewModel.setMainWindowPosition();
            }

            void DoRight()
            {
                var width = Region.Width + E.HorizontalChange;

                if (width > 0)
                    Region.Width = width;

                _viewModel.setMainWindowPosition();
            }

            if (Sender is FrameworkElement element)
            {
                switch (element.Tag)
                {
                    case "Bottom":
                        DoBottom();
                        break;

                    case "Left":
                        DoLeft();
                        break;

                    case "Right":
                        DoRight();
                        break;

                    case "TopLeft":
                        DoTop();
                        DoLeft();
                        break;

                    case "TopRight":
                        DoTop();
                        DoRight();
                        break;

                    case "BottomLeft":
                        DoBottom();
                        DoLeft();
                        break;

                    case "BottomRight":
                        DoBottom();
                        DoRight();
                        break;
                }
            }
        }
    }
}
