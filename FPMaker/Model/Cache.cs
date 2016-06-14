using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FPMaker.Entities;

namespace FPMaker.Model
{
    class Cache
    {
        public static List<Language> Languages = new List<Language>();
        public static Dictionary<string, Unit> Units = new Dictionary<string, Unit>();
        public static Dictionary<string, ProductColor> Colors = new Dictionary<string, ProductColor>();
        public static Dictionary<string, ImageType> ImageTypes = new Dictionary<string, ImageType>();
        public static List<Product> Products = new List<Product>();

        public static Dictionary<string, Dictionary<string, List<string>>> AvailableProductColorsUnits = new Dictionary<string, Dictionary<string, List<string>>>();
        public static Dictionary<string, Dictionary<int, string>> AvailableProductImages = new Dictionary<string, Dictionary<int, string>>();
    }
}
