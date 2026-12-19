# Ex11 ComboBox、ListBox、ListView

> 对应教程：WPF 条目控件 → ComboBox 下拉框、ListBox 列表框、ListView 列表项控件

## 演示内容

| 选项卡 | 内容 |
|---|---|
| ComboBox | 教程中的 XAML 项（`ComboBoxItem`），用 `SelectedIndex`、`SelectedItem` 选择，`IsDropDownOpen` 打开下拉；可编辑下拉框（`IsEditable`、自动完成）；教程中的班级列表：`ItemsSource` + `DisplayMemberPath="ClassName"` + `SelectedValuePath="ClassId"`，读取 `SelectedItem` / `SelectedValue`，设置 `SelectedValue = 7`；去掉 `DisplayMemberPath` 后显示 `ToString()` |
| ListBox | 教程中的 `Items.Add` / `Insert` / `Remove` / `Clear`，`SelectionMode="Extended"`，读取 `SelectedItems`；左右移动选项（"信息配置"场景）；设置了 `ItemsSource` 后再用 `Items.Add` 会抛出异常 |
| ListView + GridView | 教程中的学生列表：`ItemsSource="{Binding}"` + 设置 `DataContext`；`DisplayMemberBinding`、`CellTemplate`、`HeaderTemplate`；点击列头排序 |

## 重点文件

- `Models.cs` — 教程中的 `ClassInfo`、`StudentInfo` 和示例数据
- `MainWindow.xaml`
- `MainWindow.xaml.cs`

## 要点

- `ComboBox`、`ListBox` 都继承自 `Selector` → `ItemsControl`；项容器分别是 `ComboBoxItem`、`ListBoxItem`（都是 `ContentControl`）。
- 常用属性：`Items`、`ItemsSource`、`SelectedIndex`、`SelectedItem`、`SelectedValue`、`SelectedValuePath`、`DisplayMemberPath`；事件：`SelectionChanged`。
- 在 XAML 中写的项，`SelectedItem` 是 `ComboBoxItem` / `ListBoxItem` 本身；通过 `ItemsSource` 绑定的项，`SelectedItem` 是数据对象。
- `Items` 与 `ItemsSource` 二选一：设置了 `ItemsSource` 后应修改数据集合（`ObservableCollection<T>` 会自动通知界面）。
- `ListView` 继承自 `ListBox`，`View` 设为 `GridView` 时以列的形式显示数据。
