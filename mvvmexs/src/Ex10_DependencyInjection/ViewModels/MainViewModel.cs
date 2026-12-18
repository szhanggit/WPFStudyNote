using Ex10_DependencyInjection.Services;

namespace Ex10_DependencyInjection.ViewModels;

/// <summary>
/// All dependencies arrive through the constructor ("constructor injection").
/// MainViewModel does not know which classes implement them or how they are created,
/// so a unit test can pass fakes.
/// </summary>
public class MainViewModel : ViewModelBase
{
    private readonly IGreetingService _greetingService;
    private string _name = "";
    private string _greeting = "";

    public MainViewModel(IGreetingService greetingService,
                         IChildWindowFactory childWindowFactory,
                         SingletonOperation singleton,
                         TransientOperation transient)
    {
        _greetingService = greetingService;
        SingletonId = singleton.Id;
        TransientId = transient.Id;

        GreetCommand = new RelayCommand(_ => Greeting = _greetingService.Greet(Name));
        OpenChildCommand = new RelayCommand(_ => childWindowFactory.OpenChildWindow());
    }

    public RelayCommand GreetCommand { get; }
    public RelayCommand OpenChildCommand { get; }

    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public string Greeting { get => _greeting; private set => SetProperty(ref _greeting, value); }

    public string SingletonId { get; }
    public string TransientId { get; }
}
