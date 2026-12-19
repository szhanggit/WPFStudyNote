using System.Windows;
using System.Windows.Controls;

namespace Ex05_CustomRoutedEvent.UControls;

/// <summary>Custom event data: derive from RoutedEventArgs and add your own properties.</summary>
public class ReportEventArgs : RoutedEventArgs
{
    public ReportEventArgs(RoutedEvent routedEvent, object source, string message)
        : base(routedEvent, source)
    {
        Message = message;
    }

    public string Message { get; }
    public DateTime Time { get; } = DateTime.Now;
}

/// <summary>A delegate that matches the custom event data.</summary>
public delegate void ReportEventHandler(object sender, ReportEventArgs e);

/// <summary>
/// A tunnel + bubble pair, just like WPF's own PreviewMouseDown / MouseDown:
/// PreviewReport tunnels down from the Window, then Report bubbles back up.
/// Both share ONE ReportEventArgs, so handling the preview cancels the bubble.
/// </summary>
public class ReportButton : Button
{
    public static readonly RoutedEvent PreviewReportEvent = EventManager.RegisterRoutedEvent(
        "PreviewReport", RoutingStrategy.Tunnel, typeof(ReportEventHandler), typeof(ReportButton));

    public static readonly RoutedEvent ReportEvent = EventManager.RegisterRoutedEvent(
        "Report", RoutingStrategy.Bubble, typeof(ReportEventHandler), typeof(ReportButton));

    public event ReportEventHandler PreviewReport
    {
        add => AddHandler(PreviewReportEvent, value);
        remove => RemoveHandler(PreviewReportEvent, value);
    }

    public event ReportEventHandler Report
    {
        add => AddHandler(ReportEvent, value);
        remove => RemoveHandler(ReportEvent, value);
    }

    public string ReportText { get; set; } = "Status OK";

    static ReportButton()
    {
        // Extra: a CLASS handler runs for every ReportButton, before any instance handler.
        EventManager.RegisterClassHandler(typeof(ReportButton), ReportEvent,
            new ReportEventHandler((s, e) => ClassHandlerCalled?.Invoke($"class handler (ReportButton) saw \"{e.Message}\"")));
    }

    /// <summary>Lets the window show when the class handler runs.</summary>
    public static event Action<string>? ClassHandlerCalled;

    protected override void OnClick()
    {
        base.OnClick();

        var args = new ReportEventArgs(PreviewReportEvent, this, ReportText);
        RaiseEvent(args);                       // tunnel first
        if (args.Handled) return;               // someone cancelled it on the way down

        args.RoutedEvent = ReportEvent;         // reuse the same data for the bubble
        RaiseEvent(args);
    }
}
