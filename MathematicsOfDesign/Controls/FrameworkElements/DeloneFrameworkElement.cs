using MathematicsOfDesign.Elements.Base;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MathematicsOfDesign.Controls.FrameworkElements
{
    internal class DeloneFrameworkElement : CustomFrameworkElementBase
    {
        #region Methods

        protected override void Draw(DrawingContext dc)
        {
            DrawDelone(dc, StartPoints);
            DrawStartPoints(dc);
        }

        private void DrawStartPoints(DrawingContext dc)
        {
            if (StartPoints == null ||
                StartPoints.Count == 0 ||
                StartPoints.Count > 4)
                return;

            const double radius = 4;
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

        private void DrawDelone(DrawingContext dc, ObservableCollection<Point> anchors)
        {
            if (anchors == null || anchors.Count < 3)
                return;

            // Инвертируем цвет для фона
            var bgColor = FrameworkColor switch
            {
                SolidColorBrush scb => new SolidColorBrush(Color.FromRgb(
                    (byte)(255 - scb.Color.R),
                    (byte)(255 - scb.Color.G),
                    (byte)(255 - scb.Color.B))),
                _ => new SolidColorBrush(Colors.Black)
            };

            dc.DrawRectangle(bgColor, null, new Rect(RenderSize));

            var pen = new Pen(FrameworkColor, 1.5);

            int n = anchors.Count;
            for (int i = 0; i < n - 2; i++)
            {
                for (int j = i + 1; j < n - 1; j++)
                {
                    for (int k = j + 1; k < n; k++)
                    {
                        var a = anchors[i];
                        var b = anchors[j];
                        var c = anchors[k];

                        if (IsDelaunayTriangle(a, b, c, anchors))
                        {
                            // Создаем и рисуем треугольник напрямую
                            var geometry = new StreamGeometry();
                            using (var ctx = geometry.Open())
                            {
                                ctx.BeginFigure(a, false, true);
                                ctx.LineTo(b, true, false);
                                ctx.LineTo(c, true, false);
                            }
                            geometry.Freeze();
                            dc.DrawGeometry(null, pen, geometry);
                        }
                    }
                }
            }
        }

        // Проверка, что внутри окружности треугольника нет других точек
        private bool IsDelaunayTriangle(Point a, Point b, Point c, ObservableCollection<Point> points)
        {
            if (PointOrientation(a, b, c) == 0) // точки коллинеарны
                return false;

            var circle = Circumcircle(a, b, c);
            foreach (var p in points)
            {
                if (p == a || p == b || p == c) continue;
                if (Distance(p, circle.Center) < circle.Radius - 1e-6)
                    return false;
            }
            return true;
        }

        // Центр и радиус окружности, проходящей через три точки
        private (Point Center, double Radius) Circumcircle(Point a, Point b, Point c)
        {
            double d = 2 * (a.X * (b.Y - c.Y) +
                            b.X * (c.Y - a.Y) +
                            c.X * (a.Y - b.Y));

            double ux = ((a.X * a.X + a.Y * a.Y) * (b.Y - c.Y) +
                         (b.X * b.X + b.Y * b.Y) * (c.Y - a.Y) +
                         (c.X * c.X + c.Y * c.Y) * (a.Y - b.Y)) / d;

            double uy = ((a.X * a.X + a.Y * a.Y) * (c.X - b.X) +
                         (b.X * b.X + b.Y * b.Y) * (a.X - c.X) +
                         (c.X * c.X + c.Y * c.Y) * (b.X - a.X)) / d;

            var center = new Point(ux, uy);
            double radius = Distance(center, a);
            return (center, radius);
        }

        // Проверка ориентации (0 если коллинеарны)
        private double PointOrientation(Point a, Point b, Point c)
        {
            return (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
        }

        // Расстояние между точками
        private double Distance(Point p1, Point p2)
        {
            double dx = p1.X - p2.X;
            double dy = p1.Y - p2.Y;
            return Math.Sqrt(dx * dx + dy * dy);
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
         typeof(DeloneFrameworkElement),
         new PropertyMetadata(new ObservableCollection<Point>(), OnStartPointsChanged));


        private static void OnStartPointsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is DeloneFrameworkElement element)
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
                typeof(DeloneFrameworkElement),
                new PropertyMetadata(
                    new SolidColorBrush(Colors.White), PropertyChangedCallback));

        private static void PropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs eventArgs)
        {
            if (dependencyObject is not DeloneFrameworkElement element)
            {
                throw new ArgumentException(nameof(dependencyObject));
            }

            element.DrawWithAxis();
        }

        #endregion
    }
}
