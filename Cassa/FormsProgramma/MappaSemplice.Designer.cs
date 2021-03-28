namespace Cassa.FormsProgramma
{
    partial class MappaSemplice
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
            this.btnLeft = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.panelDate = new System.Windows.Forms.Panel();
            this.numericSpiaggia1 = new Cassa.NumericSpiaggia();
            this.btnSelezionaPacchetto = new System.Windows.Forms.Button();
            this.dtaDal = new System.Windows.Forms.DateTimePicker();
            this.dtaAl = new System.Windows.Forms.DateTimePicker();
            this.cboAzioni = new System.Windows.Forms.ComboBox();
            this.cboConvenzioni = new System.Windows.Forms.ComboBox();
            this.tabSettori.SuspendLayout();
            this.panelDate.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabSettori
            // 
            this.tabSettori.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabSettori.Controls.Add(this.tabPage1);
            this.tabSettori.Controls.Add(this.tabPage2);
            this.tabSettori.Location = new System.Drawing.Point(12, 78);
            this.tabSettori.Name = "tabSettori";
            this.tabSettori.SelectedIndex = 0;
            this.tabSettori.Size = new System.Drawing.Size(938, 409);
            this.tabSettori.TabIndex = 12;
            // 
            // tabPage1
            // 
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(930, 383);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(930, 383);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnLeft
            // 
            this.btnLeft.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLeft.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLeft.Location = new System.Drawing.Point(12, 493);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(75, 40);
            this.btnLeft.TabIndex = 36;
            this.btnLeft.Text = "<<";
            this.btnLeft.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(875, 493);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 40);
            this.button3.TabIndex = 37;
            this.button3.Text = ">>";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // panelDate
            // 
            this.panelDate.Controls.Add(this.numericSpiaggia1);
            this.panelDate.Controls.Add(this.btnSelezionaPacchetto);
            this.panelDate.Controls.Add(this.dtaDal);
            this.panelDate.Controls.Add(this.dtaAl);
            this.panelDate.Location = new System.Drawing.Point(12, 12);
            this.panelDate.Name = "panelDate";
            this.panelDate.Size = new System.Drawing.Size(549, 57);
            this.panelDate.TabIndex = 44;
            // 
            // numericSpiaggia1
            // 
            this.numericSpiaggia1.AutoSize = true;
            this.numericSpiaggia1.Location = new System.Drawing.Point(127, 3);
            this.numericSpiaggia1.MaxValue = 365;
            this.numericSpiaggia1.MinValue = 1;
            this.numericSpiaggia1.Name = "numericSpiaggia1";
            this.numericSpiaggia1.Size = new System.Drawing.Size(181, 50);
            this.numericSpiaggia1.Step = 1;
            this.numericSpiaggia1.TabIndex = 45;
            this.numericSpiaggia1.Value = 1;
            // 
            // btnSelezionaPacchetto
            // 
            this.btnSelezionaPacchetto.Location = new System.Drawing.Point(460, 3);
            this.btnSelezionaPacchetto.Name = "btnSelezionaPacchetto";
            this.btnSelezionaPacchetto.Size = new System.Drawing.Size(84, 32);
            this.btnSelezionaPacchetto.TabIndex = 44;
            this.btnSelezionaPacchetto.Text = "Pacchetto";
            this.btnSelezionaPacchetto.UseVisualStyleBackColor = true;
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
            // 
            // cboAzioni
            // 
            this.cboAzioni.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAzioni.FormattingEnabled = true;
            this.cboAzioni.Items.AddRange(new object[] {
            "Abbinamento a convenzione"});
            this.cboAzioni.Location = new System.Drawing.Point(567, 48);
            this.cboAzioni.Name = "cboAzioni";
            this.cboAzioni.Size = new System.Drawing.Size(103, 21);
            this.cboAzioni.TabIndex = 45;
            // 
            // cboConvenzioni
            // 
            this.cboConvenzioni.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboConvenzioni.FormattingEnabled = true;
            this.cboConvenzioni.Items.AddRange(new object[] {
            "Abbinamento a convenzione"});
            this.cboConvenzioni.Location = new System.Drawing.Point(567, 12);
            this.cboConvenzioni.Name = "cboConvenzioni";
            this.cboConvenzioni.Size = new System.Drawing.Size(103, 21);
            this.cboConvenzioni.TabIndex = 46;
            // 
            // MappaSemplice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(962, 545);
            this.Controls.Add(this.cboConvenzioni);
            this.Controls.Add(this.cboAzioni);
            this.Controls.Add(this.btnLeft);
            this.Controls.Add(this.tabSettori);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.panelDate);
            this.Name = "MappaSemplice";
            this.Text = "MappaSemplice";
            this.Load += new System.EventHandler(this.MappaSemplice_Load);
            this.tabSettori.ResumeLayout(false);
            this.panelDate.ResumeLayout(false);
            this.panelDate.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabSettori;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnLeft;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Panel panelDate;
        private NumericSpiaggia numericSpiaggia1;
        private System.Windows.Forms.Button btnSelezionaPacchetto;
        private System.Windows.Forms.DateTimePicker dtaDal;
        private System.Windows.Forms.DateTimePicker dtaAl;
        private System.Windows.Forms.ComboBox cboAzioni;
        private System.Windows.Forms.ComboBox cboConvenzioni;
    }
}