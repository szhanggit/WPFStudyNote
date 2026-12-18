using System.Windows;
using Ex10_DependencyInjection.ViewModels;

namespace Ex10_DependencyInjection.Views;

public partial class MainWindow : Window
{
    /// <summary>The container passes the ViewModel in; the window only assigns it.</summary>
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
