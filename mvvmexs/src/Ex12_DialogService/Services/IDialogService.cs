namespace Ex12_DialogService.Services;

/// <summary>
/// Everything a ViewModel may ask from "the UI" in terms of dialogs, expressed without any WPF types.
/// The ViewModel depends on this interface only, so:
///  - it never calls MessageBox.Show or new XxxWindow() itself
///  - unit tests replace it with a fake that returns prepared answers (see Tests.Unit)
/// </summary>
public interface IDialogService
{
    void ShowMessage(string message, string title = "Information");

    /// <summary>Asks a Yes/No question. Returns true for Yes.</summary>
    bool Confirm(string message, string title = "Please confirm");

    /// <summary>
    /// Shows a custom modal dialog for the given ViewModel.
    /// Returns true (OK), false (Cancel) or null (closed with the X button).
    /// </summary>
    bool? ShowDialog(IDialogViewModel viewModel);

    /// <summary>Lets the user pick a file. Returns the path, or null when cancelled.</summary>
    string? OpenFile(string filter);
}

/// <summary>
/// Implemented by ViewModels that are shown as a dialog. The ViewModel requests closing by raising
/// CloseRequested with a result; it never touches the window.
/// </summary>
public interface IDialogViewModel
{
    string Title { get; }
    event EventHandler<bool?>? CloseRequested;
}
