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
/// IConfirmNavigationRequest (extends INavigationAware): lets the page veto leaving it,
/// here to warn about unsaved changes.
/// </summary>
public class ProductDetailViewModel : BindableBase, IConfirmNavigationRequest
{
    private readonly IProductService _service;
    private readonly IEventAggregator _events;
    private readonly IDialogService _dialogService;
    private IRegionNavigationJournal? _journal;
    private Product? _product;
    private string _name = "";
    private decimal _price;
    private bool _isDirty;

    public ProductDetailViewModel(IProductService service, IEventAggregator events, IDialogService dialogService)
    {
        _service = service;
        _events = events;
        _dialogService = dialogService;

        // ObservesProperty: Prism re-evaluates CanSave whenever Name or IsDirty raise PropertyChanged,
        // so no manual RaiseCanExecuteChanged() is needed.
        SaveCommand = new DelegateCommand(Save, CanSave)
            .ObservesProperty(() => Name)
            .ObservesProperty(() => IsDirty);

        GoBackCommand = new DelegateCommand(() => _journal?.GoBack());
    }

    public DelegateCommand SaveCommand { get; }
    public DelegateCommand GoBackCommand { get; }

    public string Title => _product is null ? "" : $"Product #{_product.Id}";

    public string Name
    {
        get => _name;
        set
        {
            if (SetProperty(ref _name, value)) IsDirty = true;
        }
    }

    public decimal Price
    {
        get => _price;
        set
        {
            if (SetProperty(ref _price, value)) IsDirty = true;
        }
    }

    public bool IsDirty
    {
        get => _isDirty;
        private set => SetProperty(ref _isDirty, value);
    }

    /// <summary>Copies the product into the editable fields. Public so tests can call it without navigation.</summary>
    public void Load(Product product)
    {
        _product = product;
        _name = product.Name;
        _price = product.Price;
        RaisePropertyChanged(nameof(Title));
        RaisePropertyChanged(nameof(Name));
        RaisePropertyChanged(nameof(Price));
        IsDirty = false;
    }

    private bool CanSave() => IsDirty && !string.IsNullOrWhiteSpace(Name);

    private void Save()
    {
        if (_product is null) return;
        _service.Update(_product.Id, Name.Trim(), Price);
        IsDirty = false;
        _events.GetEvent<StatusMessageEvent>().Publish($"Saved {Name.Trim()}.");
        _journal?.GoBack();
    }

    // ---- Navigation ----

    public void OnNavigatedTo(NavigationContext navigationContext)
    {
        // The journal records the navigation history of the region (Back/Forward).
        _journal = navigationContext.NavigationService.Journal;
        var product = navigationContext.Parameters.GetValue<Product>("product");
        if (product != null) Load(product);
    }

    /// <summary>Reuse this instance only for the same product; another product gets a new instance.</summary>
    public bool IsNavigationTarget(NavigationContext navigationContext)
        => navigationContext.Parameters.GetValue<Product>("product")?.Id == _product?.Id;

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
    }

    /// <summary>Called before leaving. Call continuationCallback(true) to allow, (false) to stay.</summary>
    public void ConfirmNavigationRequest(NavigationContext navigationContext, Action<bool> continuationCallback)
    {
        if (!IsDirty)
        {
            continuationCallback(true);
            return;
        }

        var parameters = new DialogParameters { { "message", "You have unsaved changes. Leave this page anyway?" } };
        _dialogService.ShowDialog(DialogNames.Confirm, parameters,
            result => continuationCallback(result.Result == ButtonResult.OK));
    }
}
