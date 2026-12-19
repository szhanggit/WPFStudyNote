using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents; // EditingCommands lives here
using System.Windows.Input;

namespace Ex01_PredefinedCommands;

public partial class MainWindow : Window
{
    // The five static classes that hold WPF's predefined commands.
    private static readonly Dictionary<string, Type> Libraries = new()
    {
        ["ApplicationCommands"] = typeof(ApplicationCommands),
        ["NavigationCommands"] = typeof(NavigationCommands),
        ["ComponentCommands"] = typeof(ComponentCommands),
        ["MediaCommands"] = typeof(MediaCommands),
        ["EditingCommands"] = typeof(EditingCommands),
    };

    public MainWindow()
    {
        InitializeComponent();
        ShowLibrary("ApplicationCommands");
    }

    private void CboLibrary_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // SelectionChanged already fires while InitializeComponent runs (IsSelected="True"),
        // before lvCommands exists. Ignore that first call.
        if (lvCommands is null) return;
        var name = (string)((ComboBoxItem)cboLibrary.SelectedItem).Content;
        ShowLibrary(name);
    }

    private void ShowLibrary(string name)
    {
        // Each predefined command is a static property that returns a RoutedUICommand.
        var rows = Libraries[name]
            .GetProperties(BindingFlags.Public | BindingFlags.Static)
            .Select(p => (Name: p.Name, Command: p.GetValue(null) as RoutedUICommand))
            .Where(x => x.Command is not null)
            .Select(x => new
            {
                x.Name,
                x.Command!.Text,
                Gestures = string.Join(", ", x.Command.InputGestures
                    .OfType<KeyGesture>()
                    .Select(g => g.GetDisplayStringForCulture(System.Globalization.CultureInfo.CurrentCulture)))
            })
            .ToList();

        lvCommands.ItemsSource = rows;
        txtCount.Text = $"{rows.Count} commands. Note: a predefined command only describes the action. Some controls implement it; for the rest you add a CommandBinding (see Ex03).";
    }
}
