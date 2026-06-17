using System.Globalization;

namespace TestAppDiplom.Converters
{
    public class FilterToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var selectedFilter = value?.ToString();
            var currentFilter = parameter?.ToString();

            return string.Equals(selectedFilter, currentFilter, StringComparison.OrdinalIgnoreCase)
                ? Color.FromArgb("#DCEBFF")
                : Color.FromArgb("#F0F0F0");
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
