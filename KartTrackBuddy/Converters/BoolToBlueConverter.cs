using System.Globalization;

namespace KartTrackBuddy.Converters;

public class BoolToBlueConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var isSelected = value is bool b && b;

        var blue = Application.Current!.Resources["ElectricBlue"];
        var gray = Application.Current!.Resources["FieldDark"];

        return isSelected ? blue : gray;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
