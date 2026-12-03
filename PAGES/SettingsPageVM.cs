using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DOTA2EnemiesItemHolder.CONFIGS;
using DOTA2EnemiesItemHolder.WINDOWS;
using System.Windows;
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

        private readonly DefaultConfig _сonfig;
        private readonly InventoryScanner _inventoryScanner;
        private readonly HealthBarScanner _healthBarScanner;
        private readonly SpellScanner _spellScanner;
        private readonly MainWindowVM _mainWindowVM;
        private const double MaxSliderValue = 8.0; // в слайдере MaxSliderValue - 2
        public SettingsPageVM(MainWindowVM mainWindowVM)
        {
            _mainWindowVM = mainWindowVM;
            _сonfig = _mainWindowVM.Config;

            _inventoryScanner = _mainWindowVM.InventoryScanner;
            _healthBarScanner = _mainWindowVM.HealthBarScanner;
            _spellScanner = _mainWindowVM.SpellScanner;

            // Прозрачность для слайдера
            Opacity = MaxSliderValue - (_сonfig.WindowOpacity * MaxSliderValue);
        }

        // Команда редактирования сканеров
        [RelayCommand]
        public void EditScanners()
        {
            _inventoryScanner.Show();
            _healthBarScanner.Show();
            _spellScanner.Show();


            SaveScannersForeground = Brushes.White;
            SaveScannersText = "Save Scanners";
        }

        // Команда сохранения позиций сканеров
        [RelayCommand]
        public void SaveScanners()
        {
            _сonfig.InventoryScanner_Left = _inventoryScanner.Left;
            _сonfig.InventoryScanner_Top = _inventoryScanner.Top;
            _сonfig.InventoryScanner_Width = _inventoryScanner.Width;
            _сonfig.InventoryScanner_Height = _inventoryScanner.Height;

            _сonfig.HealtBarScanner_Left = _healthBarScanner.Left;
            _сonfig.HealtBarScanner_Top = _healthBarScanner.Top;

            _сonfig.SpellScanner_Left = _spellScanner.Left;
            _сonfig.SpellScanner_Top = _spellScanner.Top;
            _сonfig.SpellScanner_Width = _spellScanner.Width;
            _сonfig.SpellScanner_Height = _spellScanner.Height;

            ConfigService.Save(_сonfig);

            SaveScannersForeground = Brushes.LightGreen;
            SaveScannersText = "Done";

            _inventoryScanner.Hide();
            _healthBarScanner.Hide();
            _spellScanner.Hide();
        }

        // Прозрачность изменилась
        partial void OnOpacityChanged(double value)
        {
            // Ограничение от полностью прозрачного окна
            if (value > (MaxSliderValue - (MaxSliderValue * 0.25))) return; // 0.25 - минимальная прозрачность окна

            // Конвертация из значения слайдера в JSON формат
            double opacity = (MaxSliderValue - value) / MaxSliderValue;

            if (Application.Current?.MainWindow is Window mainWin)
            {
                mainWin.Opacity = opacity;
            }

            _сonfig.WindowOpacity = opacity;
            ConfigService.Save(_сonfig);
        }
    }
}
