# Ex11 控件模板与数据模板的关系

> 对应教程：数据模板 → 控件模板与数据模板关系

## 演示内容

- 左侧 ListBox 同时使用三层模板，每层用不同颜色的边框标出：
  - 红色：`ListBox.Template`（列表本身的控件模板）；
  - 蓝色：`ItemContainerStyle` 中的 ListBoxItem 控件模板（项容器的外观）；
  - 绿色：`ItemTemplate` 数据模板（每个 `Course` 数据的外观）；
  - 橙色：数据模板里的按钮，又有自己的控件模板。
- 三个复选框分别开关每一层，观察各层负责的部分。
- 右侧按钮输出第一项的视觉树，并通过 `TemplatedParent` 标出每个元素来自哪个模板。

## 重点文件

- `MainWindow.xaml` — 四个模板
- `MainWindow.xaml.cs` — 切换模板、遍历视觉树

## 要点

- 控件外观 —— `ControlTemplate`；数据外观 —— `DataTemplate`。两者配合使用：例如 ListBox 用控件模板定义列表外观，用数据模板定义每一项的显示方式。
- 数据模板嵌套在控件模板中：内容控件的控件模板里有一个 `ContentPresenter`，它的 `ContentTemplate` 属性就是 `DataTemplate` 类型。
- 反过来，数据模板中也可以放控件，这些控件仍然使用各自的控件模板。
- 由模板创建的元素，其 `TemplatedParent` 指向模板的使用者：控件模板中的元素指向控件，数据模板中的元素指向 `ContentPresenter`。
