# Ex08 GroupBox、Expander、TabControl

> 对应教程：WPF 布局控件 → GroupBox 容器、Expander 折叠容器、TabControl 选项卡页面

## 演示内容

- **GroupBox**：教程中的"基础资料管理"分组（`Header` 是一个包含图形和 Label 的对象，内容是放了多个按钮的 StackPanel）；字符串标题。
- **Expander**：
  - 教程中的"系统管理"（`ExpandDirection`、`IsExpanded`）；
  - `Expanded` / `Collapsed` 事件；
  - 手风琴效果：同时只展开一个；
  - 向右展开。
- **TabControl**：
  - 教程中的"用户管理 / 角色管理 / 菜单管理"三个页面；
  - 切换 `TabStripPlacement`；
  - 用 `SelectedItem`、`SelectedIndex` 选中页面；
  - 动态添加可关闭的页面；
  - `SelectionChanged` 中显示 `SelectedIndex`、`SelectedItem`、`SelectedContent`。

## 重点文件

- `MainWindow.xaml`
- `MainWindow.xaml.cs`

## 要点

- `GroupBox`、`Expander`、`TabItem` 都继承自 `HeaderedContentControl`（带标题的内容控件），只能有一个直接内容，要放多个控件就用布局面板包起来。
- 它们的外观都可以通过控件模板重写（见 templateexs Ex04），标题外观可用 `HeaderTemplate` 定制（见 templateexs Ex08）。
- `TabControl` 继承自 `Selector`，其中的项是 `TabItem`。常用属性：`TabStripPlacement`、`SelectedItem`、`SelectedIndex`、`SelectedContent`。
- `SelectionChanged` 是冒泡路由事件，页面里的 ComboBox、ListBox 的选择变化也会传到 TabControl，需要用 `e.OriginalSource` 区分。
