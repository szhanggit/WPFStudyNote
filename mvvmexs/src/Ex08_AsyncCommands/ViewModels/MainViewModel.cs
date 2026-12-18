using System.Collections.ObjectModel;
using Ex08_AsyncCommands.Commands;
using Ex08_AsyncCommands.Services;

namespace Ex08_AsyncCommands.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly ICustomerService _service;
    private int _progress;
    private string _status = "Ready";
    private string _error = "";
    private DateTime _now = DateTime.Now;

    /// <summary>The service is passed in, so tests can supply a fake one.</summary>
    public MainViewModel(ICustomerService service)
    {
        _service = service;

        LoadCommand = new AsyncRelayCommand(LoadAsync, onError: ShowError);
        LoadFailingCommand = new AsyncRelayCommand(LoadFailingAsync, onError: ShowError);
        BlockingLoadCommand = new RelayCommand(_ => BlockingLoad());

        // IsBusy depends on the commands' IsRunning, so forward their change notifications.
        LoadCommand.PropertyChanged += (_, _) => OnPropertyChanged(nameof(IsBusy));
        LoadFailingCommand.PropertyChanged += (_, _) => OnPropertyChanged(nameof(IsBusy));

        // A ticking clock makes it easy to SEE whether the UI thread is blocked.
        var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        timer.Tick += (_, _) => Now = DateTime.Now;
        timer.Start();
    }

    /// <summary>Parameterless constructor used by XAML.</summary>
    public MainViewModel() : this(new FakeCustomerService())
    {
    }

    public ObservableCollection<Customer> Customers { get; } = new();

    public AsyncRelayCommand LoadCommand { get; }
    public AsyncRelayCommand LoadFailingCommand { get; }
    public RelayCommand BlockingLoadCommand { get; }

    public bool IsBusy => LoadCommand.IsRunning || LoadFailingCommand.IsRunning;

    public int Progress { get => _progress; private set => SetProperty(ref _progress, value); }
    public string Status { get => _status; private set => SetProperty(ref _status, value); }
    public string Error { get => _error; private set => SetProperty(ref _error, value); }
    public DateTime Now { get => _now; private set => SetProperty(ref _now, value); }

    private async Task LoadAsync(CancellationToken token)
    {
        Error = "";
        Customers.Clear();
        Progress = 0;
        Status = "Loading...";

        // Progress<T> captures the UI SynchronizationContext, so Report() updates the UI safely
        // even if the work runs on a background thread.
        var progress = new Progress<int>(p => Progress = p);

        try
        {
            var customers = await _service.LoadCustomersAsync(progress, token);

            // After "await" we are back on the UI thread, so touching the ObservableCollection is safe.
            foreach (var c in customers) Customers.Add(c);
            Status = $"Loaded {Customers.Count} customers.";
        }
        catch (OperationCanceledException)
        {
            Status = $"Cancelled at {Progress}%.";
            throw; // let AsyncRelayCommand treat it as a normal end
        }
    }

    private async Task LoadFailingAsync(CancellationToken token)
    {
        Error = "";
        Status = "Calling a service that fails...";
        await _service.LoadCustomersFailingAsync(token);
    }

    private void ShowError(Exception ex)
    {
        Status = "Failed.";
        Error = ex.Message;
    }

    /// <summary>
    /// The WRONG way: synchronous work on the UI thread. The window freezes for 3 seconds
    /// (the clock stops and the window cannot be moved).
    /// </summary>
    private void BlockingLoad()
    {
        Status = "Blocking...";
        Thread.Sleep(3000);
        Status = "Blocking call finished (did you see the clock stop?)";
    }
}
