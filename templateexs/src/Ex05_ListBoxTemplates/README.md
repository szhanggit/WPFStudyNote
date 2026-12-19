# Ex05 ListBox 的控件模板和项的控件模板

> 对应教程：控件模板 → ListBox 的控件模板和项的控件模板

## 演示内容

- 左：默认 ListBox，用于对比。
- 中：教程中的 ListBox 模板（圆角边框 + `ScrollViewer` + `ItemsPresenter`）和 ListBoxItem 模板（悬停、选中且有焦点、选中但无焦点、禁用四种状态）。
- 右（扩展）：用 ListBoxItem 模板把多选列表做成"标签"样式，配合 `WrapPanel` 面板横向换行排列。
- 底部 `IsEnabled` 复选框：查看禁用状态的触发器。

## 重点文件

- `MainWindow.xaml` — `myListBox`、`myListBoxItem`、`chipItem` 三个样式
- `MainWindow.xaml.cs` — 列表数据

## 要点

- 列表控件的模板中用 **`ItemsPresenter`** 作为子项的占位符（内容控件用 `ContentPresenter`）。
- 列表控件为每一项自动生成一个**项容器**（ListBox → `ListBoxItem`，ComboBox → `ComboBoxItem`……），项容器本身是 `ContentControl`。
- 项容器的外观通过 **`ItemContainerStyle`** 设置，在样式中修改其 `Template`。
- `Selector.IsSelectionActive` 表示列表是否拥有键盘焦点，可以用来区分"选中且激活"和"选中但未激活"。
- 区分三种设置：`Template`（列表本身外观）、`ItemContainerStyle`（每一项的容器外观）、`ItemTemplate`（每一项数据的外观，见 Ex09）。
