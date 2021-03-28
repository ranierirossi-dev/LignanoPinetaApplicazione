namespace Cassa.FormsProgramma
{
    partial class Frazionamento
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
            this.tabSettori = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dtaAl = new System.Windows.Forms.DateTimePicker();
            this.dtaDal = new System.Windows.Forms.DateTimePicker();
            this.dataRepeater1 = new Microsoft.VisualBasic.PowerPacks.DataRepeater();
            this.infoDettaglio = new Cassa.InfoDettaglioOccupazione();
            this.btnConferma = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnLeft = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.panelDate = new System.Windows.Forms.Panel();
            this.btnGAZg = new System.Windows.Forms.Button();
            this.btnOZAg = new System.Windows.Forms.Button();
            this.btnOSSg = new System.Windows.Forms.Button();
            this.btnOLSg = new System.Windows.Forms.Button();
            this.btnOLLg = new System.Windows.Forms.Button();
            this.numericSpiaggia1 = new Cassa.NumericSpiaggia();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.btnDeleteLastOne = new System.Windows.Forms.Button();
            this.tabSettori.SuspendLayout();
            this.dataRepeater1.ItemTemplate.SuspendLayout();
            this.dataRepeater1.SuspendLayout();
            this.panelDate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabSettori
            // 
            this.tabSettori.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabSettori.Controls.Add(this.tabPage1);
            this.tabSettori.Controls.Add(this.tabPage2);
            this.tabSettori.Location = new System.Drawing.Point(3, 0);
            this.tabSettori.Name = "tabSettori";
            this.tabSettori.SelectedIndex = 0;
            this.tabSettori.Size = new System.Drawing.Size(562, 350);
            this.tabSettori.TabIndex = 12;
            // 
            // tabPage1
            // 
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(554, 324);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(554, 324);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dtaAl
            // 
            this.dtaAl.Enabled = false;
            this.dtaAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaAl.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaAl.Location = new System.Drawing.Point(314, 3);
            this.dtaAl.Name = "dtaAl";
            this.dtaAl.ShowUpDown = true;
            this.dtaAl.Size = new System.Drawing.Size(118, 29);
            this.dtaAl.TabIndex = 29;
            this.dtaAl.ValueChanged += new System.EventHandler(this.DtaDalValueChanged);
            // 
            // dtaDal
            // 
            this.dtaDal.Enabled = false;
            this.dtaDal.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaDal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaDal.Location = new System.Drawing.Point(3, 3);
            this.dtaDal.Name = "dtaDal";
            this.dtaDal.ShowUpDown = true;
            this.dtaDal.Size = new System.Drawing.Size(118, 29);
            this.dtaDal.TabIndex = 28;
            // 
            // dataRepeater1
            // 
            this.dataRepeater1.AllowUserToAddItems = false;
            this.dataRepeater1.AllowUserToDeleteItems = false;
            this.dataRepeater1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataRepeater1.ItemHeaderVisible = false;
            // 
            // dataRepeater1.ItemTemplate
            // 
            this.dataRepeater1.ItemTemplate.Controls.Add(this.infoDettaglio);
            this.dataRepeater1.ItemTemplate.Size = new System.Drawing.Size(237, 63);
            this.dataRepeater1.Location = new System.Drawing.Point(3, 22);
            this.dataRepeater1.Margin = new System.Windows.Forms.Padding(1);
            this.dataRepeater1.Name = "dataRepeater1";
            this.dataRepeater1.Size = new System.Drawing.Size(245, 258);
            this.dataRepeater1.TabIndex = 0;
            this.dataRepeater1.Text = "dataRepeater1";
            this.dataRepeater1.DrawItem += new Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventHandler(this.DataRepeater1DrawItem);
            // 
            // infoDettaglio
            // 
            this.infoDettaglio.Dettaglio = null;
            this.infoDettaglio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.infoDettaglio.Location = new System.Drawing.Point(0, 0);
            this.infoDettaglio.Name = "infoDettaglio";
            this.infoDettaglio.Size = new System.Drawing.Size(233, 58);
            this.infoDettaglio.TabIndex = 0;
            // 
            // btnConferma
            // 
            this.btnConferma.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConferma.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConferma.ForeColor = System.Drawing.Color.Green;
            this.btnConferma.Location = new System.Drawing.Point(89, 325);
            this.btnConferma.Margin = new System.Windows.Forms.Padding(1);
            this.btnConferma.Name = "btnConferma";
            this.btnConferma.Size = new System.Drawing.Size(160, 71);
            this.btnConferma.TabIndex = 35;
            this.btnConferma.Text = "Conferma";
            this.btnConferma.UseVisualStyleBackColor = true;
            this.btnConferma.Visible = false;
            this.btnConferma.Click += new System.EventHandler(this.BtnConfermaClick);
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(490, 356);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 40);
            this.button3.TabIndex = 37;
            this.button3.Text = ">>";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.Button3Click);
            // 
            // btnLeft
            // 
            this.btnLeft.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLeft.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLeft.Location = new System.Drawing.Point(3, 356);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(75, 40);
            this.btnLeft.TabIndex = 36;
            this.btnLeft.Text = "<<";
            this.btnLeft.UseVisualStyleBackColor = true;
            this.btnLeft.Click += new System.EventHandler(this.BtnLeftClick);
            // 
            // btnReset
            // 
            this.btnReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.Red;
            this.btnReset.Location = new System.Drawing.Point(2, 325);
            this.btnReset.Margin = new System.Windows.Forms.Padding(1);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(85, 71);
            this.btnReset.TabIndex = 38;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.BtnResetClick);
            // 
            // panelDate
            // 
            this.panelDate.Controls.Add(this.btnGAZg);
            this.panelDate.Controls.Add(this.btnOZAg);
            this.panelDate.Controls.Add(this.btnOSSg);
            this.panelDate.Controls.Add(this.btnOLSg);
            this.panelDate.Controls.Add(this.btnOLLg);
            this.panelDate.Controls.Add(this.numericSpiaggia1);
            this.panelDate.Controls.Add(this.dtaDal);
            this.panelDate.Controls.Add(this.dtaAl);
            this.panelDate.Location = new System.Drawing.Point(12, 12);
            this.panelDate.Name = "panelDate";
            this.panelDate.Size = new System.Drawing.Size(823, 57);
            this.panelDate.TabIndex = 42;
            // 
            // btnGAZg
            // 
            this.btnGAZg.Location = new System.Drawing.Point(460, 31);
            this.btnGAZg.Name = "btnGAZg";
            this.btnGAZg.Size = new System.Drawing.Size(39, 26);
            this.btnGAZg.TabIndex = 55;
            this.btnGAZg.Text = "GAZ";
            this.btnGAZg.UseVisualStyleBackColor = true;
            this.btnGAZg.Click += new System.EventHandler(this.btnGAZg_Click);
            // 
            // btnOZAg
            // 
            this.btnOZAg.Location = new System.Drawing.Point(505, 31);
            this.btnOZAg.Name = "btnOZAg";
            this.btnOZAg.Size = new System.Drawing.Size(39, 26);
            this.btnOZAg.TabIndex = 54;
            this.btnOZAg.Text = "OZA";
            this.btnOZAg.UseVisualStyleBackColor = true;
            this.btnOZAg.Click += new System.EventHandler(this.btnOZAg_Click);
            // 
            // btnOSSg
            // 
            this.btnOSSg.Location = new System.Drawing.Point(646, 31);
            this.btnOSSg.Name = "btnOSSg";
            this.btnOSSg.Size = new System.Drawing.Size(39, 26);
            this.btnOSSg.TabIndex = 51;
            this.btnOSSg.Text = "OSS";
            this.btnOSSg.UseVisualStyleBackColor = true;
            this.btnOSSg.Click += new System.EventHandler(this.btnOSSg_Click);
            // 
            // btnOLSg
            // 
            this.btnOLSg.Location = new System.Drawing.Point(601, 31);
            this.btnOLSg.Name = "btnOLSg";
            this.btnOLSg.Size = new System.Drawing.Size(39, 26);
            this.btnOLSg.TabIndex = 50;
            this.btnOLSg.Text = "OLS";
            this.btnOLSg.UseVisualStyleBackColor = true;
            this.btnOLSg.Click += new System.EventHandler(this.btnOLSg_Click);
            // 
            // btnOLLg
            // 
            this.btnOLLg.Location = new System.Drawing.Point(550, 31);
            this.btnOLLg.Name = "btnOLLg";
            this.btnOLLg.Size = new System.Drawing.Size(45, 26);
            this.btnOLLg.TabIndex = 49;
            this.btnOLLg.Text = "OLL";
            this.btnOLLg.UseVisualStyleBackColor = true;
            this.btnOLLg.Click += new System.EventHandler(this.btnOLLg_Click);
            // 
            // numericSpiaggia1
            // 
            this.numericSpiaggia1.AutoSize = true;
            this.numericSpiaggia1.FineStagione = new System.DateTime(((long)(0)));
            this.numericSpiaggia1.Location = new System.Drawing.Point(127, 3);
            this.numericSpiaggia1.MaxValue = 365;
            this.numericSpiaggia1.MinValue = 1;
            this.numericSpiaggia1.Name = "numericSpiaggia1";
            this.numericSpiaggia1.Size = new System.Drawing.Size(181, 50);
            this.numericSpiaggia1.Step = 1;
            this.numericSpiaggia1.TabIndex = 45;
            this.numericSpiaggia1.Value = 1;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(12, 75);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tabSettori);
            this.splitContainer1.Panel1.Controls.Add(this.btnLeft);
            this.splitContainer1.Panel1.Controls.Add(this.button3);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.btnDeleteLastOne);
            this.splitContainer1.Panel2.Controls.Add(this.dataRepeater1);
            this.splitContainer1.Panel2.Controls.Add(this.btnConferma);
            this.splitContainer1.Panel2.Controls.Add(this.btnReset);
            this.splitContainer1.Size = new System.Drawing.Size(823, 399);
            this.splitContainer1.SplitterDistance = 568;
            this.splitContainer1.TabIndex = 43;
            // 
            // btnDeleteLastOne
            // 
            this.btnDeleteLastOne.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteLastOne.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteLastOne.ForeColor = System.Drawing.Color.Orange;
            this.btnDeleteLastOne.Location = new System.Drawing.Point(2, 282);
            this.btnDeleteLastOne.Margin = new System.Windows.Forms.Padding(1);
            this.btnDeleteLastOne.Name = "btnDeleteLastOne";
            this.btnDeleteLastOne.Size = new System.Drawing.Size(246, 41);
            this.btnDeleteLastOne.TabIndex = 39;
            this.btnDeleteLastOne.Text = "Cancella ultimo";
            this.btnDeleteLastOne.UseVisualStyleBackColor = true;
            this.btnDeleteLastOne.Click += new System.EventHandler(this.BtnDeleteLastOneClick);
            // 
            // Frazionamento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(847, 486);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.panelDate);
            this.Name = "Frazionamento";
            this.Text = "Frazionamento";
            this.Load += new System.EventHandler(this.Frazionamento_Load);
            this.tabSettori.ResumeLayout(false);
            this.dataRepeater1.ItemTemplate.ResumeLayout(false);
            this.dataRepeater1.ResumeLayout(false);
            this.panelDate.ResumeLayout(false);
            this.panelDate.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabSettori;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DateTimePicker dtaAl;
        private System.Windows.Forms.DateTimePicker dtaDal;
        private Microsoft.VisualBasic.PowerPacks.DataRepeater dataRepeater1;
        private InfoDettaglioOccupazione infoDettaglio;
        private System.Windows.Forms.Button btnConferma;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnLeft;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Panel panelDate;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private NumericSpiaggia numericSpiaggia1;
        private System.Windows.Forms.Button btnDeleteLastOne;
        private System.Windows.Forms.Button btnGAZg;
        private System.Windows.Forms.Button btnOZAg;
        private System.Windows.Forms.Button btnOSSg;
        private System.Windows.Forms.Button btnOLSg;
        private System.Windows.Forms.Button btnOLLg;
    }
}