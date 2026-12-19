using System.Windows;
using System.Windows.Controls;

namespace Ex06_ComboBoxTemplates;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        string[] cities = { "Beijing", "Shanghai", "Guangzhou", "Shenzhen", "Hangzhou", "Chengdu", "Wuhan", "Xi'an" };
        cbo1.ItemsSource = cities;
        cbo2.ItemsSource = cities;
        cbo3.ItemsSource = cities;
        cbo4.ItemsSource = new[] { "Tomato", "Orange", "Gold", "YellowGreen", "SkyBlue", "SlateBlue", "Orchid" };

        foreach (var c in new[] { cbo1, cbo2, cbo3, cbo4 })
            c.SelectionChanged += (_, _) => ShowSelection();
        ShowSelection();
    }

    private void ShowSelection()
    {
        // Behavior is unchanged by the templates: SelectedItem / Text work the same.
        txtSelected.Text =
            $"cbo1.SelectedItem = {cbo1.SelectedItem}\n" +
            $"cbo2.SelectedItem = {cbo2.SelectedItem}\n" +
            $"cbo3.Text         = {cbo3.Text}\n" +
            $"cbo4.SelectedItem = {cbo4.SelectedItem}";
    }
}
