using Ex15.Modules.Products.Models;

namespace Ex15.Modules.Products.Services;

public interface IProductService
{
    IReadOnlyList<Product> GetAll();
    void Update(int id, string name, decimal price);
    void Delete(int id);
}

public class InMemoryProductService : IProductService
{
    private readonly List<Product> _products = new()
    {
        new() { Id = 1, Name = "Keyboard", Price = 199 },
        new() { Id = 2, Name = "Mouse", Price = 89 },
        new() { Id = 3, Name = "Monitor", Price = 1299 },
        new() { Id = 4, Name = "Headset", Price = 299 },
    };

    public IReadOnlyList<Product> GetAll() => _products.ToList();

    public void Update(int id, string name, decimal price)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product is null) return;
        product.Name = name;
        product.Price = price;
    }

    public void Delete(int id) => _products.RemoveAll(p => p.Id == id);
}
