using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Ex05_CustomRoutedEvent.UControls;

/// <summary>
/// The tutorial's example: a Button with a custom bubbling routed event "NewClick".
/// Three steps:
///   1. declare and register the routed event
///   2. wrap it in a CLR event (add/remove call AddHandler/RemoveHandler)
///   3. raise it with RaiseEvent
/// </summary>
public class ButtonExt : Button
{
    // 1. Declare and register. Arguments: name, strategy, handler type, owner type.
    public static readonly RoutedEvent NewClickEvent = EventManager.RegisterRoutedEvent(
        "NewClick", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(ButtonExt));

    // 2. CLR wrapper, so XAML can write NewClick="..." and C# can use +=.
    public event RoutedEventHandler NewClick
    {
        add => AddHandler(NewClickEvent, value);
        remove => RemoveHandler(NewClickEvent, value);
    }

    // 3. Raise it. Here: whenever the left mouse button goes down on the button.
    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        // The new RoutedEventArgs knows its event; Source is set to this button by RaiseEvent.
        RaiseEvent(new RoutedEventArgs(NewClickEvent, this));
    }
}
