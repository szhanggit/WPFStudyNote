using System.Windows;
using System.Windows.Input;

namespace Ex01_ClrVsRoutedEvents;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// One handler shared by the button and all its ancestors.
    ///   sender          = the element whose handler is running now (changes as the event bubbles)
    ///   e.Source        = the element that raised the event, as seen from the logical tree
    ///   e.OriginalSource = the element really hit, before any adjustment
    /// </summary>
    private void AnyElement_Click(object sender, RoutedEventArgs e)
    {
        if (e.Source is FrameworkElement { Name: "" }) return; // ignore the log's own Clear button

        Write($"Click  ({e.RoutedEvent.RoutingStrategy})  at {Describe(sender),-14} | {Describe(e.Source),-12} | {Describe(e.OriginalSource)}");
    }

    private void BtnPlain_PlainClick(object? sender, EventArgs e)
    {
        // EventArgs, not RoutedEventArgs: there is no Source, no Handled, no route.
        Write($"PlainClick (CLR event) at {Describe(sender!)} - nobody else can hear it");
    }

    private void Button_PreviewMouseUp(object sender, MouseButtonEventArgs e)
    {
        Write("------------------------------------------------------------");
        Write($"PreviewMouseUp at {Describe(sender),-14} | {Describe(e.Source),-12} | {Describe(e.OriginalSource)}");
    }

    private void ClearLog_Click(object sender, RoutedEventArgs e) => lstLog.Items.Clear();

    private void Write(string message) => lstLog.Items.Add(message);

    private static string Describe(object o) =>
        o is FrameworkElement { Name.Length: > 0 } fe ? fe.Name : o.GetType().Name;
}
