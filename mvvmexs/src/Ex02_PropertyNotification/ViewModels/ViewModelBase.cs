using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Ex02_PropertyNotification.ViewModels;

/// <summary>
/// Step 2: put the INotifyPropertyChanged plumbing into one base class,
/// so every ViewModel can inherit it instead of repeating it.
/// </summary>
public abstract class ViewModelBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// [CallerMemberName] makes the compiler pass the calling property's name automatically,
    /// so a setter can simply call OnPropertyChanged().
    /// </summary>
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Sets the backing field and raises PropertyChanged only when the value really changed.
    /// Returns true if the value changed, which lets a setter run extra logic.
    /// </summary>
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
