using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace Ex02_BindingInCode;

public partial class MainWindow : Window
{
    private readonly UserInfo _userInfo = new() { UserId = 101, UserName = "Li Ming" };

    public MainWindow()
    {
        InitializeComponent();

        // ---- Part 2: the tutorial's "bind3" - a .NET object as the source --------------
        Binding bind3 = new Binding("UserName");      // Path
        bind3.Source = _userInfo;                     // source object
        bind3.Mode = BindingMode.OneWay;              // binding mode
        BindingOperations.SetBinding(lblName, Label.ContentProperty, bind3); // target + target property

        // ---- Part 3: object-initializer style, StringFormat, and a non-element target ---
        // A RotateTransform is not a control, but it is a DependencyObject, so it can be a target.
        BindingOperations.SetBinding(rotate, RotateTransform.AngleProperty,
            new Binding(nameof(Slider.Value)) { Source = sldAngle });
        txtAngle.SetBinding(TextBlock.TextProperty,
            new Binding(nameof(Slider.Value)) { Source = sldAngle, StringFormat = "Angle = {0:0}°" });
        sldAngle.Value = 20;
    }

    // ---- Part 1 -------------------------------------------------------------------------

    private Binding CreateNameBinding()
    {
        // The tutorial's bind1: source txtName1.Text, TwoWay.
        Binding bind1 = new Binding("Text");
        bind1.Source = txtName1;                                   // source object
        bind1.Mode = BindingMode.TwoWay;                           // binding mode
        bind1.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
        return bind1;
    }

    private void BindWithSetBinding_Click(object sender, RoutedEventArgs e)
    {
        // Instance method on FrameworkElement.
        txtName2.SetBinding(TextBox.TextProperty, CreateNameBinding());
        Inspect_Click(sender, e);
    }

    private void BindWithOperations_Click(object sender, RoutedEventArgs e)
    {
        // Static helper: works on ANY DependencyObject, not only FrameworkElements.
        BindingOperations.SetBinding(txtName2, TextBox.TextProperty, CreateNameBinding());
        Inspect_Click(sender, e);
    }

    private void ClearBinding_Click(object sender, RoutedEventArgs e)
    {
        // Removes the binding; the target keeps its current value as a local value.
        BindingOperations.ClearBinding(txtName2, TextBox.TextProperty);
        Inspect_Click(sender, e);
    }

    // ---- Part 2 -------------------------------------------------------------------------

    private void SetUserName_Click(object sender, RoutedEventArgs e)
    {
        // We change only the object. The Label updates because UserInfo raises PropertyChanged.
        _userInfo.UserName = txtNewName.Text;
    }

    // ---- Inspect --------------------------------------------------------------------------

    private void Inspect_Click(object sender, RoutedEventArgs e)
    {
        var binding = BindingOperations.GetBinding(txtName2, TextBox.TextProperty);
        var expr = BindingOperations.GetBindingExpression(txtName2, TextBox.TextProperty);

        if (binding is null)
        {
            txtInspect.Text = "txtName2.Text has no binding.\n\nBindingOperations.IsDataBound = " +
                              BindingOperations.IsDataBound(txtName2, TextBox.TextProperty);
            return;
        }

        // The four parts of every binding:
        txtInspect.Text =
            $"Target object   : {expr!.Target.GetType().Name} '{((FrameworkElement)expr.Target).Name}'\n" +
            $"Target property : {expr.TargetProperty.Name}\n" +
            $"Source object   : {(binding.Source as FrameworkElement)?.Name ?? binding.Source?.ToString()}\n" +
            $"Source path     : {binding.Path.Path}\n\n" +
            $"Mode                : {binding.Mode}\n" +
            $"UpdateSourceTrigger : {binding.UpdateSourceTrigger}\n" +
            $"Status              : {expr.Status}\n" +
            $"Resolved source     : {expr.ResolvedSource?.GetType().Name}\n\n" +
            "A Binding object is only a description; the BindingExpression is the live connection between one target and its source.";
    }
}
