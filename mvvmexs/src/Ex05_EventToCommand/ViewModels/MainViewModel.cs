using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace Ex05_EventToCommand.ViewModels;

public class MainViewModel : ViewModelBase
{
    private string _status = "Ready";
    private string _mousePosition = "-";
    private bool _hasUnsavedChanges;
    private string _userName = "";
    private string _password = "";
    private string _password2 = "";

    public MainViewModel()
    {
        LoadedCommand = new RelayCommand(_ => Status = $"Window Loaded event → LoadedCommand at {DateTime.Now:HH:mm:ss}");
        OpenItemCommand = new RelayCommand(p => Status = $"Double-clicked: {p}");
        MouseMoveCommand = new RelayCommand(p =>
        {
            if (p is Point pt) MousePosition = $"X = {pt.X:0}, Y = {pt.Y:0}";
        });
        ClosingCommand = new RelayCommand(p => OnClosing(p as CancelEventArgs));
        LoginCommand = new RelayCommand(_ => Status = $"Login with '{UserName}', password length {Password.Length}",
                                        _ => !string.IsNullOrEmpty(UserName) && !string.IsNullOrEmpty(Password));
    }

    // ---- Commands invoked from events via <i:InvokeCommandAction> ----
    public RelayCommand LoadedCommand { get; }
    public RelayCommand OpenItemCommand { get; }
    public RelayCommand MouseMoveCommand { get; }
    public RelayCommand ClosingCommand { get; }
    public RelayCommand LoginCommand { get; }

    public ObservableCollection<string> Fruits { get; } = new() { "Apple", "Banana", "Cherry", "Durian" };

    public string Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public string MousePosition
    {
        get => _mousePosition;
        private set => SetProperty(ref _mousePosition, value);
    }

    public bool HasUnsavedChanges
    {
        get => _hasUnsavedChanges;
        set => SetProperty(ref _hasUnsavedChanges, value);
    }

    /// <summary>Called by CallMethodAction in XAML (no command needed for a simple method call).</summary>
    public void ClearStatus() => Status = "";

    /// <summary>
    /// Receives the window's Closing event args. CancelEventArgs lives in System.ComponentModel,
    /// not in WPF, so the ViewModel still does not depend on UI types.
    /// </summary>
    private void OnClosing(CancelEventArgs? e)
    {
        if (e is null) return;
        if (HasUnsavedChanges)
        {
            e.Cancel = true;
            Status = "Close cancelled: uncheck 'Has unsaved changes' first.";
        }
    }

    // ---- Login form: Password comes from PasswordBoxHelper, Password2 from the Behavior ----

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

    public string Password2
    {
        get => _password2;
        set => SetProperty(ref _password2, value);
    }
}
