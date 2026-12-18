# WPF MVVM 示例集

以《朝夕 WPF 教程》中的数据绑定、命令、MVVM 框架、MVVM + 三层等章节为参考编写的一组 WPF MVVM 示例：先手写 MVVM 的各个基础部件，再用 **CommunityToolkit.Mvvm** 和 **Prism 8.1** 实现同样的功能。

- 平台：.NET 8（`net8.0-windows`），Visual Studio 2022
- 解决方案：`MvvmExamples.sln`，每个示例是一个独立的项目，可以单独运行
- 代码、注释、界面文字均为英文；每个示例目录下有一份中文 README

## 示例索引（建议按顺序阅读）

### 第一部分：MVVM 基础部件（手写实现）

| # | 示例 | 主要内容 | 教程章节 |
|---|---|---|---|
| 01 | [Ex01_BindingBasics](src/Ex01_BindingBasics/README.md) | ElementName、绑定模式、UpdateSourceTrigger、代码中创建绑定、RelativeSource、DataContext | 数据绑定 |
| 02 | [Ex02_PropertyNotification](src/Ex02_PropertyNotification/README.md) | INotifyPropertyChanged、ViewModelBase、`[CallerMemberName]`、依赖属性通知 | MVVM 框架：View 与 ViewModel 同步 |
| 03 | [Ex03_Commands](src/Ex03_Commands/README.md) | 预定义命令、RoutedUICommand + CommandBinding、RelayCommand、CanExecute、KeyBinding | 命令 Command |
| 04 | [Ex04_Collections](src/Ex04_Collections/README.md) | ObservableCollection、DataTemplate、主从界面、ICollectionView 筛选 / 排序 / 分组 | 绑定到集合 |
| 05 | [Ex05_EventToCommand](src/Ex05_EventToCommand/README.md) | Behaviors 事件转命令、EventArgs 转换、CallMethodAction、PasswordBox 绑定、自定义 Behavior | 事件绑定到命令、附加属性 |
| 06 | [Ex06_ConvertersValidation](src/Ex06_ConvertersValidation/README.md) | IValueConverter / IMultiValueConverter；ValidationRule、IDataErrorInfo、INotifyDataErrorInfo | 数据绑定（扩展） |
| 07 | [Ex07_WindowManager](src/Ex07_WindowManager/README.md) | 统一窗口管理器：注册窗口、ViewModel 中打开 / 关闭窗口、模态与非模态 | MVVM 框架：统一窗口管理器 |
| 08 | [Ex08_AsyncCommands](src/Ex08_AsyncCommands/README.md) | 异步命令、进度、取消、异常处理、反面教材（阻塞 UI 线程） | 扩展 |

### 第二部分：组织 ViewModel 的常用模式

| # | 示例 | 主要内容 |
|---|---|---|
| 09 | [Ex09_Messenger](src/Ex09_Messenger/README.md) | ViewModel 之间通过消息通信，互不引用 |
| 10 | [Ex10_DependencyInjection](src/Ex10_DependencyInjection/README.md) | Microsoft.Extensions.DependencyInjection、生命周期、ViewModelLocator |
| 11 | [Ex11_Navigation](src/Ex11_Navigation/README.md) | ViewModel 优先的页面导航、带参数导航、返回栈 |
| 12 | [Ex12_DialogService](src/Ex12_DialogService/README.md) | 可注入、可测试的对话框服务（改进 Ex07） |

### 第三部分：综合应用

| # | 示例 | 主要内容 | 教程章节 |
|---|---|---|---|
| 13 | [Ex13_ThreeLayer](src/Ex13_ThreeLayer/README.md) | MVVM + 三层（Models / Common / DAL / BLL / UI）、SQLite、登录、角色权限、分页控件、增删改查 | MVVM + 简单三层、大学管理系统 |

### 第四部分：MVVM 框架

| # | 示例 | 主要内容 |
|---|---|---|
| 14 | [Ex14_CommunityToolkit](src/Ex14_CommunityToolkit/README.md) | `[ObservableProperty]`、`[RelayCommand]`、异步命令、ObservableValidator、WeakReferenceMessenger、Ioc |
| 15 | [Ex15_Prism](src/Ex15_Prism/README.md) | PrismApplication、模块、区域导航、AutoWireViewModel、DelegateCommand、IDialogService、EventAggregator |

> 建议：学习 Ex14 / Ex15 时对照前面的手写版本，能更清楚地看到框架帮你省掉了什么。

## 运行示例

在 Visual Studio 中打开 `MvvmExamples.sln`，右键某个示例项目 →"设为启动项目"→ F5。

或使用命令行：

```powershell
dotnet run --project src\Ex04_Collections
dotnet run --project src\Ex13_ThreeLayer\Ex13.App
dotnet run --project src\Ex15_Prism\Ex15.PrismApp
```

Ex13 的演示账号：`admin` / `123456`。

## 测试

| 项目 | 内容 |
|---|---|
| `tests/Tests.Unit` | ViewModel 单元测试（Ex02–04、06、08、09、11–15）。不显示任何窗口，体现 MVVM"ViewModel 可测试"的价值 |
| `tests/Tests.Integration/DataLayer` | Ex13 的 BLL + DAL 集成测试，每个测试使用独立的临时 SQLite 数据库 |
| `tests/Tests.Integration/Ui` | Ex13 的 UI 自动化测试（FlaUI）：启动真实程序，模拟登录、翻页、新增学生。标记为 `Category=UI` |

```powershell
dotnet test                                   # 全部测试（UI 测试会在桌面上短暂弹出窗口）
dotnet test --filter "Category!=UI"           # 不含 UI 测试
dotnet test --filter "Category=UI"            # 只运行 UI 测试
```

UI 测试需要在已登录的交互式桌面上运行，测试期间请不要操作鼠标和键盘。

## 目录结构

```
mvvmexs/
├─ MvvmExamples.sln
├─ Directory.Build.props        所有项目的公共设置（net8.0-windows、Nullable 等）
├─ src/
│  ├─ Ex01_BindingBasics/ … Ex12_DialogService/、Ex14_CommunityToolkit/
│  ├─ Ex13_ThreeLayer/          Ex13.Models / Common / DAL / BLL / App
│  └─ Ex15_Prism/               Ex15.Core / Modules.Products / PrismApp
└─ tests/
   ├─ Tests.Unit/
   └─ Tests.Integration/
```

每个示例都是自包含的：手写的 `ViewModelBase`、`RelayCommand` 等在各示例中各有一份副本，方便单独阅读，不必在项目之间跳转。
