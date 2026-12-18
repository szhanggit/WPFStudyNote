using System.Windows;
using Ex12_DialogService.Services;
using Ex12_DialogService.ViewModels;

namespace Ex12_DialogService;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Manual composition (no container needed for one dependency):
        // the real DialogService goes in here; unit tests pass a fake one instead.
        var mainViewModel = new MainViewModel(new DialogService());
        new MainWindow { DataContext = mainViewModel }.Show();
    }
}
