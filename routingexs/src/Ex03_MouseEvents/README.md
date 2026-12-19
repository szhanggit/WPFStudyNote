# Ex03 鼠标事件

> 对应教程：WPF 路由事件 → 鼠标事件（直接路由事件、冒泡路由事件、隧道路由事件）

## 演示内容

| 区域 | 内容 |
|---|---|
| 1. Event probe | 在一个区域上监听教程列出的全部鼠标事件，日志显示事件名、路由策略、按键、`ClickCount`、滚轮 `Delta` |
| 2. 实际应用 | 拖动图形（`MouseLeftButtonDown` + `CaptureMouse` + `MouseMove` + `ReleaseMouseCapture`），滚轮缩放，右键换色，双击复位 |

| 策略 | 事件 |
|---|---|
| 直接 | `MouseEnter`、`MouseLeave` |
| 冒泡 | `MouseMove`、`MouseDown`、`MouseUp`、`MouseLeftButtonDown/Up`、`MouseRightButtonDown/Up`、`MouseWheel` |
| 隧道 | 以上冒泡事件对应的 `Preview...` 版本，在冒泡事件之前发生 |
| 特殊 | `MouseDoubleClick` 定义在 `Control` 上，本例用 `ContentControl` 承载 |

## 重点文件

- `MainWindow.xaml.cs` — `ProbeEvents` 数组；用一个 `RoutedEventHandler` 通过 `AddHandler` 记录所有事件；拖动的实现

## 动手试试

1. 在探针区域单击左键，观察顺序：`PreviewMouseDown` → `PreviewMouseLeftButtonDown` → `MouseDown` → `MouseLeftButtonDown`（Up 同理）。
2. 快速双击，观察第二次按下时 `ClickCount=2`，随后出现 `MouseDoubleClick`。
3. 勾选 "Log MouseMove"，感受移动事件的频率。
4. 在右侧画布上快速拖动图形：因为捕获了鼠标，指针移出图形后依然能继续拖动。

## 要点

- 每个冒泡鼠标事件都有对应的 `Preview` 隧道事件，先隧道、后冒泡。
- `MouseLeftButtonDown` 等是由 `MouseDown` 派生出来的"便捷事件"，二者都会触发。注意日志中它们的策略显示为 `Direct`：WPF 在 `MouseDown` 冒泡经过的每个元素上分别触发一次，所以效果上和冒泡一样，教程把它们归为冒泡事件。
- `MouseEnter` / `MouseLeave` 是直接事件，只在元素自身触发。
- `MouseDoubleClick` 虽然名义上是冒泡事件，但实际上每个 `Control` 都会单独触发一次（日志中标记为 `Direct*`）；在任意元素上也可以用 `e.ClickCount == 2` 判断双击。
- `CaptureMouse()` 让元素在鼠标移出后仍能接收鼠标事件，是实现拖动的关键。
