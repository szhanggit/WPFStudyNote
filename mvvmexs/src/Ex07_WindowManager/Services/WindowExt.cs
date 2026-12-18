using System.Windows;
using System.Windows.Controls;

namespace Ex07_WindowManager.Services;

/// <summary>
/// Extension methods from the tutorial, so a Window, Page or UserControl can write
/// <c>this.Register&lt;DetailWindow&gt;("Detail");</c> in its code-behind.
/// </summary>
public static class WindowExt
{
    public static void Register<T>(this Window window, string key) where T : Window
        => WindowManager.Register<T>(key);

    public static void Register(this Window window, string key, Type type)
        => WindowManager.Register(key, type);

    public static void Register<T>(this Page page, string key) where T : Window
        => WindowManager.Register<T>(key);

    public static void Register(this Page page, string key, Type type)
        => WindowManager.Register(key, type);

    public static void Register<T>(this UserControl control, string key) where T : Window
        => WindowManager.Register<T>(key);

    public static void Register(this UserControl control, string key, Type type)
        => WindowManager.Register(key, type);
}
