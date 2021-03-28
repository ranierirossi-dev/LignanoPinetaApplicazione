namespace Cassa.FormsProgramma
{
    partial class VenditaStandardCopy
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
            this.lblS = new System.Windows.Forms.Label();
            this.lblL = new System.Windows.Forms.Label();
            this.cboBuoni = new System.Windows.Forms.ComboBox();
            this.cboSconti = new System.Windows.Forms.ComboBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.lblTariffaPiena = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTariffa = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.numIncasso = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.lblRimane = new System.Windows.Forms.Label();
            this.btnAnticipo = new System.Windows.Forms.Button();
            this.dtaAl = new System.Windows.Forms.DateTimePicker();
            this.dtaDal = new System.Windows.Forms.DateTimePicker();
            this.btnSaldo = new System.Windows.Forms.Button();
            this.tableSupplementi = new System.Windows.Forms.TableLayoutPanel();
            this.lblCancellaUltimoServizio = new System.Windows.Forms.Label();
            this.btnAzzeraIncasso = new System.Windows.Forms.Button();
            this.tblIncassi = new System.Windows.Forms.TableLayoutPanel();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.tblImporti = new System.Windows.Forms.TableLayoutPanel();
            this.tblNominativo = new System.Windows.Forms.TableLayoutPanel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.button4 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.dataRepeater1 = new Microsoft.VisualBasic.PowerPacks.DataRepeater();
            this.lblRichiamoStagionali = new System.Windows.Forms.Label();
            this.tblProspetto = new System.Windows.Forms.TableLayoutPanel();
            this.infoDettaglio = new Cassa.InfoDettaglioOccupazione();
            this.infoNominativo1 = new Cassa.InfoNominativo();
            ((System.ComponentModel.ISupportInitialize)(this.numIncasso)).BeginInit();
            this.tableSupplementi.SuspendLayout();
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
            // lblS
            // 
            this.lblS.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblS.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblS.Location = new System.Drawing.Point(172, 3);
            this.lblS.Margin = new System.Windows.Forms.Padding(3);
            this.lblS.Name = "lblS";
            this.lblS.Size = new System.Drawing.Size(63, 49);
            this.lblS.TabIndex = 52;
            this.lblS.Text = "+ S";
            this.lblS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblS.MouseClick += new System.Windows.Forms.MouseEventHandler(this.LblSMouseClick);
            // 
            // lblL
            // 
            this.lblL.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblL.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblL.Location = new System.Drawing.Point(3, 3);
            this.lblL.Margin = new System.Windows.Forms.Padding(3);
            this.lblL.Name = "lblL";
            this.lblL.Size = new System.Drawing.Size(57, 49);
            this.lblL.TabIndex = 50;
            this.lblL.Text = "+ L";
            this.lblL.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblL.Click += new System.EventHandler(this.lblL_Click);
            this.lblL.MouseClick += new System.Windows.Forms.MouseEventHandler(this.LblLMouseClick);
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
            this.cboBuoni.Size = new System.Drawing.Size(104, 32);
            this.cboBuoni.TabIndex = 2;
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
            this.cboSconti.Location = new System.Drawing.Point(213, 62);
            this.cboSconti.Name = "cboSconti";
            this.cboSconti.Size = new System.Drawing.Size(95, 32);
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
            this.label20.Size = new System.Drawing.Size(104, 53);
            this.label20.TabIndex = 55;
            this.label20.Text = "Buoni disponibili";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label21
            // 
            this.label21.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(213, 3);
            this.label21.Margin = new System.Windows.Forms.Padding(3);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(95, 53);
            this.label21.TabIndex = 56;
            this.label21.Text = "Sconto";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTariffaPiena
            // 
            this.lblTariffaPiena.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTariffaPiena.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTariffaPiena.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTariffaPiena.Location = new System.Drawing.Point(3, 411);
            this.lblTariffaPiena.Margin = new System.Windows.Forms.Padding(3);
            this.lblTariffaPiena.Name = "lblTariffaPiena";
            this.lblTariffaPiena.Size = new System.Drawing.Size(422, 69);
            this.lblTariffaPiena.TabIndex = 57;
            this.lblTariffaPiena.Text = "Tariffa a mezza giornata, clicca qui per forzare la tariffa intera";
            this.lblTariffaPiena.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTariffaPiena.Click += new System.EventHandler(this.LblTariffaPienaClick);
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
            this.label2.Text = "Tariffa";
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
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(314, 3);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(122, 53);
            this.label5.TabIndex = 106;
            this.label5.Text = "da pagare:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRimane
            // 
            this.lblRimane.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRimane.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRimane.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRimane.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblRimane.Location = new System.Drawing.Point(314, 62);
            this.lblRimane.Margin = new System.Windows.Forms.Padding(3);
            this.lblRimane.Name = "lblRimane";
            this.lblRimane.Size = new System.Drawing.Size(122, 32);
            this.lblRimane.TabIndex = 107;
            this.lblRimane.Text = "100,00";
            this.lblRimane.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.btnAnticipo.Text = "Anticipo 20%";
            this.btnAnticipo.UseVisualStyleBackColor = true;
            this.btnAnticipo.Click += new System.EventHandler(this.BtnAnticipoClick);
            // 
            // dtaAl
            // 
            this.dtaAl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtaAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaAl.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaAl.Location = new System.Drawing.Point(241, 3);
            this.dtaAl.Name = "dtaAl";
            this.dtaAl.Size = new System.Drawing.Size(123, 26);
            this.dtaAl.TabIndex = 110;
            this.dtaAl.Value = new System.DateTime(2014, 12, 15, 0, 0, 0, 0);
            // 
            // dtaDal
            // 
            this.dtaDal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaDal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaDal.Location = new System.Drawing.Point(41, 3);
            this.dtaDal.Name = "dtaDal";
            this.dtaDal.Size = new System.Drawing.Size(122, 26);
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
            // tableSupplementi
            // 
            this.tableSupplementi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableSupplementi.ColumnCount = 3;
            this.tableSupplementi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26.47059F));
            this.tableSupplementi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44.95798F));
            this.tableSupplementi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28.57143F));
            this.tableSupplementi.Controls.Add(this.lblL, 0, 0);
            this.tableSupplementi.Controls.Add(this.lblS, 2, 0);
            this.tableSupplementi.Controls.Add(this.lblCancellaUltimoServizio, 1, 0);
            this.tableSupplementi.Location = new System.Drawing.Point(187, 350);
            this.tableSupplementi.Name = "tableSupplementi";
            this.tableSupplementi.RowCount = 1;
            this.tableSupplementi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableSupplementi.Size = new System.Drawing.Size(238, 55);
            this.tableSupplementi.TabIndex = 124;
            // 
            // lblCancellaUltimoServizio
            // 
            this.lblCancellaUltimoServizio.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCancellaUltimoServizio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCancellaUltimoServizio.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCancellaUltimoServizio.Location = new System.Drawing.Point(66, 3);
            this.lblCancellaUltimoServizio.Margin = new System.Windows.Forms.Padding(3);
            this.lblCancellaUltimoServizio.Name = "lblCancellaUltimoServizio";
            this.lblCancellaUltimoServizio.Size = new System.Drawing.Size(100, 49);
            this.lblCancellaUltimoServizio.TabIndex = 58;
            this.lblCancellaUltimoServizio.Text = "Cancella";
            this.lblCancellaUltimoServizio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCancellaUltimoServizio.Click += new System.EventHandler(this.LblCancellaUltimoServizioClick);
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
            this.tblImporti.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52.31317F));
            this.tblImporti.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 47.68683F));
            this.tblImporti.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 127F));
            this.tblImporti.Controls.Add(this.label5, 3, 0);
            this.tblImporti.Controls.Add(this.label21, 2, 0);
            this.tblImporti.Controls.Add(this.label20, 1, 0);
            this.tblImporti.Controls.Add(this.label2, 0, 0);
            this.tblImporti.Controls.Add(this.lblTariffa, 0, 1);
            this.tblImporti.Controls.Add(this.cboBuoni, 1, 1);
            this.tblImporti.Controls.Add(this.cboSconti, 2, 1);
            this.tblImporti.Controls.Add(this.lblRimane, 3, 1);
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
            this.splitContainer1.Panel1.Controls.Add(this.button4);
            this.splitContainer1.Panel1.Controls.Add(this.button1);
            this.splitContainer1.Panel1.Controls.Add(this.dataRepeater1);
            this.splitContainer1.Panel1.Controls.Add(this.dtaAl);
            this.splitContainer1.Panel1.Controls.Add(this.lblRichiamoStagionali);
            this.splitContainer1.Panel1.Controls.Add(this.dtaDal);
            this.splitContainer1.Panel1.Controls.Add(this.tableSupplementi);
            this.splitContainer1.Panel1.Controls.Add(this.lblTariffaPiena);
            this.splitContainer1.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.SplitContainer1Panel1Paint);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tblProspetto);
            this.splitContainer1.Size = new System.Drawing.Size(883, 547);
            this.splitContainer1.SplitterDistance = 428;
            this.splitContainer1.TabIndex = 126;
            // 
            // button4
            // 
            this.button4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button4.Location = new System.Drawing.Point(103, 350);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(81, 55);
            this.button4.TabIndex = 131;
            this.button4.Text = "Cancella frazionamento";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button1.Location = new System.Drawing.Point(4, 350);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(93, 55);
            this.button1.TabIndex = 128;
            this.button1.Text = "Aggiungi frazionamento";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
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
            this.dataRepeater1.Location = new System.Drawing.Point(3, 35);
            this.dataRepeater1.Name = "dataRepeater1";
            this.dataRepeater1.Size = new System.Drawing.Size(422, 312);
            this.dataRepeater1.TabIndex = 127;
            this.dataRepeater1.Text = "dataRepeater1";
            this.dataRepeater1.DrawItem += new Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventHandler(this.DataRepeater1DrawItem);
            // 
            // lblRichiamoStagionali
            // 
            this.lblRichiamoStagionali.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRichiamoStagionali.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRichiamoStagionali.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRichiamoStagionali.Location = new System.Drawing.Point(3, 486);
            this.lblRichiamoStagionali.Margin = new System.Windows.Forms.Padding(3);
            this.lblRichiamoStagionali.Name = "lblRichiamoStagionali";
            this.lblRichiamoStagionali.Size = new System.Drawing.Size(422, 58);
            this.lblRichiamoStagionali.TabIndex = 126;
            this.lblRichiamoStagionali.Text = "Richiamo tariffa stagionale";
            this.lblRichiamoStagionali.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRichiamoStagionali.Click += new System.EventHandler(this.LblRichiamoStagionaliClick);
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
            this.infoDettaglio.Dettaglio = null;
            this.infoDettaglio.Location = new System.Drawing.Point(-2, -1);
            this.infoDettaglio.Name = "infoDettaglio";
            this.infoDettaglio.Size = new System.Drawing.Size(405, 41);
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
            // VenditaStandardCopy
            // 
            this.AcceptButton = this.btnConferma;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(915, 571);
            this.Controls.Add(this.splitContainer1);
            this.Name = "VenditaStandardCopy";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vendita";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.VenditaStandard_FormClosing);
            this.Load += new System.EventHandler(this.Vendita_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numIncasso)).EndInit();
            this.tableSupplementi.ResumeLayout(false);
            this.tblIncassi.ResumeLayout(false);
            this.tblIncassi.PerformLayout();
            this.tblImporti.ResumeLayout(false);
            this.tblImporti.PerformLayout();
            this.tblNominativo.ResumeLayout(false);
            this.tblNominativo.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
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
        private System.Windows.Forms.Label lblS;
        private System.Windows.Forms.Label lblL;
        private System.Windows.Forms.ComboBox cboBuoni;
        private System.Windows.Forms.ComboBox cboSconti;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label lblTariffaPiena;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTariffa;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.NumericUpDown numIncasso;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblRimane;
        private System.Windows.Forms.Button btnAnticipo;
        private System.Windows.Forms.DateTimePicker dtaAl;
        private System.Windows.Forms.DateTimePicker dtaDal;
        private System.Windows.Forms.Button btnSaldo;
        private System.Windows.Forms.Button btnAzzeraIncasso;
        private System.Windows.Forms.TableLayoutPanel tblIncassi;
        private System.Windows.Forms.TextBox txtNote;
        private InfoNominativo infoNominativo1;
        private System.Windows.Forms.TableLayoutPanel tableSupplementi;
        private System.Windows.Forms.TableLayoutPanel tblImporti;
        private System.Windows.Forms.TableLayoutPanel tblNominativo;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TableLayoutPanel tblProspetto;
        private System.Windows.Forms.Label lblCancellaUltimoServizio;
        private System.Windows.Forms.Label lblRichiamoStagionali;
        private Microsoft.VisualBasic.PowerPacks.DataRepeater dataRepeater1;
        private InfoDettaglioOccupazione infoDettaglio;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button1;
    }
}