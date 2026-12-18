using System.Windows.Input;

namespace Ex03_Commands.Commands;

/// <summary>
/// A reusable ICommand: the ViewModel passes in "what to do" (execute) and,
/// optionally, "can it be done now" (canExecute).
///
/// ICommand has three members:
///   Execute(parameter)     - what to do
///   CanExecute(parameter)  - can it be done now? A Button bound to the command is disabled when this is false.
///   CanExecuteChanged      - tells the button to call CanExecute again.
/// </summary>
public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Func<object?, bool>? _canExecute;

    /// <summary>A command that can always run.</summary>
    public RelayCommand(Action<object?> execute) : this(execute, null)
    {
    }

    /// <summary>A command whose availability can change.</summary>
    public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

    public void Execute(object? parameter) => _execute(parameter);

    /// <summary>
    /// Call this when something that affects CanExecute has changed.
    /// (Alternative: forward CanExecuteChanged to CommandManager.RequerySuggested, which WPF raises
    ///  after most user input. That is automatic, but less predictable and does not work in unit tests.)
    /// </summary>
    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}

/// <summary>
/// Strongly-typed version: the CommandParameter is converted to T for you.
/// </summary>
public class RelayCommand<T> : ICommand
{
    private readonly Action<T?> _execute;
    private readonly Func<T?, bool>? _canExecute;

    public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(Convert(parameter)) ?? true;

    public void Execute(object? parameter) => _execute(Convert(parameter));

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

    // XAML passes CommandParameter="5" as a string, so convert it when T is e.g. int.
    private static T? Convert(object? parameter)
    {
        if (parameter is null) return default;
        if (parameter is T typed) return typed;
        return (T)System.Convert.ChangeType(parameter, typeof(T));
    }
}
