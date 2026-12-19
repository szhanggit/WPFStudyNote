# Ex05 数据绑定中的数据模板

> 对应教程：WPF 数据绑定 → 数据模板

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. ItemTemplate | 同一份 `ClassInfo` 列表：不用模板（显示类型名）、教程中的 `itemTemplate01`、卡片模板 `cardTemplate` |
| 2. ContentTemplate / HeaderTemplate | `ContentControl` 的 `Content` 绑定选中项、`ContentTemplate` 决定外观；`GroupBox` 的 `Header` + `HeaderTemplate`；`TabControl` 绑定集合，`ItemTemplate` 决定选项卡头，`ContentTemplate` 决定内容 |
| 3. Implicit templates | 一个列表中混合三种类型的对象，按 `DataType` 自动选择模板（不写 `x:Key` 的隐式模板） |

## 重点文件

- `MainWindow.xaml` — `Window.Resources` 中的所有 `DataTemplate`
- `Models.cs` — 数据类与测试数据

## 动手试试

1. 第 1 页：对比三个列表的显示效果，数据完全相同。
2. 第 2 页：在左侧选择不同班级，右侧卡片和 GroupBox 标题同步变化。
3. 第 3 页：观察每种类型使用了不同的外观。

## 要点

- 数据模板定义"一个数据对象应该怎样显示"，模板中的 `{Binding}` 以该数据对象为源。
- 数据模板应用在三类属性上：
  - 内容控件的 `ContentTemplate`（内容模板）；
  - 条目控件的 `ItemTemplate`（项模板）；
  - 带标题控件的 `HeaderTemplate`（头模板）。
- 指定 `DataType` 且不写 `x:Key` 的模板会自动应用到该类型的所有对象上。
- 更多模板内容（数据触发器、单元格模板、控件模板与数据模板的关系）见 `..\templateexs`。
