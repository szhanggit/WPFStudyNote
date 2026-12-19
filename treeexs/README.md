# WPF 视觉树与逻辑树示例集

以《朝夕 WPF 教程》"视觉树与逻辑树"一章为参考编写的示例。

- 平台：.NET 8（`net8.0-windows`），Visual Studio 2022
- 解决方案：`TreeExamples.sln`，每个示例是一个独立的项目，可以单独运行
- 代码、注释、界面文字均为英文；每个示例目录下有一份中文 README

## 示例索引（建议按顺序阅读）

| # | 示例 | 主要内容 | 教程章节 |
|---|---|---|---|
| 01 | [Ex01_LogicalAndVisualTree](src/Ex01_LogicalAndVisualTree/README.md) | 教程中的 `PrintLogcTree` / `PrintVisualTree`；两棵树的对比；视觉树在构造函数中尚未生成 | 两棵树介绍、遍历方式 |
| 02 | [Ex02_ControlTreeStructure](src/Ex02_ControlTreeStructure/README.md) | 十余种控件的逻辑树和视觉树；`ContentPresenter`、`ScrollContentPresenter`、`PART_` 部件；用 Adorner 高亮视觉元素 | 控件的树结构 |
| 03 | [Ex03_TreeHelpers](src/Ex03_TreeHelpers/README.md) | 封装 `TreeHelper`：查找子元素 / 父元素 / 模板部件；视觉祖先链与逻辑祖先链；`ContentElement` | 辅助类、遍历方式 |
| 04 | [Ex04_TreesInPractice](src/Ex04_TreesInPractice/README.md) | 扩展：属性继承 / DataContext / 资源查找（逻辑树）；命中测试、`DrawingVisual`（视觉树） | 两棵树的用途 |

## 运行示例

在 Visual Studio 中打开 `TreeExamples.sln`，右键某个示例项目 →"设为启动项目"→ F5。

或使用命令行：

```powershell
dotnet build TreeExamples.sln
dotnet run --project src\Ex02_ControlTreeStructure
```

## 相关目录

- 了解控件的视觉树之后，就可以修改它：控件模板见 `..\templateexs`。
- 路由事件沿视觉树传播，见 `..\routingexs`。
