using System.Windows;
using System.Windows.Controls;

namespace Ex06_AttachedPropertyBehaviors.Helpers;

/// <summary>
/// PasswordBox.Password is NOT a dependency property (on purpose, so the password is not
/// kept around in the property system), therefore it cannot be bound.
/// This attached property adds a bindable "Password" and keeps both sides in sync:
///   PasswordBox -> attached property : PasswordChanged event
///   attached property -> PasswordBox : property changed callback
/// Note: this trades away that protection. Use it for demos and non-critical apps.
/// </summary>
public static class PasswordBoxHelper
{
    public static readonly DependencyProperty PasswordProperty = DependencyProperty.RegisterAttached(
        "Password", typeof(string), typeof(PasswordBoxHelper),
        // Default null (not ""): the first binding value "" is then a CHANGE, so the callback
        // runs and subscribes to PasswordChanged even when the ViewModel starts with "".
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPasswordChanged));

    // A private flag that stops the two update directions from calling each other forever.
    private static readonly DependencyProperty IsUpdatingProperty = DependencyProperty.RegisterAttached(
        "IsUpdating", typeof(bool), typeof(PasswordBoxHelper));

    public static string? GetPassword(DependencyObject d) => (string?)d.GetValue(PasswordProperty);
    public static void SetPassword(DependencyObject d, string value) => d.SetValue(PasswordProperty, value);

    private static void OnPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not PasswordBox box) return;

        // Subscribe once (removing first makes it safe to run many times).
        box.PasswordChanged -= Box_PasswordChanged;
        box.PasswordChanged += Box_PasswordChanged;

        if ((bool)box.GetValue(IsUpdatingProperty)) return; // the change came from the box itself
        box.Password = e.NewValue as string ?? string.Empty;  // the change came from the binding
    }

    private static void Box_PasswordChanged(object sender, RoutedEventArgs e)
    {
        var box = (PasswordBox)sender;
        box.SetValue(IsUpdatingProperty, true);
        SetPassword(box, box.Password); // -> binding pushes it to the ViewModel
        box.SetValue(IsUpdatingProperty, false);
    }
}
