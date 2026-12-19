using System.Windows;
using System.Windows.Controls;

namespace Ex13_SelectorsAndHierarchical;

/// <summary>
/// Chooses a DataTemplate per item at run time. The templates are set as properties in XAML,
/// so the selector has no hard-coded resource keys.
/// </summary>
public class ChatTemplateSelector : DataTemplateSelector
{
    public DataTemplate? MineTemplate { get; set; }
    public DataTemplate? OthersTemplate { get; set; }
    public DataTemplate? SystemTemplate { get; set; }

    public override DataTemplate? SelectTemplate(object item, DependencyObject container)
    {
        if (item is not ChatMessage m) return base.SelectTemplate(item, container);
        if (m.IsSystem) return SystemTemplate;
        return m.IsMine ? MineTemplate : OthersTemplate;
    }
}

/// <summary>Chooses the ITEM CONTAINER style (ListBoxItem) per item: here, odd/even rows.</summary>
public class AlternateRowStyleSelector : StyleSelector
{
    public Style? EvenStyle { get; set; }
    public Style? OddStyle { get; set; }

    public override Style? SelectStyle(object item, DependencyObject container)
    {
        var owner = ItemsControl.ItemsControlFromItemContainer(container);
        int index = owner.ItemContainerGenerator.IndexFromContainer(container);
        return index % 2 == 0 ? EvenStyle : OddStyle;
    }
}
