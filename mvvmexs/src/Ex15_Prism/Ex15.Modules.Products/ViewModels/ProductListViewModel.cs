using System.Collections.ObjectModel;
using Ex15.Core;
using Ex15.Modules.Products.Models;
using Ex15.Modules.Products.Services;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Services.Dialogs;

namespace Ex15.Modules.Products.ViewModels;

/// <summary>
/// Created by the container (constructor injection) and attached to ProductListView by
/// ViewModelLocator.AutoWireViewModel, using the naming convention Views.XxxView → ViewModels.XxxViewModel.
/// </summary>
public class ProductListViewModel : BindableBase, INavigationAware
{
    private readonly IProductService _service;
    private readonly IRegionManager _regionManager;
    private readonly IDialogService _dialogService;
    private readonly IEventAggregator _events;

    public ProductListViewModel(IProductService service, IRegionManager regionManager,
                                IDialogService dialogService, IEventAggregator events)
    {
        _service = service;
        _regionManager = regionManager;
        _dialogService = dialogService;
        _events = events;

        // DelegateCommand<T> is Prism's RelayCommand<T>.
        OpenCommand = new DelegateCommand<Product>(Open);
        DeleteCommand = new DelegateCommand<Product>(Delete);
    }

    public ObservableCollection<Product> Products { get; } = new();

    public DelegateCommand<Product> OpenCommand { get; }
    public DelegateCommand<Product> DeleteCommand { get; }

    private void Open(Product product)
    {
        // Navigation with parameters: any object can be passed, not only strings.
        var parameters = new NavigationParameters { { "product", product } };
        _regionManager.RequestNavigate(RegionNames.Content, "ProductDetailView", parameters);
    }

    private void Delete(Product product)
    {
        // Prism's dialog service: show a registered dialog by name, get the result in a callback.
        var parameters = new DialogParameters { { "message", $"Delete '{product.Name}'?" } };
        _dialogService.ShowDialog(DialogNames.Confirm, parameters, result =>
        {
            if (result.Result != ButtonResult.OK) return;
            _service.Delete(product.Id);
            Products.Remove(product);
            _events.GetEvent<StatusMessageEvent>().Publish($"Deleted {product.Name}.");
        });
    }

    // ---- INavigationAware ----

    /// <summary>Reload on every visit, so edits made on the detail page are shown.</summary>
    public void OnNavigatedTo(NavigationContext navigationContext)
    {
        Products.Clear();
        foreach (var p in _service.GetAll()) Products.Add(p);
    }

    /// <summary>true = reuse this instance when navigating to ProductListView again.</summary>
    public bool IsNavigationTarget(NavigationContext navigationContext) => true;

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
    }
}
