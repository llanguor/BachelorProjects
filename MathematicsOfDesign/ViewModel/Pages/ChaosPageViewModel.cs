using DistributedSystems.LaboratoryWork.Nuget.Command;
using DistributedSystems.LaboratoryWork.Nuget.Navigation;
using DistributedSystems.LaboratoryWork.Nuget.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Collections.ObjectModel;
using System.Threading;

namespace MathematicsOfDesign.ViewModel.Pages
{
    internal class ChaosPageViewModel(NavigationManager navigationManager) 
        : PageViewModelBase(navigationManager)
    {
        #region Fields

        public Brush _fill = Brushes.Orange;
        private bool _isColorPickerOpen;
        private bool _isCirclePickerOpen;
        private double _mouseX;
        private double _mouseY;

        #endregion


        #region Properties

        public Brush Fill
        {
            get => _fill;
            set
            {
                _fill = value;
                RaisePropertiesChanged(nameof(Fill));
            }
        }

        public bool IsColorPickerOpen
        {
            get => _isColorPickerOpen;
            set
            {
                _isColorPickerOpen = value;
                RaisePropertiesChanged(nameof(IsColorPickerOpen));
            }
        }

        public bool IsCirclePickerOpen
        {
            get => _isCirclePickerOpen;
            set
            {
                _isCirclePickerOpen = value;
                RaisePropertiesChanged(nameof(IsCirclePickerOpen));
            }
        }

        public double MouseX
        {
            get => _mouseX;
            set
            {
                _mouseX = value;
                RaisePropertiesChanged(nameof(MouseX));
            }
        }

        public double MouseY
        {
            get => _mouseY;
            set
            {
                _mouseY = value;
                RaisePropertiesChanged(nameof(MouseY));
            }
        }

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


        #region Commands

        public ICommand ToggleCirclePickerCommand => new RelayCommand(_ =>
        {
            IsCirclePickerOpen = !IsCirclePickerOpen;
        });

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

        public ICommand MouseMoveCommand => new RelayCommand(param =>
        {
            if (param is Point pt)
            {
                MouseX = pt.X;
                MouseY = pt.Y;
            }
        });

        #endregion
    }
}
