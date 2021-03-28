namespace Cassa.FormsProgramma
{
    partial class IncassoDifferenza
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
            Repository.Anagrafiche.Nominativo nominativo1 = new Repository.Anagrafiche.Nominativo();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.dataRepeater1 = new Microsoft.VisualBasic.PowerPacks.DataRepeater();
            this.infoDettaglio = new Cassa.InfoDettaglioOccupazioneMin();
            this.infoNominativo1 = new Cassa.InfoNominativo();
            this.infoVendita1 = new Cassa.ImportiVendita();
            this.lblPrima = new System.Windows.Forms.Label();
            this.lblDopo = new System.Windows.Forms.Label();
            this.importiVendita1 = new Cassa.ImportiVendita();
            this.dataRepeater2 = new Microsoft.VisualBasic.PowerPacks.DataRepeater();
            this.infoDettaglioOccupazioneMin1 = new Cassa.InfoDettaglioOccupazioneMin();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.dataRepeater1.ItemTemplate.SuspendLayout();
            this.dataRepeater1.SuspendLayout();
            this.dataRepeater2.ItemTemplate.SuspendLayout();
            this.dataRepeater2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.dataRepeater2, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.dataRepeater1, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.infoNominativo1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.infoVendita1, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblPrima, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblDopo, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.importiVendita1, 1, 2);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(13, 12);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 59F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(578, 373);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // dataRepeater1
            // 
            this.dataRepeater1.AllowUserToAddItems = false;
            this.dataRepeater1.AllowUserToDeleteItems = false;
            this.dataRepeater1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataRepeater1.ItemHeaderVisible = false;
            // 
            // dataRepeater1.ItemTemplate
            // 
            this.dataRepeater1.ItemTemplate.AutoSize = true;
            this.dataRepeater1.ItemTemplate.Controls.Add(this.infoDettaglio);
            this.dataRepeater1.ItemTemplate.Size = new System.Drawing.Size(275, 24);
            this.dataRepeater1.Location = new System.Drawing.Point(3, 209);
            this.dataRepeater1.Name = "dataRepeater1";
            this.dataRepeater1.Size = new System.Drawing.Size(283, 134);
            this.dataRepeater1.TabIndex = 144;
            this.dataRepeater1.Text = "dataRepeater1";
            // 
            // infoDettaglio
            // 
            this.infoDettaglio.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.infoDettaglio.AutoSize = true;
            this.infoDettaglio.Dettaglio = null;
            this.infoDettaglio.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.infoDettaglio.Location = new System.Drawing.Point(-6, -6);
            this.infoDettaglio.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.infoDettaglio.Name = "infoDettaglio";
            this.infoDettaglio.Size = new System.Drawing.Size(365, 24);
            this.infoDettaglio.TabIndex = 0;
            // 
            // infoNominativo1
            // 
            this.infoNominativo1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.infoNominativo1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tableLayoutPanel1.SetColumnSpan(this.infoNominativo1, 2);
            this.infoNominativo1.Location = new System.Drawing.Point(3, 3);
            this.infoNominativo1.Name = "infoNominativo1";
            nominativo1.Cap = "";
            nominativo1.Cellulare = "";
            nominativo1.CodiceFiscale = "";
            nominativo1.Cognome = "";
            nominativo1.DataAccettazione = new System.DateTime(2014, 12, 12, 0, 0, 0, 0);
            nominativo1.DataNascita = new System.DateTime(1899, 12, 31, 0, 0, 0, 0);
            nominativo1.DataRegistrazione = new System.DateTime(2014, 12, 12, 9, 43, 16, 596);
            nominativo1.Email1 = "";
            nominativo1.Email2 = "";
            nominativo1.Fax = "";
            nominativo1.ID = 0;
            nominativo1.Indirizzo = "";
            nominativo1.Localita = "";
            nominativo1.LocalitaNascita = "";
            nominativo1.Nome = "";
            nominativo1.PartitaIva = "";
            nominativo1.Privacy = true;
            nominativo1.Provincia = "";
            nominativo1.Stato = "";
            nominativo1.Telefono = "";
            nominativo1.Titolo = "";
            this.infoNominativo1.NominativoCliente = nominativo1;
            this.infoNominativo1.Size = new System.Drawing.Size(572, 94);
            this.infoNominativo1.TabIndex = 139;
            // 
            // infoVendita1
            // 
            this.infoVendita1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.infoVendita1.Location = new System.Drawing.Point(3, 129);
            this.infoVendita1.Name = "infoVendita1";
            this.infoVendita1.Size = new System.Drawing.Size(283, 74);
            this.infoVendita1.TabIndex = 140;
            this.infoVendita1.Vendita = null;
            // 
            // lblPrima
            // 
            this.lblPrima.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPrima.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrima.ForeColor = System.Drawing.Color.Red;
            this.lblPrima.Location = new System.Drawing.Point(3, 100);
            this.lblPrima.Name = "lblPrima";
            this.lblPrima.Size = new System.Drawing.Size(283, 26);
            this.lblPrima.TabIndex = 141;
            this.lblPrima.Text = "Prima";
            this.lblPrima.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDopo
            // 
            this.lblDopo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDopo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDopo.ForeColor = System.Drawing.Color.Green;
            this.lblDopo.Location = new System.Drawing.Point(292, 100);
            this.lblDopo.Name = "lblDopo";
            this.lblDopo.Size = new System.Drawing.Size(283, 26);
            this.lblDopo.TabIndex = 142;
            this.lblDopo.Text = "Dopo";
            this.lblDopo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // importiVendita1
            // 
            this.importiVendita1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.importiVendita1.Location = new System.Drawing.Point(292, 129);
            this.importiVendita1.Name = "importiVendita1";
            this.importiVendita1.Size = new System.Drawing.Size(283, 74);
            this.importiVendita1.TabIndex = 143;
            this.importiVendita1.Vendita = null;
            // 
            // dataRepeater2
            // 
            this.dataRepeater2.AllowUserToAddItems = false;
            this.dataRepeater2.AllowUserToDeleteItems = false;
            this.dataRepeater2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataRepeater2.ItemHeaderVisible = false;
            // 
            // dataRepeater2.ItemTemplate
            // 
            this.dataRepeater2.ItemTemplate.AutoSize = true;
            this.dataRepeater2.ItemTemplate.Controls.Add(this.infoDettaglioOccupazioneMin1);
            this.dataRepeater2.ItemTemplate.Size = new System.Drawing.Size(275, 24);
            this.dataRepeater2.Location = new System.Drawing.Point(292, 209);
            this.dataRepeater2.Name = "dataRepeater2";
            this.dataRepeater2.Size = new System.Drawing.Size(283, 134);
            this.dataRepeater2.TabIndex = 145;
            this.dataRepeater2.Text = "dataRepeater2";
            // 
            // infoDettaglioOccupazioneMin1
            // 
            this.infoDettaglioOccupazioneMin1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.infoDettaglioOccupazioneMin1.AutoSize = true;
            this.infoDettaglioOccupazioneMin1.Dettaglio = null;
            this.infoDettaglioOccupazioneMin1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.infoDettaglioOccupazioneMin1.Location = new System.Drawing.Point(-6, -6);
            this.infoDettaglioOccupazioneMin1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.infoDettaglioOccupazioneMin1.Name = "infoDettaglioOccupazioneMin1";
            this.infoDettaglioOccupazioneMin1.Size = new System.Drawing.Size(365, 19);
            this.infoDettaglioOccupazioneMin1.TabIndex = 0;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(491, 398);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 146;
            // 
            // IncassoDifferenza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(603, 499);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.textBox1);
            this.Name = "IncassoDifferenza";
            this.Text = "IncassoDifferenza";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.dataRepeater1.ItemTemplate.ResumeLayout(false);
            this.dataRepeater1.ItemTemplate.PerformLayout();
            this.dataRepeater1.ResumeLayout(false);
            this.dataRepeater1.PerformLayout();
            this.dataRepeater2.ItemTemplate.ResumeLayout(false);
            this.dataRepeater2.ItemTemplate.PerformLayout();
            this.dataRepeater2.ResumeLayout(false);
            this.dataRepeater2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private InfoNominativo infoNominativo1;
        private ImportiVendita infoVendita1;
        private System.Windows.Forms.Label lblPrima;
        private System.Windows.Forms.Label lblDopo;
        private ImportiVendita importiVendita1;
        private Microsoft.VisualBasic.PowerPacks.DataRepeater dataRepeater1;
        private InfoDettaglioOccupazioneMin infoDettaglio;
        private Microsoft.VisualBasic.PowerPacks.DataRepeater dataRepeater2;
        private InfoDettaglioOccupazioneMin infoDettaglioOccupazioneMin1;
        private System.Windows.Forms.TextBox textBox1;
    }
}