using System.Windows;

namespace Ex05_DataTemplatesInBinding;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Every {Binding} without a path in tabs 1 and 2 uses this list.
        DataContext = SampleData.Classes();
        lstFeed.ItemsSource = SampleData.MixedFeed();
    }
}
