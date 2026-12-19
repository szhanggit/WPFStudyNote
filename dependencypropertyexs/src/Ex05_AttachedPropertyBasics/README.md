# Ex05 附加属性基础

> 对应教程：WPF 依赖属性 → 附加属性（附加属性介绍、附加属性定义）

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. Built-in attached properties | `Grid.Row` / `Grid.Column`、`DockPanel.Dock`、`Canvas.Left` / `Canvas.Top`；在代码中用 `Grid.SetRow` / `Grid.GetRow` 读写；它本质上就是 `SetValue(Grid.RowProperty, …)` |
| 2. Custom: RemarkHelper.Description | 教程中的 `RemarkHelper`：用 `RegisterAttached` 注册，提供静态 `GetDescription` / `SetDescription`；Label、Button、TextBox、CheckBox、Ellipse 都可以设置；绑定路径要加括号 `Path=(local:RemarkHelper.Description)` |
| 3. 自定义面板 | 扩展：编写 `CirclePanel`，子元素通过附加属性 `CirclePanel.Angle` 告诉面板自己的位置——这正是 `Grid.Row` 的工作原理 |

## 重点文件

- `RemarkHelper.cs` — 定义附加属性的步骤
- `CirclePanel.cs` — 面板如何读取子元素上的附加属性；`AffectsParentArrange`
- `MainWindow.xaml` — XAML 中设置与绑定附加属性

## 动手试试

1. 第 1 页反复点击按钮，"Move me" 在网格中移动。
2. 第 2 页把鼠标悬停在各个控件上看 ToolTip；点击 "List all descriptions"。
3. 第 3 页拖动滑块，红色元素沿圆周移动。

## 要点

- 附加属性是特殊的依赖属性：**对象本身没有这个属性，在某些上下文中需要时被"附加"上去**。
- 定义步骤：
  1. 用 `public static readonly DependencyProperty` 声明；
  2. 用 `DependencyProperty.RegisterAttached` 注册（可以提供属性变化回调）；
  3. 提供静态 `GetXxx` / `SetXxx` 方法（不是 CLR 包装属性），内部调用 `GetValue` / `SetValue`。
- 值存储在设置它的那个对象上，由定义它的类（如 Grid、面板、辅助类）读取并使用。
