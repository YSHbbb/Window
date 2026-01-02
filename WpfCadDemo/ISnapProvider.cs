using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.Design.Behavior;

namespace WpfCadDemo
{
    public interface ISnapProvider
    {
        IEnumerable<SnapLine> GetSnapLines();
    }
    public readonly struct SnapLine
    {
        public readonly bool IsVertical;
        public readonly double Value; // X 或 Y（世界坐标）

        public SnapLine(bool vertical, double value)
        {
            IsVertical = vertical;
            Value = value;
        }
    }


}
