using System.Windows;

namespace Ex07_WindowManager.Services;

/// <summary>
/// The "unified window manager" from the tutorial.
///
/// Problem: a ViewModel must not write `new DetailWindow().Show()`, because then the ViewModel
/// depends on the View. Solution: the View registers its windows under string keys, and the
/// ViewModel opens them by key. The ViewModel only knows the key and the DataContext it passes.
///
/// Small changes from the tutorial version:
///  - Dictionary&lt;string, Type&gt; instead of Hashtable (type-safe)
///  - CloseWindow uses "is Window" (the tutorial's BaseType == typeof(Window) check fails for a
///    window that derives from another custom window class)
///  - ShowWindow returns the window, which is handy for tests and for setting an Owner
///
/// Limitation: it is static, so a ViewModel that uses it cannot be unit-tested without really
/// opening windows. Ex12 replaces it with an injectable IDialogService.
/// </summary>
public static class WindowManager
{
    private static readonly Dictionary<string, Type> RegisteredWindows = new();

    /// <summary>Registers a window type under a key (generic version).</summary>
    public static void Register<T>(string key) where T : Window
        => Register(key, typeof(T));

    /// <summary>Registers a window type under a key (non-generic version).</summary>
    public static void Register(string key, Type type)
    {
        if (!typeof(Window).IsAssignableFrom(type))
        {
            throw new ArgumentException($"{type.Name} is not a Window.", nameof(type));
        }
        RegisteredWindows.TryAdd(key, type);
    }

    public static bool IsRegistered(string key) => RegisteredWindows.ContainsKey(key);

    /// <summary>
    /// Creates the window registered under <paramref name="key"/> via reflection and shows it.
    /// </summary>
    /// <param name="key">The key used when registering.</param>
    /// <param name="dataContext">The ViewModel for the new window (may be null).</param>
    /// <param name="isDialog">true: modal (ShowDialog, blocks until closed); false: modeless (Show).</param>
    public static Window ShowWindow(string key, object? dataContext, bool isDialog = false)
    {
        if (!RegisteredWindows.TryGetValue(key, out var type))
        {
            throw new InvalidOperationException($"No window registered with key '{key}'.");
        }

        var window = (Window)Activator.CreateInstance(type)!;
        if (dataContext != null)
        {
            window.DataContext = dataContext;
        }

        // Owner keeps the new window in front of the main window and centers it on it.
        var owner = Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
        if (owner != null && owner != window)
        {
            window.Owner = owner;
            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }
        else
        {
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        if (isDialog)
            window.ShowDialog();
        else
            window.Show();

        return window;
    }

    /// <summary>Closes a window passed in (typically as a CommandParameter) from the View.</summary>
    public static void CloseWindow(object? window)
    {
        if (window is Window w)
        {
            w.Close();
        }
    }
}
