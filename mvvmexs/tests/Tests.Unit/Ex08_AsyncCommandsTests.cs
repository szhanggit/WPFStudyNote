using Ex08_AsyncCommands.Commands;
using Ex08_AsyncCommands.Services;
using Ex08_AsyncCommands.ViewModels;
using Xunit;

namespace Tests.Unit;

public class Ex08_AsyncCommandsTests
{
    /// <summary>A fake service whose LoadCustomersAsync only finishes when the test says so.</summary>
    private sealed class ControllableService : ICustomerService
    {
        public TaskCompletionSource<IReadOnlyList<Customer>> Pending { get; } = new();

        public async Task<IReadOnlyList<Customer>> LoadCustomersAsync(IProgress<int>? progress, CancellationToken token)
        {
            using (token.Register(() => Pending.TrySetCanceled(token)))
            {
                return await Pending.Task;
            }
        }

        public Task<IReadOnlyList<Customer>> LoadCustomersFailingAsync(CancellationToken token)
            => Task.FromException<IReadOnlyList<Customer>>(new InvalidOperationException("boom"));
    }

    [Fact]
    public async Task Command_is_disabled_while_running_and_enabled_again_afterwards()
    {
        var gate = new TaskCompletionSource();
        var command = new AsyncRelayCommand(_ => gate.Task);

        var running = command.ExecuteAsync();
        Assert.True(command.IsRunning);
        Assert.False(command.CanExecute(null));
        Assert.True(command.CancelCommand.CanExecute(null));

        gate.SetResult();
        await running;

        Assert.False(command.IsRunning);
        Assert.True(command.CanExecute(null));
    }

    [Fact]
    public async Task Load_fills_the_collection()
    {
        var service = new ControllableService();
        var vm = new MainViewModel(service);

        var loading = vm.LoadCommand.ExecuteAsync();
        Assert.True(vm.IsBusy);

        service.Pending.SetResult(new[] { new Customer(1, "Alice", "Beijing"), new Customer(2, "Bob", "Chengdu") });
        await loading;

        Assert.False(vm.IsBusy);
        Assert.Equal(2, vm.Customers.Count);
        Assert.Equal("Loaded 2 customers.", vm.Status);
    }

    [Fact]
    public async Task Cancel_stops_the_load_without_an_error()
    {
        var service = new ControllableService();
        var vm = new MainViewModel(service);

        var loading = vm.LoadCommand.ExecuteAsync();
        vm.LoadCommand.CancelCommand.Execute(null);
        await loading;

        Assert.StartsWith("Cancelled", vm.Status);
        Assert.Equal("", vm.Error);
        Assert.Empty(vm.Customers);
    }

    [Fact]
    public async Task An_exception_is_shown_instead_of_crashing()
    {
        var vm = new MainViewModel(new ControllableService());

        await vm.LoadFailingCommand.ExecuteAsync();

        Assert.Equal("boom", vm.Error);
        Assert.False(vm.IsBusy);
    }
}
