using System.Windows.Controls;

namespace Ex01_ClrVsRoutedEvents;

/// <summary>
/// A Button that also raises an ordinary .NET (CLR) event.
/// A CLR event has four parts: the owner (this button), the event (PlainClick),
/// the handler, and the subscription (+=). Only code that subscribed on THIS object hears it;
/// it never travels to parent elements.
/// </summary>
public class PlainEventButton : Button
{
    public event EventHandler? PlainClick;

    protected override void OnClick()
    {
        base.OnClick();                            // raises the routed Click event
        PlainClick?.Invoke(this, EventArgs.Empty); // raises the CLR event
    }
}
