using System.Windows.Input;

namespace Ex05_RelayCommand;

/// <summary>
/// The RelayCommand from the tutorial: an ICommand that "relays" its work to two delegates,
/// so a ViewModel can create commands without writing a new class for each one.
///   1. a Func&lt;object?, bool&gt;  - may the command run?
///   2. an Action&lt;object?&gt;      - what the command does
///   3. two constructors
///   4. CanExecute / Execute call the delegates
///   5. OnCanExecuteChanged() raises CanExecuteChanged
/// </summary>
public class RelayCommand : ICommand
{
    private readonly Func<object?, bool>? _canExecuteFunc;
    private readonly Action<object?> _executeAction;

    public event EventHandler? CanExecuteChanged;

    /// <summary>For a command that can always run.</summary>
    public RelayCommand(Action<object?> execute) : this(execute, null)
    {
    }

    /// <summary>For a command whose availability changes.</summary>
    public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute)
    {
        _executeAction = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecuteFunc = canExecute;
    }

    public bool CanExecute(object? parameter) => _canExecuteFunc?.Invoke(parameter) ?? true;

    public void Execute(object? parameter) => _executeAction(parameter);

    /// <summary>Call this whenever something that CanExecute depends on has changed.</summary>
    public void OnCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}

/// <summary>
/// Extra: a typed variant, so the delegates receive a T instead of object.
/// </summary>
public class RelayCommand<T> : ICommand
{
    private readonly Func<T?, bool>? _canExecute;
    private readonly Action<T?> _execute;

    public event EventHandler? CanExecuteChanged;

    public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(Cast(parameter)) ?? true;

    public void Execute(object? parameter) => _execute(Cast(parameter));

    public void OnCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

    private static T? Cast(object? parameter) => parameter is T t ? t : default;
}
