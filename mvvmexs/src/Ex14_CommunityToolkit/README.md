# Ex14 CommunityToolkit.Mvvm

> MVVM 框架之一：微软官方的轻量级 MVVM 工具包，用**源代码生成器**代替手写样板代码

NuGet 包：`CommunityToolkit.Mvvm`、`Microsoft.Extensions.DependencyInjection`

## 演示内容：待办事项列表

| 特性 | 代替了前面例子中的 |
|---|---|
| `ObservableObject` | `ViewModelBase`（Ex02） |
| `[ObservableProperty]` 修饰私有字段 → 自动生成公共属性 | 手写属性 + `SetProperty` |
| `[NotifyPropertyChangedFor]` | 在 setter 中手动通知依赖属性（Ex02 的 `FullName`） |
| `partial void OnXxxChanged(...)` | 在 setter 中写额外逻辑 |
| `[RelayCommand]` 修饰方法 → 自动生成 `XxxCommand` | `RelayCommand`（Ex03） |
| `[RelayCommand(CanExecute = ...)]` + `[NotifyCanExecuteChangedFor]` | 手动 `RaiseCanExecuteChanged()` |
| 异步方法 + `IncludeCancelCommand = true` → `AsyncRelayCommand` + 取消命令 | 手写 `AsyncRelayCommand`（Ex08） |
| `ObservableValidator` + DataAnnotations（`[Required]`、`[Range]`...） | `ValidatableViewModelBase`（Ex06） |
| `WeakReferenceMessenger` + `ObservableRecipient` + `IRecipient<T>` | 手写 `Messenger`（Ex09） |
| `Ioc.Default` | `App.Services`（Ex10） |

## 重点文件

- `ViewModels/TodoItemViewModel.cs` — 最简单的 `[ObservableProperty]`
- `ViewModels/NewTodoViewModel.cs` — 验证 + 发送消息
- `ViewModels/TodoListViewModel.cs` — 接收消息、生成的命令、异步命令
- `ViewModels/MainViewModel.cs` — `NotifyPropertyChangedFor` 和 `OnUserNameChanged`

## 要点

- 使用了生成器的类必须是 `partial`。
- 在 Visual Studio 中，可以在"解决方案资源管理器 → 依赖项 → 分析器 → CommunityToolkit.Mvvm.SourceGenerators"下查看生成的代码。
- XAML 写法与手写 ViewModel 完全相同，生成的属性和命令就是普通的公共成员。
