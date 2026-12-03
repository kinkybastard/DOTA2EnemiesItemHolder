using OpenCvSharp;

namespace DOTA2EnemiesItemHolder.MODELS
{
    public class Item
    {
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public Mat? GrayMat { get; set; }

        public Item() { }

        public Item Clone()
        {
            return new Item
            {
                Name = this.Name,
                Path = this.Path,
                GrayMat = this.GrayMat
            };
        }
    }
}
