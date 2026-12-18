using Ex09_Messenger.Models;

namespace Ex09_Messenger.Messaging;

// Messages are small immutable types. Records are a good fit.

/// <summary>Sent by the product list when the selection changes.</summary>
public record ProductSelectedMessage(Product? Product);

/// <summary>Sent by the product detail when "Add to cart" is clicked.</summary>
public record AddToCartMessage(Product Product, int Quantity);

/// <summary>Sent by the cart whenever its content changes.</summary>
public record CartChangedMessage(int ItemCount, decimal Total);
