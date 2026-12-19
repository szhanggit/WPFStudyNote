# Ex03 RadioButton 与 CheckBox 的控件模板

> 对应教程：控件模板 → RadioButton 的控件模板、CheckBox 的控件模板

本例全部用 XAML 完成，代码后台为空。

## 演示内容

| 列 | 内容 |
|---|---|
| RadioButton template | 教程中的单选按钮模板：圆形 `Border` + `Ellipse` 选中标记 + `ContentPresenter`；悬停、按下、禁用、选中状态 |
| CheckBox template | 教程中的复选框模板：`Path` 绘制的对勾 + 表示"不确定"状态的 `Rectangle`；三态（`IsChecked = true / false / null`）；`FocusVisualStyle` |
| 扩展：开关 | 把 CheckBox 做成滑动开关，用 `EnterActions` / `ExitActions` 动画移动圆钮 |

## 重点文件

- `MainWindow.xaml` — 模板引用的画刷（如 `RadioButton.MouseOver.Border`）都在 `Window.Resources` 中定义，名称沿用 Windows 默认主题

## 要点

- 选择类控件的模板通常由两部分组成：**标记区**（圆点、对勾）和**内容区**（`ContentPresenter`）。
- 选中状态由触发器控制标记的 `Opacity`；`IsChecked` 为 `{x:Null}` 时表示第三种状态（不确定）。
- 从默认模板复制过来的代码会引用很多画刷资源，必须一起复制并定义，否则运行时会出错。
- 换了外观的控件仍保留原有行为：`GroupName` 互斥、`IsThreeState`、访问键（`_Small` → Alt+S）、绑定都照常工作。
