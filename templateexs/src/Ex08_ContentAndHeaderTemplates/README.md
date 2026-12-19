# Ex08 内容模板与头模板

> 对应教程：数据模板 → 数据模板介绍；内容模板与头模板

## 演示内容

| 编号 | 内容 |
|---|---|
| 1 | 教程中的 `btnContentTemplate01`：三个按钮共用一个内容模板，`DataTrigger` 根据内容（OK / Cancel / Restore）切换图标和颜色 |
| 2 | 教程中的 `gboxHeaderTemplate`：GroupBox 的头模板，根据标题（Teachers / Students）切换图标和颜色 |
| 3 | `ContentControl` + 数据对象 `StudentCard` + 内容模板；可切换学生，也可去掉模板对比（只显示类型名） |
| 4 | TabControl：每个页签的 `Header` 是一个 `TabHeaderInfo` 对象，通过 `ItemContainerStyle` 统一设置 `HeaderTemplate`（图标 + 标题 + 未读数角标） |
| 5 | Expander 同样是带头部的内容控件，可直接复用头模板 |

## 重点文件

- `MainWindow.xaml` — 四个数据模板
- `Models.cs` — `StudentCard`、`TabHeaderInfo`
- `Fonts/DemoIcons.ttf` — 与 Ex07 相同的图标字体

## 要点

- 数据模板是"数据的外衣"，是一段定义如何显示数据对象的 XAML。支持数据模板的常用属性：`ContentTemplate`、`HeaderTemplate`、`ItemTemplate`、`CellTemplate`。
- **内容模板**用于内容控件（`ContentControl`、`Button`、`TabItem`……），决定 `Content` 的呈现方式；
- **头模板**用于带头部的控件（`GroupBox`、`Expander`、`TabItem`、`HeaderedItemsControl`……），决定 `Header` 的呈现方式。
- 使用步骤：在资源中创建 `DataTemplate` 并设置 `x:Key` → 设置控件的 `ContentTemplate` / `HeaderTemplate`。
- 模板中 `{Binding}`（无路径）指整个内容对象；`DataTemplate.Triggers` 中的 `DataTrigger` 可以根据数据改变外观。
