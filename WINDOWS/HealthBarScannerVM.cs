using OpenCvSharp;
using System.Drawing;

namespace DOTA2EnemiesItemHolder.WINDOWS
{
    public class HealthBarScannerVM
    {
        private readonly double _height;
        private readonly double _width;

        public HealthBarScannerVM(HealthBarScanner healthBarScanner, MainWindowVM mainWindowVM)
        {
            // Высота и ширина окна из HealthBarScanner
            _height = 40;
            _width = 20;

            // Расположение слота с полоской здоровья
            System.Windows.Rect rect = GetRect(mainWindowVM);

            // Получение скриншота из слота
            Bitmap imageHealth = CaptureScreenRegion(rect);

            // Проверяем, противник ли это
            bool? IsEnemy = IsEnemyScan(OpenCvSharp.Extensions.BitmapConverter.ToMat(imageHealth));
        }

        // Поиск Border со шкалой здоровья
        private System.Windows.Rect GetRect(MainWindowVM mainWindowVM)
        {
            // Позиция сканера из конфига
            double left = mainWindowVM.Config.HealtBarScanner_Left;
            double top = mainWindowVM.Config.HealtBarScanner_Top;

            // Нахождение Border отдельно от панели для перетягивания
            double headerHeight = 24;
            double slotTop = top + headerHeight;
            double slotHeight = _height - headerHeight;

            System.Windows.Rect rect = new System.Windows.Rect(left, slotTop, _width, slotHeight);

            return rect;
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

        // Проверка цвета полоски здоровья (красность или зеленость)
        private bool? IsEnemyScan(Mat src)
        {
            using Mat hsv = new Mat();
            using Mat bgr = new Mat();

            if (src.Channels() == 4)
            {
                Cv2.CvtColor(src, bgr, ColorConversionCodes.BGRA2BGR);
                Cv2.CvtColor(bgr, hsv, ColorConversionCodes.BGR2HSV);
            }
            else
            {
                Cv2.CvtColor(src, hsv, ColorConversionCodes.BGR2HSV);
            }

            using Mat redMask1 = new Mat();
            using Mat redMask2 = new Mat();
            using Mat redMask = new Mat();
            using Mat greenMask = new Mat();

            Cv2.InRange(hsv, new Scalar(0, 80, 50), new Scalar(10, 255, 255), redMask1);
            Cv2.InRange(hsv, new Scalar(170, 80, 50), new Scalar(180, 255, 255), redMask2);
            Cv2.BitwiseOr(redMask1, redMask2, redMask);

            Cv2.InRange(hsv, new Scalar(35, 80, 50), new Scalar(90, 255, 255), greenMask);

            int redCount = Cv2.CountNonZero(redMask);
            int greenCount = Cv2.CountNonZero(greenMask);

            if (redCount > greenCount)
                return true;

            if (greenCount > redCount)
                return false;

            return null;
        }
    }
}
