namespace Statistiche.Forms.
{
    partial class Statistiche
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
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnBasso = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnAlto = new System.Windows.Forms.Button();
            this.lblGiorni = new System.Windows.Forms.Label();
            this.btnLeft = new System.Windows.Forms.Button();
            this.tabSettori = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dtaDal = new System.Windows.Forms.DateTimePicker();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.dtaAl = new System.Windows.Forms.DateTimePicker();
            this.chkGaz = new System.Windows.Forms.CheckBox();
            this.chkOza = new System.Windows.Forms.CheckBox();
            this.chkOll = new System.Windows.Forms.CheckBox();
            this.chkOls = new System.Windows.Forms.CheckBox();
            this.chkOss = new System.Windows.Forms.CheckBox();
            this.lblPostoX = new System.Windows.Forms.Label();
            this.chkConvenzioni = new System.Windows.Forms.CheckBox();
            this.chkPrivati = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.radioNumeri = new System.Windows.Forms.RadioButton();
            this.radioPercentuale = new System.Windows.Forms.RadioButton();
            this.chkCab = new System.Windows.Forms.CheckBox();
            this.button2 = new System.Windows.Forms.Button();
            this.chkColore = new System.Windows.Forms.CheckBox();
            this.fontDialog1 = new System.Windows.Forms.FontDialog();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.layoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fontToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dimensioniGrigliaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.radioImporti = new System.Windows.Forms.RadioButton();
            this.tabSettori.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblInfo
            // 
            this.lblInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.Location = new System.Drawing.Point(9, 128);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(844, 18);
            this.lblInfo.TabIndex = 71;
            this.lblInfo.Text = "...";
            this.lblInfo.Click += new System.EventHandler(this.lblVenditaX_Click);
            // 
            // btnBasso
            // 
            this.btnBasso.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBasso.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBasso.Location = new System.Drawing.Point(700, 467);
            this.btnBasso.Name = "btnBasso";
            this.btnBasso.Size = new System.Drawing.Size(75, 26);
            this.btnBasso.TabIndex = 16;
            this.btnBasso.Text = "Giù";
            this.btnBasso.UseVisualStyleBackColor = true;
            this.btnBasso.Click += new System.EventHandler(this.btnBasso_Click);
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(781, 467);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 26);
            this.button3.TabIndex = 17;
            this.button3.Text = ">>";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.BtnRight_Click);
            // 
            // btnAlto
            // 
            this.btnAlto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAlto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlto.Location = new System.Drawing.Point(93, 467);
            this.btnAlto.Name = "btnAlto";
            this.btnAlto.Size = new System.Drawing.Size(75, 26);
            this.btnAlto.TabIndex = 15;
            this.btnAlto.Text = "Su";
            this.btnAlto.UseVisualStyleBackColor = true;
            this.btnAlto.Click += new System.EventHandler(this.btnAlto_Click);
            // 
            // lblGiorni
            // 
            this.lblGiorni.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiorni.Location = new System.Drawing.Point(345, 49);
            this.lblGiorni.Name = "lblGiorni";
            this.lblGiorni.Size = new System.Drawing.Size(55, 20);
            this.lblGiorni.TabIndex = 67;
            this.lblGiorni.Text = "...";
            // 
            // btnLeft
            // 
            this.btnLeft.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLeft.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLeft.Location = new System.Drawing.Point(12, 467);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(75, 26);
            this.btnLeft.TabIndex = 14;
            this.btnLeft.Text = "<<";
            this.btnLeft.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnLeft.UseVisualStyleBackColor = true;
            this.btnLeft.Click += new System.EventHandler(this.BtnLeft_Click);
            // 
            // tabSettori
            // 
            this.tabSettori.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabSettori.Controls.Add(this.tabPage1);
            this.tabSettori.Controls.Add(this.tabPage2);
            this.tabSettori.Location = new System.Drawing.Point(12, 149);
            this.tabSettori.Name = "tabSettori";
            this.tabSettori.SelectedIndex = 0;
            this.tabSettori.Size = new System.Drawing.Size(848, 312);
            this.tabSettori.TabIndex = 13;
            // 
            // tabPage1
            // 
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(840, 286);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(840, 286);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dtaDal
            // 
            this.dtaDal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaDal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaDal.Location = new System.Drawing.Point(93, 49);
            this.dtaDal.Name = "dtaDal";
            this.dtaDal.Size = new System.Drawing.Size(117, 26);
            this.dtaDal.TabIndex = 0;
            this.dtaDal.ValueChanged += new System.EventHandler(this.dtaDal_ValueChanged);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 20);
            this.label1.TabIndex = 73;
            this.label1.Text = "Periodo:";
            // 
            // dtaAl
            // 
            this.dtaAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaAl.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaAl.Location = new System.Drawing.Point(221, 49);
            this.dtaAl.Name = "dtaAl";
            this.dtaAl.Size = new System.Drawing.Size(117, 26);
            this.dtaAl.TabIndex = 1;
            this.dtaAl.ValueChanged += new System.EventHandler(this.dtaAl_ValueChanged);
            // 
            // chkGaz
            // 
            this.chkGaz.AutoSize = true;
            this.chkGaz.Checked = true;
            this.chkGaz.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkGaz.Location = new System.Drawing.Point(406, 58);
            this.chkGaz.Name = "chkGaz";
            this.chkGaz.Size = new System.Drawing.Size(48, 17);
            this.chkGaz.TabIndex = 2;
            this.chkGaz.Text = "GAZ";
            this.chkGaz.UseVisualStyleBackColor = true;
            // 
            // chkOza
            // 
            this.chkOza.AutoSize = true;
            this.chkOza.Checked = true;
            this.chkOza.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOza.Location = new System.Drawing.Point(460, 58);
            this.chkOza.Name = "chkOza";
            this.chkOza.Size = new System.Drawing.Size(48, 17);
            this.chkOza.TabIndex = 3;
            this.chkOza.Text = "OZA";
            this.chkOza.UseVisualStyleBackColor = true;
            // 
            // chkOll
            // 
            this.chkOll.AutoSize = true;
            this.chkOll.Checked = true;
            this.chkOll.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOll.Location = new System.Drawing.Point(514, 58);
            this.chkOll.Name = "chkOll";
            this.chkOll.Size = new System.Drawing.Size(46, 17);
            this.chkOll.TabIndex = 4;
            this.chkOll.Text = "OLL";
            this.chkOll.UseVisualStyleBackColor = true;
            // 
            // chkOls
            // 
            this.chkOls.AutoSize = true;
            this.chkOls.Checked = true;
            this.chkOls.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOls.Location = new System.Drawing.Point(566, 58);
            this.chkOls.Name = "chkOls";
            this.chkOls.Size = new System.Drawing.Size(47, 17);
            this.chkOls.TabIndex = 5;
            this.chkOls.Text = "OLS";
            this.chkOls.UseVisualStyleBackColor = true;
            // 
            // chkOss
            // 
            this.chkOss.AutoSize = true;
            this.chkOss.Checked = true;
            this.chkOss.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOss.Location = new System.Drawing.Point(619, 58);
            this.chkOss.Name = "chkOss";
            this.chkOss.Size = new System.Drawing.Size(48, 17);
            this.chkOss.TabIndex = 6;
            this.chkOss.Text = "OSS";
            this.chkOss.UseVisualStyleBackColor = true;
            // 
            // lblPostoX
            // 
            this.lblPostoX.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPostoX.Location = new System.Drawing.Point(13, 87);
            this.lblPostoX.Name = "lblPostoX";
            this.lblPostoX.Size = new System.Drawing.Size(387, 18);
            this.lblPostoX.TabIndex = 80;
            this.lblPostoX.Text = "...";
            // 
            // chkConvenzioni
            // 
            this.chkConvenzioni.AutoSize = true;
            this.chkConvenzioni.Checked = true;
            this.chkConvenzioni.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkConvenzioni.Location = new System.Drawing.Point(406, 88);
            this.chkConvenzioni.Name = "chkConvenzioni";
            this.chkConvenzioni.Size = new System.Drawing.Size(84, 17);
            this.chkConvenzioni.TabIndex = 8;
            this.chkConvenzioni.Text = "Convenzioni";
            this.chkConvenzioni.UseVisualStyleBackColor = true;
            // 
            // chkPrivati
            // 
            this.chkPrivati.AutoSize = true;
            this.chkPrivati.Checked = true;
            this.chkPrivati.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPrivati.Location = new System.Drawing.Point(514, 87);
            this.chkPrivati.Name = "chkPrivati";
            this.chkPrivati.Size = new System.Drawing.Size(55, 17);
            this.chkPrivati.TabIndex = 9;
            this.chkPrivati.Text = "Privati";
            this.chkPrivati.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(726, 58);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 10;
            this.button1.Text = "Aggiorna";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // radioNumeri
            // 
            this.radioNumeri.AutoSize = true;
            this.radioNumeri.Checked = true;
            this.radioNumeri.Location = new System.Drawing.Point(15, 108);
            this.radioNumeri.Name = "radioNumeri";
            this.radioNumeri.Size = new System.Drawing.Size(105, 17);
            this.radioNumeri.TabIndex = 11;
            this.radioNumeri.TabStop = true;
            this.radioNumeri.Text = "Visualizza numeri";
            this.radioNumeri.UseVisualStyleBackColor = true;
            // 
            // radioPercentuale
            // 
            this.radioPercentuale.AutoSize = true;
            this.radioPercentuale.Location = new System.Drawing.Point(126, 108);
            this.radioPercentuale.Name = "radioPercentuale";
            this.radioPercentuale.Size = new System.Drawing.Size(130, 17);
            this.radioPercentuale.TabIndex = 12;
            this.radioPercentuale.Text = "Visualizza percentuale";
            this.radioPercentuale.UseVisualStyleBackColor = true;
            // 
            // chkCab
            // 
            this.chkCab.AutoSize = true;
            this.chkCab.Checked = true;
            this.chkCab.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCab.Location = new System.Drawing.Point(673, 58);
            this.chkCab.Name = "chkCab";
            this.chkCab.Size = new System.Drawing.Size(47, 17);
            this.chkCab.TabIndex = 7;
            this.chkCab.Text = "CAB";
            this.chkCab.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(726, 85);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 81;
            this.button2.Text = "Stampa";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // chkColore
            // 
            this.chkColore.AutoSize = true;
            this.chkColore.Checked = true;
            this.chkColore.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkColore.Location = new System.Drawing.Point(807, 88);
            this.chkColore.Name = "chkColore";
            this.chkColore.Size = new System.Drawing.Size(52, 17);
            this.chkColore.TabIndex = 82;
            this.chkColore.Text = "Colori";
            this.chkColore.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.layoutToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(872, 24);
            this.menuStrip1.TabIndex = 83;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // layoutToolStripMenuItem
            // 
            this.layoutToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fontToolStripMenuItem,
            this.dimensioniGrigliaToolStripMenuItem});
            this.layoutToolStripMenuItem.Name = "layoutToolStripMenuItem";
            this.layoutToolStripMenuItem.Size = new System.Drawing.Size(55, 20);
            this.layoutToolStripMenuItem.Text = "Layout";
            // 
            // fontToolStripMenuItem
            // 
            this.fontToolStripMenuItem.Name = "fontToolStripMenuItem";
            this.fontToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.fontToolStripMenuItem.Text = "Font";
            this.fontToolStripMenuItem.Click += new System.EventHandler(this.fontToolStripMenuItem_Click);
            // 
            // dimensioniGrigliaToolStripMenuItem
            // 
            this.dimensioniGrigliaToolStripMenuItem.Name = "dimensioniGrigliaToolStripMenuItem";
            this.dimensioniGrigliaToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.dimensioniGrigliaToolStripMenuItem.Text = "Dimensioni griglia";
            // 
            // radioImporti
            // 
            this.radioImporti.AutoSize = true;
            this.radioImporti.Location = new System.Drawing.Point(262, 108);
            this.radioImporti.Name = "radioImporti";
            this.radioImporti.Size = new System.Drawing.Size(56, 17);
            this.radioImporti.TabIndex = 84;
            this.radioImporti.Text = "Importi";
            this.radioImporti.UseVisualStyleBackColor = true;
            // 
            // Statistiche
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(872, 505);
            this.Controls.Add(this.radioImporti);
            this.Controls.Add(this.chkColore);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.chkCab);
            this.Controls.Add(this.radioPercentuale);
            this.Controls.Add(this.radioNumeri);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.chkPrivati);
            this.Controls.Add(this.chkConvenzioni);
            this.Controls.Add(this.lblPostoX);
            this.Controls.Add(this.chkOss);
            this.Controls.Add(this.chkOls);
            this.Controls.Add(this.chkOll);
            this.Controls.Add(this.chkOza);
            this.Controls.Add(this.chkGaz);
            this.Controls.Add(this.dtaAl);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnBasso);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnAlto);
            this.Controls.Add(this.lblGiorni);
            this.Controls.Add(this.btnLeft);
            this.Controls.Add(this.tabSettori);
            this.Controls.Add(this.dtaDal);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Statistiche";
            this.Text = "Statistiche";
            this.Load += new System.EventHandler(this.Statistiche_Load);
            this.tabSettori.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnBasso;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnAlto;
        private System.Windows.Forms.Label lblGiorni;
        private System.Windows.Forms.Button btnLeft;
        private System.Windows.Forms.TabControl tabSettori;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DateTimePicker dtaDal;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtaAl;
        private System.Windows.Forms.CheckBox chkGaz;
        private System.Windows.Forms.CheckBox chkOza;
        private System.Windows.Forms.CheckBox chkOll;
        private System.Windows.Forms.CheckBox chkOls;
        private System.Windows.Forms.CheckBox chkOss;
        private System.Windows.Forms.Label lblPostoX;
        private System.Windows.Forms.CheckBox chkConvenzioni;
        private System.Windows.Forms.CheckBox chkPrivati;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.RadioButton radioNumeri;
        private System.Windows.Forms.RadioButton radioPercentuale;
        private System.Windows.Forms.CheckBox chkCab;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.CheckBox chkColore;
        private System.Windows.Forms.FontDialog fontDialog1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem layoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fontToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dimensioniGrigliaToolStripMenuItem;
        private System.Windows.Forms.RadioButton radioImporti;
    }
}