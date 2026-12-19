using System.Windows;

namespace Ex02_SystemResources;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        txtFonts.Text =
            $"SystemFonts.MessageFontFamily = {SystemFonts.MessageFontFamily}, size {SystemFonts.MessageFontSize}\n" +
            $"SystemFonts.CaptionFontFamily = {SystemFonts.CaptionFontFamily}, size {SystemFonts.CaptionFontSize}\n" +
            $"SystemFonts.MenuFontFamily    = {SystemFonts.MenuFontFamily}, size {SystemFonts.MenuFontSize}";

        // A selection of SystemParameters properties.
        lvParams.ItemsSource = new (string Name, object Value)[]
        {
            ("PrimaryScreenWidth x Height", $"{SystemParameters.PrimaryScreenWidth} x {SystemParameters.PrimaryScreenHeight}"),
            ("WorkArea (screen minus taskbar)", SystemParameters.WorkArea),
            ("VirtualScreenWidth x Height (all monitors)", $"{SystemParameters.VirtualScreenWidth} x {SystemParameters.VirtualScreenHeight}"),
            ("CaptionHeight", SystemParameters.CaptionHeight),
            ("ResizeFrameVerticalBorderWidth", SystemParameters.ResizeFrameVerticalBorderWidth),
            ("VerticalScrollBarWidth", SystemParameters.VerticalScrollBarWidth),
            ("IconWidth x IconHeight", $"{SystemParameters.IconWidth} x {SystemParameters.IconHeight}"),
            ("CursorWidth x CursorHeight", $"{SystemParameters.CursorWidth} x {SystemParameters.CursorHeight}"),
            ("KeyboardDelay (0-3)", SystemParameters.KeyboardDelay),
            ("KeyboardSpeed (0-31)", SystemParameters.KeyboardSpeed),
            ("MouseHoverTime", SystemParameters.MouseHoverTime),
            ("WheelScrollLines", SystemParameters.WheelScrollLines),
            ("SwapButtons (left-handed mouse)", SystemParameters.SwapButtons),
            ("MinimumHorizontalDragDistance", SystemParameters.MinimumHorizontalDragDistance),
            ("DragFullWindows (show content while dragging)", SystemParameters.DragFullWindows),
            ("HotTracking", SystemParameters.HotTracking),
            ("DropShadow", SystemParameters.DropShadow),
            ("MenuAnimation", SystemParameters.MenuAnimation),
            ("HighContrast", SystemParameters.HighContrast),
            ("IsGlassEnabled", SystemParameters.IsGlassEnabled),
        }.Select(p => new { p.Name, p.Value }).ToList();
    }
}
