# Ex07 字体图标

> 对应教程：WPF 模板 → 字体图标

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. Icon gallery | 列出字体中的全部 12 个图标及其 Unicode 编码；用滑块和下拉框调整大小和颜色，图标始终清晰 |
| 2. Using icons | 在 XAML 中用 `&#xE6CC;` 引用图标（教程中的 `fontStyle`）；带图标的按钮样式（`Content` = 图标，`Tag` = 文字）；在 C# 中设置字体和图标；Windows 自带的图标字体 Segoe MDL2 Assets |

## 重点文件

- `Fonts/DemoIcons.ttf` — 为本示例专门生成的图标字体（对勾、叉号、刷新、教师、学生、主页、星、心、搜索、设置、删除、邮件），可自由使用
- `Ex07_FontIcons.csproj` — `<Resource Include="Fonts\DemoIcons.ttf" />`
- `App.xaml` — 字体引用语法、`fontStyle` 样式
- `MainWindow.xaml.cs` — 在代码中创建 `FontFamily`

## 要点

- 字体图标把图标当作字体中的字符处理，大小、颜色可以随意调整，并减少图片资源的使用。每个图标对应一个 Unicode 编码（通常位于私有区 U+E000–U+F8FF）。
- 使用步骤：
  1. 从图标网站（如 iconfont.cn、Font Awesome、Material Icons）下载 `.ttf` 文件；
  2. 添加到项目中，**生成操作设为 Resource**；
  3. 用 `"/程序集名;component/文件夹/#字体名称"` 引用。注意 `#` 后面是字体文件内部的**字体族名称**，不是文件名；
  4. 在 XAML 中用 `&#xE6CC;`，在 C# 中用 `"\uE6CC"` 显示图标。
- 字体图标的不足是只能单色；需要彩色图标时可使用图片或 `Path` 矢量图形。
