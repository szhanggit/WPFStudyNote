using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Ex04_CollectionBinding;

public partial class MainWindow : Window
{
    private int _nextId = 5;

    // Tab 1: the same data in two kinds of collections.
    public List<ClassInfo> ClassList { get; } = ClassInfo.GetClassList();
    public ObservableCollection<ClassInfo> ObservableClassList { get; } = new(ClassInfo.GetClassList());

    public MainWindow()
    {
        InitializeComponent();

        // Tab 1: paths like {Binding Path=ClassList} are resolved against this DataContext.
        DataContext = this;

        // Tab 2: the tutorial's way - give the list to the control's DataContext.
        var classList = ClassInfo.GetClassList();
        lbList3.DataContext = classList;
        // Setting it on the tab's Grid instead lets every control inside inherit it.
        tab2Grid.DataContext = classList;

        // Tab 3
        masterDetail.DataContext = ClassInfo.GetClassList();
    }

    // ---- Tab 1 -----------------------------------------------------------------------------

    private ClassInfo NewClass() => new() { ClassId = _nextId, ClassName = $"Class #{_nextId++}", Teacher = "New teacher" };

    private void AddToList_Click(object sender, RoutedEventArgs e) => ClassList.Add(NewClass());

    private void RemoveFromList_Click(object sender, RoutedEventArgs e)
    {
        if (ClassList.Count > 0) ClassList.RemoveAt(ClassList.Count - 1);
    }

    private void RefreshList_Click(object sender, RoutedEventArgs e)
    {
        // A List<T> raises no CollectionChanged events, so the ListBox only sees the changes
        // when we explicitly ask its view to re-read the source.
        CollectionViewSource.GetDefaultView(ClassList).Refresh();
    }

    // ObservableCollection<T> implements INotifyCollectionChanged: the ListBox updates by itself.
    private void AddToObservable_Click(object sender, RoutedEventArgs e) => ObservableClassList.Add(NewClass());

    private void RemoveFromObservable_Click(object sender, RoutedEventArgs e)
    {
        if (ObservableClassList.Count > 0) ObservableClassList.RemoveAt(ObservableClassList.Count - 1);
    }

    // ---- Tab 3 -----------------------------------------------------------------------------

    private ICollectionView MasterView => CollectionViewSource.GetDefaultView(masterDetail.DataContext);

    private void Previous_Click(object sender, RoutedEventArgs e)
    {
        if (!MasterView.MoveCurrentToPrevious()) MasterView.MoveCurrentToFirst();
    }

    private void Next_Click(object sender, RoutedEventArgs e)
    {
        if (!MasterView.MoveCurrentToNext()) MasterView.MoveCurrentToLast();
    }
}
