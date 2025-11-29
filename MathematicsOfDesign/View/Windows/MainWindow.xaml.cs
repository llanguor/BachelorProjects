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
        Tabs.SelectionChanged += Tabs_SelectionChanged;
    }

    private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Tabs.SelectedItem is TabItem selectedTab)
        {
            if (selectedTab.Content == LabyrinthDFSFrame && LabyrinthDFSFrame.Content == null)
                LabyrinthDFSFrame.Navigate(App.Container.Resolve<LabyrinthDFSPage>());

            if (selectedTab.Content == LabyrinthEulerFrame && LabyrinthEulerFrame.Content == null)
                LabyrinthEulerFrame.Navigate(App.Container.Resolve<LabyrinthEulerPage>());

            if (selectedTab.Content == SpiralFrame && SpiralFrame.Content == null)
                SpiralFrame.Navigate(App.Container.Resolve<SpiralPage>());

            if (selectedTab.Content == SnowflakeFrame && SnowflakeFrame.Content == null)
                SnowflakeFrame.Navigate(App.Container.Resolve<SnowflakePage>());

            if (selectedTab.Content == ChaosFrame && ChaosFrame.Content == null)
                ChaosFrame.Navigate(App.Container.Resolve<ChaosPage>());

            if (selectedTab.Content == VoronoiFrame && VoronoiFrame.Content == null)
                VoronoiFrame.Navigate(App.Container.Resolve<VoronoiPage>());

            if (selectedTab.Content == SierpinskiFrame && SierpinskiFrame.Content == null)
                SierpinskiFrame.Navigate(App.Container.Resolve<SierpinskiPage>());

            if (selectedTab.Content == MandelbrotFrame && MandelbrotFrame.Content == null)
                MandelbrotFrame.Navigate(App.Container.Resolve<MandelbrotPage>());

            if (selectedTab.Content == DeloneFrame && DeloneFrame.Content == null)
                DeloneFrame.Navigate(App.Container.Resolve<DelonePage>());

            if (selectedTab.Content == JuliaFrame && JuliaFrame.Content == null)
                JuliaFrame.Navigate(App.Container.Resolve<JuliaPage>());
        }
    }
}