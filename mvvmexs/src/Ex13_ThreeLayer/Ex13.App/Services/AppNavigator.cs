using Ex13.App.Infrastructure;
using Ex13.App.ViewModels;
using Ex13.BLL;
using Ex13.Models;

namespace Ex13.App.Services;

/// <summary>
/// The app's window flow, behind an interface. Underneath it uses the tutorial's WindowManager,
/// but the ViewModels only see IAppNavigator, so unit tests can replace it.
/// </summary>
public interface IAppNavigator
{
    void ShowLoginWindow();

    void ShowMainWindow(UserInfo user);

    /// <summary>Opens the editor modally. Returns true if the student was saved.</summary>
    bool ShowStudentEditor(Student? student);

    void Close(object? window);
}

public class AppNavigator : IAppNavigator
{
    // Window keys (registered in App.xaml.cs)
    public const string LoginWindowKey = "Login";
    public const string MainWindowKey = "Main";
    public const string StudentEditWindowKey = "StudentEdit";

    private readonly IUserBll _userBll;
    private readonly IStudentBll _studentBll;
    private readonly IMessageService _messages;

    public AppNavigator(IUserBll userBll, IStudentBll studentBll, IMessageService messages)
    {
        _userBll = userBll;
        _studentBll = studentBll;
        _messages = messages;
    }

    public void ShowLoginWindow()
    {
        WindowManager.ShowWindow(LoginWindowKey, new LoginViewModel(_userBll, this));
    }

    public void ShowMainWindow(UserInfo user)
    {
        var vm = new MainViewModel(_studentBll, _messages, this, user);
        WindowManager.ShowWindow(MainWindowKey, vm);
    }

    public bool ShowStudentEditor(Student? student)
    {
        var vm = new StudentEditViewModel(_studentBll, this, student);
        WindowManager.ShowWindow(StudentEditWindowKey, vm, isDialog: true);
        return vm.Saved;
    }

    public void Close(object? window) => WindowManager.CloseWindow(window);
}
