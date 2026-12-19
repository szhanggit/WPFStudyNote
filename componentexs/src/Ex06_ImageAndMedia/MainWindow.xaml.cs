using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;

namespace Ex06_ImageAndMedia;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _posTimer = new() { Interval = TimeSpan.FromMilliseconds(200) };
    private bool _updatingPos;

    public MainWindow()
    {
        InitializeComponent();
        _posTimer.Tick += (_, _) => ShowPosition();
        Original_Click(this, new RoutedEventArgs());
    }

    // ---------- 1. sources ----------
    private void SetInCode_Click(object sender, RoutedEventArgs e)
    {
        // The tutorial's three ways
        img1.Source = new BitmapImage(new Uri("Imgs/house1.png", UriKind.Relative));                        // relative
        img2.Source = new BitmapImage(new Uri("pack://application:,,,/Imgs/house2.png", UriKind.Absolute));  // Build Action: Resource
        img3.Source = new BitmapImage(new Uri("pack://siteoforigin:,,,/Imgs/house3.png", UriKind.Absolute)); // Build Action: Content, copied to output
        txtSource.Text = "Set in code. siteoforigin = the folder the application was started from: " + AppContext.BaseDirectory;
    }

    private void OpenFile_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files|*.*" };
        if (dlg.ShowDialog(this) != true) return;

        // OnLoad + Freeze: read the file now and release it (otherwise the file stays locked).
        var bmp = new BitmapImage();
        bmp.BeginInit();
        bmp.UriSource = new Uri(dlg.FileName);
        bmp.CacheOption = BitmapCacheOption.OnLoad;
        bmp.EndInit();
        bmp.Freeze();
        img1.Source = bmp;
        txtSource.Text = $"img1 <- {dlg.FileName}  ({bmp.PixelWidth} x {bmp.PixelHeight})";
    }

    // ---------- 2. stretch ----------
    private IEnumerable<(Border Box, Image Img)> StretchBoxes =>
        wpStretch.Children.OfType<StackPanel>().Select(sp => (Border)sp.Children[0]).Select(b => (b, (Image)b.Child));

    private void CboDirection_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (wpStretch is null) return;
        var dir = Enum.Parse<StretchDirection>((string)((ComboBoxItem)cboDirection.SelectedItem).Content);
        foreach (var (_, img) in StretchBoxes) img.StretchDirection = dir;
    }

    private void SldBox_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (wpStretch is null) return;
        foreach (var (box, _) in StretchBoxes) box.Width = box.Height = e.NewValue;
    }

    // ---------- 3. BitmapImage ----------
    private static BitmapImage Load(Action<BitmapImage>? configure = null)
    {
        var bmp = new BitmapImage();
        bmp.BeginInit();                       // properties may only be set between BeginInit and EndInit
        bmp.UriSource = new Uri("pack://application:,,,/Imgs/house1.png");
        configure?.Invoke(bmp);
        bmp.EndInit();
        return bmp;
    }

    private void Show(BitmapSource source, string what)
    {
        imgCode.Source = source;
        txtInfo.Text = $"{what}\n{source.GetType().Name}: {source.PixelWidth} x {source.PixelHeight} px, " +
                       $"{source.DpiX:0} dpi, {source.Format}";
    }

    private void Original_Click(object sender, RoutedEventArgs e) => Show(Load(), "Original");
    private void Thumb_Click(object sender, RoutedEventArgs e) => Show(Load(b => b.DecodePixelWidth = 60), "DecodePixelWidth = 60: decoded small, saves memory");
    private void Rotate_Click(object sender, RoutedEventArgs e) => Show(Load(b => b.Rotation = Rotation.Rotate90), "Rotation = Rotate90");
    private void Crop_Click(object sender, RoutedEventArgs e) => Show(new CroppedBitmap(Load(), new Int32Rect(110, 60, 220, 200)), "CroppedBitmap(Int32Rect(110, 60, 220, 200))");
    private void Gray_Click(object sender, RoutedEventArgs e) => Show(new FormatConvertedBitmap(Load(), PixelFormats.Gray8, null, 0), "FormatConvertedBitmap to Gray8");

    // ---------- 4. MediaElement ----------
    private void Play_Click(object sender, RoutedEventArgs e) { media.Play(); _posTimer.Start(); }
    private void Pause_Click(object sender, RoutedEventArgs e) => media.Pause();
    private void Stop_Click(object sender, RoutedEventArgs e) { media.Stop(); ShowPosition(); }

    private void Media_MediaOpened(object sender, RoutedEventArgs e)
    {
        var len = media.NaturalDuration.HasTimeSpan ? media.NaturalDuration.TimeSpan : TimeSpan.Zero;
        sldPos.Maximum = len.TotalSeconds;
        txtMedia.Text = $"MediaOpened: duration {len:m\\:ss\\.f}, HasAudio={media.HasAudio}, HasVideo={media.HasVideo}";
    }

    private void Media_MediaEnded(object sender, RoutedEventArgs e)
    {
        media.Stop();
        _posTimer.Stop();
        ShowPosition();
        txtMedia.Text = "MediaEnded";
    }

    private void Media_MediaFailed(object? sender, ExceptionRoutedEventArgs e)
        => txtMedia.Text = "MediaFailed: " + e.ErrorException.Message;

    private void ShowPosition()
    {
        _updatingPos = true;
        sldPos.Value = media.Position.TotalSeconds;
        _updatingPos = false;
        txtPos.Text = media.Position.ToString(@"m\:ss\.f");
    }

    private void SldPos_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        // Only seek when the USER moved the slider, not when the timer updates it.
        if (!_updatingPos && media is not null) media.Position = TimeSpan.FromSeconds(e.NewValue);
    }

    private void SldSpeed_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (media is not null) media.SpeedRatio = e.NewValue;
    }
}
