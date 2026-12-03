using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DOTA2EnemiesItemHolder.CONFIGS;
using DOTA2EnemiesItemHolder.MODELS;
using DOTA2EnemiesItemHolder.PAGES;
using DOTA2EnemiesItemHolder.WINDOWS;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;

namespace DOTA2EnemiesItemHolder
{
    public partial class MainWindowVM : ObservableObject
    {
        // Состояние сканеров приложения
        public bool IsRunning;
        private readonly string _stopIcon = "M3.5 5A1.5 1.5 0 0 1 5 3.5h6A1.5 1.5 0 0 1 12.5 5v6a1.5 1.5 0 0 1-1.5 1.5H5A1.5 1.5 0 0 1 3.5 11zM5 4.5a.5.5 0 0 0-.5.5v6a.5.5 0 0 0 .5.5h6a.5.5 0 0 0 .5-.5V5a.5.5 0 0 0-.5-.5z";
        private readonly string _playIcon = "M10.804 8 5 4.633v6.734zm.792-.696a.802.802 0 0 1 0 1.392l-6.363 3.692C4.713 12.69 4 12.345 4 11.692V4.308c0-.653.713-.998 1.233-.696z";

        // Текущая кнопка (старт или стоп)
        [ObservableProperty]
        private string _currentButton;

        // Прозрачность приложения
        [ObservableProperty]
        private double _opacity;

        // Настройки программы
        public DefaultConfig Config { get; }
        // Список героев
        public HeroesConfig Heroes { get; }
        private CancellationTokenSource? _cts;

        public SpellScanner SpellScanner { get; }
        public SpellScannerVM SpellScannerVM { get; }
        public InventoryScanner InventoryScanner { get; }
        public InventoryScannerVM InventoryScannerVM { get; }
        public HealthBarScanner HealthBarScanner { get; }
        public HealthBarScannerVM HealthBarScannerVM { get; }

        public EnemiesPage EnemiesPage { get; }
        public EnemiesPageVM EnemiesPageVM { get; }
        public SettingsPage SettingsPage { get; }

        private readonly MainWindow _mainWindow;
        private readonly Dictionary<string, Hero> _heroes;


        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int index);
        private const int SM_CXSCREEN = 0;   // ширина основного монитора в пикселях
        private const int SM_CYSCREEN = 1;   // высота основного монитора

        private static Bitmap? _frame;
        private static int _screenW, _screenH;

        public MainWindowVM(MainWindow mainWindow)
        {
            _screenW = GetSystemMetrics(SM_CXSCREEN);
            _screenH = GetSystemMetrics(SM_CYSCREEN);
            _frame = new Bitmap(_screenW, _screenH, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

            // Загрузка конфига
            Config = ConfigService.Load();
            Heroes = HeroesConfigService.Load();

            _heroes = Heroes.HeroesList.ToDictionary(h => h.Name.ToUpper());
            _mainWindow = mainWindow;

            // Инициализация сканеров
            InventoryScanner = new InventoryScanner(this)
            {
                Left = Config.InventoryScanner_Left,
                Top = Config.InventoryScanner_Top,
                Width = Config.InventoryScanner_Width,
                Height = Config.InventoryScanner_Height
            };
            InventoryScannerVM = new InventoryScannerVM(this);

            HealthBarScanner = new HealthBarScanner(this)
            {
                Left = Config.HealtBarScanner_Left,
                Top = Config.HealtBarScanner_Top
            };
            HealthBarScannerVM = new HealthBarScannerVM(this);

            SpellScanner = new SpellScanner(this)
            {
                Left = Config.SpellScanner_Left,
                Top = Config.SpellScanner_Top,
                Width = Config.SpellScanner_Width,
                Height = Config.SpellScanner_Height
            };
            SpellScannerVM = new SpellScannerVM(this);

            SettingsPage = new SettingsPage(this);
            EnemiesPageVM = new EnemiesPageVM();
            EnemiesPage = new EnemiesPage(EnemiesPageVM);

            // Загрузка прозрачности из конфига
            Opacity = Config.WindowOpacity;
            CurrentButton = _playIcon;

            _mainWindow.CurrentPage.Content = EnemiesPage;
        }

        private async Task<(string?, double Shift)> ScanSpell(Bitmap screen)
        {
            //// Отступы по способностям
            int[] offsetsX =
            {   0,            // 4 способности
                19,           // 5 способностей
                49,           // 6 способностей

            };

            var paddings = new (double L, double T, double W, double H)[]
            {
                (5, 6, 10, 11), // 4 способности (i == 0)
                (6, 6, 14, 15), // 5 способностей (i == 1)
                (6, 6, 14, 15)  // 6 способностей (i == 2)
            };

            string heroNameFound = "NULL";
            double? bestScoreFound = 999999;
            int finalOffsetFound = 0;

            // Сканирование каждой позиции по стандартным спеллам
            for (int i = 0; i < offsetsX.Length; i++)
            {
                (string? heroName, double? bestScore) = SpellScannerVM.SpellTask(offsetsX[i], screen, paddings[i].L, paddings[i].T, paddings[i].W, paddings[i].H);

                int finalOffset;

                switch (i)
                {
                    case 1: finalOffset = offsetsX[i] - 5; break;
                    case 2: finalOffset = offsetsX[i] - 4; break;
                    default: finalOffset = offsetsX[i]; break;
                }

                // Если идеальный результат
                if (bestScore <= 37)
                {
                    return (heroName, finalOffset);
                }

                // Иначе идем к следущей позиции и сохраняем текущую
                if (bestScore < bestScoreFound)
                {
                    bestScoreFound = bestScore;
                    finalOffsetFound = finalOffset;

                    if (heroName != null)
                    {
                        heroNameFound = heroName;
                    }

                }
            }


            // Пробуем найти инвокера
            (string? invoker, double? _) = SpellScannerVM.SpellTask(offsetsX[1] + 19, screen, paddings[2].L, paddings[2].T, paddings[2].W, paddings[2].H);

            if (invoker == "INVOKER")
            {
                return (invoker, offsetsX[1] + 37);
            }

            if (bestScoreFound > 37)
            {
                for (int i = 0; i < offsetsX.Length; i++)
                {
                    (string? heroName, double? bestScore) = SpellScannerVM.SpellTaskSet(offsetsX[i], screen, paddings[i].L, paddings[i].T, paddings[i].W, paddings[i].H);

                    int finalOffset;

                    switch (i)
                    {
                        case 1: finalOffset = offsetsX[i] - 5; break;
                        case 2: finalOffset = offsetsX[i] - 4; break;
                        default: finalOffset = offsetsX[i]; break;
                    }

                    if (bestScore <= 37)
                    {

                        return (heroName, finalOffset);
                    }

                    // Иначе следуем к следущей позиции и сохраняем текущую
                    if (bestScore < bestScoreFound)
                    {
                        bestScoreFound = bestScore;
                        finalOffsetFound = finalOffset;

                        if (heroName != null)
                        {
                            heroNameFound = heroName;
                        }

                    }
                }
            }

            return (heroNameFound, finalOffsetFound);
        }

        private static Bitmap CaptureScreen()
        {
            // Создаем скриншот экрана
            using (var g = Graphics.FromImage(_frame)) 
                g.CopyFromScreen(0, 0, 0, 0, new System.Drawing.Size(_screenW, _screenH), CopyPixelOperation.SourceCopy);

            // Перезаписываем существующий скриншот
            return _frame;
        }

        private async Task ScanningEnemy(CancellationToken token)
        {
            while (!token.IsCancellationRequested && IsRunning)
            {
                // Скриншот экрана 28 - 30 мс
                CaptureScreen();

                // Противник ли это 0 мс
                bool? isEnemy = await HealthBarScannerVM.HealthBarTask(_frame);

                if (isEnemy == true)
                {
                    // Имя героя 0 - 5 мс
                    (string? heroName, double finalOffset) = await ScanSpell(_frame);

                    if (!string.IsNullOrEmpty(heroName) && _heroes.TryGetValue(heroName, out Hero? hero))
                    {
                        // Сканирования инвентаря 0 - 5 мс
                        Item[] items = await InventoryScannerVM.InventoryTask(finalOffset, _frame);

                        if (items != null)
                        {
                            EnemiesPageVM.TakeEnemiesData(items, hero);
                        }
                    }
                }

                await Task.Delay(200, token);
            }
        }

        // Обновление секундомера
        public async Task StopwatchRunning(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(1000, token).WaitAsync(token);
                EnemiesPageVM.UpdateTimer();
            }
        }

        // КОМАНДА СТАРТ/СТОП
        [RelayCommand]
        public void PlayStop()
        {
            if (!IsRunning)
            {
                IsRunning = true;
                CurrentButton = _stopIcon;
                _cts = new CancellationTokenSource();
                Task.Run(() => StopwatchRunning(_cts.Token));
                Task.Run(() => ScanningEnemy(_cts.Token));
            }
            else
            {
                IsRunning = false;
                CurrentButton = _playIcon;
                _cts?.Cancel();
                _cts?.Dispose();
                _cts = null;
            }
        }

        bool _flag = false;

        [RelayCommand]
        public void OpenSettings()
        {
            if (_flag == false)
            {
                _mainWindow.CurrentPage.Content = SettingsPage;
                _flag = true;
            }
            else
            {
                _mainWindow.CurrentPage.Content = EnemiesPage;
                _flag = false;
            }

        }

        [RelayCommand]
        public void Refresh()
        {
            var enemies = EnemiesPageVM.Enemies;
            for (int i = 0; i < enemies.Count; i++)
            {
                enemies[i].Hero = new Hero
                {
                    Id = 0,
                    AbilitiesNumber = 4,
                    Name = "default",
                    ImagePath = @"IMAGES\heroes\_defaulthero.png"
                };
                enemies[i].Items = Enumerable.Repeat(new Item
                {
                    Name = "default",
                    Path = @"IMAGES\items\_defaultitem.png"
                }, 6).ToArray();
                enemies[i].Countdown = TimeSpan.Zero;
            }
        }
    }
}
