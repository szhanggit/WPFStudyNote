# Ex02 TextBox、PasswordBox、TextBlock

> 对应教程：WPF 控件 → TextBox 文本框、PasswordBox 密码框、TextBlock 文本块

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. TextBox | 教程中的 `TextChanged` 例子（用户名不足 6 位时提示）；`MaxLength`、`IsReadOnly`、`CharacterCasing`、`TextAlignment`、多行（`AcceptsReturn`）、拼写检查；在代码中选择、插入、追加、撤销、清空文本，实时显示 `CaretIndex` / `SelectionStart` / `SelectedText` |
| 2. PasswordBox | `Password`、`PasswordChar`、`MaxLength`；`PasswordChanged` 中计算密码强度；为什么 `Password` 不能直接绑定 |
| 3. TextBlock | 教程中的三种 `Inlines.Add` 方式（字符串、`Run`、控件）；`Bold`、`Italic`、`Run`、`Hyperlink`、上下标、`Span`、`LineBreak`；`TextTrimming` 与 `TextWrapping` |

## 重点文件

- `MainWindow.xaml`
- `MainWindow.xaml.cs` — 各事件处理

## 要点

- `TextBox` 用于编辑与显示文本，父类 `TextBoxBase`。常用属性：`Text`、`TextWrapping`、`TextAlignment`、`HorizontalContentAlignment` / `VerticalContentAlignment`；事件：`TextChanged`。
- `x:Name` 唯一标识 XAML 中的对象，以便在代码中访问；在 WPF 中 `Name` 与 `x:Name` 可以互换（`Name` 被 `RuntimeNameProperty` 映射到 `x:Name`）。
- `PasswordBox` 的 `Password` **不是依赖属性**，不能直接数据绑定；在代码中用 `.Password` 读取，事件为 `PasswordChanged`。
- `TextBlock` 是轻量的只读文本元素，常用于控件模板、数据模板及其他控件中的文本显示；可以包含多种 `Inline` 元素实现富格式。
- 注意：`TextChanged` 等事件可能在 `InitializeComponent()` 设置初始值时触发，此时后面声明的控件还是 `null`，需要判断。
