using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace A4._2_MonsonisAlvaro_BObjetoNegocio.Converters;

public class BoolToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is true ? Brushes.Aquamarine : Brushes.IndianRed;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is Brush b)
        {
            return b == Brushes.Aquamarine;
        }

        return false;
    }
}