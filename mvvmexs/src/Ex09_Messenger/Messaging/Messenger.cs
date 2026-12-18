namespace Ex09_Messenger.Messaging;

/// <summary>
/// A messenger (also called event aggregator / message bus) lets ViewModels talk to each other
/// WITHOUT holding references to each other:
///   - a sender only knows the message type it sends
///   - a receiver only knows the message type it listens for
/// The message type (a small class/record) is the contract between them.
/// </summary>
public interface IMessenger
{
    void Register<TMessage>(object recipient, Action<TMessage> handler);
    void Unregister<TMessage>(object recipient);
    void UnregisterAll(object recipient);
    void Send<TMessage>(TMessage message);
}

/// <summary>
/// A minimal, thread-safe implementation.
/// It keeps STRONG references to recipients: a ViewModel that registers must call UnregisterAll when
/// it is no longer needed, or it stays in memory (a classic leak). CommunityToolkit.Mvvm's
/// WeakReferenceMessenger (see Ex14) solves this with weak references.
/// </summary>
public class Messenger : IMessenger
{
    /// <summary>A shared instance for the whole app. Inject IMessenger where possible (easier to test).</summary>
    public static Messenger Default { get; } = new();

    private readonly object _lock = new();

    // message type → list of (recipient, handler)
    private readonly Dictionary<Type, List<(object Recipient, Delegate Handler)>> _subscriptions = new();

    public void Register<TMessage>(object recipient, Action<TMessage> handler)
    {
        lock (_lock)
        {
            if (!_subscriptions.TryGetValue(typeof(TMessage), out var list))
            {
                list = new List<(object, Delegate)>();
                _subscriptions[typeof(TMessage)] = list;
            }
            list.Add((recipient, handler));
        }
    }

    public void Unregister<TMessage>(object recipient)
    {
        lock (_lock)
        {
            if (_subscriptions.TryGetValue(typeof(TMessage), out var list))
            {
                list.RemoveAll(s => ReferenceEquals(s.Recipient, recipient));
            }
        }
    }

    public void UnregisterAll(object recipient)
    {
        lock (_lock)
        {
            foreach (var list in _subscriptions.Values)
            {
                list.RemoveAll(s => ReferenceEquals(s.Recipient, recipient));
            }
        }
    }

    public void Send<TMessage>(TMessage message)
    {
        // Copy the handlers inside the lock, invoke them outside it
        // (a handler may itself register, unregister or send).
        Action<TMessage>[] handlers;
        lock (_lock)
        {
            if (!_subscriptions.TryGetValue(typeof(TMessage), out var list)) return;
            handlers = list.Select(s => (Action<TMessage>)s.Handler).ToArray();
        }

        foreach (var handler in handlers)
        {
            handler(message);
        }
    }
}
