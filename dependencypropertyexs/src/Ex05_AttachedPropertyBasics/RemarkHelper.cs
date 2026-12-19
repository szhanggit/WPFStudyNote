using System.Windows;

namespace Ex05_AttachedPropertyBasics;

/// <summary>
/// The tutorial's custom attached property: any element can carry a "Description"
/// without its class knowing anything about it.
/// </summary>
public class RemarkHelper : DependencyObject
{
    // Steps 1 + 2 in one statement: declare and register with RegisterAttached
    // (instead of Register). The tutorial also shows the static-constructor form.
    public static readonly DependencyProperty DescriptionProperty = DependencyProperty.RegisterAttached(
        "Description", typeof(string), typeof(RemarkHelper), new PropertyMetadata(string.Empty));

    // Step 3: no CLR property wrapper. Instead, static Get/Set methods.
    // XAML requires exactly these names: Get<Name> and Set<Name>.
    public static string GetDescription(DependencyObject dpa) => (string)dpa.GetValue(DescriptionProperty);

    public static void SetDescription(DependencyObject dpa, string value) => dpa.SetValue(DescriptionProperty, value);
}
