using Ex03_Commands.Commands;
using Ex03_Commands.ViewModels;
using Xunit;

namespace Tests.Unit;

public class Ex03_CommandsTests
{
    [Fact]
    public void RelayCommand_runs_the_action_and_asks_canExecute()
    {
        var executed = false;
        var allowed = false;
        var command = new RelayCommand(_ => executed = true, _ => allowed);

        Assert.False(command.CanExecute(null));
        allowed = true;
        Assert.True(command.CanExecute(null));

        command.Execute(null);
        Assert.True(executed);
    }

    [Fact]
    public void Decrement_is_disabled_at_zero_and_enabled_after_increment()
    {
        var vm = new CounterViewModel();
        var canExecuteChangedRaised = false;
        vm.DecrementCommand.CanExecuteChanged += (_, _) => canExecuteChangedRaised = true;

        Assert.False(vm.DecrementCommand.CanExecute(null));

        vm.IncrementCommand.Execute(null);

        Assert.Equal(1, vm.Count);
        Assert.True(canExecuteChangedRaised);
        Assert.True(vm.DecrementCommand.CanExecute(null));
    }

    [Fact]
    public void AddCommand_converts_the_string_parameter_from_XAML()
    {
        var vm = new CounterViewModel();

        vm.AddCommand.Execute("5"); // CommandParameter="5" arrives as a string

        Assert.Equal(5, vm.Count);
    }
}
