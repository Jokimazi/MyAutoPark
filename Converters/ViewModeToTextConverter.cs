using System.Globalization;

namespace MyAutoPark.Converters;

public class ViewModeToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is int mode ? mode switch
        {
            0 => "Список",
            1 => "Карточки",
            _ => "Неизвестно"
        } : "Неизвестно";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}