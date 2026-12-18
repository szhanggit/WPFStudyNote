namespace Ex08_AsyncCommands.Services;

public record Customer(int Id, string Name, string City);

/// <summary>An abstraction over a slow data source (database, web API...).</summary>
public interface ICustomerService
{
    Task<IReadOnlyList<Customer>> LoadCustomersAsync(IProgress<int>? progress, CancellationToken token);
    Task<IReadOnlyList<Customer>> LoadCustomersFailingAsync(CancellationToken token);
}

/// <summary>Simulates a slow service with Task.Delay.</summary>
public class FakeCustomerService : ICustomerService
{
    private static readonly string[] Names = { "Alice", "Bob", "Cindy", "David", "Emma", "Frank", "Grace", "Henry", "Ivy", "Jack" };
    private static readonly string[] Cities = { "Beijing", "Shanghai", "Chengdu", "Nanjing" };

    public async Task<IReadOnlyList<Customer>> LoadCustomersAsync(IProgress<int>? progress, CancellationToken token)
    {
        var result = new List<Customer>();
        for (var i = 0; i < Names.Length; i++)
        {
            // Task.Delay does not block a thread. Passing the token makes cancellation take effect at once.
            await Task.Delay(300, token);
            result.Add(new Customer(i + 1, Names[i], Cities[i % Cities.Length]));
            progress?.Report((i + 1) * 100 / Names.Length);
        }
        return result;
    }

    public async Task<IReadOnlyList<Customer>> LoadCustomersFailingAsync(CancellationToken token)
    {
        await Task.Delay(800, token);
        throw new InvalidOperationException("The server returned an error (simulated).");
    }
}
