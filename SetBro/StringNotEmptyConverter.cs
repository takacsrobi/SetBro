using System.Globalization;

namespace SetBro
{
    // Megnézi, hogy van-e megadva szöveg (pl. az üres megjegyzés mezők elrejtéséhez)
    public class StringNotEmptyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return !string.IsNullOrWhiteSpace(value as string);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
