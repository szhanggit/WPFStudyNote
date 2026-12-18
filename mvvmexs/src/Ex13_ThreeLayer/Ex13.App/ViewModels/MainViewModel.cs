using System.Collections.ObjectModel;
using Ex13.App.Infrastructure;
using Ex13.App.Services;
using Ex13.BLL;
using Ex13.Models;

namespace Ex13.App.ViewModels;

/// <summary>
/// The student management page.
///   Properties: Keyword, Classes, SelectedClassId, Students, SelectedStudent, Pager, StatusText
///   Commands:   Search, Add, Edit, Delete, Logout
/// </summary>
public class MainViewModel : ViewModelBase
{
    private readonly IStudentBll _studentBll;
    private readonly IMessageService _messages;
    private readonly IAppNavigator _navigator;
    private string _keyword = "";
    private int _selectedClassId;
    private Student? _selectedStudent;
    private string _statusText = "";

    public MainViewModel(IStudentBll studentBll, IMessageService messages, IAppNavigator navigator, UserInfo currentUser)
    {
        _studentBll = studentBll;
        _messages = messages;
        _navigator = navigator;
        CurrentUser = currentUser;

        // "All classes" is an extra item with id 0 (the DAL treats 0 as "no filter").
        Classes = new List<ClassInfo> { new() { ClassId = 0, ClassName = "All classes" } };
        Classes.AddRange(_studentBll.GetClasses());

        Pager = new PagerViewModel(pageSize: 10);
        Pager.PageChanged += (_, _) => LoadStudents();

        SearchCommand = new RelayCommand(_ => Search());
        AddCommand = new RelayCommand(_ => Add());
        EditCommand = new RelayCommand(p => Edit(p as Student ?? SelectedStudent), p => (p as Student ?? SelectedStudent) != null);
        // Role-based permission: only administrators may delete.
        DeleteCommand = new RelayCommand(p => Delete(p as Student ?? SelectedStudent),
                                         p => CanDelete && (p as Student ?? SelectedStudent) != null);
        // Open the login window first, then close this one (closing the last window would end the app).
        LogoutCommand = new RelayCommand(w =>
        {
            _navigator.ShowLoginWindow();
            _navigator.Close(w);
        });

        LoadStudents();
    }

    public UserInfo CurrentUser { get; }
    public string WelcomeText => $"Welcome, {CurrentUser.RealName} ({CurrentUser.Role})";
    public bool CanDelete => CurrentUser.Role == UserRole.Admin;

    public List<ClassInfo> Classes { get; }
    public ObservableCollection<Student> Students { get; } = new();
    public PagerViewModel Pager { get; }

    public RelayCommand SearchCommand { get; }
    public RelayCommand AddCommand { get; }
    public RelayCommand EditCommand { get; }
    public RelayCommand DeleteCommand { get; }
    public RelayCommand LogoutCommand { get; }

    public string Keyword
    {
        get => _keyword;
        set => SetProperty(ref _keyword, value);
    }

    public int SelectedClassId
    {
        get => _selectedClassId;
        set
        {
            // Changing the class filter searches immediately.
            if (SetProperty(ref _selectedClassId, value)) Search();
        }
    }

    public Student? SelectedStudent
    {
        get => _selectedStudent;
        set
        {
            if (SetProperty(ref _selectedStudent, value))
            {
                EditCommand.RaiseCanExecuteChanged();
                DeleteCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    /// <summary>New search conditions: start again from page 1.</summary>
    private void Search()
    {
        Pager.Reset();
        LoadStudents();
    }

    private void LoadStudents()
    {
        var result = _studentBll.Query(new StudentQuery
        {
            Keyword = Keyword,
            ClassId = SelectedClassId,
            PageIndex = Pager.PageIndex,
            PageSize = Pager.PageSize
        });

        Students.Clear();
        foreach (var s in result.Items) Students.Add(s);

        Pager.Update(result.TotalCount);
        StatusText = $"Total: {result.TotalCount}";
    }

    private void Add()
    {
        if (_navigator.ShowStudentEditor(null)) LoadStudents();
    }

    private void Edit(Student? student)
    {
        if (student is null) return;
        if (_navigator.ShowStudentEditor(student)) LoadStudents();
    }

    private void Delete(Student? student)
    {
        if (student is null) return;
        if (!_messages.Confirm($"Delete student {student.StudentNo} {student.StudentName}?")) return;

        var result = _studentBll.Delete(student.StudentId);
        if (!result.Success) _messages.ShowInfo(result.Message);
        LoadStudents();
    }
}
