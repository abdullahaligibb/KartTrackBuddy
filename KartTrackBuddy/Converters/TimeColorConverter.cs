using System.Globalization;
using KartTrackBuddy.Models;

namespace KartTrackBuddy.Converters;

public class TimeColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not LapTimeEntry entry) return Colors.White;

        var ms = entry.TimeMs;

        if (ms <= 105_000) return Application.Current!.Resources["LimeGreen"];
        if (ms >= 165_000) return Application.Current!.Resources["RaceRed"];

        return Application.Current!.Resources["SteelGray"];
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
