using System.Windows;
using Ex12_DialogService.Views;
using Microsoft.Win32;

namespace Ex12_DialogService.Services;

/// <summary>
/// The real implementation. This is the ONLY class that knows about MessageBox, windows and file dialogs.
/// </summary>
public class DialogService : IDialogService
{
    private static Window? ActiveWindow =>
        Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive)
        ?? Application.Current.MainWindow;

    public void ShowMessage(string message, string title = "Information")
    {
        MessageBox.Show(ActiveWindow!, message, title, MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public bool Confirm(string message, string title = "Please confirm")
    {
        return MessageBox.Show(ActiveWindow!, message, title, MessageBoxButton.YesNo, MessageBoxImage.Question)
               == MessageBoxResult.Yes;
    }

    public bool? ShowDialog(IDialogViewModel viewModel)
    {
        // One generic window for all dialogs; its content (a ContentControl) shows the ViewModel,
        // and the DataTemplates in App.xaml pick the View.
        var window = new DialogWindow
        {
            DataContext = viewModel,
            Owner = ActiveWindow
        };

        void OnCloseRequested(object? sender, bool? result)
        {
            // Setting DialogResult closes a modal window and becomes ShowDialog's return value.
            window.DialogResult = result;
        }

        viewModel.CloseRequested += OnCloseRequested;
        try
        {
            return window.ShowDialog();
        }
        finally
        {
            viewModel.CloseRequested -= OnCloseRequested;
        }
    }

    public string? OpenFile(string filter)
    {
        var dialog = new OpenFileDialog { Filter = filter };
        return dialog.ShowDialog(ActiveWindow) == true ? dialog.FileName : null;
    }
}
