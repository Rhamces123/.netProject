using System.Globalization;

namespace MauiAppproject
{
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var status = value?.ToString() ?? string.Empty;

            return status.ToLower() switch
            {
                "active" => Color.FromArgb("#4CAF50"),
                "resolved" => Color.FromArgb("#2196F3"),
                "closed" => Color.FromArgb("#9E9E9E"),
                "pending" => Color.FromArgb("#FF9800"),
                "submitted" => Color.FromArgb("#FF6B6B"),
                _ => Color.FromArgb("#FF6B6B")
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
