using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using Ex04_Collections.Models;

namespace Ex04_Collections.ViewModels;

public class MainViewModel : ViewModelBase
{
    private Student? _selectedStudent;
    private string _filterText = "";
    private bool _groupByClass;
    private int _nextId = 7;

    public MainViewModel()
    {
        // ObservableCollection implements INotifyCollectionChanged:
        // Add/Remove/Clear are reported to the ItemsControl, which updates itself.
        Students = new ObservableCollection<Student>
        {
            new() { Id = 1, Name = "Alice", Age = 19, ClassName = "Class 1" },
            new() { Id = 2, Name = "Bob", Age = 21, ClassName = "Class 2" },
            new() { Id = 3, Name = "Cindy", Age = 20, ClassName = "Class 1" },
            new() { Id = 4, Name = "David", Age = 22, ClassName = "Class 3" },
            new() { Id = 5, Name = "Emma", Age = 18, ClassName = "Class 2" },
            new() { Id = 6, Name = "Frank", Age = 23, ClassName = "Class 3" },
        };

        // ICollectionView is a "view" over the collection: it can filter, sort and group
        // WITHOUT changing the collection itself. The ListBox and DataGrid both bind to it.
        StudentsView = CollectionViewSource.GetDefaultView(Students);
        StudentsView.Filter = item => MatchesFilter((Student)item);

        AddCommand = new RelayCommand(_ => AddStudent());
        RemoveCommand = new RelayCommand(_ => RemoveSelected(), _ => SelectedStudent != null);
        SortCommand = new RelayCommand(p => SortBy((string)p!));
        ClearSortCommand = new RelayCommand(_ => StudentsView.SortDescriptions.Clear());

        AddToPlainListCommand = new RelayCommand(_ => PlainList.Add($"Item {PlainList.Count + 1}"));
        AddToObservableListCommand = new RelayCommand(_ => ObservableList.Add($"Item {ObservableList.Count + 1}"));
    }

    public ObservableCollection<Student> Students { get; }
    public ICollectionView StudentsView { get; }

    public RelayCommand AddCommand { get; }
    public RelayCommand RemoveCommand { get; }
    public RelayCommand SortCommand { get; }
    public RelayCommand ClearSortCommand { get; }

    /// <summary>The item selected in the list; the detail form binds to its properties.</summary>
    public Student? SelectedStudent
    {
        get => _selectedStudent;
        set
        {
            if (SetProperty(ref _selectedStudent, value))
            {
                RemoveCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string FilterText
    {
        get => _filterText;
        set
        {
            if (SetProperty(ref _filterText, value))
            {
                StudentsView.Refresh(); // re-run the Filter predicate for every item
            }
        }
    }

    public bool GroupByClass
    {
        get => _groupByClass;
        set
        {
            if (SetProperty(ref _groupByClass, value))
            {
                StudentsView.GroupDescriptions.Clear();
                if (value)
                {
                    StudentsView.GroupDescriptions.Add(new PropertyGroupDescription(nameof(Student.ClassName)));
                }
            }
        }
    }

    /// <summary>The filter rule. Public so it can be unit-tested on its own.</summary>
    public bool MatchesFilter(Student student)
    {
        if (string.IsNullOrWhiteSpace(FilterText)) return true;
        return student.Name.Contains(FilterText, StringComparison.OrdinalIgnoreCase)
               || student.ClassName.Contains(FilterText, StringComparison.OrdinalIgnoreCase);
    }

    private void AddStudent()
    {
        var student = new Student { Id = _nextId++, Name = "New student", Age = 18, ClassName = "Class 1" };
        Students.Add(student);       // the list updates by itself
        SelectedStudent = student;   // and the detail form shows the new item
    }

    private void RemoveSelected()
    {
        if (SelectedStudent is null) return;
        Students.Remove(SelectedStudent);
        SelectedStudent = null;
    }

    private void SortBy(string propertyName)
    {
        // Clicking the same column twice toggles the direction.
        var current = StudentsView.SortDescriptions.FirstOrDefault();
        var direction = current.PropertyName == propertyName && current.Direction == ListSortDirection.Ascending
            ? ListSortDirection.Descending
            : ListSortDirection.Ascending;

        StudentsView.SortDescriptions.Clear();
        StudentsView.SortDescriptions.Add(new SortDescription(propertyName, direction));
    }

    // ---- List<T> vs ObservableCollection<T> ----

    /// <summary>A plain List does not report changes: items added later never appear in the UI.</summary>
    public List<string> PlainList { get; } = new() { "Item 1" };

    public ObservableCollection<string> ObservableList { get; } = new() { "Item 1" };

    public RelayCommand AddToPlainListCommand { get; }
    public RelayCommand AddToObservableListCommand { get; }
}
