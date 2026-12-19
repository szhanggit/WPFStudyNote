# Ex04 两棵树的用途（扩展）

> 对应教程：视觉树与逻辑树 → 两棵树介绍（逻辑树用于属性继承、资源查找；视觉树用于渲染、事件路由、命中测试）

教程用文字说明了两棵树各自的用途，本例把这些用途逐一做成可以操作的演示。

## 演示内容

| 选项卡 | 用到的树 | 内容 |
|---|---|---|
| 1. Logical tree at work | 逻辑树 | 在外层 StackPanel 上设置一次 `FontSize`、`Foreground`、`DataContext`，所有子元素自动继承；`DynamicResource` 从元素开始向上查找资源，在面板上添加同名资源后立即生效 |
| 2. Hit testing | 视觉树 | `VisualTreeHelper.HitTest` 列出点击位置下的**所有**元素；`IsHitTestVisible`；`Background="{x:Null}"` 与 `Transparent` 的区别 |
| 3. Visuals that are not elements | 视觉树 | 用 `DrawingVisual` 绘制圆点：它们只存在于视觉树中，可以渲染和命中测试，但逻辑树中看不到 |

## 重点文件

- `MainWindow.xaml` — 第 1 页使用 `TextElement.FontSize` 等可继承属性
- `MainWindow.xaml.cs` — 命中测试回调
- `DotsHost.cs` — 重写 `VisualChildrenCount` / `GetVisualChild`，把 `DrawingVisual` 加入视觉树

## 动手试试

1. 第 1 页：拖动滑块、切换颜色、切换 DataContext、替换资源，观察右侧所有子元素一起变化。
2. 第 2 页：点击矩形和椭圆重叠处，列表中两者都出现；取消勾选 "Ellipse IsHitTestVisible" 再点。
3. 第 2 页：点击红框内部（背景为 null）什么也命中不到；点击绿框内部（背景透明）能命中 Border。
4. 第 3 页：添加几个圆点，比较视觉子元素数量与逻辑子元素数量。

## 要点

- 依赖属性值继承、`DataContext` 继承、资源查找都沿**逻辑树**进行。
- 渲染、命中测试、路由事件都基于**视觉树**。
- `Background` 为 `null` 的区域不参与命中测试；需要"看不见但能点"时用 `Transparent`。
