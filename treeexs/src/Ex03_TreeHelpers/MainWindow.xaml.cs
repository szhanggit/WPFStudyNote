using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Ex03_TreeHelpers;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        lstNumbers.ItemsSource = Enumerable.Range(1, 60).Select(i => $"Item {i}");
    }

    // ---- 1. Inside templates ------------------------------------------------------

    private ScrollViewer? ListScrollViewer => TreeHelper.FindVisualChild<ScrollViewer>(lstNumbers);

    private void ScrollBottom_Click(object sender, RoutedEventArgs e) => ListScrollViewer?.ScrollToBottom();

    private void ScrollTop_Click(object sender, RoutedEventArgs e) => ListScrollViewer?.ScrollToTop();

    private void ReadOffset_Click(object sender, RoutedEventArgs e)
    {
        var sv = ListScrollViewer;
        txtResult1.Text = sv is null
            ? "ScrollViewer not found"
            : $"VerticalOffset = {sv.VerticalOffset}, ExtentHeight = {sv.ExtentHeight}, ViewportHeight = {sv.ViewportHeight}";
    }

    private void FindPart_Click(object sender, RoutedEventArgs e)
    {
        var byFindName = txtSample.FindName("PART_ContentHost");
        var byTree = TreeHelper.FindVisualChildByName(txtSample, "PART_ContentHost");
        // A third way, for templates specifically: Template.FindName(name, templatedParent).
        var byTemplate = txtSample.Template.FindName("PART_ContentHost", txtSample);

        txtResult1.Text =
            $"txtSample.FindName(\"PART_ContentHost\")              -> {byFindName?.GetType().Name ?? "null"}\n" +
            $"TreeHelper.FindVisualChildByName(...)                -> {byTree?.GetType().Name ?? "null"}\n" +
            $"txtSample.Template.FindName(\"PART_ContentHost\", ...) -> {byTemplate?.GetType().Name ?? "null"}";
    }

    // ---- 2. Find descendants --------------------------------------------------------

    private void Uppercase_Click(object sender, RoutedEventArgs e)
    {
        var boxes = TreeHelper.FindVisualChildren<TextBox>(formBox).ToList();
        foreach (var tb in boxes) tb.Text = tb.Text.ToUpperInvariant();
        txtResult2.Text = $"Changed {boxes.Count} TextBoxes found by FindVisualChildren<TextBox>(formBox).";
    }

    private void ClearAll_Click(object sender, RoutedEventArgs e)
    {
        foreach (var tb in TreeHelper.FindVisualChildren<TextBox>(formBox)) tb.Clear();
    }

    private void Count_Click(object sender, RoutedEventArgs e)
    {
        var groups = TreeHelper.FindVisualChildren<DependencyObject>(formBox)
            .GroupBy(d => d.GetType().Name)
            .OrderByDescending(g => g.Count())
            .Select(g => $"{g.Key} x{g.Count()}");
        txtResult2.Text = "Visual descendants of the GroupBox: " + string.Join(", ", groups);
    }

    // ---- 3. Parent chains --------------------------------------------------------------

    private void ClickArea_PreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        // OriginalSource = the deepest element that was hit (may be a template part, or a Run).
        var start = (DependencyObject)e.OriginalSource;

        lstVisualChain.ItemsSource = new[] { "* " + Describe(start) }
            .Concat(TreeHelper.VisualAncestors(start).Select(Describe)).ToList();
        lstLogicalChain.ItemsSource = new[] { "* " + Describe(start) }
            .Concat(TreeHelper.LogicalAncestors(start).Select(Describe)).ToList();
    }

    private void RunParent_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            VisualTreeHelper.GetParent(runBold);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(this,
                $"VisualTreeHelper.GetParent(run) threw:\n\n{ex.Message}\n\n" +
                $"A Run is a ContentElement: it is shown by its host TextBlock but is not part of the visual tree.\n" +
                $"LogicalTreeHelper.GetParent(run) = {LogicalTreeHelper.GetParent(runBold)?.GetType().Name}",
                "ContentElement");
        }
    }

    private static string Describe(DependencyObject d) =>
        d is FrameworkElement { Name.Length: > 0 } fe ? $"{d.GetType().Name} '{fe.Name}'" : d.GetType().Name;
}
