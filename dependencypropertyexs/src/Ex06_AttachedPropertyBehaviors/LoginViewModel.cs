using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Ex06_AttachedPropertyBehaviors;

/// <summary>A tiny ViewModel that receives the password through a binding.</summary>
public class LoginViewModel : INotifyPropertyChanged
{
    private string _userName = "admin";
    private string _password = "";

    public string UserName
    {
        get => _userName;
        set => Set(ref _userName, value);
    }

    public string Password
    {
        get => _password;
        set
        {
            if (Set(ref _password, value)) OnPropertyChanged(nameof(Strength));
        }
    }

    public string Strength => Password.Length switch
    {
        0 => "empty",
        < 6 => "weak",
        < 10 => "medium",
        _ => "strong"
    };

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(name!);
        return true;
    }
}
