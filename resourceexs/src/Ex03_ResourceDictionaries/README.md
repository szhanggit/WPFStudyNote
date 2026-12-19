# Ex03 资源字典与主题切换

> 对应教程：WPF 资源与样式 → WPF 资源字典

## 演示内容

| 区域 | 内容 |
|---|---|
| 1. Theme switching | `Themes/Light.xaml`、`Themes/Dark.xaml` 两个资源字典定义相同的 key；运行时替换 `Application.Resources.MergedDictionaries` 中的主题字典，整个窗口随之变化 |
| 2. Shared dictionary | 教程中的 `res/fontRes.xaml`：在 `App.xaml` 中合并，所有窗口都能使用其中的画刷和样式 |
| 3. 合并到单个元素 | 在某个 StackPanel 的 `Resources` 中合并字典，只影响该元素及其子元素 |
| 4. 在代码中加载 | 用 pack URI `pack://application:,,,/程序集名;component/路径` 加载字典并列出 key |

## 重点文件

- `res/fontRes.xaml` — 教程中的资源字典文件
- `Themes/Light.xaml`、`Themes/Dark.xaml` — 两套主题
- `App.xaml` — `ResourceDictionary.MergedDictionaries`
- `MainWindow.xaml.cs` — 替换合并字典、pack URI

## 动手试试

1. 点击 Light / Dark 切换主题，观察左上方列出的合并字典。
2. 注意右侧第 3 部分的方框始终是深色。

## 要点

- 资源字典文件是一个根元素为 `ResourceDictionary` 的 XAML 文档，专门用来存放资源（画刷、样式、模板……），可以在多个页面之间共享。
- 把字典合并到应用程序资源中，整个项目都能使用；合并到某个元素中，只有该元素范围内可用。
- 需要在运行时切换的资源（主题、皮肤）必须用 `DynamicResource` 引用。
- 合并字典中后添加的字典优先；元素自身定义的资源优先于合并进来的资源。
