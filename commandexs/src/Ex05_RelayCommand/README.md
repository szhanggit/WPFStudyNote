# Ex05 RelayCommand：在 ViewModel 中实现命令

> 对应教程：命令 Command → ICommand 实现、命令绑定

## 演示内容

- 教程中的 `RelayCommand`：用 `Action<object>` 提供"做什么"，用 `Func<object, bool>` 提供"能不能做"，`OnCanExecuteChanged()` 通知界面重新查询。
- 扩展：泛型版本 `RelayCommand<T>`，参数不再需要强制转换。
- `StudentInfoViewModel` 中定义 `AddStudentCmd`、`DeleteStudentCmd`、`ClearCmd`、`SayHelloCmd`，窗口代码后台**没有任何逻辑**。
- `CommandParameter` 的三种来源：绑定 `SelectedStudent`、表格行中的 `{Binding}`（当前行对象）、常量字符串。
- 在 `DataTemplate` 中通过 `RelativeSource AncestorType=Window` 找到窗口的 ViewModel 命令。

## 重点文件

- `RelayCommand.cs` — 两个 RelayCommand 实现
- `StudentInfoViewModel.cs` — 命令的创建，以及在属性 setter 中调用 `OnCanExecuteChanged()`
- `MainWindow.xaml` — `Command="{Binding ...}"`

## 动手试试

1. 姓名为空或年龄不是 1–119 的数字时，"Add student" 禁用。
2. 不选中任何行时，"Delete selected" 禁用；选中后可用。
3. 点击 "Clear all" 后它自己变为禁用。

## 要点

- `RelayCommand` 把命令的逻辑"转交"给委托，ViewModel 不用为每个命令写一个类。
- `RelayCommand` 不会自动知道 ViewModel 的状态变化。当 `CanExecute` 依赖的属性改变时，要调用 `OnCanExecuteChanged()`（本例在 `NewName`、`NewAge` 的 setter 和增删操作后调用）。
- 与 Ex03 的 `CommandBinding` 相比：命令定义在 ViewModel 中，View 只负责绑定，这正是 MVVM 的做法（详见 `mvvmexs`）。
