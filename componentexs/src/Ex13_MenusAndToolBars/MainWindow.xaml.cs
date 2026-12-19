using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Ex13_MenusAndToolBars;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var menus = SampleMenus.GetMenuList();

        // The tutorial's way: create MenuItems recursively in code.
        AddMenuItems(menus, null, 0);

        // Extra: build a node tree and let a HierarchicalDataTemplate create the MenuItems.
        miModules2.ItemsSource = SampleMenus.BuildTree(menus);
        miModules2.AddHandler(MenuItem.ClickEvent, new RoutedEventHandler(TemplateMenu_Click));
    }

    /// <summary>Adds the items whose ParentId is <paramref name="parentId"/> under <paramref name="parent"/>, then their children.</summary>
    private void AddMenuItems(List<MenuInfo> all, MenuItem? parent, int parentId)
    {
        foreach (var m in all.Where(x => x.ParentId == parentId))
        {
            var mi = new MenuItem { Header = m.MenuName, Tag = m.MenuId };
            if (parent is null) miModules.Items.Add(mi);
            else parent.Items.Add(mi);

            AddMenuItems(all, mi, m.MenuId); // recursion
            if (mi.Items.Count == 0) mi.Click += Menu_Click; // only leaves do something
        }
    }

    // ---------- commands ----------
    private void New_Executed(object sender, ExecutedRoutedEventArgs e) { txtEditor.Clear(); Log("New"); }
    private void Open_Executed(object sender, ExecutedRoutedEventArgs e) => Log("Open (no dialog in this demo)");
    private void Save_Executed(object sender, ExecutedRoutedEventArgs e) { Log($"Save: {txtEditor.Text.Length} chars"); pbStatus.Value = 100; }

    // ---------- menu clicks ----------
    private void Menu_Click(object sender, RoutedEventArgs e)
    {
        var mi = (MenuItem)sender;
        Log($"Menu: {mi.Header}" + (mi.Tag is int id ? $" (MenuId {id})" : "") + (mi.IsCheckable ? $" IsChecked={mi.IsChecked}" : ""));
        e.Handled = true;
    }

    private void TemplateMenu_Click(object sender, RoutedEventArgs e)
    {
        // With ItemsSource, the MenuItem's DataContext is the MenuNode.
        if (e.OriginalSource is MenuItem { DataContext: MenuNode node } && node.Children.Count == 0)
            Log($"Template menu: {node.Header} (MenuId {node.MenuId})");
    }

    private void ViewToggle_Click(object sender, RoutedEventArgs e)
    {
        trayTools.Visibility = miToolBar.IsChecked ? Visibility.Visible : Visibility.Collapsed;
        statusBar.Visibility = miStatusBar.IsChecked ? Visibility.Visible : Visibility.Collapsed;
    }

    // ---------- tool bar ----------
    private void Format_Click(object sender, RoutedEventArgs e)
    {
        txtEditor.FontWeight = tbBold.IsChecked == true ? FontWeights.Bold : FontWeights.Normal;
        txtEditor.FontStyle = tbItalic.IsChecked == true ? FontStyles.Italic : FontStyles.Normal;
    }

    private void CboSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (txtEditor is null) return;
        txtEditor.FontSize = double.Parse((string)((ComboBoxItem)cboSize.SelectedItem).Content);
    }

    private void Tool_Click(object sender, RoutedEventArgs e) => Log($"Tool: {((Button)sender).Content}");

    // ---------- context menu ----------
    private void Upper_Click(object sender, RoutedEventArgs e)
    {
        if (txtEditor.SelectionLength > 0) txtEditor.SelectedText = txtEditor.SelectedText.ToUpperInvariant();
    }

    private void InsertTime_Click(object sender, RoutedEventArgs e)
    {
        txtEditor.SelectedText = DateTime.Now.ToString("HH:mm:ss");
    }

    // ---------- status bar ----------
    private void TxtEditor_SelectionChanged(object sender, RoutedEventArgs e)
    {
        if (txtCaret is null) return;
        int line = txtEditor.GetLineIndexFromCharacterIndex(txtEditor.CaretIndex);
        if (line < 0) return; // -1 until the text box has been laid out
        int col = txtEditor.CaretIndex - txtEditor.GetCharacterIndexFromLineIndex(line);
        txtCaret.Text = $"Ln {line + 1}, Col {col + 1}";
        txtStatus.Text = txtEditor.SelectionLength > 0 ? $"{txtEditor.SelectionLength} selected" : "Ready";
    }

    private void Log(string text)
    {
        lstLog.Items.Add($"{DateTime.Now:HH:mm:ss}  {text}");
        lstLog.ScrollIntoView(lstLog.Items[^1]);
        txtStatus.Text = text;
    }
}
