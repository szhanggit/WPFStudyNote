using Ex03_Commands.Commands;

namespace Ex03_Commands.ViewModels;

/// <summary>
/// A ViewModel that exposes commands instead of the View handling Click events.
/// The View only says "this button runs IncrementCommand"; all logic lives here and can be unit-tested.
/// </summary>
public class CounterViewModel : ViewModelBase
{
    private int _count;
    private string _lastAction = "(nothing yet)";

    public CounterViewModel()
    {
        IncrementCommand = new RelayCommand(_ => Count++);

        // CanExecute: the "-1" button is disabled while Count is 0.
        DecrementCommand = new RelayCommand(_ => Count--, _ => Count > 0);

        // CommandParameter: the same command, different arguments from XAML.
        AddCommand = new RelayCommand<int>(amount => Count += amount, amount => amount > 0);

        ResetCommand = new RelayCommand(_ => Count = 0, _ => Count != 0);
    }

    public RelayCommand IncrementCommand { get; }
    public RelayCommand DecrementCommand { get; }
    public RelayCommand<int> AddCommand { get; }
    public RelayCommand ResetCommand { get; }

    public int Count
    {
        get => _count;
        set
        {
            var old = _count;
            if (SetProperty(ref _count, value))
            {
                LastAction = $"{old} → {value}";
                // Count affects whether Decrement/Reset can run, so tell the buttons to re-check.
                DecrementCommand.RaiseCanExecuteChanged();
                ResetCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string LastAction
    {
        get => _lastAction;
        private set => SetProperty(ref _lastAction, value);
    }
}
