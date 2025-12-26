using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace WpfCadDemo
{
    public static class CadPens
    {
        public static readonly Pen Model = Create(Brushes.Blue, 1);
        public static readonly Pen Frame = Create(Brushes.Black, 2);
        public static readonly Pen Dimension = Create(Brushes.DarkRed, 1);

        private static Pen Create(Brush b, double px)
        {
            var p = new Pen(b, px);
            p.Freeze();
            return p;
        }
    }
}
