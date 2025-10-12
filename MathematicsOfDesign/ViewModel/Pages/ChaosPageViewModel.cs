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

        private Brush _fill = Brushes.Orange;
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

        #endregion


        #region Commands

        public ICommand ToggleCirclePickerCommand => new RelayCommand(_ =>
        {
            IsCirclePickerOpen = !IsCirclePickerOpen;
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
