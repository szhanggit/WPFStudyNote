using System.Windows;
using System.Windows.Controls;

namespace Ex09_FrameNavigation.Pages;

public partial class MenuInfoPage : Page
{
    private static int _instances;

    public MenuInfoPage()
    {
        InitializeComponent();
        txtCreated.Text = $"Instance #{++_instances}, created {DateTime.Now:HH:mm:ss}";
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        // A page reaches its host through its own NavigationService.
        if (NavigationService?.CanGoBack == true) NavigationService.GoBack();
    }
}
