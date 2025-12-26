using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace WpfCadDemo
{
    public sealed class CadLine : ICadDrawable
    {
        public Point Start { get; }
        public Point End { get; }

        public Pen Pen { get; }

        public CadLine(Point start, Point end, Pen pen)
        {
            Start = start;
            End = end;
            Pen = pen;
        }

        public Rect WorldBounds =>
            new Rect(Start, End);

        public void Draw(DrawingContext dc, Matrix view)
        {
            dc.DrawLine(
                Pen,
                view.Transform(Start),
                view.Transform(End));
        }
    }

}
