using System.Windows;
using CommunityToolkit.Mvvm.DependencyInjection;
using CommunityToolkit.Mvvm.Messaging;
using Ex14_CommunityToolkit.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Ex14_CommunityToolkit;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Ioc.Default is the toolkit's thin wrapper around any IServiceProvider
        // (here: Microsoft.Extensions.DependencyInjection, as in Ex10).
        Ioc.Default.ConfigureServices(new ServiceCollection()
            // WeakReferenceMessenger holds recipients weakly: no memory leak if one forgets to unregister.
            .AddSingleton<IMessenger>(WeakReferenceMessenger.Default)
            .AddTransient<NewTodoViewModel>()
            .AddTransient<TodoListViewModel>()
            .AddTransient<MainViewModel>()
            .BuildServiceProvider());

        new MainWindow { DataContext = Ioc.Default.GetRequiredService<MainViewModel>() }.Show();
    }
}
