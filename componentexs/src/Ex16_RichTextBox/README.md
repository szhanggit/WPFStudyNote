# Ex16 RichTextBox 富文本框

> 对应教程：WPF 文本控件 → RichTextBox 富文本框（扩展：FlowDocument 文档模型）

## 演示内容

- **FlowDocument 内容**：
  - 块元素：`Paragraph`、`List`、`Table`、`BlockUIContainer`（放一个 Slider）；
  - 内联元素：`Bold`、`Italic`、`Underline`、`Run`（颜色）、`Span`、`LineBreak`、`Hyperlink`（`RequestNavigate` 中打开浏览器）、`InlineUIContainer`（文字中的按钮）；
  - `IsDocumentEnabled="True"` 让文档中的控件和超链接可以点击。
- **格式工具栏**：
  - `EditingCommands`：加粗、斜体、下划线、字号、对齐、项目符号、编号；
  - 撤销 / 重做；
  - 用 `CommandTarget` 指向 RichTextBox。
- **代码中设置格式**：`Selection.ApplyPropertyValue`（红字、高亮、字体）；`Selection.GetPropertyValue` 读取选中文字的格式（不一致时为 `UnsetValue`，显示为"mixed"）。
- **代码中构建内容**：添加段落、在光标处插入按钮、插入 3×3 表格。
- **加载 / 保存**：
  - 用 `TextRange.Save` / `Load` 以 Rtf / Xaml / Text 格式保存到内存或文件；
  - 读取纯文本 `TextRange.Text`；
  - `IsReadOnly`。

## 重点文件

- `MainWindow.xaml` — 文档内容和工具栏
- `MainWindow.xaml.cs` — 格式设置、动态内容、加载与保存

## 要点

- `RichTextBox` 编辑的是 `FlowDocument`，不是字符串，所以没有 `Text` 属性。读写内容要通过 `TextRange(Document.ContentStart, Document.ContentEnd)`。
- 文档由块元素（Block）组成，段落中包含内联元素（Inline）。
- 大部分格式功能可以直接使用 `EditingCommands`，RichTextBox 自带处理，并有默认快捷键（Ctrl+B / I / U 等）。
- 保存为 Text 会丢失全部格式；Rtf 能被 Word / 写字板打开，但不能保存托管的 WPF 控件。
