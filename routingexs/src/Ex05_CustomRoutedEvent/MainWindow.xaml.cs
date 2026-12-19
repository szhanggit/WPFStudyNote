using System.Windows;
using Ex05_CustomRoutedEvent.UControls;

namespace Ex05_CustomRoutedEvent;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ReportButton.ClassHandlerCalled += msg => Write("  Report  (bubble) " + msg);
    }

    // ---- Part 1 ----------------------------------------------------------------------

    private void NewBtn_NewClick(object sender, RoutedEventArgs e)
    {
        var obj = (FrameworkElement)sender;
        if (obj == newBtn01) Write("--------------------------------------------");
        Write($"NewClick at {obj.Name} (source: {((FrameworkElement)e.Source).Name})");

        if (obj == grid02 && chkStopAtGrid02.IsChecked == true)
        {
            e.Handled = true;
            Write("  grid02 handled it; grid01 and windowMain are skipped");
        }
    }

    // ---- Part 2 ----------------------------------------------------------------------

    private void Any_PreviewReport(object sender, ReportEventArgs e)
    {
        var name = ((FrameworkElement)sender).Name;
        if (sender == this) Write("--------------------------------------------");
        Write($"  PreviewReport (tunnel) at {name}: \"{e.Message}\"");

        if (sender == reportPanel && chkCancelPreview.IsChecked == true)
        {
            e.Handled = true;
            Write("  reportPanel cancelled the report");
        }
    }

    private void Any_Report(object sender, ReportEventArgs e)
    {
        Write($"  Report  (bubble) at {((FrameworkElement)sender).Name}: \"{e.Message}\" at {e.Time:HH:mm:ss}");
    }

    private void ClearLog_Click(object sender, RoutedEventArgs e) => lstLog.Items.Clear();

    private void Write(string message)
    {
        lstLog.Items.Add(message);
        lstLog.ScrollIntoView(message);
    }
}
