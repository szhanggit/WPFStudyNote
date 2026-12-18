using Ex13.App.Infrastructure;
using Ex13.App.Services;
using Ex13.BLL;

namespace Ex13.App.ViewModels;

/// <summary>
/// Login page: properties UserName/Password/ErrorMessage, commands LoginCommand/ExitCommand.
/// Flow: View → LoginCommand → UserBll.Login → (success) open main window and close this one.
/// </summary>
public class LoginViewModel : ViewModelBase
{
    private readonly IUserBll _userBll;
    private readonly IAppNavigator _navigator;
    private string _userName = "";
    private string _password = "";
    private string _errorMessage = "";

    public LoginViewModel(IUserBll userBll, IAppNavigator navigator)
    {
        _userBll = userBll;
        _navigator = navigator;

        // CommandParameter = the login window, so it can be closed after a successful login.
        LoginCommand = new RelayCommand(Login, _ => UserName.Length > 0 && Password.Length > 0);
        ExitCommand = new RelayCommand(w => _navigator.Close(w));
    }

    public RelayCommand LoginCommand { get; }
    public RelayCommand ExitCommand { get; }

    public string UserName
    {
        get => _userName;
        set
        {
            if (SetProperty(ref _userName, value)) LoginCommand.RaiseCanExecuteChanged();
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (SetProperty(ref _password, value)) LoginCommand.RaiseCanExecuteChanged();
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    private void Login(object? window)
    {
        var result = _userBll.Login(UserName, Password);
        if (!result.Success)
        {
            ErrorMessage = result.Message;
            return;
        }

        ErrorMessage = "";
        _navigator.ShowMainWindow(result.Data!);
        _navigator.Close(window);
    }
}
