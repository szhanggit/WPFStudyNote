using Ex11_Navigation.Navigation;

namespace Ex11_Navigation.ViewModels;

/// <summary>
/// The shell: a menu plus a ContentControl bound to CurrentPage.
/// It forwards the navigation service's state to the View.
/// </summary>
public class MainViewModel : ViewModelBase
{
    private readonly INavigationService _navigation;

    public MainViewModel(INavigationService navigation)
    {
        _navigation = navigation;

        GoHomeCommand = new RelayCommand(_ => _navigation.NavigateTo<HomeViewModel>());
        GoProductsCommand = new RelayCommand(_ => _navigation.NavigateTo<ProductListViewModel>());
        GoSettingsCommand = new RelayCommand(_ => _navigation.NavigateTo<SettingsViewModel>());
        GoBackCommand = new RelayCommand(_ => _navigation.GoBack(), _ => _navigation.CanGoBack);

        _navigation.Navigated += (_, _) =>
        {
            OnPropertyChanged(nameof(CurrentPage));
            GoBackCommand.RaiseCanExecuteChanged();
        };
    }

    /// <summary>The page ViewModel to display. A DataTemplate turns it into a View.</summary>
    public ViewModelBase? CurrentPage => _navigation.Current;

    public RelayCommand GoHomeCommand { get; }
    public RelayCommand GoProductsCommand { get; }
    public RelayCommand GoSettingsCommand { get; }
    public RelayCommand GoBackCommand { get; }
}
