# Ex03 命令 Command

> 对应教程：命令 Command → 预定义命令、自定义命令、ICommand、CommandSource、CommandBinding、RoutedUICommand、RelayCommand

## 演示内容

| 选项卡 | 知识点 |
|---|---|
| 1. Predefined commands | `ApplicationCommands.Cut/Copy/Paste`；`MenuItem` 自动获取命令文本和快捷键；`Button` 需要 `CommandTarget` |
| 2. RoutedUICommand + CommandBinding | 自定义 `RoutedUICommand`（带 Ctrl+L 快捷键）；`Window.CommandBindings` 中的 `Executed` / `CanExecute` 处理程序（在代码后台） |
| 3. RelayCommand in a ViewModel | 把逻辑移入 ViewModel：`CanExecute` 控制按钮可用、`CommandParameter` 传参、`KeyBinding` 绑定快捷键；该页没有任何代码后台 |

## 重点文件

- `Commands/RelayCommand.cs` — 教程中的 `RelayCommand`，外加泛型版 `RelayCommand<T>`（自动把 XAML 传来的字符串参数转换为 `int` 等类型）
- `AppCommands.cs` — 自定义路由命令
- `ViewModels/CounterViewModel.cs` — 何时调用 `RaiseCanExecuteChanged()`

## 要点

- `ICommand` = `Execute`（做什么）+ `CanExecute`（能不能做）+ `CanExecuteChanged`（通知按钮重新判断）。
- 三者关系：`RoutedUICommand → RoutedCommand → ICommand`。
- `CanExecuteChanged` 的两种触发方式：手动 `RaiseCanExecuteChanged()`（本例采用，可预测、可单元测试），或转发到 `CommandManager.RequerySuggested`（自动但不可控）。
