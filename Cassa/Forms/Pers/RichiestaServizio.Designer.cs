namespace Cassa.Forms.Lsg
{
    partial class RichiestaServizio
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
            this.cboImpianto = new System.Windows.Forms.ComboBox();
            this.cboSettore = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dtaDal = new System.Windows.Forms.DateTimePicker();
            this.dtaAl = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnConferma = new System.Windows.Forms.Button();
            this.txtCerca = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.rResell = new System.Windows.Forms.RadioButton();
            this.rPicchetto = new System.Windows.Forms.RadioButton();
            this.rCM = new System.Windows.Forms.RadioButton();
            this.rCP = new System.Windows.Forms.RadioButton();
            this.rRoyal = new System.Windows.Forms.RadioButton();
            this.rVip = new System.Windows.Forms.RadioButton();
            this.rElite = new System.Windows.Forms.RadioButton();
            this.rLight = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.lblPostoOriginale = new System.Windows.Forms.Label();
            this.gbPosto = new System.Windows.Forms.GroupBox();
            this.groupBox3.SuspendLayout();
            this.gbPosto.SuspendLayout();
            this.SuspendLayout();
            // 
            // cboImpianto
            // 
            this.cboImpianto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboImpianto.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboImpianto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboImpianto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboImpianto.FormattingEnabled = true;
            this.cboImpianto.IntegralHeight = false;
            this.cboImpianto.Location = new System.Drawing.Point(365, 89);
            this.cboImpianto.Name = "cboImpianto";
            this.cboImpianto.Size = new System.Drawing.Size(114, 27);
            this.cboImpianto.TabIndex = 8;
            this.cboImpianto.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.cboImpianto_DrawItem);
            this.cboImpianto.SelectedIndexChanged += new System.EventHandler(this.cboImpianto_SelectedIndexChanged);
            // 
            // cboSettore
            // 
            this.cboSettore.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSettore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSettore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSettore.FormattingEnabled = true;
            this.cboSettore.Location = new System.Drawing.Point(10, 89);
            this.cboSettore.Name = "cboSettore";
            this.cboSettore.Size = new System.Drawing.Size(235, 28);
            this.cboSettore.TabIndex = 5;
            this.cboSettore.SelectedIndexChanged += new System.EventHandler(this.cboSettore_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(9, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Settore";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(361, 60);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Posto";
            // 
            // dtaDal
            // 
            this.dtaDal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaDal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaDal.Location = new System.Drawing.Point(52, 13);
            this.dtaDal.Name = "dtaDal";
            this.dtaDal.Size = new System.Drawing.Size(136, 26);
            this.dtaDal.TabIndex = 2;
            // 
            // dtaAl
            // 
            this.dtaAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaAl.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaAl.Location = new System.Drawing.Point(238, 12);
            this.dtaAl.Name = "dtaAl";
            this.dtaAl.Size = new System.Drawing.Size(136, 26);
            this.dtaAl.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(15, 13);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Dal:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(205, 13);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(27, 20);
            this.label6.TabIndex = 5;
            this.label6.Text = "Al:";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.Red;
            this.btnCancel.Location = new System.Drawing.Point(12, 379);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(107, 39);
            this.btnCancel.TabIndex = 146;
            this.btnCancel.Text = "Annulla";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancelClick);
            // 
            // btnConferma
            // 
            this.btnConferma.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConferma.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConferma.ForeColor = System.Drawing.Color.Green;
            this.btnConferma.Location = new System.Drawing.Point(368, 379);
            this.btnConferma.Name = "btnConferma";
            this.btnConferma.Size = new System.Drawing.Size(129, 39);
            this.btnConferma.TabIndex = 145;
            this.btnConferma.Text = "Conferma";
            this.btnConferma.UseVisualStyleBackColor = true;
            this.btnConferma.Click += new System.EventHandler(this.BtnConfermaClick);
            // 
            // txtCerca
            // 
            this.txtCerca.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCerca.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCerca.Location = new System.Drawing.Point(251, 89);
            this.txtCerca.Name = "txtCerca";
            this.txtCerca.Size = new System.Drawing.Size(108, 26);
            this.txtCerca.TabIndex = 9;
            this.txtCerca.TextChanged += new System.EventHandler(this.txtCerca_TextChanged);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(247, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 16);
            this.label2.TabIndex = 147;
            this.label2.Text = "Cerca Fila ( A,B...)";
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.SkyBlue;
            this.groupBox3.Controls.Add(this.rResell);
            this.groupBox3.Controls.Add(this.rPicchetto);
            this.groupBox3.Controls.Add(this.rCM);
            this.groupBox3.Controls.Add(this.rCP);
            this.groupBox3.Controls.Add(this.rRoyal);
            this.groupBox3.Controls.Add(this.rVip);
            this.groupBox3.Controls.Add(this.rElite);
            this.groupBox3.Controls.Add(this.rLight);
            this.groupBox3.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(12, 79);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(486, 138);
            this.groupBox3.TabIndex = 148;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Prodotti";
            // 
            // rResell
            // 
            this.rResell.AutoSize = true;
            this.rResell.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rResell.ForeColor = System.Drawing.Color.Red;
            this.rResell.Location = new System.Drawing.Point(381, 99);
            this.rResell.Name = "rResell";
            this.rResell.Size = new System.Drawing.Size(99, 33);
            this.rResell.TabIndex = 20;
            this.rResell.TabStop = true;
            this.rResell.Text = "RESELL";
            this.rResell.UseVisualStyleBackColor = true;
            this.rResell.Visible = false;
            this.rResell.CheckedChanged += new System.EventHandler(this.rResell_CheckedChanged);
            // 
            // rPicchetto
            // 
            this.rPicchetto.AutoSize = true;
            this.rPicchetto.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rPicchetto.Location = new System.Drawing.Point(16, 83);
            this.rPicchetto.Name = "rPicchetto";
            this.rPicchetto.Size = new System.Drawing.Size(187, 33);
            this.rPicchetto.TabIndex = 19;
            this.rPicchetto.TabStop = true;
            this.rPicchetto.Text = "Picchetto orario";
            this.rPicchetto.UseVisualStyleBackColor = true;
            this.rPicchetto.CheckedChanged += new System.EventHandler(this.rPicchetto_CheckedChanged);
            // 
            // rCM
            // 
            this.rCM.AutoSize = true;
            this.rCM.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rCM.Location = new System.Drawing.Point(414, 31);
            this.rCM.Name = "rCM";
            this.rCM.Size = new System.Drawing.Size(65, 33);
            this.rCM.TabIndex = 18;
            this.rCM.TabStop = true;
            this.rCM.Text = "CM";
            this.rCM.UseVisualStyleBackColor = true;
            // 
            // rCP
            // 
            this.rCP.AutoSize = true;
            this.rCP.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rCP.Location = new System.Drawing.Point(349, 31);
            this.rCP.Name = "rCP";
            this.rCP.Size = new System.Drawing.Size(56, 33);
            this.rCP.TabIndex = 17;
            this.rCP.TabStop = true;
            this.rCP.Text = "CP";
            this.rCP.UseVisualStyleBackColor = true;
            this.rCP.CheckedChanged += new System.EventHandler(this.rCP_CheckedChanged);
            // 
            // rRoyal
            // 
            this.rRoyal.AutoSize = true;
            this.rRoyal.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rRoyal.Location = new System.Drawing.Point(257, 31);
            this.rRoyal.Name = "rRoyal";
            this.rRoyal.Size = new System.Drawing.Size(86, 33);
            this.rRoyal.TabIndex = 16;
            this.rRoyal.TabStop = true;
            this.rRoyal.Text = "Royal";
            this.rRoyal.UseVisualStyleBackColor = true;
            // 
            // rVip
            // 
            this.rVip.AutoSize = true;
            this.rVip.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rVip.Location = new System.Drawing.Point(187, 31);
            this.rVip.Name = "rVip";
            this.rVip.Size = new System.Drawing.Size(64, 33);
            this.rVip.TabIndex = 15;
            this.rVip.TabStop = true;
            this.rVip.Text = "Vip";
            this.rVip.UseVisualStyleBackColor = true;
            // 
            // rElite
            // 
            this.rElite.AutoSize = true;
            this.rElite.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rElite.Location = new System.Drawing.Point(105, 31);
            this.rElite.Name = "rElite";
            this.rElite.Size = new System.Drawing.Size(75, 33);
            this.rElite.TabIndex = 14;
            this.rElite.TabStop = true;
            this.rElite.Text = "Elite";
            this.rElite.UseVisualStyleBackColor = true;
            // 
            // rLight
            // 
            this.rLight.AutoSize = true;
            this.rLight.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rLight.Location = new System.Drawing.Point(16, 31);
            this.rLight.Name = "rLight";
            this.rLight.Size = new System.Drawing.Size(79, 33);
            this.rLight.TabIndex = 13;
            this.rLight.TabStop = true;
            this.rLight.Text = "Light";
            this.rLight.UseVisualStyleBackColor = true;
            this.rLight.CheckedChanged += new System.EventHandler(this.rLight_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(223, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 16);
            this.label3.TabIndex = 149;
            this.label3.Text = "Posto originale";
            // 
            // lblPostoOriginale
            // 
            this.lblPostoOriginale.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPostoOriginale.ForeColor = System.Drawing.Color.Red;
            this.lblPostoOriginale.Location = new System.Drawing.Point(331, 16);
            this.lblPostoOriginale.Name = "lblPostoOriginale";
            this.lblPostoOriginale.Size = new System.Drawing.Size(148, 27);
            this.lblPostoOriginale.TabIndex = 150;
            this.lblPostoOriginale.Text = "Posto originale";
            this.lblPostoOriginale.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // gbPosto
            // 
            this.gbPosto.Controls.Add(this.label3);
            this.gbPosto.Controls.Add(this.lblPostoOriginale);
            this.gbPosto.Controls.Add(this.txtCerca);
            this.gbPosto.Controls.Add(this.label1);
            this.gbPosto.Controls.Add(this.label4);
            this.gbPosto.Controls.Add(this.label2);
            this.gbPosto.Controls.Add(this.cboImpianto);
            this.gbPosto.Controls.Add(this.cboSettore);
            this.gbPosto.Location = new System.Drawing.Point(12, 223);
            this.gbPosto.Name = "gbPosto";
            this.gbPosto.Size = new System.Drawing.Size(486, 126);
            this.gbPosto.TabIndex = 151;
            this.gbPosto.TabStop = false;
            // 
            // RichiestaServizio
            // 
            this.AcceptButton = this.btnConferma;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(509, 432);
            this.Controls.Add(this.gbPosto);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnConferma);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dtaAl);
            this.Controls.Add(this.dtaDal);
            this.MinimumSize = new System.Drawing.Size(525, 350);
            this.Name = "RichiestaServizio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RichiestaServizio";
            this.Load += new System.EventHandler(this.RichiestaServizio_Load);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.gbPosto.ResumeLayout(false);
            this.gbPosto.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtaDal;
        private System.Windows.Forms.DateTimePicker dtaAl;
        private System.Windows.Forms.ComboBox cboImpianto;
        private System.Windows.Forms.ComboBox cboSettore;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnConferma;
        private System.Windows.Forms.TextBox txtCerca;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton rCM;
        private System.Windows.Forms.RadioButton rCP;
        private System.Windows.Forms.RadioButton rRoyal;
        private System.Windows.Forms.RadioButton rVip;
        private System.Windows.Forms.RadioButton rElite;
        private System.Windows.Forms.RadioButton rLight;
        private System.Windows.Forms.RadioButton rPicchetto;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblPostoOriginale;
        private System.Windows.Forms.RadioButton rResell;
        private System.Windows.Forms.GroupBox gbPosto;
    }
}