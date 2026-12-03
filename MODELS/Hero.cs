using System.Windows.Media;

namespace DOTA2EnemiesItemHolder.MODELS
{
    public class Hero
    {
        public int Id { get; set; }
        public int AbilitiesNumber { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;

        public Hero() { }

        public Hero Clone()
        {
            return new Hero()
            {
                Id = this.Id,
                AbilitiesNumber = this.AbilitiesNumber,
                Name = this.Name,
                ImagePath = this.ImagePath
            };
        }
    }
}
