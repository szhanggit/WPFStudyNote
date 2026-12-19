# Ex13（扩展）模板选择器与层级数据模板

> 扩展内容，教程中没有对应章节。是数据模板的进阶用法，实际项目中很常用。

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. DataTemplateSelector | 聊天列表：自己的消息、别人的消息、系统消息分别使用完全不同的模板，由 `ChatTemplateSelector` 在代码中选择；可以发送新消息 |
| 2. Templates by type, StyleSelector | 教师和学生混在一个集合中，两个隐式数据模板按**类型**自动匹配；`StyleSelector` 按行号为项容器选择不同样式（隔行变色） |
| 3. HierarchicalDataTemplate | 学校 → 院系 → 班级三级对象生成 TreeView；可以向选中的院系添加班级；同样的方法用数据生成多级菜单 |

## 重点文件

- `Selectors.cs` — `ChatTemplateSelector`（继承 `DataTemplateSelector`）、`AlternateRowStyleSelector`（继承 `StyleSelector`）
- `Models.cs` — 各页使用的数据类
- `MainWindow.xaml` — 模板与选择器的声明
- `MainWindow.xaml.cs` — 示例数据

## 要点

- 选择数据模板的几种方式：
  - 按**类型**选择：隐式数据模板（`DataType`，不写 `x:Key`），不需要写代码；
  - 按**数据的值**、外观差异不大：`DataTrigger`；
  - 按**数据的值**、布局完全不同：`DataTemplateSelector`。
- 模板选择器的属性：`ItemTemplateSelector`、`ContentTemplateSelector`、`CellTemplateSelector`；项容器样式选择器：`ItemContainerStyleSelector`。
- 选择器只在创建容器时运行，数据变化后不会自动重新选择。
- `HierarchicalDataTemplate` = 数据模板 + `ItemsSource`：既说明当前节点如何显示，也指明子节点集合在哪里。用于 `TreeView`、`Menu` 等 `HeaderedItemsControl`。
