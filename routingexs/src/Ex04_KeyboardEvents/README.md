# Ex04 键盘事件

> 对应教程：WPF 路由事件 → 键盘事件（冒泡路由事件、隧道路由事件）

## 演示内容

| 区域 | 内容 |
|---|---|
| 1. Event probe | 记录文本框上的 `PreviewKeyDown` → `KeyDown` → `PreviewTextInput` → `TextInput` → `PreviewKeyUp` → `KeyUp`；显示哪些事件已被 TextBox 自己处理 |
| 2. 只能输入数字 | 在隧道事件 `PreviewTextInput` 中拒绝非数字；`PreviewKeyDown` 拦截空格；`DataObject.Pasting` 拦截粘贴 |
| 3. 回车跳到下一个输入框 | 在父容器上处理冒泡的 `KeyDown`，用 `MoveFocus` 移动焦点 |
| 窗口级快捷键 | `Window.PreviewKeyDown` 最先收到所有按键，F1 在此处理；`Key.System` 与 `SystemKey`（Alt 组合键）；`Keyboard.Modifiers` |

## 重点文件

- `MainWindow.xaml.cs` — 所有处理程序

## 动手试试

1. 在第一个文本框中输入字母：可以看到 `TextInput` 被标记为 `[already handled]`。取消复选框后，这些事件就"看不到"了。
2. 按住一个键不放，`IsRepeat=True`。
3. 按 Alt+A，观察 `Key=System SystemKey=A`。
4. 在第二个文本框中尝试输入字母、空格，或粘贴 "abc"，都会被拒绝。
5. 在任何位置按 F1。

## 要点

- 隧道事件（`Preview...`）先于冒泡事件发生。**在隧道阶段拦截**是过滤输入的常用办法，因为控件自己的处理发生在冒泡阶段之前。
- 很多控件会在内部处理部分事件（例如 TextBox 处理 `TextInput`），普通处理程序收不到；可以改用对应的 `Preview` 事件，或用 `AddHandler(..., handledEventsToo: true)`。
- 粘贴、拖放等不会产生键盘事件，过滤输入时要单独处理。
