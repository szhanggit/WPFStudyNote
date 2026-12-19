using System.Windows;

namespace Ex03_PropertyMetadata;

public partial class MainWindow : Window
{
    private readonly List<string> _early = new();

    public MainWindow()
    {
        // Subscribe before InitializeComponent so the initial values from XAML
        // (Minimum, Maximum, Value="30") are logged too. They are kept in _early until
        // the ListBox exists.
        LevelMeter.Trace += Write;
        InitializeComponent();
        foreach (var m in _early) lstLog.Items.Add(m);
        lstLog.Items.Add("---- window ready ----");
    }

    private void Set150_Click(object sender, RoutedEventArgs e) => meter.Value = 150;

    private void Max200_Click(object sender, RoutedEventArgs e) => meter.Maximum = 200;

    private void Max100_Click(object sender, RoutedEventArgs e) => meter.Maximum = 100;

    private void SetNaN_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            meter.Value = double.NaN;
        }
        catch (ArgumentException ex)
        {
            Write($"SetValue threw ArgumentException: {ex.Message}");
        }
    }

    private void SetPercent_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // There is no public setter, and SetValue with the public DependencyProperty
            // of a read-only property is refused.
            meter.SetValue(LevelMeter.PercentProperty, 50.0);
        }
        catch (InvalidOperationException ex)
        {
            Write($"SetValue threw InvalidOperationException: {ex.Message}");
        }
    }

    private void ClearLog_Click(object sender, RoutedEventArgs e) => lstLog?.Items.Clear();

    private void Write(string message)
    {
        if (lstLog is null) { _early.Add(message); return; } // still inside InitializeComponent
        lstLog.Items.Add(message);
        lstLog.ScrollIntoView(message);
    }
}
