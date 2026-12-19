# WPF 依赖属性示例集

以《朝夕 WPF 教程》"WPF 依赖属性"一章为参考编写的示例。

- 平台：.NET 8（`net8.0-windows`），Visual Studio 2022
- 解决方案：`DependencyPropertyExamples.sln`，每个示例是一个独立的项目，可以单独运行
- 代码、注释、界面文字均为英文；每个示例目录下有一份中文 README

## 示例索引（建议按顺序阅读）

| # | 示例 | 主要内容 | 教程章节 |
|---|---|---|---|
| 01 | [Ex01_DependencyPropertyBasics](src/Ex01_DependencyPropertyBasics/README.md) | 多个值提供者与优先级、`GetValueSource`、`ClearValue`；属性继承；改变通知；节约内存 | 依赖属性介绍 |
| 02 | [Ex02_CustomDependencyProperty](src/Ex02_CustomDependencyProperty/README.md) | 教程中的 `UserInfo`：定义依赖属性的四个步骤；作为绑定目标和绑定源；与普通属性对比 | 自定义依赖属性 |
| 03 | [Ex03_PropertyMetadata](src/Ex03_PropertyMetadata/README.md) | 扩展：元数据选项；变化回调、强制回调、验证回调；只读依赖属性 | 自定义依赖属性（元数据） |
| 04 | [Ex04_DependencyPropertyInControls](src/Ex04_DependencyPropertyInControls/README.md) | 扩展：在 UserControl / 自定义控件中公开依赖属性，供绑定和样式使用 | 依赖属性的应用 |
| 05 | [Ex05_AttachedPropertyBasics](src/Ex05_AttachedPropertyBasics/README.md) | 内置附加属性；教程中的 `RemarkHelper.Description`；自定义面板读取附加属性 | 附加属性介绍、附加属性定义 |
| 06 | [Ex06_AttachedPropertyBehaviors](src/Ex06_AttachedPropertyBehaviors/README.md) | PasswordBox 密码绑定；占位文字、获得焦点全选；可继承的附加属性 | 附加属性的应用 |

## 运行示例

在 Visual Studio 中打开 `DependencyPropertyExamples.sln`，右键某个示例项目 →"设为启动项目"→ F5。

或使用命令行：

```powershell
dotnet build DependencyPropertyExamples.sln
dotnet run --project src\Ex03_PropertyMetadata
```

## 相关目录

- 依赖属性是数据绑定的基础（绑定目标必须是依赖属性），见 `..\databindingexs`。
- 样式和触发器只能设置依赖属性，见 `..\resourceexs`。
