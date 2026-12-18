using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Ex14_CommunityToolkit.Messages;

namespace Ex14_CommunityToolkit.ViewModels;

/// <summary>
/// ObservableValidator implements INotifyDataErrorInfo (compare with Ex06's hand-written base class).
/// Rules are ordinary DataAnnotations attributes; [NotifyDataErrorInfo] re-validates on every change.
/// </summary>
public partial class NewTodoViewModel : ObservableValidator
{
    private readonly IMessenger _messenger;

    public NewTodoViewModel(IMessenger messenger)
    {
        _messenger = messenger;
        ErrorsChanged += (_, _) => OnPropertyChanged(nameof(ErrorsText));
    }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Title is required.")]
    [MinLength(3, ErrorMessage = "Title needs at least 3 characters.")]
    [MaxLength(40, ErrorMessage = "Title can have at most 40 characters.")]
    private string _title = "";

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Range(1, 5, ErrorMessage = "Priority must be between 1 and 5.")]
    private int _priority = 3;

    /// <summary>All current errors as text, for a simple summary under the form.</summary>
    public string ErrorsText => string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));

    /// <summary>
    /// [RelayCommand] generates an "AddCommand" property (IRelayCommand) that calls this method.
    /// </summary>
    [RelayCommand]
    private void Add()
    {
        ValidateAllProperties(); // also shows errors for fields the user never touched
        if (HasErrors) return;

        _messenger.Send(new TodoAddedMessage(Title.Trim(), Priority));

        Title = "";
        Priority = 3;
        ClearErrors(); // the reset above made Title invalid; do not show that as an error
    }
}
