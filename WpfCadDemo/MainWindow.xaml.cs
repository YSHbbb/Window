using System.Windows;
using System.Windows.Controls;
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
            MyCadCanvas.AddObject(new WindowFrame(new Rect(0, 0, 1200, 1500)));







        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
           // MyCadCanvas.Clear();



        }

    }
}
