using System.Windows.Input;

namespace Ex04_RoutedCommands;

/// <summary>
/// Custom routed commands, defined the same way WPF defines ApplicationCommands:
/// static read-only instances in a static class.
///
///   ICommand  &lt;-  RoutedCommand  &lt;-  RoutedUICommand
///
/// RoutedCommand  = routes through the element tree to find a CommandBinding.
/// RoutedUICommand = the same, plus a display Text that menus can show.
/// </summary>
public static class AppCommands
{
    // RoutedUICommand(text, name, ownerType, inputGestures)
    public static readonly RoutedUICommand Login = new(
        "Log _in", nameof(Login), typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.L, ModifierKeys.Control | ModifierKeys.Shift) });

    public static readonly RoutedUICommand Logout = new(
        "Log _out", nameof(Logout), typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.Q, ModifierKeys.Control | ModifierKeys.Shift) });

    // A plain RoutedCommand has no Text, so a MenuItem using it needs its own Header.
    public static readonly RoutedCommand Highlight = new(
        nameof(Highlight), typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.H, ModifierKeys.Control) });
}
