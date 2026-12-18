using System.ComponentModel;

namespace Ex06_ConvertersValidation.ViewModels;

/// <summary>
/// Approach 2: IDataErrorInfo (the older interface).
/// WPF asks the ViewModel "what is wrong with property X?" through the indexer this[columnName].
/// The binding must set ValidatesOnDataErrors=True.
/// Limits: only one error string per property, and no way to push errors (e.g. after an async check).
/// </summary>
public class DataErrorInfoViewModel : ViewModelBase, IDataErrorInfo
{
    private string _userName = "";
    private string _email = "";

    public string UserName
    {
        get => _userName;
        set => SetProperty(ref _userName, value);
    }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    /// <summary>Called by WPF for each bound property after it changes.</summary>
    public string this[string columnName] => columnName switch
    {
        nameof(UserName) when string.IsNullOrWhiteSpace(UserName) => "User name is required.",
        nameof(UserName) when UserName.Length < 3 => "User name needs at least 3 characters.",
        nameof(Email) when !Email.Contains('@') => "Email must contain '@'.",
        _ => string.Empty // empty string = no error
    };

    /// <summary>An object-level error. WPF does not use it; kept for the interface.</summary>
    public string Error => string.Empty;
}
