using Ex09_Messenger.Messaging;
using Ex09_Messenger.Models;

namespace Ex09_Messenger.ViewModels;

/// <summary>Receiver (ProductSelectedMessage) and sender (AddToCartMessage).</summary>
public class ProductDetailViewModel : ViewModelBase
{
    private readonly IMessenger _messenger;
    private Product? _product;
    private int _quantity = 1;

    public ProductDetailViewModel(IMessenger messenger)
    {
        _messenger = messenger;
        _messenger.Register<ProductSelectedMessage>(this, m => Product = m.Product);

        AddToCartCommand = new RelayCommand(
            _ => _messenger.Send(new AddToCartMessage(Product!, Quantity)),
            _ => Product != null && Quantity > 0);
    }

    public RelayCommand AddToCartCommand { get; }

    public Product? Product
    {
        get => _product;
        private set
        {
            if (SetProperty(ref _product, value))
            {
                OnPropertyChanged(nameof(HasProduct));
                Quantity = 1;
                AddToCartCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public bool HasProduct => Product != null;

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (SetProperty(ref _quantity, value)) AddToCartCommand.RaiseCanExecuteChanged();
        }
    }
}
