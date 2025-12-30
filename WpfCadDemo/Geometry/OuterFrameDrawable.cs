using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace WpfCadDemo.Geometry
{
    public sealed class OuterFrameDrawable1 :
   ICadDrawable,
   IHitTestable,
   ISelectable
    {
        public Rect WorldBounds { get; }

        public bool IsSelected { get; set; }

        private static readonly Pen NormalPen =
            new Pen(Brushes.Black, 2);

        private static readonly Pen SelectedPen =
            new Pen(Brushes.OrangeRed, 2);

        static OuterFrameDrawable1()
        {
            NormalPen.Freeze();
            SelectedPen.Freeze();
        }

        public OuterFrameDrawable1(Rect worldBounds)
        {
            WorldBounds = worldBounds;
        }

        public void Draw(DrawingContext dc, Matrix view)
        {
            Point tl = view.Transform(WorldBounds.TopLeft);
            Point br = view.Transform(WorldBounds.BottomRight);

            var rect = new Rect(tl, br);

            dc.DrawRectangle(
                null,
                IsSelected ? SelectedPen : NormalPen,
                rect);
        }

        public bool HitTest(Point world, double tol)
        {
            Rect r = WorldBounds;

            // 扩展一个世界坐标容差
            r.Inflate(tol, tol);

            return r.Contains(world);
        }
    }
}
