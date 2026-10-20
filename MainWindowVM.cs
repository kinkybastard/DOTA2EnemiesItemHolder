using CommunityToolkit.Mvvm.ComponentModel;
using DOTA2EnemiesItemHolder.CONFIGS;
using DOTA2EnemiesItemHolder.WINDOWS;

namespace DOTA2EnemiesItemHolder
{
    public partial class MainWindowVM : ObservableObject
    {
        // Прозрачность приложения
        [ObservableProperty]
        private double _opacity;

        // Настройки программы
        public DefaultConfig Config { get; }
        // Список героев
        public HeroesConfig Heroes { get; }

        public InventoryScanner InventoryScanner { get; }
        public HeroNameScanner HeroNameScanner { get; }
        public HealthBarScanner HealthBarScanner { get; }

        public MainWindowVM()
        {
            // Загрузка конфига
            Config = ConfigService.Load();
            Heroes = HeroesConfigService.Load();

            
            
            // Инициализация сканеров
            InventoryScanner = new InventoryScanner(this)
            {
                Left = Config.InventoryScanner_Left,
                Top = Config.InventoryScanner_Top,
                Width = Config.InventoryScanner_Width,
                Height = Config.InventoryScanner_Height
            };

            HeroNameScanner = new HeroNameScanner(this)
            {
                Left = Config.HeroNameScanner_Left,
                Top = Config.HeroNameScanner_Top,
                Width = Config.HeroNameScanner_Width,
                Height = Config.HeroNameScanner_Height
            };

            HealthBarScanner = new HealthBarScanner(this)
            {
                Left = Config.HealtBarScanner_Left,
                Top = Config.HealtBarScanner_Top
            };

            // Загрузка прозрачности из конфига
            Opacity = Config.WindowOpacity;
        }
    }
}
