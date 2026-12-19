using System.Windows;
using System.Windows.Input;

namespace Ex06_EventToCommand;

/// <summary>
/// Extra: how "event to command" works under the hood, without any library.
/// An attached property stores the command; when it is set, we subscribe to the element's
/// MouseLeftButtonUp event and call the command from the handler.
///
/// Usage:  &lt;Border local:ClickCommand.Command="{Binding X}" local:ClickCommand.Parameter="..." /&gt;
/// </summary>
public static class ClickCommand
{
    public static readonly DependencyProperty CommandProperty =
        DependencyProperty.RegisterAttached("Command", typeof(ICommand), typeof(ClickCommand),
            new PropertyMetadata(null, OnCommandChanged));

    public static readonly DependencyProperty ParameterProperty =
        DependencyProperty.RegisterAttached("Parameter", typeof(object), typeof(ClickCommand),
            new PropertyMetadata(null));

    public static ICommand? GetCommand(DependencyObject d) => (ICommand?)d.GetValue(CommandProperty);
    public static void SetCommand(DependencyObject d, ICommand? value) => d.SetValue(CommandProperty, value);

    public static object? GetParameter(DependencyObject d) => d.GetValue(ParameterProperty);
    public static void SetParameter(DependencyObject d, object? value) => d.SetValue(ParameterProperty, value);

    private static void OnCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not UIElement element) return;

        // Unsubscribe first so setting the property twice never subscribes twice.
        element.MouseLeftButtonUp -= OnMouseLeftButtonUp;
        if (e.NewValue is ICommand)
            element.MouseLeftButtonUp += OnMouseLeftButtonUp;
    }

    private static void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        var d = (DependencyObject)sender;
        var command = GetCommand(d);
        var parameter = GetParameter(d);
        if (command?.CanExecute(parameter) == true)
            command.Execute(parameter);
    }
}
