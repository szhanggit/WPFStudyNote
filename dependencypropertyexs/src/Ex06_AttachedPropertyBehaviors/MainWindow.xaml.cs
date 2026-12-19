using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Ex06_AttachedPropertyBehaviors.Helpers;

namespace Ex06_AttachedPropertyBehaviors;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    // Changing the ViewModel updates the PasswordBox through the attached property's callback.
    private void ClearPassword_Click(object sender, RoutedEventArgs e) => ((LoginViewModel)DataContext).Password = "";

    private void Accent_Click(object sender, RoutedEventArgs e)
    {
        var name = (string)((Button)sender).Content;
        var brush = (Brush)new BrushConverter().ConvertFromString(name)!;
        ThemeHelper.SetAccent(themeRoot, brush); // set once; inheritance does the rest
    }
}
