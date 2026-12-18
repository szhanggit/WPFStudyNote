using System.Windows;
using Ex07_WindowManager.Services;
using Ex07_WindowManager.ViewModels;

namespace Ex07_WindowManager.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // As in the tutorial: the window that will open other windows registers them first.
        // Only the View layer knows the concrete window types.
        this.Register<DetailWindow>(MainViewModel.DetailWindowKey);
        this.Register<AboutWindow>(MainViewModel.AboutWindowKey);
    }
}
