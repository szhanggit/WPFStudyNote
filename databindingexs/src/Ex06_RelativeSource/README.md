# Ex06 相对绑定 RelativeSource

> 对应教程：WPF 数据绑定 → 相对绑定（Self、TemplatedParent、FindAncestor、PreviousData）

本例全部用 XAML 完成，代码后台为空。

## 演示内容

| 选项卡 | 关系 | 内容 |
|---|---|---|
| 1. Self | 自身 | 教程中的 `txt01` 显示自己的 `Name`；矩形的 `Height` 绑定自己的 `Width`；`ToolTip` 显示自己的文本 |
| 2. TemplatedParent | 模板父级 | 控件模板中用 `{Binding ..., RelativeSource={RelativeSource TemplatedParent}}` 读取按钮自己设置的 `BorderBrush`；与 `TemplateBinding` 对比 |
| 3. FindAncestor | 父级元素 | 教程中的嵌套布局，用 `AncestorLevel` 找到第 1、2 层 Grid；简写 `RelativeSource AncestorType=Window` |
| 4. PreviousData | 同级的上一个数据项 | 教程中的城市列表；扩展：用 `MultiBinding` + 转换器与上一个价格比较涨跌 |

## 重点文件

- `MainWindow.xaml` — 四种相对绑定
- `Converters.cs` — 比较当前值与上一个值的 `IMultiValueConverter`

## 动手试试

1. 第 1 页：拖动滑块，矩形始终是正方形。
2. 第 3 页：对照布局，确认 `AncestorLevel=1` 是最近的 `grid03`，`AncestorLevel=2` 是 `grid02`。
3. 第 4 页：右侧列表每一行都显示相对于上一行的涨跌。

## 要点

- `RelativeSource` 通过"目标元素与源的位置关系"来指定绑定源。
- `TemplateBinding` 是 `RelativeSource TemplatedParent` 的简写，性能更好，但只能单向、不能用转换器。
- `FindAncestor` 中 `AncestorLevel` 从 1 开始，1 表示最近的一层。
- `PreviousData` 只能在条目控件的项模板中使用。
