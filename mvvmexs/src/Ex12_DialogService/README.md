# Ex12 对话框服务 IDialogService

> 教程扩展内容：改进 Ex07 的 WindowManager，让使用对话框的 ViewModel 也能被单元测试

## 演示内容

联系人列表：

- **Add / Edit**：打开自定义模态对话框，返回 true / false
- **Delete**：Yes/No 确认
- **Import**：文件选择对话框，读取 `Name,Phone,Email` 格式的文本文件
- **About**：普通消息框

ViewModel 中没有 `MessageBox`、`new XxxWindow()` 或 `OpenFileDialog`，全部通过注入的 `IDialogService` 完成。

## 重点文件

- `Services/IDialogService.cs` — 接口中没有任何 WPF 类型；`IDialogViewModel` 通过 `CloseRequested` 事件请求关闭
- `Services/DialogService.cs` — **唯一**接触 MessageBox 和窗口的类
- `Views/DialogWindow.xaml` — 一个通用的对话框宿主窗口，内容由 `App.xaml` 中的 DataTemplate 决定
- `App.xaml.cs` — 手动组装：`new MainViewModel(new DialogService())`
- `tests/Tests.Unit/Ex12_DialogServiceTests.cs` — 用假的对话框服务预设用户的回答

## 要点

- 与 Ex07 对比：同样是"ViewModel 不引用 View"，但接口 + 注入让测试变得简单。
- `App.xaml` 中的 `ShutdownMode` 还有一个作用：规避 WPF 的一个生成问题（App.xaml 没有 `StartupUri` 且只有一个资源时，资源不会被加载），见文件注释。
