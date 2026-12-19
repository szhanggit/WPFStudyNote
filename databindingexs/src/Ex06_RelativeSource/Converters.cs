using System.Globalization;
using System.Windows.Data;

namespace Ex06_RelativeSource;

/// <summary>
/// Used with PreviousData: takes [current value, previous value] and returns an arrow.
/// For the first item there is no previous one, and the second value is null.
/// </summary>
public class TrendConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 2 || values[0] is not double current || values[1] is not double previous)
            return "  (first)";
        return current > previous ? $"  ▲ +{current - previous:0.00}"
             : current < previous ? $"  ▼ {current - previous:0.00}"
             : "  =";
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
