using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Ex01_DependencyPropertyBasics;

public partial class MainWindow : Window
{
    private Style? _savedStyle;

    public MainWindow()
    {
        InitializeComponent();
        ShowSource();

        // Listen to a dependency property of an object we did not write.
        // No INotifyPropertyChanged needed: the property system raises the change.
        var descriptor = DependencyPropertyDescriptor.FromProperty(WidthProperty, typeof(Rectangle));
        descriptor.AddValueChanged(rect, (_, _) => txtListener.Text = $"AddValueChanged listener: Width changed to {rect.Width}");
    }

    // ---- 1. Value providers -------------------------------------------------------------

    private void ShowSource()
    {
        // GetValueSource tells which provider supplied the current effective value.
        var src = DependencyPropertyHelper.GetValueSource(probe, WidthProperty);
        txtSource.Text =
            $"Effective Width   = {probe.Width}\n" +
            $"BaseValueSource   = {src.BaseValueSource}\n" +
            $"IsAnimated        = {src.IsAnimated}\n" +
            $"IsExpression      = {src.IsExpression} (true for bindings)\n" +
            $"ReadLocalValue    = {Describe(probe.ReadLocalValue(WidthProperty))}";
    }

    private static string Describe(object v) => v == DependencyProperty.UnsetValue ? "UnsetValue (no local value)" : v.ToString()!;

    private void Probe_MouseChanged(object sender, MouseEventArgs e) =>
        // Wait until the trigger has been applied, then report.
        Dispatcher.InvokeAsync(ShowSource);

    private void SetLocal_Click(object sender, RoutedEventArgs e)
    {
        probe.Width = 100; // same as probe.SetValue(WidthProperty, 100.0)
        ShowSource();
    }

    private void ClearLocal_Click(object sender, RoutedEventArgs e)
    {
        // ClearValue removes ONLY the local value; lower providers take over again.
        probe.ClearValue(WidthProperty);
        ShowSource();
    }

    private void Animate_Click(object sender, RoutedEventArgs e)
    {
        var anim = new DoubleAnimation(60, 300, TimeSpan.FromSeconds(1.5))
        {
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever
        };
        probe.BeginAnimation(WidthProperty, anim);
        ShowSource();
    }

    private void StopAnimation_Click(object sender, RoutedEventArgs e)
    {
        probe.BeginAnimation(WidthProperty, null); // null removes the animation layer
        ShowSource();
    }

    private void RemoveStyle_Click(object sender, RoutedEventArgs e)
    {
        _savedStyle ??= probe.Style;
        probe.Style = null;
        ShowSource();
    }

    private void RestoreStyle_Click(object sender, RoutedEventArgs e)
    {
        if (_savedStyle is not null) probe.Style = _savedStyle;
        ShowSource();
    }

    // ---- 2. Inheritance ---------------------------------------------------------------

    private void SldFont_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (outerBox is null) return; // ValueChanged already fires during InitializeComponent
        outerBox.FontSize = e.NewValue;
        ShowInheritance_Click(sender, e);
    }

    private void ChkLocal_Changed(object sender, RoutedEventArgs e)
    {
        if (chkLocal.IsChecked == true) tb2.FontSize = 12;
        else tb2.ClearValue(TextBlock.FontSizeProperty);
        ShowInheritance_Click(sender, e);
    }

    private void ShowInheritance_Click(object sender, RoutedEventArgs e)
    {
        string Line(string name, FrameworkElement el) =>
            $"{name,-10} FontSize={el.GetValue(TextBlock.FontSizeProperty),-4} from {DependencyPropertyHelper.GetValueSource(el, TextBlock.FontSizeProperty).BaseValueSource}";

        txtInherit.Text = string.Join("\n",
            Line("outerBox", outerBox), Line("tb1", tb1), Line("tb2", tb2), Line("btnInner", btnInner));
    }

    // ---- 3. Notification and memory --------------------------------------------------

    private void Wider_Click(object sender, RoutedEventArgs e) => rect.Width += 40;

    private void Narrower_Click(object sender, RoutedEventArgs e) => rect.Width = Math.Max(20, rect.Width - 40);

    private void Memory_Click(object sender, RoutedEventArgs e)
    {
        var buttons = Enumerable.Range(0, 10_000).Select(i => new Button()).ToList();
        buttons[0].Content = "first";

        // GetLocalValueEnumerator lists only the properties that have a local value.
        int localValues = 0;
        var en = buttons[1].GetLocalValueEnumerator();
        while (en.MoveNext()) localValues++;

        int dpCount = typeof(Button).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static |
                                               System.Reflection.BindingFlags.FlattenHierarchy)
            .Count(f => f.FieldType == typeof(DependencyProperty));

        txtMemory.Text =
            $"Button exposes about {dpCount} dependency properties.\n" +
            $"A fresh Button stores {localValues} local values; all others come from shared metadata defaults.\n" +
            $"With CLR fields, 10,000 buttons would carry {dpCount * 10_000:N0} stored values.";
    }
}
