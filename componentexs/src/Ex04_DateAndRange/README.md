# Ex04 DatePicker、Calendar、Slider、ProgressBar

> 对应教程：WPF 控件 → DatePicker 日期控件、Calendar 月历控件、Slider 滑块、ProgressBar 进度条

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. DatePicker and Calendar | DatePicker：`DisplayDate`、`DisplayDateStart` / `DisplayDateEnd`（本月和下月）、`FirstDayOfWeek`、`IsTodayHighlighted`、`SelectedDateFormat`、`BlackoutDates`（本月周末不可选）；读取 `SelectedDate` 与 `Text`。Calendar：`SelectionMode`、`DisplayMode` 切换；教程中的 `SelectedDatesChanged` 例子：取第一个和最后一个选中日期作为起止时间 |
| 2. Slider | 教程中的滑块（刻度、选择范围、`IsSnapToTickEnabled`、`LargeChange`），并绑定到文字的 `FontSize`；三个滑块组成的 RGB 调色器（`ValueChanged`）；竖向滑块 |
| 3. ProgressBar | 教程中的竖向进度条；滑块控制进度、`ValueChanged` 显示新旧值；`IsIndeterminate` |

## 重点文件

- `MainWindow.xaml`
- `MainWindow.xaml.cs`

## 要点

- `DatePicker` 选择单个日期：`SelectedDate` 是 `DateTime?`（清空时为 `null`），`Text` 是格式化后的文本。
- `Calendar` 可选择日期或日期范围：`SelectionMode` = `None` / `SingleDate` / `SingleRange` / `MultipleRange`；`DisplayMode` = `Month` / `Year` / `Decade`。
- `Slider`、`ProgressBar` 都继承自 `RangeBase`：`Minimum`、`Maximum`、`Value`、`ValueChanged`。
- `ProgressBar.IsIndeterminate = true` 用于无法估计时长的操作。
- 示例中的日期都以"今天"为基准在代码中设置，任何时候运行都有效。
