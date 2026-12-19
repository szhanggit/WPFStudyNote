# WPF 模板示例集

以《朝夕 WPF 教程》"WPF 模板"一章（控件模板、数据模板、面板模板）为参考编写的示例。

- 平台：.NET 8（`net8.0-windows`），Visual Studio 2022
- 解决方案：`TemplateExamples.sln`，每个示例是一个独立的项目，可以单独运行
- 代码、注释、界面文字均为英文；每个示例目录下有一份中文 README

## 示例索引（建议按顺序阅读）

### 控件模板

| # | 示例 | 主要内容 | 教程章节 |
|---|---|---|---|
| 01 | [Ex01_ControlTemplateBasics](src/Ex01_ControlTemplateBasics/README.md) | 三种模板概述；`TemplateBinding`、`ContentPresenter`、模板触发器；Label 与 Button 模板；查看默认模板 | 模板介绍与分类、控件模板创建与使用、Label / Button 的控件模板 |
| 02 | [Ex02_TextInputTemplates](src/Ex02_TextInputTemplates/README.md) | TextBox / PasswordBox 模板，`PART_ContentHost`；带占位文字的搜索框 | TextBox / PasswordBox 的控件模板 |
| 03 | [Ex03_ToggleTemplates](src/Ex03_ToggleTemplates/README.md) | RadioButton、CheckBox（三态）模板；开关样式 | RadioButton / CheckBox 的控件模板 |
| 04 | [Ex04_GroupBoxTemplate](src/Ex04_GroupBoxTemplate/README.md) | `ContentSource="Header"`；`BorderGapMaskConverter`；卡片样式 | GroupBox 的控件模板 |
| 05 | [Ex05_ListBoxTemplates](src/Ex05_ListBoxTemplates/README.md) | `ItemsPresenter`；`ItemContainerStyle`；`Selector.IsSelectionActive` | ListBox 的控件模板和项的控件模板 |
| 06 | [Ex06_ComboBoxTemplates](src/Ex06_ComboBoxTemplates/README.md) | `PART_Popup`、`SelectionBoxItem`、`PART_EditableTextBox` | ComboBox 的控件模板和项的控件模板 |

### 数据模板

| # | 示例 | 主要内容 | 教程章节 |
|---|---|---|---|
| 07 | [Ex07_FontIcons](src/Ex07_FontIcons/README.md) | 嵌入 `.ttf` 图标字体并在 XAML / C# 中使用 | 字体图标 |
| 08 | [Ex08_ContentAndHeaderTemplates](src/Ex08_ContentAndHeaderTemplates/README.md) | `ContentTemplate`、`HeaderTemplate`、`DataTemplate.Triggers` | 数据模板介绍、内容模板与头模板 |
| 09 | [Ex09_ItemTemplates](src/Ex09_ItemTemplates/README.md) | ListBox / ListView 项模板；隐式数据模板；`DisplayMemberPath` | 项模板 |
| 10 | [Ex10_CellTemplates](src/Ex10_CellTemplates/README.md) | `GridViewColumn.CellTemplate`、全选列；`DataGridTemplateColumn` | 单元格模板 |
| 11 | [Ex11_ControlVsDataTemplate](src/Ex11_ControlVsDataTemplate/README.md) | 列表模板 / 项容器模板 / 数据模板三层叠加，`TemplatedParent` | 控件模板与数据模板关系 |

### 面板模板与扩展

| # | 示例 | 主要内容 | 教程章节 |
|---|---|---|---|
| 12 | [Ex12_ItemsPanelTemplate](src/Ex12_ItemsPanelTemplate/README.md) | `ItemsPanel`；各控件默认面板；自定义 `CirclePanel`；虚拟化对比 | 面板模板 |
| 13 | [Ex13_SelectorsAndHierarchical](src/Ex13_SelectorsAndHierarchical/README.md) | `DataTemplateSelector`、`StyleSelector`、`HierarchicalDataTemplate`（扩展） | — |

## 运行示例

在 Visual Studio 中打开 `TemplateExamples.sln`，右键某个示例项目 →"设为启动项目"→ F5。

或使用命令行：

```powershell
dotnet build TemplateExamples.sln
dotnet run --project src\Ex01_ControlTemplateBasics
```

## 相关目录

- 模板通常放在样式中设置，样式与触发器见 `..\resourceexs`。
- 模板生成的元素属于视觉树，见 `..\treeexs`。
- `Fonts/DemoIcons.ttf`（Ex07、Ex08）是为本示例生成的图标字体，可自由使用。
