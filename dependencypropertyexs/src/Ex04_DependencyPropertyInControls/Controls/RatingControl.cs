using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Ex04_DependencyPropertyInControls.Controls;

/// <summary>
/// A star rating written fully in code. It builds its stars whenever MaxStars changes
/// and repaints them whenever Rating or StarBrush changes - all driven by
/// PropertyChangedCallbacks of its dependency properties.
/// </summary>
public class RatingControl : StackPanel
{
    public static readonly DependencyProperty RatingProperty = DependencyProperty.Register(
        nameof(Rating), typeof(int), typeof(RatingControl),
        new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, (d, _) => ((RatingControl)d).Repaint()));

    public static readonly DependencyProperty MaxStarsProperty = DependencyProperty.Register(
        nameof(MaxStars), typeof(int), typeof(RatingControl),
        new PropertyMetadata(5, (d, _) => ((RatingControl)d).Rebuild()));

    public static readonly DependencyProperty StarBrushProperty = DependencyProperty.Register(
        nameof(StarBrush), typeof(Brush), typeof(RatingControl),
        new PropertyMetadata(Brushes.Gold, (d, _) => ((RatingControl)d).Repaint()));

    public RatingControl()
    {
        Orientation = Orientation.Horizontal;
        Rebuild();
    }

    public int Rating
    {
        get => (int)GetValue(RatingProperty);
        set => SetValue(RatingProperty, value);
    }

    public int MaxStars
    {
        get => (int)GetValue(MaxStarsProperty);
        set => SetValue(MaxStarsProperty, value);
    }

    public Brush StarBrush
    {
        get => (Brush)GetValue(StarBrushProperty);
        set => SetValue(StarBrushProperty, value);
    }

    private void Rebuild()
    {
        Children.Clear();
        for (int i = 1; i <= MaxStars; i++)
        {
            var star = new TextBlock { Text = "★", FontSize = 26, Cursor = Cursors.Hand, Tag = i };
            star.MouseLeftButtonUp += (s, _) => Rating = (int)((TextBlock)s).Tag; // sets the DP -> binding updates the source
            Children.Add(star);
        }
        Repaint();
    }

    private void Repaint()
    {
        foreach (TextBlock star in Children)
            star.Foreground = (int)star.Tag <= Rating ? StarBrush : Brushes.LightGray;
    }
}
