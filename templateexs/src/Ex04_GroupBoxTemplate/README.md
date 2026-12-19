# Ex04 GroupBox 的控件模板

> 对应教程：控件模板 → GroupBox 的控件模板

本例全部用 XAML 完成，代码后台为空。

## 演示内容

四个 GroupBox 并排对比：

1. 默认外观；
2. 教程中的 `gboxTemplateGray`：标题栏 + 内容区两行布局；
3. 教程中复制的默认模板：用 `BorderGapMaskConverter` 生成 `OpacityMask`，在边框上为标题"挖"出缺口；标题是一个对象（圆点 + 文字），而不只是字符串；
4. 扩展：卡片样式（左侧彩条 + 阴影），标题颜色取自 `BorderBrush`。

## 重点文件

- `MainWindow.xaml`

## 要点

- GroupBox 继承自 `HeaderedContentControl`，同时有 `Header` 和 `Content`。
- 模板中需要两个 `ContentPresenter`：一个设置 **`ContentSource="Header"`** 显示标题，另一个（默认 `ContentSource="Content"`）显示内容。
- `TextElement.FontWeight` 等附加属性可以设在 `ContentPresenter` 上，统一控制其中文字的样式。
- 同样的结构也适用于 `Expander`、`TabItem`；`MenuItem`、`TreeViewItem` 等 `HeaderedItemsControl` 则用 `ItemsPresenter` 显示子项。
