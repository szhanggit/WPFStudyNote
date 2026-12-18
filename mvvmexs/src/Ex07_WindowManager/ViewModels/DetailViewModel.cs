using Ex07_WindowManager.Models;
using Ex07_WindowManager.Services;

namespace Ex07_WindowManager.ViewModels;

/// <summary>
/// Edits a COPY of the product; the original is only changed when the user clicks Save.
/// The window to close arrives as the CommandParameter (bound in XAML to the window itself).
/// </summary>
public class DetailViewModel : ViewModelBase
{
    private readonly Product _original;
    private readonly Action<Product> _onSaved;
    private string _name;
    private decimal _price;

    public DetailViewModel(Product original, Action<Product> onSaved)
    {
        _original = original;
        _onSaved = onSaved;
        _name = original.Name;
        _price = original.Price;

        SaveCommand = new RelayCommand(Save, _ => !string.IsNullOrWhiteSpace(Name));
        CancelCommand = new RelayCommand(window => WindowManager.CloseWindow(window));
    }

    public string Title => $"Product #{_original.Id}";

    public string Name
    {
        get => _name;
        set
        {
            if (SetProperty(ref _name, value)) SaveCommand.RaiseCanExecuteChanged();
        }
    }

    public decimal Price
    {
        get => _price;
        set => SetProperty(ref _price, value);
    }

    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }

    private void Save(object? window)
    {
        _original.Name = Name;
        _original.Price = Price;
        _onSaved(_original);
        WindowManager.CloseWindow(window);
    }
}
