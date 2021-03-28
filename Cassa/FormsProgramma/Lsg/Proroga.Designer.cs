namespace Cassa.FormsProgramma.Lsg
{
    partial class Proroga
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
            this.txtNote = new System.Windows.Forms.TextBox();
            this.lblCreatore = new System.Windows.Forms.Label();
            this.lblChiusaIl = new System.Windows.Forms.Label();
            this.lblChiusa = new System.Windows.Forms.Label();
            this.lblGiorni = new System.Windows.Forms.Label();
            this.lblDataCreazione = new System.Windows.Forms.Label();
            this.infoVendita1 = new Cassa.ImportiVendita();
            this.infoNominativo1 = new Cassa.InfoNominativo();
            this.label1 = new System.Windows.Forms.Label();
            this.lblAl = new System.Windows.Forms.Label();
            this.lblDal = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblNumero = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.dtaAl1 = new System.Windows.Forms.DateTimePicker();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label10 = new System.Windows.Forms.Label();
            this.lblImporto1 = new System.Windows.Forms.Label();
            this.cboImpianto1 = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cboFila1 = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cboPacchetto1 = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cboSettore1 = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dtaAl2 = new System.Windows.Forms.DateTimePicker();
            this.cboSettore2 = new System.Windows.Forms.ComboBox();
            this.cboPacchetto2 = new System.Windows.Forms.ComboBox();
            this.cboFila2 = new System.Windows.Forms.ComboBox();
            this.cboImpianto2 = new System.Windows.Forms.ComboBox();
            this.lblImporto2 = new System.Windows.Forms.Label();
            this.dtaAl3 = new System.Windows.Forms.DateTimePicker();
            this.cboSettore3 = new System.Windows.Forms.ComboBox();
            this.cboPacchetto3 = new System.Windows.Forms.ComboBox();
            this.cboFila3 = new System.Windows.Forms.ComboBox();
            this.cboImpianto3 = new System.Windows.Forms.ComboBox();
            this.lblImporto3 = new System.Windows.Forms.Label();
            this.btnDel2 = new System.Windows.Forms.Button();
            this.btnDel3 = new System.Windows.Forms.Button();
            this.label28 = new System.Windows.Forms.Label();
            this.numIncasso = new System.Windows.Forms.NumericUpDown();
            this.btnIncasso = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.cboSconti = new System.Windows.Forms.ComboBox();
            this.label21 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numIncasso)).BeginInit();
            this.SuspendLayout();
            // 
            // txtNote
            // 
            this.txtNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNote.Location = new System.Drawing.Point(257, 66);
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(117, 113);
            this.txtNote.TabIndex = 166;
            // 
            // lblCreatore
            // 
            this.lblCreatore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreatore.Location = new System.Drawing.Point(376, 38);
            this.lblCreatore.Name = "lblCreatore";
            this.lblCreatore.Size = new System.Drawing.Size(178, 20);
            this.lblCreatore.TabIndex = 165;
            this.lblCreatore.Text = "...";
            // 
            // lblChiusaIl
            // 
            this.lblChiusaIl.AutoSize = true;
            this.lblChiusaIl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChiusaIl.Location = new System.Drawing.Point(641, 38);
            this.lblChiusaIl.Name = "lblChiusaIl";
            this.lblChiusaIl.Size = new System.Drawing.Size(99, 20);
            this.lblChiusaIl.TabIndex = 164;
            this.lblChiusaIl.Text = "00/00/0000";
            this.lblChiusaIl.Visible = false;
            // 
            // lblChiusa
            // 
            this.lblChiusa.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblChiusa.AutoSize = true;
            this.lblChiusa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChiusa.Location = new System.Drawing.Point(562, 38);
            this.lblChiusa.Margin = new System.Windows.Forms.Padding(5);
            this.lblChiusa.Name = "lblChiusa";
            this.lblChiusa.Size = new System.Drawing.Size(72, 20);
            this.lblChiusa.TabIndex = 163;
            this.lblChiusa.Text = "Chiusa il:";
            this.lblChiusa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblChiusa.Visible = false;
            // 
            // lblGiorni
            // 
            this.lblGiorni.AutoSize = true;
            this.lblGiorni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiorni.Location = new System.Drawing.Point(327, 38);
            this.lblGiorni.Name = "lblGiorni";
            this.lblGiorni.Size = new System.Drawing.Size(39, 20);
            this.lblGiorni.TabIndex = 162;
            this.lblGiorni.Text = "000";
            // 
            // lblDataCreazione
            // 
            this.lblDataCreazione.AutoSize = true;
            this.lblDataCreazione.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataCreazione.Location = new System.Drawing.Point(455, 12);
            this.lblDataCreazione.Name = "lblDataCreazione";
            this.lblDataCreazione.Size = new System.Drawing.Size(99, 20);
            this.lblDataCreazione.TabIndex = 161;
            this.lblDataCreazione.Text = "00/00/0000";
            // 
            // infoVendita1
            // 
            this.infoVendita1.Location = new System.Drawing.Point(380, 66);
            this.infoVendita1.Name = "infoVendita1";
            this.infoVendita1.Size = new System.Drawing.Size(360, 100);
            this.infoVendita1.TabIndex = 155;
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
            nominativo1.RiferimentoDisabilita = null;
            nominativo1.RiferimentoForzeOrdine = null;
            nominativo1.Stato = "";
            nominativo1.Telefono = "";
            nominativo1.Titolo = "";
            this.infoNominativo1.NominativoCliente = nominativo1;
            this.infoNominativo1.Size = new System.Drawing.Size(239, 100);
            this.infoNominativo1.TabIndex = 156;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(376, 12);
            this.label1.Margin = new System.Windows.Forms.Padding(5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 20);
            this.label1.TabIndex = 160;
            this.label1.Text = "Creata il:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAl
            // 
            this.lblAl.AutoSize = true;
            this.lblAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAl.Location = new System.Drawing.Point(199, 38);
            this.lblAl.Name = "lblAl";
            this.lblAl.Size = new System.Drawing.Size(99, 20);
            this.lblAl.TabIndex = 159;
            this.lblAl.Text = "00/00/0000";
            // 
            // lblDal
            // 
            this.lblDal.AutoSize = true;
            this.lblDal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDal.Location = new System.Drawing.Point(57, 38);
            this.lblDal.Name = "lblDal";
            this.lblDal.Size = new System.Drawing.Size(99, 20);
            this.lblDal.TabIndex = 158;
            this.lblDal.Text = "00/00/0000";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(164, 38);
            this.label5.Margin = new System.Windows.Forms.Padding(5);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(27, 20);
            this.label5.TabIndex = 154;
            this.label5.Text = "Al:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 38);
            this.label3.Margin = new System.Windows.Forms.Padding(5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 20);
            this.label3.TabIndex = 153;
            this.label3.Text = "Dal:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNumero
            // 
            this.lblNumero.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumero.Location = new System.Drawing.Point(12, 9);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(255, 23);
            this.lblNumero.TabIndex = 157;
            this.lblNumero.Text = "...";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.Red;
            this.btnCancel.Location = new System.Drawing.Point(12, 403);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(105, 39);
            this.btnCancel.TabIndex = 173;
            this.btnCancel.Text = "Annulla";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(37, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 20);
            this.label2.TabIndex = 170;
            this.label2.Text = "Al:";
            // 
            // dtaAl1
            // 
            this.dtaAl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaAl1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaAl1.Location = new System.Drawing.Point(37, 38);
            this.dtaAl1.Name = "dtaAl1";
            this.dtaAl1.Size = new System.Drawing.Size(126, 26);
            this.dtaAl1.TabIndex = 168;
            this.dtaAl1.ValueChanged += new System.EventHandler(this.dtaAl1_ValueChanged);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 7;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 122F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 123F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 114F));
            this.tableLayoutPanel1.Controls.Add(this.label10, 6, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblImporto1, 6, 1);
            this.tableLayoutPanel1.Controls.Add(this.cboImpianto1, 5, 1);
            this.tableLayoutPanel1.Controls.Add(this.label2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label9, 5, 0);
            this.tableLayoutPanel1.Controls.Add(this.cboFila1, 4, 1);
            this.tableLayoutPanel1.Controls.Add(this.dtaAl1, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label8, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.cboPacchetto1, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.label7, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.cboSettore1, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.label4, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.dtaAl2, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.cboSettore2, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.cboPacchetto2, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.cboFila2, 4, 2);
            this.tableLayoutPanel1.Controls.Add(this.cboImpianto2, 5, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblImporto2, 6, 2);
            this.tableLayoutPanel1.Controls.Add(this.dtaAl3, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.cboSettore3, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.cboPacchetto3, 3, 3);
            this.tableLayoutPanel1.Controls.Add(this.cboFila3, 4, 3);
            this.tableLayoutPanel1.Controls.Add(this.cboImpianto3, 5, 3);
            this.tableLayoutPanel1.Controls.Add(this.lblImporto3, 6, 3);
            this.tableLayoutPanel1.Controls.Add(this.btnDel2, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.btnDel3, 0, 3);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 221);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(735, 141);
            this.tableLayoutPanel1.TabIndex = 167;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(624, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(64, 20);
            this.label10.TabIndex = 9;
            this.label10.Text = "Importo";
            // 
            // lblImporto1
            // 
            this.lblImporto1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblImporto1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporto1.Location = new System.Drawing.Point(624, 35);
            this.lblImporto1.Name = "lblImporto1";
            this.lblImporto1.Size = new System.Drawing.Size(108, 35);
            this.lblImporto1.TabIndex = 10;
            this.lblImporto1.Text = "...";
            this.lblImporto1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cboImpianto1
            // 
            this.cboImpianto1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboImpianto1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboImpianto1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboImpianto1.FormattingEnabled = true;
            this.cboImpianto1.Location = new System.Drawing.Point(501, 38);
            this.cboImpianto1.Name = "cboImpianto1";
            this.cboImpianto1.Size = new System.Drawing.Size(117, 28);
            this.cboImpianto1.TabIndex = 8;
            this.cboImpianto1.SelectedIndexChanged += new System.EventHandler(this.cboImpianto1_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(501, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(50, 20);
            this.label9.TabIndex = 7;
            this.label9.Text = "Posto";
            // 
            // cboFila1
            // 
            this.cboFila1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboFila1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFila1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFila1.FormattingEnabled = true;
            this.cboFila1.Location = new System.Drawing.Point(401, 38);
            this.cboFila1.Name = "cboFila1";
            this.cboFila1.Size = new System.Drawing.Size(94, 28);
            this.cboFila1.TabIndex = 2;
            this.cboFila1.SelectedIndexChanged += new System.EventHandler(this.cboFila1_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(401, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(34, 20);
            this.label8.TabIndex = 6;
            this.label8.Text = "Fila";
            // 
            // cboPacchetto1
            // 
            this.cboPacchetto1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboPacchetto1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPacchetto1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPacchetto1.FormattingEnabled = true;
            this.cboPacchetto1.Location = new System.Drawing.Point(291, 38);
            this.cboPacchetto1.Name = "cboPacchetto1";
            this.cboPacchetto1.Size = new System.Drawing.Size(104, 28);
            this.cboPacchetto1.TabIndex = 0;
            this.cboPacchetto1.SelectedIndexChanged += new System.EventHandler(this.cboPacchetto1_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(291, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(64, 20);
            this.label7.TabIndex = 4;
            this.label7.Text = "Servizio";
            // 
            // cboSettore1
            // 
            this.cboSettore1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSettore1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSettore1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSettore1.FormattingEnabled = true;
            this.cboSettore1.Location = new System.Drawing.Point(169, 38);
            this.cboSettore1.Name = "cboSettore1";
            this.cboSettore1.Size = new System.Drawing.Size(116, 28);
            this.cboSettore1.TabIndex = 5;
            this.cboSettore1.SelectedIndexChanged += new System.EventHandler(this.cboSettore1_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(169, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 20);
            this.label4.TabIndex = 1;
            this.label4.Text = "Settore";
            // 
            // dtaAl2
            // 
            this.dtaAl2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaAl2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaAl2.Location = new System.Drawing.Point(37, 73);
            this.dtaAl2.Name = "dtaAl2";
            this.dtaAl2.Size = new System.Drawing.Size(126, 26);
            this.dtaAl2.TabIndex = 171;
            this.dtaAl2.ValueChanged += new System.EventHandler(this.dtaAl2_ValueChanged);
            // 
            // cboSettore2
            // 
            this.cboSettore2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSettore2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSettore2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSettore2.FormattingEnabled = true;
            this.cboSettore2.Location = new System.Drawing.Point(169, 73);
            this.cboSettore2.Name = "cboSettore2";
            this.cboSettore2.Size = new System.Drawing.Size(116, 28);
            this.cboSettore2.TabIndex = 172;
            this.cboSettore2.SelectedIndexChanged += new System.EventHandler(this.cboSettore2_SelectedIndexChanged);
            // 
            // cboPacchetto2
            // 
            this.cboPacchetto2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboPacchetto2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPacchetto2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPacchetto2.FormattingEnabled = true;
            this.cboPacchetto2.Location = new System.Drawing.Point(291, 73);
            this.cboPacchetto2.Name = "cboPacchetto2";
            this.cboPacchetto2.Size = new System.Drawing.Size(104, 28);
            this.cboPacchetto2.TabIndex = 173;
            this.cboPacchetto2.SelectedIndexChanged += new System.EventHandler(this.cboPacchetto2_SelectedIndexChanged);
            // 
            // cboFila2
            // 
            this.cboFila2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboFila2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFila2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFila2.FormattingEnabled = true;
            this.cboFila2.Location = new System.Drawing.Point(401, 73);
            this.cboFila2.Name = "cboFila2";
            this.cboFila2.Size = new System.Drawing.Size(94, 28);
            this.cboFila2.TabIndex = 174;
            this.cboFila2.SelectedIndexChanged += new System.EventHandler(this.cboFila2_SelectedIndexChanged);
            // 
            // cboImpianto2
            // 
            this.cboImpianto2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboImpianto2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboImpianto2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboImpianto2.FormattingEnabled = true;
            this.cboImpianto2.Location = new System.Drawing.Point(501, 73);
            this.cboImpianto2.Name = "cboImpianto2";
            this.cboImpianto2.Size = new System.Drawing.Size(117, 28);
            this.cboImpianto2.TabIndex = 175;
            this.cboImpianto2.SelectedIndexChanged += new System.EventHandler(this.cboImpianto2_SelectedIndexChanged);
            // 
            // lblImporto2
            // 
            this.lblImporto2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblImporto2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporto2.Location = new System.Drawing.Point(624, 70);
            this.lblImporto2.Name = "lblImporto2";
            this.lblImporto2.Size = new System.Drawing.Size(108, 35);
            this.lblImporto2.TabIndex = 176;
            this.lblImporto2.Text = "...";
            this.lblImporto2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtaAl3
            // 
            this.dtaAl3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaAl3.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaAl3.Location = new System.Drawing.Point(37, 108);
            this.dtaAl3.Name = "dtaAl3";
            this.dtaAl3.Size = new System.Drawing.Size(126, 26);
            this.dtaAl3.TabIndex = 177;
            this.dtaAl3.ValueChanged += new System.EventHandler(this.dtaAl3_ValueChanged);
            // 
            // cboSettore3
            // 
            this.cboSettore3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSettore3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSettore3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSettore3.FormattingEnabled = true;
            this.cboSettore3.Location = new System.Drawing.Point(169, 108);
            this.cboSettore3.Name = "cboSettore3";
            this.cboSettore3.Size = new System.Drawing.Size(116, 28);
            this.cboSettore3.TabIndex = 178;
            this.cboSettore3.SelectedIndexChanged += new System.EventHandler(this.cboSettore3_SelectedIndexChanged);
            // 
            // cboPacchetto3
            // 
            this.cboPacchetto3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboPacchetto3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPacchetto3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPacchetto3.FormattingEnabled = true;
            this.cboPacchetto3.Location = new System.Drawing.Point(291, 108);
            this.cboPacchetto3.Name = "cboPacchetto3";
            this.cboPacchetto3.Size = new System.Drawing.Size(104, 28);
            this.cboPacchetto3.TabIndex = 179;
            this.cboPacchetto3.SelectedIndexChanged += new System.EventHandler(this.cboPacchetto3_SelectedIndexChanged);
            // 
            // cboFila3
            // 
            this.cboFila3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboFila3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFila3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFila3.FormattingEnabled = true;
            this.cboFila3.Location = new System.Drawing.Point(401, 108);
            this.cboFila3.Name = "cboFila3";
            this.cboFila3.Size = new System.Drawing.Size(94, 28);
            this.cboFila3.TabIndex = 180;
            this.cboFila3.SelectedIndexChanged += new System.EventHandler(this.cboFila3_SelectedIndexChanged);
            // 
            // cboImpianto3
            // 
            this.cboImpianto3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboImpianto3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboImpianto3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboImpianto3.FormattingEnabled = true;
            this.cboImpianto3.Location = new System.Drawing.Point(501, 108);
            this.cboImpianto3.Name = "cboImpianto3";
            this.cboImpianto3.Size = new System.Drawing.Size(117, 28);
            this.cboImpianto3.TabIndex = 181;
            this.cboImpianto3.SelectedIndexChanged += new System.EventHandler(this.cboImpianto3_SelectedIndexChanged);
            // 
            // lblImporto3
            // 
            this.lblImporto3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblImporto3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporto3.Location = new System.Drawing.Point(624, 105);
            this.lblImporto3.Name = "lblImporto3";
            this.lblImporto3.Size = new System.Drawing.Size(108, 36);
            this.lblImporto3.TabIndex = 182;
            this.lblImporto3.Text = "...";
            this.lblImporto3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnDel2
            // 
            this.btnDel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDel2.AutoSize = true;
            this.btnDel2.Location = new System.Drawing.Point(3, 73);
            this.btnDel2.Name = "btnDel2";
            this.btnDel2.Size = new System.Drawing.Size(28, 29);
            this.btnDel2.TabIndex = 183;
            this.btnDel2.Text = "+";
            this.btnDel2.UseVisualStyleBackColor = true;
            this.btnDel2.Click += new System.EventHandler(this.btnDel2_Click);
            // 
            // btnDel3
            // 
            this.btnDel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDel3.Location = new System.Drawing.Point(3, 108);
            this.btnDel3.Name = "btnDel3";
            this.btnDel3.Size = new System.Drawing.Size(28, 30);
            this.btnDel3.TabIndex = 184;
            this.btnDel3.Text = "+";
            this.btnDel3.UseVisualStyleBackColor = true;
            this.btnDel3.Click += new System.EventHandler(this.btnDel3_Click);
            // 
            // label28
            // 
            this.label28.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(409, 368);
            this.label28.Margin = new System.Windows.Forms.Padding(3);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(184, 24);
            this.label28.TabIndex = 176;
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
            this.numIncasso.Location = new System.Drawing.Point(599, 368);
            this.numIncasso.Maximum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.numIncasso.Minimum = new decimal(new int[] {
            5000,
            0,
            0,
            -2147483648});
            this.numIncasso.Name = "numIncasso";
            this.numIncasso.Size = new System.Drawing.Size(148, 29);
            this.numIncasso.TabIndex = 174;
            this.numIncasso.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnIncasso
            // 
            this.btnIncasso.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIncasso.Location = new System.Drawing.Point(599, 403);
            this.btnIncasso.Name = "btnIncasso";
            this.btnIncasso.Size = new System.Drawing.Size(148, 41);
            this.btnIncasso.TabIndex = 177;
            this.btnIncasso.Text = "Incasso Contanti";
            this.btnIncasso.UseVisualStyleBackColor = true;
            this.btnIncasso.Click += new System.EventHandler(this.btnIncasso_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(446, 403);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(147, 41);
            this.button1.TabIndex = 175;
            this.button1.Text = "Altre modalità incasso";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cboSconti
            // 
            this.cboSconti.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSconti.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSconti.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSconti.FormattingEnabled = true;
            this.cboSconti.Location = new System.Drawing.Point(313, 406);
            this.cboSconti.Name = "cboSconti";
            this.cboSconti.Size = new System.Drawing.Size(87, 32);
            this.cboSconti.TabIndex = 178;
            this.cboSconti.SelectedIndexChanged += new System.EventHandler(this.cboSconti_SelectedIndexChanged);
            // 
            // label21
            // 
            this.label21.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(238, 409);
            this.label21.Margin = new System.Windows.Forms.Padding(3);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(69, 24);
            this.label21.TabIndex = 179;
            this.label21.Text = "Sconto";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Proroga
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(759, 456);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.cboSconti);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.numIncasso);
            this.Controls.Add(this.btnIncasso);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.txtNote);
            this.Controls.Add(this.lblCreatore);
            this.Controls.Add(this.lblChiusaIl);
            this.Controls.Add(this.lblChiusa);
            this.Controls.Add(this.lblGiorni);
            this.Controls.Add(this.lblDataCreazione);
            this.Controls.Add(this.infoVendita1);
            this.Controls.Add(this.infoNominativo1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblAl);
            this.Controls.Add(this.lblDal);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblNumero);
            this.Name = "Proroga";
            this.Text = "Proroga";
            this.Load += new System.EventHandler(this.Proroga_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numIncasso)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Label lblCreatore;
        private System.Windows.Forms.Label lblChiusaIl;
        private System.Windows.Forms.Label lblChiusa;
        private System.Windows.Forms.Label lblGiorni;
        private System.Windows.Forms.Label lblDataCreazione;
        private ImportiVendita infoVendita1;
        private InfoNominativo infoNominativo1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblAl;
        private System.Windows.Forms.Label lblDal;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtaAl1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblImporto1;
        private System.Windows.Forms.ComboBox cboImpianto1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cboFila1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cboPacchetto1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cboSettore1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtaAl2;
        private System.Windows.Forms.ComboBox cboSettore2;
        private System.Windows.Forms.ComboBox cboPacchetto2;
        private System.Windows.Forms.ComboBox cboFila2;
        private System.Windows.Forms.ComboBox cboImpianto2;
        private System.Windows.Forms.Label lblImporto2;
        private System.Windows.Forms.DateTimePicker dtaAl3;
        private System.Windows.Forms.ComboBox cboSettore3;
        private System.Windows.Forms.ComboBox cboPacchetto3;
        private System.Windows.Forms.ComboBox cboFila3;
        private System.Windows.Forms.ComboBox cboImpianto3;
        private System.Windows.Forms.Label lblImporto3;
        private System.Windows.Forms.Button btnDel2;
        private System.Windows.Forms.Button btnDel3;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.NumericUpDown numIncasso;
        private System.Windows.Forms.Button btnIncasso;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cboSconti;
        private System.Windows.Forms.Label label21;
    }
}