using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Point = System.Windows.Point;

namespace WpfCadDemo.Geometry
{

    public sealed class WindowFrame : CadObject, ISnapProvider
    {
        public Rect WorldRect;
        public double FrameWidth = 60;

        private GripType _activeGrip = GripType.None;
        private Point _lastWorld;

        public WindowFrame(Rect rect)
        {
            WorldRect = rect;
        }

        public override Cursor Cursor =>
            _activeGrip switch
            {
                GripType.Left or GripType.Right => Cursors.SizeWE,
                GripType.Top or GripType.Bottom => Cursors.SizeNS,
                _ => Cursors.Arrow
            };

        public override void Draw(DrawingContext dc, Matrix w2s)
        {
            // 外框（世界坐标）
            Rect outer = WorldRect;
            outer.Inflate(FrameWidth / 2, FrameWidth / 2);

            // 内框
            Rect inner = WorldRect;
            inner.Inflate(-FrameWidth / 2, -FrameWidth / 2);

            if (inner.Width <= 0 || inner.Height <= 0)
                return;

            // 转屏幕
            Rect sOuter = Rect.Transform(outer, w2s);
            Rect sInner = Rect.Transform(inner, w2s);

            var outerGeo = new RectangleGeometry(sOuter);
            var innerGeo = new RectangleGeometry(sInner);

            var frameGeo = new CombinedGeometry(
                GeometryCombineMode.Exclude,
                outerGeo,
                innerGeo);

            Brush fill = IsSelected
                ? new SolidColorBrush(Color.FromArgb(80, 255, 140, 0))
                : new SolidColorBrush(Color.FromArgb(60, 120, 120, 120));

            fill.Freeze();

            var pen = new System.Windows.Media.Pen(
                IsSelected ? Brushes.OrangeRed : Brushes.Black,
                1.5);
            pen.Freeze();

            dc.DrawGeometry(fill, pen, frameGeo);
        }

        // ===================== 命中系统 =====================

        public override bool HitTest(Point w)
        {
            Rect outer = WorldRect;
            outer.Inflate(FrameWidth / 2, FrameWidth / 2);

            Rect inner = WorldRect;
            inner.Inflate(-FrameWidth / 2, -FrameWidth / 2);

            return outer.Contains(w) && !inner.Contains(w);
        }

        public override GripType HitGrip(Point w)
        {
            double tol = FrameWidth / 2;

            if (Math.Abs(w.X - WorldRect.Left) <= tol &&
                w.Y >= WorldRect.Top - tol &&
                w.Y <= WorldRect.Bottom + tol)
                return GripType.Left;

            if (Math.Abs(w.X - WorldRect.Right) <= tol &&
                w.Y >= WorldRect.Top - tol &&
                w.Y <= WorldRect.Bottom + tol)
                return GripType.Right;

            if (Math.Abs(w.Y - WorldRect.Top) <= tol &&
                w.X >= WorldRect.Left - tol &&
                w.X <= WorldRect.Right + tol)
                return GripType.Top;

            if (Math.Abs(w.Y - WorldRect.Bottom) <= tol &&
                w.X >= WorldRect.Left - tol &&
                w.X <= WorldRect.Right + tol)
                return GripType.Bottom;

            return GripType.None;
        }

        // ===================== 交互 =====================

        public override void OnMouseDown(Point world, GripType grip)
        {
            _activeGrip = grip;
            _lastWorld = world;
            IsSelected = true;
        }

        public override void OnMouseMove(Point world)
        {
            if (_activeGrip == GripType.None)
                return;

            Vector d = world - _lastWorld;
            Rect r = WorldRect;

            switch (_activeGrip)
            {
                case GripType.Left:
                    r = new Rect(r.Left + d.X, r.Top, r.Width - d.X, r.Height);
                    break;
                case GripType.Right:
                    r = new Rect(r.Left, r.Top, r.Width + d.X, r.Height);
                    break;
                case GripType.Top:
                    r = new Rect(r.Left, r.Top + d.Y, r.Width, r.Height - d.Y);
                    break;
                case GripType.Bottom:
                    r = new Rect(r.Left, r.Top, r.Width, r.Height + d.Y);
                    break;
            }

            // 防止反向 / 崩溃
            if (r.Width > FrameWidth && r.Height > FrameWidth)
                WorldRect = r;

            _lastWorld = world;
        }

        public override void OnMouseUp()
        {
            _activeGrip = GripType.None;
        }
        public void ApplyStretch(GripType grip, Vector d)
        {
            Rect r = WorldRect;

            switch (grip)
            {
                case GripType.Left:
                    r = new Rect(r.Left + d.X, r.Top, r.Width - d.X, r.Height);
                    break;
                case GripType.Right:
                    r = new Rect(r.Left, r.Top, r.Width + d.X, r.Height);
                    break;
                case GripType.Top:
                    r = new Rect(r.Left, r.Top + d.Y, r.Width, r.Height - d.Y);
                    break;
                case GripType.Bottom:
                    r = new Rect(r.Left, r.Top, r.Width, r.Height + d.Y);
                    break;
            }

            if (r.Width > 1 && r.Height > 1)
                WorldRect = r;
        }


        public IEnumerable<SnapLine> GetSnapLines()
        {
            yield return new SnapLine(true, WorldRect.Left);
            yield return new SnapLine(true, WorldRect.Right);
            yield return new SnapLine(false, WorldRect.Top);
            yield return new SnapLine(false, WorldRect.Bottom);
        }
    }






}
