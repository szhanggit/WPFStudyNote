using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Ex14_TreeView;

/// <summary>The tutorial's flat menu record (ParentId = 0 means top level).</summary>
public class MenuInfo
{
    public int MenuId { get; set; }
    public string MenuName { get; set; } = "";
    public int ParentId { get; set; }
}

/// <summary>
/// A tree node for data binding. IsExpanded / IsSelected are bound to the TreeViewItem,
/// so code can expand or select nodes by changing the data.
/// </summary>
public class MenuNode : INotifyPropertyChanged
{
    private bool _isExpanded;
    private bool _isSelected;

    public int MenuId { get; set; }
    public string MenuName { get; set; } = "";
    public MenuNode? Parent { get; set; }
    public ObservableCollection<MenuNode> SubItems { get; } = new();

    public bool IsExpanded { get => _isExpanded; set => Set(ref _isExpanded, value); }
    public bool IsSelected { get => _isSelected; set => Set(ref _isSelected, value); }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

public static class SampleMenus
{
    public static List<MenuInfo> GetMenuList() => new()
    {
        new() { MenuId = 1, MenuName = "System", ParentId = 0 },
        new() { MenuId = 2, MenuName = "Master data", ParentId = 0 },
        new() { MenuId = 3, MenuName = "Purchasing", ParentId = 0 },
        new() { MenuId = 4, MenuName = "Users", ParentId = 1 },
        new() { MenuId = 5, MenuName = "Roles", ParentId = 1 },
        new() { MenuId = 6, MenuName = "Menus", ParentId = 1 },
        new() { MenuId = 7, MenuName = "Products", ParentId = 2 },
        new() { MenuId = 8, MenuName = "Warehouses", ParentId = 2 },
        new() { MenuId = 9, MenuName = "Product types", ParentId = 7 },
        new() { MenuId = 10, MenuName = "Product list", ParentId = 7 },
        new() { MenuId = 11, MenuName = "Purchase orders", ParentId = 3 },
        new() { MenuId = 12, MenuName = "Suppliers", ParentId = 3 },
    };

    /// <summary>The tutorial's recursive method: children of <paramref name="parent"/> come from rows with ParentId = parent id.</summary>
    public static ObservableCollection<MenuNode> BuildTree(List<MenuInfo> all, MenuNode? parent = null)
    {
        int parentId = parent?.MenuId ?? 0;
        var list = new ObservableCollection<MenuNode>();
        foreach (var m in all.Where(x => x.ParentId == parentId))
        {
            var node = new MenuNode { MenuId = m.MenuId, MenuName = m.MenuName, Parent = parent };
            foreach (var child in BuildTree(all, node)) node.SubItems.Add(child);
            list.Add(node);
        }
        return list;
    }
}
