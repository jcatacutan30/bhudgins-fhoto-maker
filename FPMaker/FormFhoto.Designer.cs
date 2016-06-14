namespace FPMaker
{
    partial class FormFhoto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormFhoto));
            this.pictPreview = new System.Windows.Forms.PictureBox();
            this.ctxtmPreview = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.btnMainColor = new System.Windows.Forms.Button();
            this.btnLogo = new System.Windows.Forms.Button();
            this.comboProducts = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.comboColor = new System.Windows.Forms.ComboBox();
            this.progressPreview = new System.Windows.Forms.ProgressBar();
            this.comboUnit = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.comboLanguage = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.comboImage = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnTextColor = new System.Windows.Forms.Button();
            this.pictTextColor = new System.Windows.Forms.PictureBox();
            this.pictColor = new System.Windows.Forms.PictureBox();
            this.pictLogo = new System.Windows.Forms.PictureBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.listGenProducts = new System.Windows.Forms.ListBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.progressGenerate = new System.Windows.Forms.ProgressBar();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.trackLogoSize = new System.Windows.Forms.TrackBar();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnUpdatePreview = new System.Windows.Forms.Button();
            this.numMarginTop = new System.Windows.Forms.NumericUpDown();
            this.numMarginRight = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            ((System.ComponentModel.ISupportInitialize)(this.pictPreview)).BeginInit();
            this.ctxtmPreview.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictTextColor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictColor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictLogo)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackLogoSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMarginTop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMarginRight)).BeginInit();
            this.SuspendLayout();
            // 
            // pictPreview
            // 
            this.pictPreview.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.pictPreview, "pictPreview");
            this.pictPreview.Name = "pictPreview";
            this.pictPreview.TabStop = false;
            // 
            // ctxtmPreview
            // 
            this.ctxtmPreview.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.ctxtmPreview.Name = "ctxtmPreview";
            resources.ApplyResources(this.ctxtmPreview, "ctxtmPreview");
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            resources.ApplyResources(this.toolStripMenuItem1, "toolStripMenuItem1");
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            resources.ApplyResources(this.openFileDialog1, "openFileDialog1");
            this.openFileDialog1.RestoreDirectory = true;
            // 
            // btnMainColor
            // 
            resources.ApplyResources(this.btnMainColor, "btnMainColor");
            this.btnMainColor.Name = "btnMainColor";
            this.btnMainColor.UseVisualStyleBackColor = true;
            this.btnMainColor.Click += new System.EventHandler(this.btnColor_Click);
            // 
            // btnLogo
            // 
            resources.ApplyResources(this.btnLogo, "btnLogo");
            this.btnLogo.Name = "btnLogo";
            this.btnLogo.UseVisualStyleBackColor = true;
            this.btnLogo.Click += new System.EventHandler(this.btnLogo_Click);
            // 
            // comboProducts
            // 
            this.comboProducts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboProducts.FormattingEnabled = true;
            resources.ApplyResources(this.comboProducts, "comboProducts");
            this.comboProducts.Name = "comboProducts";
            this.comboProducts.SelectedIndexChanged += new System.EventHandler(this.comboProducts_SelectedIndexChanged);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.comboColor);
            this.groupBox1.Controls.Add(this.progressPreview);
            this.groupBox1.Controls.Add(this.comboUnit);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.lblStatus);
            this.groupBox1.Controls.Add(this.comboLanguage);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.comboImage);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.comboProducts);
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // comboColor
            // 
            this.comboColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboColor.FormattingEnabled = true;
            resources.ApplyResources(this.comboColor, "comboColor");
            this.comboColor.Name = "comboColor";
            this.comboColor.SelectedIndexChanged += new System.EventHandler(this.comboColor_SelectedIndexChanged);
            // 
            // progressPreview
            // 
            resources.ApplyResources(this.progressPreview, "progressPreview");
            this.progressPreview.MarqueeAnimationSpeed = 10;
            this.progressPreview.Name = "progressPreview";
            this.progressPreview.Step = 20;
            this.progressPreview.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            // 
            // comboUnit
            // 
            this.comboUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboUnit.FormattingEnabled = true;
            resources.ApplyResources(this.comboUnit, "comboUnit");
            this.comboUnit.Name = "comboUnit";
            this.comboUnit.SelectedIndexChanged += new System.EventHandler(this.comboUnit_SelectedIndexChanged);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Click += new System.EventHandler(this.lblStatus_Click);
            // 
            // comboLanguage
            // 
            this.comboLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboLanguage.FormattingEnabled = true;
            resources.ApplyResources(this.comboLanguage, "comboLanguage");
            this.comboLanguage.Name = "comboLanguage";
            this.comboLanguage.SelectedIndexChanged += new System.EventHandler(this.comboLanguage_SelectedIndexChanged);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // comboImage
            // 
            this.comboImage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboImage.FormattingEnabled = true;
            resources.ApplyResources(this.comboImage, "comboImage");
            this.comboImage.Name = "comboImage";
            this.comboImage.SelectedIndexChanged += new System.EventHandler(this.comboImage_SelectedIndexChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnTextColor);
            this.groupBox2.Controls.Add(this.btnMainColor);
            this.groupBox2.Controls.Add(this.pictTextColor);
            this.groupBox2.Controls.Add(this.pictColor);
            resources.ApplyResources(this.groupBox2, "groupBox2");
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.TabStop = false;
            // 
            // btnTextColor
            // 
            resources.ApplyResources(this.btnTextColor, "btnTextColor");
            this.btnTextColor.Name = "btnTextColor";
            this.btnTextColor.UseVisualStyleBackColor = true;
            this.btnTextColor.Click += new System.EventHandler(this.btnTextColor_Click);
            // 
            // pictTextColor
            // 
            this.pictTextColor.BackColor = System.Drawing.Color.Black;
            this.pictTextColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.pictTextColor, "pictTextColor");
            this.pictTextColor.Name = "pictTextColor";
            this.pictTextColor.TabStop = false;
            // 
            // pictColor
            // 
            this.pictColor.BackColor = System.Drawing.Color.Red;
            this.pictColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.pictColor, "pictColor");
            this.pictColor.Name = "pictColor";
            this.pictColor.TabStop = false;
            // 
            // pictLogo
            // 
            this.pictLogo.BackColor = System.Drawing.Color.White;
            this.pictLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.pictLogo, "pictLogo");
            this.pictLogo.Name = "pictLogo";
            this.pictLogo.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.listGenProducts);
            this.groupBox3.Controls.Add(this.btnGenerate);
            this.groupBox3.Controls.Add(this.progressGenerate);
            resources.ApplyResources(this.groupBox3, "groupBox3");
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.TabStop = false;
            // 
            // listGenProducts
            // 
            this.listGenProducts.FormattingEnabled = true;
            resources.ApplyResources(this.listGenProducts, "listGenProducts");
            this.listGenProducts.Name = "listGenProducts";
            this.listGenProducts.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            // 
            // btnGenerate
            // 
            resources.ApplyResources(this.btnGenerate, "btnGenerate");
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // progressGenerate
            // 
            resources.ApplyResources(this.progressGenerate, "progressGenerate");
            this.progressGenerate.MarqueeAnimationSpeed = 20;
            this.progressGenerate.Name = "progressGenerate";
            this.progressGenerate.Step = 20;
            this.progressGenerate.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.trackLogoSize);
            this.groupBox4.Controls.Add(this.btnReset);
            this.groupBox4.Controls.Add(this.btnUpdatePreview);
            this.groupBox4.Controls.Add(this.numMarginTop);
            this.groupBox4.Controls.Add(this.numMarginRight);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Controls.Add(this.btnClear);
            this.groupBox4.Controls.Add(this.btnLogo);
            this.groupBox4.Controls.Add(this.pictLogo);
            resources.ApplyResources(this.groupBox4, "groupBox4");
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.TabStop = false;
            // 
            // trackLogoSize
            // 
            resources.ApplyResources(this.trackLogoSize, "trackLogoSize");
            this.trackLogoSize.Maximum = 100;
            this.trackLogoSize.Minimum = 5;
            this.trackLogoSize.Name = "trackLogoSize";
            this.trackLogoSize.TickFrequency = 5;
            this.trackLogoSize.Value = 100;
            this.trackLogoSize.ValueChanged += new System.EventHandler(this.trackLogoSize_ValueChanged);
            // 
            // btnReset
            // 
            resources.ApplyResources(this.btnReset, "btnReset");
            this.btnReset.Name = "btnReset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnUpdatePreview
            // 
            resources.ApplyResources(this.btnUpdatePreview, "btnUpdatePreview");
            this.btnUpdatePreview.Name = "btnUpdatePreview";
            this.btnUpdatePreview.UseVisualStyleBackColor = true;
            this.btnUpdatePreview.Click += new System.EventHandler(this.btnUpdatePreview_Click);
            // 
            // numMarginTop
            // 
            resources.ApplyResources(this.numMarginTop, "numMarginTop");
            this.numMarginTop.Maximum = new decimal(new int[] {
            1600,
            0,
            0,
            0});
            this.numMarginTop.Name = "numMarginTop";
            this.numMarginTop.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // numMarginRight
            // 
            resources.ApplyResources(this.numMarginRight, "numMarginRight");
            this.numMarginRight.Maximum = new decimal(new int[] {
            1600,
            0,
            0,
            0});
            this.numMarginRight.Name = "numMarginRight";
            this.numMarginRight.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // btnClear
            // 
            resources.ApplyResources(this.btnClear, "btnClear");
            this.btnClear.Name = "btnClear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.DefaultExt = "png";
            resources.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
            this.saveFileDialog1.RestoreDirectory = true;
            // 
            // FormFhoto
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pictPreview);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormFhoto";
            this.Load += new System.EventHandler(this.FormFepho_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictPreview)).EndInit();
            this.ctxtmPreview.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictTextColor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictColor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictLogo)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackLogoSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMarginTop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMarginRight)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictPreview;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button btnMainColor;
        private System.Windows.Forms.Button btnLogo;
        private System.Windows.Forms.ComboBox comboProducts;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox comboImage;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.ProgressBar progressGenerate;
        private System.Windows.Forms.ComboBox comboLanguage;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictColor;
        private System.Windows.Forms.PictureBox pictLogo;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox comboUnit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox pictTextColor;
        private System.Windows.Forms.Button btnTextColor;
        private System.Windows.Forms.ProgressBar progressPreview;
        private System.Windows.Forms.ContextMenuStrip ctxtmPreview;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numMarginTop;
        private System.Windows.Forms.NumericUpDown numMarginRight;
        private System.Windows.Forms.Button btnUpdatePreview;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.TrackBar trackLogoSize;
        private System.Windows.Forms.ComboBox comboColor;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ListBox listGenProducts;
    }
}

