# Ex09 ViewModel 之间的消息通信 Messenger

> 教程扩展内容：多个 ViewModel 之间如何通信而不互相引用

## 演示内容

一个窗口包含三个 UserControl，各自有独立的 ViewModel：

```
ProductListViewModel ──ProductSelectedMessage──► ProductDetailViewModel
ProductDetailViewModel ──AddToCartMessage──────► CartViewModel
CartViewModel ──CartChangedMessage─────────────► MainViewModel（状态栏）
```

各 ViewModel 之间**没有任何引用**，只共享 `IMessenger` 和消息类型。

## 重点文件

- `Messaging/Messenger.cs` — 一个最小的、线程安全的消息中心：`Register` / `Unregister` / `UnregisterAll` / `Send`
- `Messaging/Messages.cs` — 消息用 `record` 定义（小而不可变）
- `ViewModels/*.cs` — 谁发送、谁接收
- `MainWindow.xaml` — 每个 UserControl 的 DataContext 是一个子 ViewModel

## 要点

- 通过构造函数注入 `IMessenger`（而不是到处使用静态的 `Messenger.Default`），测试时可以使用独立的实例。
- 本实现持有接收者的**强引用**：不再需要的接收者必须调用 `UnregisterAll`，否则会内存泄漏。CommunityToolkit 的 `WeakReferenceMessenger`（Ex14）用弱引用避免这个问题；Prism 中对应的是 `EventAggregator`（Ex15）。
