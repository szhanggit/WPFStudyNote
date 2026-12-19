# Ex13 Menu、ContextMenu、ToolBar、StatusBar

> 对应教程：WPF 菜单与工具栏 → Menu 菜单、ContextMenu 上下文菜单、ToolBar 工具栏、StatusBar 状态栏

## 演示内容

- **Menu**：
  - 访问键（`_File`）、`Separator`、子菜单、禁用项；
  - 菜单图标（`MenuItem.Icon` 放 `Image`，图片生成操作为 Resource）；
  - 绑定内置命令 `New` / `Open` / `Save`，快捷键文字（`InputGestureText`）自动显示，按 Ctrl+N 等也能执行；
  - `IsCheckable` / `IsChecked`：显示或隐藏工具栏和状态栏；
  - 教程中的动态菜单：从扁平的 `MenuInfo` 列表（`ParentId` 关联父级）**递归**创建 `MenuItem`；
  - 扩展：同样的数据转为树形结构，用 `HierarchicalDataTemplate` 生成菜单。
- **ContextMenu**：文本框右键菜单（内置的剪切 / 复制 / 粘贴 / 全选命令 + 自定义项）；另一个元素上带勾选项的右键菜单。
- **ToolBar / ToolBarTray**：两行（`Band`）、同一行中的顺序（`BandIndex`）；工具栏中放按钮、切换按钮、下拉框；`ToolBar.OverflowMode`（Always / Never），窗口变窄时多余的项进入溢出菜单。
- **StatusBar**：教程中的写法——`ItemsPanel` 设为 Grid，`StatusBarItem` 用 `Grid.Column` 分栏；显示状态文字、进度条、光标行列号。

## 重点文件

- `Models.cs` — `MenuInfo`、`MenuNode` 与递归建树
- `MainWindow.xaml`
- `MainWindow.xaml.cs` — 递归添加菜单、命令处理
- `Imgs/` — 菜单和工具栏图标（为本示例生成）

## 要点

- `Menu` 一般放在窗口顶部（DockPanel 顶部），其中的项是 `MenuItem`（`HeaderedItemsControl`），可以无限嵌套。
- `InputGestureText` 只负责显示，真正的快捷键要靠命令（`Command`）或 `InputBindings`。
- `ContextMenu` 设置在元素的 `ContextMenu` 属性上，右键时弹出。
- `ToolBar` 需放在 `ToolBarTray` 中才能拖动、分行；`StatusBar` 默认用 DockPanel 排列，改为 Grid 可以更精确地控制每一栏的宽度。
