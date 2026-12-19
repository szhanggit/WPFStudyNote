# Ex01 资源基础：资源的层次、静态资源与动态资源

> 对应教程：WPF 资源与样式 → WPF 资源（资源系统介绍、资源使用、资源分类）

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. Lookup order | 教程中的例子：窗口级资源（画刷、字符串 `sys:String`、数字、`Thickness`）、控件级资源（`Button.Resources` 覆盖同名资源）、应用程序级资源（`App.xaml`）；`FindResource` / `TryFindResource` |
| 2. StaticResource vs DynamicResource | 两个 Label 使用同一个 key：替换资源后只有 `DynamicResource` 的那个更新；修改画刷对象本身时两者的区别；何时使用动态资源 |

## 重点文件

- `App.xaml` — 应用程序级资源
- `MainWindow.xaml` — 窗口级、控件级资源；静态 / 动态引用
- `MainWindow.xaml.cs` — 在代码中查找、替换、修改资源

## 动手试试

1. 第 1 页：比较两个按钮的背景色——同一个 key `btnbgColor`，第二个按钮在自己的资源中重新定义了它。
2. 第 2 页：多次点击 "Replace the resource…"，只有下面的 Label 变色。
3. 重新启动程序，先点击 "Modify the existing brush's Color"，两个 Label 都会变色。

## 要点

- 资源的优点：**高效**（一处定义多处复用）、**可维护**（便于修改）、**适应性**（可以动态修改）。
- 每个元素都有 `Resources` 属性（`ResourceDictionary`），资源可以是任意类型的对象，通过 `x:Key` 索引。
- 查找顺序：**控件内部 → 窗口级 → 应用程序级 → 系统资源**。只要不在同一个集合中重复使用同一个 key，就可以在不同层级重用 key。
- `StaticResource`：加载 XAML 时查找一次，之后不再访问；`DynamicResource`：运行时保持对 key 的引用，资源被替换后自动更新。
