# Ex04 在自定义控件中使用依赖属性（扩展）

> 对应教程：WPF 依赖属性 → 依赖属性介绍（应用：数据绑定、样式、动画）、自定义依赖属性

自己编写控件时，对外公开的属性几乎都应该是依赖属性，否则使用者无法绑定、设置样式或做动画。本例编写两个控件来说明这一点。

## 演示内容

| 控件 | 内容 |
|---|---|
| `NumericUpDown`（UserControl） | `Value`、`Minimum`、`Maximum`、`Step` 四个依赖属性；`Value` 默认双向绑定并强制在范围内；值变化时触发冒泡路由事件 `ValueChanged` |
| `RatingControl`（纯代码） | `Rating`、`MaxStars`、`StarBrush` 依赖属性，在属性变化回调中重建 / 重绘星星；用 Style 设置 `MaxStars` 和 `StarBrush` |

窗口把这两个控件绑定到 `OrderLine` 数据对象，合计金额自动计算。

## 重点文件

- `Controls/NumericUpDown.xaml` — 控件内部用 `ElementName=root` 绑定自己的依赖属性
- `Controls/NumericUpDown.xaml.cs` — 依赖属性 + 路由事件
- `Controls/RatingControl.cs` — 属性变化回调驱动界面
- `MainWindow.xaml` — 像使用内置控件一样使用它们

## 动手试试

1. 点击上下箭头（可以按住不放），或直接在框中输入数字；超出范围的值会被强制。
2. 点击星星修改评分，两个评分控件同步（都绑定 `Rating`）。
3. 观察底部日志：`ValueChanged` 是路由事件，Grid 上一个处理程序就能收到两个控件的事件。

## 要点

- 控件内部**不要**设置 `DataContext = this`，否则外部写的 `Value="{Binding Quantity}"` 会去控件自身上找 `Quantity` 而失败。内部元素用 `ElementName` 或 `RelativeSource` 绑定控件自己的属性。
- 依赖属性 + `BindsTwoWayByDefault` 让使用者不必写 `Mode=TwoWay`，行为与 `TextBox.Text` 一致。
