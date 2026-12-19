# Ex07 布局面板

> 对应教程：WPF 布局控件 → Panel、StackPanel、WrapPanel、DockPanel、Canvas、Grid

## 演示内容

| 选项卡 | 内容 |
|---|---|
| StackPanel | 竖向排列 + 子元素水平对齐；横向排列 + `FlowDirection` 切换（超出部分被裁掉、不会换行）；StackPanel 嵌套 |
| WrapPanel | 教程中的例子：在代码中添加 20 个"座位"复选框；切换 `Orientation`、调整 `ItemWidth`；继续添加座位 |
| DockPanel | 教程中的布局：上、下、左、右、再上，最后一个填满剩余空间；切换 `LastChildFill` |
| Canvas | 教程中的六个 Label：`Canvas.Left/Top/Right/Bottom`、`ClipToBounds`、`Panel.ZIndex`；用鼠标拖动方块（修改 `Canvas.Left/Top`） |
| Grid | 教程中的网格：绝对值、`Auto`、按比例 `*` 三种尺寸；`ShowGridLines`；`RowSpan` / `ColumnSpan`；嵌套 Grid；`GridSplitter`（扩展） |
| UniformGrid（扩展） | 所有单元格大小相同，用滑块改变列数 |

## 重点文件

- `MainWindow.xaml`
- `MainWindow.xaml.cs` — 动态添加座位、拖动方块、`BoolToZIndex` 转换器

## 要点

- `Panel` 是所有布局面板的基类，可以容纳多个子元素。
- `StackPanel`：子元素排成一行或一列，超出部分隐藏，不会自动换行。
- `WrapPanel`：按顺序排列，宽度或高度不够时自动换行（列），适合项较多的情况。
- `DockPanel`：先声明的子元素先占据边角，子元素互不重叠；默认最后一个子元素填满剩余空间。
- `Canvas`：用坐标定位，默认不裁剪超出部分；后添加的显示在上层，可用 `Panel.ZIndex` 调整。主要用于绘图。
- `Grid`：多行多列，`Grid.Row` / `Grid.Column` 从 0 开始；尺寸可以是绝对值、`Auto`、`N*`。调试时可打开 `ShowGridLines`，完成后关闭。
