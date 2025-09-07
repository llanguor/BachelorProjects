using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DryIoc;
using MathematicsOfDesign.Elements;
using MathematicsOfDesign.View.Pages;
using MathematicsOfDesign.ViewModel.Pages;
using MathematicsOfDesign.ViewModel.Windows;

namespace MathematicsOfDesign.View.Windows;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = App.Container.Resolve<MainWindowViewModel>();
    }

    private void MainWindow_OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        SnowflakeFrame.Navigate(App.Container.Resolve<SnowflakePage>());
        SpiralFrame.Navigate(App.Container.Resolve<SpiralPage>());
    }
}