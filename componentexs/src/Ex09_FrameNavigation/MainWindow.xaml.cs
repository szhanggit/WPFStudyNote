using System.Windows;
using System.Windows.Navigation;
using Ex09_FrameNavigation.Pages;

namespace Ex09_FrameNavigation;

public partial class MainWindow : Window
{
    private string _lastWay = "";
    // NavigationEventArgs (Navigated / LoadCompleted) has no NavigationMode: remember it from Navigating.
    private NavigationMode _lastMode;

    public MainWindow()
    {
        InitializeComponent();
    }

    // ---------- the four ways ----------
    private void ByUri_Click(object sender, RoutedEventArgs e)
    {
        _lastWay = "Way 1: by URI - a new page instance is created from the XAML file.";
        framePage.Navigate(new Uri("Pages/UserInfoPage.xaml", UriKind.Relative));
    }

    private void ByObject_Click(object sender, RoutedEventArgs e)
    {
        _lastWay = "Way 2: by object - this exact instance is shown (and kept in the journal).";
        framePage.Navigate(new UserInfoPage());
    }

    private void WithData_Click(object sender, RoutedEventArgs e)
    {
        _lastWay = "Way 3: by object + extraData - the data arrives in LoadCompleted / Navigated (e.ExtraData).";
        framePage.NavigationService.Navigate(new UserInfoPage(), "userInfo: Li Ming");
    }

    private void ByContent_Click(object sender, RoutedEventArgs e)
    {
        _lastWay = "Way 4: Content = page - also a navigation; the old page goes into the BackStack.";
        framePage.Content = new UserInfoPage();
    }

    // ---------- history ----------
    private void Back_Click(object sender, RoutedEventArgs e) { if (framePage.CanGoBack) framePage.GoBack(); }
    private void Forward_Click(object sender, RoutedEventArgs e) { if (framePage.CanGoForward) framePage.GoForward(); }
    private void Refresh_Click(object sender, RoutedEventArgs e) => framePage.Refresh();

    private void ChkNavUI_Click(object sender, RoutedEventArgs e)
        => framePage.NavigationUIVisibility = chkNavUI.IsChecked == true ? NavigationUIVisibility.Visible : NavigationUIVisibility.Hidden;

    // ---------- events ----------
    private void FramePage_Navigating(object sender, NavigatingCancelEventArgs e)
    {
        string target = e.Uri?.OriginalString ?? e.Content?.GetType().Name ?? "?";
        _lastMode = e.NavigationMode; // New, Back, Forward or Refresh
        Log($"Navigating  -> {target} ({e.NavigationMode})");
        if (chkBlock?.IsChecked == true && target.Contains("MenuInfo"))
        {
            e.Cancel = true;
            Log("            cancelled (e.Cancel = true)");
        }
    }

    private void FramePage_Navigated(object sender, NavigationEventArgs e)
        => Log($"Navigated   -> {e.Content?.GetType().Name}, ExtraData = {e.ExtraData ?? "null"}");

    private void FramePage_LoadCompleted(object sender, NavigationEventArgs e)
    {
        Log($"LoadCompleted  {e.Content?.GetType().Name}");
        if (e.Content is UserInfoPage page)
            page.ShowArrival(_lastMode == NavigationMode.New ? _lastWay : $"Arrived by {_lastMode}.", e.ExtraData);
        UpdateHistory();
    }

    private void UpdateHistory()
    {
        btnBack.IsEnabled = framePage.CanGoBack;
        btnForward.IsEnabled = framePage.CanGoForward;
        lstBack.ItemsSource = framePage.BackStack?.Cast<JournalEntry>().Select(j => j.Name).ToList();
        lstForward.ItemsSource = framePage.ForwardStack?.Cast<JournalEntry>().Select(j => j.Name).ToList();
    }

    private void Log(string text)
    {
        if (lstEvents is null) return;
        lstEvents.Items.Add($"{DateTime.Now:HH:mm:ss.fff}  {text}");
        lstEvents.ScrollIntoView(lstEvents.Items[^1]);
    }
}
