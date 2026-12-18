using System.Collections.ObjectModel;
using Ex09_Messenger.Messaging;
using Ex09_Messenger.Models;

namespace Ex09_Messenger.ViewModels;

/// <summary>Receives AddToCartMessage, sends CartChangedMessage.</summary>
public class CartViewModel : ViewModelBase
{
    private readonly IMessenger _messenger;

    public CartViewModel(IMessenger messenger)
    {
        _messenger = messenger;
        _messenger.Register<AddToCartMessage>(this, OnAddToCart);

        ClearCommand = new RelayCommand(_ => Clear(), _ => Lines.Count > 0);
    }

    public ObservableCollection<CartLine> Lines { get; } = new();

    public RelayCommand ClearCommand { get; }

    public decimal Total => Lines.Sum(l => l.Subtotal);

    private void OnAddToCart(AddToCartMessage message)
    {
        var line = Lines.FirstOrDefault(l => l.Product.Id == message.Product.Id);
        if (line is null)
            Lines.Add(new CartLine(message.Product, message.Quantity));
        else
            line.Quantity += message.Quantity;

        Changed();
    }

    private void Clear()
    {
        Lines.Clear();
        Changed();
    }

    private void Changed()
    {
        OnPropertyChanged(nameof(Total));
        ClearCommand.RaiseCanExecuteChanged();
        _messenger.Send(new CartChangedMessage(Lines.Sum(l => l.Quantity), Total));
    }
}
