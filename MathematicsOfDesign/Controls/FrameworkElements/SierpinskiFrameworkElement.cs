using DryIoc.ImTools;
using MathematicsOfDesign.Elements.Base;
using MathematicsOfDesign.ViewModel.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml.Linq;
using Point = System.Windows.Point;

namespace MathematicsOfDesign.Controls.FrameworkElements
{
    internal class SierpinskiFrameworkElement : CustomFrameworkElementBase
    {
        #region Methods

        protected override void Draw(DrawingContext dc)
        {
            DrawSierpinskiFractal(dc, StartPoints, RCoeff);
            DrawStartPoints(dc);
        }

        private void DrawStartPoints(DrawingContext dc)
        {
            if (StartPoints == null ||
                StartPoints.Count == 0 ||
                StartPoints.Count > 2)
                return;

            const double radius = 5;
            var brush = FrameworkColor;

            foreach (var p in StartPoints)
            {
                dc.DrawEllipse(
                    brush,
                    null,
                    p,
                    radius,
                    radius);
            }
        }

        private void DrawSierpinskiFractal(DrawingContext dc, ObservableCollection<Point> anchors, double r)
        {
            if (anchors == null || anchors.Count == 0)
                return;

            int width = (int)ActualWidth;
            int height = (int)ActualHeight;

            if (width <= 0 || height <= 0)
                return;

            // создаём WriteableBitmap
            var bitmap = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);
            int stride = width * 4;
            byte[] pixels = new byte[height * stride];

            // цвет фрактала
            byte rCol = 255, gCol = 255, bCol = 255;
            if (FrameworkColor is SolidColorBrush scb)
            {
                rCol = scb.Color.R;
                gCol = scb.Color.G;
                bCol = scb.Color.B;
            }

            // инвертированный цвет для фона
            byte rInv = (byte)(255 - rCol);
            byte gInv = (byte)(255 - gCol);
            byte bInv = (byte)(255 - bCol);

            // заливаем фон инвертированным цветом
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int idx = (y * width + x) * 4;
                    pixels[idx + 0] = bInv; // B
                    pixels[idx + 1] = gInv; // G
                    pixels[idx + 2] = rInv; // R
                    pixels[idx + 3] = 255;  // A
                }
            }

            Random rnd = new Random();

            // начальная точка — случайная из anchors
            Point current = anchors[rnd.Next(anchors.Count)];

            int iterations = 50000;  // количество точек фрактала

            for (int i = 0; i < iterations; i++)
            {
                // выбираем случайную опорную точку
                Point target = anchors[rnd.Next(anchors.Count)];

                // перемещаемся к ней на коэффициент r
                current = new Point(
                    current.X + (target.X - current.X) * r / 2.0,
                    current.Y + (target.Y - current.Y) * r / 2.0
                );

                // рисуем точку фрактала
                int x = (int)current.X;
                int y = (int)current.Y;

                if (x >= 0 && x < width && y >= 0 && y < height)
                {
                    int idx = (y * width + x) * 4;
                    pixels[idx + 0] = bCol; // B
                    pixels[idx + 1] = gCol; // G
                    pixels[idx + 2] = rCol; // R
                    pixels[idx + 3] = 255;  // A
                }
            }

            // переносим pixels в bitmap
            bitmap.WritePixels(new Int32Rect(0, 0, width, height), pixels, stride, 0);

            // рисуем bitmap на DrawingContext
            dc.DrawImage(bitmap, new Rect(0, 0, width, height));
        }



        #endregion


        #region DependencyProperty

        public ObservableCollection<Point> StartPoints
        {
            get =>
                (ObservableCollection<Point>)
                GetValue(StartPointsProperty);

            set =>
                SetValue(StartPointsProperty, value);
        }

        public static readonly DependencyProperty StartPointsProperty =
        DependencyProperty.Register(
         nameof(StartPoints),
         typeof(ObservableCollection<Point>),
         typeof(SierpinskiFrameworkElement),
         new PropertyMetadata(new ObservableCollection<Point>(), OnStartPointsChanged));


        private static void OnStartPointsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SierpinskiFrameworkElement element)
            {
                if (e.OldValue is ObservableCollection<Point> oldCollection)
                    oldCollection.CollectionChanged -= element.StartPoints_CollectionChanged;

                if (e.NewValue is ObservableCollection<Point> newCollection)
                    newCollection.CollectionChanged += element.StartPoints_CollectionChanged;

                element.DrawWithAxis();
                element.InvalidateVisual();
            }
        }

        private void StartPoints_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            DrawWithAxis();
            InvalidateVisual();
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
                typeof(SierpinskiFrameworkElement),
                new PropertyMetadata(
                    new SolidColorBrush(Colors.White), PropertyChangedCallback));

        public double RCoeff
        {
            get =>
                (double)GetValue(RCoeffProperty);

            set =>
                SetValue(RCoeffProperty, value);
        }

        public static readonly DependencyProperty RCoeffProperty
            = DependencyProperty.Register(
                nameof(RCoeff),
                typeof(double),
                typeof(SierpinskiFrameworkElement),
                new PropertyMetadata(1.0, PropertyChangedCallback));

      
        private static void PropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs eventArgs)
        {
            if (dependencyObject is not SierpinskiFrameworkElement element)
            {
                throw new ArgumentException(nameof(dependencyObject));
            }

            element.DrawWithAxis();
        }

        #endregion

    }
}
