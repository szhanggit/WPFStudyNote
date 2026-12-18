using System.Windows;
using System.Windows.Controls;
using Microsoft.Xaml.Behaviors;

namespace Ex05_EventToCommand.Behaviors;

/// <summary>
/// The same PasswordBox binding as PasswordBoxHelper, written as a Behavior.
/// A Behavior&lt;T&gt; is a reusable piece of UI logic attached to a control in XAML:
///   OnAttached()  - subscribe to the control's events
///   OnDetaching() - unsubscribe
/// It keeps this kind of view-only glue code out of both the code-behind and the ViewModel.
/// </summary>
public class PasswordBindingBehavior : Behavior<PasswordBox>
{
    public static readonly DependencyProperty PasswordProperty =
        DependencyProperty.Register(nameof(Password), typeof(string), typeof(PasswordBindingBehavior),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnPasswordChangedFromSource));

    private bool _isUpdating;

    public string Password
    {
        get => (string)GetValue(PasswordProperty);
        set => SetValue(PasswordProperty, value);
    }

    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.PasswordChanged += OnPasswordBoxChanged;
    }

    protected override void OnDetaching()
    {
        AssociatedObject.PasswordChanged -= OnPasswordBoxChanged;
        base.OnDetaching();
    }

    private void OnPasswordBoxChanged(object sender, RoutedEventArgs e)
    {
        _isUpdating = true;
        Password = AssociatedObject.Password;
        _isUpdating = false;
    }

    private static void OnPasswordChangedFromSource(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var behavior = (PasswordBindingBehavior)d;
        if (!behavior._isUpdating && behavior.AssociatedObject != null)
        {
            behavior.AssociatedObject.Password = (string?)e.NewValue ?? string.Empty;
        }
    }
}
