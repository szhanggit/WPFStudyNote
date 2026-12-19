# Ex02 系统资源

> 对应教程：WPF 资源与样式 → WPF 资源分类（系统资源：SystemColors、SystemFonts、SystemParameters）

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. SystemColors | 用 `{DynamicResource {x:Static SystemColors.XxxBrushKey}}` 使用系统颜色（选中色、控件色、窗口色、提示色、标题栏色）；三种使用方式的区别 |
| 2. SystemFonts | 消息框、标题栏、菜单使用的系统字体 |
| 3. SystemParameters | 屏幕尺寸、工作区、窗口各部分标准尺寸、键盘鼠标设置、视觉效果等 20 个常用参数；在 XAML 中用 `x:Static` 绑定 |

## 重点文件

- `MainWindow.xaml` — `DynamicResource` + 系统资源 key
- `MainWindow.xaml.cs` — 在代码中读取 `SystemFonts`、`SystemParameters`

## 动手试试

运行程序后，在 Windows 设置中打开或关闭"高对比度"主题（设置 → 辅助功能 → 对比度主题），第 1 页的颜色会立即跟着变化，因为使用的是 `DynamicResource`。

## 要点

- 如果在控件、窗口、应用程序资源中都找不到，WPF 最后会查找系统资源。
- 系统资源三个类：`SystemColors`（系统颜色）、`SystemFonts`（系统字体）、`SystemParameters`（各种系统设置）。
- 每个值都有两种形式：`XxxBrush` / `XxxFontFamily` 是当前值；`XxxBrushKey` / `XxxFontFamilyKey` 是资源 key，配合 `DynamicResource` 使用才能在系统设置改变时自动更新。
