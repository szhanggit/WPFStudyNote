# Ex01 普通事件与路由事件

> 对应教程：WPF 路由事件 → 路由事件介绍（普通事件、路由事件）

## 演示内容

- 窗口 → 红色 Grid → 橙色 Border → 黄色 StackPanel → 按钮，每一层都用 `ButtonBase.Click="..."` 监听按钮的 `Click`。
- 第一个按钮触发**路由事件** `Click`：按钮自己和所有祖先的处理程序依次执行（冒泡）。
- 第二个按钮（`PlainEventButton`）额外触发一个**普通 CLR 事件** `PlainClick`：只有订阅了这个按钮的处理程序才能收到。
- 日志显示 `sender`、`e.Source`、`e.OriginalSource` 三者的区别。

## 重点文件

- `MainWindow.xaml` — 附加事件语法 `ButtonBase.Click="..."`
- `PlainEventButton.cs` — 普通 CLR 事件的定义与触发
- `MainWindow.xaml.cs` — 共用的事件处理程序

## 动手试试

1. 点击第一个按钮：日志中依次出现 btnRouted → panelInner → borderMiddle → gridOuter → windowMain。
2. 点击第二个按钮：`PlainClick` 只出现一次；但它的 `Click` 依然冒泡到所有容器。
3. 分别点击第一个按钮上的蓝色圆点、文字和按钮边缘，比较 `PreviewMouseUp` 一行中 `Source` 和 `OriginalSource` 的区别。

## 要点

- 普通事件由四部分组成：**事件所有者、事件、事件处理程序、订阅关系**，只在事件源对象上触发。
- 路由事件向 WPF 事件系统注册，可以沿元素树传播，祖先元素无需引用子元素就能处理它的事件。
- `sender`：当前正在执行处理程序的元素（随传播而变化）；`e.Source`：逻辑上引发事件的元素；`e.OriginalSource`：实际被命中的元素（可能是模板内部的元素）。
