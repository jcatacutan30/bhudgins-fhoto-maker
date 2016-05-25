using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FPMaker.Entities
{
    class ImageType
    {
        public string Value { private set; get; }
        public string Text { private set; get; }

        public ImageType(string v, string t)
        {
            Value = v;
            Text = t;
        }
    }
}
