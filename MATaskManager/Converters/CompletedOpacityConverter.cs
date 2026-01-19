using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace MATaskManager.Converters
{
    public class CompletedOpacityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isCompleted)
                return isCompleted ? 0.5 : 1.0;

            return 1.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
