using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;

namespace Ex15.PrismApp.ViewModels;

/// <summary>
/// IDialogAware is Prism's version of Ex12's IDialogViewModel:
///  - OnDialogOpened receives the parameters passed to ShowDialog
///  - RequestClose(result) closes the dialog; the result reaches the caller's callback
/// </summary>
public class ConfirmDialogViewModel : BindableBase, IDialogAware
{
    private string _message = "";

    public ConfirmDialogViewModel()
    {
        OkCommand = new DelegateCommand(() => RequestClose?.Invoke(new DialogResult(ButtonResult.OK)));
        CancelCommand = new DelegateCommand(() => RequestClose?.Invoke(new DialogResult(ButtonResult.Cancel)));
    }

    public DelegateCommand OkCommand { get; }
    public DelegateCommand CancelCommand { get; }

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public string Title => "Please confirm";

    public event Action<IDialogResult>? RequestClose;

    public bool CanCloseDialog() => true;

    public void OnDialogClosed()
    {
    }

    public void OnDialogOpened(IDialogParameters parameters)
    {
        Message = parameters.GetValue<string>("message") ?? "";
    }
}
