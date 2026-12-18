using Ex09_Messenger.Messaging;
using Ex09_Messenger.ViewModels;
using Xunit;

namespace Tests.Unit;

public class Ex09_MessengerTests
{
    [Fact]
    public void Registered_handlers_receive_messages_until_unregistered()
    {
        var messenger = new Messenger(); // a private instance, not Messenger.Default: tests stay isolated
        var recipient = new object();
        var received = new List<string>();
        messenger.Register<string>(recipient, received.Add);

        messenger.Send("first");
        messenger.UnregisterAll(recipient);
        messenger.Send("second");

        Assert.Equal(new[] { "first" }, received);
    }

    [Fact]
    public void Only_handlers_for_the_sent_type_are_called()
    {
        var messenger = new Messenger();
        var ints = 0;
        messenger.Register<int>(this, _ => ints++);

        messenger.Send("not an int");

        Assert.Equal(0, ints);
    }

    [Fact]
    public void Viewmodels_cooperate_only_through_messages()
    {
        var vm = new MainViewModel(new Messenger());

        // 1. selecting in the list updates the detail ViewModel
        vm.ProductList.SelectedProduct = vm.ProductList.Products[0];
        Assert.Same(vm.ProductList.Products[0], vm.ProductDetail.Product);

        // 2. "Add to cart" in the detail updates the cart and the status bar
        vm.ProductDetail.Quantity = 2;
        vm.ProductDetail.AddToCartCommand.Execute(null);

        Assert.Single(vm.Cart.Lines);
        Assert.Equal(2 * vm.ProductList.Products[0].Price, vm.Cart.Total);
        Assert.StartsWith("2 item(s) in cart", vm.StatusText);
    }
}
