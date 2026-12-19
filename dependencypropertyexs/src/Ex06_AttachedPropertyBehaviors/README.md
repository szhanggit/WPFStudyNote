# Ex06 用附加属性添加行为

> 对应教程：WPF 依赖属性 → 附加属性（应用：PasswordBox 的密码绑定——Password 不是依赖属性，通过附加属性 + 行为实现）

## 演示内容

| 区域 | 附加属性 | 内容 |
|---|---|---|
| 1 | `PasswordBoxHelper.Password` | 教程提到的应用：让 `PasswordBox` 的密码可以绑定到 ViewModel；双向同步，并防止两个方向互相触发 |
| 2 | `TextBoxHelper.Placeholder` | 文本框为空时显示灰色提示文字（用 Adorner 绘制） |
| 2 | `TextBoxHelper.SelectAllOnFocus` | 获得焦点时全选文本 |
| 3 | `ThemeHelper.Accent` | 可继承的附加属性（`FrameworkPropertyMetadataOptions.Inherits`）：只在外层设置一次，内部所有元素都能读到 |

## 重点文件

- `Helpers/PasswordBoxHelper.cs` — 属性变化回调中订阅 `PasswordChanged`；`IsUpdating` 标志防止循环
- `Helpers/TextBoxHelper.cs` — 两个行为；占位文字的 Adorner
- `Helpers/ThemeHelper.cs` — 可继承的附加属性
- `LoginViewModel.cs` — 接收密码的 ViewModel

## 动手试试

1. 在密码框中输入，下方立即显示 ViewModel 中的值和密码强度；点击 "Clear password…" 从 ViewModel 端清空密码框。
2. 点击前两个空文本框，输入文字后提示文字消失。
3. 点击第三个文本框，文本被全选；第四个文本框是普通行为。
4. 点击右侧的颜色按钮，所有使用 Accent 的元素一起变色。

## 要点

- "行为"的本质：**附加属性 + 在属性变化回调中订阅元素的事件**。一个附加属性就能给任何现有控件添加功能，而不必继承控件。
- `PasswordBox.Password` 故意不设计成依赖属性，以免密码明文留在属性系统中。用附加属性绑定会失去这层保护，实际项目中要权衡。
- 注册时加上 `Inherits` 选项，附加属性就像 `FontSize` 一样沿逻辑树向下继承。
- 更完整的"行为"框架是 Microsoft.Xaml.Behaviors.Wpf 中的 `Behavior<T>`（见 `commandexs` 的 Ex06 和 `mvvmexs` 的 Ex05）。
