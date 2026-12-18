using System.Windows;
using System.Windows.Input;

namespace Ex03_Commands;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    // ---- Handlers for the routed command in tab 2 ----
    // These are what RelayCommand replaces in tab 3: logic tied to the window's code-behind.

    private void LoginCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = !string.IsNullOrWhiteSpace(txtUserName?.Text);
    }

    private void LoginCommand_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        MessageBox.Show(this, $"Welcome, {txtUserName.Text}!", "RoutedUICommand executed");
    }
}
