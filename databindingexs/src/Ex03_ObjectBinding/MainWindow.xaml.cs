using System.Windows;

namespace Ex03_ObjectBinding;

public partial class MainWindow : Window
{
    private readonly PlainStudent _plain = new() { Name = "Li Ming", Age = 19 };
    private readonly NotifyingStudent _notify = new() { Name = "Li Ming", Age = 19 };

    private NotifyingStudent _studentA = new() { Name = "Student A - Zhang San", Age = 20 };
    private NotifyingStudent _studentB = new() { Name = "Student B - Li Si", Age = 21 };

    public MainWindow()
    {
        InitializeComponent();

        plainBox.DataContext = _plain;
        notifyBox.DataContext = _notify;

        outerBorder.DataContext = _studentA;
        innerBorder.DataContext = _studentB;
    }

    // ---- 1 ----------------------------------------------------------------------------

    private void PlainAge_Click(object sender, RoutedEventArgs e) => _plain.Age++;   // UI does not refresh

    private void NotifyAge_Click(object sender, RoutedEventArgs e) => _notify.Age++; // UI refreshes

    private void ShowPlain_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show(this, $"In memory: Name = {_plain.Name}, Age = {_plain.Age}", "PlainStudent");

    // ---- 2 ----------------------------------------------------------------------------

    private void ClearInner_Click(object sender, RoutedEventArgs e) => innerBorder.DataContext = null;

    private void RestoreInner_Click(object sender, RoutedEventArgs e) => innerBorder.DataContext = _studentB;

    private void SwapOuter_Click(object sender, RoutedEventArgs e)
    {
        (_studentA, _studentB) = (_studentB, _studentA);
        outerBorder.DataContext = _studentA;
        if (innerBorder.DataContext is not null) innerBorder.DataContext = _studentB;
    }
}
