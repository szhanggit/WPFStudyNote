using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Ex10_CellTemplates;

public class Student : INotifyPropertyChanged
{
    private bool _isChecked;
    private DateTime _birthday;
    private int _score;

    public int StuId { get; set; }
    public string StuName { get; set; } = "";
    public string Gender { get; set; } = "";

    public int Score
    {
        get => _score;
        set { _score = value; OnPropertyChanged(); }
    }

    public DateTime Birthday
    {
        get => _birthday;
        set { _birthday = value; OnPropertyChanged(); }
    }

    /// <summary>Used by the second (data-driven) check-all list.</summary>
    public bool IsChecked
    {
        get => _isChecked;
        set { _isChecked = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public static List<Student> Sample() => new()
    {
        new() { StuId = 1001, StuName = "Li Ming", Gender = "M", Score = 92, Birthday = new DateTime(2005, 3, 14) },
        new() { StuId = 1002, StuName = "Han Mei", Gender = "F", Score = 85, Birthday = new DateTime(2005, 7, 2) },
        new() { StuId = 1003, StuName = "Zhang San", Gender = "M", Score = 58, Birthday = new DateTime(2004, 11, 23) },
        new() { StuId = 1004, StuName = "Li Si", Gender = "M", Score = 73, Birthday = new DateTime(2005, 1, 9) },
        new() { StuId = 1005, StuName = "Wang Fang", Gender = "F", Score = 99, Birthday = new DateTime(2005, 9, 30) },
    };
}
