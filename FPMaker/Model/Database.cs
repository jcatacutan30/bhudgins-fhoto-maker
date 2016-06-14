using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FPMaker.Entities;
using MySql.Data.MySqlClient;

namespace FPMaker.Model
{
    class Database
    {
        public static void LoadAll()
        {
            LoadAvailableProductImages();
            LoadAvailableProductColors();

            LoadLanguages();
            LoadImageTypes();
            LoadColors();
            LoadUnits();
            LoadProducts();
        }

        private static void LoadAvailableProductColors()
        {
            Connection connect = new Connection("SELECT ProductCode, ColorCode, UnitCode FROM `uv_product_color_units`");
            if (!connect.Reader.HasRows)
            {
                connect.Close();
                return;
            }

            MySqlDataReader reader = connect.Reader;

            while (reader.Read())
            {
                try
                {
                    string pCode = reader["ProductCode"].ToString();
                    string cCode = reader["ColorCode"].ToString();
                    string uCode = reader["UnitCode"].ToString();

                    if (!Cache.AvailableProductColorsUnits.ContainsKey(pCode))
                        Cache.AvailableProductColorsUnits.Add(pCode, new Dictionary<string,List<string>>());

                    if (!Cache.AvailableProductColorsUnits[pCode].ContainsKey(cCode))
                        Cache.AvailableProductColorsUnits[pCode].Add(cCode, new List<string>());

                    Cache.AvailableProductColorsUnits[pCode][cCode].Add(uCode);
                }
                catch (InvalidCastException)
                {
                    continue;
                }
            }

            connect.Close();
        }
        
        public static void LoadAvailableProductImages()
        {
            Connection connect = new Connection("SELECT ProductCode, ImageCode, `Order` FROM `uv_product_images`");
            if (!connect.Reader.HasRows)
            {
                connect.Close();
                return;
            }

            MySqlDataReader reader = connect.Reader;

            while (reader.Read())
            {
                try
                {
                    string pCode = reader["ProductCode"].ToString();
                    string iCode = reader["ImageCode"].ToString();
                    int order = Convert.ToInt32(reader["Order"]);

                    if (!Cache.AvailableProductImages.ContainsKey(pCode))
                        Cache.AvailableProductImages.Add(pCode, new Dictionary<int, string>());

                    Cache.AvailableProductImages[pCode].Add(order, iCode);
                }
                catch (InvalidCastException)
                {
                    continue;
                }
            }

            connect.Close();
        }
        
        public static void LoadProducts()
        {
            Connection connect = new Connection("SELECT * FROM `uv_product_colors`");
            if (!connect.Reader.HasRows)
            {
                connect.Close();
                return;
            }

            MySqlDataReader reader = connect.Reader;
            List<string> added = new List<string>();
            
            while (reader.Read())
            {
                try
                {
                    string value = reader["ProductCode"].ToString();
                    string text = reader["ProductName"].ToString();

                    Dictionary<int, ImageType> imgTypes = new Dictionary<int, ImageType>();
                    if (Cache.AvailableProductImages.ContainsKey(value))
                    {
                        foreach (KeyValuePair<int, string> img in Cache.AvailableProductImages[value])
                            imgTypes.Add(img.Key, Cache.ImageTypes[img.Value]);
                    }

                    List<ProductColor> colors = new List<ProductColor>();
                    if (Cache.AvailableProductColorsUnits.ContainsKey(value))
                    {
                        foreach (string clrCode in Cache.AvailableProductColorsUnits[value].Keys)
                            colors.Add(Cache.Colors[clrCode]);
                    }

                    Dictionary<string, List<Unit>> units = new Dictionary<string,List<Unit>>();
                    if (Cache.AvailableProductColorsUnits.ContainsKey(value))
                    {
                        foreach (KeyValuePair<string, List<string>> tmp in Cache.AvailableProductColorsUnits[value])
                        {
                            if (!units.ContainsKey(tmp.Key))
                                units.Add(tmp.Key, new List<Unit>());

                            foreach (string untCode in tmp.Value)
                                units[tmp.Key].Add(Cache.Units[untCode]);
                        }
                    }

                    Product p = new Product(value, text, imgTypes, units, colors);

                    if (!added.Contains(value))
                    {
                        added.Add(value);
                        Cache.Products.Add(p);
                    }
                }
                catch (InvalidCastException)
                {
                    continue;
                }
            }

            connect.Close();
        }

        public static void LoadImageTypes()
        {
            Connection connect = new Connection("SELECT * FROM `images`");
            if (!connect.Reader.HasRows)
            {
                connect.Close();
                return;
            }

            MySqlDataReader reader = connect.Reader;

            while (reader.Read())
            {
                try
                {
                    string value = reader["Value"].ToString();
                    string text = reader["Text"].ToString();

                    ImageType product = new ImageType(value, text);
                    Cache.ImageTypes.Add(value, product);
                }
                catch (InvalidCastException)
                {
                    continue;
                }
            }

            connect.Close();
        }

        public static void LoadUnits()
        {
            Connection connect = new Connection("SELECT * FROM `units`");
            if (!connect.Reader.HasRows)
            {
                connect.Close();
                return;
            }

            MySqlDataReader reader = connect.Reader;

            while (reader.Read())
            {
                try
                {
                    string value = reader["Value"].ToString();
                    string text = reader["Text"].ToString();

                    Unit product = new Unit(value, text);
                    Cache.Units.Add(value, product);
                }
                catch (InvalidCastException)
                {
                    continue;
                }
            }

            connect.Close();
        }

        public static void LoadColors()
        {
            Connection connect = new Connection("SELECT * FROM `colors`");
            if (!connect.Reader.HasRows)
            {
                connect.Close();
                return;
            }

            MySqlDataReader reader = connect.Reader;

            while (reader.Read())
            {
                try
                {
                    string value = reader["Value"].ToString();
                    string text = reader["Text"].ToString();

                    ProductColor color = new ProductColor(value, text);
                    Cache.Colors.Add(value, color);
                }
                catch (InvalidCastException)
                {
                    continue;
                }
            }

            connect.Close();
        }

        public static void LoadLanguages()
        {
            Cache.Languages.Add(new Language("EN", "English"));
            Cache.Languages.Add(new Language("DE", "German"));
            Cache.Languages.Add(new Language("JA", "Japanese"));
            Cache.Languages.Add(new Language("ES", "Spanish"));
            Cache.Languages.Add(new Language("FR", "French"));
            Cache.Languages.Add(new Language("IT", "Italian"));
        }
    }
}
