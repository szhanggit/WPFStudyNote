# Ex04 路由命令 RoutedCommand / RoutedUICommand

> 对应教程：命令 Command → RoutedCommand

## 演示内容

| 区域 | 知识点 |
|---|---|
| `AppCommands.cs` | 仿照 `ApplicationCommands`，用静态类定义自己的 `RoutedUICommand`（带文本和快捷键）和 `RoutedCommand`（不带文本） |
| 1. 登录 | 教程中的写法：在 `Window.Resources` 里用 XAML 定义 `RoutedUICommand`；与 C# 中定义的命令共用同一组 Executed / CanExecute 处理程序 |
| 2. 路由 | 两个面板各自绑定 Highlight 命令，焦点在哪个面板，就由哪个面板的 `CommandBinding` 处理；焦点不在面板中时，由窗口上的绑定兜底；`PreviewExecuted` 先于 `Executed` 触发 |

## 重点文件

- `AppCommands.cs` — 自定义命令的标准写法
- `MainWindow.xaml` — XAML 中定义命令、多层 `CommandBinding`
- `MainWindow.xaml.cs` — `e.Command`、`sender`、`e.OriginalSource` 的含义

## 动手试试

1. 输入用户名，用按钮、菜单或 Ctrl+Shift+L 登录；登录后 Login 全部禁用，Logout 可用。
2. 点击面板 A 的文本框，按 Ctrl+H；再点击面板 B 的文本框，按 Ctrl+H。观察日志中处理者的变化。
3. 点击用户名文本框后按 Ctrl+H，窗口级绑定处理。

## 要点

- 继承关系：`RoutedUICommand` → `RoutedCommand` → `ICommand`。`RoutedUICommand` 只多了一个 `Text` 属性，供菜单等显示。
- 路由命令本身**不包含业务逻辑**，执行时从命令目标（默认是焦点元素）开始，先隧道触发 `PreviewExecuted`，再冒泡触发 `Executed`，第一个匹配的 `CommandBinding` 处理后停止。
- `MenuItem` 会自动读取 `RoutedUICommand.Text` 和快捷键；`Button` 不会，需要自己设置 `Content`（本例通过 `RelativeSource Self` 绑定 `Command.Text`）。
