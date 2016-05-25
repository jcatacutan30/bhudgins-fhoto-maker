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
        private static Dictionary<string, Product> Products = new Dictionary<string, Product>();
        public string Value { private set; get; }
        public string Text { private set; get; }
        public Dictionary<string, ImageType> AvailableImages { private set; get; }
        public Dictionary<string, Unit> AvailableUnits { private set; get; }

        public static List<Product> GetProducts()
        {
            return new List<Product>(Products.Values);
        }

        public List<ImageType> GetImageTypes()
        {
            return new List<ImageType>(AvailableImages.Values);
        }

        public List<Unit> GetUnits()
        {
            return new List<Unit>(AvailableUnits.Values);
        }

        public static void SetProducts()
        {
            Dictionary<string, ImageType> images = new Dictionary<string, ImageType>();
            Dictionary<string, Unit> units = new Dictionary<string, Unit>();
            
            images.Clear();
            units.Clear();

            images.Add("Straw", new ImageType("Straw", "Strawberry"));
            images.Add("Slim", new ImageType("Slim", "Slim Lightweight"));
            images.Add("Optim", new ImageType("Optim", "Optimal Lift"));
            images.Add("Access", new ImageType("Access", "Full Access"));

            units.Add("IPH6", new Unit("IPH6", "iPhone 6"));

            Product product = new Product("HC", "Clear Case", images, units);
            Products.Add("HC", product);

            images.Clear();
            units.Clear();

            images.Add("Straw", new ImageType("Straw", "Strawberry"));
            images.Add("Slim", new ImageType("Slim", "Slim Lightweight"));
            images.Add("Optim", new ImageType("Optim", "Optimal Lift"));
            images.Add("Access", new ImageType("Access", "Full Access"));
            images.Add("Cush", new ImageType("Cush", "Cushioned"));

            units.Add("IPH6", new Unit("IPH6", "iPhone 6"));

            product = new Product("TP", "Gel Case", images, units);
            Products.Add("TP", product);
        }

        public Product(string c, string n, Dictionary<string, ImageType> i, Dictionary<string, Unit> u)
        {
            Value = c;
            Text = n;
            AvailableImages = i;
            AvailableUnits = u;
        }

        public static void GetImageList(string value)
        {
        }
    }
}
