# Ex12 DataGrid 数据表格

> 对应教程：WPF 条目控件 → DataGrid 数据表格

## 演示内容

- **各种列类型**（`AutoGenerateColumns="False"`，所有列手动声明）：
  - `DataGridTextColumn`：带 `ElementStyle`（显示时居中）和 `EditingElementStyle`（编辑时黄底红字）；
  - `DataGridComboBoxColumn`：绑定字符串列表（`SelectedItemBinding`）；教程中的班级列表（`DisplayMemberPath="ClassName"`、`SelectedValuePath="ClassId"`、`SelectedValueBinding`）；枚举；
  - `DataGridCheckBoxColumn`；
  - `DataGridTemplateColumn`：显示时 TextBlock、编辑时 DatePicker（`CellTemplate` / `CellEditingTemplate`）；
  - `DataGridHyperlinkColumn`：点击后用浏览器打开；
  - 教程中的"操作"列：按钮的 `Tag` 绑定学生编号，点击"修改"打开编辑对话框；"删除"按钮的 `Tag` 绑定整行数据。
- **表格属性**：`CanUserAddRows`、`CanUserDeleteRows`、`CanUserSortColumns`、`CanUserReorderColumns`、`IsReadOnly`、`AlternationCount` + `AlternatingRowBackground`、`GridLinesVisibility`、`SelectionUnit`、`HeadersVisibility`、`RowHeight`、`ColumnHeaderHeight`。
- **样式**：`ColumnHeaderStyle`（蓝底白字列头）；`RowStyle` 中用 DataTrigger 把"未在读"学生显示为灰色斜体。
- **事件**：`SelectionChanged`、`BeginningEdit`、`CellEditEnding`（姓名为空时取消提交）。
- **代码修改数据**：`ObservableCollection` 添加行；`INotifyPropertyChanged` 让代码中改名后单元格立即更新。

## 重点文件

- `Models.cs` — `StudentInfo`（实现 `INotifyPropertyChanged`）、`ClassInfo`、示例数据
- `MainWindow.xaml` — 所有列与样式
- `MainWindow.xaml.cs` — 事件处理、操作列按钮
- `EditStudentWindow.xaml(.cs)` — 编辑对话框（`ShowDialog`、`DialogResult`）

## 要点

- `DataGrid` 用于显示和编辑表格数据，数据源设置到 `ItemsSource`。
- 自动生成列（`AutoGenerateColumns="True"`，默认）方便但不够灵活，实际项目中一般手动定义列。
- 下拉列的 `ItemsSource` 不在行的数据上下文中，所以要用静态资源或 `x:Static` 指定，不能直接 `{Binding}` 到窗口的 DataContext。
- `AlternatingRowBackground` 需要 `AlternationCount` ≥ 2 才生效。
