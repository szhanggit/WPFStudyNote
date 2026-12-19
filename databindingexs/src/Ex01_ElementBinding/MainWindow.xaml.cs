using System.Windows;
using System.Windows.Controls;

namespace Ex01_ElementBinding;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ApplyExplicit_Click(object sender, RoutedEventArgs e)
    {
        // With UpdateSourceTrigger=Explicit nothing is written back until we ask for it.
        var expression = txtExplicit.GetBindingExpression(TextBox.TextProperty);
        expression?.UpdateSource();
    }
}
