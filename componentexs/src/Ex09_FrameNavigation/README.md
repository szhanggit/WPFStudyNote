# Ex09 Frame 导航框架与 Page

> 对应教程：WPF 布局控件 → Frame 导航框架控件

## 演示内容

- 右侧 `Frame` 的初始页面由 `Source="Pages/RoleInfoPage.xaml"` 指定，`NavigationUIVisibility="Visible"` 显示自带的前进 / 后退栏。
- 左侧按钮演示教程中的四种导航方式：
  1. `Navigate(new Uri(...))` —— 按 URI，每次新建页面实例；
  2. `Navigate(new UserInfoPage())` —— 按对象；
  3. `NavigationService.Navigate(page, extraData)` —— 同时传递数据，在 `LoadCompleted` / `Navigated` 中通过 `e.ExtraData` 取得；
  4. `framePage.Content = page` —— 直接设置内容。
- 页面内的 `Hyperlink` 不写代码即可导航；页面中用自己的 `NavigationService.GoBack()` 返回。
- 后退、前进、刷新；列出 `BackStack` / `ForwardStack`。
- 事件日志：`Navigating`（可以 `e.Cancel` 取消，勾选复选框试试）→ `Navigated` → `LoadCompleted`。

## 重点文件

- `MainWindow.xaml(.cs)` — Frame、四种导航方式、事件
- `Pages/RoleInfoPage.xaml`、`Pages/UserInfoPage.xaml`、`Pages/MenuInfoPage.xaml` — 三个页面

## 要点

- `Frame` 是支持导航的内容控件（父类 `ContentControl`），用于显示页面并支持多页面导航。
- 常用属性：`Source`（当前内容的 URI）、`NavigationUIVisibility`、`BackStack` / `ForwardStack`（导航历史）、`NavigationService`（导航服务）。
- 按 URI 导航每次都会新建页面；按对象导航时，日志中保存的是该对象本身，后退时还是原来的实例（输入的内容还在）。
- `Page` 只能放在 `Frame` 或 `NavigationWindow` 中显示，不能像 `Window` 一样单独 `Show()`。
