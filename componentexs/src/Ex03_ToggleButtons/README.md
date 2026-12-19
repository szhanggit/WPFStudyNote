# Ex03 RadioButton、CheckBox、ToggleButton

> 对应教程：WPF 控件 → RadioButton 单选按钮、CheckBox 复选框

## 演示内容

- **RadioButton**
  - 教程中的性别单选（`GroupName="sex"`，在 `Checked` 中通过 `Content` 取得选择）；
  - 第二组（年级）互不影响；
  - 不写 `GroupName` 时，同一父面板内的按钮自动成为一组。
- **ToggleButton**：B / I / U 三个切换按钮控制示例文字的粗体、斜体、下划线（`DataTrigger` 绑定 `IsChecked`）。
- **CheckBox**
  - 教程中的课程多选：`IsThreeState="True"`，在 `Click` 中分别维护"已选"与"不确定"两个列表；
  - `Checked` / `Unchecked` 事件日志；
  - 带"不确定"状态的全选复选框。

## 重点文件

- `MainWindow.xaml`
- `MainWindow.xaml.cs`

## 要点

- `RadioButton`、`CheckBox` 都继承自 `ToggleButton`（→ `ButtonBase` → `ContentControl`）。
- 单选按钮：同一组互斥，不同组不互斥。常用属性 `Content`、`GroupName`、`IsChecked`、`Command`；常用事件 `Checked`，需要处理取消选中时才用 `Unchecked`。
- 复选框：一组选项中可选多个。`IsChecked` 是 `bool?`：`true` 选中、`false` 未选中、`null` 不确定；`IsThreeState="True"` 时用户点击可以进入不确定状态。
- 三态复选框用 `Click` 事件处理比较方便，因为 `Checked` / `Unchecked` 不会在进入"不确定"状态时触发（那时触发的是 `Indeterminate` 事件）。
