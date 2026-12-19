using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Ex07_LayoutPanels;

/// <summary>true → ZIndex 2, false → 0.</summary>
public class BoolToZIndex : IValueConverter
{
    public static readonly BoolToZIndex Instance = new();
    public object Convert(object value, Type t, object p, CultureInfo c) => value is true ? 2 : 0;
    public object ConvertBack(object value, Type t, object p, CultureInfo c) => throw new NotSupportedException();
}

public partial class MainWindow : Window
{
    private Point? _dragStart;
    private int _seats;

    public MainWindow()
    {
        InitializeComponent();

        // The tutorial's WrapPanel example: add 20 seats in code
        for (int i = 0; i < 20; i++) AddSeat_Click(this, new RoutedEventArgs());

        for (int i = 1; i <= 12; i++)
            ugKeys.Children.Add(new Button { Content = i.ToString(), Margin = new Thickness(3), FontSize = 16 });
    }

    // ---------- WrapPanel ----------
    private void AddSeat_Click(object sender, RoutedEventArgs e)
    {
        var chk = new CheckBox
        {
            Content = $"Seat {++_seats:00}",
            Foreground = new SolidColorBrush(Colors.Red),
            Margin = new Thickness(3, 2, 3, 2),
        };
        wp01.Children.Add(chk);
    }

    private void CboWrap_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (wp01 is null) return;
        wp01.Orientation = cboWrap.SelectedIndex == 0 ? Orientation.Vertical : Orientation.Horizontal;
    }

    // ---------- Canvas: drag a rectangle by changing Canvas.Left / Canvas.Top ----------
    private void DragRect_MouseDown(object sender, MouseButtonEventArgs e)
    {
        _dragStart = e.GetPosition(dragRect);
        dragRect.CaptureMouse();
    }

    private void DragRect_MouseMove(object sender, MouseEventArgs e)
    {
        if (_dragStart is not Point start) return;
        var p = e.GetPosition(canvas);
        double x = p.X - start.X, y = p.Y - start.Y;
        Canvas.SetLeft(dragRect, x);
        Canvas.SetTop(dragRect, y);
        Canvas.SetLeft(txtPos, x + 70);
        Canvas.SetTop(txtPos, y + 20);
        txtPos.Text = $"Canvas.Left={x:0}, Canvas.Top={y:0}";
    }

    private void DragRect_MouseUp(object sender, MouseButtonEventArgs e)
    {
        _dragStart = null;
        dragRect.ReleaseMouseCapture();
    }
}
