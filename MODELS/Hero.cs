using System;
using System.Collections.Generic;
using System.Text;

namespace DOTA2EnemiesItemHolder.MODELS
{
    public class Hero
    {
        public int Id { get; set; }
        public int AbilitiesNumber { get; set; }
        public bool HasShard { get; set; }
        public bool HasScepter { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;

        public Hero() { }
    }
}
