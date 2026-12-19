# Ex01 控件分类、ContentControl、Label、Border、Button

> 对应教程：WPF 控件 → WPF 控件分类、WPF 常用控件（窗口事件）、ContentControl 控件、Label 标签、Border 边框、Button 按钮

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. Control categories | 运行时根据真实的继承关系，把常用控件归入布局、内容、带标题内容、条目、带标题条目、特殊控件六类，并列出基类链 |
| 2. ContentControl and Label | `Content` 可以是字符串、数字、日期、面板；`ContentStringFormat`；Label 的两种写法；Label 的访问键（`_U` + `Target`）与 TextBlock 的区别 |
| 3. Border and Button | Border 的 `BorderThickness`、`CornerRadius`、`Background`；Button 的 `IsDefault`（回车）、`IsCancel`（Esc）、`ClickMode`、`RepeatButton`；在代码中注册事件 |
| 4. Window events | 窗口生命周期事件依次记录：SourceInitialized → Activated → Loaded → ContentRendered → Deactivated / Activated → Closing → Closed；在 `Closing` 中取消关闭 |

## 重点文件

- `MainWindow.xaml`
- `MainWindow.xaml.cs` — 控件分类、按钮事件、窗口事件

## 要点

- 控件分类：
  - 布局控件（`Panel`）；
  - 内容控件（`ContentControl`，只能有一个内容）；
  - 带标题内容控件（`HeaderedContentControl`）；
  - 条目控件（`ItemsControl`）；
  - 带标题条目控件（`HeaderedItemsControl`）；
  - 特殊内容控件（TextBox、TextBlock、Image……）。
- `ContentControl` 的属性：`Content`（内容对象，字符串或其他控件）、`ContentTemplate`（内容模板）、`ContentStringFormat`（格式化）。
- `Border` 继承自 `Decorator`，只能有一个子元素，常用作边框、背景，也常用于控件模板中。
- `Button` 常用属性：`Content`、`IsDefault`、`IsCancel`、`Command`；事件：`Click`。
- 注册事件的方式：
  - 在 XAML 中写事件名；
  - 在设计视图中双击控件（默认事件）；
  - 在属性面板的事件列表（闪电图标）中双击；
  - 在代码中用 `+=` 注册。
