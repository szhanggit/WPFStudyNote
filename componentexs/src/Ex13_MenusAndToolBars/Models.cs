namespace Ex13_MenusAndToolBars;

/// <summary>
/// The tutorial's menu record: a flat list where ParentId links a child to its parent (0 = top level).
/// </summary>
public class MenuInfo
{
    public int MenuId { get; set; }
    public string MenuName { get; set; } = "";
    public int ParentId { get; set; }
}

/// <summary>A tree node built from the flat list, used by a HierarchicalDataTemplate.</summary>
public class MenuNode
{
    public string Header { get; set; } = "";
    public int MenuId { get; set; }
    public List<MenuNode> Children { get; } = new();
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

    /// <summary>Recursively builds the nodes whose ParentId equals <paramref name="parentId"/>.</summary>
    public static List<MenuNode> BuildTree(List<MenuInfo> all, int parentId = 0)
        => all.Where(m => m.ParentId == parentId)
              .Select(m =>
              {
                  var node = new MenuNode { Header = m.MenuName, MenuId = m.MenuId };
                  node.Children.AddRange(BuildTree(all, m.MenuId));
                  return node;
              })
              .ToList();
}
