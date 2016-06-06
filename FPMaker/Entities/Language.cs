using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FPMaker.Entities
{
    class Language
    {
        public string Value { private set; get; }
        public string Text { private set; get; }

        public Language(string c, string n)
        {
            Value = c;
            Text = n;
        }
    }
}
