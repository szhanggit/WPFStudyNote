using Ex10_DependencyInjection.Services;

namespace Ex10_DependencyInjection.ViewModels;

/// <summary>
/// Asks for two scoped and two transient instances to show the difference:
/// both scoped ids are equal (same scope), the two transient ids differ.
/// </summary>
public class ChildViewModel : ViewModelBase
{
    public ChildViewModel(SingletonOperation singleton,
                          ScopedOperation scopedA, ScopedOperation scopedB,
                          TransientOperation transientA, TransientOperation transientB)
    {
        SingletonId = singleton.Id;
        ScopedIdA = scopedA.Id;
        ScopedIdB = scopedB.Id;
        TransientIdA = transientA.Id;
        TransientIdB = transientB.Id;
    }

    public string SingletonId { get; }
    public string ScopedIdA { get; }
    public string ScopedIdB { get; }
    public string TransientIdA { get; }
    public string TransientIdB { get; }
}
