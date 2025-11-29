using System.Configuration;
using System.Data;
using System.Windows;
using DryIoc;
using DistributedSystems.LaboratoryWork.Nuget.ViewModel;
using DistributedSystems.LaboratoryWork.Nuget.Navigation;
using DistributedSystems.LaboratoryWork.Nuget.Dialog;
using MathematicsOfDesign.Elements;
using MathematicsOfDesign.View.Pages;
using MathematicsOfDesign.View.Windows;
using MathematicsOfDesign.ViewModel.Pages;
using MathematicsOfDesign.ViewModel.Windows;

namespace MathematicsOfDesign;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
   #region Fields

   private static readonly Lazy<IContainer> _container;
   
   #endregion

   #region Constructors

   static App()
   {
       _container = new Lazy<IContainer>(() => new Container());
   }

   #endregion

   #region Properties
   public static IContainer Container =>
       _container.Value;

   #endregion

   #region System.Windows.Application overrides

   protected override void OnStartup(
       StartupEventArgs e)
   {
       this.RegisterLogging()
           .RegisterConfiguration()
           .RegisterViews()
           .RegisterViewModels()
           .RegisterNavigationDialogAware()
           .RegisterNavigation()
           .RegisterFrameworkElements();

       Container.Resolve<MainWindow>().Show();
   }

   #endregion

   #region Methods

   private App RegisterLogging()
   {
       // using ILoggerFactory factory = LoggerFactory.Create(builder => builder.AddConsole());
       // ILogger logger = factory.CreateLogger("Program");

       return this;
   }

   private App RegisterConfiguration()
   {
       return this;
   }

   #endregion



   #region Navigations Methods

   private App RegisterNavigation()
   {
       var navigationManager = new NavigationManager(Container);
       Container.RegisterInstance(navigationManager);
       
       return this;
   }

    private App RegisterNavigationDialogAware()
    {
        var navigationManager = new NavigationManagerDialogAware(Container);
        Container.RegisterInstance(navigationManager);
        Container.RegisterMapping<IDialogAware, NavigationManagerDialogAware>();

        return this;
    }

    #endregion
    
   #region Views Methods

    private App RegisterViews()
    {
        return RegisterWindowsViews()
            .RegisterPagesViews()
            .RegisterDialogsViews();
    }
    private App RegisterViewModels()
    {
        return RegisterWindowsViewModels()
            .RegisterPagesViewModels()
            .RegisterDialogsViewModels();
    }

    #endregion

   #region Pages Methods

    private App RegisterPagesViews()
    {
        Container.Register<SnowflakePage>(Reuse.Singleton);
        Container.Register<SpiralPage>(Reuse.Singleton);
        Container.Register<LabyrinthDFSPage>(Reuse.Singleton);
        Container.Register<LabyrinthEulerPage>(Reuse.Singleton);
        Container.Register<ChaosPage>(Reuse.Singleton);
        Container.Register<DelonePage>(Reuse.Singleton);
        Container.Register<JuliaPage>(Reuse.Singleton);
        Container.Register<MandelbrotPage>(Reuse.Singleton);
        Container.Register<SierpinskiPage>(Reuse.Singleton);
        Container.Register<VoronoiPage>(Reuse.Singleton);
        return this;
    }

    private App RegisterPagesViewModels()
    {
        Container.Register<SnowflakePageViewModel>(Reuse.Singleton);
        Container.Register<SpiralPageViewModel>(Reuse.Singleton);
        Container.Register<LabyrinthDFSPageViewModel>(Reuse.Singleton);
        Container.Register<LabyrinthEulerPageViewModel>(Reuse.Singleton);
        Container.Register<ChaosPageViewModel>(Reuse.Singleton);
        Container.Register<DelonePageViewModel>(Reuse.Singleton);
        Container.Register<JuliaPageViewModel>(Reuse.Singleton);
        Container.Register<MandelbrotPageViewModel>(Reuse.Singleton);
        Container.Register<SierpinskiPageViewModel>(Reuse.Singleton);
        Container.Register<VoronoiPageViewModel>(Reuse.Singleton);
        return this;
    }

    #endregion

   #region Dialogs Methods

    private App RegisterDialogsViews()
    {
        return this;
    }

    private App RegisterDialogsViewModels()
    {
        return this;
    }

    #endregion

   #region Windows Methods

    private App RegisterWindowsViews()
    {
        Container.Register<MainWindow>(Reuse.Singleton);

        return this;
    }

    private App RegisterWindowsViewModels()
    {
        Container.Register<MainWindowViewModel>(Reuse.Singleton);

        return this;
    }

    #endregion

   #region  Elements methods

    private App RegisterFrameworkElements()
    {
       
        return this;
    }
    

    #endregion
}