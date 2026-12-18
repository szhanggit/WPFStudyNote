using System.Windows;
using System.Windows.Controls;

namespace Ex05_EventToCommand.Helpers;

/// <summary>
/// PasswordBox.Password is NOT a dependency property (for security reasons), so it cannot be bound.
/// This class adds a bindable attached property "Password" to any PasswordBox.
///
/// Usage in XAML:
///   &lt;PasswordBox helpers:PasswordBoxHelper.Password="{Binding Password, Mode=TwoWay}" /&gt;
///
/// Trade-off: the password now lives in a managed string in the ViewModel. That is fine for most
/// line-of-business apps, but avoid it where the password must not stay in memory.
/// </summary>
public static class PasswordBoxHelper
{
    public static readonly DependencyProperty PasswordProperty =
        DependencyProperty.RegisterAttached(
            "Password",
            typeof(string),
            typeof(PasswordBoxHelper),
            // Default is null (not ""): the binding then always *changes* the value at least once,
            // so OnPasswordPropertyChanged runs and subscribes to PasswordChanged even when the
            // ViewModel starts with an empty password.
            new FrameworkPropertyMetadata(null,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnPasswordPropertyChanged));

    // Guard flag: prevents an endless loop (PasswordChanged -> set attached property -> set Password -> ...).
    private static readonly DependencyProperty IsUpdatingProperty =
        DependencyProperty.RegisterAttached("IsUpdating", typeof(bool), typeof(PasswordBoxHelper));

    public static string? GetPassword(DependencyObject d) => (string?)d.GetValue(PasswordProperty);
    public static void SetPassword(DependencyObject d, string? value) => d.SetValue(PasswordProperty, value);

    /// <summary>ViewModel -> PasswordBox direction.</summary>
    private static void OnPasswordPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not PasswordBox box) return;

        // Subscribe once (removing first makes the call idempotent).
        box.PasswordChanged -= OnPasswordChanged;
        box.PasswordChanged += OnPasswordChanged;

        if (!(bool)box.GetValue(IsUpdatingProperty))
        {
            box.Password = (string?)e.NewValue ?? string.Empty;
        }
    }

    /// <summary>PasswordBox -> ViewModel direction.</summary>
    private static void OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        var box = (PasswordBox)sender;
        box.SetValue(IsUpdatingProperty, true);
        SetPassword(box, box.Password);
        box.SetValue(IsUpdatingProperty, false);
    }
}
