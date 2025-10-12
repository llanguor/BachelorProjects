using DryIoc;
using MathematicsOfDesign.ViewModel.Pages;
using System.Windows.Controls;

namespace MathematicsOfDesign.View.Pages;

public partial class SpiralPage : Page
{
    public SpiralPage()
    {
        InitializeComponent();
        DataContext = App.Container.Resolve<SpiralPageViewModel>();
    }
}