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
        public LabyrinthEulerPage()
        {
            InitializeComponent();
            DataContext = App.Container.Resolve<LabyrinthEulerViewModel>();

            this.PreviewKeyDown += LabyrinthEulerPage_PreviewKeyDown;
            this.Loaded += (s, e) => Labyrinth.Focus();
            Labyrinth.SizeChanged += (s, e) =>
            {
                LabyrinthScrollViewer?.ScrollToVerticalOffset(LabyrinthScrollViewer.ScrollableHeight);
            };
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
