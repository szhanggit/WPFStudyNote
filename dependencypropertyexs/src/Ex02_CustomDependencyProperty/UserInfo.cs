using System.Windows;

namespace Ex02_CustomDependencyProperty;

/// <summary>
/// The tutorial's example, step by step.
/// </summary>
// 1. The type must derive from DependencyObject (it provides GetValue / SetValue).
public class UserInfo : DependencyObject
{
    // An ordinary CLR property, for comparison.
    public int UserId { get; set; }

    // 2. Declare the dependency property: public static readonly DependencyProperty.
    //    By convention the field is named <PropertyName>Property.
    public static readonly DependencyProperty UserNameProperty;

    static UserInfo()
    {
        // 3. Register it in the static constructor:
        //    property name, property type, owner type, metadata (default value [, callback]).
        UserNameProperty = DependencyProperty.Register(
            "UserName", typeof(string), typeof(UserInfo), new PropertyMetadata(string.Empty));
    }

    // 4. A CLR wrapper that only calls GetValue / SetValue.
    //    Never put other logic here: bindings, styles and animations call SetValue directly
    //    and bypass this wrapper. Use a PropertyChangedCallback instead (see Ex03).
    public string UserName
    {
        get => (string)GetValue(UserNameProperty);
        set => SetValue(UserNameProperty, value);
    }
}

/// <summary>
/// The same data as plain CLR properties, without INotifyPropertyChanged.
/// Used to show what a dependency property gives you for free.
/// </summary>
public class PlainUser
{
    public string UserName { get; set; } = string.Empty;
}
