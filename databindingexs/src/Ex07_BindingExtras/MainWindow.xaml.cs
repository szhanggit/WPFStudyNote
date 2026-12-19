using System.Windows;

namespace Ex07_BindingExtras;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private Person Person => (Person)DataContext;

    private void SetNickname_Click(object sender, RoutedEventArgs e) => Person.Nickname = "Xiao Li";

    private void ClearNickname_Click(object sender, RoutedEventArgs e) => Person.Nickname = null;
}
