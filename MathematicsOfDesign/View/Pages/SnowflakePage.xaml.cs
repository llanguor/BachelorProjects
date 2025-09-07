using System.Windows.Controls;
using MathematicsOfDesign.ViewModel.Pages;
using DryIoc;
using MathematicsOfDesign.Elements;

namespace MathematicsOfDesign.View.Pages;

public partial class SnowflakePage : Page
{
    public SnowflakePage()
    {
        InitializeComponent();
        DataContext = App.Container.Resolve<SnowflakePageViewModel>();
    }
}