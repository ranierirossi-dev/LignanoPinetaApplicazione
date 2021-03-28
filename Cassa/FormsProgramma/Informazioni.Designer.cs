namespace Cassa.FormsProgramma
{
    partial class Informazioni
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Informazioni));
            Repository.Anagrafiche.Nominativo nominativo1 = new Repository.Anagrafiche.Nominativo();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dataRepeater2 = new Microsoft.VisualBasic.PowerPacks.DataRepeater();
            this.infoDettaglio = new Cassa.InfoDettaglioOccupazioneMin();
            this.dataRepeater1 = new Microsoft.VisualBasic.PowerPacks.DataRepeater();
            this.infoIncasso = new Cassa.InfoIncasso();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.btnIncasso = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.btnCambio = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.btnSupplementi = new System.Windows.Forms.ToolStripButton();
            this.btnChiusura = new System.Windows.Forms.ToolStripButton();
            this.btnStorno = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.btnAltro = new System.Windows.Forms.ToolStripDropDownButton();
            this.convenzioneToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.spostaSupplementoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modificaImportoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnRiFrazionamento = new System.Windows.Forms.ToolStripButton();
            this.lblNumero = new System.Windows.Forms.Label();
            this.lblDal = new System.Windows.Forms.Label();
            this.lblAl = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblDataCreazione = new System.Windows.Forms.Label();
            this.lblGiorni = new System.Windows.Forms.Label();
            this.lblChiusaIl = new System.Windows.Forms.Label();
            this.lblChiusa = new System.Windows.Forms.Label();
            this.lblCreatore = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.infoVendita1 = new Cassa.ImportiVendita();
            this.infoNominativo1 = new Cassa.InfoNominativo();
            this.dataRepeater2.ItemTemplate.SuspendLayout();
            this.dataRepeater2.SuspendLayout();
            this.dataRepeater1.ItemTemplate.SuspendLayout();
            this.dataRepeater1.SuspendLayout();
            this.toolStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(164, 73);
            this.label5.Margin = new System.Windows.Forms.Padding(5);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(27, 20);
            this.label5.TabIndex = 122;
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
            this.label3.Location = new System.Drawing.Point(12, 73);
            this.label3.Margin = new System.Windows.Forms.Padding(5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 20);
            this.label3.TabIndex = 121;
            this.label3.Text = "Dal:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dataRepeater2
            // 
            this.dataRepeater2.AllowUserToAddItems = false;
            this.dataRepeater2.AllowUserToDeleteItems = false;
            this.dataRepeater2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            // 
            // dataRepeater2.ItemTemplate
            // 
            this.dataRepeater2.ItemTemplate.Controls.Add(this.infoDettaglio);
            this.dataRepeater2.ItemTemplate.Size = new System.Drawing.Size(469, 50);
            this.dataRepeater2.Location = new System.Drawing.Point(12, 220);
            this.dataRepeater2.Name = "dataRepeater2";
            this.dataRepeater2.Size = new System.Drawing.Size(477, 323);
            this.dataRepeater2.TabIndex = 0;
            this.dataRepeater2.Text = "dataRepeater2";
            this.dataRepeater2.DrawItem += new Microsoft.VisualBasic.PowerPacks.DataRepeaterItemEventHandler(this.DataRepeater2DrawItem);
            // 
            // infoDettaglio
            // 
            this.infoDettaglio.AutoSize = true;
            this.infoDettaglio.Dettaglio = null;
            this.infoDettaglio.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.infoDettaglio.Location = new System.Drawing.Point(3, 4);
            this.infoDettaglio.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.infoDettaglio.Name = "infoDettaglio";
            this.infoDettaglio.Size = new System.Drawing.Size(448, 34);
            this.infoDettaglio.TabIndex = 0;
            // 
            // dataRepeater1
            // 
            this.dataRepeater1.AllowUserToAddItems = false;
            this.dataRepeater1.AllowUserToDeleteItems = false;
            this.dataRepeater1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dataRepeater1.ItemHeaderVisible = false;
            // 
            // dataRepeater1.ItemTemplate
            // 
            this.dataRepeater1.ItemTemplate.Controls.Add(this.infoIncasso);
            this.dataRepeater1.ItemTemplate.Size = new System.Drawing.Size(227, 50);
            this.dataRepeater1.Location = new System.Drawing.Point(495, 220);
            this.dataRepeater1.Name = "dataRepeater1";
            this.dataRepeater1.Size = new System.Drawing.Size(235, 222);
            this.dataRepeater1.TabIndex = 142;
            this.dataRepeater1.Text = "dataRepeater1";
            this.dataRepeater1.VirtualMode = true;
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
            this.infoIncasso.Size = new System.Drawing.Size(223, 49);
            this.infoIncasso.TabIndex = 0;
            // 
            // toolStrip2
            // 
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnIncasso,
            this.toolStripButton3,
            this.btnCambio,
            this.toolStripButton2,
            this.btnSupplementi,
            this.btnChiusura,
            this.btnStorno,
            this.toolStripButton1,
            this.btnAltro,
            this.btnRiFrazionamento});
            this.toolStrip2.Location = new System.Drawing.Point(0, 0);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Size = new System.Drawing.Size(811, 31);
            this.toolStrip2.TabIndex = 142;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // btnIncasso
            // 
            this.btnIncasso.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIncasso.Image = ((System.Drawing.Image)(resources.GetObject("btnIncasso.Image")));
            this.btnIncasso.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnIncasso.ImageTransparentColor = System.Drawing.Color.White;
            this.btnIncasso.Name = "btnIncasso";
            this.btnIncasso.Size = new System.Drawing.Size(81, 28);
            this.btnIncasso.Text = "Incasso";
            this.btnIncasso.Click += new System.EventHandler(this.btnIncasso_Click);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripButton3.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton3.Image")));
            this.toolStripButton3.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.White;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Size = new System.Drawing.Size(90, 28);
            this.toolStripButton3.Text = "CAPARRA";
            this.toolStripButton3.Click += new System.EventHandler(this.toolStripButton3_Click);
            // 
            // btnCambio
            // 
            this.btnCambio.Image = ((System.Drawing.Image)(resources.GetObject("btnCambio.Image")));
            this.btnCambio.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnCambio.ImageTransparentColor = System.Drawing.Color.White;
            this.btnCambio.Name = "btnCambio";
            this.btnCambio.Size = new System.Drawing.Size(110, 28);
            this.btnCambio.Text = "Cambio posto";
            this.btnCambio.Click += new System.EventHandler(this.btnCambio_Click);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton2.Image")));
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(53, 28);
            this.toolStripButton2.Text = "Proroga";
            this.toolStripButton2.Click += new System.EventHandler(this.toolStripButton2_Click_1);
            // 
            // btnSupplementi
            // 
            this.btnSupplementi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSupplementi.Image = ((System.Drawing.Image)(resources.GetObject("btnSupplementi.Image")));
            this.btnSupplementi.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSupplementi.Name = "btnSupplementi";
            this.btnSupplementi.Size = new System.Drawing.Size(52, 28);
            this.btnSupplementi.Text = "+ Supp.";
            this.btnSupplementi.Click += new System.EventHandler(this.toolStripButton4_Click);
            // 
            // btnChiusura
            // 
            this.btnChiusura.Image = ((System.Drawing.Image)(resources.GetObject("btnChiusura.Image")));
            this.btnChiusura.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnChiusura.ImageTransparentColor = System.Drawing.Color.White;
            this.btnChiusura.Name = "btnChiusura";
            this.btnChiusura.Size = new System.Drawing.Size(82, 28);
            this.btnChiusura.Text = "Chiusura";
            this.btnChiusura.Click += new System.EventHandler(this.toolStripButton2_Click);
            // 
            // btnStorno
            // 
            this.btnStorno.Image = ((System.Drawing.Image)(resources.GetObject("btnStorno.Image")));
            this.btnStorno.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnStorno.ImageTransparentColor = System.Drawing.Color.White;
            this.btnStorno.Name = "btnStorno";
            this.btnStorno.Size = new System.Drawing.Size(70, 28);
            this.btnStorno.Text = "Storno";
            this.btnStorno.Click += new System.EventHandler(this.ToolStripButton3Click);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(119, 28);
            this.toolStripButton1.Text = "Ristampa bolletta";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // btnAltro
            // 
            this.btnAltro.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnAltro.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnAltro.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.convenzioneToolStripMenuItem,
            this.spostaSupplementoToolStripMenuItem,
            this.modificaImportoToolStripMenuItem});
            this.btnAltro.Image = ((System.Drawing.Image)(resources.GetObject("btnAltro.Image")));
            this.btnAltro.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnAltro.Name = "btnAltro";
            this.btnAltro.Size = new System.Drawing.Size(46, 28);
            this.btnAltro.Text = "Altro";
            // 
            // convenzioneToolStripMenuItem
            // 
            this.convenzioneToolStripMenuItem.Name = "convenzioneToolStripMenuItem";
            this.convenzioneToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.convenzioneToolStripMenuItem.Text = "Convenzione";
            this.convenzioneToolStripMenuItem.Click += new System.EventHandler(this.convenzioneToolStripMenuItem_Click);
            // 
            // spostaSupplementoToolStripMenuItem
            // 
            this.spostaSupplementoToolStripMenuItem.Name = "spostaSupplementoToolStripMenuItem";
            this.spostaSupplementoToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.spostaSupplementoToolStripMenuItem.Text = "Sposta supplemento";
            this.spostaSupplementoToolStripMenuItem.Click += new System.EventHandler(this.spostaSupplementoToolStripMenuItem_Click);
            // 
            // modificaImportoToolStripMenuItem
            // 
            this.modificaImportoToolStripMenuItem.Name = "modificaImportoToolStripMenuItem";
            this.modificaImportoToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.modificaImportoToolStripMenuItem.Text = "Modifica Importo";
            this.modificaImportoToolStripMenuItem.Click += new System.EventHandler(this.modificaImportoToolStripMenuItem_Click);
            // 
            // btnRiFrazionamento
            // 
            this.btnRiFrazionamento.Enabled = false;
            this.btnRiFrazionamento.Image = ((System.Drawing.Image)(resources.GetObject("btnRiFrazionamento.Image")));
            this.btnRiFrazionamento.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnRiFrazionamento.ImageTransparentColor = System.Drawing.Color.White;
            this.btnRiFrazionamento.Name = "btnRiFrazionamento";
            this.btnRiFrazionamento.Size = new System.Drawing.Size(89, 28);
            this.btnRiFrazionamento.Text = "Modifiche";
            this.btnRiFrazionamento.Visible = false;
            this.btnRiFrazionamento.Click += new System.EventHandler(this.btnRiFrazionamento_Click);
            // 
            // lblNumero
            // 
            this.lblNumero.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumero.Location = new System.Drawing.Point(12, 44);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(255, 23);
            this.lblNumero.TabIndex = 143;
            this.lblNumero.Text = "...";
            // 
            // lblDal
            // 
            this.lblDal.AutoSize = true;
            this.lblDal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDal.Location = new System.Drawing.Point(57, 73);
            this.lblDal.Name = "lblDal";
            this.lblDal.Size = new System.Drawing.Size(99, 20);
            this.lblDal.TabIndex = 144;
            this.lblDal.Text = "00/00/0000";
            // 
            // lblAl
            // 
            this.lblAl.AutoSize = true;
            this.lblAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAl.Location = new System.Drawing.Point(199, 73);
            this.lblAl.Name = "lblAl";
            this.lblAl.Size = new System.Drawing.Size(99, 20);
            this.lblAl.TabIndex = 145;
            this.lblAl.Text = "00/00/0000";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(376, 47);
            this.label1.Margin = new System.Windows.Forms.Padding(5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 20);
            this.label1.TabIndex = 146;
            this.label1.Text = "Creata il:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDataCreazione
            // 
            this.lblDataCreazione.AutoSize = true;
            this.lblDataCreazione.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataCreazione.Location = new System.Drawing.Point(455, 47);
            this.lblDataCreazione.Name = "lblDataCreazione";
            this.lblDataCreazione.Size = new System.Drawing.Size(99, 20);
            this.lblDataCreazione.TabIndex = 147;
            this.lblDataCreazione.Text = "00/00/0000";
            // 
            // lblGiorni
            // 
            this.lblGiorni.AutoSize = true;
            this.lblGiorni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiorni.Location = new System.Drawing.Point(327, 73);
            this.lblGiorni.Name = "lblGiorni";
            this.lblGiorni.Size = new System.Drawing.Size(39, 20);
            this.lblGiorni.TabIndex = 148;
            this.lblGiorni.Text = "000";
            // 
            // lblChiusaIl
            // 
            this.lblChiusaIl.AutoSize = true;
            this.lblChiusaIl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChiusaIl.Location = new System.Drawing.Point(641, 73);
            this.lblChiusaIl.Name = "lblChiusaIl";
            this.lblChiusaIl.Size = new System.Drawing.Size(99, 20);
            this.lblChiusaIl.TabIndex = 150;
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
            this.lblChiusa.Location = new System.Drawing.Point(562, 73);
            this.lblChiusa.Margin = new System.Windows.Forms.Padding(5);
            this.lblChiusa.Name = "lblChiusa";
            this.lblChiusa.Size = new System.Drawing.Size(72, 20);
            this.lblChiusa.TabIndex = 149;
            this.lblChiusa.Text = "Chiusa il:";
            this.lblChiusa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblChiusa.Visible = false;
            // 
            // lblCreatore
            // 
            this.lblCreatore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreatore.Location = new System.Drawing.Point(376, 73);
            this.lblCreatore.Name = "lblCreatore";
            this.lblCreatore.Size = new System.Drawing.Size(178, 20);
            this.lblCreatore.TabIndex = 151;
            this.lblCreatore.Text = "...";
            // 
            // txtNote
            // 
            this.txtNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNote.Location = new System.Drawing.Point(257, 101);
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(117, 113);
            this.txtNote.TabIndex = 152;
            // 
            // infoVendita1
            // 
            this.infoVendita1.Location = new System.Drawing.Point(380, 101);
            this.infoVendita1.Name = "infoVendita1";
            this.infoVendita1.Size = new System.Drawing.Size(360, 100);
            this.infoVendita1.TabIndex = 137;
            this.infoVendita1.Vendita = null;
            // 
            // infoNominativo1
            // 
            this.infoNominativo1.Location = new System.Drawing.Point(12, 101);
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
            this.infoNominativo1.TabIndex = 138;
            // 
            // Informazioni
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(811, 555);
            this.Controls.Add(this.txtNote);
            this.Controls.Add(this.lblCreatore);
            this.Controls.Add(this.lblChiusaIl);
            this.Controls.Add(this.lblChiusa);
            this.Controls.Add(this.lblGiorni);
            this.Controls.Add(this.dataRepeater1);
            this.Controls.Add(this.lblDataCreazione);
            this.Controls.Add(this.dataRepeater2);
            this.Controls.Add(this.infoVendita1);
            this.Controls.Add(this.infoNominativo1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblAl);
            this.Controls.Add(this.lblDal);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblNumero);
            this.Controls.Add(this.toolStrip2);
            this.Name = "Informazioni";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Informazioni";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Informazioni_FormClosing);
            this.Load += new System.EventHandler(this.Informazioni_Load);
            this.dataRepeater2.ItemTemplate.ResumeLayout(false);
            this.dataRepeater2.ItemTemplate.PerformLayout();
            this.dataRepeater2.ResumeLayout(false);
            this.dataRepeater1.ItemTemplate.ResumeLayout(false);
            this.dataRepeater1.ResumeLayout(false);
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private ImportiVendita infoVendita1;
        private InfoNominativo infoNominativo1;
        private Microsoft.VisualBasic.PowerPacks.DataRepeater dataRepeater1;
        private InfoIncasso infoIncasso;
        private Microsoft.VisualBasic.PowerPacks.DataRepeater dataRepeater2;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripButton btnIncasso;
        private System.Windows.Forms.ToolStripButton btnCambio;
        private System.Windows.Forms.ToolStripButton btnRiFrazionamento;
        private System.Windows.Forms.ToolStripButton btnChiusura;
        private System.Windows.Forms.ToolStripButton btnStorno;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.ToolStripButton btnSupplementi;
        private System.Windows.Forms.Label lblDal;
        private System.Windows.Forms.Label lblAl;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDataCreazione;
        private System.Windows.Forms.Label lblGiorni;
        private System.Windows.Forms.Label lblChiusaIl;
        private System.Windows.Forms.Label lblChiusa;
        private System.Windows.Forms.Label lblCreatore;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.ToolStripDropDownButton btnAltro;
        private System.Windows.Forms.ToolStripMenuItem convenzioneToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modificaImportoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem spostaSupplementoToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private System.Windows.Forms.ToolStripButton toolStripButton3;
        private InfoDettaglioOccupazioneMin infoDettaglio;
    }
}