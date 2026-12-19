using System.Windows.Controls;

namespace Ex09_FrameNavigation.Pages;

public partial class UserInfoPage : Page
{
    public UserInfoPage()
    {
        InitializeComponent();
    }

    /// <summary>Called by the window to show how the page was reached and what data came with it.</summary>
    public void ShowArrival(string how, object? data)
    {
        txtHow.Text = how + (data is null ? "" : $"   Data received: \"{data}\"");
        if (data is string user && txtUser.Text.Length == 0) txtUser.Text = user;
    }
}
