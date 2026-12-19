# Ex10 单元格模板

> 对应教程：数据模板 → 单元格模板

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. GridViewColumn.CellTemplate | 教程中的例子：列头放"全选"复选框，每行的复选框 `OneWay` 绑定到它，`Tag` 存放学号；教程中绿色圆角边框的姓名列；进度条显示成绩；单元格中放 TextBox 直接编辑。"Get checked students" 遍历视觉树读取勾选结果 |
| 2. Check-all bound to the data | 改进做法：复选框 `TwoWay` 绑定到 `Student.IsChecked`，全选时修改数据，读取结果只需查询数据 |
| 3. DataGridTemplateColumn | `CellTemplate`（显示）与 `CellEditingTemplate`（编辑）：生日用 `DatePicker` 编辑，成绩用 `Slider` 编辑；不及格的成绩条显示红色 |

## 重点文件

- `MainWindow.xaml` — 各种单元格模板
- `Student.cs` — 实现 `INotifyPropertyChanged` 的学生模型
- `MainWindow.xaml.cs` — 两种读取勾选结果的方法、`PassConverter`

## 要点

- ListView 的 `GridView` 中，每列可以用 `DisplayMemberBinding`（纯文本）或 `CellTemplate`（任意内容）；两者同时设置时 `DisplayMemberBinding` 优先。
- 单元格模板也是 `DataTemplate`，其中的 `{Binding}` 指向这一行的数据对象。
- 教程中的"全选"做法简单，但勾选状态只存在于界面上；开启虚拟化后，滚出视图的行没有复选框，遍历视觉树会漏掉。把状态放进数据（第 2 页）更可靠。
- DataGrid 中使用 `DataGridTemplateColumn`，可分别指定显示模板和编辑模板。
