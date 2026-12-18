using System.Windows;
using Ex11_Navigation.Navigation;
using Ex11_Navigation.Services;
using Ex11_Navigation.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Ex11_Navigation;

public partial class App : Application
{
    private ServiceProvider? _services;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        services.AddSingleton<IProductRepository, InMemoryProductRepository>();

        // The navigation service creates page ViewModels through the container.
        services.AddSingleton<INavigationService>(sp =>
            new NavigationService(type => (ViewModelBase)sp.GetRequiredService(type)));

        // Page ViewModels. Transient pages start fresh on every visit;
        // the singleton Settings page keeps its state between visits.
        services.AddTransient<HomeViewModel>();
        services.AddTransient<ProductListViewModel>();
        services.AddTransient<ProductDetailViewModel>();
        services.AddSingleton<SettingsViewModel>();

        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();

        _services = services.BuildServiceProvider();

        var window = _services.GetRequiredService<MainWindow>();
        window.Show();

        _services.GetRequiredService<INavigationService>().NavigateTo<HomeViewModel>();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _services?.Dispose();
        base.OnExit(e);
    }
}
