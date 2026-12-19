using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace Ex14_TreeView;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<MenuNode> _tree;
    private int _added;

    public MainWindow()
    {
        InitializeComponent();
        var menus = SampleMenus.GetMenuList();

        // 2. The tutorial's approach: add TreeViewItems recursively.
        LoadTreeViewItems(menus, null, 0);

        // 3. Build node objects and bind.
        _tree = SampleMenus.BuildTree(menus);
        tvData.ItemsSource = _tree;
    }

    // ---------- 1. static ----------
    private void TvStatic_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        // With items written in XAML, SelectedItem is the TreeViewItem itself.
        var item = e.NewValue as TreeViewItem;
        txtStatic.Text = $"SelectedItem: {e.NewValue?.GetType().Name}\nHeader: {item?.Header}\nLevel: {Level(item)}";
    }

    private static int Level(TreeViewItem? item)
    {
        int level = 0;
        for (var p = item?.Parent as TreeViewItem; p is not null; p = p.Parent as TreeViewItem) level++;
        return level;
    }

    // ---------- 2. code ----------
    private void LoadTreeViewItems(List<MenuInfo> all, TreeViewItem? parent, int parentId)
    {
        foreach (var m in all.Where(x => x.ParentId == parentId))
        {
            var item = new TreeViewItem { Header = m.MenuName, Tag = m.MenuId };
            if (parent is null) tvMenus.Items.Add(item); // top level → the TreeView
            else parent.Items.Add(item);                  // child → its parent item
            LoadTreeViewItems(all, item, m.MenuId);
        }
    }

    private void TvMenus_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (e.NewValue is TreeViewItem item)
            txtCode.Text = $"Header = {item.Header}, Tag (MenuId) = {item.Tag ?? "-"}, children = {item.Items.Count}";
    }

    private void AddChild_Click(object sender, RoutedEventArgs e)
    {
        var newItem = new TreeViewItem { Header = $"{txtNewName.Text} {++_added}" };
        if (tvMenus.SelectedItem is TreeViewItem selected)
        {
            selected.Items.Add(newItem);
            selected.IsExpanded = true;
        }
        else tvMenus.Items.Add(newItem); // nothing selected → add at top level
        newItem.IsSelected = true;
    }

    private void Remove_Click(object sender, RoutedEventArgs e)
    {
        if (tvMenus.SelectedItem is not TreeViewItem selected) return;
        if (selected.Parent is TreeViewItem parent) parent.Items.Remove(selected);
        else tvMenus.Items.Remove(selected);
    }

    private void ExpandAll_Click(object sender, RoutedEventArgs e) => SetExpanded(tvMenus.Items, true);
    private void CollapseAll_Click(object sender, RoutedEventArgs e) => SetExpanded(tvMenus.Items, false);

    private static void SetExpanded(ItemCollection items, bool expanded)
    {
        foreach (TreeViewItem item in items)
        {
            item.IsExpanded = expanded;
            SetExpanded(item.Items, expanded);
        }
    }

    // ---------- 3. data ----------
    private void TvData_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        // With ItemsSource, SelectedItem is the DATA object (MenuNode), not a TreeViewItem.
        if (e.NewValue is MenuNode node)
        {
            var path = new List<string>();
            for (var n = node; n is not null; n = n.Parent) path.Insert(0, n.MenuName);
            txtData.Text = $"SelectedItem: MenuNode {node.MenuId}\nPath: {string.Join(" > ", path)}";
        }
    }

    private void Find_Click(object sender, RoutedEventArgs e)
    {
        // Select a node by changing DATA: IsExpanded on the ancestors, IsSelected on the node.
        var node = Flatten(_tree).FirstOrDefault(n => n.MenuName.Contains(txtFind.Text, StringComparison.OrdinalIgnoreCase));
        if (node is null)
        {
            txtData.Text = $"\"{txtFind.Text}\" not found";
            return;
        }
        for (var p = node.Parent; p is not null; p = p.Parent) p.IsExpanded = true;
        node.IsSelected = true;
    }

    private void AddData_Click(object sender, RoutedEventArgs e)
    {
        var parent = tvData.SelectedItem as MenuNode;
        var node = new MenuNode { MenuId = 100 + ++_added, MenuName = $"Data node {_added}", Parent = parent };
        (parent?.SubItems ?? _tree).Add(node); // ObservableCollection → the tree updates by itself
        if (parent is not null) parent.IsExpanded = true;
    }

    private static IEnumerable<MenuNode> Flatten(IEnumerable<MenuNode> nodes)
        => nodes.SelectMany(n => new[] { n }.Concat(Flatten(n.SubItems)));
}
