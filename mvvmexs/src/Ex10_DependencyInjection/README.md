# Ex10 依赖注入 DI

> 教程扩展内容：用 `Microsoft.Extensions.DependencyInjection` 创建和组装对象

NuGet 包：`Microsoft.Extensions.DependencyInjection`

## 演示内容

1. **构造函数注入**：`MainWindow(MainViewModel)` → `MainViewModel(IGreetingService, ...)` → `GreetingService(IClock)`，整条依赖链由容器自动创建。
2. **三种生命周期**：点击 "Open child window" 多开几个子窗口，比较 id：
   - `Singleton`：整个程序只有一个实例
   - `Scoped`：同一作用域（这里是每个子窗口）内共享，不同窗口不同
   - `Transient`：每次请求都创建新实例
3. **ViewModelLocator**：由 XAML 创建的 UserControl（`ClockView`）通过 `App.xaml` 中的 Locator 资源从容器获取 ViewModel。

## 重点文件

- `App.xaml.cs` — 组合根（Composition Root）：唯一配置所有注册的地方；不使用 `StartupUri`
- `Services/ChildWindowFactory.cs` — 为每个窗口创建 DI 作用域，窗口关闭时释放
- `ViewModelLocator.cs`、`Views/ClockView.xaml`

## 要点

- ViewModel 只依赖**接口**，不关心实现类和创建方式 → 可替换、可测试。
- ViewModelLocator 本质上是"服务定位器"，只在 View 边界使用，其余地方优先使用构造函数注入。
