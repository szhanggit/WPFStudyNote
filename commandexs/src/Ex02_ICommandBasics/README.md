# Ex02 ICommand 接口与命令源

> 对应教程：命令 Command → 自定义命令 → 命令接口 ICommand、CommandSource

## 演示内容

| 区域 | 知识点 |
|---|---|
| 1. GreetCommand | 直接实现 `ICommand`；`CommandParameter` 同时传给 `CanExecute` 和 `Execute`；`CanExecuteChanged` 转发给 `CommandManager.RequerySuggested`，由 WPF 自动重新查询 |
| 2. LimitedCommand | 同一个命令被 Button、MenuItem、ToggleButton、KeyBinding 多个命令源共享；命令状态由自己维护，状态变化时**手动**触发 `CanExecuteChanged` |
| 右侧日志 | 实时记录 `CanExecute` / `Execute` 的调用，直观看到 WPF 何时询问"能不能执行" |

## 重点文件

- `Commands.cs` — 两个手写的 `ICommand` 实现，以及两种触发 `CanExecuteChanged` 的方式
- `MainWindow.xaml` — 各种命令源上的 `Command` / `CommandParameter`

## 动手试试

1. 清空文本框，"Greet" 按钮和超链接同时变灰；输入文字后恢复。
2. 在文本框里随便打字，观察日志：每次输入后 `CanExecute` 都会被调用（RequerySuggested）。
3. 用按钮、菜单、Ctrl+L 混合执行 LimitedCommand 共 5 次，所有命令源同时变为禁用；点击 "Reset to 5" 恢复。

## 要点

- `ICommand` 的三个成员：`Execute`（做什么）、`CanExecute`（能不能做）、`CanExecuteChanged`（通知重新询问）。
- 命令源（实现 `ICommandSource` 的控件：Button、MenuItem、Hyperlink、KeyBinding……）会根据 `CanExecute` 自动设置自己的 `IsEnabled`。
- 触发 `CanExecuteChanged` 的两种方式：
  - 交给 `CommandManager.RequerySuggested`：简单，但只在用户输入后才重新查询，后台状态变化时不会刷新。
  - 自己维护并手动触发：精确，但要记得在每个影响状态的地方调用。
- `CommandTarget` 只对 `RoutedCommand` 有意义，普通 `ICommand` 会忽略它。
