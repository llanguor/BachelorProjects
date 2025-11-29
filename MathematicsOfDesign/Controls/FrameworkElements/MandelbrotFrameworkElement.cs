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
    internal class MandelbrotFrameworkElement : CustomFrameworkElementBase
    {
        protected override void Draw(DrawingContext dc)
        {
            if (ActualWidth <= 1 || ActualHeight <= 1)
                return;

            int w = (int)ActualWidth;
            int h = (int)ActualHeight;

            var pixels = new byte[w * h * 4];

            int maxIter = 200;

            // Получаем выбранный цвет
            Color baseColor = Colors.Black;
            if (FrameworkColor is SolidColorBrush sb)
                baseColor = sb.Color;

            // Инвертируем цвет
            Color invColor = Color.FromRgb(
                (byte)(255 - baseColor.R),
                (byte)(255 - baseColor.G),
                (byte)(255 - baseColor.B));

            // Оригинальный диапазон Мандельброта
            double mandelbrotWidth = 3.5;
            double mandelbrotHeight = 2.0;

            // Выбираем масштаб по меньшей стороне
            double scale = Math.Min(w / mandelbrotWidth, h / mandelbrotHeight);

            // Размер отрисовки в пикселях
            double drawW = mandelbrotWidth * scale;
            double drawH = mandelbrotHeight * scale;

            // Смещение для центрирования
            double offsetX = (w - drawW) / 2.0;
            double offsetY = (h - drawH) / 2.0;

            for (int py = 0; py < h; py++)
            {
                for (int px = 0; px < w; px++)
                {
                    int index = (py * w + px) * 4;

                    // Проверяем — попадает ли пиксель внутрь области Мандельброта
                    if (px < offsetX || px >= offsetX + drawW ||
                        py < offsetY || py >= offsetY + drawH)
                    {
                        // Снаружи → фон (инвертированный цвет)
                        pixels[index + 0] = invColor.B;
                        pixels[index + 1] = invColor.G;
                        pixels[index + 2] = invColor.R;
                        pixels[index + 3] = 255;
                        continue;
                    }

                    // Переводим в координаты Мандельброта
                    double cr = ((px - offsetX) / scale) - 2.5;
                    double ci = ((py - offsetY) / scale) - 1.0;

                    double zr = 0.0;
                    double zi = 0.0;
                    double zr2 = 0.0, zi2 = 0.0;
                    int iter = 0;

                    while (iter < maxIter && (zr2 + zi2) <= 4.0)
                    {
                        zi = 2 * zr * zi + ci;
                        zr = zr2 - zi2 + cr;

                        zr2 = zr * zr;
                        zi2 = zi * zi;

                        iter++;
                    }

                    if (iter == maxIter)
                    {
                        // Внутри множества → выбранный цвет
                        pixels[index + 0] = baseColor.B;
                        pixels[index + 1] = baseColor.G;
                        pixels[index + 2] = baseColor.R;
                        pixels[index + 3] = 255;
                    }
                    else
                    {
                        // Снаружи → инвертированный цвет
                        pixels[index + 0] = invColor.B;
                        pixels[index + 1] = invColor.G;
                        pixels[index + 2] = invColor.R;
                        pixels[index + 3] = 255;
                    }
                }
            }

            // Создаём BitmapSource и отрисовываем
            var bmp = BitmapSource.Create(
                w, h,
                96, 96,
                PixelFormats.Bgra32,
                null,
                pixels,
                w * 4);

            dc.DrawImage(bmp, new Rect(0, 0, w, h));
        }



        public Brush FrameworkColor
        {
            get => (Brush)GetValue(FrameworkColorProperty);
            set => SetValue(FrameworkColorProperty, value);
        }

        public static readonly DependencyProperty FrameworkColorProperty =
            DependencyProperty.Register(
                nameof(FrameworkColor),
                typeof(Brush),
                typeof(MandelbrotFrameworkElement),
                new PropertyMetadata(
                    new SolidColorBrush(Colors.White), PropertyChangedCallback));


        private static void PropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs eventArgs)
        {
            if (dependencyObject is not MandelbrotFrameworkElement element)
            {
                throw new ArgumentException(nameof(dependencyObject));
            }

            element.DrawWithAxis();
        }
    }
}
