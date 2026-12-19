# Ex02 路由策略：隧道、冒泡、直接

> 对应教程：WPF 路由事件 → 路由事件策略（冒泡路由、直接路由、隧道路由）

## 演示内容

三个嵌套的 Border（Outer → Middle → Inner），每个都监听三种事件：

| 事件 | 策略 | 传播方向 |
|---|---|---|
| `PreviewMouseDown` | Tunnel（隧道） | 根元素 → 事件源：Outer → Middle → Inner |
| `MouseDown` | Bubble（冒泡） | 事件源 → 根元素：Inner → Middle → Outer |
| `MouseEnter` | Direct（直接） | 只在元素自身触发，不传播 |

下方的复选框演示如何用 `e.Handled = true` 中止路由，以及如何用 `AddHandler(..., handledEventsToo: true)` 接收已处理的事件。

## 重点文件

- `MainWindow.xaml` — 三层 Border 和事件挂接
- `MainWindow.xaml.cs` — `e.RoutedEvent.RoutingStrategy`、`e.Handled`、`AddHandler`

## 动手试试

1. 在黄色区域按下鼠标，日志顺序为：3 条 Preview（外 → 内），再 3 条 MouseDown（内 → 外）。
2. 勾选第一个复选框：隧道在 Middle 停止，Inner 收不到 Preview，冒泡阶段也不会开始。
3. 勾选第二个复选框：冒泡在 Middle 停止，Outer 收不到。再勾选第三个：Outer 通过 `handledEventsToo` 依然收到，且 `e.Handled = True`。
4. 把鼠标从窗口外慢慢移入黄色区域，每进入一层就触发一次该层自己的 `MouseEnter`。

## 要点

- WPF 的输入事件通常**成对**出现：先隧道（名称以 `Preview` 开头），后冒泡，两者共享同一个事件参数对象，所以在隧道阶段设置 `Handled` 会影响冒泡阶段。
- `e.Handled = true` 并不是真的停止传播，而是让后续"普通"处理程序不再被调用；用 `handledEventsToo: true` 注册的处理程序仍会执行。
