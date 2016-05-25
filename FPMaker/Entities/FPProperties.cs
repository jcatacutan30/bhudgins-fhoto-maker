using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace FPMaker.Entities
{
    class FPProperties
    {
        public static Color SelectedColor = Color.Red;
        public static Image Logo = new Bitmap(10, 10);
        public static Color TextColor = Color.Black;

        public static Size PreviewSize = new Size(823, 823);
        public static Size LogoPreviewSize = new Size(110, 110);
        public static int LogoPreviewMargin = 10;

        public static int LogoMarginTop = 20;
        public static int LogoMarginRight = 20;
        public static int LogoSize = 100;
    }
}
