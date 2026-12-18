using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Ex06_ConvertersValidation.ViewModels;

/// <summary>
/// Approach 3: INotifyDataErrorInfo (the modern interface, used by most MVVM frameworks).
/// - Several errors per property
/// - The ViewModel PUSHES changes via ErrorsChanged (so async/cross-field validation works)
/// - HasErrors lets commands react (e.g. disable Submit)
/// WPF picks it up automatically: ValidatesOnNotifyDataErrors is True by default.
/// </summary>
public abstract class ValidatableViewModelBase : ViewModelBase, INotifyDataErrorInfo
{
    private readonly Dictionary<string, List<string>> _errors = new();

    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    public bool HasErrors => _errors.Count > 0;

    public IEnumerable GetErrors(string? propertyName)
    {
        if (string.IsNullOrEmpty(propertyName)) return _errors.Values.SelectMany(e => e).ToList();
        return _errors.TryGetValue(propertyName, out var list) ? list : Enumerable.Empty<string>();
    }

    /// <summary>Replaces all errors of one property (pass an empty list to clear them).</summary>
    protected void SetErrors(IEnumerable<string> errors, [CallerMemberName] string propertyName = "")
    {
        var list = errors.ToList();
        if (list.Count == 0)
        {
            if (!_errors.Remove(propertyName)) return;
        }
        else
        {
            _errors[propertyName] = list;
        }

        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        OnPropertyChanged(nameof(HasErrors));
    }
}
