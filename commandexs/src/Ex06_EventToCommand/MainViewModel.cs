using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace Ex06_EventToCommand;

/// <summary>
/// Every command here is triggered by an EVENT in the view (TextChanged, SelectionChanged,
/// MouseDoubleClick, Loaded, MouseMove...), not by a control's Command property.
/// </summary>
public class MainViewModel : INotifyPropertyChanged
{
    private static readonly string[] AllCities =
        { "Beijing", "Shanghai", "Nanjing", "Chengdu", "Shenzhen", "Hangzhou", "Wuhan", "Xi'an", "Changsha", "Suzhou" };

    private string _status = "";
    private string _mousePosition = "Move the mouse over the box";

    public ObservableCollection<string> Cities { get; } = new();
    public ObservableCollection<string> Log { get; } = new();

    public ICommand LoadedCmd { get; }
    public ICommand SearchCmd { get; }
    public ICommand SelectionChangedCmd { get; }
    public ICommand OpenCityCmd { get; }
    public ICommand MouseMoveCmd { get; }
    public ICommand TileClickCmd { get; }

    public MainViewModel()
    {
        // Window.Loaded -> LoadedCmd
        LoadedCmd = new RelayCommand(_ =>
        {
            Fill("");
            Write("Loaded event -> LoadedCmd: data loaded");
        });

        // TextBox.TextChanged -> SearchCmd, CommandParameter = the TextBox's Text
        SearchCmd = new RelayCommand(p =>
        {
            var text = p as string ?? "";
            Fill(text);
            Write($"TextChanged -> SearchCmd(\"{text}\")");
        });

        // ListBox.SelectionChanged -> SelectionChangedCmd, CommandParameter = SelectedItem
        SelectionChangedCmd = new RelayCommand(p =>
        {
            if (p is string city) Status = $"Selected: {city}";
        });

        // ListBox.MouseDoubleClick -> OpenCityCmd; only enabled when something is selected
        OpenCityCmd = new RelayCommand(
            p => Write($"MouseDoubleClick -> OpenCityCmd: opening {p}"),
            p => p is string);

        // PassEventArgsToCommand="True": the parameter is the MouseEventArgs itself.
        // Convenient, but it ties the ViewModel to WPF input types - prefer a converter
        // (EventArgsConverter) or plain values in real MVVM code.
        MouseMoveCmd = new RelayCommand(p =>
        {
            if (p is MouseEventArgs e && e.Source is IInputElement element)
            {
                var pt = e.GetPosition(element);
                MousePosition = $"X = {pt.X:0}, Y = {pt.Y:0}";
            }
        });

        // Triggered by our own attached property (see ClickCommand.cs), no library needed.
        TileClickCmd = new RelayCommand(p => Write($"Attached property ClickCommand -> TileClickCmd({p})"));
    }

    public string Status
    {
        get => _status;
        set => Set(ref _status, value);
    }

    public string MousePosition
    {
        get => _mousePosition;
        set => Set(ref _mousePosition, value);
    }

    private void Fill(string filter)
    {
        Cities.Clear();
        foreach (var c in AllCities.Where(c => c.Contains(filter, StringComparison.OrdinalIgnoreCase)))
            Cities.Add(c);
        Status = $"{Cities.Count} cities";
    }

    private void Write(string message) => Log.Insert(0, $"{DateTime.Now:HH:mm:ss}  {message}");

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
