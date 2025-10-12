using MathematicsOfDesign.Elements;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using MathematicsOfDesign.Controls.Nested;

namespace MathematicsOfDesign.Controls
{
    internal class ChaosFrameworkElement : FrameworkElement
    {

        #region Fields

        private DateTime _lastFrame;

        private Circle _tempCircle;

        bool _tempCircleRadiusReverseDirection = false;

        #endregion


        #region Constructors

        public ChaosFrameworkElement()
        {
            CompositionTarget.Rendering += OnRendering;
            _lastFrame = DateTime.Now;
            _tempCircle = new Circle(0, 0, 10, new Vector(0, 0));
        }

        #endregion


        #region Methods Rendering

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            foreach (var circle in Circles)
            {
                dc.DrawEllipse(circle.Fill, null, new Point(circle.X, circle.Y), circle.Radius, circle.Radius);
            }

            if (IsCirclePickerOpen)
            {
                _tempCircle.X = ActualWidth / 2;
                _tempCircle.Y = ActualHeight / 2;

                dc.DrawEllipse(_tempCircle.Fill, null, new Point(_tempCircle.X, _tempCircle.Y), _tempCircle.Radius, _tempCircle.Radius);
                DrawArrow(dc);
            }
        }

        private void DrawArrow(DrawingContext dc)
        {
            var center = new Point(ActualWidth / 2, ActualHeight / 2);
            var vectorEnd = new Point(center.X + TempVectorX, center.Y + TempVectorY);

            Pen arrowPen = new Pen(TempCircleFill, 2);
            dc.DrawLine(arrowPen, center, vectorEnd);

            Vector dir = new Vector(TempVectorX, TempVectorY);
            if (dir.Length > 0.001)
            {
                dir.Normalize();
                Vector normal = new Vector(-dir.Y, dir.X);

                double headLength = 15;
                double headWidth = 6;

                Point p1 = vectorEnd - dir * headLength + normal * headWidth;
                Point p2 = vectorEnd - dir * headLength - normal * headWidth;

                dc.DrawLine(arrowPen, vectorEnd, p1);
                dc.DrawLine(arrowPen, vectorEnd, p2);

                string vectorText = $"({TempVectorX:F0}, {TempVectorY:F0})";

                FormattedText formattedText = new FormattedText(
                    vectorText,
                    System.Globalization.CultureInfo.InvariantCulture,
                    FlowDirection.LeftToRight,
                    new Typeface("Segoe UI"),
                    16,
                    Brushes.Gray,
                    VisualTreeHelper.GetDpi(this).PixelsPerDip
                );

                var textPosition = new Point(
                    vectorEnd.X - formattedText.Width / 2,
                    vectorEnd.Y + 25
                );

                dc.DrawText(formattedText, textPosition);
            }
        }

        private double _tempCirclePhase = 0;
        private void OnRendering(object? sender, EventArgs e)
        {
            var now = DateTime.Now;
            double delta = (now - _lastFrame).TotalSeconds;
            _lastFrame = now;

            foreach (var circle in Circles)
            {
                //движение согласно вектору
                circle.X += circle.Speed.X * delta;
                circle.Y += circle.Speed.Y * delta;

                //отражение от стен
                if (circle.X - circle.Radius < 0)
                {
                    circle.X = circle.Radius;
                    circle.Speed = new Vector(-circle.Speed.X, circle.Speed.Y);
                }
                if (circle.X + circle.Radius > ActualWidth)
                {
                    circle.X = ActualWidth - circle.Radius;
                    circle.Speed = new Vector(-circle.Speed.X, circle.Speed.Y);
                }
                if (circle.Y - circle.Radius < 0)
                {
                    circle.Y = circle.Radius;
                    circle.Speed = new Vector(circle.Speed.X, -circle.Speed.Y);
                }
                if (circle.Y + circle.Radius > ActualHeight)
                {
                    circle.Y = ActualHeight - circle.Radius;
                    circle.Speed = new Vector(circle.Speed.X, -circle.Speed.Y);
                }
            }

            //Обработка столкновений
            for (int i = 0; i < Circles.Count; i++)
            {
                for (int j = i + 1; j < Circles.Count; j++)
                {
                    HandleCollision(Circles[i], Circles[j]);
                }
            }

            //Анимация нового шара
            if (IsCirclePickerOpen)
            {
                const double minRadius = 5;
                const double maxRadius = 80;
                const double baseSpeed = 0.039; 
                const double k = 0.5;         
                const double factor = 2.5; 

                // гипербола: чем больше шар, тем выше скорость (фаза крутится быстрее)
                double hyperSpeed = baseSpeed * (1 + factor / ((maxRadius - _tempCircle.Radius) + k));

                _tempCirclePhase += hyperSpeed;
                if (_tempCirclePhase > Math.PI * 2)
                    _tempCirclePhase -= Math.PI * 2;

                // обратный синус (большой в центре, маленький по краям)
                double sinValue = -Math.Sin(_tempCirclePhase);

                // радиус с плавными колебаниями
                _tempCircle.Radius = minRadius + (maxRadius - minRadius) * (0.5 + 0.5 * sinValue);
            }


            InvalidateVisual();
        }

      
        private void HandleCollision(Circle c1, Circle c2)
        {
            Vector delta = new Vector(c2.X - c1.X, c2.Y - c1.Y);
            double distance = delta.Length;

            if (distance == 0) 
                return; 

            double minDist = c1.Radius + c2.Radius;
            if (distance < minDist)
            {
                // Массы пропорциональны диаметру
                double m1 = c1.Radius * 2;
                double m2 = c2.Radius * 2;

                // Разделяем шары, пропорционально массе
                double overlap = minDist - distance;
                Vector correction = delta / distance * overlap;
                c1.X -= correction.X * (m2 / (m1 + m2));
                c1.Y -= correction.Y * (m2 / (m1 + m2));
                c2.X += correction.X * (m1 / (m1 + m2));
                c2.Y += correction.Y * (m1 / (m1 + m2));

                // Скорости после столкновения
                Vector v1 = c1.Speed;
                Vector v2 = c2.Speed;
                Vector x1 = new Vector(c1.X, c1.Y);
                Vector x2 = new Vector(c2.X, c2.Y);

                Vector v1New = v1 - (2 * m2 / (m1 + m2)) * Vector.Multiply(v1 - v2, x1 - x2) / ((x1 - x2).LengthSquared) * (x1 - x2);
                Vector v2New = v2 - (2 * m1 / (m1 + m2)) * Vector.Multiply(v2 - v1, x2 - x1) / ((x2 - x1).LengthSquared) * (x2 - x1);

                c1.Speed = v1New;
                c2.Speed = v2New;
            }
        }

        #endregion


        #region Properties

        private readonly List<Circle> Circles = new();

        #endregion


        #region Dependency Properties

        public double TempVectorX
        {
            get =>
                (double)GetValue(TempVectorXProperty);

            set =>
                SetValue(TempVectorXProperty, value);
        }

        public static readonly DependencyProperty TempVectorXProperty
            = DependencyProperty.Register(
                nameof(TempVectorX),
                typeof(double),
                typeof(ChaosFrameworkElement));

        public double TempVectorY
        {
            get =>
                (double)GetValue(TempVectorYProperty);

            set =>
                SetValue(TempVectorYProperty, value);
        }

        public static readonly DependencyProperty TempVectorYProperty
            = DependencyProperty.Register(
                nameof(TempVectorY),
                typeof(double),
                typeof(ChaosFrameworkElement));

        public Brush TempCircleFill
        {
            get =>
                (Brush)GetValue(TempCircleFillProperty);

            set =>
                SetValue(TempCircleFillProperty, value);
        }

        public static readonly DependencyProperty TempCircleFillProperty
            = DependencyProperty.Register(
                nameof(TempCircleFill),
                typeof(Brush),
                typeof(ChaosFrameworkElement),
                new PropertyMetadata(Brushes.Black, TempCircleFillPropertyChangedCallback));

        private static void TempCircleFillPropertyChangedCallback(
          DependencyObject dependencyObject,
          DependencyPropertyChangedEventArgs eventArgs)
        {
            if (dependencyObject is not ChaosFrameworkElement chaos)
            {
                throw new ArgumentException($"Method can only be called from {nameof(ChaosFrameworkElement)}");
            }

            chaos._tempCircle.Fill = (Brush)eventArgs.NewValue;
          }

        public bool IsCirclePickerOpen
        {
            get =>
                (bool)GetValue(IsCirclePickerOpenProperty);

            set =>
                SetValue(IsCirclePickerOpenProperty, value);
        }

        public static readonly DependencyProperty IsCirclePickerOpenProperty
            = DependencyProperty.Register(
                nameof(IsCirclePickerOpen),
                typeof(bool),
                typeof(ChaosFrameworkElement),
                new PropertyMetadata(false, IsCirclePickerOpenPropertyChangedCallback));

        private static void IsCirclePickerOpenPropertyChangedCallback(
            DependencyObject dependencyObject,
            DependencyPropertyChangedEventArgs eventArgs)
        {
            if (dependencyObject is not ChaosFrameworkElement chaos)
            {
                throw new ArgumentException($"Method can only be called from {nameof(ChaosFrameworkElement)}");
            }

            if ((bool)eventArgs.NewValue)
            {
                
            }
            else
            {
                chaos._tempCircle.Speed = new Vector(chaos.TempVectorX * 1.8, chaos.TempVectorY * 1.8);
                chaos.Circles.Add((Circle)chaos._tempCircle.Clone());
            }

        }

        #endregion

    }
}
