using System.Windows;
using System.Windows.Media;

namespace Ex03_TreeHelpers;

/// <summary>
/// Reusable helpers built on LogicalTreeHelper and VisualTreeHelper.
/// These few methods cover most real-world needs for walking the trees.
/// </summary>
public static class TreeHelper
{
    /// <summary>Depth-first search for the first visual descendant of type T.</summary>
    public static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T found) return found;
            var deeper = FindVisualChild<T>(child);
            if (deeper is not null) return deeper;
        }
        return null;
    }

    /// <summary>All visual descendants of type T (lazily, depth-first).</summary>
    public static IEnumerable<T> FindVisualChildren<T>(DependencyObject parent) where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T t) yield return t;
            foreach (var descendant in FindVisualChildren<T>(child))
                yield return descendant;
        }
    }

    /// <summary>Walks UP the visual tree to the nearest ancestor of type T.</summary>
    public static T? FindVisualParent<T>(DependencyObject child) where T : DependencyObject
    {
        var current = GetVisualParentSafe(child);
        while (current is not null and not T)
            current = GetVisualParentSafe(current);
        return current as T;
    }

    /// <summary>Walks UP the logical tree to the nearest ancestor of type T.</summary>
    public static T? FindLogicalParent<T>(DependencyObject child) where T : DependencyObject
    {
        var current = LogicalTreeHelper.GetParent(child);
        while (current is not null and not T)
            current = LogicalTreeHelper.GetParent(current);
        return current as T;
    }

    /// <summary>Finds a descendant by Name. Unlike FindName it also looks inside templates.</summary>
    public static FrameworkElement? FindVisualChildByName(DependencyObject parent, string name) =>
        FindVisualChildren<FrameworkElement>(parent).FirstOrDefault(fe => fe.Name == name);

    /// <summary>The chain of visual parents from an element up to the root.</summary>
    public static IEnumerable<DependencyObject> VisualAncestors(DependencyObject child)
    {
        for (var p = GetVisualParentSafe(child); p is not null; p = GetVisualParentSafe(p))
            yield return p;
    }

    /// <summary>The chain of logical parents from an element up to the root.</summary>
    public static IEnumerable<DependencyObject> LogicalAncestors(DependencyObject child)
    {
        for (var p = LogicalTreeHelper.GetParent(child); p is not null; p = LogicalTreeHelper.GetParent(p))
            yield return p;
    }

    /// <summary>
    /// VisualTreeHelper.GetParent throws for things that are not Visuals, such as a Run
    /// (a ContentElement). For those we fall back to the logical parent.
    /// </summary>
    private static DependencyObject? GetVisualParentSafe(DependencyObject d) =>
        d is Visual or System.Windows.Media.Media3D.Visual3D
            ? VisualTreeHelper.GetParent(d)
            : LogicalTreeHelper.GetParent(d);
}
