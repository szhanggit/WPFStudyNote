using System.Windows;
using System.Windows.Media;

namespace Ex04_TreesInPractice;

/// <summary>
/// An element whose children are lightweight DrawingVisuals. They exist ONLY in the visual
/// tree: they render and can be hit-tested, but they are not elements, have no layout,
/// no styles, no data binding, and LogicalTreeHelper never sees them.
/// </summary>
public class DotsHost : FrameworkElement
{
    private readonly VisualCollection _children;

    public DotsHost()
    {
        _children = new VisualCollection(this);
    }

    public int DotCount => _children.Count;

    public void AddDot(Point center, Brush brush)
    {
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
            dc.DrawEllipse(brush, new Pen(Brushes.Black, 1), center, 10, 10);
        _children.Add(visual);
    }

    public void RemoveDot(Visual dot) => _children.Remove(dot);

    public void Clear() => _children.Clear();

    // The two overrides that put our visuals into the visual tree.
    protected override int VisualChildrenCount => _children.Count;

    protected override Visual GetVisualChild(int index) => _children[index];
}
