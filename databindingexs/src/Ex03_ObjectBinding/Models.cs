using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Ex03_ObjectBinding;

/// <summary>A plain class: bindings read it once, but never hear about later changes.</summary>
public class PlainStudent
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
}

/// <summary>
/// The same data with INotifyPropertyChanged: raising PropertyChanged tells every
/// binding on that property to read the new value.
/// </summary>
public class NotifyingStudent : INotifyPropertyChanged
{
    private string _name = "";
    private int _age;

    public string Name
    {
        get => _name;
        set => Set(ref _name, value);
    }

    public int Age
    {
        get => _age;
        set => Set(ref _age, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

/// <summary>Static values can be bound with {x:Static}.</summary>
public static class AppInfo
{
    public static string Version => "1.0.3";
    public static string School => "Zhaoxi University";
}
