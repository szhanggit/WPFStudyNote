# Ex05 自定义路由事件

> 对应教程：WPF 路由事件 → 自定义路由事件（基本步骤、定义与使用）

## 演示内容

| 区域 | 内容 |
|---|---|
| 1. `ButtonExt.NewClick` | 教程中的例子：自定义冒泡事件，在按钮、grid02、grid01、窗口四层上处理；可在 grid02 设置 `Handled` 中止 |
| 2. `ReportButton` | 扩展：像 WPF 自带的输入事件一样定义**隧道 + 冒泡**事件对（`PreviewReport` / `Report`）；自定义事件参数 `ReportEventArgs` 和委托 `ReportEventHandler`；类处理程序 `EventManager.RegisterClassHandler` |

## 重点文件

- `UControls/ButtonExt.cs` — 自定义路由事件的三个步骤
- `UControls/ReportButton.cs` — 事件对、自定义参数、类处理程序
- `MainWindow.xaml` — `UControls:ButtonExt.NewClick="..."` 附加事件语法

## 动手试试

1. 点击 "New button"，日志依次出现 newBtn01 → grid02 → grid01 → windowMain。
2. 勾选 "Set e.Handled = true at grid02" 后再点击。
3. 点击 "Report A"：先隧道 windowMain → reportPanel，再冒泡；冒泡时类处理程序最先执行。
4. 勾选 "Cancel PreviewReport"，冒泡阶段不再发生。

## 要点

自定义路由事件的三个步骤：

1. **声明并注册**：`public static readonly RoutedEvent XxxEvent = EventManager.RegisterRoutedEvent(名称, 路由策略, 处理程序类型, 所有者类型);`
2. **CLR 事件包装**：`add { AddHandler(XxxEvent, value); } remove { RemoveHandler(XxxEvent, value); }`
3. **激发事件**：`RaiseEvent(new RoutedEventArgs(XxxEvent, this));`

补充：

- 处理程序类型要与包装事件的委托类型一致（教程中注册时写的是 `EventHandler<RoutedEventArgs>`，包装用的是 `RoutedEventHandler`，本例统一为 `RoutedEventHandler`）。
- 事件对共用同一个参数对象，所以在隧道阶段设置 `Handled` 可以取消冒泡阶段。
- 类处理程序对该类的所有实例生效，并且先于实例处理程序执行，常用于控件内部的默认处理。
