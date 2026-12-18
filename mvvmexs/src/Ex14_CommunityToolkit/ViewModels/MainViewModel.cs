using CommunityToolkit.Mvvm.ComponentModel;

namespace Ex14_CommunityToolkit.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public MainViewModel(NewTodoViewModel newTodo, TodoListViewModel todoList)
    {
        NewTodo = newTodo;
        TodoList = todoList;
    }

    public NewTodoViewModel NewTodo { get; }
    public TodoListViewModel TodoList { get; }

    /// <summary>
    /// [NotifyPropertyChangedFor]: when UserName changes, PropertyChanged is also raised for Greeting
    /// (compare with Ex02, where FullName had to be announced by hand in the setters).
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Greeting))]
    private string _userName = "Lily";

    public string Greeting => $"Hello, {UserName}! Here is your to-do list.";

    [ObservableProperty]
    private string _lastChange = "";

    /// <summary>
    /// A generated "partial method hook": called after UserName changes.
    /// There are also On...Changing hooks that run before the change.
    /// </summary>
    partial void OnUserNameChanged(string? oldValue, string newValue)
    {
        LastChange = $"UserName changed from '{oldValue}' to '{newValue}'";
    }
}
