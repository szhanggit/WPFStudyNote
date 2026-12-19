using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Ex04_TreesInPractice;

public partial class MainWindow : Window
{
    private static readonly Brush[] Colors = { Brushes.Tomato, Brushes.Gold, Brushes.MediumSeaGreen, Brushes.DodgerBlue, Brushes.Orchid };
    private int _colorIndex;
    private bool _altPerson;

    public MainWindow()
    {
        InitializeComponent();
        outerPanel.DataContext = new { Name = "Li Ming", City = "Nanjing" };
        UpdateDotsInfo();
    }

    // ---- 1. Logical tree -------------------------------------------------------------

    private void ChangeDataContext_Click(object sender, RoutedEventArgs e)
    {
        _altPerson = !_altPerson;
        // Set once on the panel; every binding below without a Source follows.
        outerPanel.DataContext = _altPerson
            ? new { Name = "Zhang San", City = "Chengdu" }
            : new { Name = "Li Ming", City = "Nanjing" };
    }

    private void ReplaceAccent_Click(object sender, RoutedEventArgs e)
    {
        // The panel's own resource now wins over the Window's one, because lookup starts at
        // the element and walks up. DynamicResource notices the change at once.
        outerPanel.Resources["accent"] = Colors[_colorIndex++ % Colors.Length];
    }

    // ---- 2. Hit testing --------------------------------------------------------------

    private void HitCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        var point = e.GetPosition(hitCanvas);
        var hits = new List<string>();

        // The callback is called for every visual hit; Continue means "keep looking below".
        VisualTreeHelper.HitTest(hitCanvas, null, result =>
        {
            var v = result.VisualHit;
            hits.Add(v is FrameworkElement { Name.Length: > 0 } fe ? $"{v.GetType().Name} '{fe.Name}'" : v.GetType().Name);
            return HitTestResultBehavior.Continue;
        }, new PointHitTestParameters(point));

        lstHits.ItemsSource = hits.Prepend($"At {point.X:0},{point.Y:0} (top-most first):").ToList();
    }

    private void ChkEllipseHit_Changed(object sender, RoutedEventArgs e)
    {
        if (ellipseMiddle is null) return; // called during InitializeComponent
        ellipseMiddle.IsHitTestVisible = chkEllipseHit.IsChecked == true;
    }

    // ---- 3. DrawingVisuals ----------------------------------------------------------

    private void DotsArea_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        dots.AddDot(e.GetPosition(dots), Colors[_colorIndex++ % Colors.Length]);
        UpdateDotsInfo();
    }

    private void DotsArea_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
    {
        // DrawingVisuals cannot receive events, but they CAN be hit-tested.
        if (VisualTreeHelper.HitTest(dots, e.GetPosition(dots))?.VisualHit is DrawingVisual dot)
        {
            dots.RemoveDot(dot);
            UpdateDotsInfo();
        }
    }

    private void ClearDots_Click(object sender, RoutedEventArgs e)
    {
        dots.Clear();
        UpdateDotsInfo();
    }

    private void UpdateDotsInfo()
    {
        int logical = LogicalTreeHelper.GetChildren(dots).Cast<object>().Count();
        txtDots.Text =
            $"VisualTreeHelper.GetChildrenCount(dots) = {VisualTreeHelper.GetChildrenCount(dots)}\n" +
            $"LogicalTreeHelper.GetChildren(dots)     = {logical}";
    }
}
