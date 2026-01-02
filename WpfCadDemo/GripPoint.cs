using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WpfCadDemo
{
    public enum GripType
    {
        None,
        Left,
        Right,
        Top,
        Bottom
    }


    public sealed class GripPoint
    {
        public GripType Type { get; }
        public Point WorldPos { get; }

        public GripPoint(GripType type, Point pos)
        {
            Type = type;
            WorldPos = pos;
        }
    }
}
