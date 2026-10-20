using CommunityToolkit.Mvvm.ComponentModel;
using DOTA2EnemiesItemHolder.MODELS;
using OpenCvSharp;
using System.Drawing;
using System.IO;
using System.Windows.Controls;

namespace DOTA2EnemiesItemHolder.WINDOWS
{
    public class InventoryScannerVM : ObservableObject
    {
        private readonly InventoryScanner _scannerWindow;
        private readonly MainWindowVM _mainWindowVM;
        private readonly Border[] _inventoryBorders;
        private Item[] _inventorySlots;

        double _slotWidth;
        double _slotHeight;

        public InventoryScannerVM(InventoryScanner scannerWindow, MainWindowVM mainWindowVM)
        {
            // Ссылка на окно сканера
            _scannerWindow = scannerWindow;

            // Ссылка на главное окно
            _mainWindowVM = mainWindowVM;

            _inventorySlots = new Item[6];

            // Ссылка на каждый Border в окне
            _inventoryBorders =
            [
                _scannerWindow.BorderInventorySlot1,
                _scannerWindow.BorderInventorySlot2,
                _scannerWindow.BorderInventorySlot3,
                _scannerWindow.BorderInventorySlot4,
                _scannerWindow.BorderInventorySlot5,
                _scannerWindow.BorderInventorySlot6,
            ];

            // Получаем расположение слотов
            var rects = GetInventorySlotRects();    

            // Загружаем подготовленные эталонные фотографии
            LoadItems();

            // Просматриваем отсканировнные ячейки инвентаря
            int counter = 0;
            foreach (var rect in rects)
            {
                // Делаем скриншот слота
                Bitmap bmpInventoryImage = CaptureScreenRegion(rect);

                // Обрабатываем изображение
                Mat InventorySlot = PrepareImage(OpenCvSharp.Extensions.BitmapConverter.ToMat(bmpInventoryImage));

                // Сравниваем его с эталонными изображениями
                Item reference = CompareImages(InventorySlot);

                if (reference != null)
                {
                    _inventorySlots[counter] = reference;
                }

                counter++;
            }
        }

        private Mat PrepareImage(Mat rawImage)
        {
            Mat resized = new Mat();
            Cv2.Resize(rawImage, resized, new OpenCvSharp.Size(88, 64));

            Mat gray = new Mat();

            if (resized.Channels() == 4)
                Cv2.CvtColor(resized, gray, ColorConversionCodes.BGRA2GRAY);
            else if (resized.Channels() == 3)
                Cv2.CvtColor(resized, gray, ColorConversionCodes.BGR2GRAY);
            else
                gray = resized.Clone();

            Mat blur = new Mat();
            Cv2.GaussianBlur(gray, blur, new OpenCvSharp.Size(3, 3), 0);

            return blur;
        }

        // Загрузка эталонных изображений
        private Dictionary<string, Item> _templatesCache = [];
        public void LoadItems(string path = "IMAGES/items")
        {
            var files = Directory.GetFiles(path, "*.png");

            foreach (var file in files)
            {
                using (var bitmap = new Bitmap(file))
                {
                    string fileName = Path.GetFileNameWithoutExtension(file);

                    Mat mat = OpenCvSharp.Extensions.BitmapConverter.ToMat(bitmap);

                    Mat preparedMat = PrepareImage(mat);

                    var item = new Item
                    {
                        Name = fileName,
                        Path = file,
                        GrayMat = preparedMat
                    };

                    _templatesCache[fileName] = item;
                }
            }
        }

        public Item? CompareImages(Mat rawImage)
        {
            Item? bestMatch = null;
            double bestScore = double.MaxValue;

            foreach (var template in _templatesCache.Values)
            {
                if (template.GrayMat == null)
                    continue;

                if (rawImage.Size() != template.GrayMat.Size())
                    continue;

                double mse = CalculateMse(rawImage, template.GrayMat);

                if (mse < bestScore)
                {
                    bestScore = mse;
                    bestMatch = template;
                }
            }

            return bestMatch;
        }

        // Метод сравнения
        private double CalculateMse(Mat img1, Mat img2)
        {
            if (img1.Size() != img2.Size())
                return double.MaxValue;

            Mat diff = new Mat();
            Cv2.Absdiff(img1, img2, diff);
            diff.ConvertTo(diff, MatType.CV_32F);
            diff = diff.Mul(diff);

            Scalar s = Cv2.Sum(diff);
            double mse = s.Val0 / (img1.Total() * img1.Channels());

            return mse;
        }

        // Поиск нужного элемента Border
        public List<System.Windows.Rect> GetInventorySlotRects()
        {
            // Позиция сканера из конфига
            double left = _mainWindowVM.Config.InventoryScanner_Left;
            double top = _mainWindowVM.Config.InventoryScanner_Top;
            double width = _mainWindowVM.Config.InventoryScanner_Width;
            double height = _mainWindowVM.Config.InventoryScanner_Height;

            // Нахождение Border отдельно от панели для перетягивания
            double headerHeight = 24;
            double slotsTop = top + headerHeight;
            double slotsHeight = height - headerHeight;

            // Ширина и высота слота
            double slotWidth = width / 3.0;
            double slotHeight = slotsHeight / 2.0;

            _slotWidth = slotWidth;
            _slotHeight = slotHeight;

            var rects = new List<System.Windows.Rect>();

            for (int row = 0; row < 2; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    rects.Add(new System.Windows.Rect(
                        left + col * slotWidth,
                        slotsTop + row * slotHeight,
                        slotWidth,
                        slotHeight
                    ));
                }
            }

            return rects;
        }

        // Создание скриншота экрана из области
        public Bitmap CaptureScreenRegion(System.Windows.Rect rect)
        {
            Bitmap bmp = new Bitmap((int)rect.Width, (int)rect.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(
                    (int)rect.X,
                    (int)rect.Y,
                    0,
                    0,
                    new System.Drawing.Size((int)rect.Width, (int)rect.Height),
                    CopyPixelOperation.SourceCopy
                );
            }

            return bmp;
        }
    }
}
