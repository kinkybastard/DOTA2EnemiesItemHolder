using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace DOTA2EnemiesItemHolder.HELPERS
{
    public class ImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not string path || string.IsNullOrWhiteSpace(path))
                return null;

            try
            {
                Uri uri;

                if (path.StartsWith("pack://", StringComparison.OrdinalIgnoreCase))
                {
                    // Ресурс, добавленный в проект с BuildAction = Resource
                    uri = new Uri(path, UriKind.Absolute);
                }
                else
                {
                    // Файл, скопированный в папку с exe
                    string fullPath = Path.Combine(AppContext.BaseDirectory, path);
                    uri = new Uri(fullPath, UriKind.Absolute);
                }

                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = uri;
                bitmap.EndInit();
                bitmap.Freeze();
                return bitmap;
            }
            catch
            {
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
