using MathematicsOfDesign.Elements.Base;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace MathematicsOfDesign.Controls.FrameworkElements
{
    internal class VoronoiFrameworkElement : CustomFrameworkElementBase
    {
        #region Methods

        protected override void Draw(DrawingContext dc)
        {
            DrawVoronoi(dc);
            DrawStartPoints(dc);
        }

        private void DrawStartPoints(DrawingContext dc)
        {
            if (StartPoints == null ||
                StartPoints.Count == 0)
                return;

            const double radius = 3;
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

        private void DrawVoronoi(DrawingContext dc)
        {
            if (StartPoints == null || StartPoints.Count == 0)
                return;

            double width = ActualWidth;
            double height = ActualHeight;
            if (width == 0 || height == 0)
                return;

            // Фон — основной цвет
            dc.DrawRectangle(FrameworkColor, null, new Rect(0, 0, width, height));

            // Для каждой точки будем хранить список точек, которые принадлежат ее ячейке
            var cellPoints = new Dictionary<Point, List<Point>>();
            foreach (var pt in StartPoints)
                cellPoints[pt] = new List<Point>();

            int step = 5; // разрешение сетки
            for (double x = 0; x < width; x += step)
            {
                for (double y = 0; y < height; y += step)
                {
                    var p = new Point(x, y);
                    var nearest = StartPoints.OrderBy(pt => DistanceSquared(pt, p)).First();
                    cellPoints[nearest].Add(p);
                }
            }

            // Рисуем полигоны Вороного — инвертированный цвет
            var invertedBrush = InvertColor(FrameworkColor);
            foreach (var kvp in cellPoints)
            {
                var points = kvp.Value;
                if (points.Count < 3) continue;

                // Строим выпуклую оболочку для этих точек (приближение полигона)
                var hull = ConvexHull(points);
                var pathFigure = new PathFigure();
                pathFigure.StartPoint = hull[0];
                for (int i = 1; i < hull.Count; i++)
                    pathFigure.Segments.Add(new LineSegment(hull[i], true));
                pathFigure.IsClosed = true;

                var pathGeometry = new PathGeometry();
                pathGeometry.Figures.Add(pathFigure);

                dc.DrawGeometry(invertedBrush, new Pen(Brushes.Black, 1), pathGeometry);
            }

            // Рисуем точки
            const double radius = 4;
            foreach (var p in StartPoints)
                dc.DrawEllipse(Brushes.Black, null, p, radius, radius);
        }

        private double DistanceSquared(Point a, Point b)
        {
            double dx = a.X - b.X;
            double dy = a.Y - b.Y;
            return dx * dx + dy * dy;
        }

        // Простая выпуклая оболочка для полигона (Graham scan)
        private List<Point> ConvexHull(List<Point> points)
        {
            if (points.Count <= 3) return points;

            var sorted = points.OrderBy(p => p.X).ThenBy(p => p.Y).ToList();

            List<Point> lower = new();
            foreach (var p in sorted)
            {
                while (lower.Count >= 2 && Cross(lower[lower.Count - 2], lower[lower.Count - 1], p) <= 0)
                    lower.RemoveAt(lower.Count - 1);
                lower.Add(p);
            }

            List<Point> upper = new();
            for (int i = sorted.Count - 1; i >= 0; i--)
            {
                var p = sorted[i];
                while (upper.Count >= 2 && Cross(upper[upper.Count - 2], upper[upper.Count - 1], p) <= 0)
                    upper.RemoveAt(upper.Count - 1);
                upper.Add(p);
            }

            lower.RemoveAt(lower.Count - 1);
            upper.RemoveAt(upper.Count - 1);
            lower.AddRange(upper);
            return lower;
        }

        private double Cross(Point o, Point a, Point b)
        {
            return (a.X - o.X) * (b.Y - o.Y) - (a.Y - o.Y) * (b.X - o.X);
        }

        private Brush InvertColor(Brush brush)
        {
            if (brush is SolidColorBrush scb)
            {
                Color c = scb.Color;
                return new SolidColorBrush(Color.FromRgb((byte)(255 - c.R), (byte)(255 - c.G), (byte)(255 - c.B)));
            }
            return Brushes.White;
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
         typeof(VoronoiFrameworkElement),
         new PropertyMetadata(new ObservableCollection<Point>(), OnStartPointsChanged));


        private static void OnStartPointsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is VoronoiFrameworkElement element)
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
                typeof(VoronoiFrameworkElement),
                new PropertyMetadata(
                    new SolidColorBrush(Colors.White), PropertyChangedCallback));

        private static void PropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs eventArgs)
        {
            if (dependencyObject is not VoronoiFrameworkElement element)
            {
                throw new ArgumentException(nameof(dependencyObject));
            }

            element.DrawWithAxis();
        }

        #endregion
    }
}
