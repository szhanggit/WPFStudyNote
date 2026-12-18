using System.Collections.ObjectModel;
using System.IO;
using Ex12_DialogService.Models;
using Ex12_DialogService.Services;

namespace Ex12_DialogService.ViewModels;

/// <summary>
/// Compare with Ex07: there the ViewModel called the static WindowManager, so it could not be tested
/// without opening real windows. Here every dialog goes through the injected IDialogService.
/// </summary>
public class MainViewModel : ViewModelBase
{
    private readonly IDialogService _dialogs;
    private Contact? _selectedContact;

    public MainViewModel(IDialogService dialogs)
    {
        _dialogs = dialogs;

        Contacts = new ObservableCollection<Contact>
        {
            new() { Name = "Alice", Phone = "13800000001", Email = "alice@example.com" },
            new() { Name = "Bob", Phone = "13800000002", Email = "bob@example.com" },
        };

        AddCommand = new RelayCommand(_ => Add());
        EditCommand = new RelayCommand(_ => Edit(), _ => SelectedContact != null);
        DeleteCommand = new RelayCommand(_ => Delete(), _ => SelectedContact != null);
        ImportCommand = new RelayCommand(_ => Import());
        AboutCommand = new RelayCommand(_ => _dialogs.ShowMessage("Ex12 - Dialog service demo.", "About"));
    }

    public ObservableCollection<Contact> Contacts { get; }

    public Contact? SelectedContact
    {
        get => _selectedContact;
        set
        {
            if (SetProperty(ref _selectedContact, value))
            {
                EditCommand.RaiseCanExecuteChanged();
                DeleteCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public RelayCommand AddCommand { get; }
    public RelayCommand EditCommand { get; }
    public RelayCommand DeleteCommand { get; }
    public RelayCommand ImportCommand { get; }
    public RelayCommand AboutCommand { get; }

    private void Add()
    {
        var dialogVm = new EditContactViewModel();
        if (_dialogs.ShowDialog(dialogVm) == true)
        {
            var contact = new Contact();
            dialogVm.ApplyTo(contact);
            Contacts.Add(contact);
            SelectedContact = contact;
        }
    }

    private void Edit()
    {
        if (SelectedContact is null) return;
        var dialogVm = new EditContactViewModel(SelectedContact);
        if (_dialogs.ShowDialog(dialogVm) == true)
        {
            dialogVm.ApplyTo(SelectedContact);
        }
    }

    private void Delete()
    {
        if (SelectedContact is null) return;
        if (_dialogs.Confirm($"Delete contact '{SelectedContact.Name}'?"))
        {
            Contacts.Remove(SelectedContact);
            SelectedContact = null;
        }
    }

    /// <summary>Imports lines of "Name,Phone,Email" from a text file chosen by the user.</summary>
    private void Import()
    {
        var path = _dialogs.OpenFile("CSV or text files (*.csv;*.txt)|*.csv;*.txt|All files (*.*)|*.*");
        if (path is null) return;

        var count = 0;
        foreach (var line in File.ReadLines(path))
        {
            var parts = line.Split(',');
            if (parts.Length == 0 || string.IsNullOrWhiteSpace(parts[0])) continue;
            Contacts.Add(new Contact
            {
                Name = parts[0].Trim(),
                Phone = parts.Length > 1 ? parts[1].Trim() : "",
                Email = parts.Length > 2 ? parts[2].Trim() : ""
            });
            count++;
        }
        _dialogs.ShowMessage($"Imported {count} contact(s).", "Import");
    }
}
