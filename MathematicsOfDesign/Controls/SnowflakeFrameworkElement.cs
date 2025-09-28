using System.Windows;
using System.Windows.Media;
using MathematicsOfDesign.Elements.Base;
using MathematicsOfDesign.Methods;

namespace MathematicsOfDesign.Elements;

public class SnowflakeFrameworkElement : CustomFrameworkElementBase
{
    public SnowflakeFrameworkElement()
    {
        AnimateStart(new TimeSpan(0, 0, 0, 2, 0));
    }
    
    #region Methods
    protected override void Draw( 
        DrawingContext dc)
    {
        Pen pen = new Pen(Brushes.Blue, 1);
        var angle = Convert.ToInt32(360/(AxisCount*2));
       
        for(int i = 0; i < LinesCount; ++i)
        {
            DrawStar(dc, angle, ref pen);
        }
    }

    void DrawStar(
        DrawingContext dc,
        int angle,
        ref Pen pen
       )
    {
        var radiusMax = (int)MaxSquareSize / 2;
        int[] radiuses = 
        {
            _random.Next(0, radiusMax),
            _random.Next(0, radiusMax)
        };

        var phi = 0;
        var i = 1;
        var startCoords = MathMethods.PolarToCartesian(radiuses[i], phi);
        var startPoint = new Point(startCoords.Item1+CenterX, startCoords.Item2+CenterY);
        
        while (phi < 360)
        {
            i = ++i%2;
            phi+= angle;
            var endCoords = MathMethods.PolarToCartesian(radiuses[i], phi);
            var endPoint = new Point(endCoords.Item1+CenterX, endCoords.Item2+CenterY);
            
            dc.DrawLine(pen, startPoint, endPoint);
            startPoint = endPoint;
        }
        // 
    }

    #endregion
    
    
    #region DependencyProperty
    
    public int LinesCount
    {
        get =>
            (int)GetValue(LinesCountProperty);

        set =>
            SetValue(LinesCountProperty, value);
    }

    public static readonly DependencyProperty LinesCountProperty
        = DependencyProperty.Register(
            nameof(LinesCount),
            typeof(int),
            typeof(SnowflakeFrameworkElement),
            new PropertyMetadata(10, PropertyChangedCallback));

    public int AxisCount
    {
        get =>
            (int)GetValue(AxisCountProperty);

        set =>
            SetValue(AxisCountProperty, value);
    }

    public static readonly DependencyProperty AxisCountProperty
        = DependencyProperty.Register(
            nameof(AxisCount),
            typeof(int),
            typeof(SnowflakeFrameworkElement),
            new PropertyMetadata(10, PropertyChangedCallback));

    
    private static void PropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs eventArgs)
    {
        if (dependencyObject is not SnowflakeFrameworkElement element)
        {
            throw new ArgumentException(nameof(dependencyObject));
        }

        element.DrawWithAxis();
    }
    
    #endregion
}
