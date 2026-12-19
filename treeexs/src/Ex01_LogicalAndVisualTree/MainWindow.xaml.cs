using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Ex01_LogicalAndVisualTree;

public partial class MainWindow : Window
{
    private int _count;
    private readonly string _constructorReport;

    public MainWindow()
    {
        InitializeComponent();

        // In the constructor the logical tree already exists (XAML has been parsed),
        // but the visual tree has not been built yet: templates are applied during layout.
        _constructorReport =
            $"In the constructor: LogicalTreeHelper.GetChildren(btnSave) = {LogicalTreeHelper.GetChildren(btnSave).Cast<object>().Count()}, " +
            $"VisualTreeHelper.GetChildrenCount(btnSave) = {VisualTreeHelper.GetChildrenCount(btnSave)}.";
    }

    private void Window_ContentRendered(object? sender, EventArgs e)
    {
        // After the first layout pass the visual tree is complete.
        txtSummary.Text = _constructorReport +
            $"  After ContentRendered: VisualTreeHelper.GetChildrenCount(btnSave) = {VisualTreeHelper.GetChildrenCount(btnSave)}.";
    }

    private DependencyObject Root => chkWholeWindow.IsChecked == true ? this : sampleRoot;

    private void ShowLogicTree(object sender, RoutedEventArgs e)
    {
        tvTrees.Items.Clear();
        _count = 0;
        var rootItem = new TreeViewItem();
        PrintLogicTree(Root, rootItem);
        tvTrees.Items.Add(rootItem);
        txtSummary.Text = $"Logical tree: {_count} nodes. It is close to what you wrote in XAML. Note the string \"Name:\" and \"Save\": logical children need not be elements at all.";
    }

    private void ShowVisualTree(object sender, RoutedEventArgs e)
    {
        tvTrees.Items.Clear();
        _count = 0;
        var rootItem = new TreeViewItem();
        PrintVisualTree(Root, rootItem);
        tvTrees.Items.Add(rootItem);
        txtSummary.Text = $"Visual tree: {_count} nodes. Every control is expanded into the parts of its template (Border, ContentPresenter, ScrollViewer, ...).";
    }

    /// <summary>Walks the logical tree (the tutorial's PrintLogcTree).</summary>
    private void PrintLogicTree(object obj, TreeViewItem item)
    {
        Fill(item, obj);
        // LogicalTreeHelper only works on DependencyObjects; children may be any object.
        if (obj is not DependencyObject d) return;

        foreach (object child in LogicalTreeHelper.GetChildren(d))
        {
            if (child is TreeView) continue; // do not print the TreeView that shows the result
            var childItem = new TreeViewItem();
            item.Items.Add(childItem);
            PrintLogicTree(child, childItem);
        }
    }

    /// <summary>Walks the visual tree (the tutorial's PrintVisualTree).</summary>
    private void PrintVisualTree(DependencyObject obj, TreeViewItem item)
    {
        Fill(item, obj);
        if (obj is TreeView) return;

        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
        {
            var childItem = new TreeViewItem();
            item.Items.Add(childItem);
            PrintVisualTree(VisualTreeHelper.GetChild(obj, i), childItem);
        }
    }

    private void Fill(TreeViewItem item, object obj)
    {
        _count++;
        string text = obj switch
        {
            string s => $"\"{s}\"  (string)",
            FrameworkElement { Name.Length: > 0 } fe => $"{obj.GetType().Name}  '{fe.Name}'",
            _ => obj.GetType().Name
        };
        item.Header = text;
        item.IsExpanded = true;
    }
}
