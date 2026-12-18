using System.Collections.ObjectModel;
using Ex09_Messenger.Messaging;
using Ex09_Messenger.Models;

namespace Ex09_Messenger.ViewModels;

/// <summary>Sender only: it announces the selection and does not know who listens.</summary>
public class ProductListViewModel : ViewModelBase
{
    private readonly IMessenger _messenger;
    private Product? _selectedProduct;

    public ProductListViewModel(IMessenger messenger)
    {
        _messenger = messenger;
        Products = new ObservableCollection<Product>
        {
            new(1, "Keyboard", 199m, "Mechanical keyboard with blue switches."),
            new(2, "Mouse", 89m, "Wireless mouse, 2.4 GHz."),
            new(3, "Monitor", 1299m, "27-inch 2K IPS monitor."),
            new(4, "Headset", 299m, "Over-ear headset with microphone."),
        };
    }

    public ObservableCollection<Product> Products { get; }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            if (SetProperty(ref _selectedProduct, value))
            {
                _messenger.Send(new ProductSelectedMessage(value));
            }
        }
    }
}
