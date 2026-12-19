# Ex02 TextBox 与 PasswordBox 的控件模板

> 对应教程：控件模板 → TextBox 的控件模板、PasswordBox 的控件模板

## 演示内容

- 左侧：教程中的 TextBox、PasswordBox 模板（圆角边框，鼠标悬停、获得键盘焦点、禁用三种状态）；读取 `Text` / `Password`，证明模板只改外观。
- 右上：故意不写 `PART_ContentHost` 的模板——文本看不到，也无法输入。
- 右下（扩展）：带放大镜图标和占位文字的搜索框模板，占位文字通过 `Tag` + `TemplateBinding` 传入，`Text` 为空时由触发器显示。

## 重点文件

- `MainWindow.xaml`

## 要点

- TextBox 和 PasswordBox 的模板结构相同：外层 `Border` + 名为 **`PART_ContentHost`** 的 `ScrollViewer`。
- `PART_xxx` 是控件代码与模板之间的约定：控件在 `OnApplyTemplate()` 中按名称查找这些元素。缺少必需的部件，控件就无法正常工作。
- 文本框不使用 `ContentPresenter`（它没有 `Content` 属性），文本编辑区由控件自己放入 `PART_ContentHost`。
- 想知道某个控件需要哪些部件，可以查看类上的 `[TemplatePart]` 特性，或参考 Ex01 第 3 页输出的默认模板。
