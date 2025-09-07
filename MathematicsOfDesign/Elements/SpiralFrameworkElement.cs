using System.Windows;
using System.Windows.Automation;
using System.Windows.Media;
using MathematicsOfDesign.Elements.Base;
using MathematicsOfDesign.Methods;

namespace MathematicsOfDesign.Elements;

public class SpiralFrameworkElement: CustomFrameworkElementBase
{
    #region Fields

    private double _angleRotateStart = 0;
    private double _radiusRotateDelta = 0;
    private bool _isRadiusRotateDeltaReverce = false;
    
    #endregion
    
    #region Constructors

    public SpiralFrameworkElement()
    {
        AnimateStart(new TimeSpan(0, 0, 0, 0, 40));
    }

    #endregion
    
    
    #region Methods

    protected override void Draw(
        DrawingContext dc)
    {
        Pen pen = new Pen(Brushes.Green, 2);
        Brush brush = Brushes.Green;
        
        _angleRotateStart = (_angleRotateStart + 0.7) %360;

        double circleCount = 10;
        double angleRotateDelta = 360/(circleCount+1.0/2);
        double radiusRotate = _radiusRotateDelta;
        double angleRotate = _angleRotateStart;
        
        for (int i = 0; radiusRotate <= Width; ++i)
        {
            angleRotate+=angleRotateDelta;
            radiusRotate = Math.Pow(2, MathMethods.DegToRad(angleRotate) / (2 * Math.PI));
            var circleRadius = 0.3 * radiusRotate;
            
            var coord = MathMethods.PolarToCartesian(radiusRotate, angleRotate);
            var circleCenter = new Point(coord.Item1+CenterX, coord.Item2+CenterY);
            dc.DrawEllipse(brush, pen, circleCenter, circleRadius, circleRadius);
        }

    }
    
    static int CountCircles(double R, double r0, double k)
    {
        double angleSum = 0;
        int N = 0;
        double r = r0;

        while (true)
        {
            if (r > R) // маленький кружок не помещается на окружности
                break;

            double theta = 2 * Math.Asin(r / R);  // угол дуги, занимаемой кружком
            if (angleSum + theta > 2 * Math.PI)
                break;

            angleSum += theta;
            N++;
            r *= k;  // увеличиваем радиус следующего кружка
        }

        return N;
    }

    #endregion
}