# Ex04 绑定到集合

> 对应教程：WPF 数据绑定 → 绑定到集合（绑定 ItemsSource 属性、绑定上下文对象）

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. List vs ObservableCollection | `ItemsSource="{Binding Path=ClassList}"`；同样的增删操作，`List<T>` 界面不变（需要手动 `Refresh()`），`ObservableCollection<T>` 自动更新 |
| 2. ItemsSource={Binding} + DataContext | 教程中的写法 `lbList3.DataContext = classList`；不设置 `DisplayMemberPath` 时显示 `ToString()`；`DisplayMemberPath`；`SelectedValuePath` / `SelectedValue` |
| 3. Master / detail | 主从界面：`IsSynchronizedWithCurrentItem` + 斜杠路径 `{Binding /ClassName}` 跟随当前项；或用 `ElementName` 绑定 `SelectedItem`；在代码中通过 `ICollectionView` 移动当前项 |

## 重点文件

- `MainWindow.xaml` — `ItemsSource`、`DisplayMemberPath`、`SelectedValuePath`、`/` 路径
- `MainWindow.xaml.cs` — 两种集合；`CollectionViewSource.GetDefaultView`
- `Models.cs` — `ClassInfo` 及测试数据

## 动手试试

1. 第 1 页：在左右两边各点几次 "Add"，左边没有变化；点击左边的 "Items.Refresh()" 后才出现。
2. 第 2 页：在下拉框中选择不同的班级，`SelectedValue` 显示的是班级编号。
3. 第 3 页：点击列表或下方的上一个 / 下一个按钮，右侧详情跟随。

## 要点

- 所有条目控件（`ItemsControl`）都有 `ItemsSource` 属性，类型是 `IEnumerable`，几乎任何集合都可以作为源。
- 普通 .NET 集合不会通知界面增删变化；要让界面与集合同步，源集合需要实现 `INotifyCollectionChanged`，通常直接使用 `ObservableCollection<T>`（它同时实现了 `INotifyPropertyChanged` 和 `INotifyCollectionChanged`）。
- 常用标记：`ItemsSource`（数据源）、`DisplayMemberPath`（显示哪个属性）、`ItemTemplate`（以什么格式显示，见 Ex05）、`DataContext`（共享数据源）。
- `ItemsSource="{Binding}"` 表示直接使用控件自己的 `DataContext` 作为数据源。
