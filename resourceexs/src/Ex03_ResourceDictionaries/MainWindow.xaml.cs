using System.Windows;

namespace Ex03_ResourceDictionaries;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ShowMerged();
    }

    private void Light_Click(object sender, RoutedEventArgs e) => ApplyTheme("Themes/Light.xaml");

    private void Dark_Click(object sender, RoutedEventArgs e) => ApplyTheme("Themes/Dark.xaml");

    private void ApplyTheme(string path)
    {
        var merged = Application.Current.Resources.MergedDictionaries;

        // Find the current theme dictionary by its Source and replace it.
        var old = merged.FirstOrDefault(d => d.Source?.OriginalString.StartsWith("Themes/") == true);
        var theme = new ResourceDictionary { Source = new Uri(path, UriKind.Relative) };
        if (old is not null) merged[merged.IndexOf(old)] = theme;
        else merged.Add(theme);

        ShowMerged();
    }

    private void ShowMerged()
    {
        var sources = Application.Current.Resources.MergedDictionaries.Select(d => d.Source?.OriginalString);
        txtMerged.Text = "Application.Resources.MergedDictionaries:\n  " + string.Join("\n  ", sources);
    }

    private void LoadInCode_Click(object sender, RoutedEventArgs e)
    {
        // The full "pack URI" form: works from any assembly.
        //   pack://application:,,,/<AssemblyName>;component/<path inside the project>
        var uri = new Uri("pack://application:,,,/Ex03_ResourceDictionaries;component/res/fontRes.xaml", UriKind.Absolute);
        var dict = new ResourceDictionary { Source = uri };

        txtLoaded.Text = $"{uri}\n\nKeys: {string.Join(", ", dict.Keys.Cast<object>())}";
    }
}
