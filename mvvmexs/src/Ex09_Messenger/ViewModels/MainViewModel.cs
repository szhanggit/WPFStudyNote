using Ex09_Messenger.Messaging;

namespace Ex09_Messenger.ViewModels;

/// <summary>
/// Composes the child ViewModels. Note that the children never reference each other:
/// they share only the messenger.
/// </summary>
public class MainViewModel : ViewModelBase
{
    private string _statusText = "Cart is empty.";

    public MainViewModel(IMessenger messenger)
    {
        ProductList = new ProductListViewModel(messenger);
        ProductDetail = new ProductDetailViewModel(messenger);
        Cart = new CartViewModel(messenger);

        // The status bar is one more independent listener.
        messenger.Register<CartChangedMessage>(this, m =>
            StatusText = m.ItemCount == 0 ? "Cart is empty." : $"{m.ItemCount} item(s) in cart, total {m.Total:0.00}");
    }

    public MainViewModel() : this(Messenger.Default)
    {
    }

    public ProductListViewModel ProductList { get; }
    public ProductDetailViewModel ProductDetail { get; }
    public CartViewModel Cart { get; }

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }
}
