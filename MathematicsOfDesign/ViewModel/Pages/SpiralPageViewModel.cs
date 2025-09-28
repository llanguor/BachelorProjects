using DistributedSystems.LaboratoryWork.Nuget.Dialog;
using DistributedSystems.LaboratoryWork.Nuget.Navigation;
using DistributedSystems.LaboratoryWork.Nuget.ViewModel;

namespace MathematicsOfDesign.ViewModel.Pages;

public class SpiralPageViewModel : PageViewModelBase
{

    #region Constructor

    public SpiralPageViewModel(NavigationManager navigationManager, IDialogAware dialogAware) :
        base(navigationManager)
    {

    }

    #endregion
}