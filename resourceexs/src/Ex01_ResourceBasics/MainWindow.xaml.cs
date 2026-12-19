using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Ex01_ResourceBasics;

public partial class MainWindow : Window
{
    private static readonly Color[] Palette = { Colors.LightGreen, Colors.LightSkyBlue, Colors.Gold, Colors.Salmon, Colors.Plum };
    private int _next;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void FindResource_Click(object sender, RoutedEventArgs e)
    {
        // FindResource searches from the element it is called on UPWARD, exactly like
        // {StaticResource} does. On the window it finds the window's LightBlue;
        // on the Application it starts at App.xaml and finds GreenYellow.
        var fromWindow = (SolidColorBrush)FindResource("btnbgColor");
        var fromApp = (SolidColorBrush)Application.Current.FindResource("btnbgColor");
        txtFind.Text = $"Window.FindResource      -> {fromWindow.Color}\n" +
                       $"Application.FindResource -> {fromApp.Color}  (starts at the application level)";
    }

    private void TryFind_Click(object sender, RoutedEventArgs e)
    {
        // FindResource throws ResourceReferenceKeyNotFoundException for a missing key;
        // TryFindResource returns null instead.
        var result = TryFindResource("missing");
        txtFind.Text = $"TryFindResource(\"missing\") -> {result ?? "null"}";
    }

    private void ReplaceResource_Click(object sender, RoutedEventArgs e)
    {
        // Put a NEW object under the same key.
        Resources["bgColor"] = new SolidColorBrush(Palette[_next++ % Palette.Length]);
    }

    private void ModifyBrush_Click(object sender, RoutedEventArgs e)
    {
        // Change the object that is stored under the key right now.
        var brush = (SolidColorBrush)Resources["bgColor"];
        if (brush.IsFrozen) return; // frozen Freezables cannot be modified
        brush.Color = Palette[_next++ % Palette.Length];
    }
}
