using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Ex06_ConvertersValidation.Converters;

/// <summary>
/// IValueConverter sits between source and target:
///   Convert     : source (ViewModel) → target (UI)
///   ConvertBack : target (UI) → source (ViewModel), only needed for TwoWay bindings
/// Converters keep display-only logic (colors, Visibility, formats) out of the ViewModel.
/// </summary>
public class BoolToVisibilityConverter : IValueConverter
{
    /// <summary>Set Invert="True" in XAML to show the element when the value is false.</summary>
    public bool Invert { get; set; }

    public object Convert(object value, Type targetType, object? parameter, CultureInfo culture)
    {
        var flag = value is true;
        if (Invert) flag = !flag;
        return flag ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
    {
        var visible = value is Visibility.Visible;
        return Invert ? !visible : visible;
    }
}

/// <summary>Chooses a brush from a number: under 18 orange, otherwise green.</summary>
public class AgeToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object? parameter, CultureInfo culture)
        => value is int age && age < 18 ? Brushes.DarkOrange : Brushes.SeaGreen;

    public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException(); // OneWay only
}

/// <summary>A TwoWay converter: the ViewModel stores Celsius, the user edits Fahrenheit.</summary>
public class CelsiusToFahrenheitConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object? parameter, CultureInfo culture)
        => value is double c ? Math.Round(c * 9 / 5 + 32, 1).ToString(culture) : "";

    public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
    {
        // Returning DependencyProperty.UnsetValue (or Binding.DoNothing) tells WPF the input is unusable.
        if (double.TryParse(value as string, NumberStyles.Float, culture, out var f))
        {
            return Math.Round((f - 32) * 5 / 9, 1);
        }
        return DependencyProperty.UnsetValue;
    }
}

/// <summary>IMultiValueConverter combines several bindings into one value (used with MultiBinding).</summary>
public class FullNameMultiConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object? parameter, CultureInfo culture)
    {
        var parts = values.OfType<string>().Where(s => !string.IsNullOrWhiteSpace(s));
        var text = string.Join(" ", parts);
        return text.Length == 0 ? "(no name)" : text;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
