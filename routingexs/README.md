# WPF 路由事件示例集

以《朝夕 WPF 教程》"WPF 路由事件"一章为参考编写的示例。

- 平台：.NET 8（`net8.0-windows`），Visual Studio 2022
- 解决方案：`RoutingExamples.sln`，每个示例是一个独立的项目，可以单独运行
- 代码、注释、界面文字均为英文；每个示例目录下有一份中文 README
- 每个示例右侧都有事件日志，运行时边操作边看日志效果最好

## 示例索引（建议按顺序阅读）

| # | 示例 | 主要内容 | 教程章节 |
|---|---|---|---|
| 01 | [Ex01_ClrVsRoutedEvents](src/Ex01_ClrVsRoutedEvents/README.md) | 普通 CLR 事件与路由事件对比；附加事件语法 `ButtonBase.Click`；`sender` / `Source` / `OriginalSource` | 路由事件介绍 |
| 02 | [Ex02_RoutingStrategies](src/Ex02_RoutingStrategies/README.md) | 隧道、冒泡、直接三种策略；`e.Handled`；`AddHandler(..., handledEventsToo)` | 路由事件策略 |
| 03 | [Ex03_MouseEvents](src/Ex03_MouseEvents/README.md) | 全部鼠标事件及其顺序；`ClickCount`、`MouseWheel`；鼠标捕获实现拖动 | 鼠标事件 |
| 04 | [Ex04_KeyboardEvents](src/Ex04_KeyboardEvents/README.md) | 键盘事件顺序；`PreviewTextInput` 过滤输入；窗口级快捷键；回车跳转 | 键盘事件 |
| 05 | [Ex05_CustomRoutedEvent](src/Ex05_CustomRoutedEvent/README.md) | 自定义路由事件三步骤；自定义事件参数；隧道 + 冒泡事件对；类处理程序 | 自定义路由事件 |

## 运行示例

在 Visual Studio 中打开 `RoutingExamples.sln`，右键某个示例项目 →"设为启动项目"→ F5。

或使用命令行：

```powershell
dotnet build RoutingExamples.sln
dotnet run --project src\Ex02_RoutingStrategies
```

## 相关目录

- 路由事件沿**视觉树**传播，视觉树的结构见 `..\treeexs`。
- 路由命令（`RoutedCommand`）也是借助路由事件实现的，见 `..\commandexs`。
