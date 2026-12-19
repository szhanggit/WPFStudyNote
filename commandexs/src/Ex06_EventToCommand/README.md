# Ex06 事件绑定到命令

> 对应教程：命令 Command → 事件绑定到命令实现

## 演示内容

| 事件 | 命令 | 说明 |
|---|---|---|
| `Window.Loaded` | `LoadedCmd` | 窗口加载时由 ViewModel 加载数据 |
| `TextBox.TextChanged` | `SearchCmd` | `CommandParameter` 绑定文本框的 `Text`，实时筛选 |
| `ListBox.SelectionChanged` | `SelectionChangedCmd` | 参数为选中项 |
| `ListBox.MouseDoubleClick` | `OpenCityCmd` | 同一个控件上挂多个触发器 |
| `Border.MouseMove` | `MouseMoveCmd` | `PassEventArgsToCommand="True"`，把事件参数直接传给命令 |
| `Border.MouseLeftButtonUp` | `TileClickCmd` | 扩展：不用任何库，自己写一个附加属性实现"事件转命令" |

## 重点文件

- `MainWindow.xaml` — `xmlns:i="http://schemas.microsoft.com/xaml/behaviors"`、`i:Interaction.Triggers`、`i:EventTrigger`、`i:InvokeCommandAction`
- `MainViewModel.cs` — 所有命令
- `ClickCommand.cs` — 附加属性版的实现原理

## 准备工作

教程中提到的 `System.Windows.Interactivity.dll` 已过时，本例使用 NuGet 包 **Microsoft.Xaml.Behaviors.Wpf**（已在 csproj 中引用，`dotnet build` 时自动还原）。

## 要点

- 很多控件（TextBox、ListBox、Window……）没有 `Command` 属性，或者需要响应的不是点击，此时用 `EventTrigger` + `InvokeCommandAction` 把任意事件转成命令。
- `PassEventArgsToCommand` 很方便，但会让 ViewModel 依赖 WPF 的输入类型（`MouseEventArgs`），不利于测试。能传普通值时尽量传普通值。
- 附加属性 + 在属性变化回调中订阅事件，是各种"行为"（Behavior）的基本原理（附加属性详见 `dependencypropertyexs`）。
