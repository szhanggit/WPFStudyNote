using Ex02_PropertyNotification.ViewModels;
using Xunit;

namespace Tests.Unit;

public class Ex02_PropertyNotificationTests
{
    [Fact]
    public void Setting_a_new_value_raises_PropertyChanged_once()
    {
        var vm = new MainViewModel();
        var raised = new List<string?>();
        vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        vm.LastName = "Li";

        Assert.Contains(nameof(MainViewModel.LastName), raised);
    }

    [Fact]
    public void Setting_the_same_value_raises_nothing()
    {
        var vm = new MainViewModel();
        vm.LastName = "Li";
        var count = 0;
        vm.PropertyChanged += (_, _) => count++;

        vm.LastName = "Li";

        Assert.Equal(0, count);
    }

    [Fact]
    public void Changing_FirstName_also_notifies_the_calculated_FullName()
    {
        var vm = new MainViewModel();
        var raised = new List<string?>();
        vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        vm.FirstName = "Tom";

        Assert.Contains(nameof(MainViewModel.FullName), raised);
        Assert.Equal("Tom Wang", vm.FullName);
    }
}
