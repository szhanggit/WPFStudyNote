# Ex06 Image 与 MediaElement

> 对应教程：WPF 控件 → Image 图像控件；特殊控件 → MediaElement 媒体控件

## 演示内容

| 选项卡 | 内容 |
|---|---|
| 1. Image sources | 教程中的三种图片路径：相对路径、`pack://application:,,,/`（生成操作 Resource）、`pack://siteoforigin:,,,/`（生成操作"内容"+ 复制到输出目录）；在 XAML 与代码中分别设置；打开本地图片文件（`CacheOption.OnLoad` 避免锁定文件） |
| 2. Stretch | `None` / `Fill` / `Uniform` / `UniformToFill` 四种拉伸方式对比；切换 `StretchDirection` 并改变容器大小 |
| 3. BitmapImage | `BeginInit` / `EndInit`；`DecodePixelWidth` 生成缩略图；`Rotation`；`CroppedBitmap` 裁剪；`FormatConvertedBitmap` 转灰度；显示像素尺寸、DPI、像素格式 |
| 4. MediaElement | `LoadedBehavior="Manual"` 后用 `Play` / `Pause` / `Stop` 控制；`Position` 进度条（可拖动定位）、`Volume`、`Balance`、`SpeedRatio`、`IsMuted`；`MediaOpened`、`MediaEnded`、`MediaFailed` 事件 |

## 重点文件

- `Ex06_ImageAndMedia.csproj` — 图片和音频的生成操作（Resource / Content）
- `Imgs/`、`Media/` — 为本示例生成的图片和音频，可自由使用
- `MainWindow.xaml.cs`

## 要点

- `Image` 的 `Source` 是 `ImageSource`（常用 `BitmapImage`）。`Stretch` 决定图片如何填充控件，`StretchDirection` 限制只放大或只缩小。
- pack URI 格式 `pack://授权/路径`：
  - `application:,,,` 访问编译进程序集的文件（生成操作 Resource）；
  - `siteoforigin:,,,` 访问程序启动目录下的文件（生成操作"内容"，复制到输出目录）。
- `MediaElement` 播放音频或视频，只能播放文件或网址，不能播放嵌入的资源，所以媒体文件要复制到输出目录。
- `LoadedBehavior` 必须为 `Manual` 才能在代码中调用 `Play` / `Pause` / `Stop`。
