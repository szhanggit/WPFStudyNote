using System.Windows.Input;

namespace Ex02_ICommandBasics;

// ICommand has two methods and one event:
//   Execute(parameter)     -> what to do
//   CanExecute(parameter)  -> may it run right now?
//   CanExecuteChanged      -> "ask me CanExecute again"
// The two classes below implement it by hand, without any helper base class,
// and show the two common ways to raise CanExecuteChanged.

/// <summary>
/// Greets the name passed in CommandParameter. It can only run when the name is not empty.
/// CanExecuteChanged is forwarded to CommandManager.RequerySuggested, so WPF re-asks
/// CanExecute by itself after keyboard or mouse input.
/// </summary>
public class GreetCommand : ICommand
{
    private readonly Action<string> _log;

    public GreetCommand(Action<string> log) => _log = log;

    public event EventHandler? CanExecuteChanged
    {
        // RequerySuggested holds handlers weakly, so command sources are not kept alive.
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter)
    {
        var ok = parameter is string s && !string.IsNullOrWhiteSpace(s);
        _log($"GreetCommand.CanExecute(\"{parameter}\") -> {ok}");
        return ok;
    }

    public void Execute(object? parameter)
    {
        _log($"GreetCommand.Execute: Hello, {parameter}!");
    }
}

/// <summary>
/// A command that can run a limited number of times. Its CanExecute depends on state that
/// WPF knows nothing about, so the command raises CanExecuteChanged itself.
/// </summary>
public class LimitedCommand : ICommand
{
    private readonly Action<string> _log;
    private int _remaining;

    public LimitedCommand(int times, Action<string> log)
    {
        _remaining = times;
        _log = log;
    }

    public int Remaining => _remaining;

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => _remaining > 0;

    public void Execute(object? parameter)
    {
        _remaining--;
        _log($"LimitedCommand.Execute from {parameter ?? "(no parameter)"}; {_remaining} left");
        RaiseCanExecuteChanged();
    }

    public void Reset(int times)
    {
        _remaining = times;
        _log($"LimitedCommand reset to {times}");
        RaiseCanExecuteChanged();
    }

    // Every command source (Button, MenuItem, ...) listening to this event calls CanExecute again.
    private void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
