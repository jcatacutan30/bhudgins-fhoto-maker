using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace FPMaker.Entities
{
    class FPText
    {
        public Dictionary<string, Point> Position { private set; get; }

        public FPText(Dictionary<string, Point> p)
        {
            Position = p;
        }
    }
}
