using Ex10_DependencyInjection.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Ex10_DependencyInjection.Services;

/// <summary>
/// Opens a child window inside its own DI scope.
/// A factory interface keeps the ViewModel free of Window types (MainViewModel only sees IChildWindowFactory).
/// </summary>
public interface IChildWindowFactory
{
    void OpenChildWindow();
}

public class ChildWindowFactory : IChildWindowFactory
{
    private readonly IServiceScopeFactory _scopeFactory;

    public ChildWindowFactory(IServiceScopeFactory scopeFactory) => _scopeFactory = scopeFactory;

    public void OpenChildWindow()
    {
        // Every scoped service resolved through this scope is shared inside the window
        // and different from other windows.
        var scope = _scopeFactory.CreateScope();
        var window = scope.ServiceProvider.GetRequiredService<ChildWindow>();
        window.Closed += (_, _) => scope.Dispose(); // the scope lives as long as the window
        window.Show();
    }
}
