using OpenCvSharp;
using OpenCvSharp.Extensions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using Tesseract;

namespace DOTA2EnemiesItemHolder.WINDOWS
{
    public class HeroNameScannerVM
    {
        private readonly Border _nameBorder;
        private readonly TesseractEngine _engine;
        // private readonly MainWindowVM _mainWindowVM;

        public HeroNameScannerVM(HeroNameScanner heroNameScanner, MainWindowVM mainWindowVM)
        {
            _nameBorder = heroNameScanner.BorderHeroName;

            _engine = new TesseractEngine(@"./TESSDATA", "eng", EngineMode.Default)
            {
                DefaultPageSegMode = PageSegMode.SingleLine
            };

            // Расположение слота с именем
            System.Windows.Rect rect = GetRect(mainWindowVM);

            // Получение скриншота из слота
            Bitmap imageName = CaptureScreenRegion(rect);

            // Подготовка скриншота к сканированию
            Mat preparedImageName = PrepareImage(OpenCvSharp.Extensions.BitmapConverter.ToMat(imageName));

            // Сканирование текста
            string imageNameText = ScanText(preparedImageName);
        }

        // Поиск Border с именем
        private System.Windows.Rect GetRect(MainWindowVM mainWindowVM)
        {
            // Позиция сканера из конфига
            double left = mainWindowVM.Config.HeroNameScanner_Left;
            double top = mainWindowVM.Config.HeroNameScanner_Top;
            double width = mainWindowVM.Config.HeroNameScanner_Width;
            double height = mainWindowVM.Config.HeroNameScanner_Height;

            // Нахождение Border отдельно от панели для перетягивания
            double headerHeight = 24;
            double slotTop = top + headerHeight;
            double slotHeight = height - headerHeight;

            System.Windows.Rect rect = new System.Windows.Rect(left, slotTop, width, slotHeight);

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

        // Подготовка изображения к сканированию
        private Mat PrepareImage(Mat rawImage)
        {
            Mat gray = new Mat();

            if (rawImage.Channels() == 4)
                Cv2.CvtColor(rawImage, gray, ColorConversionCodes.BGRA2GRAY);
            else if (rawImage.Channels() == 3)
                Cv2.CvtColor(rawImage, gray, ColorConversionCodes.BGR2GRAY);
            else
                gray = rawImage.Clone();

            Mat bin = new Mat();
            Cv2.Threshold(gray, bin, 0, 255, ThresholdTypes.Binary | ThresholdTypes.Otsu);

            return bin;
        }

        // Сканирование текста
        private string ScanText(Mat preparedImage)
        {
            using Bitmap bitmap = BitmapConverter.ToBitmap(preparedImage);

            using (var ms = new MemoryStream())
            {
                bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);

                using (var pix = Pix.LoadFromMemory(ms.ToArray()))
                using (var page = _engine.Process(pix))
                {
                    string text = page.GetText();
                    return text;
                }
            }
        }
    }
}
