using System.Windows;

namespace Ex13.App.Infrastructure;

/// <summary>The window manager from Ex07 (see that example for the full explanation).</summary>
public static class WindowManager
{
    private static readonly Dictionary<string, Type> RegisteredWindows = new();

    public static void Register<T>(string key) where T : Window => RegisteredWindows.TryAdd(key, typeof(T));

    public static Window ShowWindow(string key, object? dataContext, bool isDialog = false)
    {
        if (!RegisteredWindows.TryGetValue(key, out var type))
        {
            throw new InvalidOperationException($"No window registered with key '{key}'.");
        }

        var window = (Window)Activator.CreateInstance(type)!;
        if (dataContext != null) window.DataContext = dataContext;

        var owner = Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
        if (isDialog && owner != null)
        {
            window.Owner = owner;
            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }
        else
        {
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        if (isDialog) window.ShowDialog();
        else window.Show();
        return window;
    }

    public static void CloseWindow(object? window)
    {
        if (window is Window w) w.Close();
    }
}
