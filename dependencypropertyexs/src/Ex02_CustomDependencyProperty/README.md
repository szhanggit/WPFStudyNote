# Ex02 自定义依赖属性

> 对应教程：WPF 依赖属性 → 自定义依赖属性（基本步骤、定义代码）

## 演示内容

| 区域 | 内容 |
|---|---|
| 1. 作为绑定目标 | 教程中的 `UserInfo` 类；在代码中把 `userInfo.UserName` 绑定到 Label 的 `Content`（OneWay），输入文字后读取 `UserName`，发现它已自动更新 |
| 2. 作为绑定源 | 依赖属性与普通 CLR 属性对比：在代码中修改两者的值，只有依赖属性一侧的界面自动更新 |
| 3. 窗口上的依赖属性 | 在字段初始化器中一步完成声明和注册（`propdp` 代码片段的写法）；TextBlock 和 Slider 同时绑定它 |

## 重点文件

- `UserInfo.cs` — 定义依赖属性的四个步骤，每一步都有注释
- `MainWindow.xaml.cs` — 教程中的绑定代码；窗口上的 `ClickCount` 依赖属性

## 动手试试

1. 修改第一个文本框的内容，然后点击 "Read userInfo.UserName"。
2. 点击 "Set both UserName properties in C#"，只有左边变化。
3. 点击 "Click count + 1" 或拖动滑块，两者保持同步。

## 要点

定义依赖属性的四个步骤：

1. 所在类型继承自 `DependencyObject`；
2. 用 `public static readonly DependencyProperty XxxProperty` 声明；
3. 用 `DependencyProperty.Register(属性名, 属性类型, 所有者类型, 元数据)` 注册（可放在静态构造函数中，也可以直接写在字段初始化器里）；
4. 提供 CLR 包装属性，内部只调用 `GetValue` / `SetValue`。

注意：

- 绑定、样式、动画会直接调用 `SetValue`，**不经过包装属性**，所以不要在包装属性的 `set` 中写其他逻辑；需要在值变化时做事情，请使用属性元数据中的回调（见 Ex03）。
- 依赖属性的自动更新来自属性系统内置的变更通知机制，并不是双向绑定。
