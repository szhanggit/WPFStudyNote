using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Ex07_FontIcons;

public record IconInfo(string Name, int CodePoint)
{
    public string Glyph => ((char)CodePoint).ToString();
    public string Code => $"&#x{CodePoint:X4};";
}

public partial class MainWindow : Window
{
    // The icons in Fonts/DemoIcons.ttf (Unicode Private Use Area, U+E000-U+F8FF).
    private static readonly IconInfo[] Icons =
    {
        new("check", 0xE6CC), new("cross", 0xE709), new("refresh", 0xE637), new("teacher", 0xE722),
        new("student", 0xE63A), new("home", 0xE600), new("star", 0xE601), new("heart", 0xE602),
        new("search", 0xE603), new("settings", 0xE604), new("trash", 0xE605), new("mail", 0xE606),
    };

    private int _next;

    public MainWindow()
    {
        InitializeComponent();
        icGallery.ItemsSource = Icons;

        // Setting the font in code: same URI string as in XAML, with an explicit base URI.
        txtFromCode.FontFamily = new FontFamily(new Uri("pack://application:,,,/"), "/Ex07_FontIcons;component/Fonts/#DemoIcons");
        NextIcon_Click(this, new RoutedEventArgs());
    }

    private void NextIcon_Click(object sender, RoutedEventArgs e)
    {
        var icon = Icons[_next++ % Icons.Length];
        txtFromCode.Text = ((char)icon.CodePoint).ToString();
        txtFromCode.ToolTip = icon.Name;
    }

    private void IconButton_Click(object sender, RoutedEventArgs e)
    {
        txtClicked.Text = $"Clicked: {((Button)sender).Tag}";
    }
}
