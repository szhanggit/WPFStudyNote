# Ex01 控件之间的绑定、绑定模式、UpdateSourceTrigger

> 对应教程：WPF 数据绑定 → 数据绑定介绍、对象间绑定 → 控件之间绑定

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. Control to control | 教程中的例子：`txtName2.Text` 双向绑定 `txtName1.Text`；更多纯 XAML 的控件间绑定（滑块 → 字号、复选框 → `IsEnabled`、下拉框 → 颜色，`Path` 可以多级：`SelectedItem.Content`） |
| 2. Binding modes | 同一个滑块分别用 `OneWay`、`TwoWay`、`OneTime`、`OneWayToSource` 绑定到四个文本框；默认模式说明 |
| 3. UpdateSourceTrigger | `PropertyChanged`、`LostFocus`（TextBox.Text 的默认值）、`Explicit`（手动调用 `UpdateSource()`） |

## 重点文件

- `MainWindow.xaml` — 全部绑定写法
- `MainWindow.xaml.cs` — `GetBindingExpression(...).UpdateSource()`

## 动手试试

1. 第 2 页：拖动滑块，比较四个文本框；再分别在每个文本框中输入数字，观察滑块是否跟随。
2. 第 3 页：在第二个文本框中输入后，按 Tab 离开，红色文字才更新；第三个文本框要点击按钮才更新。

## 要点

- 绑定的四个组成部分：**绑定目标对象、目标属性（必须是依赖属性）、绑定源对象、源属性路径**。
- 语法：`{Binding ElementName=源对象名, Path=源属性, Mode=模式, UpdateSourceTrigger=更新方式}`。
- 四种模式：`OneWay`（源 → 目标）、`TwoWay`（双向）、`OneTime`（只在初始化时）、`OneWayToSource`（目标 → 源）。用户可编辑的属性（如 `TextBox.Text`、`CheckBox.IsChecked`）默认双向，其余大多默认单向。
- `UpdateSourceTrigger` 决定目标 → 源的更新时机，大多数属性默认 `PropertyChanged`，`TextBox.Text` 默认 `LostFocus`。
