using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using FPMaker.Entities;
using FPMaker.Model;

namespace FPMaker.Logic
{
    public delegate void PreviewHandler(Image img);
    public delegate void ErrorHandler(string err);
    public delegate void EmptyHandler();
    public delegate void StringListHandler(List<string> list);


    class ImageProcess
    {
        public static event PreviewHandler PreviewFinish;
        public static event ErrorHandler PreviewError;
        public static event StringListHandler GenerateComplete;

        public static Image CreateImage(Product prod, ProductColor color, ImageType imgType, Language lang, Unit un)
        {
            string imagefile = Properties.Settings.Default.ResourcePath + "/FP_Images/"
                + prod.Value + "/" + un.Value + "/" + color.Value + "/" + imgType.Value + ".png";

            string textfile = Properties.Settings.Default.ResourcePath + "/FP_Images/"
                + prod.Value + "/" + un.Value + "/Texts/" + imgType.Value + "_" + lang.Value + ".png";

            Image tmp = Image.FromFile(imagefile);

            // Add Text
            using (Graphics gt = Graphics.FromImage(tmp))
            {
                using (Image tmpText = ChangeImageColor(Image.FromFile(textfile), FPProperties.TextColor))
                {
                    gt.DrawImage(tmpText, 0, 0, tmpText.Width, tmpText.Height);
                }
            }

            // Add Logo
            using (Graphics gt = Graphics.FromImage(tmp))
            {
                int newW = Convert.ToInt32(FPProperties.Logo.Width * (FPProperties.LogoSize * .01));
                int newH = Convert.ToInt32(FPProperties.Logo.Height * (FPProperties.LogoSize * .01));
                Size newSize = new Size(newW, newH);

                int left = tmp.Width - newW - FPProperties.LogoMarginRight;
                int top = FPProperties.LogoMarginTop;

                Point logoPos = new Point(left, top);

                gt.DrawImage(FPProperties.Logo, new Rectangle(logoPos, newSize), new Rectangle(Point.Empty, FPProperties.Logo.Size), GraphicsUnit.Pixel);
            }

            // Background Color
            Image img = new Bitmap(tmp.Width, tmp.Height);

            using (Graphics g = Graphics.FromImage(img))
            {
                g.FillRectangle(new SolidBrush(FPProperties.SelectedColor), 0, 0, img.Width, img.Height);
                g.DrawImage(tmp, new Rectangle(Point.Empty, img.Size), new Rectangle(Point.Empty, tmp.Size), GraphicsUnit.Pixel);
            }

            return img;
        }

        public static void CreatePreview(Product prod, ProductColor color, ImageType imgType, Language lang, Unit un)
        {
            try
            {
                Image preview = new Bitmap(FPProperties.PreviewSize.Width, FPProperties.PreviewSize.Height);

                using (Graphics g = Graphics.FromImage(preview))
                {
                    using (Image img = ImageProcess.CreateImage(prod, color, imgType, lang, un))
                    {
                        g.DrawImage(img, new Rectangle(Point.Empty, preview.Size), new Rectangle(Point.Empty, img.Size), GraphicsUnit.Pixel);
                    }
                }

                PreviewHandler previewFinish = PreviewFinish;
                if (previewFinish != null)
                    previewFinish(preview);
            }
            catch (Exception e)
            {
                ErrorHandler previewError = PreviewError;
                if (previewError != null)
                    previewError(e.Message);
            }
        }



        public static void GenerateFhotos(string savePath)
        {
            List<string> errors = new List<string>();

            foreach (Language lang in Cache.Languages)
            {
                foreach (Product prod in Cache.Products)
                {
                    foreach (ProductColor color in prod.AvailableColors)
                    {
                        foreach (ImageType imgType in prod.AvailableImages)
                        {
                            foreach (Unit un in prod.AvailableUnits[color.Value])
                            {
                                try
                                {
                                    System.Drawing.Image img = CreateImage(prod, color, imgType, lang, un);

                                    string filename = prod.Value + "-" + color.Value + "-" + un.Value + "-" + imgType.Value + "-" + lang.Value + ".jpg";
                                    img.Save(Path.Combine(savePath, filename));
                                }
                                catch (Exception e)
                                {
                                    errors.Add(e.Message);
                                }
                            }
                        }
                    }
                }
            }

            StringListHandler generateDone = GenerateComplete;
            if (generateDone != null)
                generateDone(errors);
        }

        internal static Image ChangeImageColor(Image img, System.Drawing.Color c)
        {
            Bitmap design = new Bitmap(img);

            // Lock bitmap bits in memory
            BitmapData designBmpData = design.LockBits(new Rectangle(0, 0, design.Width, design.Height), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);


            // Get memory address of first pixel
            IntPtr designFirstAddress = designBmpData.Scan0;


            // Get pixel data and put in array
            int designBytes = Math.Abs(designBmpData.Stride) * design.Height;

            byte[] designRGBA = new byte[designBytes];

            System.Runtime.InteropServices.Marshal.Copy(designFirstAddress, designRGBA, 0, designBytes);

            // Set transparencies
            for (int c1 = 0; c1 < designRGBA.Length; c1 += 4)
            {
                designRGBA[c1] = c.B;
                designRGBA[c1 + 1] = c.G;
                designRGBA[c1 + 2] = c.R;
            }

            System.Runtime.InteropServices.Marshal.Copy(designRGBA, 0, designFirstAddress, designBytes);

            // Unlock design bitmap bits and dispose image
            design.UnlockBits(designBmpData);

            return design;
        }

        internal static Image PreviewLogo(string p)
        {
            FPProperties.Logo = Image.FromFile(p);

            Image tmp = new Bitmap(FPProperties.LogoPreviewSize.Width, FPProperties.LogoPreviewSize.Height);
            Size newSize = new Size(tmp.Width - (FPProperties.LogoPreviewMargin * 2), tmp.Height - (FPProperties.LogoPreviewMargin * 2));
            
            using (Graphics g = Graphics.FromImage(tmp))
            {
                g.DrawImage(FPProperties.Logo, new Rectangle(new Point(FPProperties.LogoPreviewMargin, FPProperties.LogoPreviewMargin), newSize),
                    new Rectangle(Point.Empty, FPProperties.Logo.Size), GraphicsUnit.Pixel);
            }

            return tmp;
        }

        internal static void SaveCurrent(Product prod, ProductColor color, ImageType imgType, Language lang, Unit un, string fileName)
        {
            using (Image img = ImageProcess.CreateImage(prod, color, imgType, lang, un))
            {
                img.Save(fileName);
            }
        }
    }
}
