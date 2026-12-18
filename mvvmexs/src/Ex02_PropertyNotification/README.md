# Ex02 属性变更通知与 ViewModelBase

> 对应教程：MVVM 框架 → View 与 ViewModel 间同步、ViewModelBase 封装

## 演示内容

界面分三栏，点击底部按钮在代码中同时修改三个名字：

1. **普通对象**（无通知）：界面不会更新。
2. **手写 `INotifyPropertyChanged`**（教程中 `LoginViewModel` 的写法，使用字符串属性名）：能更新，但每个类都要重复写，属性改名时容易漏改字符串。
3. **`ViewModelBase`**：基类封装 `OnPropertyChanged([CallerMemberName])` 和 `SetProperty`。
   - `FullName` 是只读的计算属性，在 `FirstName` / `LastName` 的 setter 中额外通知 `FullName`。
   - 顶部时钟由 ViewModel 中的 `DispatcherTimer` 驱动，体现"数据驱动 UI"。

## 重点文件

- `ViewModels/ViewModelBase.cs` — 之后所有例子都复用这个基类
- `Models/ManualNotifyPerson.cs` — 手写的通知实现
- `ViewModels/MainViewModel.cs` — `SetProperty` 的返回值用于通知依赖属性
- `MainWindow.xaml` — 用 `<Window.DataContext>` 在 XAML 中创建 ViewModel

## 要点

- `SetProperty` 只在值**真正改变**时才触发事件，避免无意义的界面刷新。
- `[CallerMemberName]` 由编译器自动填入调用者的属性名，不再需要写字符串。
- 本例的按钮仍使用 Click 事件（只做转发），命令在 Ex03 中介绍。
