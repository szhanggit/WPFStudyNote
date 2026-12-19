using System.Windows;
using System.Windows.Controls;

namespace Ex08_HeaderedContainers;

public partial class MainWindow : Window
{
    private int _added;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void Nav_Click(object sender, RoutedEventArgs e)
        => txtNav.Text = $"Open: {((Button)sender).Content}";

    // ---------- Expander ----------
    private void Expander_Changed(object sender, RoutedEventArgs e)
    {
        if (txtExpander is null) return;
        var exp = (Expander)sender;
        txtExpander.Text = $"{e.RoutedEvent.Name}: IsExpanded = {exp.IsExpanded}";
    }

    private void Accordion_Expanded(object sender, RoutedEventArgs e)
    {
        if (spAccordion is null) return;
        foreach (var other in spAccordion.Children.OfType<Expander>())
            if (other != sender) other.IsExpanded = false;
    }

    // ---------- TabControl ----------
    private void CboPlacement_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (tabPages is null) return;
        tabPages.TabStripPlacement = Enum.Parse<Dock>((string)((ComboBoxItem)cboPlacement.SelectedItem).Content);
    }

    private void SelectRoles_Click(object sender, RoutedEventArgs e)
    {
        // Two ways from the tutorial
        tabPages.SelectedItem = tabPages.Items[1];
        tabPages.SelectedIndex = 1;
    }

    private void AddTab_Click(object sender, RoutedEventArgs e)
    {
        // A closable tab: the Header is a panel with a text and a small button.
        var tab = new TabItem();
        var close = new Button { Content = "×", Padding = new Thickness(4, 0, 4, 0), Margin = new Thickness(6, 0, 0, 0), ToolTip = "Close" };
        close.Click += (_, _) => tabPages.Items.Remove(tab);
        tab.Header = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Children = { new TextBlock { Text = $"New {++_added}", VerticalAlignment = VerticalAlignment.Center }, close },
        };
        tab.Content = new TextBlock { Text = $"Tab added in code at {DateTime.Now:HH:mm:ss}", Margin = new Thickness(20) };
        tabPages.Items.Add(tab);
        tabPages.SelectedItem = tab;
    }

    private void TabPages_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // SelectionChanged BUBBLES: a ComboBox or ListBox inside a tab would also raise it here.
        if (e.OriginalSource != tabPages || txtTab is null) return;
        var item = tabPages.SelectedItem as TabItem;
        txtTab.Text = $"SelectedIndex = {tabPages.SelectedIndex}\n" +
                      $"SelectedItem  = TabItem \"{(item?.Header as string) ?? item?.Header?.GetType().Name}\"\n" +
                      $"SelectedContent = {tabPages.SelectedContent?.GetType().Name}";
    }
}
