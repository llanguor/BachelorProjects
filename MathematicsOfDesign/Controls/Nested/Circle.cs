using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace MathematicsOfDesign.Controls.Nested
{
    public class Circle : ICloneable
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Radius { get; set; }
        public Vector Speed { get; set; }
        public Brush Fill { get; set; } = Brushes.Black;

        public Circle(double x, double y, double r, Vector v)
        {
            X = x;
            Y = y;
            Radius = r;
            Speed = v;
        }
        public Circle(double x, double y, double r, Vector v, Brush fill)
        {
            X = x;
            Y = y;
            Radius = r;
            Speed = v;
            Fill = fill;
        }

        public object Clone()
        {
            return new Circle(X, Y, Radius, Speed, Fill);
        }
    }
}
