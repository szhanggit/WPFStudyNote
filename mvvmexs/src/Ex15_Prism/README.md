# Ex15 Prism 8

> MVVM 框架之一：适合大型、模块化应用的完整框架

NuGet 包：`Prism.DryIoc` 8.1.97（MIT 许可；Prism 9 起改为双重许可）

## 项目结构

```
Ex15.Core               共享约定：区域名、对话框名、事件（StatusMessageEvent）
Ex15.Modules.Products   一个独立的模块：商品列表 / 详情页面、商品服务
Ex15.PrismApp           外壳程序（Shell）：主窗口、首页、确认对话框；加载模块
```

## 演示内容

| Prism 特性 | 说明 | 对应前面的例子 |
|---|---|---|
| `PrismApplication` | 启动流程：`RegisterTypes` → `ConfigureModuleCatalog` → `CreateShell` → `OnInitialized` | Ex10 的组合根 |
| `ViewModelLocator.AutoWireViewModel` | 按命名约定 `Views.XxxView → ViewModels.XxxViewModel` 自动创建并设置 DataContext | Ex10 的 ViewModelLocator |
| `BindableBase`、`DelegateCommand` | Prism 的 ViewModelBase 和 RelayCommand | Ex02、Ex03 |
| `ObservesProperty` / `ObservesCanExecute` | 属性变化时自动重新计算 CanExecute | Ex03 的 `RaiseCanExecuteChanged` |
| **区域 Region** + `RequestNavigate` | 模块把视图导航到外壳中的命名占位区域，并传递参数 | Ex11 |
| `INavigationAware` / `IConfirmNavigationRequest` | 进入 / 离开页面的回调；有未保存修改时询问是否离开 | Ex11 |
| 导航日志 `IRegionNavigationJournal` | 返回上一页 | Ex11 的返回栈 |
| `IDialogService` + `IDialogAware` | 按名称显示已注册的对话框，通过回调返回结果 | Ex12 |
| `IEventAggregator` + `PubSubEvent<T>` | 模块发布状态消息，外壳的状态栏订阅 | Ex09 |
| 模块 `IModule` | 功能独立成项目，由外壳加载 | — |

## 动手试试

1. Home → 点 "Say hello"，状态栏显示通过 EventAggregator 发布的消息。
2. Products → Delete → 弹出 Prism 对话框，Cancel 不删除。
3. Products → Open → 修改名称后直接点左侧 Home → 提示有未保存的修改（`IConfirmNavigationRequest`）。

## 重点文件

- `Ex15.PrismApp/App.xaml(.cs)`、`Views/ShellWindow.xaml`（`prism:RegionManager.RegionName`）
- `Ex15.Modules.Products/ProductsModule.cs`
- `Ex15.Modules.Products/ViewModels/ProductDetailViewModel.cs`
