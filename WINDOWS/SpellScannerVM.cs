using CommunityToolkit.Mvvm.ComponentModel;
using OpenCvSharp;
using System.Drawing;
using System.IO;
using OCSSize = OpenCvSharp.Size;
using WinRect = System.Windows.Rect;
using PixelFormat = System.Drawing.Imaging.PixelFormat;

namespace DOTA2EnemiesItemHolder.WINDOWS
{
    public partial class SpellScannerVM : ObservableObject
    {
        // Стандартные иконки
        private readonly Dictionary<string, Mat> _standartTemplatesCache = [];

        // Иконки из наборов
        private readonly Dictionary<string, Mat> _setsTemplatesCache = [];
        private WinRect _rect;
        public SpellScannerVM(MainWindowVM mainWindowVM)
        {
            // Расположение слота со способностью
            _rect = GetRect(mainWindowVM);

            // Загружаем стандартные иконки и иконки из сетов
            LoadItems("IMAGES/ultimates/standart", _standartTemplatesCache);
            LoadItems("IMAGES/ultimates/set", _setsTemplatesCache);
        }

        // Сканирование для стандартных иконок
        public (string?, double?) SpellTask(double offsetX, Bitmap screen, double L, double T, double W, double H)
        {
            Rectangle srcRect = new(
                                   (int)(_rect.Left + (L + offsetX)),
                                   (int)(_rect.Top + T),
                                   (int)(_rect.Width - W),
                                   (int)(_rect.Height - H));

            using Bitmap bmpSpellImage = screen.Clone(srcRect, PixelFormat.Format32bppArgb);

            using Mat spellImage = OpenCvSharp.Extensions.BitmapConverter.ToMat(bmpSpellImage);
            using Mat preparedSpellImage = new();

            PrepareImage(spellImage, preparedSpellImage);

            return CompareImages(preparedSpellImage, _standartTemplatesCache);
        }

        // Сканирование для иконок из сетов
        public (string?, double?) SpellTaskSet(double offsetX, Bitmap screen, double L, double T, double W, double H)
        {
            Rectangle srcRect = new(
                                   (int)(_rect.Left + (L + offsetX)),
                                   (int)(_rect.Top + T),
                                   (int)(_rect.Width - W),
                                   (int)(_rect.Height - H));

            using Bitmap bmpSpellImage = screen.Clone(srcRect, PixelFormat.Format32bppArgb);

            using Mat spellImage = OpenCvSharp.Extensions.BitmapConverter.ToMat(bmpSpellImage);
            using Mat preparedSpellImage = new();

            PrepareImage(spellImage, preparedSpellImage);

            return CompareImages(preparedSpellImage, _setsTemplatesCache);
        }

        private static void PrepareImage(Mat rawImage, Mat output)
        {
            using Mat resized = new();
            Cv2.Resize(rawImage, resized, new OCSSize(128, 128));

            using Mat gray = new();
            Cv2.CvtColor(resized, gray, ColorConversionCodes.BGRA2GRAY);

            using Mat hist = new();
            Cv2.EqualizeHist(gray, hist);

            Cv2.Blur(hist, output, new OCSSize(5, 5));
        }
        private static void LoadItems(string path, Dictionary<string, Mat> cache)
        {
            var files = Directory.GetFiles(path, "*.png");

            foreach (var file in files)
            {
                using Bitmap bitmap = new(file);
                string fileName = Path.GetFileNameWithoutExtension(file);

                using Mat mat = OpenCvSharp.Extensions.BitmapConverter.ToMat(bitmap);
                using Mat preparedMat = new();

                PrepareImage(mat, preparedMat);

                cache[fileName] = preparedMat.Clone();
            }
        }
        private static (string?, double?) CompareImages(Mat rawImage, Dictionary<string, Mat> cache)
        {
            // Перезаписываемый Mat
            using Mat diff = new(128, 128, MatType.CV_8UC1);

            double bestScore = double.MaxValue;
            string? bestImageName = null;

            // Сравнение исходной и референсной иконки
            foreach (var template in cache)
            {
                double result = CalculateMae(rawImage, template.Value, diff);

                // Выходим из цикла, если это идеальное совпадение
                if (result <= 25)
                {
                    bestScore = result;
                    bestImageName = template.Key;
                    break;
                }

                // Иначе продолжаем сравнение
                if (result < bestScore)
                {
                    bestScore = result;
                    bestImageName = template.Key;
                }
            }

            // Приведение текста к нормальному виду
            Span<char> buffer = stackalloc char[bestImageName!.Length];
            int count = 0;

            foreach (char c in bestImageName)
            {
                if (char.IsAsciiLetter(c))
                {
                    buffer[count++] = char.ToUpperInvariant(c);
                }
            }

            return (new string(buffer[..count]), bestScore);
        }
        private static double CalculateMae(Mat input, Mat reference, Mat diff)
        {
            Cv2.Absdiff(input, reference, diff);

            Scalar s = Cv2.Sum(diff);

            return s.Val0 / input.Total();
        }
        private static WinRect GetRect(MainWindowVM mainWindowVM)
        {
            // Позиция сканера из конфига
            double left = mainWindowVM.Config.SpellScanner_Left;
            double top = mainWindowVM.Config.SpellScanner_Top;
            double width = mainWindowVM.Config.SpellScanner_Width;
            double height = mainWindowVM.Config.SpellScanner_Height;

            // Нахождение Border отдельно от панели для перетягивания
            double headerHeight = 24;
            double slotTop = top + headerHeight;
            double slotHeight = height - headerHeight;

            WinRect rect = new(left, slotTop, width, slotHeight);

            return rect;
        }
    }
}
