using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace MathematicsOfDesign.Controls.Converters
{
    public class CellToBrushConverter : IMultiValueConverter
    {

        public object Convert(object[] values, 
            Type targetType, 
            object parameter, 
            CultureInfo culture)
        {
            if (values.Length < 3) 
                return Brushes.Transparent;

            var cellValue = (bool)values[0];
            var playerX = (int)values[1];
            var playerY = (int)values[2];
            var isPlayerVisible = (bool)values[3];
            var brush = (Brush)values[4];
            var height = (int)values[5];
            var currentX = (int)values[6];
            var currentY = (int)values[7];
            

            if (isPlayerVisible && currentX == playerX && currentY == playerY)
                return Brushes.Red;

            return cellValue ? GetNewColor(brush, height+currentY) : Brushes.Transparent;
        }

        public object[] ConvertBack(
            object value, 
            Type[] targetTypes, 
            object parameter, 
            CultureInfo culture) 
            => throw new NotImplementedException();

        private Brush GetNewColor(Brush br, int id)
        {
            var baseColor = ((SolidColorBrush)br).Color;
            const int max = 200;   
            const int step = 4;     

            int r = Reflect(baseColor.R + step * id, max);
            int g = Reflect(baseColor.G + step * id, max);
            int b = Reflect(baseColor.B + step * id, max);

            return new SolidColorBrush(Color.FromArgb(baseColor.A, (byte)r, (byte)g, (byte)b));
        }

        private int Reflect(int value, int max)
        {
            int period = max * 2;
            value %= period;
            if (value > max)
                value = period - value;
            return value;
        }
    }
}
