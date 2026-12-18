using System.Windows;
using Ex15.Core;
using Ex15.Modules.Products;
using Ex15.PrismApp.ViewModels;
using Ex15.PrismApp.Views;
using Prism.DryIoc;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Regions;

namespace Ex15.PrismApp;

/// <summary>
/// PrismApplication runs the start-up sequence for us:
///   RegisterTypes → ConfigureModuleCatalog → CreateShell → (modules initialized) → OnInitialized
/// </summary>
public partial class App : PrismApplication
{
    /// <summary>The main window, resolved from the container (so it can have dependencies).</summary>
    protected override Window CreateShell() => Container.Resolve<ShellWindow>();

    /// <summary>Like ConfigureServices in Ex10: register the shell's own services, views and dialogs.</summary>
    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterForNavigation<HomeView>();

        // A dialog = a UserControl + a ViewModel implementing IDialogAware, registered under a name.
        containerRegistry.RegisterDialog<ConfirmDialog, ConfirmDialogViewModel>(DialogNames.Confirm);
    }

    /// <summary>Modules to load. AddModule needs a project reference; Prism can also discover modules in a folder.</summary>
    protected override void ConfigureModuleCatalog(IModuleCatalog moduleCatalog)
    {
        moduleCatalog.AddModule<ProductsModule>();
    }

    /// <summary>Runs after the shell is shown and its regions exist.</summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        Container.Resolve<IRegionManager>().RequestNavigate(RegionNames.Content, nameof(HomeView));
    }
}
