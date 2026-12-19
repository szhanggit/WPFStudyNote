# WPF 学习笔记与示例

以《朝夕 WPF 教程》为参考编写的 WPF 示例，教程的每一章对应一个文件夹。

- 平台：.NET 8（`net8.0-windows`），Visual Studio 2022
- 每个文件夹有一个独立的解决方案（`.sln`）。每个示例都是单独的项目，可以直接运行。
- 代码、注释、界面文字均为英文；README 为中文
- 除 mvvmexs 外，各文件夹只使用 WPF 自带功能，没有第三方 MVVM 框架。

## 目录（建议按顺序学习）

| # | 文件夹 | 教程章节 | 解决方案 | 示例数 |
|---|---|---|---|---|
| 1 | [componentexs](componentexs/README.md) | WPF 控件（常用控件、布局、条目控件、菜单、特殊容器） | `ComponentExamples.sln` | 16 |
| 2 | [treeexs](treeexs/README.md) | 视觉树与逻辑树 | `TreeExamples.sln` | 4 |
| 3 | [dependencypropertyexs](dependencypropertyexs/README.md) | 依赖属性（含附加属性） | `DependencyPropertyExamples.sln` | 6 |
| 4 | [routingexs](routingexs/README.md) | 路由事件 | `RoutingExamples.sln` | 5 |
| 5 | [resourceexs](resourceexs/README.md) | 资源与样式（含触发器） | `ResourceExamples.sln` | 7 |
| 6 | [templateexs](templateexs/README.md) | 模板（控件模板、数据模板、面板模板） | `TemplateExamples.sln` | 13 |
| 7 | [databindingexs](databindingexs/README.md) | 数据绑定 | `DataBindingExamples.sln` | 7 |
| 8 | [commandexs](commandexs/README.md) | 命令 | `CommandExamples.sln` | 6 |
| 9 | [mvvmexs](mvvmexs/README.md) | MVVM（手写 MVVM、CommunityToolkit.Mvvm、Prism 8.1），含单元测试、集成测试和界面测试 | `MvvmExamples.sln` | 15 |

## 运行方式

```powershell
cd componentexs
dotnet build ComponentExamples.sln
dotnet run --project src\Ex01_ContentControls
```

也可以用 Visual Studio 2022 打开对应的 `.sln`，把某个项目设为启动项目后运行。
