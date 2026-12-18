# Ex05 事件绑定到命令、行为 Behavior 与 PasswordBox 绑定

> 对应教程：事件绑定到命令实现（Microsoft.Xaml.Behaviors.Wpf）、附加属性（PasswordBox 的密码绑定）

NuGet 包：`Microsoft.Xaml.Behaviors.Wpf`（替代已过时的 `System.Windows.Interactivity`）

## 演示内容

1. **事件 → 命令**：`i:EventTrigger` + `i:InvokeCommandAction`
   - 窗口 `Loaded` → `LoadedCommand`
   - `ListBox` 双击（ListBox 没有 Command 属性）→ `OpenItemCommand`，参数为选中项
   - 窗口 `Closing` + `PassEventArgsToCommand="True"` → ViewModel 可以取消关闭
2. **EventArgsConverter**：把 `MouseEventArgs` 转换成坐标 `Point` 再交给 ViewModel
3. **CallMethodAction**：不用命令，直接调用 ViewModel 的公共方法
4. **PasswordBox 绑定**（`Password` 不是依赖属性，不能直接绑定）
   - 方式一：附加属性 `PasswordBoxHelper.Password`
   - 方式二：`Behavior<PasswordBox>`
5. **自定义行为**：`SelectAllOnFocusBehavior`（获得焦点时全选文本）

## 重点文件

- `Helpers/PasswordBoxHelper.cs` — 注意默认值为 `null` 的原因（见注释）以及防止循环更新的标志
- `Behaviors/*.cs` — `OnAttached` / `OnDetaching`
- `MainWindow.xaml` — 所有 `i:` 写法；代码后台为空

## 要点

- 纯界面逻辑（全选、焦点等）放在 Behavior 中，既不污染 ViewModel，也不必在每个窗口重复写代码后台。
- 把密码作为字符串绑定到 ViewModel 是一种权衡：方便，但密码会以明文字符串留在内存中。
