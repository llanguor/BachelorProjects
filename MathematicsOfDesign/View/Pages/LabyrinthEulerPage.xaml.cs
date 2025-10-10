using DryIoc;
using MathematicsOfDesign.ViewModel.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MathematicsOfDesign.View.Pages
{
    /// <summary>
    /// Interaction logic for LabyrinthEulerPage.xaml
    /// </summary>
    public partial class LabyrinthEulerPage : Page
    {

        bool _isTimerTicked = false;

        double _offset = 0;

        System.Windows.Threading.DispatcherTimer _scrollViewTimer = new()
        {
            Interval = new TimeSpan(0, 0, 0, 0, 1)
        };

        System.Windows.Threading.DispatcherTimer _pauseBetweenStartTimer = new()
        {
            Interval = new TimeSpan(0, 0, 2),
            IsEnabled = true
        };

        public LabyrinthEulerPage()
        {
            InitializeComponent();
            DataContext = App.Container.Resolve<LabyrinthEulerViewModel>();

            this.PreviewKeyDown += LabyrinthEulerPage_PreviewKeyDown;
            this.Loaded += (s, e) => Labyrinth.Focus();

            _pauseBetweenStartTimer.Tick += _pauseBetweenStartTimer_Tick;
            _scrollViewTimer.Tick += _scrollViewTimer_Tick;

        }

 

        private void _scrollViewTimer_Tick(object? sender, EventArgs e)
        {
            LabyrinthScrollViewer?.ScrollToVerticalOffset(
                LabyrinthScrollViewer.ScrollableHeight);
        }

        private void _pauseBetweenStartTimer_Tick(object? sender, EventArgs e)
        {
            if (_isTimerTicked)
            {
                _offset = LabyrinthScrollViewer.ScrollableHeight / 50;
                _pauseBetweenStartTimer.Stop();
                _scrollViewTimer.Start();
                Labyrinth.StartGame();
            }
            else
            {
                _isTimerTicked = true;
            }
        }

        private void LabyrinthEulerPage_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Up:
                    Labyrinth.Move(0, -1); 
                    e.Handled = true; 
                    break;

                case Key.Down:
                    Labyrinth.Move(0, 1); 
                    e.Handled = true;
                    break;

                case Key.Left:
                    Labyrinth.Move(-1, 0); 
                    e.Handled = true; 
                    break;

                case Key.Right:
                    Labyrinth.Move(1, 0); 
                    e.Handled = true;
                    break;
            }
        }


    }
}
