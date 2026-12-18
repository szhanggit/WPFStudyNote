using System.Windows.Input;

namespace Ex03_Commands;

/// <summary>
/// Custom routed commands. RoutedUICommand (which derives from RoutedCommand, which implements
/// ICommand) does no work itself: when it is invoked, WPF routes it up the element tree looking for
/// a CommandBinding that handles it. It also carries UI text and keyboard shortcuts.
/// </summary>
public static class AppCommands
{
    public static readonly RoutedUICommand Login = new(
        "Log in",            // text (shown e.g. by a MenuItem automatically)
        nameof(Login),       // name
        typeof(AppCommands), // owner type
        new InputGestureCollection { new KeyGesture(Key.L, ModifierKeys.Control) });
}
