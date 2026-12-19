using System.Windows;

namespace Ex02_TextInputTemplates;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Read_Click(object sender, RoutedEventArgs e)
    {
        // The templates changed only the looks: Text and Password work as usual.
        txtResult.Text = $"Text = \"{txtUser.Text}\"\nPassword length = {pwd.Password.Length}";
    }
}
