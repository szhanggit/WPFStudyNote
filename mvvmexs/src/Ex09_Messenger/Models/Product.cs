namespace Ex09_Messenger.Models;

public record Product(int Id, string Name, decimal Price, string Description);

public class CartLine : ViewModelBase
{
    private int _quantity;

    public CartLine(Product product, int quantity)
    {
        Product = product;
        _quantity = quantity;
    }

    public Product Product { get; }

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (SetProperty(ref _quantity, value)) OnPropertyChanged(nameof(Subtotal));
        }
    }

    public decimal Subtotal => Product.Price * Quantity;
}
