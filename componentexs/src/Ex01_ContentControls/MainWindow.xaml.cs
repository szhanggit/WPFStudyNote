using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Ex01_ContentControls;

public partial class MainWindow : Window
{
    private int _repeat;

    public MainWindow()
    {
        InitializeComponent();
        dgCategories.ItemsSource = BuildCategories();

        // Registering an event handler in code
        btnCode.Click += (s, e) => Log("btnCode.Click - handler attached in the constructor");
    }

    // ---------- 1. categories ----------
    public record CategoryRow(string Category, string Control, string Chain);

    private static List<CategoryRow> BuildCategories()
    {
        var types = new[]
        {
            typeof(Grid), typeof(StackPanel), typeof(Canvas),
            typeof(Button), typeof(Label), typeof(CheckBox), typeof(RadioButton), typeof(ScrollViewer),
            typeof(GroupBox), typeof(Expander), typeof(TabItem),
            typeof(ListBox), typeof(ComboBox), typeof(DataGrid), typeof(StatusBar),
            typeof(MenuItem), typeof(TreeViewItem), typeof(ToolBar),
            typeof(TextBox), typeof(PasswordBox), typeof(TextBlock), typeof(Image), typeof(Border),
        };
        return types
            .Select(t => new CategoryRow(Categorize(t), t.Name, string.Join(" → ", BaseChain(t))))
            .OrderBy(r => r.Category)
            .ToList();
    }

    private static string Categorize(Type t)
    {
        // Order matters: more specific base classes first.
        if (typeof(Panel).IsAssignableFrom(t)) return "Layout (Panel)";
        if (typeof(HeaderedContentControl).IsAssignableFrom(t)) return "Headered content (HeaderedContentControl)";
        if (typeof(HeaderedItemsControl).IsAssignableFrom(t)) return "Headered items (HeaderedItemsControl)";
        if (typeof(ContentControl).IsAssignableFrom(t)) return "Content (ContentControl)";
        if (typeof(ItemsControl).IsAssignableFrom(t)) return "Items (ItemsControl)";
        return "Special (TextBox, TextBlock, Image...)";
    }

    private static IEnumerable<string> BaseChain(Type t)
    {
        for (var b = t.BaseType; b is not null && b != typeof(FrameworkElement); b = b.BaseType)
            yield return b.Name;
    }

    // ---------- 3. buttons ----------
    private void BtnOk_Click(object sender, RoutedEventArgs e) => Log($"OK clicked (Enter works too). Text = \"{txtInput.Text}\"");
    private void BtnCancel_Click(object sender, RoutedEventArgs e) => Log("Cancel clicked (Esc works too)");
    private void Generic_Click(object sender, RoutedEventArgs e) => Log($"{((Button)sender).Content} clicked");
    private void Repeat_Click(object sender, RoutedEventArgs e) => Log($"RepeatButton Click #{++_repeat}");

    private void BtnClose_Click(object sender, RoutedEventArgs e) => Close();

    private void Log(string text) => txtButtonLog.Text = $"{DateTime.Now:HH:mm:ss.fff}  {text}";

    // ---------- 4. window life cycle ----------
    private void AddEvent(string name, string meaning)
    {
        string line = $"{DateTime.Now:HH:mm:ss.fff}  {name,-18} {meaning}";
        Debug.WriteLine(line);
        // SourceInitialized and the first Activated can come before the list is ready to show them.
        lstEvents?.Items.Add(line);
        if (lstEvents is { Items.Count: > 0 }) lstEvents.ScrollIntoView(lstEvents.Items[^1]);
    }

    private void Window_SourceInitialized(object? sender, EventArgs e) => AddEvent("SourceInitialized", "the Win32 window (HWND) has been created");
    private void Window_Activated(object? sender, EventArgs e) => AddEvent("Activated", "the window became the foreground window");
    private void Window_Loaded(object sender, RoutedEventArgs e) => AddEvent("Loaded", "the visual tree is built, laid out and ready to render");
    private void Window_ContentRendered(object? sender, EventArgs e) => AddEvent("ContentRendered", "the content has been rendered for the first time");
    private void Window_Deactivated(object? sender, EventArgs e) => AddEvent("Deactivated", "another window got the focus");

    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        AddEvent("Closing", "about to close - can still be cancelled");
        if (chkConfirm.IsChecked == true &&
            MessageBox.Show(this, "Close the window?", "Closing", MessageBoxButton.YesNo) == MessageBoxResult.No)
        {
            e.Cancel = true;
            AddEvent("Closing", "cancelled by the user");
        }
    }

    private void Window_Closed(object? sender, EventArgs e) => AddEvent("Closed", "the window is gone (only visible in the debug output)");
}
