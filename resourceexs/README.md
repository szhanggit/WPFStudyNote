# WPF 资源与样式示例集

以《朝夕 WPF 教程》"WPF 资源与样式"一章为参考编写的示例。

- 平台：.NET 8（`net8.0-windows`），Visual Studio 2022
- 解决方案：`ResourceExamples.sln`，每个示例是一个独立的项目，可以单独运行
- 代码、注释、界面文字均为英文；每个示例目录下有一份中文 README

## 示例索引（建议按顺序阅读）

| # | 示例 | 主要内容 | 教程章节 |
|---|---|---|---|
| 01 | [Ex01_ResourceBasics](src/Ex01_ResourceBasics/README.md) | 控件 / 窗口 / 应用程序级资源及查找顺序；`StaticResource` 与 `DynamicResource`；`FindResource` | 资源系统介绍、资源使用、资源分类 |
| 02 | [Ex02_SystemResources](src/Ex02_SystemResources/README.md) | `SystemColors`、`SystemFonts`、`SystemParameters` | 资源分类（系统资源） |
| 03 | [Ex03_ResourceDictionaries](src/Ex03_ResourceDictionaries/README.md) | 资源字典文件、`MergedDictionaries`、运行时切换主题、pack URI | 资源字典 |
| 04 | [Ex04_StyleBasics](src/Ex04_StyleBasics/README.md) | 带 key 的样式、隐式样式、`Style="{x:Null}"`、嵌套 Setter | 样式介绍与定义、样式应用方式、样式嵌套 |
| 05 | [Ex05_StyleInheritance](src/Ex05_StyleInheritance/README.md) | `BasedOn` 多层样式；基于隐式样式扩展；通过容器实现属性值继承 | 多层样式 |
| 06 | [Ex06_PropertyTriggers](src/Ex06_PropertyTriggers/README.md) | `Trigger`、`MultiTrigger`；按钮模板覆盖触发器的陷阱；`DataTrigger`、`MultiDataTrigger` | 触发器介绍、简单触发器、多条件触发器 |
| 07 | [Ex07_EventTriggers](src/Ex07_EventTriggers/README.md) | `EventTrigger` + `Storyboard`；控制动画；`EnterActions` / `ExitActions` | 事件触发器 |

## 运行示例

在 Visual Studio 中打开 `ResourceExamples.sln`，右键某个示例项目 →"设为启动项目"→ F5。

或使用命令行：

```powershell
dotnet build ResourceExamples.sln
dotnet run --project src\Ex03_ResourceDictionaries
```

## 相关目录

- 在样式中设置 `Template` 即可完全改变控件外观，见 `..\templateexs`。
- 资源查找沿逻辑树进行，见 `..\treeexs` 的 Ex04。
