namespace Ex06_ConvertersValidation.ViewModels;

/// <summary>
/// A registration form validated with INotifyDataErrorInfo.
/// Each setter validates its own value; ConfirmPassword is re-checked whenever Password changes
/// (a cross-field rule). Submit is disabled while there are errors or empty fields.
/// </summary>
public class RegisterViewModel : ValidatableViewModelBase
{
    private string _userName = "";
    private string _password = "";
    private string _confirmPassword = "";
    private string _result = "";

    public RegisterViewModel()
    {
        SubmitCommand = new RelayCommand(_ => Result = $"Registered '{UserName}'.", _ => CanSubmit);
        ErrorsChanged += (_, _) => SubmitCommand.RaiseCanExecuteChanged();
    }

    public RelayCommand SubmitCommand { get; }

    public string UserName
    {
        get => _userName;
        set
        {
            if (SetProperty(ref _userName, value))
            {
                var errors = new List<string>();
                if (string.IsNullOrWhiteSpace(value)) errors.Add("User name is required.");
                else if (value.Length < 3) errors.Add("User name needs at least 3 characters.");
                if (value.Contains(' ')) errors.Add("User name must not contain spaces.");
                SetErrors(errors);
                SubmitCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (SetProperty(ref _password, value))
            {
                var errors = new List<string>();
                if (value.Length < 6) errors.Add("Password needs at least 6 characters.");
                if (!value.Any(char.IsDigit)) errors.Add("Password needs at least one digit.");
                SetErrors(errors);
                ValidateConfirmPassword(); // cross-field rule
                SubmitCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set
        {
            if (SetProperty(ref _confirmPassword, value))
            {
                ValidateConfirmPassword();
                SubmitCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string Result
    {
        get => _result;
        private set => SetProperty(ref _result, value);
    }

    /// <summary>All fields filled in and no validation errors.</summary>
    public bool CanSubmit =>
        !HasErrors && UserName.Length > 0 && Password.Length > 0 && ConfirmPassword.Length > 0;

    private void ValidateConfirmPassword()
    {
        var errors = ConfirmPassword.Length > 0 && ConfirmPassword != Password
            ? new[] { "Passwords do not match." }
            : Array.Empty<string>();
        SetErrors(errors, nameof(ConfirmPassword));
    }
}
