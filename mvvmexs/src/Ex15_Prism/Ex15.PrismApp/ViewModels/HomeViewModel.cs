using Ex15.Core;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;

namespace Ex15.PrismApp.ViewModels;

public class HomeViewModel : BindableBase
{
    private string _name = "Lily";

    public HomeViewModel(IEventAggregator events)
    {
        // DelegateCommand.ObservesCanExecute: the command is enabled while the observed bool property is true.
        SayHelloCommand = new DelegateCommand(
                () => events.GetEvent<StatusMessageEvent>().Publish($"Hello, {Name}! (published via EventAggregator)"))
            .ObservesCanExecute(() => HasName);
    }

    public DelegateCommand SayHelloCommand { get; }

    public string Name
    {
        get => _name;
        set
        {
            if (SetProperty(ref _name, value)) RaisePropertyChanged(nameof(HasName));
        }
    }

    public bool HasName => !string.IsNullOrWhiteSpace(Name);
}
