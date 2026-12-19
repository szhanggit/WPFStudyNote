using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Ex07_BindingExtras;

public class Person : INotifyPropertyChanged
{
    private string? _nickname;
    private DateTime _birthday = new(2004, 5, 20);
    private decimal _salary = 8500.5m;
    private int _age = 20;

    /// <summary>May be null: shows TargetNullValue.</summary>
    public string? Nickname
    {
        get => _nickname;
        set => Set(ref _nickname, value);
    }

    public DateTime Birthday
    {
        get => _birthday;
        set => Set(ref _birthday, value);
    }

    public decimal Salary
    {
        get => _salary;
        set => Set(ref _salary, value);
    }

    /// <summary>Throws for invalid values: shows ValidatesOnExceptions.</summary>
    public int Age
    {
        get => _age;
        set
        {
            if (value is < 0 or > 150) throw new ArgumentOutOfRangeException(nameof(value), "Age must be between 0 and 150.");
            Set(ref _age, value);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
