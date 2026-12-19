using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WinForms = System.Windows.Forms;

namespace Ex15_SpecialContainers;

public partial class MainWindow : Window
{
    private readonly WinForms.DateTimePicker _wfDate = new() { Dock = WinForms.DockStyle.Top };
    private readonly WinForms.CheckedListBox _wfList = new() { Dock = WinForms.DockStyle.Fill, CheckOnClick = true };

    public MainWindow()
    {
        InitializeComponent();

        // ScrollViewer content: 40 wide rows
        for (int i = 1; i <= 40; i++)
            spBig.Children.Add(new TextBlock { Text = $"Row {i:00} - this panel is 700 px wide, so it also scrolls sideways.", Margin = new Thickness(6, 4, 6, 4) });

        // Items of different heights for the CanContentScroll demo
        var rnd = new Random(1);
        for (int i = 1; i <= 30; i++)
            spItems.Children.Add(new Border
            {
                Height = 24 + rnd.Next(0, 4) * 30,
                Margin = new Thickness(2),
                Background = new SolidColorBrush(Color.FromRgb((byte)(180 + i * 2), (byte)(200 + i), 255)),
                Child = new TextBlock { Text = $"Item {i}", Margin = new Thickness(6, 2, 0, 0) },
            });

        // WindowsFormsHost.Child = a WinForms control (only ONE child: use a Panel for several)
        var panel = new WinForms.Panel();
        panel.Controls.Add(_wfList);  // Fill first, then Top, so the docking works out
        panel.Controls.Add(_wfDate);
        foreach (var s in new[] { "Beijing", "Shanghai", "Guangzhou", "Shenzhen", "Hangzhou" }) _wfList.Items.Add(s);
        _wfList.SetItemChecked(1, true);
        hostCode.Child = panel;
    }

    // ---------- ScrollViewer ----------
    private void ScrollMode_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (sv is null) return;
        sv.HorizontalScrollBarVisibility = Enum.Parse<ScrollBarVisibility>((string)((ComboBoxItem)cboH.SelectedItem).Content);
        sv.VerticalScrollBarVisibility = Enum.Parse<ScrollBarVisibility>((string)((ComboBoxItem)cboV.SelectedItem).Content);
    }

    private void ScrollTop_Click(object sender, RoutedEventArgs e) => sv.ScrollToTop();
    private void ScrollBottom_Click(object sender, RoutedEventArgs e) => sv.ScrollToBottom();
    private void LineDown_Click(object sender, RoutedEventArgs e) => sv.LineDown();
    private void PageDown_Click(object sender, RoutedEventArgs e) => sv.PageDown();

    private void Sv_ScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        txtScroll.Text = $"Offset ({sv.HorizontalOffset:0}, {sv.VerticalOffset:0})  Viewport {sv.ViewportWidth:0}x{sv.ViewportHeight:0}  " +
                         $"Extent {sv.ExtentWidth:0}x{sv.ExtentHeight:0}";
    }

    private void ChkLogical_Click(object sender, RoutedEventArgs e)
        => svLogical.CanContentScroll = chkLogical.IsChecked == true;

    // ---------- Viewbox ----------
    private void CboVbStretch_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (vb is null) return;
        vb.Stretch = Enum.Parse<Stretch>((string)((ComboBoxItem)cboVbStretch.SelectedItem).Content);
    }

    // ---------- WindowsFormsHost ----------
    private void ReadWinForms_Click(object sender, RoutedEventArgs e)
    {
        var cities = _wfList.CheckedItems.Cast<string>();
        txtWf.Text = $"MaskedTextBox.Text = \"{maskedPhone.Text}\" (MaskCompleted = {maskedPhone.MaskCompleted})\n" +
                     $"DateTimePicker.Value = {_wfDate.Value:yyyy-MM-dd}\n" +
                     $"CheckedListBox.CheckedItems = {string.Join(", ", cities)}";
    }
}
