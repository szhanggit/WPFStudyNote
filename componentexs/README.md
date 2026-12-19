# WPF 控件示例集

以《朝夕 WPF 教程》"WPF 控件"一章为参考编写的示例，相关的小节合并为一个项目。

- 平台：.NET 8（`net8.0-windows`），Visual Studio 2022
- 解决方案：`ComponentExamples.sln`。每个示例都是独立项目，可以单独运行。
- 代码、注释、界面文字均为英文；每个示例目录下有一份中文 README。
- 标有"扩展"的内容不在教程中，是为了更完整地说明该主题而补充的。
- 示例中用到的图片、音频、图标都是专门生成的，可以自由使用。

## 示例索引（建议按顺序阅读）

### 基础控件

| # | 示例 | 主要内容 |
|---|---|---|
| 01 | [Ex01_ContentControls](src/Ex01_ContentControls/README.md) | 控件分类；窗口生命周期事件；ContentControl、Label（访问键）、Border、Button（`IsDefault` / `IsCancel` / RepeatButton） |
| 02 | [Ex02_TextControls](src/Ex02_TextControls/README.md) | TextBox（输入检查、选择 API）、PasswordBox（强度条）、TextBlock（`Inlines`、Hyperlink） |
| 03 | [Ex03_ToggleButtons](src/Ex03_ToggleButtons/README.md) | RadioButton 分组、CheckBox 三态与全选、ToggleButton |
| 04 | [Ex04_DateAndRange](src/Ex04_DateAndRange/README.md) | DatePicker（日期范围、禁选日期）、Calendar、Slider（RGB 调色）、ProgressBar |
| 05 | [Ex05_Dispatcher](src/Ex05_Dispatcher/README.md) | DispatcherTimer；跨线程更新界面；`Invoke` / `BeginInvoke` / `InvokeAsync`；`async` + `IProgress<T>` |
| 06 | [Ex06_ImageAndMedia](src/Ex06_ImageAndMedia/README.md) | Image 的三种路径（pack URI）、`Stretch`、BitmapImage；MediaElement 播放控制 |

### 布局与容器

| # | 示例 | 主要内容 |
|---|---|---|
| 07 | [Ex07_LayoutPanels](src/Ex07_LayoutPanels/README.md) | StackPanel、WrapPanel、DockPanel、Canvas、Grid；UniformGrid（扩展） |
| 08 | [Ex08_HeaderedContainers](src/Ex08_HeaderedContainers/README.md) | GroupBox、Expander（手风琴）、TabControl（可关闭的选项卡） |
| 09 | [Ex09_FrameNavigation](src/Ex09_FrameNavigation/README.md) | Frame + Page：四种导航方式、传递数据、导航历史与事件 |
| 10 | [Ex10_Shapes](src/Ex10_Shapes/README.md) | Rectangle、Ellipse、Polygon、Path（路径标记语法） |

### 条目控件

| # | 示例 | 主要内容 |
|---|---|---|
| 11 | [Ex11_SelectorControls](src/Ex11_SelectorControls/README.md) | ComboBox、ListBox、ListView + GridView；`DisplayMemberPath` / `SelectedValuePath`；`Items` 与 `ItemsSource` |
| 12 | [Ex12_DataGrid](src/Ex12_DataGrid/README.md) | 各种列类型、`ElementStyle` / `EditingElementStyle`、下拉列绑定对象、操作按钮列、表格属性与事件 |
| 13 | [Ex13_MenusAndToolBars](src/Ex13_MenusAndToolBars/README.md) | Menu（图标、快捷键、递归生成）、ContextMenu、ToolBar / ToolBarTray、StatusBar |
| 14 | [Ex14_TreeView](src/Ex14_TreeView/README.md) | XAML 静态节点、代码递归生成节点、`HierarchicalDataTemplate` 数据绑定 |

### 特殊容器与富文本

| # | 示例 | 主要内容 |
|---|---|---|
| 15 | [Ex15_SpecialContainers](src/Ex15_SpecialContainers/README.md) | ScrollViewer、Viewbox、WindowsFormsHost |
| 16 | [Ex16_RichTextBox](src/Ex16_RichTextBox/README.md) | RichTextBox 与 FlowDocument：格式命令、动态内容、Rtf / Xaml / Text 的加载与保存 |

## 运行方式

```powershell
cd componentexs
dotnet build ComponentExamples.sln
dotnet run --project src\Ex07_LayoutPanels
```

也可以用 Visual Studio 2022 打开 `ComponentExamples.sln`，把某个项目设为启动项目后运行。
