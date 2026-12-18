using System.Windows;
using Ex10_DependencyInjection.Services;
using Ex10_DependencyInjection.ViewModels;
using Ex10_DependencyInjection.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Ex10_DependencyInjection;

/// <summary>
/// The "composition root": the single place where the object graph is configured.
/// Everything else just declares what it needs in its constructor.
/// </summary>
public partial class App : Application
{
    private ServiceProvider? _services;

    /// <summary>Exposed only for the ViewModelLocator. Prefer constructor injection everywhere else.</summary>
    public static IServiceProvider? Services { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        ConfigureServices(services);
        _services = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        Services = _services;

        // The container builds MainWindow, which needs MainViewModel, which needs services...
        var mainWindow = _services.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    public static void ConfigureServices(IServiceCollection services)
    {
        // ---- Services, with the three lifetimes ----
        // Singleton: one instance for the whole app
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<SingletonOperation>();
        // Scoped: one instance per scope (here: per child window, see ChildWindowFactory)
        services.AddScoped<ScopedOperation>();
        // Transient: a new instance every time it is requested
        services.AddTransient<TransientOperation>();
        services.AddTransient<IGreetingService, GreetingService>();
        services.AddSingleton<IChildWindowFactory, ChildWindowFactory>();

        // ---- ViewModels ----
        services.AddTransient<MainViewModel>();
        services.AddTransient<ClockViewModel>();
        services.AddTransient<ChildViewModel>();

        // ---- Views ----
        services.AddSingleton<MainWindow>();
        services.AddTransient<ChildWindow>();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _services?.Dispose(); // disposes IDisposable singletons
        base.OnExit(e);
    }
}
