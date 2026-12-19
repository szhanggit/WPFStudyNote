# WPF 命令 Command 示例集

以《朝夕 WPF 教程》"命令 Command"一章为参考编写的示例。

- 平台：.NET 8（`net8.0-windows`），Visual Studio 2022
- 解决方案：`CommandExamples.sln`，每个示例是一个独立的项目，可以单独运行
- 代码、注释、界面文字均为英文；每个示例目录下有一份中文 README

## 示例索引（建议按顺序阅读）

| # | 示例 | 主要内容 | 教程章节 |
|---|---|---|---|
| 01 | [Ex01_PredefinedCommands](src/Ex01_PredefinedCommands/README.md) | `ApplicationCommands` / `EditingCommands` 等预定义命令；控件内置的命令实现；`CommandTarget`；命令目录 | 命令介绍、预定义命令 |
| 02 | [Ex02_ICommandBasics](src/Ex02_ICommandBasics/README.md) | 手写 `ICommand`；`CommandParameter`；多个命令源共享一个命令；`CanExecuteChanged` 的两种触发方式 | 命令接口 ICommand、CommandSource |
| 03 | [Ex03_CommandBinding](src/Ex03_CommandBinding/README.md) | XAML 与 C# 中的 `CommandBinding`；`CanExecute`；`KeyBinding` / `MouseBinding`；绑定的作用范围 | Command Binding、命令绑定 |
| 04 | [Ex04_RoutedCommands](src/Ex04_RoutedCommands/README.md) | 自定义 `RoutedCommand` / `RoutedUICommand`；XAML 中定义命令；命令沿元素树路由；`PreviewExecuted` | RoutedCommand |
| 05 | [Ex05_RelayCommand](src/Ex05_RelayCommand/README.md) | 教程中的 `RelayCommand`；在 ViewModel 中定义命令；`OnCanExecuteChanged`；泛型版本 | ICommand 实现、命令绑定 |
| 06 | [Ex06_EventToCommand](src/Ex06_EventToCommand/README.md) | Microsoft.Xaml.Behaviors.Wpf 的 `EventTrigger` + `InvokeCommandAction`；`PassEventArgsToCommand`；附加属性版实现 | 事件绑定到命令实现 |

## 运行示例

在 Visual Studio 中打开 `CommandExamples.sln`，右键某个示例项目 →"设为启动项目"→ F5。

或使用命令行：

```powershell
dotnet build CommandExamples.sln
dotnet run --project src\Ex03_CommandBinding
```

## 与 mvvmexs 的关系

本目录侧重 WPF 命令系统本身（路由命令、`CommandBinding`、命令源）。命令在 MVVM 中的完整用法（异步命令、CommunityToolkit、Prism 的 `DelegateCommand`）见 `..\mvvmexs`。
