namespace Ex10_DependencyInjection.Services;

// ---- Services behind interfaces: ViewModels depend on the interface, the container picks the class ----

public interface IClock
{
    DateTime Now { get; }
}

public class SystemClock : IClock
{
    public DateTime Now => DateTime.Now;
}

public interface IGreetingService
{
    string Greet(string name);
}

/// <summary>A service that itself depends on another service. The container resolves the chain.</summary>
public class GreetingService : IGreetingService
{
    private readonly IClock _clock;

    public GreetingService(IClock clock) => _clock = clock;

    public string Greet(string name)
    {
        var hour = _clock.Now.Hour;
        var part = hour < 12 ? "Good morning" : hour < 18 ? "Good afternoon" : "Good evening";
        return $"{part}, {(string.IsNullOrWhiteSpace(name) ? "stranger" : name)}!";
    }
}

// ---- Lifetime demo: three classes that only differ in how they are registered ----

public abstract class Operation
{
    /// <summary>A short random id, so you can see whether two references are the same instance.</summary>
    public string Id { get; } = Guid.NewGuid().ToString("N")[..6];
}

public class SingletonOperation : Operation { }
public class ScopedOperation : Operation { }
public class TransientOperation : Operation { }
