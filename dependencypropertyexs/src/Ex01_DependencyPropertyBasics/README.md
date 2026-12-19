# Ex01 依赖属性基础

> 对应教程：WPF 依赖属性 → 依赖属性介绍（依赖属性概念、依赖属性特点）

## 演示内容

| 选项卡 | 知识点 |
|---|---|
| 1. Multiple value providers | **支持多个提供者**：同一个 `Width` 可以来自默认值、样式 Setter、样式触发器、本地值、动画；用 `DependencyPropertyHelper.GetValueSource` 查看当前值的来源；`ClearValue` 只清除本地值；值优先级列表 |
| 2. Property value inheritance | **属性继承**：在外层 GroupBox 上设置 `FontSize`，子元素自动继承；子元素自己设置本地值后不再继承 |
| 3. Change notification and memory | **改变通知**：绑定到 Rectangle 的 `Width`，无需 `INotifyPropertyChanged`；`DependencyPropertyDescriptor.AddValueChanged` 监听；**节约内存**：新建的按钮只保存被设置过的值 |

## 重点文件

- `MainWindow.xaml` — 样式中的 Setter 和 Trigger
- `MainWindow.xaml.cs` — `GetValueSource`、`ReadLocalValue`、`ClearValue`、`BeginAnimation`、`GetLocalValueEnumerator`

## 动手试试

1. 第 1 页：鼠标悬停在探针上，来源变为 `StyleTrigger`；点击 "Set local value" 后再悬停，宽度不再变化（本地值优先于样式触发器），但背景色仍会变化。
2. 点击 "Start animation"：动画优先级最高，此时设置本地值看不到效果；停止动画后本地值才显示出来。
3. 第 2 页：拖动滑块，然后勾选复选框，点击 "Show value sources" 对比 `Inherited` 与 `Local`。

## 要点

- 依赖属性用 `public static readonly DependencyProperty XxxProperty` 声明，常见的 `Width`、`Text`、`Content`、`Margin`、`Style` 等都是依赖属性。
- 依赖属性的值由属性系统统一存储和计算，优势有：**属性继承、改变通知、支持多个提供者、节约内存**。
- 数据绑定、样式、动画的目标属性都必须是依赖属性。
