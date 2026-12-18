# Ex07 统一窗口管理器 WindowManager

> 对应教程：MVVM 框架 → 统一窗口管理器（为什么要封装、窗口管理器封装、窗口注册）

## 问题

ViewModel 中处理业务逻辑时需要打开另一个窗口。如果写 `new DetailWindow().Show()`，ViewModel 就依赖了 View。

## 教程的解决方案

1. View 在代码后台中**用字符串 key 注册**窗口类型：`this.Register<DetailWindow>("DetailWindow")`
2. ViewModel 只通过 key 和 DataContext 打开窗口：`WindowManager.ShowWindow("DetailWindow", detailVm, isDialog)`
3. 关闭窗口时，View 把窗口自身作为 `CommandParameter` 传给命令，ViewModel 调用 `WindowManager.CloseWindow(window)`

## 演示内容

- 非模态打开（`Show`，代码继续执行）与模态打开（`ShowDialog`，关闭后才继续执行），看右侧日志的顺序
- 详情窗口编辑的是**副本**，点 Save 才写回原对象（通过回调通知主 ViewModel）
- 传递窗口的两种写法：`{Binding ElementName=window}` 和 `{Binding RelativeSource={RelativeSource AncestorType=Window}}`

## 重点文件

- `Services/WindowManager.cs` — 与教程相比的小改进见类注释（Dictionary 代替 Hashtable、`is Window` 判断）
- `Services/WindowExt.cs` — 扩展方法 `Register`
- `Views/MainWindow.xaml.cs` — 注册窗口
- `ViewModels/DetailViewModel.cs`

## 局限

`WindowManager` 是静态类，使用它的 ViewModel 很难做单元测试（测试时会真的弹出窗口）。Ex12 用可注入的 `IDialogService` 解决这个问题。
