using System.Windows;
using System.Windows.Media;

namespace Ex06_AttachedPropertyBehaviors.Helpers;

/// <summary>
/// An INHERITABLE attached property: set it once on a container and every element below
/// it sees the same value - the same mechanism that makes FontSize flow down the tree.
/// </summary>
public static class ThemeHelper
{
    public static readonly DependencyProperty AccentProperty = DependencyProperty.RegisterAttached(
        "Accent", typeof(Brush), typeof(ThemeHelper),
        new FrameworkPropertyMetadata(Brushes.SteelBlue, FrameworkPropertyMetadataOptions.Inherits));

    public static Brush GetAccent(DependencyObject d) => (Brush)d.GetValue(AccentProperty);
    public static void SetAccent(DependencyObject d, Brush value) => d.SetValue(AccentProperty, value);
}
