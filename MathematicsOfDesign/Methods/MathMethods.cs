namespace MathematicsOfDesign.Methods;

public static class MathMethods
{
    public static double DegToRad(double degrees) => degrees * Math.PI / 180.0;
    
    public static double RadToDeg(double radians) => radians * 180.0 / Math.PI;


    public static System.Windows.Point PolarToCartesianPoint(double r, double phi)
    {
        
        var result = PolarToCartesian(r, phi);
        return 
            new System.Windows.Point(result.Item1, result.Item2);
                
    }
    
    public static (int,int) PolarToCartesian(double r, double phi)
    {
        phi = DegToRad(phi);
        return (
            Convert.ToInt32(r * Math.Cos(phi)), 
            Convert.ToInt32(r * Math.Sin(phi))
        );
    }
    
    public static (double r, double phiDegrees) CartesianToPolar(double x, double y)
    {
        double r = Math.Sqrt(x * x + y * y);
        double phi = Math.Atan2(y, x);
        return (r, RadToDeg(phi));
    }
}