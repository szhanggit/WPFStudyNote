# Ex05 多层样式：BasedOn 与属性值继承

> 对应教程：WPF 资源与样式 → WPF 样式（多层样式）

本例全部用 XAML 完成，代码后台为空。

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. BasedOn | 教程中的 `baseBtnStyle` → `confirmBtnStyle` / `cancelBtnStyle`；第三层 `dangerBtnStyle` 基于 `cancelBtnStyle` 并覆盖部分设置 |
| 2. BasedOn an implicit style | 设置了 `Style` 的控件不再使用隐式样式；用 `BasedOn="{StaticResource {x:Type Button}}"` 在隐式样式的基础上扩展 |
| 3. Value inheritance | 给容器设置样式，字体、`Foreground`、`IsEnabled` 等可继承属性自动传递给所有子元素 |

## 重点文件

- `MainWindow.xaml`

## 要点

- 每个元素同一时间只能使用一个样式，但由于**样式继承**（`BasedOn`）和**属性值继承**，这个限制实际上并不存在。
- `BasedOn` 的子样式继承父样式的所有 Setter，可以添加新的 Setter，也可以覆盖同名属性。
- 隐式样式的 key 就是类型本身，所以基于它扩展要写 `BasedOn="{StaticResource {x:Type Button}}"`。
- 为一组控件使用相同字体时，把它们放进一个面板，设置面板的样式即可。具有属性值继承特性的属性包括 `IsEnabled`、`IsVisible`、`Foreground` 以及所有字体属性。
