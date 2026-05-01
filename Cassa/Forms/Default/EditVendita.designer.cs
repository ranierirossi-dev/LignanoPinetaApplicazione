using Cassa;

namespace Cassa.Forms.Default
{
    partial class EditVendita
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditVendita));
            this.dataRepeater1 = new Microsoft.VisualBasic.PowerPacks.DataRepeater();
            this.infoDettaglio = new Cassa.InfoDettaglioOccupazioneMin();
            this.btnL = new System.Windows.Forms.Button();
            this.tblNominativo = new System.Windows.Forms.TableLayoutPanel();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.infoNominativo1 = new Cassa.InfoNominativo();
            this.btnPreventivo = new System.Windows.Forms.Button();
            this.btnCaparra = new System.Windows.Forms.Button();
            this.btnSaldo = new System.Windows.Forms.Button();
            this.numIncasso = new System.Windows.Forms.NumericUpDown();
            this.btnIncassoCnt = new System.Windows.Forms.Button();
            this.btnIncassoAltri = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnProdotti = new System.Windows.Forms.Button();
            this.dtaOpzione = new System.Windows.Forms.DateTimePicker();
            this.lblOpzione = new System.Windows.Forms.Label();
            this.dataRepeaterIncassi = new Microsoft.VisualBasic.PowerPacks.DataRepeater();
            this.infoIncasso = new Cassa.InfoIncasso();
            this.panel2 = new System.Windows.Forms.Panel();
            this.importiVendita1 = new Cassa.ImportiVendita();
            this.panelModalitaIncasso = new System.Windows.Forms.Panel();
            this.btnAcconto = new System.Windows.Forms.Button();
            this.panelinoPreventivo = new System.Windows.Forms.Panel();
            this.chkDaFatturare = new System.Windows.Forms.CheckBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.ripristinaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ristampaBollettaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stornoIncassoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.esciToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.annullamentoPaticaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.annullaVenditaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.chiusuraVenditaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.cauzioniToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cauzioneToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.resoCauzioneToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblInfoCauzione = new System.Windows.Forms.ToolStripLabel();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblAttenzione = new System.Windows.Forms.Label();
            this.btnCAS001 = new System.Windows.Forms.Button();
            this.dataRepeater1.ItemTemplate.SuspendLayout();
            this.dataRepeater1.SuspendLayout();
            this.tblNominativo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numIncasso)).BeginInit();
            this.panel1.SuspendLayout();
            this.dataRepeaterIncassi.ItemTemplate.SuspendLayout();
            this.dataRepeaterIncassi.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panelModalitaIncasso.SuspendLayout();
            this.panelinoPreventivo.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataRepeater1
            // 
            this.dataRepeater1.AllowUserToAddItems = false;
            this.dataRepeater1.AllowUserToDeleteItems = false;
            this.dataRepeater1.BackColor = System.Drawing.SystemColors.Control;
            this.dataRepeater1.ItemHeaderSize = 10;
            // 
            // dataRepeater1.ItemTemplate
            // 
            this.dataRepeater1.ItemTemplate.AutoSize = true;
            this.dataRepeater1.ItemTemplate.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.dataRepeater1.ItemTemplate.Controls.Add(this.infoDettaglio);
            this.dataRepeater1.ItemTemplate.Size = new System.Drawing.Size(560, 52);
            this.dataRepeater1.Location = new System.Drawing.Point(5, 5);
            this.dataRepeater1.Name = "dataRepeater1";
            this.dataRepeater1.Size = new System.Drawing.Size(568, 306);
            this.dataRepeater1.TabIndex = 128;
            this.dataRepeater1.Text = "dataRepeater1";
            this.dataRepeater1.DrawItem += new Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventHandler(this.DataRepeater1DrawItem);
            this.dataRepeater1.Validating += new System.ComponentModel.CancelEventHandler(this.dataRepeater1_Validating);
            //
            // infoDettaglio
            //
            this.infoDettaglio.AutoSize = true;
            this.infoDettaglio.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.infoDettaglio.Dettaglio = null;
            this.infoDettaglio.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.infoDettaglio.Location = new System.Drawing.Point(0, 0);
            this.infoDettaglio.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.infoDettaglio.Name = "infoDettaglio";
            this.infoDettaglio.Size = new System.Drawing.Size(531, 48);
            this.infoDettaglio.TabIndex = 0;
            this.infoDettaglio.CampoModificato += new System.EventHandler<Cassa.InfoDettaglioOccupazioneMin.CampoModificatoEventArgs>(this.EditVendita_CampoModificato);
            this.infoDettaglio.Load += new System.EventHandler(this.infoDettaglio_Load_1);
            //
            // btnL
            // 
            this.btnL.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnL.BackgroundImage")));
            this.btnL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnL.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnL.Location = new System.Drawing.Point(807, 144);
            this.btnL.Name = "btnL";
            this.btnL.Size = new System.Drawing.Size(107, 45);
            this.btnL.TabIndex = 0;
            this.btnL.UseVisualStyleBackColor = true;
            this.btnL.Click += new System.EventHandler(this.BtnLClick);
            // 
            // tblNominativo
            // 
            this.tblNominativo.ColumnCount = 2;
            this.tblNominativo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 73.3564F));
            this.tblNominativo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26.6436F));
            this.tblNominativo.Controls.Add(this.txtNote, 1, 0);
            this.tblNominativo.Controls.Add(this.infoNominativo1, 0, 0);
            this.tblNominativo.Location = new System.Drawing.Point(599, 34);
            this.tblNominativo.Name = "tblNominativo";
            this.tblNominativo.RowCount = 1;
            this.tblNominativo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblNominativo.Size = new System.Drawing.Size(315, 104);
            this.tblNominativo.TabIndex = 125;
            // 
            // txtNote
            // 
            this.txtNote.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNote.Location = new System.Drawing.Point(234, 3);
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(78, 98);
            this.txtNote.TabIndex = 1;
            // 
            // infoNominativo1
            // 
            this.infoNominativo1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.infoNominativo1.Location = new System.Drawing.Point(3, 3);
            this.infoNominativo1.Name = "infoNominativo1";
            this.infoNominativo1.NominativoCliente = null;
            this.infoNominativo1.Size = new System.Drawing.Size(225, 98);
            this.infoNominativo1.TabIndex = 2;
            // 
            // btnPreventivo
            // 
            this.btnPreventivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPreventivo.Location = new System.Drawing.Point(7, 33);
            this.btnPreventivo.Margin = new System.Windows.Forms.Padding(0);
            this.btnPreventivo.Name = "btnPreventivo";
            this.btnPreventivo.Size = new System.Drawing.Size(217, 31);
            this.btnPreventivo.TabIndex = 0;
            this.btnPreventivo.Text = "Salva come preventivo";
            this.btnPreventivo.UseVisualStyleBackColor = true;
            this.btnPreventivo.Click += new System.EventHandler(this.BtnPreventivoClick);
            // 
            // btnCaparra
            // 
            this.btnCaparra.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCaparra.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCaparra.Location = new System.Drawing.Point(3, 3);
            this.btnCaparra.Name = "btnCaparra";
            this.btnCaparra.Size = new System.Drawing.Size(153, 49);
            this.btnCaparra.TabIndex = 2;
            this.btnCaparra.Text = "Caparra\r\n(no scontrino)";
            this.btnCaparra.UseVisualStyleBackColor = true;
            this.btnCaparra.Click += new System.EventHandler(this.BtnAnticipoClick);
            // 
            // btnSaldo
            // 
            this.btnSaldo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaldo.Location = new System.Drawing.Point(3, 52);
            this.btnSaldo.Name = "btnSaldo";
            this.btnSaldo.Size = new System.Drawing.Size(153, 52);
            this.btnSaldo.TabIndex = 3;
            this.btnSaldo.Text = "Saldo";
            this.btnSaldo.UseVisualStyleBackColor = true;
            this.btnSaldo.Click += new System.EventHandler(this.BtnSaldoClick);
            // 
            // numIncasso
            // 
            this.numIncasso.DecimalPlaces = 2;
            this.numIncasso.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numIncasso.Location = new System.Drawing.Point(164, 62);
            this.numIncasso.Maximum = new decimal(new int[] {
            -1594967296,
            0,
            0,
            0});
            this.numIncasso.Minimum = new decimal(new int[] {
            -1594967296,
            0,
            0,
            -2147483648});
            this.numIncasso.Name = "numIncasso";
            this.numIncasso.Size = new System.Drawing.Size(145, 31);
            this.numIncasso.TabIndex = 4;
            this.numIncasso.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnIncassoCnt
            // 
            this.btnIncassoCnt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIncassoCnt.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIncassoCnt.ImageIndex = 2;
            this.btnIncassoCnt.Location = new System.Drawing.Point(113, 110);
            this.btnIncassoCnt.Name = "btnIncassoCnt";
            this.btnIncassoCnt.Size = new System.Drawing.Size(199, 78);
            this.btnIncassoCnt.TabIndex = 5;
            this.btnIncassoCnt.Text = "CONTANTI";
            this.btnIncassoCnt.UseVisualStyleBackColor = true;
            this.btnIncassoCnt.Click += new System.EventHandler(this.btnIncassoCnt_Click);
            // 
            // btnIncassoAltri
            // 
            this.btnIncassoAltri.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIncassoAltri.Location = new System.Drawing.Point(4, 110);
            this.btnIncassoAltri.Name = "btnIncassoAltri";
            this.btnIncassoAltri.Size = new System.Drawing.Size(103, 78);
            this.btnIncassoAltri.TabIndex = 6;
            this.btnIncassoAltri.Text = "ALTRE MODALITA\' INCASSO";
            this.btnIncassoAltri.UseVisualStyleBackColor = true;
            this.btnIncassoAltri.Click += new System.EventHandler(this.btnIncassoAltri_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Orange;
            this.panel1.Controls.Add(this.dataRepeater1);
            this.panel1.Location = new System.Drawing.Point(12, 34);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(578, 316);
            this.panel1.TabIndex = 169;
            // 
            // btnProdotti
            // 
            this.btnProdotti.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnProdotti.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProdotti.Image = ((System.Drawing.Image)(resources.GetObject("btnProdotti.Image")));
            this.btnProdotti.Location = new System.Drawing.Point(599, 144);
            this.btnProdotti.Name = "btnProdotti";
            this.btnProdotti.Size = new System.Drawing.Size(200, 100);
            this.btnProdotti.TabIndex = 0;
            this.btnProdotti.UseVisualStyleBackColor = true;
            this.btnProdotti.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // dtaOpzione
            // 
            this.dtaOpzione.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaOpzione.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaOpzione.Location = new System.Drawing.Point(68, 4);
            this.dtaOpzione.Name = "dtaOpzione";
            this.dtaOpzione.Size = new System.Drawing.Size(119, 26);
            this.dtaOpzione.TabIndex = 1;
            // 
            // lblOpzione
            // 
            this.lblOpzione.AutoSize = true;
            this.lblOpzione.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOpzione.Location = new System.Drawing.Point(3, 7);
            this.lblOpzione.Name = "lblOpzione";
            this.lblOpzione.Size = new System.Drawing.Size(59, 20);
            this.lblOpzione.TabIndex = 170;
            this.lblOpzione.Text = "Scade:";
            // 
            // dataRepeaterIncassi
            // 
            this.dataRepeaterIncassi.AllowUserToAddItems = false;
            this.dataRepeaterIncassi.AllowUserToDeleteItems = false;
            this.dataRepeaterIncassi.BackColor = System.Drawing.SystemColors.Control;
            this.dataRepeaterIncassi.ItemHeaderSize = 10;
            // 
            // dataRepeaterIncassi.ItemTemplate
            // 
            this.dataRepeaterIncassi.ItemTemplate.AutoSize = true;
            this.dataRepeaterIncassi.ItemTemplate.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.dataRepeaterIncassi.ItemTemplate.Controls.Add(this.infoIncasso);
            this.dataRepeaterIncassi.ItemTemplate.Size = new System.Drawing.Size(562, 23);
            this.dataRepeaterIncassi.Location = new System.Drawing.Point(4, 5);
            this.dataRepeaterIncassi.Name = "dataRepeaterIncassi";
            this.dataRepeaterIncassi.Size = new System.Drawing.Size(570, 117);
            this.dataRepeaterIncassi.TabIndex = 171;
            this.dataRepeaterIncassi.Text = "dataRepeater2";
            this.dataRepeaterIncassi.DrawItem += new Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventHandler(this.dataRepeaterIncassi_DrawItem);
            // 
            // infoIncasso
            // 
            this.infoIncasso.AutoSize = true;
            this.infoIncasso.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.infoIncasso.Incasso = null;
            this.infoIncasso.Location = new System.Drawing.Point(-1, 0);
            this.infoIncasso.Name = "infoIncasso";
            this.infoIncasso.Size = new System.Drawing.Size(535, 20);
            this.infoIncasso.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.ForestGreen;
            this.panel2.Controls.Add(this.importiVendita1);
            this.panel2.Controls.Add(this.dataRepeaterIncassi);
            this.panel2.Location = new System.Drawing.Point(12, 356);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(579, 216);
            this.panel2.TabIndex = 172;
            // 
            // importiVendita1
            // 
            this.importiVendita1.BackColor = System.Drawing.SystemColors.Control;
            this.importiVendita1.Location = new System.Drawing.Point(4, 126);
            this.importiVendita1.Name = "importiVendita1";
            this.importiVendita1.Size = new System.Drawing.Size(570, 86);
            this.importiVendita1.TabIndex = 137;
            this.importiVendita1.Vendita = ((Repository.Occupazione.Vendita)(resources.GetObject("importiVendita1.Vendita")));
            // 
            // panelModalitaIncasso
            // 
            this.panelModalitaIncasso.Controls.Add(this.btnAcconto);
            this.panelModalitaIncasso.Controls.Add(this.numIncasso);
            this.panelModalitaIncasso.Controls.Add(this.btnSaldo);
            this.panelModalitaIncasso.Controls.Add(this.btnIncassoAltri);
            this.panelModalitaIncasso.Controls.Add(this.btnCaparra);
            this.panelModalitaIncasso.Controls.Add(this.btnIncassoCnt);
            this.panelModalitaIncasso.Location = new System.Drawing.Point(599, 374);
            this.panelModalitaIncasso.Name = "panelModalitaIncasso";
            this.panelModalitaIncasso.Size = new System.Drawing.Size(315, 198);
            this.panelModalitaIncasso.TabIndex = 173;
            // 
            // btnAcconto
            // 
            this.btnAcconto.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAcconto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAcconto.Location = new System.Drawing.Point(164, 3);
            this.btnAcconto.Name = "btnAcconto";
            this.btnAcconto.Size = new System.Drawing.Size(147, 49);
            this.btnAcconto.TabIndex = 7;
            this.btnAcconto.Text = "Acconto\r\n(scontrino)";
            this.btnAcconto.UseVisualStyleBackColor = true;
            this.btnAcconto.Click += new System.EventHandler(this.button1_Click);
            // 
            // panelinoPreventivo
            // 
            this.panelinoPreventivo.Controls.Add(this.chkDaFatturare);
            this.panelinoPreventivo.Controls.Add(this.btnPreventivo);
            this.panelinoPreventivo.Controls.Add(this.dtaOpzione);
            this.panelinoPreventivo.Controls.Add(this.lblOpzione);
            this.panelinoPreventivo.Location = new System.Drawing.Point(599, 301);
            this.panelinoPreventivo.Name = "panelinoPreventivo";
            this.panelinoPreventivo.Size = new System.Drawing.Size(315, 67);
            this.panelinoPreventivo.TabIndex = 174;
            // 
            // chkDaFatturare
            // 
            this.chkDaFatturare.AutoSize = true;
            this.chkDaFatturare.Location = new System.Drawing.Point(227, 42);
            this.chkDaFatturare.Name = "chkDaFatturare";
            this.chkDaFatturare.Size = new System.Drawing.Size(82, 17);
            this.chkDaFatturare.TabIndex = 181;
            this.chkDaFatturare.Text = "Da fatturare";
            this.chkDaFatturare.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ripristinaToolStripMenuItem,
            this.ristampaBollettaToolStripMenuItem,
            this.stornoIncassoToolStripMenuItem,
            this.esciToolStripMenuItem,
            this.annullamentoPaticaToolStripMenuItem,
            this.toolStripMenuItem1,
            this.cauzioniToolStripMenuItem,
            this.lblInfoCauzione});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(922, 24);
            this.menuStrip1.TabIndex = 177;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // ripristinaToolStripMenuItem
            // 
            this.ripristinaToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("ripristinaToolStripMenuItem.Image")));
            this.ripristinaToolStripMenuItem.Name = "ripristinaToolStripMenuItem";
            this.ripristinaToolStripMenuItem.Size = new System.Drawing.Size(84, 20);
            this.ripristinaToolStripMenuItem.Text = "Ripristina";
            this.ripristinaToolStripMenuItem.Click += new System.EventHandler(this.ripristinaToolStripMenuItem_Click);
            // 
            // ristampaBollettaToolStripMenuItem
            // 
            this.ristampaBollettaToolStripMenuItem.Enabled = false;
            this.ristampaBollettaToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("ristampaBollettaToolStripMenuItem.Image")));
            this.ristampaBollettaToolStripMenuItem.Name = "ristampaBollettaToolStripMenuItem";
            this.ristampaBollettaToolStripMenuItem.Size = new System.Drawing.Size(127, 20);
            this.ristampaBollettaToolStripMenuItem.Text = "Ristampa bolletta";
            this.ristampaBollettaToolStripMenuItem.Click += new System.EventHandler(this.ristampaBollettaToolStripMenuItem_Click_1);
            // 
            // stornoIncassoToolStripMenuItem
            // 
            this.stornoIncassoToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("stornoIncassoToolStripMenuItem.Image")));
            this.stornoIncassoToolStripMenuItem.Name = "stornoIncassoToolStripMenuItem";
            this.stornoIncassoToolStripMenuItem.Size = new System.Drawing.Size(112, 20);
            this.stornoIncassoToolStripMenuItem.Text = "Storno incasso";
            this.stornoIncassoToolStripMenuItem.Click += new System.EventHandler(this.stornoIncassoToolStripMenuItem_Click_1);
            // 
            // esciToolStripMenuItem
            // 
            this.esciToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.esciToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("esciToolStripMenuItem.Image")));
            this.esciToolStripMenuItem.Name = "esciToolStripMenuItem";
            this.esciToolStripMenuItem.Size = new System.Drawing.Size(55, 20);
            this.esciToolStripMenuItem.Text = "Esci";
            this.esciToolStripMenuItem.Click += new System.EventHandler(this.esciToolStripMenuItem_Click_1);
            // 
            // annullamentoPaticaToolStripMenuItem
            // 
            this.annullamentoPaticaToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.annullamentoPaticaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.annullaVenditaToolStripMenuItem,
            this.chiusuraVenditaToolStripMenuItem});
            this.annullamentoPaticaToolStripMenuItem.Name = "annullamentoPaticaToolStripMenuItem";
            this.annullamentoPaticaToolStripMenuItem.Size = new System.Drawing.Size(91, 20);
            this.annullamentoPaticaToolStripMenuItem.Text = "Annullamenti";
            this.annullamentoPaticaToolStripMenuItem.Click += new System.EventHandler(this.annullamentoPaticaToolStripMenuItem_Click);
            // 
            // annullaVenditaToolStripMenuItem
            // 
            this.annullaVenditaToolStripMenuItem.Name = "annullaVenditaToolStripMenuItem";
            this.annullaVenditaToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
            this.annullaVenditaToolStripMenuItem.Text = "Annulla vendita";
            this.annullaVenditaToolStripMenuItem.Click += new System.EventHandler(this.annullaVenditaToolStripMenuItem_Click);
            // 
            // chiusuraVenditaToolStripMenuItem
            // 
            this.chiusuraVenditaToolStripMenuItem.Name = "chiusuraVenditaToolStripMenuItem";
            this.chiusuraVenditaToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
            this.chiusuraVenditaToolStripMenuItem.Text = "Chiudi vendita";
            this.chiusuraVenditaToolStripMenuItem.Click += new System.EventHandler(this.chiusuraVenditaToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem1.Image")));
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(117, 20);
            this.toolStripMenuItem1.Text = "Stampa Vendita";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            //
            // cauzioniToolStripMenuItem
            //
            this.cauzioniToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cauzioneToolStripMenuItem,
            this.resoCauzioneToolStripMenuItem});
            this.cauzioniToolStripMenuItem.Name = "cauzioniToolStripMenuItem";
            this.cauzioniToolStripMenuItem.Size = new System.Drawing.Size(72, 20);
            this.cauzioniToolStripMenuItem.Text = "Cauzioni";
            //
            // cauzioneToolStripMenuItem
            //
            this.cauzioneToolStripMenuItem.Name = "cauzioneToolStripMenuItem";
            this.cauzioneToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
            this.cauzioneToolStripMenuItem.Text = "Registra";
            this.cauzioneToolStripMenuItem.Click += new System.EventHandler(this.cauzioneToolStripMenuItem_Click);
            //
            // resoCauzioneToolStripMenuItem
            //
            this.resoCauzioneToolStripMenuItem.Name = "resoCauzioneToolStripMenuItem";
            this.resoCauzioneToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
            this.resoCauzioneToolStripMenuItem.Text = "Reso";
            this.resoCauzioneToolStripMenuItem.Click += new System.EventHandler(this.resoCauzioneToolStripMenuItem_Click);
            //
            // lblInfoCauzione
            //
            this.lblInfoCauzione.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.lblInfoCauzione.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblInfoCauzione.ForeColor = System.Drawing.Color.DarkRed;
            this.lblInfoCauzione.Name = "lblInfoCauzione";
            this.lblInfoCauzione.Size = new System.Drawing.Size(0, 20);
            this.lblInfoCauzione.Text = "";
            this.lblInfoCauzione.Visible = false;
            //
            // btnExit
            // 
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Location = new System.Drawing.Point(605, 39);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(38, 23);
            this.btnExit.TabIndex = 178;
            this.btnExit.TabStop = false;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click_1);
            // 
            // lblAttenzione
            // 
            this.lblAttenzione.Font = new System.Drawing.Font("Calibri", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAttenzione.ForeColor = System.Drawing.Color.Red;
            this.lblAttenzione.Location = new System.Drawing.Point(602, 247);
            this.lblAttenzione.Name = "lblAttenzione";
            this.lblAttenzione.Size = new System.Drawing.Size(312, 51);
            this.lblAttenzione.TabIndex = 179;
            this.lblAttenzione.Text = "2021";
            this.lblAttenzione.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAttenzione.Click += new System.EventHandler(this.lblAttenzione_Click);
            // 
            // btnCAS001
            // 
            this.btnCAS001.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnCAS001.BackgroundImage")));
            this.btnCAS001.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnCAS001.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCAS001.Location = new System.Drawing.Point(807, 195);
            this.btnCAS001.Name = "btnCAS001";
            this.btnCAS001.Size = new System.Drawing.Size(107, 49);
            this.btnCAS001.TabIndex = 180;
            this.btnCAS001.UseVisualStyleBackColor = true;
            this.btnCAS001.Click += new System.EventHandler(this.btnCAS001_Click_1);
            // 
            // EditVendita
            // 
            this.AcceptButton = this.btnIncassoCnt;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(922, 582);
            this.Controls.Add(this.btnCAS001);
            this.Controls.Add(this.btnL);
            this.Controls.Add(this.lblAttenzione);
            this.Controls.Add(this.btnProdotti);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.panelinoPreventivo);
            this.Controls.Add(this.panelModalitaIncasso);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tblNominativo);
            this.Controls.Add(this.btnExit);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "EditVendita";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EditVendita";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.EditVendita_FormClosing);
            this.Load += new System.EventHandler(this.EditVendita_Load);
            this.dataRepeater1.ItemTemplate.ResumeLayout(false);
            this.dataRepeater1.ItemTemplate.PerformLayout();
            this.dataRepeater1.ResumeLayout(false);
            this.dataRepeater1.PerformLayout();
            this.tblNominativo.ResumeLayout(false);
            this.tblNominativo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numIncasso)).EndInit();
            this.panel1.ResumeLayout(false);
            this.dataRepeaterIncassi.ItemTemplate.ResumeLayout(false);
            this.dataRepeaterIncassi.ItemTemplate.PerformLayout();
            this.dataRepeaterIncassi.ResumeLayout(false);
            this.dataRepeaterIncassi.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panelModalitaIncasso.ResumeLayout(false);
            this.panelinoPreventivo.ResumeLayout(false);
            this.panelinoPreventivo.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnPreventivo;
        private System.Windows.Forms.Button btnCaparra;
        private System.Windows.Forms.Button btnSaldo;
        private System.Windows.Forms.Button btnIncassoAltri;
        private System.Windows.Forms.NumericUpDown numIncasso;
        private System.Windows.Forms.TableLayoutPanel tblNominativo;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Button btnL;
        private InfoNominativo infoNominativo1;
        private System.Windows.Forms.Button btnIncassoCnt;
        private Microsoft.VisualBasic.PowerPacks.DataRepeater dataRepeater1;
        private InfoDettaglioOccupazioneMin infoDettaglio;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnProdotti;
        private System.Windows.Forms.DateTimePicker dtaOpzione;
        private System.Windows.Forms.Label lblOpzione;
        private Microsoft.VisualBasic.PowerPacks.DataRepeater dataRepeaterIncassi;
        private System.Windows.Forms.Panel panel2;
        private ImportiVendita importiVendita1;
        private InfoIncasso infoIncasso;
        private System.Windows.Forms.Panel panelModalitaIncasso;
        private System.Windows.Forms.Panel panelinoPreventivo;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ripristinaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ristampaBollettaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem stornoIncassoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem esciToolStripMenuItem;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.ToolStripMenuItem annullamentoPaticaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem annullaVenditaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem chiusuraVenditaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.Label lblAttenzione;
        private System.Windows.Forms.Button btnCAS001;
        private System.Windows.Forms.CheckBox chkDaFatturare;
        private System.Windows.Forms.Button btnAcconto;
        private System.Windows.Forms.ToolStripMenuItem cauzioniToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cauzioneToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem resoCauzioneToolStripMenuItem;
        private System.Windows.Forms.ToolStripLabel lblInfoCauzione;
    }
}