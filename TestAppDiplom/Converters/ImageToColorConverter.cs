using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace TestAppDiplom.Converters
{
    public class ImageToIndicatorColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Определяем текущий индекс в CarouselView
            if (parameter is CarouselView carousel && value is string image)
            {
                var currentIndex = carousel.Position;
                var images = carousel.ItemsSource as IList<string>;

                if (images != null && images.IndexOf(image) == currentIndex)
                {
                    return Color.FromArgb("#0066CC"); // Активный индикатор
                }
            }

            return Color.FromArgb("#CCCCCC"); // Неактивный индикатор
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class ColorToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value?.ToString() == parameter?.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isChecked && isChecked)
            {
                return parameter?.ToString();
            }
            return null;
        }
    }

    public class StorageToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value?.ToString() == parameter?.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isChecked && isChecked)
            {
                return parameter?.ToString();
            }
            return null;
        }
    }
}
