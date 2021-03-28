using Cassa;

namespace Cassa.FormsProgramma.Lsg
{
    partial class CambioPosto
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
            this.btnConferma = new System.Windows.Forms.Button();
            this.cboBuoni = new System.Windows.Forms.ComboBox();
            this.cboSconti = new System.Windows.Forms.ComboBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTariffa = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.numIncasso = new System.Windows.Forms.NumericUpDown();
            this.lblSconto = new System.Windows.Forms.Label();
            this.btnAnticipo = new System.Windows.Forms.Button();
            this.dtaAl = new System.Windows.Forms.DateTimePicker();
            this.dtaDal = new System.Windows.Forms.DateTimePicker();
            this.btnSaldo = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnAzzeraIncasso = new System.Windows.Forms.Button();
            this.tblIncassi = new System.Windows.Forms.TableLayoutPanel();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.tblImporti = new System.Windows.Forms.TableLayoutPanel();
            this.tblNominativo = new System.Windows.Forms.TableLayoutPanel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.chkStagionale = new System.Windows.Forms.CheckBox();
            this.chkPomeridiano = new System.Windows.Forms.CheckBox();
            this.lblGiorni = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.dataRepeater1 = new Microsoft.VisualBasic.PowerPacks.DataRepeater();
            this.tblProspetto = new System.Windows.Forms.TableLayoutPanel();
            this.infoDettaglio = new Cassa.InfoDettaglioOccupazione();
            this.infoNominativo1 = new Cassa.InfoNominativo();
            ((System.ComponentModel.ISupportInitialize)(this.numIncasso)).BeginInit();
            this.tblIncassi.SuspendLayout();
            this.tblImporti.SuspendLayout();
            this.tblNominativo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.dataRepeater1.ItemTemplate.SuspendLayout();
            this.dataRepeater1.SuspendLayout();
            this.tblProspetto.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnConferma
            // 
            this.btnConferma.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConferma.Location = new System.Drawing.Point(295, 82);
            this.btnConferma.Name = "btnConferma";
            this.btnConferma.Size = new System.Drawing.Size(141, 34);
            this.btnConferma.TabIndex = 5;
            this.btnConferma.Text = "Conferma";
            this.btnConferma.UseVisualStyleBackColor = true;
            this.btnConferma.Click += new System.EventHandler(this.BtnConfermaClick);
            // 
            // cboBuoni
            // 
            this.cboBuoni.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboBuoni.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBuoni.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBuoni.FormattingEnabled = true;
            this.cboBuoni.Location = new System.Drawing.Point(103, 62);
            this.cboBuoni.Name = "cboBuoni";
            this.cboBuoni.Size = new System.Drawing.Size(132, 32);
            this.cboBuoni.TabIndex = 2;
            this.cboBuoni.Visible = false;
            this.cboBuoni.SelectedIndexChanged += new System.EventHandler(this.CboBuoniSelectedIndexChanged);
            // 
            // cboSconti
            // 
            this.cboSconti.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSconti.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSconti.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSconti.FormattingEnabled = true;
            this.cboSconti.Location = new System.Drawing.Point(241, 62);
            this.cboSconti.Name = "cboSconti";
            this.cboSconti.Size = new System.Drawing.Size(65, 32);
            this.cboSconti.TabIndex = 3;
            this.cboSconti.SelectedIndexChanged += new System.EventHandler(this.CboScontiSelectedIndexChanged);
            // 
            // label20
            // 
            this.label20.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(103, 3);
            this.label20.Margin = new System.Windows.Forms.Padding(3);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(132, 53);
            this.label20.TabIndex = 55;
            this.label20.Text = "Buoni disponibili";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label20.Visible = false;
            // 
            // label21
            // 
            this.label21.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(241, 3);
            this.label21.Margin = new System.Windows.Forms.Padding(3);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(65, 53);
            this.label21.TabIndex = 56;
            this.label21.Text = "Sconto";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 3);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 53);
            this.label2.TabIndex = 58;
            this.label2.Text = "Importo";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTariffa
            // 
            this.lblTariffa.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTariffa.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTariffa.Location = new System.Drawing.Point(3, 62);
            this.lblTariffa.Margin = new System.Windows.Forms.Padding(3);
            this.lblTariffa.Name = "lblTariffa";
            this.lblTariffa.Size = new System.Drawing.Size(94, 32);
            this.lblTariffa.TabIndex = 61;
            this.lblTariffa.Text = "Tariffa";
            this.lblTariffa.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTariffa.DoubleClick += new System.EventHandler(this.LblTariffaDoubleClick);
            // 
            // label28
            // 
            this.label28.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label28.AutoSize = true;
            this.tblIncassi.SetColumnSpan(this.label28, 2);
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(3, 47);
            this.label28.Margin = new System.Windows.Forms.Padding(3);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(286, 29);
            this.label28.TabIndex = 105;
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
            this.numIncasso.Location = new System.Drawing.Point(295, 47);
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
            this.numIncasso.Size = new System.Drawing.Size(141, 29);
            this.numIncasso.TabIndex = 4;
            this.numIncasso.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblSconto
            // 
            this.lblSconto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSconto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSconto.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSconto.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblSconto.Location = new System.Drawing.Point(312, 62);
            this.lblSconto.Margin = new System.Windows.Forms.Padding(3);
            this.lblSconto.Name = "lblSconto";
            this.lblSconto.Size = new System.Drawing.Size(124, 32);
            this.lblSconto.TabIndex = 107;
            this.lblSconto.Text = "...";
            this.lblSconto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnAnticipo
            // 
            this.btnAnticipo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAnticipo.Location = new System.Drawing.Point(149, 3);
            this.btnAnticipo.Name = "btnAnticipo";
            this.btnAnticipo.Size = new System.Drawing.Size(140, 38);
            this.btnAnticipo.TabIndex = 1;
            this.btnAnticipo.Text = "Caparra";
            this.btnAnticipo.UseVisualStyleBackColor = true;
            this.btnAnticipo.Visible = false;
            this.btnAnticipo.Click += new System.EventHandler(this.BtnAnticipoClick);
            // 
            // dtaAl
            // 
            this.dtaAl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtaAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaAl.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaAl.Location = new System.Drawing.Point(125, 0);
            this.dtaAl.Name = "dtaAl";
            this.dtaAl.Size = new System.Drawing.Size(112, 22);
            this.dtaAl.TabIndex = 110;
            this.dtaAl.Value = new System.DateTime(2014, 12, 15, 0, 0, 0, 0);
            // 
            // dtaDal
            // 
            this.dtaDal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaDal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaDal.Location = new System.Drawing.Point(7, 0);
            this.dtaDal.Name = "dtaDal";
            this.dtaDal.Size = new System.Drawing.Size(112, 22);
            this.dtaDal.TabIndex = 109;
            this.dtaDal.Value = new System.DateTime(2014, 12, 15, 0, 0, 0, 0);
            // 
            // btnSaldo
            // 
            this.btnSaldo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaldo.Location = new System.Drawing.Point(295, 3);
            this.btnSaldo.Name = "btnSaldo";
            this.btnSaldo.Size = new System.Drawing.Size(141, 38);
            this.btnSaldo.TabIndex = 2;
            this.btnSaldo.Text = "Saldo";
            this.btnSaldo.UseVisualStyleBackColor = true;
            this.btnSaldo.Click += new System.EventHandler(this.BtnSaldoClick);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(3, 460);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(142, 46);
            this.button1.TabIndex = 128;
            this.button1.Text = "Effettua cambio";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnAzzeraIncasso
            // 
            this.btnAzzeraIncasso.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAzzeraIncasso.Location = new System.Drawing.Point(3, 3);
            this.btnAzzeraIncasso.Name = "btnAzzeraIncasso";
            this.btnAzzeraIncasso.Size = new System.Drawing.Size(140, 38);
            this.btnAzzeraIncasso.TabIndex = 0;
            this.btnAzzeraIncasso.Text = "Senza incasso";
            this.btnAzzeraIncasso.UseVisualStyleBackColor = true;
            this.btnAzzeraIncasso.Visible = false;
            this.btnAzzeraIncasso.Click += new System.EventHandler(this.BtnAzzeraIncassoClick);
            // 
            // tblIncassi
            // 
            this.tblIncassi.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tblIncassi.ColumnCount = 3;
            this.tblIncassi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tblIncassi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tblIncassi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tblIncassi.Controls.Add(this.btnAzzeraIncasso, 0, 0);
            this.tblIncassi.Controls.Add(this.btnAnticipo, 1, 0);
            this.tblIncassi.Controls.Add(this.btnSaldo, 2, 0);
            this.tblIncassi.Controls.Add(this.btnConferma, 2, 2);
            this.tblIncassi.Controls.Add(this.label28, 0, 1);
            this.tblIncassi.Controls.Add(this.numIncasso, 2, 1);
            this.tblIncassi.Location = new System.Drawing.Point(3, 419);
            this.tblIncassi.Name = "tblIncassi";
            this.tblIncassi.RowCount = 3;
            this.tblIncassi.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblIncassi.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblIncassi.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblIncassi.Size = new System.Drawing.Size(439, 119);
            this.tblIncassi.TabIndex = 120;
            // 
            // txtNote
            // 
            this.txtNote.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNote.Location = new System.Drawing.Point(302, 3);
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(134, 301);
            this.txtNote.TabIndex = 1;
            // 
            // tblImporti
            // 
            this.tblImporti.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tblImporti.ColumnCount = 4;
            this.tblImporti.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tblImporti.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65.85366F));
            this.tblImporti.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34.14634F));
            this.tblImporti.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 129F));
            this.tblImporti.Controls.Add(this.label21, 2, 0);
            this.tblImporti.Controls.Add(this.label20, 1, 0);
            this.tblImporti.Controls.Add(this.label2, 0, 0);
            this.tblImporti.Controls.Add(this.lblTariffa, 0, 1);
            this.tblImporti.Controls.Add(this.cboBuoni, 1, 1);
            this.tblImporti.Controls.Add(this.cboSconti, 2, 1);
            this.tblImporti.Controls.Add(this.lblSconto, 3, 1);
            this.tblImporti.Location = new System.Drawing.Point(3, 316);
            this.tblImporti.Name = "tblImporti";
            this.tblImporti.RowCount = 2;
            this.tblImporti.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblImporti.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblImporti.Size = new System.Drawing.Size(439, 97);
            this.tblImporti.TabIndex = 124;
            // 
            // tblNominativo
            // 
            this.tblNominativo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tblNominativo.ColumnCount = 2;
            this.tblNominativo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68.19172F));
            this.tblNominativo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31.80828F));
            this.tblNominativo.Controls.Add(this.txtNote, 1, 0);
            this.tblNominativo.Controls.Add(this.infoNominativo1, 0, 0);
            this.tblNominativo.Location = new System.Drawing.Point(3, 3);
            this.tblNominativo.Name = "tblNominativo";
            this.tblNominativo.RowCount = 1;
            this.tblNominativo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblNominativo.Size = new System.Drawing.Size(439, 307);
            this.tblNominativo.TabIndex = 125;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(12, 12);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.chkStagionale);
            this.splitContainer1.Panel1.Controls.Add(this.button1);
            this.splitContainer1.Panel1.Controls.Add(this.chkPomeridiano);
            this.splitContainer1.Panel1.Controls.Add(this.lblGiorni);
            this.splitContainer1.Panel1.Controls.Add(this.lblID);
            this.splitContainer1.Panel1.Controls.Add(this.dataRepeater1);
            this.splitContainer1.Panel1.Controls.Add(this.dtaAl);
            this.splitContainer1.Panel1.Controls.Add(this.dtaDal);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tblProspetto);
            this.splitContainer1.Size = new System.Drawing.Size(883, 547);
            this.splitContainer1.SplitterDistance = 428;
            this.splitContainer1.TabIndex = 126;
            // 
            // chkStagionale
            // 
            this.chkStagionale.AutoSize = true;
            this.chkStagionale.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkStagionale.Location = new System.Drawing.Point(211, 517);
            this.chkStagionale.Name = "chkStagionale";
            this.chkStagionale.Size = new System.Drawing.Size(168, 24);
            this.chkStagionale.TabIndex = 141;
            this.chkStagionale.Text = "Tariffa stagionale";
            this.chkStagionale.UseVisualStyleBackColor = true;
            this.chkStagionale.CheckedChanged += new System.EventHandler(this.chkStagionale_CheckedChanged_1);
            // 
            // chkPomeridiano
            // 
            this.chkPomeridiano.AutoSize = true;
            this.chkPomeridiano.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkPomeridiano.Location = new System.Drawing.Point(7, 517);
            this.chkPomeridiano.Name = "chkPomeridiano";
            this.chkPomeridiano.Size = new System.Drawing.Size(183, 24);
            this.chkPomeridiano.TabIndex = 139;
            this.chkPomeridiano.Text = "Tariffa pomeridiana";
            this.chkPomeridiano.UseVisualStyleBackColor = true;
            this.chkPomeridiano.Visible = false;
            this.chkPomeridiano.CheckedChanged += new System.EventHandler(this.chkPomeridiano_CheckedChanged);
            // 
            // lblGiorni
            // 
            this.lblGiorni.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGiorni.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiorni.Location = new System.Drawing.Point(243, 3);
            this.lblGiorni.Name = "lblGiorni";
            this.lblGiorni.Size = new System.Drawing.Size(77, 18);
            this.lblGiorni.TabIndex = 137;
            this.lblGiorni.Text = "...";
            this.lblGiorni.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblID
            // 
            this.lblID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.Location = new System.Drawing.Point(326, 4);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(99, 18);
            this.lblID.TabIndex = 136;
            this.lblID.Text = "...";
            this.lblID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.dataRepeater1.ItemTemplate.AutoSize = true;
            this.dataRepeater1.ItemTemplate.Controls.Add(this.infoDettaglio);
            this.dataRepeater1.ItemTemplate.Size = new System.Drawing.Size(414, 47);
            this.dataRepeater1.Location = new System.Drawing.Point(3, 32);
            this.dataRepeater1.Name = "dataRepeater1";
            this.dataRepeater1.Size = new System.Drawing.Size(422, 422);
            this.dataRepeater1.TabIndex = 127;
            this.dataRepeater1.Text = "dataRepeater1";
            this.dataRepeater1.DrawItem += new Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventHandler(this.DataRepeater1DrawItem);
            // 
            // tblProspetto
            // 
            this.tblProspetto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tblProspetto.ColumnCount = 1;
            this.tblProspetto.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblProspetto.Controls.Add(this.tblIncassi, 0, 2);
            this.tblProspetto.Controls.Add(this.tblNominativo, 0, 0);
            this.tblProspetto.Controls.Add(this.tblImporti, 0, 1);
            this.tblProspetto.Location = new System.Drawing.Point(3, 3);
            this.tblProspetto.Name = "tblProspetto";
            this.tblProspetto.RowCount = 3;
            this.tblProspetto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblProspetto.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblProspetto.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblProspetto.Size = new System.Drawing.Size(445, 541);
            this.tblProspetto.TabIndex = 127;
            // 
            // infoDettaglio
            // 
            this.infoDettaglio.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.infoDettaglio.CanEdit = false;
            this.infoDettaglio.Dettaglio = null;
            this.infoDettaglio.Location = new System.Drawing.Point(-2, -1);
            this.infoDettaglio.Name = "infoDettaglio";
            this.infoDettaglio.Size = new System.Drawing.Size(361, 41);
            this.infoDettaglio.TabIndex = 0;
            // 
            // infoNominativo1
            // 
            this.infoNominativo1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.infoNominativo1.Location = new System.Drawing.Point(3, 3);
            this.infoNominativo1.Name = "infoNominativo1";
            this.infoNominativo1.NominativoCliente = null;
            this.infoNominativo1.Size = new System.Drawing.Size(293, 301);
            this.infoNominativo1.TabIndex = 123;
            // 
            // CambioPosto
            // 
            this.AcceptButton = this.btnConferma;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(915, 571);
            this.Controls.Add(this.splitContainer1);
            this.Name = "CambioPosto";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vendita";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.VenditaStandard_FormClosing);
            this.Load += new System.EventHandler(this.Vendita_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numIncasso)).EndInit();
            this.tblIncassi.ResumeLayout(false);
            this.tblIncassi.PerformLayout();
            this.tblImporti.ResumeLayout(false);
            this.tblImporti.PerformLayout();
            this.tblNominativo.ResumeLayout(false);
            this.tblNominativo.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.dataRepeater1.ItemTemplate.ResumeLayout(false);
            this.dataRepeater1.ResumeLayout(false);
            this.dataRepeater1.PerformLayout();
            this.tblProspetto.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnConferma;
        private System.Windows.Forms.ComboBox cboBuoni;
        private System.Windows.Forms.ComboBox cboSconti;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTariffa;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.NumericUpDown numIncasso;
        private System.Windows.Forms.Label lblSconto;
        private System.Windows.Forms.Button btnAnticipo;
        private System.Windows.Forms.DateTimePicker dtaAl;
        private System.Windows.Forms.DateTimePicker dtaDal;
        private System.Windows.Forms.Button btnSaldo;
        private System.Windows.Forms.Button btnAzzeraIncasso;
        private System.Windows.Forms.TableLayoutPanel tblIncassi;
        private System.Windows.Forms.TextBox txtNote;
        private InfoNominativo infoNominativo1;
        private System.Windows.Forms.TableLayoutPanel tblImporti;
        private System.Windows.Forms.TableLayoutPanel tblNominativo;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TableLayoutPanel tblProspetto;
        private Microsoft.VisualBasic.PowerPacks.DataRepeater dataRepeater1;
        private InfoDettaglioOccupazione infoDettaglio;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblGiorni;
        private System.Windows.Forms.CheckBox chkPomeridiano;
        private System.Windows.Forms.CheckBox chkStagionale;
    }
}