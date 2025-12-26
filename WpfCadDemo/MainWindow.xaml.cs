using DevExpress.Map.Native;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfCadDemo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            //this.Loaded += (s, e) => MyCadCanvas.ResetView();
        }
        private void BtnLoad_Click(object sender, RoutedEventArgs e)
        {
            //var pen = new Pen(Brushes.DarkTurquoise, 2);
            //pen.Freeze();

            //MyCadCanvas.AddDrawable(
            //    new CadLine(
            //        new Point(-1000, -500),
            //        new Point(800, 1200),
            //        pen));
            var frame = new OuterFrameDrawable(new Rect(0, 0, 1200, 1500));
            MyCadCanvas.AddDrawable(frame);

        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
           MyCadCanvas.Clear();



        }

    }
}
