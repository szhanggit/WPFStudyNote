using CommunityToolkit.Mvvm.ComponentModel;

namespace Ex14_CommunityToolkit.ViewModels;

/// <summary>
/// ObservableObject = the toolkit's ViewModelBase (INotifyPropertyChanged + SetProperty).
/// [ObservableProperty] on a private field makes the source generator write the public property:
///
///     [ObservableProperty] private string title;
///
/// becomes (roughly)
///
///     public string Title { get => title; set => SetProperty(ref title, value); }
///
/// The class must be "partial" so the generated half can be merged with ours.
/// </summary>
public partial class TodoItemViewModel : ObservableObject
{
    [ObservableProperty]
    private string _title = "";

    [ObservableProperty]
    private int _priority;

    [ObservableProperty]
    private bool _isDone;
}
