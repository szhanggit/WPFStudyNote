using System.Windows;

namespace Ex05_ListBoxTemplates;

public partial class MainWindow : Window
{
    private static readonly string[] Classes = { "Class 1", "Class 2", "Class 3", "Class 4", "Class 5", "Class 6" };
    private static readonly string[] Tags = { "Math", "Physics", "Chemistry", "Biology", "History", "Art", "Music", "Sports", "English" };

    public MainWindow()
    {
        InitializeComponent();
        lb1.ItemsSource = Classes;
        lb2.ItemsSource = Classes;
        lb3.ItemsSource = Tags;
    }

    private void ChkEnabled_Changed(object sender, RoutedEventArgs e)
    {
        // Checked fires during InitializeComponent (IsChecked="True") before the lists exist.
        if (lb1 is null) return;
        bool on = chkEnabled.IsChecked == true;
        lb1.IsEnabled = lb2.IsEnabled = lb3.IsEnabled = on;
    }
}
