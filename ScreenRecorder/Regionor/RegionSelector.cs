using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace ScreenRecorder.Regionor
{
    public class RegionSelector : FrameworkElement
    {

        public event RegionSelectedHandler RegionSelected;

        private Point _downPoint,
            _movePoint;
        private Rect _selectedTargetBounds;
        private string _selectedTargetDevice;
        private bool _selectionStarted = false;
        private WindowRegion[] _windowRegions;
        private System.Windows.Forms.Screen[] _screens;

        public RegionSelector()
        {
            Focusable = false;
            _downPoint = _movePoint = new Point(0, 0);
            _selectedTargetBounds = Rect.Empty;
            _screens = System.Windows.Forms.Screen.AllScreens;
            _windowRegions = WindowRegion.GetWindowRegions();
        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            if (!_selectionStarted)
                return;

            _downPoint = _movePoint = e.GetPosition(this);

            CaptureMouse();
            var screen = _screens.FirstOrDefault(s =>
                        s.Bounds.Contains((int)_downPoint.X, (int)_downPoint.Y)
                    );
            if (screen != null)
            {
                _selectedTargetDevice = screen.DeviceName;
            }

            InvalidateVisual();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (!_selectionStarted)
                return;

            _movePoint = e.GetPosition(this);
            Cursor = Cursors.Cross;
            if (IsMouseCaptured)
            {
                InvalidateVisual();
            }
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            if (!_selectionStarted)
                return;
            ReleaseMouseCapture();
            _selectionStarted = false;
            Rect userRegion = GetUserRegion();
            RegionSelected?.Invoke(
                this,
                new RegionSelectedEventArgs(
                    _selectedTargetDevice,
                    GetScreenBounds(_selectedTargetDevice),
                    userRegion,
                    !(userRegion.Width > 0 && userRegion.Height > 0)
                )
            );
        }

        private readonly Pen _selectorPen = new Pen(Brushes.White, 2);
        private readonly Brush _dimBrush = new SolidColorBrush(Color.FromArgb(150, 0, 0, 0));

        protected override void OnRender(DrawingContext dc)
        {
            if (!_selectionStarted)
                return;

            var bounds = new Rect(0, 0, ActualWidth, ActualHeight);

            dc.DrawRectangle(Brushes.Transparent, null, bounds);

            var pathGeometry = new PathGeometry();
            pathGeometry.AddGeometry(new RectangleGeometry(bounds));
            var userRegion = GetUserRegion();
            pathGeometry.AddGeometry(new RectangleGeometry(userRegion));
            dc.DrawRectangle(null, _selectorPen, userRegion);
            dc.DrawGeometry(_dimBrush, null, pathGeometry);
        }

        private Rect GetScreenBounds(string deviceName)
        {
            var screen = _screens.FirstOrDefault(s => s.DeviceName == deviceName);
            if (screen != null)
            {
                return new Rect(
                    screen.Bounds.X,
                    screen.Bounds.Y,
                    screen.Bounds.Width,
                    screen.Bounds.Height
                );
            }
            else
            {
                return Rect.Empty;
            }
        }

        private Rect GetUserRegion()
        {
            var selectorRegion = new Rect(
                (int)Math.Min(_downPoint.X, _movePoint.X),
                (int)Math.Min(_downPoint.Y, _movePoint.Y),
                (int)Math.Abs(_downPoint.X - _movePoint.X),
                (int)Math.Abs(_downPoint.Y - _movePoint.Y)
            );
            return Rect.Intersect(GetDeviceRegion(_selectedTargetDevice), selectorRegion);
        }

        private Rect GetDeviceRegion(string deviceName)
        {
            var screen = _screens.FirstOrDefault(s => s.DeviceName == deviceName);
            if (screen != null)
            {
                return new Rect(
                    screen.Bounds.X,
                    screen.Bounds.Y,
                    screen.Bounds.Width,
                    screen.Bounds.Height
                );
            }

            return Rect.Empty;
        }

        public void StartSelection()
        {
            _selectionStarted = true;
            _downPoint = _movePoint = new Point(0, 0);
            _selectedTargetBounds = Rect.Empty;
            InvalidateVisual();
        }

        public void CancelSelection()
        {
            if (_selectionStarted)
            {
                _selectionStarted = false;
                RegionSelected?.Invoke(
                    this,
                    new RegionSelectedEventArgs(
                        null,
                        Rect.Empty,
                        Rect.Empty,
                        true
                    )
                );
                InvalidateVisual();
            }
        }
    }
}
