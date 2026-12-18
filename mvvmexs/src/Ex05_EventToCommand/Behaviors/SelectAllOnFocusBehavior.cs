using System.Windows;
using System.Windows.Controls;
using Microsoft.Xaml.Behaviors;

namespace Ex05_EventToCommand.Behaviors;

/// <summary>
/// A tiny custom Behavior: select all text when a TextBox gets keyboard focus.
/// Pure view logic, so it belongs neither in the ViewModel nor in every window's code-behind.
/// </summary>
public class SelectAllOnFocusBehavior : Behavior<TextBox>
{
    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.GotKeyboardFocus += OnGotFocus;
    }

    protected override void OnDetaching()
    {
        AssociatedObject.GotKeyboardFocus -= OnGotFocus;
        base.OnDetaching();
    }

    private void OnGotFocus(object sender, RoutedEventArgs e) => AssociatedObject.SelectAll();
}
