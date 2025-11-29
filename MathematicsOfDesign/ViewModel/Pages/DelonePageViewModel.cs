using DistributedSystems.LaboratoryWork.Nuget.Command;
using DistributedSystems.LaboratoryWork.Nuget.Dialog;
using DistributedSystems.LaboratoryWork.Nuget.Navigation;
using DistributedSystems.LaboratoryWork.Nuget.ViewModel;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Media;
using Point = System.Windows.Point;

namespace MathematicsOfDesign.ViewModel.Pages;

public class DelonePageViewModel : PageViewModelBase
{
    #region Fields

    private ObservableCollection<System.Windows.Point> _startPoints = new();

    private Brush _fill = new SolidColorBrush(
        System.Windows.Media.Color.FromRgb(40, 10, 42));

    private bool _isColorPickerOpen;

    #endregion


    #region Constructor

    public DelonePageViewModel(
        NavigationManager navigationManager, 
        IDialogAware dialogAware) :
        base(navigationManager)
    {
        _startPoints.Add(new Point(500, 50));
        _startPoints.Add(new Point(250, 475));
        _startPoints.Add(new Point(750, 455));
    }

    #endregion



    #region Properties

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
            if (StartPoints.Count > 40)
                StartPoints.Clear();

            StartPoints.Add(point);
        }
    });

    #endregion
}