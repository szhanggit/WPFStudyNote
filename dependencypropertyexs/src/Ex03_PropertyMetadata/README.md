# Ex03 属性元数据：回调、强制、验证、只读（扩展）

> 对应教程：WPF 依赖属性 → 自定义依赖属性（"属性元数据：默认值，如果值改变后要执行回调，还可以提供回调"）

教程在注册依赖属性时提到了元数据和回调，本例把元数据的各个部分完整地演示出来。

## 演示内容

自定义元素 `LevelMeter`（进度条样式的仪表）有 `Minimum`、`Maximum`、`Value` 三个依赖属性和一个只读依赖属性 `Percent`：

| 元数据部分 | 本例中的用法 |
|---|---|
| 默认值 | `Value` 默认 0，`Maximum` 默认 100 |
| `FrameworkPropertyMetadataOptions.AffectsRender` | 值变化后自动重绘 |
| `FrameworkPropertyMetadataOptions.BindsTwoWayByDefault` | 绑定 `Value` 时不写 `Mode` 也是双向 |
| `PropertyChangedCallback` | 值变化后更新 `Percent`；范围变化后重新强制 `Value` |
| `CoerceValueCallback` | 把 `Value` 限制在 `Minimum`–`Maximum` 之间；`Maximum` 不小于 `Minimum` |
| `ValidateValueCallback` | 拒绝 `NaN` 和无穷大，`SetValue` 抛出 `ArgumentException` |
| 只读依赖属性 | `RegisterReadOnly` 返回 `DependencyPropertyKey`，只有持有 key 的类内部才能设置 |

右侧日志显示各个回调的调用顺序。

## 重点文件

- `LevelMeter.cs` — 所有元数据和回调
- `MainWindow.xaml` — 拖动滑块；`Value` 的绑定没有写 `Mode=TwoWay`

## 动手试试

1. 依次点击 "Value = 150" 和 "Maximum = 200"：`Value` 先被强制为 100，扩大范围后自动恢复为 150（WPF 记住了请求的原始值）。
2. 点击 "Value = NaN"，查看验证失败的异常。
3. 点击 "Try to set Percent"，只读属性无法从外部设置。
4. 把 `Minimum` 拖到比 `Value` 大，观察 `Value` 被强制。

## 要点

- 回调执行顺序：**Validate → Coerce → Changed**。
- 强制（Coerce）不会丢失原始值，依赖的属性变化后调用 `CoerceValue(属性)` 即可重新计算。
- 验证回调是静态的，只能看到值本身，适合检查"这个值在任何情况下都不合法"；与其他属性有关的约束放在强制回调里。
