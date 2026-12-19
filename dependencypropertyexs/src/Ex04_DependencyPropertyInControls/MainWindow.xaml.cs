using System.Windows;

namespace Ex04_DependencyPropertyInControls;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void AnyNumber_ValueChanged(object sender, RoutedPropertyChangedEventArgs<int> e)
    {
        if (lstLog is null) return; // initial values arrive during InitializeComponent
        var source = ((FrameworkElement)e.OriginalSource).Name;
        lstLog.Items.Insert(0, $"{source}: {e.OldValue} -> {e.NewValue}");
    }
}
