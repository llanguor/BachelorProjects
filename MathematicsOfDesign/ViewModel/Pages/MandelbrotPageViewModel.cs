using DistributedSystems.LaboratoryWork.Nuget.Dialog;
using DistributedSystems.LaboratoryWork.Nuget.Navigation;
using DistributedSystems.LaboratoryWork.Nuget.ViewModel;
using System.Windows.Media;

namespace MathematicsOfDesign.ViewModel.Pages;

public class MandelbrotPageViewModel : PageViewModelBase
{
    #region Fields

    private Brush _fill = new SolidColorBrush(Color.FromRgb(40, 10, 42));
    private bool _isColorPickerOpen;

    #endregion


    #region Constructor

    public MandelbrotPageViewModel(NavigationManager navigationManager, IDialogAware dialogAware) :
        base(navigationManager)
    {

    }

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

    #endregion
}