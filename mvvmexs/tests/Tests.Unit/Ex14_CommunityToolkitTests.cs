using CommunityToolkit.Mvvm.Messaging;
using Ex14_CommunityToolkit.ViewModels;
using Xunit;

namespace Tests.Unit;

public class Ex14_CommunityToolkitTests
{
    [Fact]
    public void Generated_property_raises_PropertyChanged_also_for_dependent_property()
    {
        var messenger = new StrongReferenceMessenger();
        var vm = new MainViewModel(new NewTodoViewModel(messenger), new TodoListViewModel(messenger));
        var raised = new List<string?>();
        vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        vm.UserName = "Tom";

        Assert.Contains(nameof(MainViewModel.UserName), raised);
        Assert.Contains(nameof(MainViewModel.Greeting), raised);   // [NotifyPropertyChangedFor]
        Assert.Equal("UserName changed from 'Lily' to 'Tom'", vm.LastChange); // partial OnUserNameChanged hook
    }

    [Fact]
    public void Invalid_input_is_not_sent()
    {
        var messenger = new StrongReferenceMessenger();
        var newTodo = new NewTodoViewModel(messenger);
        var list = new TodoListViewModel(messenger);

        newTodo.Title = "ab"; // too short
        newTodo.AddCommand.Execute(null);

        Assert.True(newTodo.HasErrors);
        Assert.Contains("at least 3", newTodo.ErrorsText);
        Assert.Empty(list.Items);
    }

    [Fact]
    public void Valid_input_reaches_the_list_through_the_messenger()
    {
        var messenger = new StrongReferenceMessenger();
        var newTodo = new NewTodoViewModel(messenger);
        var list = new TodoListViewModel(messenger);

        newTodo.Title = "Write tests";
        newTodo.Priority = 1;
        newTodo.AddCommand.Execute(null);

        var item = Assert.Single(list.Items);
        Assert.Equal("Write tests", item.Title);
        Assert.Equal(1, item.Priority);
        Assert.Equal("", newTodo.Title); // form was reset
        Assert.False(newTodo.HasErrors);
    }

    [Fact]
    public void NotifyCanExecuteChangedFor_updates_RemoveSelected()
    {
        var list = new TodoListViewModel(new StrongReferenceMessenger());
        list.Items.Add(new TodoItemViewModel { Title = "a" });
        Assert.False(list.RemoveSelectedCommand.CanExecute(null));

        list.SelectedItem = list.Items[0];

        Assert.True(list.RemoveSelectedCommand.CanExecute(null));
    }

    [Fact]
    public void Completing_an_item_updates_remaining_count_and_ClearCompleted()
    {
        var list = new TodoListViewModel(new StrongReferenceMessenger());
        list.Items.Add(new TodoItemViewModel { Title = "a" });
        list.Items.Add(new TodoItemViewModel { Title = "b" });
        Assert.False(list.ClearCompletedCommand.CanExecute(null));

        list.Items[0].IsDone = true;

        Assert.Equal(1, list.RemainingCount);
        Assert.True(list.ClearCompletedCommand.CanExecute(null));

        list.ClearCompletedCommand.Execute(null);
        Assert.Equal("b", Assert.Single(list.Items).Title);
    }

    [Fact]
    public async Task Generated_async_command_can_be_cancelled()
    {
        var list = new TodoListViewModel(new StrongReferenceMessenger());

        var running = list.LoadSamplesCommand.ExecuteAsync(null);
        Assert.True(list.LoadSamplesCommand.IsRunning);

        list.LoadSamplesCancelCommand.Execute(null);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => running);

        Assert.False(list.LoadSamplesCommand.IsRunning);
        Assert.Empty(list.Items);
    }
}
