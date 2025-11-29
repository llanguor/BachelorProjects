using MathematicsOfDesign.Elements;
using MathematicsOfDesign.Elements.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MathematicsOfDesign.Controls.FrameworkElements
{
    internal class JuliaFrameworkElement : CustomFrameworkElementBase
    {
        #region Methods

        protected override void Draw(DrawingContext dc)
        {
            int width = (int)ActualWidth;
            int height = (int)ActualHeight;

            if (width <= 0 || height <= 0)
                return;

            var bitmap = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);
            int stride = bitmap.BackBufferStride;
            byte[] pixels = new byte[height * stride];

            // цвета
            byte rCol = 255, gCol = 255, bCol = 255;
            if (FrameworkColor is SolidColorBrush scb)
            {
                rCol = scb.Color.R;
                gCol = scb.Color.G;
                bCol = scb.Color.B;
            }

            // обратный цвет для фона
            byte rInv = (byte)(255 - rCol);
            byte gInv = (byte)(255 - gCol);
            byte bInv = (byte)(255 - bCol);

            // Параметры Жюлиа
            double zoom = 0.8;
            int maxIterations = 300;
            double cx = RealPart;
            double cy = ImaginePart;

            for (int py = 0; py < height; py++)
            {
                for (int px = 0; px < width; px++)
                {
                    // координаты в комплексной плоскости
                    double x0 = (px - width / 2.0) * (4.0 / width) * zoom;
                    double y0 = (py - height / 2.0) * (4.0 / width) * zoom;

                    double x = x0;
                    double y = y0;
                    int iteration = 0;

                    while (x * x + y * y <= 4 && iteration < maxIterations)
                    {
                        double xTemp = x * x - y * y + cx;
                        y = 2 * x * y + cy;
                        x = xTemp;
                        iteration++;
                    }

                    int index = py * stride + px * 4;

                    if (iteration == maxIterations)
                    {
                        // внутри множества — основной цвет
                        pixels[index + 0] = bCol; // B
                        pixels[index + 1] = gCol; // G
                        pixels[index + 2] = rCol; // R
                        pixels[index + 3] = 255;  // A
                    }
                    else
                    {
                        // снаружи — инвертированный цвет
                        pixels[index + 0] = bInv;
                        pixels[index + 1] = gInv;
                        pixels[index + 2] = rInv;
                        pixels[index + 3] = 255;
                    }
                }
            }

            bitmap.WritePixels(new Int32Rect(0, 0, width, height), pixels, stride, 0);
            dc.DrawImage(bitmap, new Rect(0, 0, width, height));
        }


        #endregion


        #region DependencyProperty

        public Brush FrameworkColor
        {
            get => (Brush)GetValue(FrameworkColorProperty);
            set => SetValue(FrameworkColorProperty, value);
        }

        public static readonly DependencyProperty FrameworkColorProperty =
            DependencyProperty.Register(
                nameof(FrameworkColor),
                typeof(Brush),
                typeof(JuliaFrameworkElement),
                new PropertyMetadata(
                    new SolidColorBrush(Colors.White), PropertyChangedCallback));

        public double RealPart
        {
            get =>
                (double)GetValue(RealPartProperty);

            set =>
                SetValue(RealPartProperty, value);
        }

        public static readonly DependencyProperty RealPartProperty
            = DependencyProperty.Register(
                nameof(RealPart),
                typeof(double),
                typeof(JuliaFrameworkElement),
                new PropertyMetadata(-0.74543, PropertyChangedCallback));

        public double ImaginePart
        {
            get =>
                (double)GetValue(ImaginePartProperty);

            set =>
                SetValue(ImaginePartProperty, value);
        }

        public static readonly DependencyProperty ImaginePartProperty
            = DependencyProperty.Register(
                nameof(ImaginePart),
                typeof(double),
                typeof(JuliaFrameworkElement),
                new PropertyMetadata(0.11301, PropertyChangedCallback));


        private static void PropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs eventArgs)
        {
            if (dependencyObject is not JuliaFrameworkElement element)
            {
                throw new ArgumentException(nameof(dependencyObject));
            }

            element.DrawWithAxis();
        }

        #endregion
    }
}
