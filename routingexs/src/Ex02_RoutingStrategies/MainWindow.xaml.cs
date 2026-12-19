using System.Windows;
using System.Windows.Input;

namespace Ex02_RoutingStrategies;

public partial class MainWindow : Window
{
    private readonly MouseButtonEventHandler _alwaysHandler;

    public MainWindow()
    {
        InitializeComponent();
        _alwaysHandler = Outer_MouseDownEvenIfHandled;
    }

    // Tunnel: arrives at Outer first, then Middle, then Inner.
    private void Any_PreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        var name = ((FrameworkElement)sender).Name;
        Write(name == "Outer" ? "---------------------------------------------" : null);
        Write($"{"PreviewMouseDown",-17} {e.RoutedEvent.RoutingStrategy,-7} at {name}");

        if (name == "Middle" && chkHandlePreviewAtMiddle.IsChecked == true)
        {
            e.Handled = true;
            Write("    Middle set e.Handled = true -> later handlers are skipped");
        }
    }

    // Bubble: arrives at Inner first, then Middle, then Outer.
    private void Any_MouseDown(object sender, MouseButtonEventArgs e)
    {
        var name = ((FrameworkElement)sender).Name;
        Write($"{"MouseDown",-17} {e.RoutedEvent.RoutingStrategy,-7} at {name}");

        if (name == "Middle" && chkHandleBubbleAtMiddle.IsChecked == true)
        {
            e.Handled = true;
            Write("    Middle set e.Handled = true -> Outer's normal handler is skipped");
        }
    }

    // Direct: each border gets its own MouseEnter; it never travels to the parents.
    private void Any_MouseEnter(object sender, MouseEventArgs e)
    {
        Write($"{"MouseEnter",-17} {e.RoutedEvent.RoutingStrategy,-7} at {((FrameworkElement)sender).Name}");
    }

    private void ChkHandledEventsToo_Changed(object sender, RoutedEventArgs e)
    {
        // Handlers added in XAML (or with +=) never see handled events.
        // AddHandler with handledEventsToo: true sees them anyway.
        if (chkHandledEventsToo.IsChecked == true)
            Outer.AddHandler(MouseDownEvent, _alwaysHandler, handledEventsToo: true);
        else
            Outer.RemoveHandler(MouseDownEvent, _alwaysHandler);
    }

    private void Outer_MouseDownEvenIfHandled(object sender, MouseButtonEventArgs e)
    {
        Write($"{"MouseDown",-17} {"(AddHandler, handledEventsToo)",-7} at Outer, e.Handled = {e.Handled}");
    }

    private void ClearLog_Click(object sender, RoutedEventArgs e) => lstLog.Items.Clear();

    private void Write(string? message)
    {
        if (message is null) return;
        lstLog.Items.Add(message);
        lstLog.ScrollIntoView(message);
    }
}
