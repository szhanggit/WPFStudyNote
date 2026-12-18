using Ex12_DialogService.Models;
using Ex12_DialogService.Services;

namespace Ex12_DialogService.ViewModels;

/// <summary>
/// The ViewModel of the "edit contact" dialog. It works on its own copy of the fields;
/// the caller decides what to do with them when the dialog returns true.
/// </summary>
public class EditContactViewModel : ViewModelBase, IDialogViewModel
{
    private string _name;
    private string _phone;
    private string _email;

    public EditContactViewModel(Contact? existing = null)
    {
        Title = existing is null ? "New contact" : $"Edit {existing.Name}";
        _name = existing?.Name ?? "";
        _phone = existing?.Phone ?? "";
        _email = existing?.Email ?? "";

        OkCommand = new RelayCommand(_ => CloseRequested?.Invoke(this, true), _ => !string.IsNullOrWhiteSpace(Name));
        CancelCommand = new RelayCommand(_ => CloseRequested?.Invoke(this, false));
    }

    public string Title { get; }

    public event EventHandler<bool?>? CloseRequested;

    public RelayCommand OkCommand { get; }
    public RelayCommand CancelCommand { get; }

    public string Name
    {
        get => _name;
        set
        {
            if (SetProperty(ref _name, value)) OkCommand.RaiseCanExecuteChanged();
        }
    }

    public string Phone { get => _phone; set => SetProperty(ref _phone, value); }
    public string Email { get => _email; set => SetProperty(ref _email, value); }

    /// <summary>Copies the edited values into a contact.</summary>
    public void ApplyTo(Contact contact)
    {
        contact.Name = Name.Trim();
        contact.Phone = Phone.Trim();
        contact.Email = Email.Trim();
    }
}
