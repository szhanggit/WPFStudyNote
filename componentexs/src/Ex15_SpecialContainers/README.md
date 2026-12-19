# Ex15 ScrollViewer、Viewbox、WindowsFormsHost

> 对应教程：WPF 特殊容器 → ScrollViewer 滚动视图、Viewbox 缩放容器、WindowsFormsHost 宿主容器

## 演示内容

| 选项卡 | 内容 |
|---|---|
| ScrollViewer | 内容比视口大时出现滚动条；切换 `HorizontalScrollBarVisibility` / `VerticalScrollBarVisibility`（Auto / Visible / Hidden / Disabled）；`ScrollToTop`、`ScrollToBottom`、`LineDown`、`PageDown`；`ScrollChanged` 中显示偏移、视口、内容尺寸；`CanContentScroll` 逻辑滚动（按项）与物理滚动（按像素）对比 |
| Viewbox | 同一个登录面板放在 Viewbox 中和不放在 Viewbox 中，拖动滑块改变容器宽度对比效果；切换 `Stretch` |
| WindowsFormsHost | 教程中的例子：在 XAML 中托管 WinForms `Label`；`MaskedTextBox`；在代码中创建 `Panel` + `DateTimePicker` + `CheckedListBox` 并设为 `Child`；从 WPF 读取 WinForms 控件的值 |

## 重点文件

- `Ex15_SpecialContainers.csproj` — `UseWindowsForms`，以及移除与 WPF 冲突的隐式 using
- `MainWindow.xaml` — `wfi`、`wf` 命名空间映射
- `MainWindow.xaml.cs`

## 要点

- `ScrollViewer` 是内容控件，只能有一个子元素；大多数列表控件的模板里已经包含了 ScrollViewer。
- `Viewbox` 会把子元素整体缩放（包括文字大小），而普通布局面板只改变可用空间。
- 使用 `WindowsFormsHost` 需要：
  1. 项目中启用 `<UseWindowsForms>true</UseWindowsForms>`（.NET Framework 下是引用 `WindowsFormsIntegration` 和 `System.Windows.Forms`）；
  2. XAML 中映射命名空间：
     - `xmlns:wfi="clr-namespace:System.Windows.Forms.Integration;assembly=WindowsFormsIntegration"`
     - `xmlns:wf="clr-namespace:System.Windows.Forms;assembly=System.Windows.Forms"`
- WindowsFormsHost 中的控件总是绘制在 WPF 内容之上（"空域"问题），不能与 WPF 元素重叠，也不支持透明和变换。
