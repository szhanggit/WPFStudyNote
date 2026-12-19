using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Ex12_ItemsPanelTemplate;

public record ColorItem(string Name, Brush Brush);

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        lbPanels.ItemsSource = new[] { "Tomato", "Orange", "Gold", "YellowGreen", "SeaGreen", "Teal", "SteelBlue", "SlateBlue", "Orchid" }
            .Select(n => new ColorItem(n, (Brush)new BrushConverter().ConvertFromString(n)!))
            .ToList();

        // The default ItemsPanel of some ItemsControls: instantiate the template and look at the root.
        var controls = new ItemsControl[] { new ListBox(), new ComboBox(), new Menu(), new MenuItem(), new StatusBar(), new TabControl(), new ToolBar(), new TreeView(), new ItemsControl() };
        txtDefaults.Text = string.Join("\n", controls.Select(c =>
            $"{c.GetType().Name,-13} -> {c.ItemsPanel?.LoadContent()?.GetType().Name ?? "(none)"}"));
    }

    private void Panel_Checked(object sender, RoutedEventArgs e)
    {
        // Checked fires during InitializeComponent for the IsChecked="True" button.
        if (lbPanels is null) return;
        var key = (string)((RadioButton)sender).Tag;
        if (key.Length == 0) lbPanels.ClearValue(ItemsControl.ItemsPanelProperty); // back to the default
        else lbPanels.ItemsPanel = (ItemsPanelTemplate)FindResource(key);
    }

    private void Load_Click(object sender, RoutedEventArgs e)
    {
        var items = Enumerable.Range(1, 20_000).Select(i => $"Item {i}").ToList();

        var sw = Stopwatch.StartNew();
        lbVirtual.ItemsSource = items;
        lbVirtual.UpdateLayout();
        long tVirtual = sw.ElapsedMilliseconds;

        sw.Restart();
        lbNoVirtual.ItemsSource = items;
        lbNoVirtual.UpdateLayout();
        long tNoVirtual = sw.ElapsedMilliseconds;

        txtVirtual.Text =
            $"virtualizing : {CountContainers(lbVirtual),6} ListBoxItems created, {tVirtual,5} ms\n" +
            $"StackPanel   : {CountContainers(lbNoVirtual),6} ListBoxItems created, {tNoVirtual,5} ms";
    }

    private static int CountContainers(ListBox lb)
        => Enumerable.Range(0, lb.Items.Count).Count(i => lb.ItemContainerGenerator.ContainerFromIndex(i) is not null);
}
