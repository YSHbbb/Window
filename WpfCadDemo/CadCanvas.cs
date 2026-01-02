using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using WpfCadDemo.Geometry;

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

        private readonly List<CadObject> _objects = new();

        private Matrix _w2s = Matrix.Identity;
        private Matrix _s2w = Matrix.Identity;

        private double _zoom = 1.0;
        private Vector _pan = new(300, 300);

        private bool _isPanning;
        private Point _lastMouseScreen;

        private CadObject? _activeObject;
        private GripType _activeGrip = GripType.None;

        private const double SnapTolerance = 8; // 世界坐标

        #endregion

        #region Background

        public Brush Background { get; set; } = Brushes.White;

        #endregion

        #region ctor

        public CadCanvas()
        {
            Focusable = true;
            ClipToBounds = true;

            MouseWheel += OnMouseWheel;
            MouseMove += OnMouseMove;
            MouseDown += OnMouseDown;
            MouseUp += OnMouseUp;
        }

        #endregion

        #region Public API

        public void AddObject(CadObject obj)
        {
            _objects.Add(obj);
            InvalidateVisual();
        }

        public void Clear()
        {
            _objects.Clear();
            _activeObject = null;
            _activeGrip = GripType.None;
            InvalidateVisual();
        }

        public void ResetView()
        {
            _zoom = 1.0;
            _pan = new Vector(ActualWidth / 2, ActualHeight / 2);
            InvalidateVisual();
        }

        #endregion

        #region Rendering

        protected override void OnRender(DrawingContext dc)
        {
            dc.DrawRectangle(
                Background,
                null,
                new Rect(0, 0, ActualWidth, ActualHeight));

            UpdateMatrix();

            DrawAxis(dc);

            foreach (var obj in _objects)
                obj.Draw(dc, _w2s);
        }

        private void UpdateMatrix()
        {
            _w2s = Matrix.Identity;
            _w2s.Scale(_zoom, _zoom);
            _w2s.Translate(_pan.X, _pan.Y);

            _s2w = _w2s;
            _s2w.Invert();
        }

        private void DrawAxis(DrawingContext dc)
        {
            Point o = _w2s.Transform(new Point(0, 0));

            var pen = new Pen(Brushes.LightGray, 1);
            pen.Freeze();

            dc.DrawLine(pen, new Point(0, o.Y), new Point(ActualWidth, o.Y));
            dc.DrawLine(pen, new Point(o.X, 0), new Point(o.X, ActualHeight));
        }

        #endregion

        #region Mouse

        private void OnMouseWheel(object sender, MouseWheelEventArgs e)
        {
            const double zoomStep = 1.1;

            double scale = e.Delta > 0 ? zoomStep : 1 / zoomStep;
            double newZoom = Math.Clamp(_zoom * scale, 0.15, 100);

            if (Math.Abs(newZoom - _zoom) < 0.00001)
                return;

            Point mouseScreen = e.GetPosition(this);

            // 鼠标对应的世界坐标（旧）
            Point mouseWorld = _s2w.Transform(mouseScreen);

            // 更新缩放
            _zoom = newZoom;
            UpdateMatrix();

            // 新矩阵下世界点的屏幕位置
            Point mouseScreenAfter = _w2s.Transform(mouseWorld);

            // 平移补偿，保持鼠标为缩放中心
            _pan += mouseScreen - mouseScreenAfter;

            UpdateMatrix();
            InvalidateVisual();
        }

        private void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            Focus();

            Point screen = e.GetPosition(this);
            Point world = _s2w.Transform(screen);

            if (e.MiddleButton == MouseButtonState.Pressed)
            {
                _isPanning = true;
                _lastMouseScreen = screen;
                CaptureMouse();
                Cursor = Cursors.SizeAll;
                return;
            }

            if (e.LeftButton == MouseButtonState.Pressed)
            {
                _activeObject = null;
                _activeGrip = GripType.None;

                // 命中优先级：后画的在上
                for (int i = _objects.Count - 1; i >= 0; i--)
                {
                    var obj = _objects[i];
                    var grip = obj.HitGrip(world);
                    if (grip != GripType.None)
                    {
                        _activeObject = obj;
                        _activeGrip = grip;
                        break;
                    }
                }

                foreach (var obj in _objects)
                    obj.IsSelected = obj == _activeObject;

                _activeObject?.OnMouseDown(world, _activeGrip);

                CaptureMouse();
                InvalidateVisual();
            }
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            Point screen = e.GetPosition(this);
            Point world = _s2w.Transform(screen);

            if (_isPanning)
            {
                Vector delta = screen - _lastMouseScreen;
                _pan += delta;
                _lastMouseScreen = screen;
                InvalidateVisual();
                return;
            }

            if (_activeObject != null && _activeGrip != GripType.None)
            {
                Vector rawDelta = world - _activeObject.LastWorld;

                Vector snapped = ApplySnap(
                    _activeObject,
                    _activeGrip,
                    _activeObject.LastWorld,
                    rawDelta);

                Point newWorld = _activeObject.LastWorld + snapped;

                _activeObject.OnMouseMove(newWorld);

                Cursor = _activeObject.Cursor;
                InvalidateVisual();
                return;
            }

            // Hover 命中（仅用于 Cursor）
            Cursor = Cursors.Arrow;

            for (int i = _objects.Count - 1; i >= 0; i--)
            {
                var obj = _objects[i];
                var grip = obj.HitGrip(world);
                if (grip != GripType.None)
                {
                    Cursor = obj.Cursor;
                    break;
                }
            }
        }

        private void OnMouseUp(object sender, MouseButtonEventArgs e)
        {
            _isPanning = false;

            _activeObject?.OnMouseUp();
            _activeObject = null;
            _activeGrip = GripType.None;

            ReleaseMouseCapture();
            Cursor = Cursors.Arrow;
        }

        #endregion

        #region Snap

        private Vector ApplySnap(
            CadObject target,
            GripType grip,
            Point originWorld,
            Vector delta)
        {
            foreach (var obj in _objects)
            {
                if (obj == target) continue;
                if (obj is not ISnapProvider provider) continue;

                foreach (var line in provider.GetSnapLines())
                {
                    // 垂直吸附（左右拉伸）
                    if (line.IsVertical &&
                        (grip == GripType.Left || grip == GripType.Right))
                    {
                        double x = originWorld.X + delta.X;
                        double dx = line.Value - x;

                        if (Math.Abs(dx) <= SnapTolerance)
                            return new Vector(delta.X + dx, delta.Y);
                    }

                    // 水平吸附（上下拉伸）
                    if (!line.IsVertical &&
                        (grip == GripType.Top || grip == GripType.Bottom))
                    {
                        double y = originWorld.Y + delta.Y;
                        double dy = line.Value - y;

                        if (Math.Abs(dy) <= SnapTolerance)
                            return new Vector(delta.X, delta.Y + dy);
                    }
                }
            }

            return delta;
        }

        #endregion
    }









}
