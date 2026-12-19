using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace Ex03_PropertyMetadata;

/// <summary>
/// A small bar meter that shows every part of dependency property metadata:
///   - default value
///   - FrameworkPropertyMetadataOptions (AffectsRender, BindsTwoWayByDefault)
///   - PropertyChangedCallback   (react after the value changed)
///   - CoerceValueCallback       (correct a value before it is used, e.g. clamp to a range)
///   - ValidateValueCallback     (reject impossible values outright)
///   - a read-only dependency property (RegisterReadOnly + DependencyPropertyKey)
/// </summary>
public class LevelMeter : FrameworkElement
{
    /// <summary>Lets the window log the order in which callbacks run.</summary>
    public static event Action<string>? Trace;

    // ---- Minimum ---------------------------------------------------------------------

    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum), typeof(double), typeof(LevelMeter),
        new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender, OnRangeChanged),
        IsValidNumber);

    public double Minimum
    {
        get => (double)GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    // ---- Maximum ---------------------------------------------------------------------

    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(double), typeof(LevelMeter),
        new FrameworkPropertyMetadata(100.0, FrameworkPropertyMetadataOptions.AffectsRender, OnRangeChanged, CoerceMaximum),
        IsValidNumber);

    public double Maximum
    {
        get => (double)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    // ---- Value -------------------------------------------------------------------------

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(double), typeof(LevelMeter),
        new FrameworkPropertyMetadata(
            0.0,                                                    // default value
            FrameworkPropertyMetadataOptions.AffectsRender |        // redraw when it changes
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,  // {Binding X} is TwoWay without Mode=
            OnValueChanged,                                         // changed callback
            CoerceValueToRange),                                    // coerce callback
        IsValidNumber);                                             // validate callback

    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    // ---- Percent: read-only dependency property ----------------------------------------

    // The key is private: only this class can set the value.
    private static readonly DependencyPropertyKey PercentPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(Percent), typeof(double), typeof(LevelMeter), new PropertyMetadata(0.0));

    // The public DependencyProperty is used for reading and binding.
    public static readonly DependencyProperty PercentProperty = PercentPropertyKey.DependencyProperty;

    public double Percent => (double)GetValue(PercentProperty);

    // ---- Callbacks -------------------------------------------------------------------

    // ValidateValueCallback: static, gets only the value, no access to the instance.
    // Returning false makes SetValue throw an ArgumentException.
    private static bool IsValidNumber(object value)
    {
        var ok = value is double d && !double.IsNaN(d) && !double.IsInfinity(d);
        if (!ok) Trace?.Invoke($"Validate: {value} rejected");
        return ok;
    }

    private static object CoerceMaximum(DependencyObject d, object baseValue)
    {
        var meter = (LevelMeter)d;
        return Math.Max((double)baseValue, meter.Minimum); // Maximum never below Minimum
    }

    // CoerceValueCallback: may return a different value. The original ("base") value is
    // remembered, so if the range later grows the property goes back to what was asked for.
    private static object CoerceValueToRange(DependencyObject d, object baseValue)
    {
        var meter = (LevelMeter)d;
        var v = (double)baseValue;
        var coerced = Math.Clamp(v, meter.Minimum, meter.Maximum);
        if (coerced != v) Trace?.Invoke($"Coerce: Value {v} -> {coerced}");
        return coerced;
    }

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var meter = (LevelMeter)d;
        Trace?.Invoke($"Changed: Value {e.OldValue} -> {e.NewValue}");
        meter.UpdatePercent();
    }

    private static void OnRangeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var meter = (LevelMeter)d;
        Trace?.Invoke($"Changed: {e.Property.Name} {e.OldValue} -> {e.NewValue}");
        // The range changed, so re-run the coerce callbacks of the dependent properties.
        meter.CoerceValue(MaximumProperty);
        meter.CoerceValue(ValueProperty);
        meter.UpdatePercent();
    }

    private void UpdatePercent()
    {
        var range = Maximum - Minimum;
        SetValue(PercentPropertyKey, range <= 0 ? 0 : (Value - Minimum) / range * 100); // set via the key
    }

    // ---- Rendering (AffectsRender calls this again whenever Min/Max/Value change) ----

    protected override void OnRender(DrawingContext dc)
    {
        var rect = new Rect(RenderSize);
        dc.DrawRoundedRectangle(Brushes.WhiteSmoke, new Pen(Brushes.Gray, 1), rect, 4, 4);
        var filled = new Rect(0, 0, rect.Width * Percent / 100, rect.Height);
        dc.DrawRoundedRectangle(Percent > 80 ? Brushes.OrangeRed : Brushes.MediumSeaGreen, null, filled, 4, 4);

        var text = new FormattedText($"{Value:0.#}  ({Percent:0}%)", CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
            new Typeface("Segoe UI"), 14, Brushes.Black, VisualTreeHelper.GetDpi(this).PixelsPerDip);
        dc.DrawText(text, new Point((rect.Width - text.Width) / 2, (rect.Height - text.Height) / 2));
    }
}
