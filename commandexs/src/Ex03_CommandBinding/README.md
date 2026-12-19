# Ex03 命令绑定 CommandBinding

> 对应教程：命令 Command → Command Binding、命令绑定

## 演示内容

- 在 XAML 中添加 `CommandBinding`（New、Open），在 C# 中用 `new CommandBinding(命令, Executed, CanExecute)` 添加（Save）。
- `CanExecute` 处理程序控制命令是否可用：Save 只在文本修改后可用；勾选 "Lock Open" 后 Open 不可用。
- `InputBindings`：`KeyBinding`（F2 → Save）、`MouseBinding`（Ctrl + 鼠标中键 → New）。New / Open / Save 自带的 Ctrl+N / Ctrl+O / Ctrl+S 也同样有效。
- **作用范围**：`ApplicationCommands.Properties` 只绑定在左边的 Border 上，左边的按钮可用，右边的按钮一直禁用。

## 重点文件

- `MainWindow.xaml` — `Window.CommandBindings`、`Border.CommandBindings`、`Window.InputBindings`
- `MainWindow.xaml.cs` — Executed / CanExecute 处理程序、代码中添加绑定、`CommandManager.InvalidateRequerySuggested()`

## 动手试试

1. 启动后 Save 是灰的；在文本框中输入任意字符，Save 变为可用；按 Ctrl+S 或 F2 保存后又变灰。
2. 勾选 "Lock Open"，菜单、工具栏中的 Open 同时变灰。
3. 比较左右两个 "Properties" 按钮。

## 要点

- 使用命令的四个步骤：**创建命令 → 绑定命令（CommandBinding）→ 设置命令源 → 设置命令目标**。
- 路由命令从命令目标开始**沿元素树向上**查找 `CommandBinding`，找到第一个就停止。所以 `CommandBinding` 放在哪个元素上，就决定了它的作用范围。
- 命令状态依赖自己的字段时（如 `_isDirty`），改变后调用 `CommandManager.InvalidateRequerySuggested()` 让界面立即刷新。
