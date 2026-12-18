using System.Windows;

namespace Ex13.App.Services;

/// <summary>Message boxes behind an interface, so ViewModels stay testable (see Ex12).</summary>
public interface IMessageService
{
    void ShowInfo(string message);
    bool Confirm(string message);
}

public class MessageBoxService : IMessageService
{
    private static Window? Owner => Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);

    public void ShowInfo(string message)
        => MessageBox.Show(Owner!, message, "Student Management", MessageBoxButton.OK, MessageBoxImage.Information);

    public bool Confirm(string message)
        => MessageBox.Show(Owner!, message, "Please confirm", MessageBoxButton.YesNo, MessageBoxImage.Question)
           == MessageBoxResult.Yes;
}
