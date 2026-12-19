using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Ex04_KeyboardEvents;

public partial class MainWindow : Window
{
    // The keyboard events from the tutorial: tunnel (Preview...) then bubble.
    private static readonly RoutedEvent[] ProbeEvents =
    {
        PreviewKeyDownEvent, KeyDownEvent,
        PreviewTextInputEvent, TextInputEvent,
        PreviewKeyUpEvent, KeyUpEvent,
    };

    public MainWindow()
    {
        InitializeComponent();

        foreach (var ev in ProbeEvents)
            txtProbe.AddHandler(ev, new RoutedEventHandler(Probe_AnyEvent), handledEventsToo: true);

        // Pasting is not keyboard input, so PreviewTextInput does not see it.
        DataObject.AddPastingHandler(txtDigits, TxtDigits_Pasting);
    }

    // ---- 1. Probe ----------------------------------------------------------------

    private void Probe_AnyEvent(object sender, RoutedEventArgs e)
    {
        if (e.Handled && chkHandledToo.IsChecked != true) return;

        string detail = e switch
        {
            KeyEventArgs k => $"Key={k.Key}{(k.Key == Key.System ? $" SystemKey={k.SystemKey}" : "")} IsRepeat={k.IsRepeat}",
            TextCompositionEventArgs t => $"Text=\"{t.Text}\"",
            _ => ""
        };
        if (e.RoutedEvent == PreviewKeyDownEvent) lstLog.Items.Add("");
        var line = $"{e.RoutedEvent.Name,-18} {e.RoutedEvent.RoutingStrategy,-7} {detail}{(e.Handled ? "  [already handled]" : "")}";
        lstLog.Items.Add(line);
        lstLog.ScrollIntoView(line);
    }

    // ---- Window-level: sees every key first --------------------------------------

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        // Alt+letter arrives as Key.System; the real key is in SystemKey.
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        txtKeyInfo.Text = $"Window.PreviewKeyDown: {Keyboard.Modifiers} + {key}";

        if (key == Key.F1)
        {
            MessageBox.Show(this, "Global help: Window.PreviewKeyDown caught F1 before the focused control.", "F1");
            e.Handled = true; // the focused control never receives this key
        }
    }

    // ---- 2. Digits only -----------------------------------------------------------

    private void TxtDigits_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        // Tunnel phase: mark handled -> TextBox never inserts the character.
        e.Handled = !e.Text.All(char.IsDigit);
    }

    private void TxtDigits_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space) e.Handled = true;
    }

    private void TxtDigits_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        var text = e.DataObject.GetData(DataFormats.UnicodeText) as string;
        if (text is null || !text.All(char.IsDigit))
            e.CancelCommand();
    }

    // ---- 3. Enter = Tab -------------------------------------------------------------

    private void Form_KeyDown(object sender, KeyEventArgs e)
    {
        // KeyDown bubbles from the focused TextBox up to this StackPanel.
        if (e.Key != Key.Enter) return;
        if (e.OriginalSource is UIElement element)
            element.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
        e.Handled = true;
    }

    private void ClearLog_Click(object sender, RoutedEventArgs e) => lstLog.Items.Clear();
}
