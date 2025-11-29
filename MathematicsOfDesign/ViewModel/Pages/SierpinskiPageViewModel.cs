using DistributedSystems.LaboratoryWork.Nuget.Command;
using DistributedSystems.LaboratoryWork.Nuget.Dialog;
using DistributedSystems.LaboratoryWork.Nuget.Navigation;
using DistributedSystems.LaboratoryWork.Nuget.ViewModel;
using MathematicsOfDesign.Controls.FrameworkElements;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Point = System.Windows.Point;

namespace MathematicsOfDesign.ViewModel.Pages;

public class SierpinskiPageViewModel : PageViewModelBase
{
    #region Fields

    private double _rCoeff = 1.0;

    private ObservableCollection<System.Windows.Point> _startPoints = new();

    private Brush _fill = new SolidColorBrush(
        System.Windows.Media.Color.FromRgb(40, 10, 42));

    private bool _isColorPickerOpen;

    #endregion


    #region Constructor

    public SierpinskiPageViewModel(
        NavigationManager navigationManager,
        IDialogAware dialogAware) :
        base(navigationManager)
    {
        _startPoints.Add(new Point(500, 10));
        _startPoints.Add(new Point(250, 475));
        _startPoints.Add(new Point(750, 475));
    }

    #endregion


    #region Properties

    public double RCoeff
    {
        get => _rCoeff;
        set
        {
            if (value > 2)
                _rCoeff = 2;
            else if (value <= 0)
                _rCoeff = 0.2;
            else
                _rCoeff = value;

            RaisePropertiesChanged(nameof(RCoeff));
        }
    }

    public ObservableCollection<System.Windows.Point> StartPoints
    {
        get => _startPoints;
        set
        {
            _startPoints = value;
            RaisePropertiesChanged(nameof(StartPoints));
        }
    }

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

    #endregion


    #region Commands

    public ICommand AddPointCommand => new RelayCommand(param =>
    {
        if (param is Point point)
        {
            if (StartPoints.Count == 3)
                StartPoints.Clear();

            StartPoints.Add(point);
        }
    });

    #endregion
}