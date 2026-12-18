using Ex13.App.Infrastructure;
using Ex13.App.Services;
using Ex13.BLL;
using Ex13.Models;

namespace Ex13.App.ViewModels;

/// <summary>
/// Add / edit student dialog. One ViewModel serves both modes:
/// existing == null → "Add", otherwise → "Edit".
/// </summary>
public class StudentEditViewModel : ViewModelBase
{
    private readonly IStudentBll _studentBll;
    private readonly IAppNavigator _navigator;
    private readonly int _studentId;
    private string _studentNo;
    private string _studentName;
    private bool _isMale;
    private string _ageText;
    private int _classId;
    private string _phone;
    private string _errorMessage = "";

    public StudentEditViewModel(IStudentBll studentBll, IAppNavigator navigator, Student? existing)
    {
        _studentBll = studentBll;
        _navigator = navigator;
        Classes = studentBll.GetClasses();

        IsEditMode = existing != null;
        _studentId = existing?.StudentId ?? 0;
        _studentNo = existing?.StudentNo ?? "";
        _studentName = existing?.StudentName ?? "";
        _isMale = existing?.IsMale ?? true;
        _ageText = existing?.Age.ToString() ?? "18";
        // New student: pre-select the first class.
        _classId = existing?.ClassId ?? Classes.FirstOrDefault()?.ClassId ?? 0;
        _phone = existing?.Phone ?? "";

        SaveCommand = new RelayCommand(Save);
        CancelCommand = new RelayCommand(w => _navigator.Close(w));
    }

    public bool IsEditMode { get; }
    public string Title => IsEditMode ? "Edit student" : "Add student";
    public IReadOnlyList<ClassInfo> Classes { get; }

    /// <summary>Read by the caller after the dialog closes.</summary>
    public bool Saved { get; private set; }

    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }

    public string StudentNo { get => _studentNo; set => SetProperty(ref _studentNo, value); }
    public string StudentName { get => _studentName; set => SetProperty(ref _studentName, value); }

    public bool IsMale
    {
        get => _isMale;
        set
        {
            if (SetProperty(ref _isMale, value)) OnPropertyChanged(nameof(IsFemale));
        }
    }

    /// <summary>Second property for the second RadioButton (two RadioButtons, one bool).</summary>
    public bool IsFemale
    {
        get => !IsMale;
        set => IsMale = !value;
    }

    /// <summary>Text, so any input reaches the ViewModel and can get a friendly error message.</summary>
    public string AgeText { get => _ageText; set => SetProperty(ref _ageText, value); }

    public int ClassId { get => _classId; set => SetProperty(ref _classId, value); }
    public string Phone { get => _phone; set => SetProperty(ref _phone, value); }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    private void Save(object? window)
    {
        if (!int.TryParse(AgeText, out var age))
        {
            ErrorMessage = "Age must be a whole number.";
            return;
        }

        var student = new Student
        {
            StudentId = _studentId,
            StudentNo = StudentNo.Trim(),
            StudentName = StudentName.Trim(),
            IsMale = IsMale,
            Age = age,
            ClassId = ClassId,
            Phone = Phone.Trim()
        };

        // The BLL validates and saves; the ViewModel only shows the outcome.
        var result = _studentBll.Save(student);
        if (!result.Success)
        {
            ErrorMessage = result.Message;
            return;
        }

        Saved = true;
        _navigator.Close(window);
    }
}
