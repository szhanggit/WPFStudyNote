# Ex06 值转换器与数据验证

> 对应教程：数据绑定（扩展内容：转换器和三种验证方式）

## 演示内容

| 选项卡 | 知识点 |
|---|---|
| 1. Converters | `IValueConverter`：bool → Visibility（带 `Invert` 选项）、int → Brush、双向转换器（摄氏 ↔ 华氏）；`IMultiValueConverter` + `MultiBinding`；不需要转换器时用 `StringFormat` |
| 2. ValidationRule | 在 XAML 的 Binding 上挂 `AgeRangeRule`；校验失败时值**不会写入** ViewModel |
| 3. IDataErrorInfo | ViewModel 通过索引器 `this[propertyName]` 返回错误；绑定需加 `ValidatesOnDataErrors=True` |
| 4. INotifyDataErrorInfo | 一个属性可有多条错误；由 ViewModel 主动推送 `ErrorsChanged`；跨字段校验（确认密码）；`HasErrors` 控制提交按钮 |

## 重点文件

- `Converters/Converters.cs`
- `Validation/AgeRangeRule.cs`
- `ViewModels/ValidatableViewModelBase.cs` — 可复用的 `INotifyDataErrorInfo` 基类
- `ViewModels/RegisterViewModel.cs`
- `App.xaml` — 全局的 `Validation.ErrorTemplate`（红框 + 错误文字）和错误提示 ToolTip

## 三种验证方式对比

| | ValidationRule | IDataErrorInfo | INotifyDataErrorInfo |
|---|---|---|---|
| 规则写在 | View（XAML） | ViewModel | ViewModel |
| 每个属性的错误数 | 1 | 1 | 多条 |
| 异步 / 跨字段 | 不方便 | 不方便 | 支持 |
| ViewModel 能否知道有错误 | 不能 | 能 | 能（`HasErrors`） |

推荐在 MVVM 中使用 **INotifyDataErrorInfo**（CommunityToolkit 的 `ObservableValidator` 也是基于它，见 Ex14）。
