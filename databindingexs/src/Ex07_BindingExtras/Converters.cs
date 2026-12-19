using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Ex07_BindingExtras;

/// <summary>
/// IValueConverter: changes a value on its way from source to target (Convert)
/// and back (ConvertBack). Here: a score (0-100) becomes a brush.
/// </summary>
public class ScoreToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // ConverterParameter is the pass mark, given in XAML.
        double passMark = double.TryParse(parameter as string, NumberStyles.Any, CultureInfo.InvariantCulture, out var p) ? p : 60;
        return value is double score && score >= passMark ? Brushes.SeaGreen : Brushes.IndianRed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException(); // OneWay only
}

/// <summary>A two-way converter: Celsius in the source, Fahrenheit in the TextBox.</summary>
public class CelsiusToFahrenheitConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is double c ? (c * 9 / 5 + 32).ToString("0.#", culture) : "";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (double.TryParse(value as string, NumberStyles.Any, culture, out var f))
            return (f - 32) * 5 / 9;
        return DependencyProperty.UnsetValue; // "no value": the source is left unchanged
    }
}

/// <summary>IMultiValueConverter: several sources, one target. Here: BMI from height and weight.</summary>
public class BmiConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length == 2 && values[0] is double heightCm && values[1] is double weightKg && heightCm > 0)
        {
            var bmi = weightKg / Math.Pow(heightCm / 100, 2);
            var label = bmi < 18.5 ? "underweight" : bmi < 24 ? "normal" : bmi < 28 ? "overweight" : "obese";
            return $"BMI = {bmi:0.0} ({label})";
        }
        return "BMI = ?";
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
