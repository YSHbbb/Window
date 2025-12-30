using System.Windows;
using WpfCadDemo.Geometry;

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
            var frame = new OuterFrameDrawable1(new Rect(0, 0, 1200, 1500));
            var frame1 = new OuterFrameDrawable1(new Rect(-1200, 0, 1200, 1500));
            var frame2 = new OuterFrameDrawable1(new Rect(0, -1500, 1200, 1500));
            var frame3 = new OuterFrameDrawable1(new Rect(-1200, -1500, 1200, 1500));

            MyCadCanvas.AddDrawable(frame);
            MyCadCanvas.AddDrawable(frame1);
            MyCadCanvas.AddDrawable(frame2);
            MyCadCanvas.AddDrawable(frame3);

        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
           MyCadCanvas.Clear();



        }

    }
}
