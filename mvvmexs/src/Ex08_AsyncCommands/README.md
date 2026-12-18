# Ex08 异步命令

> 教程扩展内容：在命令中执行耗时操作时保持界面响应

## 演示内容

- **Load (async)**：逐条加载数据，显示进度条，界面时钟持续走动
- **Cancel**：通过 `CancellationToken` 取消正在执行的任务
- **Load (fails)**：异步方法抛出异常，被捕获并显示，程序不会崩溃
- **Load (blocking - wrong!)**：在 UI 线程上 `Thread.Sleep`，窗口卡死 3 秒（反面教材）

## 重点文件

- `Commands/AsyncRelayCommand.cs` — 解决异步命令的 5 个问题：防止重复执行、`IsRunning` 状态、取消命令、异常处理、可在测试中 `await`
- `ViewModels/MainViewModel.cs` — `IProgress<T>` 报告进度；`await` 之后回到 UI 线程，可以安全地修改 `ObservableCollection`
- `Services/CustomerService.cs` — 用接口隔离慢速服务，测试时可替换为假实现

## 要点

- `ICommand.Execute` 返回 `void`，所以 `async void` 只出现在这一个入口，真正的逻辑在返回 `Task` 的 `ExecuteAsync` 中。
- `ProgressBar.Value` 默认是**双向绑定**，绑定到只读属性时必须写 `Mode=OneWay`，否则启动时抛异常（见 `MainWindow.xaml` 注释）。
- 若在后台线程中修改集合，需要 `BindingOperations.EnableCollectionSynchronization` 或切回 UI 线程。
