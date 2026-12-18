using System.Windows.Threading;
using Ex10_DependencyInjection.Services;

namespace Ex10_DependencyInjection.ViewModels;

/// <summary>Resolved through the ViewModelLocator by ClockView.</summary>
public class ClockViewModel : ViewModelBase
{
    private readonly IClock _clock;
    private DateTime _now;

    public ClockViewModel(IClock clock)
    {
        _clock = clock;
        _now = clock.Now;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        timer.Tick += (_, _) => Now = _clock.Now;
        timer.Start();
    }

    public DateTime Now
    {
        get => _now;
        private set => SetProperty(ref _now, value);
    }
}
