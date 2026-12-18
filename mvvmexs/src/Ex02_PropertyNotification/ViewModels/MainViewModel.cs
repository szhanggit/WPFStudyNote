using System.Windows.Threading;
using Ex02_PropertyNotification.Models;

namespace Ex02_PropertyNotification.ViewModels;

/// <summary>
/// The ViewModel for MainWindow. It is set as the window's DataContext in MainWindow.xaml.
/// </summary>
public class MainViewModel : ViewModelBase
{
    private string _firstName = "Lily";
    private string _lastName = "Wang";
    private DateTime _now = DateTime.Now;
    private int _renameCount;
    private readonly DispatcherTimer _timer;

    public MainViewModel()
    {
        // The ViewModel changes its own state over time; the View just follows.
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) => Now = DateTime.Now;
        _timer.Start();
    }

    // ---- Comparison of the three notification styles ----
    public PlainPerson PlainPerson { get; } = new();
    public ManualNotifyPerson ManualPerson { get; } = new();

    /// <summary>Changes all three names from code, so you can see which ones update the UI.</summary>
    public void RenameEveryone()
    {
        _renameCount++;
        PlainPerson.Name = $"Plain Tom #{_renameCount}";   // UI does NOT update
        ManualPerson.Name = $"Manual Tom #{_renameCount}"; // UI updates
        FirstName = $"Lily #{_renameCount}";               // UI updates (and FullName too)
    }

    // ---- Properties based on ViewModelBase ----

    public string FirstName
    {
        get => _firstName;
        set
        {
            // When FirstName changes, FullName (which is calculated from it) must be announced too.
            if (SetProperty(ref _firstName, value))
            {
                OnPropertyChanged(nameof(FullName));
            }
        }
    }

    public string LastName
    {
        get => _lastName;
        set
        {
            if (SetProperty(ref _lastName, value))
            {
                OnPropertyChanged(nameof(FullName));
            }
        }
    }

    /// <summary>A read-only, calculated property. It has no field and no setter.</summary>
    public string FullName => $"{FirstName} {LastName}";

    /// <summary>Updated by a timer every second.</summary>
    public DateTime Now
    {
        get => _now;
        private set => SetProperty(ref _now, value);
    }
}
