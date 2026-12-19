# Ex12 面板模板 ItemsPanelTemplate

> 对应教程：面板模板 → 面板模板介绍、面板模板定义与使用

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. Tutorial example | 教程中的 `lbItemsPanelTemp`（横向 `WrapPanel`）与默认面板对比；在元素内直接写 `ItemsPanelTemplate` 的语法；列出各列表控件的默认面板（ListBox → VirtualizingStackPanel、Menu → WrapPanel、StatusBar → DockPanel……） |
| 2. One list, many panels | 同一个 ListBox 在默认面板、横向 StackPanel、WrapPanel、UniformGrid、自定义 `CirclePanel` 之间切换 |
| 3. Virtualization | 2 万条数据：默认的虚拟化面板只创建可见项的容器；换成普通 StackPanel 后会创建全部容器，并对比耗时 |

## 重点文件

- `MainWindow.xaml` — 面板模板资源
- `CirclePanel.cs` — 自定义面板：重写 `MeasureOverride` / `ArrangeOverride`，把子元素排成一圈
- `MainWindow.xaml.cs` — 切换面板、读取默认面板、统计容器数量

## 要点

- `ItemsPanelTemplate` 定义列表控件（`ItemsControl`）中子项的**布局方式**，通过 `ItemsPanel` 属性设置。
- 每种 ItemsControl 都有默认的面板模板；选择不同的面板，就会呈现不同的排列效果。
- 使用步骤：在资源中定义面板模板并设置 `x:Key` → 赋给 `ItemsPanel` 属性。
- `VirtualizingStackPanel` 继承自 `StackPanel`，只为需要显示的子项创建和呈现元素，可显著减少内存占用、提高响应速度。数据量大时不要随意换成不支持虚拟化的面板。
- 教程中 WrapPanel 的宽度绑定到 ListBox 的 `ActualWidth`，是因为 ListBox 模板里的 ScrollViewer 允许面板无限加宽；也可以设置 `ScrollViewer.HorizontalScrollBarVisibility="Disabled"` 达到同样效果（第 2 页的做法）。
