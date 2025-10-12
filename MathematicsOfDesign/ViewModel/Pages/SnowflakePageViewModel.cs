using DistributedSystems.LaboratoryWork.Nuget.Dialog;
using DistributedSystems.LaboratoryWork.Nuget.Navigation;
using DistributedSystems.LaboratoryWork.Nuget.ViewModel;

namespace MathematicsOfDesign.ViewModel.Pages;

public class SnowflakePageViewModel : PageViewModelBase
{
    #region Fields
    
    private int _linesCount = 10;
    private int _axisCount = 6;
    
    #endregion
    

    #region Constructors

    public SnowflakePageViewModel(NavigationManager navigationManager, IDialogAware dialogAware) :
        base(navigationManager)
    {
        
    }
    
    #endregion
    

    #region Properties
    
    public int LinesCount
    {
        get => _linesCount;
        set
        {
            if (value > 50)
                _linesCount = 50;
            else if (value <= 0)
                _linesCount = 1;
            else
                _linesCount = value;
           
            RaisePropertiesChanged(nameof(LinesCount));
        }
    }
    
    public int AxisCount
    {
        get => _axisCount;
        set
        {
            if (value > 50)
                _axisCount = 50;
            else if (value <= 0)
                _axisCount = 1;
            else
                _axisCount = value;
            
            RaisePropertiesChanged(nameof(AxisCount));
        }
    }
    
    #endregion
}