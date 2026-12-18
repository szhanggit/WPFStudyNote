namespace Ex11_Navigation.Services;

public record Product(int Id, string Name, decimal Price, string Description);

public interface IProductRepository
{
    IReadOnlyList<Product> GetAll();
    Product? GetById(int id);
}

public class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> _products = new()
    {
        new(1, "Keyboard", 199m, "Mechanical keyboard with blue switches."),
        new(2, "Mouse", 89m, "Wireless mouse, 2.4 GHz."),
        new(3, "Monitor", 1299m, "27-inch 2K IPS monitor."),
        new(4, "Headset", 299m, "Over-ear headset with microphone."),
        new(5, "Webcam", 259m, "1080p webcam with privacy cover."),
    };

    public IReadOnlyList<Product> GetAll() => _products;

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);
}
