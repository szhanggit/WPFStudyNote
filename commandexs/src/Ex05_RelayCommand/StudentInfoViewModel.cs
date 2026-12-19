using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Ex05_RelayCommand;

public class StudentInfo
{
    public int StuId { get; init; }
    public string StuName { get; init; } = "";
    public int Age { get; init; }
}

/// <summary>
/// The ViewModel behind MainWindow. All button logic lives here as commands;
/// the window's code-behind contains nothing but InitializeComponent.
/// </summary>
public class StudentInfoViewModel : INotifyPropertyChanged
{
    private int _nextId = 4;
    private string _newName = "";
    private string _newAge = "";
    private StudentInfo? _selectedStudent;
    private string _message = "Ready";

    public ObservableCollection<StudentInfo> Students { get; } = new()
    {
        new() { StuId = 1, StuName = "Li Ming", Age = 19 },
        new() { StuId = 2, StuName = "Zhang San", Age = 20 },
        new() { StuId = 3, StuName = "Wang Wu", Age = 21 },
    };

    // Typed as RelayCommand (not ICommand) so we can call OnCanExecuteChanged().
    public RelayCommand AddStudentCmd { get; }
    public RelayCommand<StudentInfo> DeleteStudentCmd { get; }
    public RelayCommand ClearCmd { get; }
    public ICommand SayHelloCmd { get; }

    public StudentInfoViewModel()
    {
        // Two delegates: what to do, and whether it may be done.
        AddStudentCmd = new RelayCommand(_ => AddStudent(), _ => CanAddStudent());

        ClearCmd = new RelayCommand(
            _ => { Students.Clear(); Message = "All students removed"; ClearCmd!.OnCanExecuteChanged(); },
            _ => Students.Count > 0);

        // The parameter comes from CommandParameter="{Binding}" on each row's button,
        // or from the SelectedStudent binding on the "Delete selected" button.
        DeleteStudentCmd = new RelayCommand<StudentInfo>(
            s =>
            {
                if (s is null) return;
                Students.Remove(s);
                Message = $"Deleted {s.StuName}";
                ClearCmd.OnCanExecuteChanged();
            },
            s => s is not null);

        // Constructor with only the execute delegate: always enabled.
        // CommandParameter is a string here ("Hello from the button").
        SayHelloCmd = new RelayCommand(p => Message = $"Parameter received: {p}");
    }

    public string NewName
    {
        get => _newName;
        set
        {
            if (Set(ref _newName, value))
                AddStudentCmd.OnCanExecuteChanged(); // availability depends on this property
        }
    }

    public string NewAge
    {
        get => _newAge;
        set
        {
            if (Set(ref _newAge, value))
                AddStudentCmd.OnCanExecuteChanged();
        }
    }

    public StudentInfo? SelectedStudent
    {
        get => _selectedStudent;
        set
        {
            // The Delete button's CommandParameter is bound to this property.
            // Tell it to re-check CanExecute with the new parameter.
            if (Set(ref _selectedStudent, value))
                DeleteStudentCmd.OnCanExecuteChanged();
        }
    }

    public string Message
    {
        get => _message;
        private set => Set(ref _message, value);
    }

    private bool CanAddStudent() =>
        !string.IsNullOrWhiteSpace(NewName) && int.TryParse(NewAge, out var age) && age is > 0 and < 120;

    private void AddStudent()
    {
        var s = new StudentInfo { StuId = _nextId++, StuName = NewName.Trim(), Age = int.Parse(NewAge) };
        Students.Add(s);
        Message = $"Added {s.StuName}";
        NewName = "";
        NewAge = "";
        ClearCmd.OnCanExecuteChanged();
    }

    // ---- INotifyPropertyChanged ------------------------------------------------

    public event PropertyChangedEventHandler? PropertyChanged;

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        return true;
    }
}
