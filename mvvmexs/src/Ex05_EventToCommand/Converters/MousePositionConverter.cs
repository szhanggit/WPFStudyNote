using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace Ex05_EventToCommand.Converters;

/// <summary>
/// Used as InvokeCommandAction.EventArgsConverter: turns MouseEventArgs into a Point
/// relative to the element passed as EventArgsConverterParameter.
/// The ViewModel then receives a simple Point instead of a UI event object.
/// </summary>
public class MousePositionConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is MouseEventArgs args && parameter is IInputElement relativeTo)
        {
            return args.GetPosition(relativeTo);
        }
        return null;
    }

    public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
