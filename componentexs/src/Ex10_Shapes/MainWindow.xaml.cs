using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Ex10_Shapes;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Draw_Click(this, new RoutedEventArgs());
    }

    private void Draw_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Geometry.Parse understands the same mini-language as Path.Data in XAML.
            pathDemo.Data = Geometry.Parse(txtData.Text);
            txtError.Text = "";
        }
        catch (FormatException ex)
        {
            txtError.Text = "Invalid path data: " + ex.Message;
        }
    }

    private void Sample_Click(object sender, RoutedEventArgs e)
    {
        txtData.Text = (string)((Button)sender).Tag;
        Draw_Click(sender, e);
    }
}
