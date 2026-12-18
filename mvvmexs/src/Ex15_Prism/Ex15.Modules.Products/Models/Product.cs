using Prism.Mvvm;

namespace Ex15.Modules.Products.Models;

/// <summary>BindableBase is Prism's ViewModelBase (INotifyPropertyChanged + SetProperty).</summary>
public class Product : BindableBase
{
    private string _name = "";
    private decimal _price;

    public int Id { get; init; }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public decimal Price
    {
        get => _price;
        set => SetProperty(ref _price, value);
    }
}
