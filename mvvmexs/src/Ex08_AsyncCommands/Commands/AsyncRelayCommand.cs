using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Ex08_AsyncCommands.Commands;

/// <summary>
/// An ICommand for asynchronous work.
///
/// ICommand.Execute returns void, so an async method can't simply be returned from it.
/// This class solves the usual problems:
///  1. Re-entrancy: CanExecute is false while the task runs, so double clicks do not start it twice.
///  2. Busy state: IsRunning (bindable) for progress bars or spinners.
///  3. Cancellation: CancelCommand cancels the CancellationToken passed to the work.
///  4. Exceptions: caught and passed to onError, instead of crashing the app from an "async void".
///  5. Testability: ExecuteAsync returns the Task, so unit tests can await it.
/// </summary>
public class AsyncRelayCommand : ICommand, INotifyPropertyChanged
{
    private readonly Func<CancellationToken, Task> _execute;
    private readonly Func<bool>? _canExecute;
    private readonly Action<Exception>? _onError;
    private readonly CancelCommandImpl _cancelCommand;
    private CancellationTokenSource? _cts;
    private bool _isRunning;

    public AsyncRelayCommand(Func<CancellationToken, Task> execute,
                             Func<bool>? canExecute = null,
                             Action<Exception>? onError = null)
    {
        _execute = execute;
        _canExecute = canExecute;
        _onError = onError;
        _cancelCommand = new CancelCommandImpl(this);
    }

    public event EventHandler? CanExecuteChanged;
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>True while the task is running.</summary>
    public bool IsRunning
    {
        get => _isRunning;
        private set
        {
            if (_isRunning == value) return;
            _isRunning = value;
            OnPropertyChanged();
            RaiseCanExecuteChanged();
            _cancelCommand.RaiseCanExecuteChanged();
        }
    }

    /// <summary>Bind a "Cancel" button to this. Enabled only while the task runs.</summary>
    public ICommand CancelCommand => _cancelCommand;

    public bool CanExecute(object? parameter) => !IsRunning && (_canExecute?.Invoke() ?? true);

    /// <summary>
    /// Called by WPF. "async void" is acceptable ONLY here (an event-handler-like entry point),
    /// and only because ExecuteAsync never lets an exception escape when onError is given.
    /// </summary>
    public async void Execute(object? parameter) => await ExecuteAsync();

    public async Task ExecuteAsync()
    {
        if (!CanExecute(null)) return;

        _cts = new CancellationTokenSource();
        IsRunning = true;
        try
        {
            await _execute(_cts.Token);
        }
        catch (OperationCanceledException)
        {
            // Cancellation is a normal outcome, not an error.
        }
        catch (Exception ex) when (_onError != null)
        {
            _onError(ex);
        }
        finally
        {
            IsRunning = false;
            _cts.Dispose();
            _cts = null;
        }
    }

    public void Cancel() => _cts?.Cancel();

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private sealed class CancelCommandImpl : ICommand
    {
        private readonly AsyncRelayCommand _owner;
        public CancelCommandImpl(AsyncRelayCommand owner) => _owner = owner;
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => _owner.IsRunning;
        public void Execute(object? parameter) => _owner.Cancel();
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
