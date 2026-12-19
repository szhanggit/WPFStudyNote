# Ex05 Dispatcher：在其他线程中更新界面

> 对应教程：WPF 控件 → ProgressBar 进度条、Dispatcher

## 演示内容

左上角的时钟由 `DispatcherTimer` 驱动，用来观察 UI 线程是否被阻塞。

| 编号 | 内容 |
|---|---|
| 1 | 在 UI 线程中循环 + `Thread.Sleep`：界面卡住 3 秒，时钟停止，进度条只显示最终结果 |
| 2 | 在子线程中直接修改 `pbar1.Value`：抛出 `InvalidOperationException`（调用线程无法访问此对象） |
| 3 | 教程中的做法：`Task.Run` 开启子线程，每一步用 `pbar1.Dispatcher.Invoke` 更新进度条；可取消 |
| 4 | 推荐做法：`async` / `await` + `IProgress<T>`，业务代码不依赖 WPF；可取消 |
| 5 | 在子线程中依次调用 `Invoke`、`BeginInvoke`、`InvokeAsync`，按日志顺序看出同步与异步的区别；显示线程 ID 和 `CheckAccess()` |

## 重点文件

- `MainWindow.xaml.cs`

## 要点

- `Dispatcher` 的作用是管理线程的工作项队列。主线程（UI 线程）负责接收输入、处理事件、绘制屏幕。
- WPF 控件几乎都继承自 `DispatcherObject`，构造时与当前线程的 `Dispatcher` 关联；界面元素只能被创建它的线程访问。
- 子线程要更新界面，就把委托交给界面元素关联的 `Dispatcher`，由 UI 线程执行：
  - `Invoke`：同步执行，调用方等待委托执行完毕；
  - `BeginInvoke` / `InvokeAsync`：异步执行，立即返回。
- `DispatcherTimer` 的 `Tick` 在 UI 线程上触发，可以直接操作控件。
- 实际开发中更推荐 `async` / `await`：`await` 之后自动回到 UI 线程；`Progress<T>` 的回调也在创建它的线程（UI 线程）上执行。
