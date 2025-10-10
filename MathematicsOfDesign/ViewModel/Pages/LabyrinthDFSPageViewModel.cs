using DistributedSystems.LaboratoryWork.Nuget.Dialog;
using DistributedSystems.LaboratoryWork.Nuget.Navigation;
using DistributedSystems.LaboratoryWork.Nuget.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathematicsOfDesign.ViewModel.Pages
{
    internal class LabyrinthDFSPageViewModel : PageViewModelBase
    {
        #region Fields

        private int _horizontalSize = 150;
        private int _verticalSize = 150;

        #endregion

        #region Constructor

        public LabyrinthDFSPageViewModel(NavigationManager navigationManager, IDialogAware dialogAware) :
            base(navigationManager)
        {

        }

        #endregion

        #region Properties

        public int HorizontalSize
        {
            get => _horizontalSize;
            set
            {
                _horizontalSize = value;
                RaisePropertiesChanged(nameof(HorizontalSize));
            }
        }

        public int VerticalSize
        {
            get => _verticalSize;
            set
            {
                _verticalSize = value;
                RaisePropertiesChanged(nameof(VerticalSize));
            }
        }

        #endregion
    }
}
