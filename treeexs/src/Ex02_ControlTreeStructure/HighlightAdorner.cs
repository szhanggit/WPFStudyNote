using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace Ex02_ControlTreeStructure;

/// <summary>
/// Draws a translucent box over an element. Adorners are drawn on the AdornerLayer,
/// one of the visual-tree parts listed in the tutorial: it sits above normal content
/// so decorations never disturb the layout of the element they decorate.
/// </summary>
public class HighlightAdorner : Adorner
{
    private static readonly Brush Fill = new SolidColorBrush(Color.FromArgb(70, 255, 80, 0));
    private static readonly Pen Outline = new(Brushes.OrangeRed, 2);

    public HighlightAdorner(UIElement adornedElement) : base(adornedElement)
    {
        IsHitTestVisible = false;
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        drawingContext.DrawRectangle(Fill, Outline, new Rect(AdornedElement.RenderSize));
    }
}
