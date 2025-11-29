using DistributedSystems.LaboratoryWork.Nuget.Dialog;
using DistributedSystems.LaboratoryWork.Nuget.Navigation;
using DistributedSystems.LaboratoryWork.Nuget.ViewModel;
using System.Windows.Media;

namespace MathematicsOfDesign.ViewModel.Pages;

public class JuliaPageViewModel : PageViewModelBase
{
    #region Fields

    private string _realPartText;
    private string _imaginePartText;
    private double _realPart = -0.74543;
    private double _imaginePart = 0.11301;

    private Brush _fill = new SolidColorBrush(Color.FromRgb(40, 10, 42));
    private bool _isColorPickerOpen;


    #endregion

    #region Constructor

    public JuliaPageViewModel(NavigationManager navigationManager, IDialogAware dialogAware) :
        base(navigationManager)
    {
        _realPartText = _realPart.ToString();
        _imaginePartText = _imaginePart.ToString();
    }

    #endregion

    #region Properties

    public string RealPartText
    {
        get => _realPartText;
        set
        {
            _realPartText = value;
            RaisePropertiesChanged(nameof(RealPartText));

            if (double.TryParse(value, out double parsed))
            {
                _realPart = parsed;
                RaisePropertiesChanged(nameof(RealPart)); // уведомляем элемент
            }
        }
    }

    public double RealPart => _realPart;


    public string ImaginePartText
    {
        get => _imaginePartText;
        set
        {
            _imaginePartText = value;
            RaisePropertiesChanged(nameof(ImaginePartText));

            if (double.TryParse(value, out double parsed))
            {
                _imaginePart = parsed;
                RaisePropertiesChanged(nameof(ImaginePart));
            }
        }
    }

    public double ImaginePart => _imaginePart;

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