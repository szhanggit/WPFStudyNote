# Ex07 绑定的常用扩展功能（扩展）

> 对应教程：WPF 数据绑定（扩展内容）

教程介绍了绑定的基本用法，本例补充实际开发中几乎每天都会用到的绑定功能。

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. Formatting and fallbacks | `StringFormat`（日期、数字、货币、`{}` 转义）、`ContentStringFormat`；`TargetNullValue`（源为 null 时显示）；`FallbackValue`（绑定失败时显示）；`Delay`（停止输入一段时间后才更新源） |
| 2. Converters | 自定义 `IValueConverter` + `ConverterParameter`（分数 → 颜色）；双向转换器（摄氏度 ⇄ 华氏度）；内置的 `BooleanToVisibilityConverter` |
| 3. MultiBinding | 多个源 → 一个目标：`IMultiValueConverter` 计算 BMI；`MultiBinding` + `StringFormat` |
| 4. Validation basics | `ValidatesOnExceptions`：属性 setter 抛出的异常变成验证错误；读取 `Validation.Errors` |

## 重点文件

- `Converters.cs` — 三个转换器
- `Person.cs` — 数据对象（`Age` 在非法时抛出异常）
- `MainWindow.xaml` — 全部绑定写法

## 动手试试

1. 第 1 页：切换昵称为 null，观察 `TargetNullValue`；在最下面的文本框中快速输入，停顿约 0.8 秒后源才更新。
2. 第 2 页：拖动分数滑块跨过 60；在华氏度文本框中输入数字，摄氏度滑块跟着动。
3. 第 4 页：输入 200 或字母，文本框出现红框和错误信息，对象中的值保持不变。

## 要点

- `TargetNullValue` 与 `FallbackValue` 的区别：前者是"拿到了值，但值是 null"，后者是"根本拿不到值"（路径错误、转换失败等）。
- 转换器的 `ConvertBack` 返回 `DependencyProperty.UnsetValue` 表示"这次不更新源"。
- 验证规则、`IDataErrorInfo`、`INotifyDataErrorInfo` 的完整演示见 `..\mvvmexs\src\Ex06_ConvertersValidation`。
