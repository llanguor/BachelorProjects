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

            bool cellValue = (bool)values[0];
            int playerX = (int)values[1];
            int playerY = (int)values[2];
            bool isPlayerVisible = (bool)values[3];
            int currentX = (int)values[4];
            int currentY = (int)values[5];

            if (isPlayerVisible && currentX == playerX && currentY == playerY)
                return Brushes.Red;

            return cellValue ? Brushes.Black : Brushes.Transparent;
        }

        public object[] ConvertBack(
            object value, 
            Type[] targetTypes, 
            object parameter, 
            CultureInfo culture) 
            => throw new NotImplementedException();
    }
}
