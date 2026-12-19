# WPF 数据绑定示例集

以《朝夕 WPF 教程》"WPF 数据绑定"一章为参考编写的示例。

- 平台：.NET 8（`net8.0-windows`），Visual Studio 2022
- 解决方案：`DataBindingExamples.sln`，每个示例是一个独立的项目，可以单独运行
- 代码、注释、界面文字均为英文；每个示例目录下有一份中文 README

## 示例索引（建议按顺序阅读）

| # | 示例 | 主要内容 | 教程章节 |
|---|---|---|---|
| 01 | [Ex01_ElementBinding](src/Ex01_ElementBinding/README.md) | 控件之间绑定；四种绑定模式；`UpdateSourceTrigger` | 对象间绑定 → 控件之间绑定 |
| 02 | [Ex02_BindingInCode](src/Ex02_BindingInCode/README.md) | 在 C# 中创建 / 清除 / 检查绑定；`SetBinding` 与 `BindingOperations` | 控件之间绑定（代码）、.net 对象与控件之间绑定 |
| 03 | [Ex03_ObjectBinding](src/Ex03_ObjectBinding/README.md) | `INotifyPropertyChanged`；`DataContext` 的查找顺序；`Source={StaticResource}` / `{x:Static}` | .net 对象与控件之间绑定、绑定上下文对象 |
| 04 | [Ex04_CollectionBinding](src/Ex04_CollectionBinding/README.md) | `ItemsSource`；`List` 与 `ObservableCollection`；`DisplayMemberPath`、`SelectedValuePath`；主从界面 | 绑定到集合 |
| 05 | [Ex05_DataTemplatesInBinding](src/Ex05_DataTemplatesInBinding/README.md) | `ItemTemplate`、`ContentTemplate`、`HeaderTemplate`；按 `DataType` 的隐式模板 | 数据模板 |
| 06 | [Ex06_RelativeSource](src/Ex06_RelativeSource/README.md) | `Self`、`TemplatedParent`、`FindAncestor`、`PreviousData` | 相对绑定 |
| 07 | [Ex07_BindingExtras](src/Ex07_BindingExtras/README.md) | 扩展：`StringFormat`、`TargetNullValue`、`FallbackValue`、转换器、`MultiBinding`、验证基础 | — |

## 运行示例

在 Visual Studio 中打开 `DataBindingExamples.sln`，右键某个示例项目 →"设为启动项目"→ F5。

或使用命令行：

```powershell
dotnet build DataBindingExamples.sln
dotnet run --project src\Ex06_RelativeSource
```

## 调试绑定

绑定失败不会抛出异常，只会在 Visual Studio 的"输出"窗口中打印 `System.Windows.Data Error: ...`。Ex07 第 1 页故意写了一个失败的绑定，运行后可以在输出窗口中看到它。

## 相关目录

- 绑定目标必须是依赖属性，见 `..\dependencypropertyexs`。
- 绑定在 MVVM 中的应用见 `..\mvvmexs`。
