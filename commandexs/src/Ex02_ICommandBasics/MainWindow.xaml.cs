using System.Collections.ObjectModel;
using System.Windows;

namespace Ex02_ICommandBasics;

public partial class MainWindow : Window
{
    public ObservableCollection<string> Log { get; } = new();

    // Exposed as properties so XAML can bind to them through DataContext.
    public GreetCommand Greet { get; }
    public LimitedCommand Limited { get; }

    public MainWindow()
    {
        Greet = new GreetCommand(Write);
        Limited = new LimitedCommand(5, Write);

        InitializeComponent();
        DataContext = this;
    }

    private void Write(string message)
    {
        Log.Insert(0, $"{DateTime.Now:HH:mm:ss.fff}  {message}");
        if (Log.Count > 300) Log.RemoveAt(Log.Count - 1);
    }

    private void Reset_Click(object sender, RoutedEventArgs e) => Limited.Reset(5);

    private void ClearLog_Click(object sender, RoutedEventArgs e) => Log.Clear();
}
