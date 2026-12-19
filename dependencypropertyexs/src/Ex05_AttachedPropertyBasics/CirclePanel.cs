using System.Windows;
using System.Windows.Controls;

namespace Ex05_AttachedPropertyBasics;

/// <summary>
/// How Grid.Row, DockPanel.Dock and Canvas.Left work: a panel defines an attached property
/// that its CHILDREN carry, and reads it back while arranging them.
/// Here each child says where it wants to sit on a circle: CirclePanel.Angle="90".
/// </summary>
public class CirclePanel : Panel
{
    public static readonly DependencyProperty AngleProperty = DependencyProperty.RegisterAttached(
        "Angle", typeof(double), typeof(CirclePanel),
        // AffectsParentArrange: when a child's Angle changes, the PARENT panel re-arranges.
        new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsParentArrange));

    public static double GetAngle(UIElement element) => (double)element.GetValue(AngleProperty);

    public static void SetAngle(UIElement element, double value) => element.SetValue(AngleProperty, value);

    protected override Size MeasureOverride(Size availableSize)
    {
        foreach (UIElement child in InternalChildren)
            child.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return new Size(
            double.IsInfinity(availableSize.Width) ? 300 : availableSize.Width,
            double.IsInfinity(availableSize.Height) ? 300 : availableSize.Height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var center = new Point(finalSize.Width / 2, finalSize.Height / 2);
        var radius = Math.Min(finalSize.Width, finalSize.Height) / 2 - 40;

        foreach (UIElement child in InternalChildren)
        {
            // Read the attached property from the child.
            var rad = GetAngle(child) * Math.PI / 180;
            var size = child.DesiredSize;
            var x = center.X + radius * Math.Cos(rad) - size.Width / 2;
            var y = center.Y - radius * Math.Sin(rad) - size.Height / 2;
            child.Arrange(new Rect(new Point(x, y), size));
        }
        return finalSize;
    }
}
