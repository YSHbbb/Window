using System;
using System.Windows;
using System.Windows.Media;

namespace WpfCadDemo
{
    public interface ICadDrawable
    {


        /// <summary>
        /// 绘制（Matrix = 世界 → 屏幕）
        /// </summary>
        void Draw(DrawingContext dc, Matrix view);
    }

}
