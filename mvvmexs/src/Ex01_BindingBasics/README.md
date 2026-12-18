# Ex01 数据绑定基础

> 对应教程：WPF 数据绑定 → 对象间绑定、绑定到集合、绑定上下文对象、相对绑定

本例**故意使用代码后台**，先单独理解"绑定"本身，下一个例子再引入 ViewModel。

## 演示内容

| 选项卡 | 知识点 |
|---|---|
| 1. Element to element | `ElementName` 控件间绑定；四种 `Mode`（OneWay / TwoWay / OneTime / OneWayToSource）；`UpdateSourceTrigger`（PropertyChanged 与 TextBox 默认的 LostFocus） |
| 2. Binding in code | 用 C# 创建 `Binding`，`BindingOperations.SetBinding` / `SetBinding`；绑定到普通 .NET 对象 |
| 3. RelativeSource | `Self`、`FindAncestor`（`AncestorLevel`）、`TemplatedParent`（与 `TemplateBinding` 对比）、`PreviousData` |
| 4. DataContext | DataContext 沿逻辑树继承；`ItemsSource` + `DisplayMemberPath`；子元素覆盖 DataContext |

## 重点文件

- `MainWindow.xaml` — 所有绑定写法
- `MainWindow.xaml.cs` — 代码创建绑定；"在代码中修改属性，界面却不更新"的演示
- `Models.cs` — 没有实现 `INotifyPropertyChanged` 的普通类

## 动手试试

1. 第 1 页：拖动滑块，然后分别在每个文本框里输入数字，观察滑块何时变化（第 3 个要按 Tab 离开后才更新）。
2. 第 4 页：点击 "Change Name in C# code"，内存中的值变了，但界面不变 → 这就是 Ex02 要解决的问题。

## 要点

- 绑定的四个组成部分：**目标对象、目标属性（必须是依赖属性）、源对象、源属性路径**。
- 没有显式指定 `Source` / `ElementName` / `RelativeSource` 时，绑定使用 `DataContext`。
