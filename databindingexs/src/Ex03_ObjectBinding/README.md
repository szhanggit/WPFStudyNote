# Ex03 绑定 .NET 对象与 DataContext

> 对应教程：WPF 数据绑定 → .net 对象与控件之间绑定、绑定上下文对象

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. INotifyPropertyChanged | 普通类与实现了 `INotifyPropertyChanged` 的类并排对比：在代码中修改属性，只有后者的界面刷新；普通类在"目标 → 源"方向仍然有效（通过绑定写入的值，WPF 会借助 `PropertyDescriptor` 通知同一属性上的其他绑定） |
| 2. DataContext lookup | 外层 Border 和内层 Border 各有自己的 `DataContext`；没有显式源的绑定沿逻辑树向上查找最近的非空 `DataContext`；把内层设为 `null` 后回退到外层 |
| 3. Source in XAML | `Source={StaticResource ...}`（在资源中创建的对象）、`Source={x:Static ...}`（静态属性）、用属性元素语法在 XAML 中设置 `DataContext` |

## 重点文件

- `Models.cs` — `PlainStudent`、`NotifyingStudent`、静态类 `AppInfo`
- `MainWindow.xaml.cs` — 在代码中设置 `DataContext`、修改对象

## 动手试试

1. 第 1 页：分别点击两边的 "Age + 1 in C#"：左边的年龄不变，点击 "Show the real values in memory" 可以看到对象中的值确实变了；右边立即刷新。
2. 第 1 页：在左侧文本框中改名字，上方的名字也会变化——这是通过绑定写入的，WPF 能感知；但在代码中直接赋值就感知不到。
3. 第 2 页：点击 "innerBorder.DataContext = null"，内层的文字变成学生 A。

## 要点

- 绑定 .NET 对象时，源对象要实现 `INotifyPropertyChanged`，界面才能感知代码中的修改（依赖属性自带通知，普通属性没有）。
- `DataContext` 让一组元素共享同一个数据源，避免在每个绑定上重复写 `Source`。
- 查找顺序：**当前元素的 DataContext → 父级 DataContext → … → Window / Page / UserControl 的 DataContext**。
