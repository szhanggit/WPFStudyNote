using Ex11_Navigation;
using Ex11_Navigation.Navigation;
using Ex11_Navigation.Services;
using Ex11_Navigation.ViewModels;
using Xunit;

namespace Tests.Unit;

public class Ex11_NavigationTests
{
    /// <summary>Builds the same object graph as App.xaml.cs, without a DI container.</summary>
    private static (NavigationService nav, SettingsViewModel settings) Create()
    {
        var repository = new InMemoryProductRepository();
        var settings = new SettingsViewModel();
        NavigationService? nav = null;
        nav = new NavigationService(type => type.Name switch
        {
            nameof(HomeViewModel) => new HomeViewModel(settings),
            nameof(ProductListViewModel) => new ProductListViewModel(repository, nav!),
            nameof(ProductDetailViewModel) => new ProductDetailViewModel(repository, nav!),
            nameof(SettingsViewModel) => settings,
            _ => throw new InvalidOperationException(type.Name)
        });
        return (nav, settings);
    }

    [Fact]
    public void NavigateTo_passes_the_parameter_to_OnNavigatedTo()
    {
        var (nav, _) = Create();

        nav.NavigateTo<ProductDetailViewModel>(3);

        var detail = Assert.IsType<ProductDetailViewModel>(nav.Current);
        Assert.Equal(3, detail.Product!.Id);
    }

    [Fact]
    public void GoBack_restores_the_previous_instance_with_its_state()
    {
        var (nav, _) = Create();
        nav.NavigateTo<ProductListViewModel>();
        var list = (ProductListViewModel)nav.Current!;
        list.Filter = "mo";

        list.OpenCommand.Execute(list.Products.First());
        Assert.IsType<ProductDetailViewModel>(nav.Current);
        Assert.True(nav.CanGoBack);

        nav.GoBack();

        Assert.Same(list, nav.Current);
        Assert.Equal("mo", ((ProductListViewModel)nav.Current!).Filter);
    }

    [Fact]
    public void MainViewModel_exposes_the_current_page_and_back_availability()
    {
        var (nav, _) = Create();
        var main = new MainViewModel(nav);
        var changed = new List<string?>();
        main.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        main.GoHomeCommand.Execute(null);
        Assert.IsType<HomeViewModel>(main.CurrentPage);
        Assert.False(main.GoBackCommand.CanExecute(null));

        main.GoSettingsCommand.Execute(null);
        Assert.True(main.GoBackCommand.CanExecute(null));
        Assert.Contains(nameof(MainViewModel.CurrentPage), changed);
    }

    [Fact]
    public void A_singleton_page_counts_its_visits()
    {
        var (nav, settings) = Create();

        nav.NavigateTo<SettingsViewModel>();
        nav.NavigateTo<HomeViewModel>();
        nav.NavigateTo<SettingsViewModel>();

        Assert.Equal(2, settings.VisitCount);
    }
}
