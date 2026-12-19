# Ex04 样式基础

> 对应教程：WPF 资源与样式 → WPF 样式（样式介绍与定义、样式应用方式、样式嵌套）

本例全部用 XAML 完成，代码后台为空。

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. Keyed styles | 教程中的 `btnStyle`（不指定 `TargetType`，属性写成 `Control.Foreground`）；指定 `TargetType` 的样式；一个样式用于不同类型的控件；本地值优先于样式 |
| 2. Implicit styles | 只指定 `TargetType`、不写 `x:Key` 的样式自动应用到范围内所有该类型控件；`Style="{x:Null}"` 取消应用；隐式样式只匹配确切的类型 |
| 3. Nested setters | 用 `<Setter.Value>` 设置渐变画刷、阴影效果等复杂值 |

## 重点文件

- `MainWindow.xaml` — 所有样式定义在 `Window.Resources`、`Grid.Resources`、`StackPanel.Resources` 中

## 要点

- 样式（Style）是可应用于元素的**属性值集合**，用来组织和重用格式设置，避免在每个控件上重复写外边距、颜色、字体等属性。
- 样式的应用方式：
  1. 定义了 `x:Key` 的样式，通过 `Style="{StaticResource key}"` 显式应用；
  2. 只指定 `TargetType` 的样式自动应用；不想应用的控件设置 `Style="{x:Null}"`。
- 不指定 `TargetType` 时，`Setter.Property` 要带上类名前缀（如 `Control.Background`）。
- 不能用简单字符串表示的值（渐变背景、`Template`、`ContentTemplate`……）用嵌套元素 `<Setter.Value>` 设置。
- 样式只能设置依赖属性；控件上直接设置的本地值优先于样式。
