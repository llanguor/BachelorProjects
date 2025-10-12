using DistributedSystems.LaboratoryWork.Nuget.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MathematicsOfDesign.Controls
{
    public partial class Chaos : UserControl
    {
        #region Constructors

        public Chaos()
        {
            InitializeComponent();
            Circles = new();
            Circles.Add(new Circle(100,100,10, new Vector(5,5)));
            _timer.Tick += _timer_Tick;
        }

        #endregion


        #region Fields

        System.Windows.Threading.DispatcherTimer _timer = new()
        {
            Interval = TimeSpan.FromMilliseconds(10),
            IsEnabled = true
        };

        #endregion


        #region Properties

        public ObservableCollection<Circle> Circles { get; }

        #endregion


        #region Events
        private void _timer_Tick(object? sender, EventArgs e)
        {
            foreach(var circle in Circles)
            {
                var newX = circle.X + circle.Speed.X;
                var newY = circle.Y + circle.Speed.Y;
                

                
                if(newX-circle.Radius>=0 &&
                   newY-circle.Radius>=0 &&
                   newX+circle.Radius<ActualWidth &&
                   newY+circle.Radius<ActualHeight)
                {
                    circle.X = newX;
                    circle.Y = newY;
                }    
            }
        }

        #endregion


        #region Methods





        #endregion


        #region DependencyProperties

        public Brush ItemsBrush
        {
            get =>
                (Brush)GetValue(ItemsBrushProperty);

            set =>
                SetValue(ItemsBrushProperty, value);
        }

        public static readonly DependencyProperty ItemsBrushProperty = 
            DependencyProperty.Register(
                nameof(ItemsBrush), 
                typeof(Brush), 
                typeof(Chaos), 
                new PropertyMetadata(Brushes.Black));



        #endregion


        #region DependencyProperties Callbacks



        #endregion


        #region Nested

        public class Circle : ViewModelBase
        { 
        
            private double _x;
            private double _y;
            private double _radius;
            private Vector _speed;


            public Circle(int radius)
            {
                Radius = radius;
            }

            public Circle(int radius, Vector speed)
            {
                Radius = radius;
                Speed = speed;
            }

            public Circle(int x, int y, int radius, Vector speed)
            {
                X = x;
                Y = y;
                Radius = radius;
                Speed = speed;
            }

            public double X
            {
                get =>
                    _x;

                set
                {
                    _x = value;
                    RaisePropertiesChanged(nameof(X));
                }
            }

            public double Y
            {
                get =>
                    _y;

                set
                {
                    _y = value;
                    RaisePropertiesChanged(nameof(Y));
                }
            }

            public double Radius
            {
                get =>
                    _radius;

                set
                {
                    _radius = value;
                    RaisePropertiesChanged(nameof(Radius));
                }
            }

            public Vector Speed
            {
                get =>
                    _speed;

                set
                {
                    _speed = value;
                    RaisePropertiesChanged(nameof(Speed));
                }
            }
        }

        #endregion
    }
}
