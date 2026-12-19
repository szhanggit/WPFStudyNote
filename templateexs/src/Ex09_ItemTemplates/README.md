# Ex09 项模板：ListBox 与 ListView

> 对应教程：数据模板 → 项模板（ListBox 的项模板、ListView 的项模板）

## 演示内容

- 教程中的三个项模板，数据为教程中的 `DepartmentInfo`（院系）：
  - `lbitemDTemplate01`：带边框的名称，`DataTrigger` 让 Computer Science、Art、History 显示不同颜色；
  - `lbitemDTemplate02`：编号、名称、代码三列；
  - `lvitemDTemplate03`：带标签的小卡片，放在 `WrapPanel` 中排列的 ListView 里。
- **隐式数据模板**：只设置 `DataType`、不设置 `x:Key`，窗口中所有没有显式模板的 `DepartmentInfo`（如右上角的 ComboBox）都自动使用它（名称 + 人数条形图）。
- `DisplayMemberPath`：只显示一个属性的快捷方式。
- 运行时切换模板，以及清空 `ItemTemplate` 后回落到隐式模板。
- 显示选中项：`SelectedItem` 是数据对象本身，与外观无关。

## 重点文件

- `MainWindow.xaml` — 全部数据模板
- `Models/DepartmentInfo.cs` — 院系模型和示例数据
- `Models/Scale.cs` — 计算条形宽度的转换器
- `MainWindow.xaml.cs` — 切换模板、显示选中项

## 要点

- 项模板（`ItemTemplate`）是应用到列表控件每一项的 `DataTemplate`。
- 列表的每一项都由一个项容器（`ListBoxItem`、`ListViewItem`……）包装，项容器是内容控件，`ItemTemplate` 就成为它的 `ContentTemplate`。
- 使用步骤：在资源中创建数据模板并设置 `x:Key` → 设置列表控件的 `ItemTemplate`。
- 模板查找顺序：显式的 `ItemTemplate` → `ItemTemplateSelector`（见 Ex13）→ 按数据类型查找隐式模板 → 调用 `ToString()`。
