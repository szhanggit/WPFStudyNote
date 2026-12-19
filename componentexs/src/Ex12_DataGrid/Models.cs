using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Ex12_DataGrid;

public class ClassInfo
{
    public int ClassId { get; set; }
    public string ClassName { get; set; } = "";
}

public enum Grade { Freshman, Sophomore, Junior, Senior }

/// <summary>
/// A student row. INotifyPropertyChanged lets changes made in code show up in the grid.
/// </summary>
public class StudentInfo : INotifyPropertyChanged
{
    private int _stuId;
    private string _stuName = "";
    private string _sex = "M";
    private int _classId;
    private Grade _grade;
    private bool _isActive = true;
    private DateTime _birthday = new(2008, 1, 1);
    private string _homePage = "https://learn.microsoft.com/dotnet/desktop/wpf/";

    public int StuId { get => _stuId; set => Set(ref _stuId, value); }
    public string StuName { get => _stuName; set => Set(ref _stuName, value); }
    public string Sex { get => _sex; set => Set(ref _sex, value); }
    public int ClassId { get => _classId; set => Set(ref _classId, value); }
    public Grade Grade { get => _grade; set => Set(ref _grade, value); }
    public bool IsActive { get => _isActive; set => Set(ref _isActive, value); }
    public DateTime Birthday { get => _birthday; set => Set(ref _birthday, value); }
    public string HomePage { get => _homePage; set => Set(ref _homePage, value); }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

public static class SampleData
{
    public static List<ClassInfo> Classes { get; } = new()
    {
        new() { ClassId = 5, ClassName = "Class 1, Grade 1" },
        new() { ClassId = 6, ClassName = "Class 2, Grade 1" },
        new() { ClassId = 7, ClassName = "Class 1, Grade 2" },
        new() { ClassId = 8, ClassName = "Class 2, Grade 2" },
    };

    public static List<string> Sexes { get; } = new() { "M", "F" };

    public static Array Grades { get; } = Enum.GetValues(typeof(Grade));

    public static List<StudentInfo> GetStudents() => new()
    {
        new() { StuId = 1001, StuName = "Li Ming", Sex = "M", ClassId = 5, Grade = Grade.Freshman, Birthday = new(2008, 3, 12) },
        new() { StuId = 1002, StuName = "Han Mei", Sex = "F", ClassId = 5, Grade = Grade.Freshman, Birthday = new(2008, 7, 1) },
        new() { StuId = 1003, StuName = "Zhang San", Sex = "M", ClassId = 6, Grade = Grade.Sophomore, IsActive = false, Birthday = new(2007, 11, 30) },
        new() { StuId = 1004, StuName = "Wang Hong", Sex = "F", ClassId = 7, Grade = Grade.Junior, Birthday = new(2006, 5, 20) },
        new() { StuId = 1005, StuName = "Liu Li", Sex = "F", ClassId = 8, Grade = Grade.Senior, Birthday = new(2005, 9, 9) },
        new() { StuId = 1006, StuName = "Zhao Liu", Sex = "M", ClassId = 6, Grade = Grade.Sophomore, Birthday = new(2007, 2, 14) },
        new() { StuId = 1007, StuName = "Sun Qi", Sex = "M", ClassId = 7, Grade = Grade.Junior, Birthday = new(2006, 12, 25) },
    };
}
