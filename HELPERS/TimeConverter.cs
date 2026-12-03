using System.Globalization;
using System.Windows.Data;

namespace DOTA2EnemiesItemHolder.HELPERS
{
    public class TimeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TimeSpan ts)
            {
                return string.Format("{0:00}:{1:00}", (int)ts.TotalMinutes, ts.Seconds);
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException(); 
        }
    }
}
