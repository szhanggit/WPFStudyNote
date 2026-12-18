using System.Windows;

namespace Ex05_EventToCommand;

/// <summary>No event handlers here: every event is turned into a command in XAML.</summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
}
