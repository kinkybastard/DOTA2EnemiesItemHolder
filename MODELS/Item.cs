using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace DOTA2EnemiesItemHolder.MODELS
{
    public class Item
    {
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public Mat? GrayMat { get; set; }
    }
}
