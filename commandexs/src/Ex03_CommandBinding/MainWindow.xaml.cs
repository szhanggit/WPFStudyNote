using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Ex03_CommandBinding;

public partial class MainWindow : Window
{
    private bool _isDirty;

    public MainWindow()
    {
        InitializeComponent();

        // The same thing as <CommandBinding> in XAML, written in C#:
        //   new CommandBinding(command, executedHandler, canExecuteHandler)
        var saveBinding = new CommandBinding(ApplicationCommands.Save, Save_Executed, Save_CanExecute);
        CommandBindings.Add(saveBinding);

        txtDoc.Text = "Type here to make the document 'dirty'.";
        _isDirty = false;
    }

    private void New_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        txtDoc.Clear();
        _isDirty = false;
        Write($"New executed (source: {Describe(e.Source)})");
    }

    private void Open_CanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        // Called often - and already while InitializeComponent is still building the window,
        // when chkLockOpen does not exist yet. Hence the null check.
        e.CanExecute = chkLockOpen?.IsChecked != true;
    }

    private void Open_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        txtDoc.Text = "Pretend this text was loaded from a file.";
        _isDirty = false;
        Write("Open executed");
    }

    private void Save_CanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = _isDirty;
    }

    private void Save_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        _isDirty = false;
        Write($"Save executed ({txtDoc.Text.Length} characters)");
        // _isDirty is our own state, so tell WPF to ask CanExecute again now.
        CommandManager.InvalidateRequerySuggested();
    }

    private void Properties_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        // sender = the element that owns the CommandBinding (the green Border).
        Write($"Properties handled by the binding on {Describe(sender)}");
    }

    private void TxtDoc_TextChanged(object sender, TextChangedEventArgs e) => _isDirty = true;

    private void ClearLog_Click(object sender, RoutedEventArgs e) => lstLog.Items.Clear();

    private void Write(string message) =>
        lstLog.Items.Insert(0, $"{DateTime.Now:HH:mm:ss}  {message}");

    private static string Describe(object o) =>
        o is FrameworkElement { Name.Length: > 0 } fe ? $"{o.GetType().Name} '{fe.Name}'" : o.GetType().Name;
}
