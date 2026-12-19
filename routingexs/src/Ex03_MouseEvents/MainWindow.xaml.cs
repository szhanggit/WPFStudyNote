using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Ex03_MouseEvents;

public partial class MainWindow : Window
{
    // The mouse events from the tutorial, grouped by routing strategy.
    // Every bubbling event has a tunneling "Preview" twin that fires just before it.
    private static readonly RoutedEvent[] ProbeEvents =
    {
        // Direct
        MouseEnterEvent, MouseLeaveEvent,
        // Tunnel
        PreviewMouseMoveEvent, PreviewMouseDownEvent, PreviewMouseUpEvent,
        PreviewMouseLeftButtonDownEvent, PreviewMouseLeftButtonUpEvent,
        PreviewMouseRightButtonDownEvent, PreviewMouseRightButtonUpEvent,
        PreviewMouseWheelEvent,
        // Bubble
        MouseMoveEvent, MouseDownEvent, MouseUpEvent,
        MouseLeftButtonDownEvent, MouseLeftButtonUpEvent,
        MouseRightButtonDownEvent, MouseRightButtonUpEvent,
        MouseWheelEvent,
    };

    private Point _dragStart;
    private Point _shapeStart;
    private static readonly Brush[] Palette = { Brushes.Tomato, Brushes.MediumSeaGreen, Brushes.SteelBlue, Brushes.Goldenrod, Brushes.MediumPurple };

    public MainWindow()
    {
        InitializeComponent();

        // RoutedEventHandler is accepted for any routed event, so one method can log them all.
        foreach (var ev in ProbeEvents)
            probe.AddHandler(ev, new RoutedEventHandler(Probe_AnyEvent));

        // MouseDoubleClick / PreviewMouseDoubleClick exist only on Control.
        probeHost.PreviewMouseDoubleClick += (s, e) => Log("PreviewMouseDoubleClick", "Tunnel", e);
        probeHost.MouseDoubleClick += (s, e) => Log("MouseDoubleClick", "Direct*", e);
    }

    private void Probe_AnyEvent(object sender, RoutedEventArgs e)
    {
        var name = e.RoutedEvent.Name;
        bool isMove = name.EndsWith("MouseMove");
        bool isPreview = name.StartsWith("Preview");

        if (e is MouseEventArgs me)
            txtPos.Text = $"Position in probe: {me.GetPosition(probe):0,0}";

        if (isMove && chkMove.IsChecked != true) return;
        if (isPreview && chkPreview.IsChecked != true) return;

        Log(name, e.RoutedEvent.RoutingStrategy.ToString(), e);
    }

    private void Log(string name, string strategy, RoutedEventArgs e)
    {
        string extra = e switch
        {
            MouseWheelEventArgs w => $"Delta={w.Delta}",
            MouseButtonEventArgs b => $"{b.ChangedButton} ClickCount={b.ClickCount}",
            _ => ""
        };
        var line = $"{name,-32} {strategy,-7} {extra}";
        lstLog.Items.Add(line);
        lstLog.ScrollIntoView(line);
    }

    // ---- Column 2: dragging with mouse capture ---------------------------------

    private void Shape_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        var shape = (Shape)sender;

        if (e.ClickCount == 2) // the second press of a double-click
        {
            shape.Width = shape.Height = 70;
            return;
        }

        _dragStart = e.GetPosition(canvas);
        _shapeStart = new Point(Canvas.GetLeft(shape), Canvas.GetTop(shape));
        // Capture: the shape keeps receiving MouseMove/MouseUp even when the pointer
        // moves faster than the shape and leaves it.
        shape.CaptureMouse();
        e.Handled = true;
    }

    private void Shape_MouseMove(object sender, MouseEventArgs e)
    {
        var shape = (Shape)sender;
        if (!shape.IsMouseCaptured) return;

        var now = e.GetPosition(canvas);
        Canvas.SetLeft(shape, _shapeStart.X + now.X - _dragStart.X);
        Canvas.SetTop(shape, _shapeStart.Y + now.Y - _dragStart.Y);
    }

    private void Shape_MouseLeftButtonUp(object sender, MouseButtonEventArgs e) => ((Shape)sender).ReleaseMouseCapture();

    private void Shape_MouseWheel(object sender, MouseWheelEventArgs e)
    {
        var shape = (Shape)sender;
        var factor = e.Delta > 0 ? 1.1 : 1 / 1.1; // Delta is +120 / -120 per notch
        shape.Width = Math.Clamp(shape.Width * factor, 20, 300);
        shape.Height = Math.Clamp(shape.Height * factor, 20, 300);
        e.Handled = true;
    }

    private void Shape_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
    {
        var shape = (Shape)sender;
        var i = Array.IndexOf(Palette, shape.Fill);
        shape.Fill = Palette[(i + 1) % Palette.Length];
    }

    private void ClearLog_Click(object sender, RoutedEventArgs e) => lstLog.Items.Clear();
}
