# Ex03 用辅助类遍历两棵树

> 对应教程：视觉树与逻辑树 → 遍历视觉树和逻辑树（辅助类、遍历方式）

## 演示内容

`TreeHelper.cs` 基于 `LogicalTreeHelper` 和 `VisualTreeHelper` 封装了几个常用方法：`FindVisualChild<T>`、`FindVisualChildren<T>`、`FindVisualParent<T>`、`FindLogicalParent<T>`、`FindVisualChildByName`、`VisualAncestors`、`LogicalAncestors`。

| 选项卡 | 内容 |
|---|---|
| 1. Inside templates | 找到 ListBox 模板内部的 `ScrollViewer` 并控制滚动；对比 `FindName`、按名称搜索视觉树、`Template.FindName` 查找 `PART_ContentHost` |
| 2. Find descendants | 递归找出表单中所有 `TextBox` 统一修改；统计各类型视觉元素的数量 |
| 3. Parent chains | 点击任意元素，并排显示它的视觉祖先链和逻辑祖先链；`Run` 不是 `Visual`，`VisualTreeHelper.GetParent` 会抛出异常 |

## 重点文件

- `TreeHelper.cs` — 可复用的遍历方法
- `MainWindow.xaml.cs` — 各种用法

## 动手试试

1. 第 1 页点击 "Compare FindName…"：`FindName` 返回 `null`，后两种方式能找到。
2. 第 3 页分别点击按钮、复选框、粗体文字，比较两条祖先链：视觉链包含 `Border`、`ContentPresenter` 等模板元素，逻辑链只有你在 XAML 中写的元素。
3. 点击最下面的按钮，查看 `Run` 的异常信息。

## 要点

- 逻辑树的子节点可以是任意对象（如字符串），遍历时要做类型检查；`VisualTreeHelper` 只能用于 `Visual` / `Visual3D`。
- 模板内部的元素不在窗口的名称范围内，`FindName` 找不到，需要遍历视觉树或使用 `Template.FindName`。
- `ContentElement`（如 `Run`、`Paragraph`）可以显示在界面上，但不在视觉树中，只在逻辑树中。
