using CommunityToolkit.Mvvm.ComponentModel;

namespace DOTA2EnemiesItemHolder.MODELS
{
    public partial class HeroItem : ObservableObject
    {
        [ObservableProperty]
        private Hero _hero;

        [ObservableProperty]
        private Item[] _items;
        [ObservableProperty]
        private TimeSpan _countdown;

        public HeroItem(Hero hero, Item[] items, TimeSpan countdown)
        {
            Hero = hero;
            Items = items;
            Countdown = countdown;
        }
    }
}
