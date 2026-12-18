using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Ex14_CommunityToolkit.Messages;

namespace Ex14_CommunityToolkit.ViewModels;

/// <summary>
/// ObservableRecipient = ObservableObject + a Messenger property + IsActive.
/// Setting IsActive = true registers every IRecipient&lt;T&gt; this class implements;
/// IsActive = false unregisters them.
/// </summary>
public partial class TodoListViewModel : ObservableRecipient, IRecipient<TodoAddedMessage>
{
    public TodoListViewModel(IMessenger messenger) : base(messenger)
    {
        Items.CollectionChanged += OnItemsChanged;
        IsActive = true;
    }

    public ObservableCollection<TodoItemViewModel> Items { get; } = new();

    /// <summary>
    /// [NotifyCanExecuteChangedFor]: when SelectedItem changes, RemoveSelectedCommand re-checks CanExecute.
    /// (In Ex03 we had to call RaiseCanExecuteChanged() by hand for this.)
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveSelectedCommand))]
    private TodoItemViewModel? _selectedItem;

    public int RemainingCount => Items.Count(i => !i.IsDone);

    /// <summary>Handles the message (IRecipient&lt;TodoAddedMessage&gt;).</summary>
    public void Receive(TodoAddedMessage message)
    {
        Items.Add(new TodoItemViewModel { Title = message.Title, Priority = message.Priority });
    }

    // ---- Commands generated from methods ----

    [RelayCommand(CanExecute = nameof(CanRemoveSelected))]
    private void RemoveSelected()
    {
        if (SelectedItem != null) Items.Remove(SelectedItem);
    }

    private bool CanRemoveSelected() => SelectedItem != null;

    [RelayCommand(CanExecute = nameof(HasCompletedItems))]
    private void ClearCompleted()
    {
        foreach (var item in Items.Where(i => i.IsDone).ToList()) Items.Remove(item);
    }

    private bool HasCompletedItems() => Items.Any(i => i.IsDone);

    /// <summary>
    /// An async method becomes an AsyncRelayCommand ("LoadSamplesCommand"):
    ///  - it is disabled while running (no double execution)
    ///  - LoadSamplesCommand.IsRunning can be bound in XAML
    ///  - IncludeCancelCommand = true also generates "LoadSamplesCancelCommand"
    /// Compare with the hand-written AsyncRelayCommand in Ex08.
    /// </summary>
    [RelayCommand(IncludeCancelCommand = true)]
    private async Task LoadSamplesAsync(CancellationToken token)
    {
        string[] samples = { "Read the WPF tutorial", "Write a ViewModel", "Bind a command", "Try the messenger" };
        foreach (var title in samples)
        {
            await Task.Delay(500, token);
            Items.Add(new TodoItemViewModel { Title = title, Priority = 2 });
        }
    }

    // ---- Keep RemainingCount and ClearCompleted's CanExecute in sync ----

    private void OnItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems != null)
            foreach (TodoItemViewModel item in e.NewItems) item.PropertyChanged += OnItemPropertyChanged;
        if (e.OldItems != null)
            foreach (TodoItemViewModel item in e.OldItems) item.PropertyChanged -= OnItemPropertyChanged;
        Refresh();
    }

    private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TodoItemViewModel.IsDone)) Refresh();
    }

    private void Refresh()
    {
        OnPropertyChanged(nameof(RemainingCount));
        ClearCompletedCommand.NotifyCanExecuteChanged();
    }
}
