using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Ex11_ControlVsDataTemplate;

public record Course(string Title, string Teacher, int Credits);

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        lb.ItemsSource = new[]
        {
            new Course("Mathematics", "Mr. Li", 4),
            new Course("Physics", "Ms. Han", 3),
            new Course("History", "Mr. Wang", 2),
        };
        Layers_Click(this, new RoutedEventArgs());
    }

    private void Layers_Click(object sender, RoutedEventArgs e)
    {
        // Off = clear the local value: the list falls back to the theme's template,
        // the containers to the default ListBoxItem style, the items to ToString().
        if (chkList.IsChecked == true) lb.Template = (ControlTemplate)FindResource("listChrome");
        else lb.ClearValue(TemplateProperty);

        if (chkContainer.IsChecked == true) lb.ItemContainerStyle = (Style)FindResource("containerStyle");
        else lb.ClearValue(ItemsControl.ItemContainerStyleProperty);

        if (chkData.IsChecked == true) lb.ItemTemplate = (DataTemplate)FindResource("courseTemplate");
        else lb.ClearValue(ItemsControl.ItemTemplateProperty);
    }

    private void ShowTree_Click(object sender, RoutedEventArgs e)
    {
        var container = lb.ItemContainerGenerator.ContainerFromIndex(0) as ListBoxItem;
        if (container is null) { txtTree.Text = "(no container yet)"; return; }

        var sb = new StringBuilder();
        Dump(container, 0, sb);
        txtTree.Text = sb.ToString();
    }

    private static void Dump(DependencyObject node, int depth, StringBuilder sb)
    {
        string origin = node is FrameworkElement fe
            ? fe.TemplatedParent switch
            {
                null => "",
                ContentPresenter => "   <- from DataTemplate",
                var tp => $"   <- from ControlTemplate of {tp.GetType().Name}",
            }
            : "";
        string text = node is TextBlock tb ? $"  \"{tb.Text}\"" : "";
        sb.Append(new string(' ', depth * 2)).Append(node.GetType().Name).Append(text).AppendLine(origin);

        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(node); i++)
            Dump(VisualTreeHelper.GetChild(node, i), depth + 1, sb);
    }
}
