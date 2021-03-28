using Cassa;

namespace Cassa.FormsProgramma.Lsg
{
    partial class FrmFrazionamento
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
            this.lblImportoDifferenza = new System.Windows.Forms.Label();
            this.lblTariffa = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.numIncasso = new System.Windows.Forms.NumericUpDown();
            this.btnAnticipo = new System.Windows.Forms.Button();
            this.dtaAl = new System.Windows.Forms.DateTimePicker();
            this.dtaDal = new System.Windows.Forms.DateTimePicker();
            this.btnSaldo = new System.Windows.Forms.Button();
            this.tableSupplementi = new System.Windows.Forms.TableLayoutPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.lblCancellaUltimoServizio = new System.Windows.Forms.Label();
            this.btnAzzeraIncasso = new System.Windows.Forms.Button();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.lblGiorni = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.lstDettagliOriginali = new System.Windows.Forms.ListView();
            this.chkStagionale = new System.Windows.Forms.CheckBox();
            this.chkPomeridiano = new System.Windows.Forms.CheckBox();
            this.lblImportoVecchio = new System.Windows.Forms.Label();
            this.lblScontoPrecedente = new System.Windows.Forms.Label();
            this.lblIncassiPrecedenti = new System.Windows.Forms.Label();
            this.lblRimaneDaPagarePrecedente = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblScontoNuovo = new System.Windows.Forms.Label();
            this.lblImportoNuovo = new System.Windows.Forms.Label();
            this.dataRepeater1 = new Microsoft.VisualBasic.PowerPacks.DataRepeater();
            this.btnCAS142 = new System.Windows.Forms.Button();
            this.btnCAS056 = new System.Windows.Forms.Button();
            this.btnCAS030 = new System.Windows.Forms.Button();
            this.btnCAS014 = new System.Windows.Forms.Button();
            this.btnCAS007 = new System.Windows.Forms.Button();
            this.lblCasseforte = new System.Windows.Forms.Label();
            this.btnCAS001 = new System.Windows.Forms.Button();
            this.btnTSH = new System.Windows.Forms.Button();
            this.btnTSA = new System.Windows.Forms.Button();
            this.btnTSK = new System.Windows.Forms.Button();
            this.lblDoccia = new System.Windows.Forms.Label();
            this.btnRD142 = new System.Windows.Forms.Button();
            this.btnRD56 = new System.Windows.Forms.Button();
            this.btnRD10 = new System.Windows.Forms.Button();
            this.btnRD5 = new System.Windows.Forms.Button();
            this.btnRD2 = new System.Windows.Forms.Button();
            this.btnRD1 = new System.Windows.Forms.Button();
            this.btnRD02 = new System.Windows.Forms.Button();
            this.btnBraccialetto = new System.Windows.Forms.Button();
            this.infoDettaglio = new Cassa.InfoDettaglioOccupazione();
            this.infoNominativo1 = new Cassa.InfoNominativo();
            ((System.ComponentModel.ISupportInitialize)(this.numIncasso)).BeginInit();
            this.tableSupplementi.SuspendLayout();
            this.dataRepeater1.ItemTemplate.SuspendLayout();
            this.dataRepeater1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnConferma
            // 
            this.btnConferma.Location = new System.Drawing.Point(766, 478);
            this.btnConferma.Name = "btnConferma";
            this.btnConferma.Size = new System.Drawing.Size(110, 38);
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
            this.lblS.Location = new System.Drawing.Point(375, 3);
            this.lblS.Margin = new System.Windows.Forms.Padding(3);
            this.lblS.Name = "lblS";
            this.lblS.Size = new System.Drawing.Size(44, 46);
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
            this.lblL.Location = new System.Drawing.Point(225, 3);
            this.lblL.Margin = new System.Windows.Forms.Padding(3);
            this.lblL.Name = "lblL";
            this.lblL.Size = new System.Drawing.Size(44, 46);
            this.lblL.TabIndex = 50;
            this.lblL.Text = "+ L";
            this.lblL.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblL.Click += new System.EventHandler(this.lblL_Click);
            this.lblL.MouseClick += new System.Windows.Forms.MouseEventHandler(this.LblLMouseClick);
            // 
            // cboBuoni
            // 
            this.cboBuoni.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBuoni.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBuoni.FormattingEnabled = true;
            this.cboBuoni.Location = new System.Drawing.Point(646, 390);
            this.cboBuoni.Name = "cboBuoni";
            this.cboBuoni.Size = new System.Drawing.Size(151, 32);
            this.cboBuoni.TabIndex = 2;
            this.cboBuoni.SelectedIndexChanged += new System.EventHandler(this.CboBuoniSelectedIndexChanged);
            // 
            // cboSconti
            // 
            this.cboSconti.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSconti.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSconti.FormattingEnabled = true;
            this.cboSconti.Location = new System.Drawing.Point(803, 390);
            this.cboSconti.Name = "cboSconti";
            this.cboSconti.Size = new System.Drawing.Size(73, 32);
            this.cboSconti.TabIndex = 3;
            this.cboSconti.SelectedIndexChanged += new System.EventHandler(this.CboScontiSelectedIndexChanged);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(646, 360);
            this.label20.Margin = new System.Windows.Forms.Padding(3);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(148, 24);
            this.label20.TabIndex = 55;
            this.label20.Text = "Buoni disponibili";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(800, 360);
            this.label21.Margin = new System.Windows.Forms.Padding(3);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(69, 24);
            this.label21.TabIndex = 56;
            this.label21.Text = "Sconto";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblImportoDifferenza
            // 
            this.lblImportoDifferenza.AutoSize = true;
            this.lblImportoDifferenza.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImportoDifferenza.Location = new System.Drawing.Point(440, 360);
            this.lblImportoDifferenza.Margin = new System.Windows.Forms.Padding(3);
            this.lblImportoDifferenza.Name = "lblImportoDifferenza";
            this.lblImportoDifferenza.Size = new System.Drawing.Size(25, 24);
            this.lblImportoDifferenza.TabIndex = 58;
            this.lblImportoDifferenza.Text = "...";
            this.lblImportoDifferenza.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTariffa
            // 
            this.lblTariffa.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTariffa.Location = new System.Drawing.Point(440, 390);
            this.lblTariffa.Margin = new System.Windows.Forms.Padding(3);
            this.lblTariffa.Name = "lblTariffa";
            this.lblTariffa.Size = new System.Drawing.Size(114, 32);
            this.lblTariffa.TabIndex = 61;
            this.lblTariffa.Text = "Tariffa";
            this.lblTariffa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTariffa.Click += new System.EventHandler(this.lblTariffa_Click);
            this.lblTariffa.DoubleClick += new System.EventHandler(this.lblTariffa_DoubleClick);
            // 
            // label28
            // 
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(440, 487);
            this.label28.Margin = new System.Windows.Forms.Padding(3);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(190, 29);
            this.label28.TabIndex = 105;
            this.label28.Text = "Importo da incassare";
            this.label28.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numIncasso
            // 
            this.numIncasso.DecimalPlaces = 2;
            this.numIncasso.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numIncasso.Location = new System.Drawing.Point(636, 487);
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
            this.numIncasso.Size = new System.Drawing.Size(120, 29);
            this.numIncasso.TabIndex = 4;
            this.numIncasso.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnAnticipo
            // 
            this.btnAnticipo.Location = new System.Drawing.Point(602, 428);
            this.btnAnticipo.Name = "btnAnticipo";
            this.btnAnticipo.Size = new System.Drawing.Size(110, 38);
            this.btnAnticipo.TabIndex = 1;
            this.btnAnticipo.Text = "Caparra";
            this.btnAnticipo.UseVisualStyleBackColor = true;
            this.btnAnticipo.Click += new System.EventHandler(this.BtnAnticipoClick);
            // 
            // dtaAl
            // 
            this.dtaAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaAl.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaAl.Location = new System.Drawing.Point(137, 12);
            this.dtaAl.Name = "dtaAl";
            this.dtaAl.Size = new System.Drawing.Size(112, 22);
            this.dtaAl.TabIndex = 110;
            this.dtaAl.Value = new System.DateTime(2014, 12, 15, 0, 0, 0, 0);
            this.dtaAl.ValueChanged += new System.EventHandler(this.dtaAl_ValueChanged_supp);
            // 
            // dtaDal
            // 
            this.dtaDal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaDal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaDal.Location = new System.Drawing.Point(12, 12);
            this.dtaDal.Name = "dtaDal";
            this.dtaDal.Size = new System.Drawing.Size(112, 22);
            this.dtaDal.TabIndex = 109;
            this.dtaDal.Value = new System.DateTime(2014, 12, 15, 0, 0, 0, 0);
            this.dtaDal.ValueChanged += new System.EventHandler(this.dtaDal_ValueChanged_supp);
            // 
            // btnSaldo
            // 
            this.btnSaldo.Location = new System.Drawing.Point(766, 428);
            this.btnSaldo.Name = "btnSaldo";
            this.btnSaldo.Size = new System.Drawing.Size(110, 38);
            this.btnSaldo.TabIndex = 2;
            this.btnSaldo.Text = "Saldo";
            this.btnSaldo.UseVisualStyleBackColor = true;
            this.btnSaldo.Click += new System.EventHandler(this.BtnSaldoClick);
            // 
            // tableSupplementi
            // 
            this.tableSupplementi.ColumnCount = 5;
            this.tableSupplementi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableSupplementi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableSupplementi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableSupplementi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableSupplementi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableSupplementi.Controls.Add(this.button1, 0, 0);
            this.tableSupplementi.Controls.Add(this.button4, 1, 0);
            this.tableSupplementi.Controls.Add(this.lblS, 4, 0);
            this.tableSupplementi.Controls.Add(this.lblCancellaUltimoServizio, 3, 0);
            this.tableSupplementi.Controls.Add(this.lblL, 2, 0);
            this.tableSupplementi.Location = new System.Drawing.Point(12, 436);
            this.tableSupplementi.Name = "tableSupplementi";
            this.tableSupplementi.RowCount = 1;
            this.tableSupplementi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSupplementi.Size = new System.Drawing.Size(422, 52);
            this.tableSupplementi.TabIndex = 124;
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(3, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(105, 46);
            this.button1.TabIndex = 128;
            this.button1.Text = "Aggiungi frazionamento";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button4
            // 
            this.button4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(114, 3);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(105, 46);
            this.button4.TabIndex = 131;
            this.button4.Text = "Cancella frazionamento";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.CancellaUltimoFrazionamento_Click);
            // 
            // lblCancellaUltimoServizio
            // 
            this.lblCancellaUltimoServizio.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCancellaUltimoServizio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCancellaUltimoServizio.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCancellaUltimoServizio.Location = new System.Drawing.Point(275, 3);
            this.lblCancellaUltimoServizio.Margin = new System.Windows.Forms.Padding(3);
            this.lblCancellaUltimoServizio.Name = "lblCancellaUltimoServizio";
            this.lblCancellaUltimoServizio.Size = new System.Drawing.Size(94, 46);
            this.lblCancellaUltimoServizio.TabIndex = 58;
            this.lblCancellaUltimoServizio.Text = "Cancella Extra";
            this.lblCancellaUltimoServizio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCancellaUltimoServizio.Click += new System.EventHandler(this.CancellaUltimoServizio_Click);
            // 
            // btnAzzeraIncasso
            // 
            this.btnAzzeraIncasso.Location = new System.Drawing.Point(440, 428);
            this.btnAzzeraIncasso.Name = "btnAzzeraIncasso";
            this.btnAzzeraIncasso.Size = new System.Drawing.Size(110, 38);
            this.btnAzzeraIncasso.TabIndex = 0;
            this.btnAzzeraIncasso.Text = "PREVENTIVO";
            this.btnAzzeraIncasso.UseVisualStyleBackColor = true;
            this.btnAzzeraIncasso.Click += new System.EventHandler(this.BtnAzzeraIncassoClick);
            // 
            // txtNote
            // 
            this.txtNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNote.Location = new System.Drawing.Point(718, 40);
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(158, 110);
            this.txtNote.TabIndex = 1;
            // 
            // lblGiorni
            // 
            this.lblGiorni.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiorni.Location = new System.Drawing.Point(255, 17);
            this.lblGiorni.Name = "lblGiorni";
            this.lblGiorni.Size = new System.Drawing.Size(77, 18);
            this.lblGiorni.TabIndex = 137;
            this.lblGiorni.Text = "...";
            this.lblGiorni.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblID
            // 
            this.lblID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.Location = new System.Drawing.Point(338, 17);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(99, 18);
            this.lblID.TabIndex = 136;
            this.lblID.Text = "...";
            this.lblID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstDettagliOriginali
            // 
            this.lstDettagliOriginali.Location = new System.Drawing.Point(441, 205);
            this.lstDettagliOriginali.Name = "lstDettagliOriginali";
            this.lstDettagliOriginali.Size = new System.Drawing.Size(435, 149);
            this.lstDettagliOriginali.TabIndex = 138;
            this.lstDettagliOriginali.UseCompatibleStateImageBehavior = false;
            // 
            // chkStagionale
            // 
            this.chkStagionale.AutoSize = true;
            this.chkStagionale.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkStagionale.Location = new System.Drawing.Point(266, 491);
            this.chkStagionale.Name = "chkStagionale";
            this.chkStagionale.Size = new System.Drawing.Size(168, 24);
            this.chkStagionale.TabIndex = 141;
            this.chkStagionale.Text = "Tariffa stagionale";
            this.chkStagionale.UseVisualStyleBackColor = true;
            this.chkStagionale.CheckedChanged += new System.EventHandler(this.chkStagionale_CheckedChanged);
            // 
            // chkPomeridiano
            // 
            this.chkPomeridiano.AutoSize = true;
            this.chkPomeridiano.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkPomeridiano.Location = new System.Drawing.Point(12, 491);
            this.chkPomeridiano.Name = "chkPomeridiano";
            this.chkPomeridiano.Size = new System.Drawing.Size(183, 24);
            this.chkPomeridiano.TabIndex = 140;
            this.chkPomeridiano.Text = "Tariffa pomeridiana";
            this.chkPomeridiano.UseVisualStyleBackColor = true;
            this.chkPomeridiano.CheckedChanged += new System.EventHandler(this.chkPomeridiano_CheckedChanged);
            // 
            // lblImportoVecchio
            // 
            this.lblImportoVecchio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblImportoVecchio.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImportoVecchio.ForeColor = System.Drawing.Color.Red;
            this.lblImportoVecchio.Location = new System.Drawing.Point(500, 153);
            this.lblImportoVecchio.Name = "lblImportoVecchio";
            this.lblImportoVecchio.Size = new System.Drawing.Size(60, 23);
            this.lblImportoVecchio.TabIndex = 142;
            this.lblImportoVecchio.Text = "...";
            this.lblImportoVecchio.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblScontoPrecedente
            // 
            this.lblScontoPrecedente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblScontoPrecedente.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScontoPrecedente.ForeColor = System.Drawing.Color.Red;
            this.lblScontoPrecedente.Location = new System.Drawing.Point(599, 153);
            this.lblScontoPrecedente.Name = "lblScontoPrecedente";
            this.lblScontoPrecedente.Size = new System.Drawing.Size(60, 23);
            this.lblScontoPrecedente.TabIndex = 143;
            this.lblScontoPrecedente.Text = "...";
            this.lblScontoPrecedente.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblIncassiPrecedenti
            // 
            this.lblIncassiPrecedenti.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblIncassiPrecedenti.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIncassiPrecedenti.ForeColor = System.Drawing.Color.Red;
            this.lblIncassiPrecedenti.Location = new System.Drawing.Point(721, 154);
            this.lblIncassiPrecedenti.Name = "lblIncassiPrecedenti";
            this.lblIncassiPrecedenti.Size = new System.Drawing.Size(60, 22);
            this.lblIncassiPrecedenti.TabIndex = 144;
            this.lblIncassiPrecedenti.Text = "...";
            this.lblIncassiPrecedenti.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblRimaneDaPagarePrecedente
            // 
            this.lblRimaneDaPagarePrecedente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRimaneDaPagarePrecedente.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRimaneDaPagarePrecedente.ForeColor = System.Drawing.Color.Red;
            this.lblRimaneDaPagarePrecedente.Location = new System.Drawing.Point(816, 153);
            this.lblRimaneDaPagarePrecedente.Name = "lblRimaneDaPagarePrecedente";
            this.lblRimaneDaPagarePrecedente.Size = new System.Drawing.Size(60, 23);
            this.lblRimaneDaPagarePrecedente.TabIndex = 145;
            this.lblRimaneDaPagarePrecedente.Text = "...";
            this.lblRimaneDaPagarePrecedente.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(665, 156);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 16);
            this.label3.TabIndex = 148;
            this.label3.Text = "Incassi";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(566, 156);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(27, 16);
            this.label4.TabIndex = 147;
            this.label4.Text = "Sc.";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(437, 153);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 16);
            this.label5.TabIndex = 146;
            this.label5.Text = "Vecchio";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(566, 182);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(27, 16);
            this.label6.TabIndex = 154;
            this.label6.Text = "Sc.";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(437, 179);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(48, 16);
            this.label7.TabIndex = 153;
            this.label7.Text = "Nuovo";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblScontoNuovo
            // 
            this.lblScontoNuovo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblScontoNuovo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScontoNuovo.Location = new System.Drawing.Point(599, 179);
            this.lblScontoNuovo.Name = "lblScontoNuovo";
            this.lblScontoNuovo.Size = new System.Drawing.Size(60, 23);
            this.lblScontoNuovo.TabIndex = 150;
            this.lblScontoNuovo.Text = "...";
            this.lblScontoNuovo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblImportoNuovo
            // 
            this.lblImportoNuovo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblImportoNuovo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImportoNuovo.Location = new System.Drawing.Point(500, 179);
            this.lblImportoNuovo.Name = "lblImportoNuovo";
            this.lblImportoNuovo.Size = new System.Drawing.Size(60, 23);
            this.lblImportoNuovo.TabIndex = 149;
            this.lblImportoNuovo.Text = "...";
            this.lblImportoNuovo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dataRepeater1
            // 
            // 
            // dataRepeater1.ItemTemplate
            // 
            this.dataRepeater1.ItemTemplate.Controls.Add(this.infoDettaglio);
            this.dataRepeater1.ItemTemplate.Size = new System.Drawing.Size(417, 55);
            this.dataRepeater1.Location = new System.Drawing.Point(12, 40);
            this.dataRepeater1.Name = "dataRepeater1";
            this.dataRepeater1.Size = new System.Drawing.Size(425, 237);
            this.dataRepeater1.TabIndex = 155;
            this.dataRepeater1.Text = "dataRepeater1";
            this.dataRepeater1.DrawItem += new Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventHandler(this.DataRepeater1DrawItem);
            this.dataRepeater1.Validating += new System.ComponentModel.CancelEventHandler(this.dataRepeater1_Validating);
            // 
            // btnCAS142
            // 
            this.btnCAS142.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCAS142.Location = new System.Drawing.Point(367, 383);
            this.btnCAS142.Margin = new System.Windows.Forms.Padding(0);
            this.btnCAS142.Name = "btnCAS142";
            this.btnCAS142.Size = new System.Drawing.Size(71, 32);
            this.btnCAS142.TabIndex = 183;
            this.btnCAS142.Text = "CAS142";
            this.btnCAS142.UseVisualStyleBackColor = true;
            this.btnCAS142.Click += new System.EventHandler(this.btnCAS142_Click_1);
            // 
            // btnCAS056
            // 
            this.btnCAS056.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCAS056.Location = new System.Drawing.Point(296, 383);
            this.btnCAS056.Margin = new System.Windows.Forms.Padding(0);
            this.btnCAS056.Name = "btnCAS056";
            this.btnCAS056.Size = new System.Drawing.Size(71, 32);
            this.btnCAS056.TabIndex = 182;
            this.btnCAS056.Text = "CAS056";
            this.btnCAS056.UseVisualStyleBackColor = true;
            this.btnCAS056.Click += new System.EventHandler(this.btnCAS056_Click_1);
            // 
            // btnCAS030
            // 
            this.btnCAS030.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCAS030.Location = new System.Drawing.Point(225, 383);
            this.btnCAS030.Margin = new System.Windows.Forms.Padding(0);
            this.btnCAS030.Name = "btnCAS030";
            this.btnCAS030.Size = new System.Drawing.Size(71, 32);
            this.btnCAS030.TabIndex = 181;
            this.btnCAS030.Text = "CAS030";
            this.btnCAS030.UseVisualStyleBackColor = true;
            this.btnCAS030.Click += new System.EventHandler(this.btnCAS030_Click_1);
            // 
            // btnCAS014
            // 
            this.btnCAS014.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCAS014.Location = new System.Drawing.Point(154, 383);
            this.btnCAS014.Margin = new System.Windows.Forms.Padding(0);
            this.btnCAS014.Name = "btnCAS014";
            this.btnCAS014.Size = new System.Drawing.Size(71, 32);
            this.btnCAS014.TabIndex = 180;
            this.btnCAS014.Text = "CAS014";
            this.btnCAS014.UseVisualStyleBackColor = true;
            this.btnCAS014.Click += new System.EventHandler(this.btnCAS014_Click_1);
            // 
            // btnCAS007
            // 
            this.btnCAS007.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCAS007.Location = new System.Drawing.Point(83, 383);
            this.btnCAS007.Margin = new System.Windows.Forms.Padding(0);
            this.btnCAS007.Name = "btnCAS007";
            this.btnCAS007.Size = new System.Drawing.Size(71, 32);
            this.btnCAS007.TabIndex = 179;
            this.btnCAS007.Text = "CAS007";
            this.btnCAS007.UseVisualStyleBackColor = true;
            this.btnCAS007.Click += new System.EventHandler(this.btnCAS007_Click_1);
            // 
            // lblCasseforte
            // 
            this.lblCasseforte.AutoSize = true;
            this.lblCasseforte.Location = new System.Drawing.Point(12, 370);
            this.lblCasseforte.Name = "lblCasseforte";
            this.lblCasseforte.Size = new System.Drawing.Size(78, 13);
            this.lblCasseforte.TabIndex = 178;
            this.lblCasseforte.Text = "CASSAFORTE";
            // 
            // btnCAS001
            // 
            this.btnCAS001.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCAS001.Location = new System.Drawing.Point(12, 383);
            this.btnCAS001.Margin = new System.Windows.Forms.Padding(0);
            this.btnCAS001.Name = "btnCAS001";
            this.btnCAS001.Size = new System.Drawing.Size(71, 32);
            this.btnCAS001.TabIndex = 177;
            this.btnCAS001.Text = "CAS001";
            this.btnCAS001.UseVisualStyleBackColor = true;
            this.btnCAS001.Click += new System.EventHandler(this.btnCAS001_Click_1);
            // 
            // btnTSH
            // 
            this.btnTSH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTSH.Location = new System.Drawing.Point(333, 280);
            this.btnTSH.Margin = new System.Windows.Forms.Padding(0);
            this.btnTSH.Name = "btnTSH";
            this.btnTSH.Size = new System.Drawing.Size(105, 32);
            this.btnTSH.TabIndex = 176;
            this.btnTSH.Text = "BORSA MARE";
            this.btnTSH.UseVisualStyleBackColor = true;
            this.btnTSH.Click += new System.EventHandler(this.btnTSH_Click_1);
            // 
            // btnTSA
            // 
            this.btnTSA.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTSA.Location = new System.Drawing.Point(227, 280);
            this.btnTSA.Margin = new System.Windows.Forms.Padding(0);
            this.btnTSA.Name = "btnTSA";
            this.btnTSA.Size = new System.Drawing.Size(105, 32);
            this.btnTSA.TabIndex = 175;
            this.btnTSA.Text = "T-SHIRT AD";
            this.btnTSA.UseVisualStyleBackColor = true;
            this.btnTSA.Click += new System.EventHandler(this.btnTSA_Click_1);
            // 
            // btnTSK
            // 
            this.btnTSK.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTSK.Location = new System.Drawing.Point(120, 280);
            this.btnTSK.Margin = new System.Windows.Forms.Padding(0);
            this.btnTSK.Name = "btnTSK";
            this.btnTSK.Size = new System.Drawing.Size(105, 32);
            this.btnTSK.TabIndex = 174;
            this.btnTSK.Text = "T-SHIRT K";
            this.btnTSK.UseVisualStyleBackColor = true;
            this.btnTSK.Click += new System.EventHandler(this.btnTSK_Click);
            // 
            // lblDoccia
            // 
            this.lblDoccia.AutoSize = true;
            this.lblDoccia.Location = new System.Drawing.Point(12, 318);
            this.lblDoccia.Name = "lblDoccia";
            this.lblDoccia.Size = new System.Drawing.Size(47, 13);
            this.lblDoccia.TabIndex = 173;
            this.lblDoccia.Text = "DOCCIA";
            // 
            // btnRD142
            // 
            this.btnRD142.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRD142.Location = new System.Drawing.Point(369, 333);
            this.btnRD142.Margin = new System.Windows.Forms.Padding(0);
            this.btnRD142.Name = "btnRD142";
            this.btnRD142.Size = new System.Drawing.Size(68, 32);
            this.btnRD142.TabIndex = 172;
            this.btnRD142.Text = "RD142";
            this.btnRD142.UseVisualStyleBackColor = true;
            this.btnRD142.Click += new System.EventHandler(this.btnRD142_Click_1);
            // 
            // btnRD56
            // 
            this.btnRD56.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRD56.Location = new System.Drawing.Point(299, 333);
            this.btnRD56.Margin = new System.Windows.Forms.Padding(0);
            this.btnRD56.Name = "btnRD56";
            this.btnRD56.Size = new System.Drawing.Size(68, 32);
            this.btnRD56.TabIndex = 171;
            this.btnRD56.Text = "RD56";
            this.btnRD56.UseVisualStyleBackColor = true;
            this.btnRD56.Click += new System.EventHandler(this.btnRD56_Click_1);
            // 
            // btnRD10
            // 
            this.btnRD10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRD10.Location = new System.Drawing.Point(242, 333);
            this.btnRD10.Margin = new System.Windows.Forms.Padding(0);
            this.btnRD10.Name = "btnRD10";
            this.btnRD10.Size = new System.Drawing.Size(57, 32);
            this.btnRD10.TabIndex = 170;
            this.btnRD10.Text = "RD10";
            this.btnRD10.UseVisualStyleBackColor = true;
            this.btnRD10.Click += new System.EventHandler(this.btnRD10_Click_1);
            // 
            // btnRD5
            // 
            this.btnRD5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRD5.Location = new System.Drawing.Point(184, 333);
            this.btnRD5.Margin = new System.Windows.Forms.Padding(0);
            this.btnRD5.Name = "btnRD5";
            this.btnRD5.Size = new System.Drawing.Size(58, 32);
            this.btnRD5.TabIndex = 169;
            this.btnRD5.Text = "RD5";
            this.btnRD5.UseVisualStyleBackColor = true;
            this.btnRD5.Click += new System.EventHandler(this.btnRD5_Click_1);
            // 
            // btnRD2
            // 
            this.btnRD2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRD2.Location = new System.Drawing.Point(126, 333);
            this.btnRD2.Margin = new System.Windows.Forms.Padding(0);
            this.btnRD2.Name = "btnRD2";
            this.btnRD2.Size = new System.Drawing.Size(58, 32);
            this.btnRD2.TabIndex = 168;
            this.btnRD2.Text = "RD2";
            this.btnRD2.UseVisualStyleBackColor = true;
            this.btnRD2.Click += new System.EventHandler(this.btnRD2_Click_1);
            // 
            // btnRD1
            // 
            this.btnRD1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRD1.Location = new System.Drawing.Point(69, 333);
            this.btnRD1.Margin = new System.Windows.Forms.Padding(0);
            this.btnRD1.Name = "btnRD1";
            this.btnRD1.Size = new System.Drawing.Size(57, 32);
            this.btnRD1.TabIndex = 167;
            this.btnRD1.Text = "RD1";
            this.btnRD1.UseVisualStyleBackColor = true;
            this.btnRD1.Click += new System.EventHandler(this.btnRD1_Click_1);
            // 
            // btnRD02
            // 
            this.btnRD02.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRD02.Location = new System.Drawing.Point(12, 333);
            this.btnRD02.Margin = new System.Windows.Forms.Padding(0);
            this.btnRD02.Name = "btnRD02";
            this.btnRD02.Size = new System.Drawing.Size(57, 32);
            this.btnRD02.TabIndex = 166;
            this.btnRD02.Text = "RD02";
            this.btnRD02.UseVisualStyleBackColor = true;
            this.btnRD02.Click += new System.EventHandler(this.btnRD02_Click_1);
            // 
            // btnBraccialetto
            // 
            this.btnBraccialetto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBraccialetto.Location = new System.Drawing.Point(12, 280);
            this.btnBraccialetto.Margin = new System.Windows.Forms.Padding(0);
            this.btnBraccialetto.Name = "btnBraccialetto";
            this.btnBraccialetto.Size = new System.Drawing.Size(108, 32);
            this.btnBraccialetto.TabIndex = 165;
            this.btnBraccialetto.Text = "BRACCIALETTO";
            this.btnBraccialetto.UseVisualStyleBackColor = true;
            this.btnBraccialetto.Click += new System.EventHandler(this.btnBraccialetto_Click);
            // 
            // infoDettaglio
            // 
            this.infoDettaglio.CanEdit = false;
            this.infoDettaglio.Dettaglio = null;
            this.infoDettaglio.Location = new System.Drawing.Point(3, 3);
            this.infoDettaglio.Name = "infoDettaglio";
            this.infoDettaglio.Size = new System.Drawing.Size(396, 48);
            this.infoDettaglio.TabIndex = 0;
            // 
            // infoNominativo1
            // 
            this.infoNominativo1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.infoNominativo1.Location = new System.Drawing.Point(440, 40);
            this.infoNominativo1.Name = "infoNominativo1";
            this.infoNominativo1.NominativoCliente = null;
            this.infoNominativo1.Size = new System.Drawing.Size(272, 110);
            this.infoNominativo1.TabIndex = 123;
            // 
            // FrmFrazionamento
            // 
            this.AcceptButton = this.btnConferma;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 531);
            this.Controls.Add(this.btnCAS142);
            this.Controls.Add(this.btnCAS056);
            this.Controls.Add(this.btnCAS030);
            this.Controls.Add(this.btnCAS014);
            this.Controls.Add(this.btnCAS007);
            this.Controls.Add(this.lblCasseforte);
            this.Controls.Add(this.btnCAS001);
            this.Controls.Add(this.btnTSH);
            this.Controls.Add(this.btnTSA);
            this.Controls.Add(this.btnTSK);
            this.Controls.Add(this.lblDoccia);
            this.Controls.Add(this.btnRD142);
            this.Controls.Add(this.btnRD56);
            this.Controls.Add(this.btnRD10);
            this.Controls.Add(this.btnRD5);
            this.Controls.Add(this.btnRD2);
            this.Controls.Add(this.btnRD1);
            this.Controls.Add(this.btnRD02);
            this.Controls.Add(this.btnBraccialetto);
            this.Controls.Add(this.dataRepeater1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lblScontoNuovo);
            this.Controls.Add(this.lblImportoNuovo);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblRimaneDaPagarePrecedente);
            this.Controls.Add(this.lblIncassiPrecedenti);
            this.Controls.Add(this.lblScontoPrecedente);
            this.Controls.Add(this.lblImportoVecchio);
            this.Controls.Add(this.chkStagionale);
            this.Controls.Add(this.chkPomeridiano);
            this.Controls.Add(this.lstDettagliOriginali);
            this.Controls.Add(this.btnConferma);
            this.Controls.Add(this.btnSaldo);
            this.Controls.Add(this.numIncasso);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.btnAnticipo);
            this.Controls.Add(this.btnAzzeraIncasso);
            this.Controls.Add(this.cboSconti);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.cboBuoni);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.infoNominativo1);
            this.Controls.Add(this.lblTariffa);
            this.Controls.Add(this.lblImportoDifferenza);
            this.Controls.Add(this.tableSupplementi);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.lblGiorni);
            this.Controls.Add(this.txtNote);
            this.Controls.Add(this.dtaAl);
            this.Controls.Add(this.dtaDal);
            this.MinimumSize = new System.Drawing.Size(900, 570);
            this.Name = "FrmFrazionamento";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vendita";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.VenditaStandard_FormClosing);
            this.Load += new System.EventHandler(this.Vendita_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numIncasso)).EndInit();
            this.tableSupplementi.ResumeLayout(false);
            this.dataRepeater1.ItemTemplate.ResumeLayout(false);
            this.dataRepeater1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConferma;
        private System.Windows.Forms.Label lblS;
        private System.Windows.Forms.Label lblL;
        private System.Windows.Forms.ComboBox cboBuoni;
        private System.Windows.Forms.ComboBox cboSconti;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label lblImportoDifferenza;
        private System.Windows.Forms.Label lblTariffa;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.NumericUpDown numIncasso;
        private System.Windows.Forms.Button btnAnticipo;
        private System.Windows.Forms.DateTimePicker dtaAl;
        private System.Windows.Forms.DateTimePicker dtaDal;
        private System.Windows.Forms.Button btnSaldo;
        private System.Windows.Forms.Button btnAzzeraIncasso;
        private System.Windows.Forms.TextBox txtNote;
        private InfoNominativo infoNominativo1;
        private System.Windows.Forms.TableLayoutPanel tableSupplementi;
        private System.Windows.Forms.Label lblCancellaUltimoServizio;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblGiorni;
        private System.Windows.Forms.ListView lstDettagliOriginali;
        private System.Windows.Forms.CheckBox chkStagionale;
        private System.Windows.Forms.CheckBox chkPomeridiano;
        private System.Windows.Forms.Label lblImportoVecchio;
        private System.Windows.Forms.Label lblScontoPrecedente;
        private System.Windows.Forms.Label lblIncassiPrecedenti;
        private System.Windows.Forms.Label lblRimaneDaPagarePrecedente;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblScontoNuovo;
        private System.Windows.Forms.Label lblImportoNuovo;
        private Microsoft.VisualBasic.PowerPacks.DataRepeater dataRepeater1;
        private InfoDettaglioOccupazione infoDettaglio;
        private System.Windows.Forms.Button btnCAS142;
        private System.Windows.Forms.Button btnCAS056;
        private System.Windows.Forms.Button btnCAS030;
        private System.Windows.Forms.Button btnCAS014;
        private System.Windows.Forms.Button btnCAS007;
        private System.Windows.Forms.Label lblCasseforte;
        private System.Windows.Forms.Button btnCAS001;
        private System.Windows.Forms.Button btnTSH;
        private System.Windows.Forms.Button btnTSA;
        private System.Windows.Forms.Button btnTSK;
        private System.Windows.Forms.Label lblDoccia;
        private System.Windows.Forms.Button btnRD142;
        private System.Windows.Forms.Button btnRD56;
        private System.Windows.Forms.Button btnRD10;
        private System.Windows.Forms.Button btnRD5;
        private System.Windows.Forms.Button btnRD2;
        private System.Windows.Forms.Button btnRD1;
        private System.Windows.Forms.Button btnRD02;
        private System.Windows.Forms.Button btnBraccialetto;
    }
}