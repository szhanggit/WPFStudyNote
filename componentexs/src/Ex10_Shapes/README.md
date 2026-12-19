# Ex10 形状：Rectangle、Ellipse、Polygon、Path

> 对应教程：WPF 形状元素 → Shape 形状基类、Rectangle 矩形、Ellipse 椭圆、Polygon 多边形、Path 路径

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. Rectangle and Ellipse | 教程中的两侧半圆矩形和圆角矩形（`RadiusX` / `RadiusY`）；用 Rectangle 做 Label 模板的边框和背景；椭圆、正圆、圆环、渐变圆；`StrokeDashArray`、线帽、`Line`、`Polyline` |
| 2. Polygon | 教程中的三角形、矩形、"T" 字形；自相交多边形在 `FillRule="EvenOdd"` 与 `Nonzero` 下的区别 |
| 3. Path | 教程中的两条路径（圆弧、贝塞尔曲线）；输入 `Data` 即时绘制（`Geometry.Parse`），附心形、箭头、圆环、波浪四个示例；路径标记语法速查 |

## 重点文件

- `MainWindow.xaml`
- `MainWindow.xaml.cs` — 解析并绘制路径

## 要点

- `Shape` 是形状元素的抽象基类（命名空间 `System.Windows.Shapes`），常用属性：`Stroke`（边框画刷）、`Fill`（填充画刷）、`StrokeThickness`。
- `Rectangle`：矩形，`RadiusX` / `RadiusY` 设置圆角；常用作其他控件模板或数据模板的边框和背景。
- `Ellipse`：椭圆或圆，可做圆形背景、圆环。
- `Polygon`：由 `Points` 顶点集合构成的闭合多边形。
- `Path`：绘制一系列相互连接的直线和曲线，`Data` 描述形状。"外形描述"语法：移动指令（M）+ 绘制指令（L H V C Q S T A）+ 关闭指令（Z）。常用于在控件模板中绘制图标和不规则形状。
