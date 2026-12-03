using DOTA2EnemiesItemHolder.MODELS;
using OpenCvSharp;
using System.Drawing;
using System.IO;
using OCSSize = OpenCvSharp.Size;
using PixelFormat = System.Drawing.Imaging.PixelFormat;
using WinRect = System.Windows.Rect;

namespace DOTA2EnemiesItemHolder.WINDOWS
{
    public class InventoryScannerVM
    {
        private readonly Dictionary<string, Item> _itemsCache = [];
        private readonly List<WinRect> _rects;

        public InventoryScannerVM(MainWindowVM mainWindowVM)
        {
            // Получаем расположение слотов
            _rects = GetInventorySlotsRects(mainWindowVM);

            // Загружаем подготовленные эталонные фотографии
            LoadItems("IMAGES/items", _itemsCache);
        }

        public async Task<Item[]> InventoryTask(double shift, Bitmap screen)
        {
            List<Rectangle> rectsWithShifting = new(_rects.Count);

            Item[] currentSlots = new Item[6];

            foreach (WinRect rect in _rects)
            {
                rectsWithShifting.Add(new Rectangle(
                                                   (int)(rect.Left + shift),
                                                   (int)rect.Top,
                                                   (int)rect.Width,
                                                   (int)rect.Height));
            }

            // Сканирования каждой ячейки (всего 6 ячеек)
            for (int i = 0; i < 6; i++)
            {
                // Получение скриншота из слота
                using Bitmap bmpInventoryImage = screen.Clone(rectsWithShifting[i], PixelFormat.Format32bppArgb);

                // Создаем временные переменные Mat
                using Mat inventoryImage = OpenCvSharp.Extensions.BitmapConverter.ToMat(bmpInventoryImage);
                using Mat preparedInventoryImage = new();

                // Подготавливаем полученное изображение
                PrepareImage(inventoryImage, preparedInventoryImage);

                // Сравниваем его с эталонными изображениями
                Item? reference = CompareImages(preparedInventoryImage, _itemsCache);

                if (reference != null) 
                    currentSlots[i] = reference;
            }

            return currentSlots;
        }

        private static void PrepareImage(Mat rawImage, Mat output)
        {
            using Mat resized = new();
            Cv2.Resize(rawImage, resized, new OCSSize(88, 64));

            using Mat gray = new();
            Cv2.CvtColor(resized, gray, ColorConversionCodes.BGRA2GRAY);

            Cv2.Blur(gray, output, new OCSSize(3, 3));
        }                           // ОБРАБОТКА ИЗОБРАЖЕНИЙ
        private static void LoadItems(string path, Dictionary<string, Item> cache)
        {
            var files = Directory.GetFiles(path, "*.png");

            foreach (var file in files)
            {
                // Создаем Bitmap из файла
                using Bitmap bitmap = new(file);

                // Получаем название
                string fileName = Path.GetFileNameWithoutExtension(file);

                // Создаем временные переменные Mat
                using Mat mat = OpenCvSharp.Extensions.BitmapConverter.ToMat(bitmap);
                using Mat preparedMat = new();

                // Подготовливаем эталонное изображение
                PrepareImage(mat, preparedMat);

                // Создаем объект Item
                Item item = new()
                {
                    Name = fileName,
                    Path = file,
                    GrayMat = preparedMat.Clone()
                };

                // Добавляем объект в кэш для дальнейшего использования
                cache[fileName] = item;
            }
        }           // ЗАГРУЗКА ЭТАЛОННЫХ ИЗОБРАЖЕНИЙ
        private static Item CompareImages(Mat preparedImage, Dictionary<string, Item> cache)
        {
            // Перезаписываемый Mat
            using Mat diff = new(88, 64, MatType.CV_8UC1);

            Item? bestMatch = null;
            double bestScore = double.MaxValue;

            foreach (var template in cache)
            {
                double result = CalculateMae(preparedImage, template.Value.GrayMat!, diff);

                // Выходим из цикла, если это идеальное совпадение  
                if (result <= 15)
                {
                    return (template.Value);
                }

                // Иначе продолжаем сравнение
                if (result < bestScore)
                {
                    bestScore = result;
                    bestMatch = template.Value;
                }
            }

            return (bestMatch!);
        } // СРАВНЕНИЕ ИЗОБРАЖЕНИЙ
        private static double CalculateMae(Mat input, Mat reference, Mat diff)
        {
            Cv2.Absdiff(input, reference, diff);

            Scalar s = Cv2.Sum(diff);

            return s.Val0 / input.Total();
        }               // МЕТОД ВЫЧИСЛЕНИЯ СРЕДНЕЙ АБСОЛЮТНОЙ ОШИБКИ
        private static List<WinRect> GetInventorySlotsRects(MainWindowVM mainWindowVM)
        {
            // Позиция сканера из конфига
            double left = mainWindowVM.Config.InventoryScanner_Left;
            double top = mainWindowVM.Config.InventoryScanner_Top;
            double width = mainWindowVM.Config.InventoryScanner_Width;
            double height = mainWindowVM.Config.InventoryScanner_Height;

            // Нахождение Border отдельно от панели для перетягивания
            double headerHeight = 24;
            double slotsTop = top + headerHeight;
            double slotsHeight = height - headerHeight;

            // Ширина и высота слота
            double slotWidth = width / 3.0;
            double slotHeight = slotsHeight / 2.0;

            List<WinRect> rects = [];

            for (int row = 0; row < 2; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    rects.Add(new WinRect(
                        left + col * slotWidth,
                        slotsTop + row * slotHeight,
                        slotWidth,
                        slotHeight
                    ));
                }
            }

            return rects;
        }       // ПОИСК СЛОТОВ В BORDER
    }
}
