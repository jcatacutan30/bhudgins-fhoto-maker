using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace FPMaker.Entities
{
    class Product
    {
        public string Value { private set; get; }
        public string Text { private set; get; }
        public List<ProductColor> AvailableColors { private set; get; }
        public Dictionary<int, ImageType> AvailableImages { private set; get; }
        public Dictionary<string, List<Unit>> AvailableUnits { private set; get; }

        public Product(string value, string text, Dictionary<int, ImageType> img, Dictionary<string, List<Unit>> unit, List<ProductColor> color)
        {
            Value = value;
            Text = text;
            AvailableImages = img;
            AvailableUnits = unit;
            AvailableColors = color;
        }
    }
}
