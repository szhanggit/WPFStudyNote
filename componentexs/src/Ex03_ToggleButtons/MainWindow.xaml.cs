using System.Windows;
using System.Windows.Controls;

namespace Ex03_ToggleButtons;

public partial class MainWindow : Window
{
    // The tutorial's two lists: sure choices and "not sure" (indeterminate) choices.
    private readonly List<string> _names = new();
    private readonly List<string> _notSureNames = new();
    private readonly Dictionary<string, string> _radio = new();

    public MainWindow()
    {
        InitializeComponent();
        ShowRadio();
        ShowCourses();
        UpdateAll();
    }

    // ---------- RadioButton ----------
    private void Rbtn_Checked(object sender, RoutedEventArgs e)
    {
        var rb = (RadioButton)sender;
        // GroupName may be empty (implicit group): use the parent's label instead.
        string group = string.IsNullOrEmpty(rb.GroupName) ? "shift" : rb.GroupName;
        _radio[group] = rb.Content.ToString()!;
        ShowRadio();
    }

    private void ShowRadio()
    {
        if (txtRadio is null) return; // Checked fires during InitializeComponent
        txtRadio.Text = string.Join("\n", _radio.Select(kv => $"{kv.Key,-6} = {kv.Value}"));
    }

    // ---------- CheckBox (three-state, the tutorial's Click handler) ----------
    private void Chk_Click(object sender, RoutedEventArgs e)
    {
        var chk = (CheckBox)sender;
        string name = chk.Content.ToString()!;
        _names.Remove(name);
        _notSureNames.Remove(name);
        if (chk.IsChecked == true) _names.Add(name);
        else if (chk.IsChecked == null) _notSureNames.Add(name);
        ShowCourses();
    }

    private void ShowCourses()
    {
        txtSure.Text = "Chosen: " + (_names.Count == 0 ? "(none)" : string.Join(", ", _names));
        txtNotSure.Text = "Not sure: " + (_notSureNames.Count == 0 ? "(none)" : string.Join(", ", _notSureNames));
    }

    // ---------- Checked / Unchecked ----------
    private void Chk2_Checked(object sender, RoutedEventArgs e) => LogEvent("Checked", sender);
    private void Chk2_Unchecked(object sender, RoutedEventArgs e) => LogEvent("Unchecked", sender);

    private void LogEvent(string evt, object sender)
    {
        lstEvents.Items.Insert(0, $"{DateTime.Now:HH:mm:ss}  {evt,-9} {((CheckBox)sender).Content}");
    }

    // ---------- Select all ----------
    private IEnumerable<CheckBox> Toppings => spToppings.Children.OfType<CheckBox>();

    private void ChkAll_Click(object sender, RoutedEventArgs e)
    {
        // A user click never leaves "All" indeterminate: treat indeterminate as "uncheck all".
        bool value = chkAll.IsChecked == true;
        if (chkAll.IsChecked == null) chkAll.IsChecked = false;
        foreach (var c in Toppings) c.IsChecked = value;
    }

    private void Topping_Click(object sender, RoutedEventArgs e) => UpdateAll();

    private void UpdateAll()
    {
        int n = Toppings.Count(c => c.IsChecked == true);
        chkAll.IsChecked = n == 0 ? false : n == Toppings.Count() ? true : null;
    }
}
