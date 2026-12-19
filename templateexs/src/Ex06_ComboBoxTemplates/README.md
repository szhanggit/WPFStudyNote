# Ex06 ComboBox 的控件模板和项的控件模板

> 对应教程：控件模板 → ComboBox 的控件模板和项的控件模板

## 演示内容

- 默认 ComboBox 与自定义模板 ComboBox 对比；
- 自定义模板 + `IsEditable="True"`（使用 `PART_EditableTextBox`）；
- 自定义模板 + `ItemTemplate`：选中框里也显示色块，因为 `ContentPresenter` 使用了 `SelectionBoxItemTemplate`；
- 教程中的 ComboBoxItem 模板（悬停、选中、键盘焦点等多种组合状态的 `MultiTrigger`）；
- 右侧说明模板的组成，下方实时显示选中值。

## 重点文件

- `MainWindow.xaml` — `ComboBoxToggleButton`、`myCombo`、`myComboItem` 三个样式
- `MainWindow.xaml.cs` — 数据与选中值显示

## 要点

- ComboBox 模板的组成：
  - 覆盖整个控件的 `ToggleButton`：`IsChecked` 与 `IsDropDownOpen` 双向绑定；
  - **`PART_Popup`** 下拉弹出层，其中的 `ItemsPresenter` 显示各项；
  - 显示当前选中项的 `ContentPresenter`：`Content="{TemplateBinding SelectionBoxItem}"`；
  - 可编辑时使用的 **`PART_EditableTextBox`**。
- 教程原模板使用了 `theme:SystemDropShadowChrome`（需要引用 `PresentationFramework.Aero2` 程序集）；本例改用 `DropShadowEffect`，效果相同、无需额外引用。
- 项容器 `ComboBoxItem` 的外观同样通过 `ItemContainerStyle` 设置。
