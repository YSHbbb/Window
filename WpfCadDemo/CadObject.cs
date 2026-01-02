using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace WpfCadDemo
{
    public abstract class CadObject
    {
        public bool IsSelected { get; set; }

        public virtual Cursor Cursor => Cursors.Arrow;
        public Point LastWorld { get; protected set; }

        // 命中检测（是否命中）
        public abstract bool HitTest(Point world);

        // 命中哪一个 Grip
        public virtual GripType HitGrip(Point world) => GripType.None;

        // 绘制
        public abstract void Draw(DrawingContext dc, Matrix w2s);

        // 行为
        public virtual void OnMouseDown(Point world, GripType grip) { }
        public virtual void OnMouseMove(Point world) { }
        public virtual void OnMouseUp() { }
    }


}
