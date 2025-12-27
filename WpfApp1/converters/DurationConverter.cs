using System;
using System.Globalization;
using System.Windows.Data;

namespace WpfApp1.converters
{
    public class DurationConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int duration)
            {
                if (duration >= 60)
                {
                    return $"{duration / 60} ч {duration % 60} мин";
                }
                return $"{duration} мин";
            }
            return "0 мин";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}