using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Lab12_Graphics
{
    public partial class MainWindow : Window
    {
        DispatcherTimer timer = new DispatcherTimer();
        double rotationAngle = 0;

        public MainWindow()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromMilliseconds(30);
            timer.Tick += Timer_Tick;
        }

        private void DrawFlower()
        {
            if (MyCanvas == null) return;
            MyCanvas.Children.Clear();

            double centerX = MyCanvas.ActualWidth / 2;
            double centerY = MyCanvas.ActualHeight / 2;
            if (centerX <= 0) return;

            int petals = 12;
            double radius = 100;

            for (int i = 0; i < petals; i++)
            {
                double angle = (2 * Math.PI / petals) * i;
                double x = centerX + radius * Math.Cos(angle);
                double y = centerY + radius * Math.Sin(angle);

                Ellipse petal = new Ellipse
                {
                    Width = 100,
                    Height = 40,
                    Fill = Brushes.MediumOrchid,
                    Stroke = Brushes.Purple,
                    StrokeThickness = 2,
                    Opacity = 0.8
                };

                RotateTransform rotate = new RotateTransform(angle * 180 / Math.PI + rotationAngle);
                petal.RenderTransform = rotate;
                petal.RenderTransformOrigin = new Point(0.5, 0.5);

                Canvas.SetLeft(petal, x - 50);
                Canvas.SetTop(petal, y - 20);
                MyCanvas.Children.Add(petal);
            }

            Ellipse center = new Ellipse { Width = 60, Height = 60, Fill = Brushes.Yellow, Stroke = Brushes.Orange, StrokeThickness = 3 };
            Canvas.SetLeft(center, centerX - 30);
            Canvas.SetTop(center, centerY - 30);
            MyCanvas.Children.Add(center);
        }

        private void Draw_Click(object sender, RoutedEventArgs e) => DrawFlower();

        private void Animate_Click(object sender, RoutedEventArgs e)
        {
            if (timer.IsEnabled) timer.Stop(); else timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            rotationAngle += 2;
            DrawFlower();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (MyCanvas.ActualWidth <= 0) return;
            try
            {
                RenderTargetBitmap rtb = new RenderTargetBitmap((int)MyCanvas.ActualWidth, (int)MyCanvas.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                rtb.Render(MyCanvas);
                PngBitmapEncoder png = new PngBitmapEncoder();
                png.Frames.Add(BitmapFrame.Create(rtb));
                using (FileStream fs = File.Create("Result_Lab12.png")) { png.Save(fs); }
                MessageBox.Show("Збережено у файл Result_Lab12.png");
            }
            catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
        }
    }
}