using System.Globalization;
using System.Windows.Data;

namespace Ex09_ItemTemplates.Models;

/// <summary>Multiplies a number by a factor. Used for the bar width in the implicit template.</summary>
public class Scale : IValueConverter
{
    public static readonly Scale Quarter = new() { Factor = 0.25 };

    public double Factor { get; set; } = 1;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => System.Convert.ToDouble(value) * Factor;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
