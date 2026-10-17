using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DOTA2EnemiesItemHolder.CONFIGS;
using DOTA2EnemiesItemHolder.WINDOWS;
using System.Windows.Media;

namespace DOTA2EnemiesItemHolder.PAGES
{
    public partial class SettingsPageVM : ObservableObject
    {
        // Прозрачность приложения
        [ObservableProperty]
        private double _opacity;

        // Содержимое кнопки Save Scanners
        [ObservableProperty]
        private string _saveScannersText = "Save Scanners";

        // Цвет текста кнопки Save Scanners
        [ObservableProperty]
        private Brush _saveScannersForeground = Brushes.White;

        private readonly DefaultConfig _defaultConfig;
        private readonly InventoryScanner _inventoryScanner;
        private readonly HeroNameScanner _heroNameScanner;
        private readonly MainWindow _mainWindow;
        private const double MaxSliderValue = 8.0; // в слайдере MaxSliderValue - 2
        public SettingsPageVM(MainWindow mainWindow)
        {
            _mainWindow = mainWindow;

            // Загрузка конфига
            _defaultConfig = ConfigService.Load();

            // Инициализация сканеров
            _inventoryScanner = new InventoryScanner()
            {
                Left = _defaultConfig.InventoryScanner_Left,
                Top = _defaultConfig.InventoryScanner_Top,
                Width = _defaultConfig.InventoryScanner_Width,
                Height = _defaultConfig.InventoryScanner_Height
            };

            _heroNameScanner = new HeroNameScanner()
            {
                Left = _defaultConfig.HeroNameScanner_Left,
                Top = _defaultConfig.HeroNameScanner_Top,
                Width = _defaultConfig.HeroNameScanner_Width,
                Height = _defaultConfig.HeroNameScanner_Height
            };

            // Прозрачность для окна из конфига
            _mainWindow.Opacity = _defaultConfig.WindowOpacity;

            // Прозрачность для слайдера
            Opacity = MaxSliderValue - (_defaultConfig.WindowOpacity * MaxSliderValue);
        }

        // Команда редактирования сканеров
        [RelayCommand]
        public void EditScanners()
        {
            _inventoryScanner.Show();
            _heroNameScanner.Show();

            SaveScannersForeground = Brushes.White;
            SaveScannersText = "Save Scanners";
        }

        // Команда сохранения позиций сканеров
        [RelayCommand]
        public void SaveScanners()
        {
            _defaultConfig.InventoryScanner_Left = _inventoryScanner.Left;
            _defaultConfig.InventoryScanner_Top = _inventoryScanner.Top;
            _defaultConfig.InventoryScanner_Width = _inventoryScanner.Width;
            _defaultConfig.InventoryScanner_Height = _inventoryScanner.Height;

            _defaultConfig.HeroNameScanner_Left = _heroNameScanner.Left;
            _defaultConfig.HeroNameScanner_Top = _heroNameScanner.Top;
            _defaultConfig.HeroNameScanner_Width = _heroNameScanner.Width;
            _defaultConfig.HeroNameScanner_Height = _heroNameScanner.Height;

            ConfigService.Save(_defaultConfig);

            SaveScannersForeground = Brushes.LightGreen;
            SaveScannersText = "Done";

            _inventoryScanner.Hide();
            _heroNameScanner.Hide();
        }

        // Прозрачность изменилась
        partial void OnOpacityChanged(double value)
        {
            // Ограничение от полностью прозрачного окна
            if (value > (MaxSliderValue - (MaxSliderValue * 0.25))) return; // 0.25 - минимальная прозрачность окна

            // Конвертация из значения слайдера в JSON
            double opacity = (MaxSliderValue - value) / MaxSliderValue;

            _mainWindow.Opacity = opacity;

            _defaultConfig.WindowOpacity = opacity;
            ConfigService.Save(_defaultConfig);
        }
    }
}
