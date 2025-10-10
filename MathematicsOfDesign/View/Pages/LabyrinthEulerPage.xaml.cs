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

    public partial class LabyrinthEulerPage : Page
    {
        public LabyrinthEulerPage()
        {
            InitializeComponent();
            DataContext = App.Container.Resolve<LabyrinthEulerPageViewModel>();

            this.PreviewKeyDown += LabyrinthEulerPage_PreviewKeyDown;
            this.Loaded += (s, e) => labyrinth.Focus();

        }

        private void LabyrinthEulerPage_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Up:
                    labyrinth.Move(0, -1); 
                    e.Handled = true; 
                    break;

                case Key.Down:
                    labyrinth.Move(0, 1); 
                    e.Handled = true;
                    break;

                case Key.Left:
                    labyrinth.Move(-1, 0); 
                    e.Handled = true; 
                    break;

                case Key.Right:
                    labyrinth.Move(1, 0); 
                    e.Handled = true;
                    break;
            }
        }


    }
}
