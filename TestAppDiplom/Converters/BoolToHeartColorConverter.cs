using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TestAppDiplom.Converters
{
    public class BoolToHeartColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? Color.FromArgb("#DC3545") : Color.FromArgb("#0066CC");
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
