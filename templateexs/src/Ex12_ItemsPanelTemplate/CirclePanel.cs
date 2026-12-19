using System.Windows;
using System.Windows.Controls;

namespace Ex12_ItemsPanelTemplate;

/// <summary>A custom panel that places its children evenly on a circle.</summary>
public class CirclePanel : Panel
{
    protected override Size MeasureOverride(Size availableSize)
    {
        foreach (UIElement child in InternalChildren)
            child.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));

        // Take all the space we are given (fall back to a fixed size inside a ScrollViewer).
        double w = double.IsInfinity(availableSize.Width) ? 400 : availableSize.Width;
        double h = double.IsInfinity(availableSize.Height) ? 400 : availableSize.Height;
        return new Size(w, h);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        int n = InternalChildren.Count;
        if (n == 0) return finalSize;

        var center = new Point(finalSize.Width / 2, finalSize.Height / 2);
        double maxChild = InternalChildren.Cast<UIElement>().Max(c => Math.Max(c.DesiredSize.Width, c.DesiredSize.Height));
        double radius = Math.Max(0, Math.Min(finalSize.Width, finalSize.Height) / 2 - maxChild / 2);

        for (int i = 0; i < n; i++)
        {
            var child = InternalChildren[i];
            double angle = 2 * Math.PI * i / n - Math.PI / 2; // start at the top
            double x = center.X + radius * Math.Cos(angle) - child.DesiredSize.Width / 2;
            double y = center.Y + radius * Math.Sin(angle) - child.DesiredSize.Height / 2;
            child.Arrange(new Rect(new Point(x, y), child.DesiredSize));
        }
        return finalSize;
    }
}
