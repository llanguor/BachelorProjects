using DistributedSystems.LaboratoryWork.Nuget.Command;
using DistributedSystems.LaboratoryWork.Nuget.Dialog;
using DistributedSystems.LaboratoryWork.Nuget.Navigation;
using DistributedSystems.LaboratoryWork.Nuget.ViewModel;
using MathematicsOfDesign.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MathematicsOfDesign.ViewModel.Pages
{
    internal class LabyrinthEulerPageViewModel : PageViewModelBase
    {
        #region Fields

        private int _horizontalSize = 33;
        private int _verticalSize = 33;
        private int _points = 0;

        #endregion

        #region Constructor

        public LabyrinthEulerPageViewModel(NavigationManager navigationManager, IDialogAware dialogAware) :
            base(navigationManager)
        {
             _endGameCommand = new Lazy<ICommand>(
                 () => new RelayCommand((a) => EndGameCommandExecute(a)));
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

        public int Points
        {
            get => _points;
            set
            {
                _points = value;
                RaisePropertiesChanged(nameof(Points));
            }
        }

        #endregion


        #region Commands

        private readonly Lazy<ICommand> _endGameCommand;

        public ICommand EndGameCommand =>
            _endGameCommand.Value;

        private void EndGameCommandExecute(object? obj)
        {
            if (obj is not LabyrinthEuler labyrinth)
            {
                throw new ArgumentException($"Parameter {nameof(obj)} can only be Labyrinth Euler type");
            }
            
            MessageBox.Show("Вы проиграли!", "Game Over", MessageBoxButton.OK);
            labyrinth.StartNewGame();
        }

        #endregion
    }
}
