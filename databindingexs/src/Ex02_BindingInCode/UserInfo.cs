using System.ComponentModel;

namespace Ex02_BindingInCode;

/// <summary>
/// A .NET object used as a binding source. It implements INotifyPropertyChanged so the
/// binding hears about changes made in code (Ex03 shows what happens without it).
/// </summary>
public class UserInfo : INotifyPropertyChanged
{
    private string _userName = "";

    public int UserId { get; set; }

    public string UserName
    {
        get => _userName;
        set
        {
            if (_userName == value) return;
            _userName = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(UserName)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
