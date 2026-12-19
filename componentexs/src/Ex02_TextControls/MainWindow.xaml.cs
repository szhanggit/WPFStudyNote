using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Navigation;

namespace Ex02_TextControls;

public partial class MainWindow : Window
{
    private const string TbInitialText = "Today's lesson is: WPF TextBlock. ";

    public MainWindow()
    {
        InitializeComponent();
        TxtUPwd_PasswordChanged(txtUPwd, new RoutedEventArgs());
    }

    // ---------- TextBox ----------
    private void TxtUName_TextChanged(object sender, TextChangedEventArgs e)
    {
        // TextChanged also fires while InitializeComponent sets Text="admin", before lblMsg exists.
        if (lblMsg is null) return;
        lblMsg.Content = txtUName.Text.Length < 6 ? "User name is too short (at least 6 characters)!" : "";
    }

    private void TxtEdit_SelectionChanged(object sender, RoutedEventArgs e)
    {
        if (txtSelInfo is null) return;
        txtSelInfo.Text = $"CaretIndex={txtEdit.CaretIndex}  SelectionStart={txtEdit.SelectionStart}  " +
                          $"SelectionLength={txtEdit.SelectionLength}\nSelectedText=\"{txtEdit.SelectedText}\"";
    }

    private void SelectWord_Click(object sender, RoutedEventArgs e)
    {
        int i = txtEdit.Text.IndexOf("Presentation", StringComparison.Ordinal);
        if (i >= 0) txtEdit.Select(i, "Presentation".Length);
        txtEdit.Focus(); // the selection is only highlighted while the TextBox has focus
    }

    private void SelectAll_Click(object sender, RoutedEventArgs e) { txtEdit.SelectAll(); txtEdit.Focus(); }

    private void Insert_Click(object sender, RoutedEventArgs e)
    {
        // SelectedText replaces the selection, or inserts at the caret when nothing is selected.
        txtEdit.SelectedText = "[inserted]";
        txtEdit.Focus();
    }

    private void Append_Click(object sender, RoutedEventArgs e) => txtEdit.AppendText(" More text.");
    private void Undo_Click(object sender, RoutedEventArgs e) => txtEdit.Undo();
    private void Clear_Click(object sender, RoutedEventArgs e) => txtEdit.Clear();

    // ---------- PasswordBox ----------
    private void TxtUPwd_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (txtPwdInfo is null) return;
        string pwd = txtUPwd.Password;
        int score = (pwd.Length >= 8 ? 1 : 0) + (pwd.Any(char.IsDigit) ? 1 : 0) +
                    (pwd.Any(char.IsUpper) ? 1 : 0) + (pwd.Any(c => !char.IsLetterOrDigit(c)) ? 1 : 0);
        txtPwdInfo.Text = $"Length = {pwd.Length}, strength = {score}/4" +
                          (chkShow.IsChecked == true ? $"\nPassword = \"{pwd}\"" : "");
        strengthBar.Width = 40 * Math.Max(score, 1);
        strengthBar.Background = score switch { <= 1 => Brushes.Red, 2 => Brushes.Orange, 3 => Brushes.YellowGreen, _ => Brushes.Green };
    }

    private void ChkShow_Changed(object sender, RoutedEventArgs e) => TxtUPwd_PasswordChanged(txtUPwd, e);

    // ---------- TextBlock ----------
    private void AddString_Click(object sender, RoutedEventArgs e) => tbTxt.Inlines.Add("Hello! ");              // way 1: plain text
    private void AddRun_Click(object sender, RoutedEventArgs e) => tbTxt.Inlines.Add(new Run("Lily ") { Foreground = Brushes.Blue }); // way 2: a Run

    private void AddLabel_Click(object sender, RoutedEventArgs e)
    {
        // way 3: a UIElement (wrapped in an InlineUIContainer automatically)
        tbTxt.Inlines.Add(new Label { Content = "Lyc", Padding = new Thickness(2, 0, 2, 0), Background = Brushes.LightYellow });
    }

    private void ResetTb_Click(object sender, RoutedEventArgs e) => tbTxt.Text = TbInitialText;

    private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        // A Hyperlink outside a navigation host does nothing by itself: open the browser.
        Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
        e.Handled = true;
    }
}
