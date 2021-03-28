namespace Cassa.Forms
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
            this.lblPostoX = new System.Windows.Forms.Label();
            this.chkConvenzioni = new System.Windows.Forms.CheckBox();
            this.chkPrivati = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.radioNumeri = new System.Windows.Forms.RadioButton();
            this.radioPercentuale = new System.Windows.Forms.RadioButton();
            this.lvPacchetti = new System.Windows.Forms.ListView();
            this.tabSettori.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblInfo
            // 
            this.lblInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.Location = new System.Drawing.Point(9, 88);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(1048, 18);
            this.lblInfo.TabIndex = 71;
            this.lblInfo.Text = "...";
            this.lblInfo.Click += new System.EventHandler(this.lblVenditaX_Click);
            // 
            // btnBasso
            // 
            this.btnBasso.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBasso.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBasso.Location = new System.Drawing.Point(904, 467);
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
            this.button3.Location = new System.Drawing.Point(985, 467);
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
            this.lblGiorni.Location = new System.Drawing.Point(345, 9);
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
            this.tabSettori.Location = new System.Drawing.Point(173, 109);
            this.tabSettori.Name = "tabSettori";
            this.tabSettori.SelectedIndex = 0;
            this.tabSettori.Size = new System.Drawing.Size(887, 352);
            this.tabSettori.TabIndex = 13;
            // 
            // tabPage1
            // 
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(879, 326);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1040, 326);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dtaDal
            // 
            this.dtaDal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaDal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaDal.Location = new System.Drawing.Point(93, 9);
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
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 20);
            this.label1.TabIndex = 73;
            this.label1.Text = "Periodo:";
            // 
            // dtaAl
            // 
            this.dtaAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaAl.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaAl.Location = new System.Drawing.Point(221, 9);
            this.dtaAl.Name = "dtaAl";
            this.dtaAl.Size = new System.Drawing.Size(117, 26);
            this.dtaAl.TabIndex = 1;
            this.dtaAl.ValueChanged += new System.EventHandler(this.dtaAl_ValueChanged);
            // 
            // lblPostoX
            // 
            this.lblPostoX.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPostoX.Location = new System.Drawing.Point(13, 47);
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
            this.chkConvenzioni.Location = new System.Drawing.Point(406, 23);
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
            this.chkPrivati.Location = new System.Drawing.Point(514, 22);
            this.chkPrivati.Name = "chkPrivati";
            this.chkPrivati.Size = new System.Drawing.Size(55, 17);
            this.chkPrivati.TabIndex = 9;
            this.chkPrivati.Text = "Privati";
            this.chkPrivati.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(575, 18);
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
            this.radioNumeri.Location = new System.Drawing.Point(15, 68);
            this.radioNumeri.Name = "radioNumeri";
            this.radioNumeri.Size = new System.Drawing.Size(105, 17);
            this.radioNumeri.TabIndex = 11;
            this.radioNumeri.Text = "Visualizza numeri";
            this.radioNumeri.UseVisualStyleBackColor = true;
            // 
            // radioPercentuale
            // 
            this.radioPercentuale.AutoSize = true;
            this.radioPercentuale.Checked = true;
            this.radioPercentuale.Location = new System.Drawing.Point(126, 68);
            this.radioPercentuale.Name = "radioPercentuale";
            this.radioPercentuale.Size = new System.Drawing.Size(130, 17);
            this.radioPercentuale.TabIndex = 12;
            this.radioPercentuale.TabStop = true;
            this.radioPercentuale.Text = "Visualizza percentuale";
            this.radioPercentuale.UseVisualStyleBackColor = true;
            // 
            // lvPacchetti
            // 
            this.lvPacchetti.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lvPacchetti.HideSelection = false;
            this.lvPacchetti.Location = new System.Drawing.Point(12, 131);
            this.lvPacchetti.Name = "lvPacchetti";
            this.lvPacchetti.Size = new System.Drawing.Size(155, 330);
            this.lvPacchetti.TabIndex = 81;
            this.lvPacchetti.UseCompatibleStateImageBehavior = false;
            // 
            // Statistiche
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1076, 505);
            this.Controls.Add(this.lvPacchetti);
            this.Controls.Add(this.radioPercentuale);
            this.Controls.Add(this.radioNumeri);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.chkPrivati);
            this.Controls.Add(this.chkConvenzioni);
            this.Controls.Add(this.lblPostoX);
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
            this.Name = "Statistiche";
            this.Text = "Statistiche";
            this.Load += new System.EventHandler(this.Statistiche_Load);
            this.tabSettori.ResumeLayout(false);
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
        private System.Windows.Forms.Label lblPostoX;
        private System.Windows.Forms.CheckBox chkConvenzioni;
        private System.Windows.Forms.CheckBox chkPrivati;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.RadioButton radioNumeri;
        private System.Windows.Forms.RadioButton radioPercentuale;
        private System.Windows.Forms.ListView lvPacchetti;
    }
}