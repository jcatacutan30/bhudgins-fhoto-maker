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


namespace FPMaker
{
    public partial class FormFhoto : Form
    {
        public FormFhoto()
        {
            InitializeComponent();
            Product.SetProducts();
            Language.SetLanguages();
        }

        private void FormFepho_Load(object sender, EventArgs e)
        {
            comboProducts.DisplayMember = "Text";
            comboProducts.ValueMember = "Value";

            comboLanguage.DisplayMember = "Text";
            comboLanguage.ValueMember = "Value";

            comboImage.DisplayMember = "Text";
            comboImage.ValueMember = "Value";

            comboUnit.DisplayMember = "Text";
            comboUnit.ValueMember = "Value";

            LoadProductList();
            LoadLanguageList();

            ImageProcess.PreviewFinish += PreviewFinishAction;
            ImageProcess.PreviewError += PreviewErrorAction;
            ImageProcess.GenerateComplete += GenerateComplete;
            ImageProcess.GenerateError += GenerateError;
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

        private void GenerateError(string err)
        {
            if (lblStatus.InvokeRequired)
            {
                ErrorHandler callback = new ErrorHandler(GenerateError);
                this.Invoke(callback, new object[] { err });
            }
            else
            {
                MessageBox.Show("Generation Error!" + Environment.NewLine + err);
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

        private void comboImage_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void comboLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void comboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void comboProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadImageTypeList((Product)comboProducts.SelectedItem);
            LoadUnitList((Product)comboProducts.SelectedItem);
        }

        private void btnLogo_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            pictLogo.Image = ImageProcess.PreviewLogo(openFileDialog1.FileName);
            UpdatePreview();
        }

        private void PreviewFinishAction(Image preview)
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
                lblStatus.ForeColor = Color.Black;

                pictPreview.ContextMenuStrip = ctxtmPreview;

                Wait(false);
            }
        }

        private void PreviewErrorAction(string err)
        {
            if (pictPreview.InvokeRequired)
            {
                ErrorHandler callback = new ErrorHandler(PreviewErrorAction);
                this.Invoke(callback, new object[] { err });
            }
            else
            {
                pictPreview.Image = null;
                lblStatus.Text = "Error creating preview image. Please check image template. " + err;
                lblStatus.ForeColor = Color.Red;

                Wait(false);
            }
        }

        private void Wait(bool b)
        {
            if (b)
            {
                pictPreview.Enabled = false;
                comboProducts.Enabled = false;
                comboImage.Enabled = false;
                comboLanguage.Enabled = false;
                comboUnit.Enabled = false;
                lblStatus.Visible = false;
                progressPreview.Visible = true;

                btnMainColor.Enabled = false;
                btnTextColor.Enabled = false;
                btnGenerate.Enabled = false;

                btnLogo.Enabled = false;
                btnClear.Enabled = false;
                btnReset.Enabled = false;
                btnUpdatePreview.Enabled = false;

                numMarginRight.Enabled = false;
                numMarginTop.Enabled = false;
                progressGenerate.Style = ProgressBarStyle.Marquee;
            }
            else
            {
                pictPreview.Enabled = true;
                comboProducts.Enabled = true;
                comboImage.Enabled = true;
                comboLanguage.Enabled = true;
                comboUnit.Enabled = true;
                lblStatus.Visible = true;
                progressPreview.Visible = false;

                btnMainColor.Enabled = true;
                btnTextColor.Enabled = true;
                btnGenerate.Enabled = true;

                btnLogo.Enabled = true;
                btnClear.Enabled = true;
                btnReset.Enabled = true;
                btnUpdatePreview.Enabled = true;

                numMarginRight.Enabled = true;
                numMarginTop.Enabled = true;
                progressGenerate.Style = ProgressBarStyle.Blocks;
            }
        }

        private void LoadLanguageList()
        {
            List<Language> langs = Language.GetLanguages();

            foreach (Language lang in langs)
            {
                comboLanguage.Items.Add(lang);
            }

            comboLanguage.SelectedIndex = 0;
        }

        private void LoadProductList()
        {
            List<Product> products = Product.GetProducts();

            foreach (Product p in products)
            {
                comboProducts.Items.Add(p);
            }

            comboProducts.SelectedIndex = 0;
        }

        private void LoadImageTypeList(Product p)
        {
            comboImage.Items.Clear();

            foreach (ImageType imgt in p.GetImageTypes())
            {
                comboImage.Items.Add(imgt);
            }

            comboImage.SelectedIndex = 0;
        }

        private void LoadUnitList(Product p)
        {
            comboUnit.Items.Clear();

            foreach (Unit un in p.GetUnits())
            {
                comboUnit.Items.Add(un);
            }

            comboUnit.SelectedIndex = 0;
        }

        private void UpdatePreview()
        {
            Wait(true);

            pictPreview.ContextMenuStrip = null;

            Product selectedProduct = (Product) comboProducts.SelectedItem;
            ImageType selectedImageType = (ImageType) comboImage.SelectedItem;
            Language selectedLanguage = (Language) comboLanguage.SelectedItem;
            Unit selectedUnit = (Unit) comboUnit.SelectedItem;
            
            Task createPreview = new Task(() => ImageProcess.CreatePreview(selectedProduct, selectedImageType, selectedLanguage, selectedUnit));
            createPreview.Start();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            DialogResult res = folderBrowserDialog1.ShowDialog();

            if (res == DialogResult.OK)
            {
                Wait(true);
                Task generate = new Task(() => ImageProcess.GenerateFhotos(folderBrowserDialog1.SelectedPath));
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
                ImageType selectedImageType = (ImageType)comboImage.SelectedItem;
                Language selectedLanguage = (Language)comboLanguage.SelectedItem;
                Unit selectedUnit = (Unit)comboUnit.SelectedItem;

                Task saveCurrent = new Task(() => ImageProcess.SaveCurrent(selectedProduct, selectedImageType, selectedLanguage, selectedUnit, saveFileDialog1.FileName));
                saveCurrent.Start();
            }
        }
    }
}
