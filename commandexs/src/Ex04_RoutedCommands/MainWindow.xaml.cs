using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Ex04_RoutedCommands;

public partial class MainWindow : Window
{
    private string? _user;

    public MainWindow()
    {
        InitializeComponent();
    }

    // ---- Login / Logout ------------------------------------------------------

    private void Login_CanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        // CanExecute may already be asked while InitializeComponent runs, before txtUser exists.
        e.CanExecute = _user is null && !string.IsNullOrWhiteSpace(txtUser?.Text);
    }

    private void Login_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        _user = txtUser.Text.Trim();
        txtStatus.Text = $"Logged in as {_user}";
        txtStatus.Foreground = Brushes.SeaGreen;
        // e.Command tells us which of the two login commands was used.
        var name = e.Command is RoutedUICommand ui ? ui.Text : e.Command.ToString();
        Write($"Login via \"{name}\"");
    }

    private void Logout_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = _user is not null;

    private void Logout_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        Write($"Logout {_user}");
        _user = null;
        txtStatus.Text = "Not logged in";
        txtStatus.Foreground = Brushes.Gray;
    }

    // ---- Highlight: routing ----------------------------------------------------

    private void Highlight_PreviewExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        // PreviewExecuted tunnels from the Window DOWN to the target before Executed bubbles up.
        Write($"PreviewExecuted at Window, target = {Describe(e.OriginalSource)}");
    }

    private void PanelHighlight_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        // sender = the Border that owns this CommandBinding. Executed bubbles up, so the
        // Window-level binding does NOT run, because this one marks the event handled.
        var panel = (Border)sender;
        panelA.Background = panelB.Background = null;
        panel.Background = new SolidColorBrush(Color.FromArgb(60, 255, 215, 0));
        Write($"Executed by binding on {panel.Name}");
    }

    private void WindowHighlight_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        panelA.Background = panelB.Background = null;
        Write("Executed by the Window binding (no panel had focus)");
    }

    // ---- helpers -------------------------------------------------------------

    private void ClearLog_Click(object sender, RoutedEventArgs e) => lstLog.Items.Clear();

    private void Write(string message) =>
        lstLog.Items.Insert(0, $"{DateTime.Now:HH:mm:ss}  {message}");

    private static string Describe(object o) =>
        o is FrameworkElement { Name.Length: > 0 } fe ? $"{o.GetType().Name} '{fe.Name}'" : o.GetType().Name;
}
