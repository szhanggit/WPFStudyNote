namespace Ex11_Navigation.Navigation;

/// <summary>
/// Optional interface for page ViewModels that want to know when they are shown or left.
/// </summary>
public interface INavigationAware
{
    /// <summary>Called after the page becomes current through NavigateTo (not when returning via GoBack).</summary>
    void OnNavigatedTo(object? parameter);

    /// <summary>Called before the page stops being current.</summary>
    void OnNavigatedFrom();
}

public interface INavigationService
{
    ViewModelBase? Current { get; }
    bool CanGoBack { get; }

    /// <summary>Raised after Current changed.</summary>
    event EventHandler? Navigated;

    void NavigateTo<TViewModel>(object? parameter = null) where TViewModel : ViewModelBase;
    void GoBack();
}

/// <summary>
/// Keeps the current page ViewModel and a back stack. It does not know about Views at all:
/// the View for each ViewModel type is chosen by DataTemplates in App.xaml.
/// </summary>
public class NavigationService : INavigationService
{
    private readonly Func<Type, ViewModelBase> _factory;
    private readonly Stack<ViewModelBase> _backStack = new();

    /// <param name="factory">Creates a ViewModel for a type (in App.xaml.cs this asks the DI container).</param>
    public NavigationService(Func<Type, ViewModelBase> factory) => _factory = factory;

    public ViewModelBase? Current { get; private set; }

    public bool CanGoBack => _backStack.Count > 0;

    public event EventHandler? Navigated;

    public void NavigateTo<TViewModel>(object? parameter = null) where TViewModel : ViewModelBase
    {
        var next = _factory(typeof(TViewModel));
        if (ReferenceEquals(next, Current)) return; // already there (e.g. a singleton page)

        if (Current != null)
        {
            (Current as INavigationAware)?.OnNavigatedFrom();
            _backStack.Push(Current);
        }

        Current = next;
        (next as INavigationAware)?.OnNavigatedTo(parameter);
        Navigated?.Invoke(this, EventArgs.Empty);
    }

    public void GoBack()
    {
        if (!CanGoBack) return;

        (Current as INavigationAware)?.OnNavigatedFrom();
        // The previous ViewModel instance is restored as it was (e.g. its filter text).
        // Its View is recreated by the DataTemplate, so pure view state such as scroll position is lost.
        Current = _backStack.Pop();
        Navigated?.Invoke(this, EventArgs.Empty);
    }
}
