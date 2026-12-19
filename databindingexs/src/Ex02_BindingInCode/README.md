# Ex02 在 C# 代码中创建绑定

> 对应教程：WPF 数据绑定 → 控件之间绑定（C# 代码绑定）、.net 对象与控件之间绑定

本例的 XAML 中**没有任何** `{Binding}`，所有绑定都在代码中创建，方便看清绑定的每个组成部分。

## 演示内容

| 区域 | 内容 |
|---|---|
| 1. 控件到控件 | 教程中的 `bind1`；`txtName2.SetBinding(...)` 与 `BindingOperations.SetBinding(...)` 两种方式；`ClearBinding` 移除绑定 |
| 2. .NET 对象到控件 | 教程中的 `bind3`：`Source` 设为一个普通 C# 对象，在代码中修改对象，Label 自动更新 |
| 3. 绑定到非控件 | 把 `RotateTransform.Angle`（不是控件，但是 `DependencyObject`）绑定到滑块；对象初始化器写法；`StringFormat` |
| 右侧 Inspect | 用 `BindingOperations.GetBinding` / `GetBindingExpression` 查看绑定的四个组成部分和状态 |

## 重点文件

- `MainWindow.xaml.cs` — 所有绑定代码
- `UserInfo.cs` — 作为绑定源的 .NET 对象

## 动手试试

1. 先点击 "Inspect"：此时没有绑定。点击任意一个 SetBinding 按钮后，在两个文本框中输入，内容同步；再点击 Inspect。
2. 点击 "ClearBinding"，两个文本框不再同步，但 `txtName2` 保留了当前文字。
3. 修改第二部分文本框中的名字，点击按钮。

## 要点

- `element.SetBinding(属性, binding)` 是 `FrameworkElement` 的实例方法；`BindingOperations.SetBinding(对象, 属性, binding)` 适用于任何 `DependencyObject`。
- `Binding` 只是一份"描述"，可以复用；`BindingExpression` 才是某个目标与源之间真正的连接。
- 在代码中通过 `Source` 指定源对象，相当于 XAML 中的 `ElementName` / `Source` / `RelativeSource`。
