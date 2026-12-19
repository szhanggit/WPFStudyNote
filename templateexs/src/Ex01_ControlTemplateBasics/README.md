# Ex01 控件模板基础：Label、Button

> 对应教程：WPF 模板 → 模板介绍与分类；控件模板 → 控件模板创建与使用、Label 的控件模板、Button 的控件模板

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. Label template | 教程中的 `lblTemplate`：`TemplateBinding`、`ContentPresenter`、`ControlTemplate.Triggers`；与默认模板对比 |
| 2. Button templates | 教程中的 `btnTemplate01`（Rectangle + `TargetName`）；教程中的圆角按钮模板放进样式中；完全不像按钮的圆形播放按钮（行为不变） |
| 3. Inspect a template | 用 `XamlWriter` 输出当前 Windows 主题下各控件的默认模板，方便学习和改写 |

## 重点文件

- `MainWindow.xaml` — 所有模板
- `MainWindow.xaml.cs` — `XamlWriter.Save(control.Template)`

## 动手试试

1. 第 2 页：把鼠标移到各按钮上、按下鼠标，对比 resourceexs Ex06 第 2 页（样式触发器改不了默认按钮的背景）。
2. 第 3 页：依次选择各控件，查看默认模板中的 `PART_` 命名元素和触发器。

## 要点

- WPF 有三种模板，都继承自 `FrameworkTemplate`：
  - **控件模板** `ControlTemplate`：控件的外观；
  - **数据模板** `DataTemplate`：数据的外观；
  - **面板模板** `ItemsPanelTemplate`：列表项的布局。
- 修改控件模板前先了解控件的组成（视觉树）。例如 Button = 边框（Border / ButtonChrome）+ 内容容器（`ContentPresenter`）+ 文本（`TextBlock`）。
- 使用步骤：在资源中创建 `ControlTemplate` 并设置 `x:Key` → 赋给控件的 `Template` 属性（或在样式中用 Setter 设置）。
- `{TemplateBinding 属性}` 把模板内元素的属性绑定到控件自身的属性，让模板仍然尊重使用者设置的 `Background`、`Padding` 等。
- 模板触发器中用 `TargetName` 修改模板内部的命名元素。
- 模板只改变外观，不改变行为：`Click`、`Command`、`IsPressed` 照常工作。
