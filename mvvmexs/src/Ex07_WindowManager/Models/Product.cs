namespace Ex07_WindowManager.Models;

public class Product : ViewModelBase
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
