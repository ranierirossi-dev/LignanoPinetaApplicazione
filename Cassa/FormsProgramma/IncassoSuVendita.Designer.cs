namespace Cassa.FormsProgramma
{
    partial class IncassoSuVendita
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
            this.btnAnticipo = new System.Windows.Forms.Button();
            this.btnSaldo = new System.Windows.Forms.Button();
            this.label28 = new System.Windows.Forms.Label();
            this.numIncasso = new System.Windows.Forms.NumericUpDown();
            this.btnConferma = new System.Windows.Forms.Button();
            this.lblSconto = new System.Windows.Forms.Label();
            this.lblTariffa = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.cboBuoni = new System.Windows.Forms.ComboBox();
            this.dataRepeater2 = new Microsoft.VisualBasic.PowerPacks.DataRepeater();
            this.infoDettaglio = new Cassa.InfoDettaglioOccupazione();
            this.dataRepeater1 = new Microsoft.VisualBasic.PowerPacks.DataRepeater();
            this.infoIncasso = new Cassa.InfoIncasso();
            this.cboSconti = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblDataCreazione = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblAl = new System.Windows.Forms.Label();
            this.lblDal = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblNumero = new System.Windows.Forms.Label();
            this.lblGiorni = new System.Windows.Forms.Label();
            this.infoVendita1 = new Cassa.ImportiVendita();
            this.infoNominativo1 = new Cassa.InfoNominativo();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numIncasso)).BeginInit();
            this.dataRepeater2.ItemTemplate.SuspendLayout();
            this.dataRepeater2.SuspendLayout();
            this.dataRepeater1.ItemTemplate.SuspendLayout();
            this.dataRepeater1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.btnAnticipo, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnSaldo, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label28, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.numIncasso, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnConferma, 1, 2);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(378, 389);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(358, 97);
            this.tableLayoutPanel1.TabIndex = 132;
            // 
            // btnAnticipo
            // 
            this.btnAnticipo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAnticipo.Location = new System.Drawing.Point(3, 3);
            this.btnAnticipo.Name = "btnAnticipo";
            this.btnAnticipo.Size = new System.Drawing.Size(173, 26);
            this.btnAnticipo.TabIndex = 1;
            this.btnAnticipo.Text = "Caparra";
            this.btnAnticipo.UseVisualStyleBackColor = true;
            this.btnAnticipo.Click += new System.EventHandler(this.BtnAnticipoClick);
            // 
            // btnSaldo
            // 
            this.btnSaldo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaldo.Location = new System.Drawing.Point(182, 3);
            this.btnSaldo.Name = "btnSaldo";
            this.btnSaldo.Size = new System.Drawing.Size(173, 26);
            this.btnSaldo.TabIndex = 2;
            this.btnSaldo.Text = "Saldo";
            this.btnSaldo.UseVisualStyleBackColor = true;
            this.btnSaldo.Click += new System.EventHandler(this.BtnSaldoClick);
            // 
            // label28
            // 
            this.label28.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(3, 35);
            this.label28.Margin = new System.Windows.Forms.Padding(3);
            this.label28.Name = "label28";
            this.tableLayoutPanel1.SetRowSpan(this.label28, 2);
            this.label28.Size = new System.Drawing.Size(173, 59);
            this.label28.TabIndex = 129;
            this.label28.Text = "Importo da incassare";
            this.label28.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // numIncasso
            // 
            this.numIncasso.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numIncasso.DecimalPlaces = 2;
            this.numIncasso.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numIncasso.Location = new System.Drawing.Point(182, 35);
            this.numIncasso.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.numIncasso.Minimum = new decimal(new int[] {
            5000,
            0,
            0,
            -2147483648});
            this.numIncasso.Name = "numIncasso";
            this.numIncasso.Size = new System.Drawing.Size(173, 29);
            this.numIncasso.TabIndex = 123;
            this.numIncasso.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnConferma
            // 
            this.btnConferma.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConferma.Location = new System.Drawing.Point(182, 67);
            this.btnConferma.Name = "btnConferma";
            this.btnConferma.Size = new System.Drawing.Size(173, 27);
            this.btnConferma.TabIndex = 124;
            this.btnConferma.Text = "Conferma";
            this.btnConferma.UseVisualStyleBackColor = true;
            this.btnConferma.Click += new System.EventHandler(this.BtnConfermaClick);
            // 
            // lblSconto
            // 
            this.lblSconto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSconto.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSconto.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblSconto.Location = new System.Drawing.Point(264, 452);
            this.lblSconto.Margin = new System.Windows.Forms.Padding(3);
            this.lblSconto.Name = "lblSconto";
            this.lblSconto.Size = new System.Drawing.Size(102, 33);
            this.lblSconto.TabIndex = 131;
            this.lblSconto.Text = "...";
            this.lblSconto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTariffa
            // 
            this.lblTariffa.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTariffa.Location = new System.Drawing.Point(74, 388);
            this.lblTariffa.Margin = new System.Windows.Forms.Padding(3);
            this.lblTariffa.Name = "lblTariffa";
            this.lblTariffa.Size = new System.Drawing.Size(95, 31);
            this.lblTariffa.TabIndex = 128;
            this.lblTariffa.Text = "9999,00";
            this.lblTariffa.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 391);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 24);
            this.label2.TabIndex = 127;
            this.label2.Text = "Tariffa";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(12, 424);
            this.label20.Margin = new System.Windows.Forms.Padding(3);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(148, 24);
            this.label20.TabIndex = 125;
            this.label20.Text = "Buoni disponibili";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cboBuoni
            // 
            this.cboBuoni.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBuoni.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBuoni.FormattingEnabled = true;
            this.cboBuoni.Location = new System.Drawing.Point(9, 454);
            this.cboBuoni.Name = "cboBuoni";
            this.cboBuoni.Size = new System.Drawing.Size(160, 32);
            this.cboBuoni.TabIndex = 121;
            this.cboBuoni.SelectedIndexChanged += new System.EventHandler(this.CboBuoniSelectedIndexChanged);
            // 
            // dataRepeater2
            // 
            this.dataRepeater2.AllowUserToAddItems = false;
            this.dataRepeater2.AllowUserToDeleteItems = false;
            this.dataRepeater2.ItemHeaderVisible = false;
            // 
            // dataRepeater2.ItemTemplate
            // 
            this.dataRepeater2.ItemTemplate.Controls.Add(this.infoDettaglio);
            this.dataRepeater2.ItemTemplate.Size = new System.Drawing.Size(352, 50);
            this.dataRepeater2.Location = new System.Drawing.Point(12, 172);
            this.dataRepeater2.Name = "dataRepeater2";
            this.dataRepeater2.Size = new System.Drawing.Size(360, 211);
            this.dataRepeater2.TabIndex = 0;
            this.dataRepeater2.Text = "dataRepeater2";
            this.dataRepeater2.DrawItem += new Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventHandler(this.DataRepeater2DrawItem);
            // 
            // infoDettaglio
            // 
            this.infoDettaglio.CanEdit = false;
            this.infoDettaglio.Dettaglio = null;
            this.infoDettaglio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.infoDettaglio.Location = new System.Drawing.Point(0, 0);
            this.infoDettaglio.Name = "infoDettaglio";
            this.infoDettaglio.Size = new System.Drawing.Size(348, 45);
            this.infoDettaglio.TabIndex = 0;
            // 
            // dataRepeater1
            // 
            this.dataRepeater1.AllowUserToAddItems = false;
            this.dataRepeater1.AllowUserToDeleteItems = false;
            this.dataRepeater1.ItemHeaderVisible = false;
            // 
            // dataRepeater1.ItemTemplate
            // 
            this.dataRepeater1.ItemTemplate.Controls.Add(this.infoIncasso);
            this.dataRepeater1.ItemTemplate.Size = new System.Drawing.Size(352, 50);
            this.dataRepeater1.Location = new System.Drawing.Point(379, 172);
            this.dataRepeater1.Name = "dataRepeater1";
            this.dataRepeater1.Size = new System.Drawing.Size(360, 211);
            this.dataRepeater1.TabIndex = 143;
            this.dataRepeater1.Text = "dataRepeater1";
            this.dataRepeater1.VirtualMode = true;
            this.dataRepeater1.CurrentItemIndexChanged += new System.EventHandler(this.dataRepeater1_CurrentItemIndexChanged);
            this.dataRepeater1.DrawItem += new Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventHandler(this.DataRepeater1DrawItem);
            // 
            // infoIncasso
            // 
            this.infoIncasso.CanEdit = false;
            this.infoIncasso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.infoIncasso.Incasso = null;
            this.infoIncasso.Location = new System.Drawing.Point(0, 0);
            this.infoIncasso.MinimumSize = new System.Drawing.Size(0, 49);
            this.infoIncasso.Name = "infoIncasso";
            this.infoIncasso.Size = new System.Drawing.Size(348, 49);
            this.infoIncasso.TabIndex = 0;
            // 
            // cboSconti
            // 
            this.cboSconti.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSconti.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSconti.FormattingEnabled = true;
            this.cboSconti.Location = new System.Drawing.Point(175, 454);
            this.cboSconti.Name = "cboSconti";
            this.cboSconti.Size = new System.Drawing.Size(83, 32);
            this.cboSconti.TabIndex = 144;
            this.cboSconti.SelectedIndexChanged += new System.EventHandler(this.cboSconti_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(171, 424);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 24);
            this.label4.TabIndex = 144;
            this.label4.Text = "Sconto";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDataCreazione
            // 
            this.lblDataCreazione.AutoSize = true;
            this.lblDataCreazione.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataCreazione.Location = new System.Drawing.Point(455, 38);
            this.lblDataCreazione.Name = "lblDataCreazione";
            this.lblDataCreazione.Size = new System.Drawing.Size(99, 20);
            this.lblDataCreazione.TabIndex = 154;
            this.lblDataCreazione.Text = "00/00/0000";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(376, 38);
            this.label1.Margin = new System.Windows.Forms.Padding(5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 20);
            this.label1.TabIndex = 153;
            this.label1.Text = "Creata il:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAl
            // 
            this.lblAl.AutoSize = true;
            this.lblAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAl.Location = new System.Drawing.Point(208, 38);
            this.lblAl.Name = "lblAl";
            this.lblAl.Size = new System.Drawing.Size(99, 20);
            this.lblAl.TabIndex = 152;
            this.lblAl.Text = "00/00/0000";
            // 
            // lblDal
            // 
            this.lblDal.AutoSize = true;
            this.lblDal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDal.Location = new System.Drawing.Point(57, 38);
            this.lblDal.Name = "lblDal";
            this.lblDal.Size = new System.Drawing.Size(99, 20);
            this.lblDal.TabIndex = 151;
            this.lblDal.Text = "00/00/0000";
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(167, 38);
            this.label3.Margin = new System.Windows.Forms.Padding(5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(27, 20);
            this.label3.TabIndex = 149;
            this.label3.Text = "Al:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 38);
            this.label6.Margin = new System.Windows.Forms.Padding(5);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 20);
            this.label6.TabIndex = 148;
            this.label6.Text = "Dal:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNumero
            // 
            this.lblNumero.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumero.Location = new System.Drawing.Point(12, 9);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(255, 23);
            this.lblNumero.TabIndex = 150;
            this.lblNumero.Text = "...";
            // 
            // lblGiorni
            // 
            this.lblGiorni.AutoSize = true;
            this.lblGiorni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiorni.Location = new System.Drawing.Point(329, 38);
            this.lblGiorni.Name = "lblGiorni";
            this.lblGiorni.Size = new System.Drawing.Size(39, 20);
            this.lblGiorni.TabIndex = 155;
            this.lblGiorni.Text = "000";
            // 
            // infoVendita1
            // 
            this.infoVendita1.Location = new System.Drawing.Point(378, 66);
            this.infoVendita1.Name = "infoVendita1";
            this.infoVendita1.Size = new System.Drawing.Size(360, 100);
            this.infoVendita1.TabIndex = 137;
            this.infoVendita1.Vendita = null;
            // 
            // infoNominativo1
            // 
            this.infoNominativo1.Location = new System.Drawing.Point(12, 66);
            this.infoNominativo1.Name = "infoNominativo1";
            nominativo1.Cap = "";
            nominativo1.Cellulare = "";
            nominativo1.CodiceFiscale = "";
            nominativo1.Cognome = "";
            nominativo1.DataAccettazione = new System.DateTime(2014, 12, 12, 0, 0, 0, 0);
            nominativo1.DataNascita = new System.DateTime(1899, 12, 31, 0, 0, 0, 0);
            nominativo1.DataRegistrazione = new System.DateTime(2014, 12, 12, 9, 43, 16, 596);
            nominativo1.Dipendente = false;
            nominativo1.Disabile = false;
            nominativo1.Email1 = "";
            nominativo1.Email2 = "";
            nominativo1.Fax = "";
            nominativo1.ForzeOrdine = false;
            nominativo1.ID = 0;
            nominativo1.Indirizzo = "";
            nominativo1.Localita = "";
            nominativo1.LocalitaNascita = "";
            nominativo1.Nome = "";
            nominativo1.PartitaIva = "";
            nominativo1.Privacy = true;
            nominativo1.Provincia = "";
            nominativo1.RiferimentoDisabilita = "";
            nominativo1.RiferimentoForzeOrdine = "";
            nominativo1.Stato = "";
            nominativo1.Telefono = "";
            nominativo1.Titolo = "";
            this.infoNominativo1.NominativoCliente = nominativo1;
            this.infoNominativo1.Size = new System.Drawing.Size(360, 100);
            this.infoNominativo1.TabIndex = 138;
            // 
            // IncassoSuVendita
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(749, 498);
            this.Controls.Add(this.lblGiorni);
            this.Controls.Add(this.lblSconto);
            this.Controls.Add(this.cboSconti);
            this.Controls.Add(this.lblDataCreazione);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboBuoni);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.lblTariffa);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblAl);
            this.Controls.Add(this.lblDal);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblNumero);
            this.Controls.Add(this.dataRepeater1);
            this.Controls.Add(this.dataRepeater2);
            this.Controls.Add(this.infoVendita1);
            this.Controls.Add(this.infoNominativo1);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "IncassoSuVendita";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Incasso Su Vendita";
            this.Load += new System.EventHandler(this.IncassoSuVendita_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numIncasso)).EndInit();
            this.dataRepeater2.ItemTemplate.ResumeLayout(false);
            this.dataRepeater2.ResumeLayout(false);
            this.dataRepeater1.ItemTemplate.ResumeLayout(false);
            this.dataRepeater1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btnSaldo;
        private System.Windows.Forms.Button btnAnticipo;
        private System.Windows.Forms.Label lblSconto;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.NumericUpDown numIncasso;
        private System.Windows.Forms.Label lblTariffa;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.ComboBox cboBuoni;
        private System.Windows.Forms.Button btnConferma;
        private InfoNominativo infoNominativo1;
        private ImportiVendita infoVendita1;
        private Microsoft.VisualBasic.PowerPacks.DataRepeater dataRepeater1;
        private InfoIncasso infoIncasso;
        private Microsoft.VisualBasic.PowerPacks.DataRepeater dataRepeater2;
        private InfoDettaglioOccupazione infoDettaglio;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboSconti;
        private System.Windows.Forms.Label lblDataCreazione;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblAl;
        private System.Windows.Forms.Label lblDal;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.Label lblGiorni;
    }
}