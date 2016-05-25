using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FPMaker.Entities
{
    class Language
    {
        public static Dictionary<string, Language> Languages = new Dictionary<string, Language>();

        public string Value { private set; get; }
        public string Text { private set; get; }

        public Language(string c, string n)
        {
            Value = c;
            Text = n;
        }

        public static List<Language> GetLanguages()
        {
            return new List<Language>(Languages.Values);
        }

        public static void SetLanguages()
        {
            Languages.Add("EN", new Language("EN", "English"));
            Languages.Add("DE", new Language("DE", "German"));
            Languages.Add("JA", new Language("JA", "Japanese"));
            Languages.Add("ES", new Language("ES", "Spanish"));
            Languages.Add("FR", new Language("FR", "French"));
            Languages.Add("IT", new Language("IT", "Italian"));
        }
    }
}
