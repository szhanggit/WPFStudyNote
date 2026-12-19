using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;

namespace Ex02_ControlTreeStructure;

public partial class MainWindow : Window
{
    // Each entry creates a fresh control to inspect.
    private readonly Dictionary<string, Func<FrameworkElement>> _factories = new()
    {
        ["Button"] = () => new Button { Content = "Click me", Padding = new Thickness(10, 4, 10, 4) },
        ["Label"] = () => new Label { Content = "A label" },
        ["TextBox"] = () => new TextBox { Text = "Some text", Width = 160 },
        ["CheckBox"] = () => new CheckBox { Content = "Check me", IsChecked = true },
        ["RadioButton"] = () => new RadioButton { Content = "Option" },
        ["Slider"] = () => new Slider { Width = 200, Value = 4 },
        ["ProgressBar"] = () => new ProgressBar { Width = 200, Height = 16, Value = 60 },
        ["ListBox"] = () => new ListBox { Width = 160, Height = 90, ItemsSource = new[] { "One", "Two", "Three", "Four", "Five" } },
        ["ComboBox"] = () => new ComboBox { Width = 160, ItemsSource = new[] { "Red", "Green" }, SelectedIndex = 0 },
        ["ScrollViewer"] = () => new ScrollViewer
        {
            Width = 160, Height = 80, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = new TextBlock { Text = "A long line of text that needs scrolling\nLine 2\nLine 3\nLine 4\nLine 5" }
        },
        ["GroupBox"] = () => new GroupBox { Header = "Header", Content = new TextBlock { Text = "Content" }, Width = 160 },
        ["Expander"] = () => new Expander { Header = "Expand me", Content = new TextBlock { Text = "Hidden content" }, IsExpanded = true },
    };

    private Adorner? _adorner;

    public MainWindow()
    {
        InitializeComponent();
        cboControl.ItemsSource = _factories.Keys;
        cboControl.SelectedIndex = 0;
    }

    private void CboControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        RemoveAdorner();
        var control = _factories[(string)cboControl.SelectedItem]();
        host.Content = control;

        // The visual tree only exists after layout, so wait until the control is loaded.
        control.Loaded += (_, _) => ShowTrees(control);
    }

    private void ShowTrees(FrameworkElement control)
    {
        tvLogical.Items.Clear();
        tvVisual.Items.Clear();

        var logicalRoot = new TreeViewItem();
        int logicalCount = AddLogical(control, logicalRoot);
        tvLogical.Items.Add(logicalRoot);
        txtLogical.Text = $"Logical tree: {logicalCount} node(s)";

        var visualRoot = new TreeViewItem();
        int visualCount = AddVisual(control, visualRoot);
        tvVisual.Items.Add(visualRoot);
        txtVisual.Text = $"Visual tree (template): {visualCount} node(s)";
    }

    private static int AddLogical(object obj, TreeViewItem item)
    {
        item.Header = Describe(obj);
        item.IsExpanded = true;
        int count = 1;
        if (obj is DependencyObject d)
        {
            foreach (var child in LogicalTreeHelper.GetChildren(d))
            {
                var childItem = new TreeViewItem();
                item.Items.Add(childItem);
                count += AddLogical(child, childItem);
            }
        }
        return count;
    }

    private static int AddVisual(DependencyObject obj, TreeViewItem item)
    {
        item.Header = Describe(obj);
        item.Tag = obj; // remember the element for highlighting
        item.IsExpanded = true;
        int count = 1;
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
        {
            var childItem = new TreeViewItem();
            item.Items.Add(childItem);
            count += AddVisual(VisualTreeHelper.GetChild(obj, i), childItem);
        }
        return count;
    }

    private static string Describe(object obj)
    {
        var text = obj is string s ? $"\"{s}\" (string)" : obj.GetType().Name;
        // Template parts often have names; PART_xxx names are required by the control's code.
        if (obj is FrameworkElement { Name.Length: > 0 } fe) text += $"  '{fe.Name}'";
        if (obj is ContentPresenter) text += "   <- shows the Content";
        if (obj is ScrollContentPresenter) text += "   <- shows the ScrollViewer's content";
        if (obj is ItemsPresenter) text += "   <- where the items go";
        return text;
    }

    private void TvVisual_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        RemoveAdorner();
        if (e.NewValue is TreeViewItem { Tag: UIElement element })
        {
            var layer = AdornerLayer.GetAdornerLayer(element);
            if (layer is null) return;
            _adorner = new HighlightAdorner(element);
            layer.Add(_adorner);
        }
    }

    private void RemoveAdorner()
    {
        if (_adorner is null) return;
        AdornerLayer.GetAdornerLayer(_adorner.AdornedElement)?.Remove(_adorner);
        _adorner = null;
    }
}
