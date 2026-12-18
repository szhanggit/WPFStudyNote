using Ex11_Navigation.Navigation;
using Ex11_Navigation.Services;

namespace Ex11_Navigation.ViewModels;

public class HomeViewModel : ViewModelBase
{
    public HomeViewModel(SettingsViewModel settings)
    {
        Welcome = $"Welcome, {settings.UserName}!";
    }

    public string Welcome { get; }
}

/// <summary>A list page that navigates to a detail page, passing the product id as parameter.</summary>
public class ProductListViewModel : ViewModelBase
{
    private string _filter = "";

    public ProductListViewModel(IProductRepository repository, INavigationService navigation)
    {
        AllProducts = repository.GetAll();
        OpenCommand = new RelayCommand(p =>
        {
            if (p is Product product) navigation.NavigateTo<ProductDetailViewModel>(product.Id);
        });
    }

    public IReadOnlyList<Product> AllProducts { get; }

    public IEnumerable<Product> Products =>
        AllProducts.Where(p => p.Name.Contains(Filter, StringComparison.OrdinalIgnoreCase));

    /// <summary>Kept when you come back with "Back", because GoBack restores the same instance.</summary>
    public string Filter
    {
        get => _filter;
        set
        {
            if (SetProperty(ref _filter, value)) OnPropertyChanged(nameof(Products));
        }
    }

    public RelayCommand OpenCommand { get; }
}

/// <summary>Receives its parameter through INavigationAware.OnNavigatedTo.</summary>
public class ProductDetailViewModel : ViewModelBase, INavigationAware
{
    private readonly IProductRepository _repository;
    private Product? _product;

    public ProductDetailViewModel(IProductRepository repository, INavigationService navigation)
    {
        _repository = repository;
        BackCommand = new RelayCommand(_ => navigation.GoBack());
    }

    public Product? Product
    {
        get => _product;
        private set => SetProperty(ref _product, value);
    }

    public RelayCommand BackCommand { get; }

    public void OnNavigatedTo(object? parameter)
    {
        if (parameter is int id)
        {
            Product = _repository.GetById(id);
        }
    }

    public void OnNavigatedFrom()
    {
    }
}

/// <summary>Registered as a singleton, so its values survive leaving and returning to the page.</summary>
public class SettingsViewModel : ViewModelBase, INavigationAware
{
    private string _userName = "Lily";
    private bool _darkMode;
    private int _visitCount;

    public string UserName { get => _userName; set => SetProperty(ref _userName, value); }
    public bool DarkMode { get => _darkMode; set => SetProperty(ref _darkMode, value); }
    public int VisitCount { get => _visitCount; private set => SetProperty(ref _visitCount, value); }

    public void OnNavigatedTo(object? parameter) => VisitCount++;

    public void OnNavigatedFrom()
    {
    }
}
