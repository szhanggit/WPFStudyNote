# Ex14 TreeView 树形控件

> 对应教程：WPF 条目控件 → TreeView 树控件

## 演示内容

| 列 | 内容 |
|---|---|
| 1. TreeViewItems in XAML | 直接在 XAML 中嵌套 `TreeViewItem`；`IsExpanded`；标题可以是任意内容（图形、复选框）；`SelectedItemChanged` 中 `SelectedItem` 是 `TreeViewItem` 本身，计算层级 |
| 2. Created in code | 教程中的方法：从扁平的菜单列表（`ParentId` 关联父级）**递归**创建 `TreeViewItem`，顶级加到 `TreeView.Items`，子级加到父项的 `Items`；动态添加、删除节点；全部展开 / 折叠 |
| 3. HierarchicalDataTemplate | 把列表递归转为 `MenuNode` 树后设置 `ItemsSource`；`HierarchicalDataTemplate.ItemsSource` 指定子节点集合；`ItemContainerStyle` 把 `IsExpanded` / `IsSelected` 双向绑定到数据，从而在代码中通过修改数据来查找、展开、选中节点；向 `ObservableCollection` 添加节点后树自动更新 |

## 重点文件

- `Models.cs` — `MenuInfo`、`MenuNode`（实现 `INotifyPropertyChanged`）、递归建树
- `MainWindow.xaml`
- `MainWindow.xaml.cs`

## 要点

- `TreeView` 继承自 `ItemsControl`，项容器是 `TreeViewItem`（`HeaderedItemsControl`：一个标题 + 多个子项）。
- 树的数据通常来自数据库中的扁平表（编号、名称、父编号），要用递归把它转为树。
- 绑定数据时用 `HierarchicalDataTemplate`，此时 `SelectedItem` 是数据对象。
- `TreeView.SelectedItem` 是只读的，要在代码中选中节点，可以设置 `TreeViewItem.IsSelected`，或像本例一样绑定到数据的 `IsSelected` 属性。
