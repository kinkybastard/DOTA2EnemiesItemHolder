using CommunityToolkit.Mvvm.ComponentModel;
using DOTA2EnemiesItemHolder.MODELS;
using DOTA2EnemiesItemHolder.WINDOWS;
using System.Collections.ObjectModel;

namespace DOTA2EnemiesItemHolder.PAGES
{
    public partial class EnemiesPageVM : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<HeroItem> _enemies;

        public EnemiesPageVM()
        {
            _enemies = new ObservableCollection<HeroItem>(Enumerable.Range(0, 5).Select(_ => CreateDefaultHeroItem()));
        }

        private static HeroItem CreateDefaultHeroItem()
        {
            return new HeroItem
            (
                new Hero
                {
                    Id = 0,
                    AbilitiesNumber = 4,
                    Name = "default",
                    ImagePath = @"IMAGES\heroes\_defaulthero.png",
                },
                Enumerable.Repeat(new Item
                {
                    Name = "default",
                    Path = @"IMAGES\items\_defaultitem.png"
                }, 6).ToArray(),
                TimeSpan.Zero  
            );
        }

        public void UpdateTimer()
        {
            for (int i = 0; i < Enemies.Count; i++)
            {
                Enemies[i].Countdown += TimeSpan.FromSeconds(1);
            }
        }

        public void TakeEnemiesData(Item[] items, Hero hero)
        {
            // Ищем героя для перезаписи
            for (int i = 0; i < Enemies.Count; i++)
            {
                if (Enemies[i].Hero.Name == hero.Name)
                {
                    Enemies[i].Hero = hero;
                    Enemies[i].Items = items;
                    Enemies[i].Countdown = TimeSpan.Zero;

                    return;
                }
            }

            // Используем свободное место, если существующий герой не найден
            for (int i = 0; i < Enemies.Count; i++)
            {
                if (Enemies[i].Hero.Name == "default")
                {
                    Enemies[i].Hero = hero;
                    Enemies[i].Items = items;
                    Enemies[i].Countdown = TimeSpan.Zero;

                    return;
                }
            }
        }
    }
}
