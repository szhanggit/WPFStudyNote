using Ex15.Core;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;

namespace Ex15.PrismApp.ViewModels;

/// <summary>The shell: menu + region + status bar.</summary>
public class ShellWindowViewModel : BindableBase
{
    private readonly IRegionManager _regionManager;
    private string _statusText = "Ready";

    public ShellWindowViewModel(IRegionManager regionManager, IEventAggregator events)
    {
        _regionManager = regionManager;

        NavigateCommand = new DelegateCommand<string>(viewName =>
            _regionManager.RequestNavigate(RegionNames.Content, viewName, result =>
            {
                // The callback tells whether navigation happened (it can be vetoed, see ProductDetailViewModel).
                if (result.Result == false) StatusText = $"Navigation to {viewName} was cancelled.";
            }));

        // Subscribe to an event published by any module.
        events.GetEvent<StatusMessageEvent>().Subscribe(message => StatusText = message, ThreadOption.UIThread);
    }

    public DelegateCommand<string> NavigateCommand { get; }

    public string StatusText
    {
        get => _statusText;
        set => SetProperty(ref _statusText, value);
    }
}
