# Ex06 属性触发器：Trigger、MultiTrigger、DataTrigger

> 对应教程：WPF 资源与样式 → WPF 触发器（触发器介绍、简单触发器、多条件触发器）

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. Trigger and MultiTrigger | 教程中的 `IsFocused` 简单触发器；`IsMouseOver` 触发器设置 ToolTip；教程中的 `MultiTrigger`（获得焦点**且**鼠标悬停） |
| 2. Triggers on Button | 教程中的 `IsPressed` 触发器：前景色和字号有效，背景色却"无效"——原因是按钮默认控件模板中有自己的触发器 |
| 3. DataTrigger / MultiDataTrigger | 扩展：在数据模板中根据绑定数据改变外观（不及格显示红色，90 分以上金色背景）；在样式中绑定另一个元素；本地值会覆盖触发器的常见错误 |

## 重点文件

- `MainWindow.xaml` — 所有触发器
- `MainWindow.xaml.cs` — 第 3 页的学生数据

## 动手试试

1. 第 1 页：依次点击各个文本框；右边的文本框需要先点击再悬停才会变色。
2. 第 2 页：按住按钮不放，观察哪些属性变了、哪些没变。
3. 第 3 页：点击 "Random new scores"；勾选 "VIP customer"，比较上下两行。

## 要点

- 触发器通过 `Style.Triggers` 集合与样式关联，每个样式可以有任意多个触发器；它们都继承自 `TriggerBase`。
- 简单触发器（`Trigger`）监视一个依赖属性的一个值；条件满足时应用 `Setters`，条件不再满足时**自动恢复**，无需编写代码。
- `MultiTrigger` 要求所有条件同时满足。
- `DataTrigger` / `MultiDataTrigger` 监视的是绑定的值，可以用在数据模板和样式中。
- 两个常见陷阱：
  - 本地值的优先级高于样式触发器，默认值要写在样式的 `Setter` 中；
  - 控件模板内部的触发器可能覆盖样式触发器的视觉效果，需要自定义控件模板来解决（见 `templateexs`）。
