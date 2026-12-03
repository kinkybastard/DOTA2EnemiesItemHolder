using OpenCvSharp;
using System.Drawing;
using WinRect = System.Windows.Rect;
using PixelFormat = System.Drawing.Imaging.PixelFormat;

namespace DOTA2EnemiesItemHolder.WINDOWS
{
    public class HealthBarScannerVM
    {
        private readonly double _height;
        private readonly double _width;
        WinRect _rect;

        public HealthBarScannerVM(MainWindowVM mainWindowVM)
        {
            // Высота и ширина окна из HealthBarScanner
            _height = 40;
            _width = 20;

            // Расположение слота с полоской здоровья
            _rect = GetRect(mainWindowVM);
        }

        public async Task<bool?> HealthBarTask(Bitmap screen)
        {
            Rectangle srcRect = new((int)_rect.X, (int)_rect.Y, (int)_rect.Width, (int)_rect.Height);

            using Bitmap imageHealth = screen.Clone(srcRect, PixelFormat.Format32bppArgb);

            using Mat matImageHealth = OpenCvSharp.Extensions.BitmapConverter.ToMat(imageHealth);

            return IsEnemyScan(matImageHealth);
        }

        private static bool IsEnemyScan(Mat src)
        {
            using Mat bgr = src.Channels() == 4 ? new Mat() : src;
            if (src.Channels() == 4)
                Cv2.CvtColor(src, bgr, ColorConversionCodes.BGRA2BGR);

            using Mat hsv = new();
            Cv2.CvtColor(bgr, hsv, ColorConversionCodes.BGR2HSV);

            using Mat maskSv = new();
            Cv2.InRange(hsv, new Scalar(0, 80, 50), new Scalar(180, 255, 255), maskSv);

            using Mat red1 = new(), red2 = new(), redMask = new();
            Cv2.InRange(hsv, new Scalar(0, 0, 0), new Scalar(10, 255, 255), red1);
            Cv2.InRange(hsv, new Scalar(170, 0, 0), new Scalar(180, 255, 255), red2);
            Cv2.BitwiseOr(red1, red2, redMask);
            Cv2.BitwiseAnd(redMask, maskSv, redMask);

            int redPixels = Cv2.CountNonZero(redMask);
            int threshold = (int)(hsv.Total() * 0.005);
            return redPixels > threshold;
        }                                           // ПРОВЕКА ЦВЕТА ПОЛОСКИ НА КРАСНЫЙ ИЛИ ЗЕЛЕНЫЙ
        private WinRect GetRect(MainWindowVM mainWindowVM)
        {
            // Позиция сканера из конфига
            double left = mainWindowVM.Config.HealtBarScanner_Left;
            double top = mainWindowVM.Config.HealtBarScanner_Top;

            // Нахождение Border отдельно от панели для перетягивания
            double headerHeight = 24;
            double slotTop = top + headerHeight;
            double slotHeight = _height - headerHeight;

            WinRect rect = new(left, slotTop, _width, slotHeight);

            return rect;
        }                                 // ПОИСК BORDER СО ШКАЛОЙ ЗДОРОВЬЯ
    }
}
