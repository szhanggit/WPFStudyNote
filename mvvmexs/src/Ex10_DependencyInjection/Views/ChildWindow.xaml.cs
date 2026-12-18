using System.Windows;
using Ex10_DependencyInjection.ViewModels;

namespace Ex10_DependencyInjection.Views;

public partial class ChildWindow : Window
{
    public ChildWindow(ChildViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
