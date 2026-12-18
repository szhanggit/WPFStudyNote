# Ex11 页面导航（ViewModel 优先）

> 教程扩展内容：单窗口多页面的导航（教程中"大学管理系统"主页的菜单与页面切换）

## 演示内容

- 左侧菜单 + 右侧 `ContentControl Content="{Binding CurrentPage}"`
- `App.xaml` 中的隐式 `DataTemplate` 把每个**页面 ViewModel 类型**映射到对应的 **View**
- 带参数导航：商品列表 → 商品详情（参数为商品 id）
- 返回（Back）：恢复之前的 ViewModel 实例，筛选文字仍在
- 生命周期：`HomeViewModel` 是 Transient（每次重新创建），`SettingsViewModel` 是 Singleton（保留状态和访问次数）

## 重点文件

- `Navigation/NavigationService.cs` — `NavigateTo<TViewModel>(parameter)`、`GoBack()`、返回栈；它完全不知道 View 的存在
- `Navigation/NavigationService.cs` 中的 `INavigationAware` — 页面进入 / 离开时的回调
- `App.xaml` — ViewModel → View 的映射
- `App.xaml.cs` — 用 DI 容器创建页面 ViewModel

## 要点

- **ViewModel 优先**：ViewModel 决定显示"什么"，DataTemplate 决定"怎么显示"。导航逻辑因此可以完全在单元测试中验证。
- 列表项中的按钮需要调用页面 ViewModel 的命令：`{Binding DataContext.OpenCommand, RelativeSource={RelativeSource AncestorType=UserControl}}`。
