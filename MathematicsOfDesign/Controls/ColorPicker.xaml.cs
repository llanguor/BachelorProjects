using DistributedSystems.LaboratoryWork.Nuget.Command;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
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
    /// <summary>
    /// Interaction logic for ColorPicker.xaml
    /// </summary>
    public partial class ColorPicker : UserControl
    {
        public ColorPicker()
        {
            InitializeComponent();
        }

        #region Properties

       
        public ObservableCollection<Brush> AvailableColors { get; } = new()
        {
            new SolidColorBrush(Color.FromRgb(255, 179, 186)),
            new SolidColorBrush(Color.FromRgb(255, 99, 132)),
            new SolidColorBrush(Color.FromRgb(204, 0, 0)),

            new SolidColorBrush(Color.FromRgb(255, 204, 153)),
            new SolidColorBrush(Color.FromRgb(255, 159, 64)),
            new SolidColorBrush(Color.FromRgb(204, 102, 0)),

            new SolidColorBrush(Color.FromRgb(255, 255, 179)),
            new SolidColorBrush(Color.FromRgb(255, 221, 51)),
            new SolidColorBrush(Color.FromRgb(204, 153, 0)),

            new SolidColorBrush(Color.FromRgb(179, 255, 179)),
            new SolidColorBrush(Color.FromRgb(102, 204, 102)),
            new SolidColorBrush(Color.FromRgb(0, 153, 0)),

            new SolidColorBrush(Color.FromRgb(179, 217, 255)),
            new SolidColorBrush(Color.FromRgb(102, 178, 255)),
            new SolidColorBrush(Color.FromRgb(0, 102, 204)),

            new SolidColorBrush(Color.FromRgb(217, 179, 255)),
            new SolidColorBrush(Color.FromRgb(178, 102, 255)),
            new SolidColorBrush(Color.FromRgb(102, 0, 204)),

            new SolidColorBrush(Color.FromRgb(240, 240, 240)),
            new SolidColorBrush(Color.FromRgb(153, 153, 153)),
            new SolidColorBrush(Color.FromRgb(51, 51, 51)),
        };

        #endregion

        #region DependencyProperties

        public Brush Fill
        {
            get => (Brush)GetValue(FillProperty);
            set => SetValue(FillProperty, value);
        }

        public static readonly DependencyProperty FillProperty =
            DependencyProperty.Register(
                nameof(Fill),
                typeof(Brush),
                typeof(ColorPicker),
                new FrameworkPropertyMetadata(Brushes.Black));

        public bool IsColorPickerOpen
        {
            get => (bool)GetValue(IsColorPickerOpenProperty);
            set => SetValue(IsColorPickerOpenProperty, value);
        }

        public static readonly DependencyProperty IsColorPickerOpenProperty =
            DependencyProperty.Register(
                nameof(IsColorPickerOpen),
                typeof(bool),
                typeof(ColorPicker),
                new FrameworkPropertyMetadata(false));

        #endregion


        #region Commands

        public ICommand ToggleColorPickerCommand => new RelayCommand(_ =>
        {
            IsColorPickerOpen = !IsColorPickerOpen;
        });

        public ICommand SelectColorCommand => new RelayCommand(color =>
        {
            if (color is Brush brush)
            {
                Fill = brush;
                IsColorPickerOpen = false;
            }
        });

        #endregion
    }
}
