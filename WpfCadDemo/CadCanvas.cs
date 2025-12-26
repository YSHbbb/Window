using DevExpress.Internal.WinApi.Windows.UI.Notifications;
using DevExpress.Xpf.WindowsUI.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace WpfCadDemo
{
    /// <summary>
    /// 工业级 CAD 画布
    /// - 世界坐标：mm`
    /// - 屏幕坐标：px
    /// - 所有几何通过 ViewMatrix 映射
    /// </summary>
    public sealed class CadCanvas : FrameworkElement
    {
        #region Fields

        private readonly VisualCollection _children;
        private readonly DrawingVisual _gridVisual;
        private readonly DrawingVisual _modelVisual;
        private readonly DrawingVisual _overlayVisual;

        private readonly List<ICadDrawable> _drawables = new();

        private Matrix _view = Matrix.Identity;
        private double _lastScale = 1.0;

        private bool _isPanning;
        private Point _lastMouse;

        private ISelectable? _selected;

        #endregion

        #region Background

        public static readonly DependencyProperty BackgroundProperty =
            DependencyProperty.Register(
                nameof(Background),
                typeof(Brush),
                typeof(CadCanvas),
                new FrameworkPropertyMetadata(
                    Brushes.White,
                    FrameworkPropertyMetadataOptions.AffectsRender,
                    (_, __) => ((CadCanvas)_).RedrawGrid()));

        public Brush Background
        {
            get => (Brush)GetValue(BackgroundProperty);
            set => SetValue(BackgroundProperty, value);
        }

        #endregion

        #region Pens

        private static readonly Pen AxisPen = CreatePen(Brushes.Gray, 1);
        private static readonly Pen OriginXPen = CreatePen(Brushes.Red, 2);
        private static readonly Pen OriginYPen = CreatePen(Brushes.Green, 2);

        private static Pen CreatePen(Brush b, double px)
        {
            var p = new Pen(b, px);
            p.Freeze();
            return p;
        }

        #endregion

        #region ctor

        public CadCanvas()
        {
            Focusable = true;
            FocusVisualStyle = null;

            _children = new VisualCollection(this);

            _gridVisual = new DrawingVisual();
            _modelVisual = new DrawingVisual();
            _overlayVisual = new DrawingVisual();

            _children.Add(_gridVisual);
            _children.Add(_modelVisual);
            _children.Add(_overlayVisual);

            ClipToBounds = true;

            Loaded += (_, __) => ResetView();
            SizeChanged += (_, __) => RedrawAll();
        }

        #endregion

        #region Visual Overrides

        protected override int VisualChildrenCount => _children.Count;

        protected override Visual GetVisualChild(int index)
        {
            if (index < 0 || index >= _children.Count)
                throw new ArgumentOutOfRangeException();
            return _children[index];
        }

        #endregion

        #region Coordinate

        private Point W2S(Point p) => _view.Transform(p);

        private Point S2W(Point p)
        {
            Matrix inv = _view;
            inv.Invert();
            return inv.Transform(p);
        }

        #endregion

        #region Mouse

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();

            if (e.MiddleButton == MouseButtonState.Pressed)
            {
                _isPanning = true;
                _lastMouse = e.GetPosition(this);
                CaptureMouse();
                Cursor = Cursors.SizeAll;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (_isPanning)
            {
                Point cur = e.GetPosition(this);
                Vector delta = cur - _lastMouse;

                _view.Translate(delta.X, delta.Y);
                _lastMouse = cur;

                RedrawGrid();
                RedrawModel();
            }
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            base.OnMouseUp(e);

            _isPanning = false;
            ReleaseMouseCapture();
            Cursor = Cursors.Arrow;
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            base.OnMouseWheel(e);
            Focus();

            double zoom = e.Delta > 0 ? 1.1 : 0.9;
            Point mouse = e.GetPosition(this);

            double newScale = _view.M11 * zoom;
            if (newScale < 0.05 || newScale > 200) return;

            _view.ScaleAt(zoom, zoom, mouse.X, mouse.Y);

            RedrawGrid();
            RedrawModel();
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);

            Point world = S2W(e.GetPosition(this));

            foreach (var d in _drawables.OfType<IHitTestable>())
            {
                if (d.HitTest(world, 6))
                {
                    SetSelected(d as ISelectable);
                    return;
                }
            }

            SetSelected(null);
        }

        #endregion

        #region Selection

        private void SetSelected(ISelectable? sel)
        {
            if (_selected == sel) return;

            if (_selected != null)
                _selected.IsSelected = false;

            _selected = sel;

            if (_selected != null)
                _selected.IsSelected = true;

            RedrawModel();
        }

        #endregion

        #region Rendering

        private void RedrawAll()
        {
            RedrawGrid();
            RedrawModel();
            RedrawOverlay();
        }

        private void RedrawGrid()
        {
            using var dc = _gridVisual.RenderOpen();

            dc.DrawRectangle(
                Background ?? Brushes.Transparent,
                null,
                new Rect(0, 0, ActualWidth, ActualHeight));

            Point origin = W2S(new Point(0, 0));

            dc.DrawLine(AxisPen,
                new Point(-100000, origin.Y),
                new Point(100000, origin.Y));

            dc.DrawLine(AxisPen,
                new Point(origin.X, -100000),
                new Point(origin.X, 100000));

            dc.DrawLine(OriginXPen,
                new Point(origin.X - 6, origin.Y),
                new Point(origin.X + 6, origin.Y));

            dc.DrawLine(OriginYPen,
                new Point(origin.X, origin.Y - 6),
                new Point(origin.X, origin.Y + 6));
        }

        private void RedrawModel()
        {
            using var dc = _modelVisual.RenderOpen();

            foreach (var d in _drawables)
                d.Draw(dc, _view);
        }

        private void RedrawOverlay()
        {
            using var dc = _overlayVisual.RenderOpen();
            // 未来：尺寸、命中高亮、编辑状态
        }

        #endregion

        #region Public API

        public void ResetView()
        {
            _view = Matrix.Identity;
            _view.Translate(ActualWidth / 2, ActualHeight / 2);
            _lastScale = _view.M11;
            RedrawAll();
        }

        public void AddDrawable(ICadDrawable d)
        {
            _drawables.Add(d);
            RedrawModel();
        }

        public void Clear()
        {
            _drawables.Clear();
            _selected = null;
            RedrawModel();
        }

        #endregion
    }




}
