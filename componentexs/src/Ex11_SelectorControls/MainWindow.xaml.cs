using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Ex11_SelectorControls;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<ClassInfo> _available = new(SampleData.GetClassList());
    private readonly ObservableCollection<ClassInfo> _chosen = new();
    private string? _sortProperty;
    private ListSortDirection _sortDirection;

    public MainWindow()
    {
        InitializeComponent();

        // ComboBox bound to data (DisplayMemberPath / SelectedValuePath are set in XAML; could be set here too)
        cboList2.ItemsSource = SampleData.GetClassList();
        cboList2.SelectedIndex = 0;

        lbAvailable.ItemsSource = _available;
        lbChosen.ItemsSource = _chosen;

        // ListView: the tutorial binds ItemsSource="{Binding}" and sets the DataContext.
        DataContext = SampleData.GetStudentList();
    }

    // ---------- ComboBox ----------
    private void CboList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (txtCbo1 is null) return;
        // Items declared in XAML: SelectedItem IS the ComboBoxItem
        txtCbo1.Text = cboList.SelectedItem is ComboBoxItem item
            ? $"SelectedIndex = {cboList.SelectedIndex}\nSelectedItem  = ComboBoxItem \"{item.Content}\""
            : "nothing selected";
    }

    private void CboIndex_Click(object sender, RoutedEventArgs e) => cboList.SelectedIndex = 0;
    private void CboItem_Click(object sender, RoutedEventArgs e) => cboList.SelectedItem = item1;
    private void CboOpen_Click(object sender, RoutedEventArgs e) { cboList.Focus(); cboList.IsDropDownOpen = true; }

    private void CboList2_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (txtCbo2 is null) return;
        // The tutorial's code
        object? item = cboList2.SelectedItem;          // ClassInfo
        string? name = (item as ClassInfo)?.ClassName;
        object? value = cboList2.SelectedValue;        // ClassId
        txtCbo2.Text = $"SelectedItem  = {item}\nClassName     = {name}\nSelectedValue = {value}";
    }

    private void CboValue_Click(object sender, RoutedEventArgs e) => cboList2.SelectedValue = 7;

    private void CboNoDisplay_Click(object sender, RoutedEventArgs e)
    {
        // Without DisplayMemberPath, WPF calls ToString() on each item.
        cboList2.DisplayMemberPath = cboList2.DisplayMemberPath.Length == 0 ? "ClassName" : "";
        ((Button)sender).Content = cboList2.DisplayMemberPath.Length == 0 ? "Restore DisplayMemberPath" : "Remove DisplayMemberPath";
    }

    // ---------- ListBox: Items ----------
    private void LbAdd_Click(object sender, RoutedEventArgs e) => lbList.Items.Add("Dai Hong");
    private void LbAddNumber_Click(object sender, RoutedEventArgs e) => lbList.Items.Add(123);
    private void LbInsert_Click(object sender, RoutedEventArgs e) => lbList.Items.Insert(Math.Min(1, lbList.Items.Count), new ListBoxItem { Content = DateTime.Today.ToString("yyyy-MM-dd") });
    private void LbRemove_Click(object sender, RoutedEventArgs e) => lbList.Items.Remove(123); // removes the first item equal to 123
    private void LbClear_Click(object sender, RoutedEventArgs e) => lbList.Items.Clear();

    private void LbRemoveSel_Click(object sender, RoutedEventArgs e)
    {
        // Copy first: removing while iterating SelectedItems would change the collection being enumerated.
        foreach (var item in lbList.SelectedItems.Cast<object>().ToList()) lbList.Items.Remove(item);
    }

    private void LbList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        lblNames.Content = $"SelectionChanged: +{e.AddedItems.Count} / -{e.RemovedItems.Count}, now {lbList.SelectedItems.Count} selected";
    }

    private void LbRead_Click(object sender, RoutedEventArgs e)
    {
        // Items may be ListBoxItems (declared in XAML) or plain objects (added in code).
        var names = lbList.SelectedItems.Cast<object>().Select(i => i is ListBoxItem lbi ? lbi.Content?.ToString() : i.ToString());
        lblNames.Content = "Selected: " + string.Join(", ", names);
    }

    // ---------- ListBox: move between lists ----------
    private static void Move(ListBox from, ObservableCollection<ClassInfo> source, ObservableCollection<ClassInfo> target, bool all)
    {
        var items = (all ? source : from.SelectedItems.Cast<ClassInfo>()).ToList();
        foreach (var c in items)
        {
            source.Remove(c);
            target.Add(c);
        }
    }

    private void MoveRight_Click(object sender, RoutedEventArgs e) { Move(lbAvailable, _available, _chosen, false); ShowChosen(); }
    private void MoveAllRight_Click(object sender, RoutedEventArgs e) { Move(lbAvailable, _available, _chosen, true); ShowChosen(); }
    private void MoveLeft_Click(object sender, RoutedEventArgs e) { Move(lbChosen, _chosen, _available, false); ShowChosen(); }
    private void MoveAllLeft_Click(object sender, RoutedEventArgs e) { Move(lbChosen, _chosen, _available, true); ShowChosen(); }

    private void ShowChosen() => txtMove.Text = "Chosen ids: " + string.Join(", ", _chosen.Select(c => c.ClassId));

    private void ItemsSourceAdd_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            lbAvailable.Items.Add(new ClassInfo { ClassId = 99, ClassName = "New" });
        }
        catch (InvalidOperationException ex)
        {
            txtMove.Text = "InvalidOperationException: " + ex.Message + "\n→ add to the bound collection instead.";
        }
    }

    // ---------- ListView ----------
    private void LvList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lvList.SelectedItem is StudentInfo s)
            txtLv.Text = $"SelectedItem: {s.StuId} {s.StuName} ({s.Sex}), class {s.ClassId}, {s.Phone}";
    }

    private void LvHeader_Click(object sender, RoutedEventArgs e)
    {
        // Sort through the collection view: the data itself is not changed.
        if (e.OriginalSource is not GridViewColumnHeader { Column: { } column }) return;
        string? property = (column.DisplayMemberBinding as Binding)?.Path.Path ?? (column.Header as string == "Name" ? "StuName" : null);
        if (property is null) return;

        _sortDirection = property == _sortProperty && _sortDirection == ListSortDirection.Ascending
            ? ListSortDirection.Descending : ListSortDirection.Ascending;
        _sortProperty = property;

        var view = CollectionViewSource.GetDefaultView(lvList.ItemsSource);
        view.SortDescriptions.Clear();
        view.SortDescriptions.Add(new SortDescription(property, _sortDirection));
        txtLv.Text = $"Sorted by {property} {_sortDirection}";
    }
}
