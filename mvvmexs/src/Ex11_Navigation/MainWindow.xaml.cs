using System.Windows;
using Ex11_Navigation.ViewModels;

namespace Ex11_Navigation;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
