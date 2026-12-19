# Ex07 事件触发器与动画

> 对应教程：WPF 资源与样式 → WPF 触发器（事件触发器）

本例全部用 XAML 完成，代码后台为空。

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. EventTrigger on MouseEnter | 教程中的例子：鼠标进入按钮时，用 `DoubleAnimation` 让宽度和字号在 2 秒内变大；补充 `MouseLeave` 触发器让它恢复 |
| 2. Controlling a Storyboard | 用多个事件触发器控制同一个命名的 `BeginStoryboard`：开始、暂停、继续、停止；`SourceName`；动画附加属性 `(Canvas.Left)`；缓动函数；颜色动画 |
| 3. Animations from property triggers | 属性触发器的 `EnterActions` / `ExitActions` 启动动画（平滑版的 Setter）；`Loaded` 事件触发的淡入动画 |

## 重点文件

- `MainWindow.xaml`

## 要点

- 普通触发器等待**属性**变化，事件触发器等待**路由事件**发生。
- 事件触发器执行一系列动作（Actions），最常用的是 `BeginStoryboard` 启动动画。
- 事件触发器**不会自动恢复**，需要再写一个相反方向的触发器（如 `MouseLeave`）；动画不写 `To` 时表示回到基础值。
- 需要"条件成立时播放、不成立时反向播放"时，用属性触发器的 `EnterActions` / `ExitActions` 更合适。
- 在样式中，事件触发器只能放在 `Style.Triggers` 中；在元素上直接写只能用 `EventTrigger`（`FrameworkElement.Triggers` 只支持事件触发器）。
