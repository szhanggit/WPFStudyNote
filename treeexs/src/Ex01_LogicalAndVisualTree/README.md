# Ex01 逻辑树与视觉树

> 对应教程：视觉树与逻辑树 → 两棵树介绍、遍历视觉树和逻辑树

## 演示内容

- 左边是一小块示例界面（Label、TextBox、CheckBox、Button）。
- 点击 "Logical tree" / "Visual tree"，在右边的 TreeView 中打印两棵树（教程中的 `PrintLogcTree` / `PrintVisualTree`）。
- 勾选 "Start from the Window" 可以打印整个窗口的树。
- 启动后顶部的说明文字对比了**构造函数中**和 **ContentRendered 之后**按钮的视觉子元素数量。

## 重点文件

- `MainWindow.xaml.cs` — 两个递归遍历方法、构造函数中的对比

## 动手试试

1. 先看逻辑树：节点很少，几乎和 XAML 一一对应；Label 的内容 "Name:" 作为字符串出现。
2. 再看视觉树：一个 `TextBox` 展开后包含 `Border`、`ScrollViewer`、`ScrollContentPresenter`、`TextBoxView` 等内部元素。
3. 比较两棵树的节点数量。

## 要点

- **逻辑树**：UI 的核心结构，与 XAML 中定义的元素基本一致，构造函数中就已存在。WPF 用它来处理依赖属性值继承、资源查找、`DataContext` 继承等。
- **视觉树**：屏幕上真正渲染的所有元素，是逻辑树的展开（每个控件被分解为模板中的视觉元素）。用于渲染、路由事件、命中测试等。
- 视觉树要经过至少一次布局才能形成，所以**不能在构造函数中遍历**，通常在 `Loaded` 或 `ContentRendered` 之后进行。
- 辅助类：`LogicalTreeHelper`（子节点可以是任意对象，遍历时要做类型检查）、`VisualTreeHelper`（只处理 `Visual` / `Visual3D`）。
