using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Ex09_ItemTemplates.Models;

namespace Ex09_ItemTemplates;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var departments = DepartmentInfo.Sample();

        lbDepartmentList1.ItemsSource = departments;
        lbDepartmentList2.ItemsSource = departments;
        lvDepartmentList.ItemsSource = departments;
        cboDept.ItemsSource = departments;
        lbDisplayMember.ItemsSource = departments;

        foreach (var selector in new Selector[] { lbDepartmentList1, lbDepartmentList2, lvDepartmentList, cboDept, lbDisplayMember })
            selector.SelectionChanged += (s, _) => ShowSelected((Selector)s);
    }

    private void ShowSelected(Selector source)
    {
        if (source.SelectedItem is DepartmentInfo d)
            txtSelected.Text = $"{source.Name}\n  SelectedItem is {d.GetType().Name}\n  Id={d.DepartmentId}, Name={d.DepartmentName}, Code={d.PYNo}";
    }

    private void Template01_Click(object sender, RoutedEventArgs e)
        => lbDepartmentList2.ItemTemplate = (DataTemplate)FindResource("lbitemDTemplate01");

    private void Template02_Click(object sender, RoutedEventArgs e)
        => lbDepartmentList2.ItemTemplate = (DataTemplate)FindResource("lbitemDTemplate02");

    // Clearing ItemTemplate lets WPF look for an implicit template keyed by the item's type.
    private void Implicit_Click(object sender, RoutedEventArgs e)
        => lbDepartmentList2.ItemTemplate = null;
}
