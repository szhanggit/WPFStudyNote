using Ex15.Core;
using Ex15.Modules.Products.Services;
using Ex15.Modules.Products.ViewModels;
using Prism.Events;
using Prism.Services.Dialogs;
using Xunit;

namespace Tests.Unit;

public class Ex15_PrismTests
{
    /// <summary>Prism 8's IDialogService: answers every dialog with a prepared result.</summary>
    private sealed class FakeDialogService : IDialogService
    {
        public ButtonResult Answer { get; set; } = ButtonResult.OK;
        public int Calls { get; private set; }

        public void Show(string name, IDialogParameters parameters, Action<IDialogResult> callback) => Answer_(callback);
        public void Show(string name, IDialogParameters parameters, Action<IDialogResult> callback, string windowName) => Answer_(callback);
        public void ShowDialog(string name, IDialogParameters parameters, Action<IDialogResult> callback) => Answer_(callback);
        public void ShowDialog(string name, IDialogParameters parameters, Action<IDialogResult> callback, string windowName) => Answer_(callback);

        private void Answer_(Action<IDialogResult> callback)
        {
            Calls++;
            callback(new DialogResult(Answer));
        }
    }

    private static (ProductDetailViewModel vm, InMemoryProductService service, EventAggregator events, FakeDialogService dialogs) Create()
    {
        var service = new InMemoryProductService();
        var events = new EventAggregator();
        var dialogs = new FakeDialogService();
        var vm = new ProductDetailViewModel(service, events, dialogs);
        vm.Load(service.GetAll()[0]);
        return (vm, service, events, dialogs);
    }

    [Fact]
    public void Save_is_enabled_only_after_a_change_ObservesProperty()
    {
        var (vm, _, _, _) = Create();
        Assert.False(vm.SaveCommand.CanExecute());

        vm.Name = "Gaming keyboard";
        Assert.True(vm.SaveCommand.CanExecute());

        vm.Name = " ";
        Assert.False(vm.SaveCommand.CanExecute());
    }

    [Fact]
    public void Save_updates_the_service_and_publishes_a_status_event()
    {
        var (vm, service, events, _) = Create();
        string? status = null;
        events.GetEvent<StatusMessageEvent>().Subscribe(s => status = s);

        vm.Name = "Gaming keyboard";
        vm.Price = 249;
        vm.SaveCommand.Execute();

        Assert.Equal("Gaming keyboard", service.GetAll()[0].Name);
        Assert.Equal(249, service.GetAll()[0].Price);
        Assert.Equal("Saved Gaming keyboard.", status);
        Assert.False(vm.IsDirty);
    }

    [Theory]
    [InlineData(ButtonResult.OK, true)]
    [InlineData(ButtonResult.Cancel, false)]
    public void Leaving_with_unsaved_changes_asks_first(ButtonResult answer, bool expectedAllowed)
    {
        var (vm, _, _, dialogs) = Create();
        dialogs.Answer = answer;
        vm.Name = "changed";
        bool? allowed = null;

        vm.ConfirmNavigationRequest(null!, ok => allowed = ok);

        Assert.Equal(1, dialogs.Calls);
        Assert.Equal(expectedAllowed, allowed);
    }

    [Fact]
    public void Leaving_without_changes_does_not_ask()
    {
        var (vm, _, _, dialogs) = Create();
        bool? allowed = null;

        vm.ConfirmNavigationRequest(null!, ok => allowed = ok);

        Assert.Equal(0, dialogs.Calls);
        Assert.True(allowed);
    }
}
