using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FPMaker.Entities
{
    class ProductColor
    {
        public string Value { private set; get; }
        public string Text { private set; get; }

        public ProductColor(string v, string t)
        {
            Value = v;
            Text = t;
        }
    }
}
