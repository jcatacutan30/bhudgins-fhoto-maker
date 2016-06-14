using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FPMaker.Entities;
using FPMaker.Logic;
using FPMaker.Model;


namespace FPMaker
{
    public partial class FormFhoto : Form
    {
        public FormFhoto()
        {
            InitializeComponent();
            Database.LoadAll();
        }

        private void FormFepho_Load(object sender, EventArgs e)
        {
            comboProducts.DisplayMember = "Text";
            comboProducts.ValueMember = "Value";

            comboColor.DisplayMember = "Text";
            comboColor.ValueMember = "Value";

            comboLanguage.DisplayMember = "Text";
            comboLanguage.ValueMember = "Value";

            comboImage.DisplayMember = "Text";
            comboImage.ValueMember = "Value";

            comboUnit.DisplayMember = "Text";
            comboUnit.ValueMember = "Value";

            listGenProducts.DisplayMember = "Text";
            listGenProducts.ValueMember = "Value";

            FPProperties.PreviewSize = pictPreview.Size;
            FPProperties.LogoPreviewSize = pictLogo.Size;

            LoadProductList();
            LoadLanguageList();

            ImageProcess.PreviewFinish += PreviewFinishAction;
            ImageProcess.PreviewError += PreviewErrorAction;
            ImageProcess.GenerateComplete += GenerateComplete;
        }

        private void GenerateComplete(List<string> errs)
        {
            if (lblStatus.InvokeRequired)
            {
                StringListHandler callback = new StringListHandler(GenerateComplete);
                this.Invoke(callback, new object[] {errs});
            }
            else
            {
                if (errs.Count == 0)
                {
                    MessageBox.Show("Feature photos generation completed!");
                }
                else
                {
                    string errstr = String.Empty;

                    foreach (string err in errs)
                    {
                        errstr = errstr + Environment.NewLine + Environment.NewLine + err;
                    }

                    MessageBox.Show("Generation completed but with errors:" + Environment.NewLine + Environment.NewLine + errstr);
                }

                Wait(false);
            }
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            FPProperties.SelectedColor = colorDialog1.Color;
            pictColor.BackColor = FPProperties.SelectedColor;
            UpdatePreview();
        }

        private void btnTextColor_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            FPProperties.TextColor = colorDialog1.Color;
            pictTextColor.BackColor = FPProperties.TextColor;
            UpdatePreview();
        }

        private void comboProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadColorList((Product)comboProducts.SelectedItem);
            LoadImageTypeList((Product)comboProducts.SelectedItem);
        }

        private void comboColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUnitList((Product)comboProducts.SelectedItem, (ProductColor)comboColor.SelectedItem);
        }

        private void comboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void comboImage_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void comboLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void btnLogo_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            pictLogo.Image = ImageProcess.PreviewLogo(openFileDialog1.FileName);
            UpdatePreview();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            DialogResult res = folderBrowserDialog1.ShowDialog();

            if (res == DialogResult.OK)
            {
                Wait(true);

                List<Product> selectedProductsToGenerate =listGenProducts.SelectedItems.Cast<Product>().ToList();

                Task generate = new Task(() => ImageProcess.GenerateFhotos(folderBrowserDialog1.SelectedPath, selectedProductsToGenerate));
                generate.Start();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            numMarginRight.Value = 20;
            numMarginTop.Value = 20;

            btnUpdatePreview_Click(sender, e);
        }

        private void btnUpdatePreview_Click(object sender, EventArgs e)
        {
            FPProperties.LogoMarginRight = Convert.ToInt32(numMarginRight.Value);
            FPProperties.LogoMarginTop = Convert.ToInt32(numMarginTop.Value);

            UpdatePreview();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            FPProperties.Logo = new Bitmap(10, 10);
            pictLogo.Image = FPProperties.Logo;
            btnReset_Click(sender, e);
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DialogResult res = saveFileDialog1.ShowDialog();

            if (res == DialogResult.OK)
            {
                Product selectedProduct = (Product)comboProducts.SelectedItem;
                ProductColor selectedColor = (ProductColor)comboColor.SelectedItem;
                ImageType selectedImageType = (ImageType)comboImage.SelectedItem;
                Language selectedLanguage = (Language)comboLanguage.SelectedItem;
                Unit selectedUnit = (Unit)comboUnit.SelectedItem;

                Task saveCurrent = new Task(() => ImageProcess.SaveCurrent(selectedProduct, selectedColor, selectedImageType, selectedLanguage, selectedUnit, saveFileDialog1.FileName));
                saveCurrent.Start();
            }
        }

        private void trackLogoSize_ValueChanged(object sender, EventArgs e)
        {
            FPProperties.LogoSize = trackLogoSize.Value;
        }

        #region Listeners

            private void PreviewFinishAction(System.Drawing.Image preview)
            {
                if (pictPreview.InvokeRequired)
                {
                    PreviewHandler callback = new PreviewHandler(PreviewFinishAction);
                    this.Invoke(callback, new object[] { preview });
                }
                else
                {
                    pictPreview.Image = preview;

                    lblStatus.Text = "Please select a product, type of feature photo and language to preview";
                    lblStatus.ForeColor = System.Drawing.Color.Black;

                    pictPreview.ContextMenuStrip = ctxtmPreview;

                    Wait(false);
                }
            }

            private void PreviewErrorAction(string err)
            {
                if (pictPreview.InvokeRequired)
                {
                    StringHandler callback = new StringHandler(PreviewErrorAction);
                    this.Invoke(callback, new object[] { err });
                }
                else
                {
                    pictPreview.Image = null;
                    lblStatus.Text = "Error creating preview image. Please check image template. " + err;
                    lblStatus.ForeColor = System.Drawing.Color.Red;

                    Wait(false);
                }
            }

        #endregion

        private void Wait(bool b)
        {
            if (b)
            {
                pictPreview.Enabled = false;
                comboProducts.Enabled = false;
                comboColor.Enabled = false;
                comboImage.Enabled = false;
                comboLanguage.Enabled = false;
                comboUnit.Enabled = false;
                lblStatus.Visible = false;
                progressPreview.Visible = true;

                btnMainColor.Enabled = false;
                btnTextColor.Enabled = false;

                btnLogo.Enabled = false;
                btnClear.Enabled = false;
                btnReset.Enabled = false;
                btnUpdatePreview.Enabled = false;

                numMarginRight.Enabled = false;
                numMarginTop.Enabled = false;
                trackLogoSize.Enabled = false;

                listGenProducts.Enabled = false;
                btnGenerate.Enabled = false;
                btnGenerate.Visible = false;
                progressGenerate.Visible = true;
                
            }
            else
            {
                pictPreview.Enabled = true;
                comboProducts.Enabled = true;
                comboColor.Enabled = true;
                comboImage.Enabled = true;
                comboLanguage.Enabled = true;
                comboUnit.Enabled = true;
                lblStatus.Visible = true;
                progressPreview.Visible = false;

                btnMainColor.Enabled = true;
                btnTextColor.Enabled = true;

                btnLogo.Enabled = true;
                btnClear.Enabled = true;
                btnReset.Enabled = true;
                btnUpdatePreview.Enabled = true;

                numMarginRight.Enabled = true;
                numMarginTop.Enabled = true;
                trackLogoSize.Enabled = true;

                listGenProducts.Enabled = true;
                btnGenerate.Enabled = true;
                btnGenerate.Visible = true;
                progressGenerate.Visible = false;
            }
        }

        private void LoadProductList()
        {
            foreach (Product p in Cache.Products)
            {
                comboProducts.Items.Add(p);
                listGenProducts.Items.Add(p);
            }

            comboProducts.SelectedIndex = 0;
            listGenProducts.SelectedIndex = 0;
        }

        private void LoadImageTypeList(Product p)
        {
            comboImage.Items.Clear();

            foreach (ImageType imgt in p.AvailableImages.Values)
            {
                comboImage.Items.Add(imgt);
            }

            comboImage.SelectedIndex = 0;
        }

        private void LoadColorList(Product p)
        {
            comboColor.Items.Clear();

            foreach (ProductColor color in p.AvailableColors)
            {
                comboColor.Items.Add(color);
            }

            comboColor.SelectedIndex = 0;
        }

        private void LoadUnitList(Product p, FPMaker.Entities.ProductColor c)
        {
            comboUnit.Items.Clear();

            foreach (Unit un in p.AvailableUnits[c.Value])
            {
                comboUnit.Items.Add(un);
            }

            comboUnit.SelectedIndex = 0;
        }

        private void LoadLanguageList()
        {
            foreach (Language lang in Cache.Languages)
            {
                comboLanguage.Items.Add(lang);
            }

            comboLanguage.SelectedIndex = 0;
        }

        private void UpdatePreview()
        {
            Wait(true);

            pictPreview.ContextMenuStrip = null;

            Product selectedProduct = (Product) comboProducts.SelectedItem;
            ProductColor selectedColor = (ProductColor)comboColor.SelectedItem;
            ImageType selectedImageType = (ImageType) comboImage.SelectedItem;
            Language selectedLanguage = (Language) comboLanguage.SelectedItem;
            Unit selectedUnit = (Unit) comboUnit.SelectedItem;
            
            Task createPreview = new Task(() => ImageProcess.CreatePreview(selectedProduct, selectedColor, selectedImageType, selectedLanguage, selectedUnit));
            createPreview.Start();
        }

        private void testButton_Click(object sender, EventArgs e)
        {
            if (comboProducts.Enabled)
                Wait(true);
            else
                Wait(false);
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {
            MessageBox.Show(lblStatus.Text);
        }
    }
}
