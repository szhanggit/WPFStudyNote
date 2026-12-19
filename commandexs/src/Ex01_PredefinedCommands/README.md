# Ex01 预定义命令

> 对应教程：命令 Command → 命令介绍、预定义命令

## 演示内容

| 选项卡 | 知识点 |
|---|---|
| 1. Commands on editors | 菜单、工具栏、按钮只设置 `Command`，不写任何事件处理程序；`TextBox` / `RichTextBox` 自带 `CommandBinding`，按钮自动启用 / 禁用；`CommandTarget` 指定命令作用的目标 |
| 2. Command catalog | 通过反射列出五个预定义命令类（`ApplicationCommands`、`NavigationCommands`、`ComponentCommands`、`MediaCommands`、`EditingCommands`）中所有命令的文本和快捷键 |

## 重点文件

- `MainWindow.xaml` — 菜单项没有写 `Header`，却显示 "Cut  Ctrl+X"
- `MainWindow.xaml.cs` — 命令目录的反射代码

## 动手试试

1. 在第一个文本框中选中文字，观察菜单 / 工具栏中 Cut、Copy 变为可用；取消选择后又变为不可用。
2. 把焦点放在普通 `TextBox` 中，打开 Format 菜单：全部禁用，因为 `TextBox` 不处理 `EditingCommands`；把焦点移到 `RichTextBox` 后即可用。
3. 点击 "Copy from second box"：无论焦点在哪里，命令都作用于第二个文本框（`CommandTarget`）。

## 要点

- 预定义命令都是 `RoutedUICommand`，本身只"描述"一个操作（名称、文本、快捷键），**不包含实现**。
- 真正的实现来自命令路由途中找到的 `CommandBinding`。有的控件（如 `TextBox`）已经内置；没有内置的需要自己添加（见 Ex03）。
- 未设置 `CommandTarget` 时，命令发往拥有键盘焦点的元素。`Menu`、`ToolBar` 是独立的焦点范围（FocusScope），点击它们不会夺走编辑框的焦点。
