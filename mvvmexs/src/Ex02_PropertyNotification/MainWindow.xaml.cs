using System.Windows;
using Ex02_PropertyNotification.ViewModels;

namespace Ex02_PropertyNotification;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    // Commands are introduced in Ex03. Until then, a click handler that only forwards
    // to the ViewModel is the smallest amount of code-behind we can get away with.
    private void RenameEveryone_Click(object sender, RoutedEventArgs e)
    {
        ((MainViewModel)DataContext).RenameEveryone();
    }
}
