# Ex02 控件的树结构

> 对应教程：视觉树与逻辑树 → 控件的树结构（控件的逻辑树、控件的视觉树）

## 演示内容

- 从下拉框中选择一种控件（Button、TextBox、CheckBox、ListBox、ComboBox、ScrollViewer、GroupBox……），程序在代码中创建它。
- 中间显示该控件的**逻辑树**，右边显示它的**视觉树**（也就是控件模板展开后的结构）。
- 在视觉树中选中一个节点，左边对应的元素会被高亮（用 Adorner 绘制在 AdornerLayer 上）。

## 重点文件

- `MainWindow.xaml.cs` — 创建控件、在 `Loaded` 后遍历两棵树、高亮选中的元素
- `HighlightAdorner.cs` — 一个简单的装饰器

## 动手试试

1. 选择 Button：视觉树是 `Button → Border → ContentPresenter → TextBlock`。
2. 选择 TextBox：找到名为 `PART_ContentHost` 的 `ScrollViewer`，以及 `ScrollContentPresenter`。
3. 选择 ListBox：`Border → ScrollViewer → … → ItemsPresenter → VirtualizingStackPanel → ListBoxItem …`，每个项也有自己的模板；同时可以看到 `ScrollBar`。
4. 选择 ComboBox 或 Slider，点击视觉树中的不同节点，观察高亮的位置。

## 要点

- 只有继承自 `Visual` / `Visual3D` 的元素才能出现在视觉树中。
- 视觉树中常见的元素：
  - `ContentPresenter`：在内容控件的模板中呈现 `Content`；
  - `ScrollViewer` / `ScrollContentPresenter`：可滚动区域及其内容的呈现者；
  - `ScrollBar`：滚动条；
  - `AdornerLayer`：呈现装饰器的图面；
  - `ItemsPresenter`：条目控件中放置项的位置。
- 名称以 `PART_` 开头的元素是控件代码依赖的部件，自定义控件模板时必须保留（见 `templateexs`）。
- 修改控件模板之前，先像这样查看控件的视觉树，是了解控件组成的最好办法。
