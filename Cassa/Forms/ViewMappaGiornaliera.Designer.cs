using Cassa.Forms;

namespace Cassa.Forms
{
    partial class ViewMappaGiornaliera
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewMappaGiornaliera));
            this.dtaDal = new System.Windows.Forms.DateTimePicker();
            this.tabSettori = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnOggi = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.cboListino = new System.Windows.Forms.ComboBox();
            this.btnBasso = new System.Windows.Forms.Button();
            this.btnAlto = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnLeft = new System.Windows.Forms.Button();
            this.btnPeriodo = new System.Windows.Forms.Button();
            this.lblDataFinePeriodo = new System.Windows.Forms.Label();
            this.lblGiorni = new System.Windows.Forms.Label();
            this.lblOrario = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btnStagionale = new System.Windows.Forms.Button();
            this.lblPostoX = new System.Windows.Forms.Label();
            this.lblVenditaX = new System.Windows.Forms.Label();
            this.btnLg = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.stampeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.presenzeToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.pianoToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.arriviInternetToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.presenzeConNomiToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.rendicontoParzialeToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.mostraNascondoListinoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.odsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.controlloContabileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cHIUSURAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.operazioniToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cercaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pianoOmbrelloniToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.unioneDiDueVenditeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statisticheToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.peekColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fatturazioneToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.archivioFattureToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.convenzioniToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.convenzioneStagionaleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modalitàNormaleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sceltaConvenzioneOperativaToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.nonDisponibileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.zoomToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem7 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem8 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem9 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem10 = new System.Windows.Forms.ToolStripMenuItem();
            this.rTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stampaVenditeDaInternetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scontrinoLiberoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.graficaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button2 = new System.Windows.Forms.Button();
            this.lblDensita = new System.Windows.Forms.Label();
            this.btnGetVoucher = new System.Windows.Forms.Button();
            this.lblVoucherAttivo = new System.Windows.Forms.Label();
            this.btnPack = new System.Windows.Forms.Button();
            this.chkLockData = new System.Windows.Forms.CheckBox();
            this.lblGiornoDal = new System.Windows.Forms.Label();
            this.lblGiornoAl = new System.Windows.Forms.Label();
            this.gridPostoImg1 = new Cassa.GridPostoImg();
            this.gridPostoImg2 = new Cassa.GridPostoImg();
            this.letturaRepartiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.chiusuraFiscaleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabSettori.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtaDal
            // 
            this.dtaDal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaDal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaDal.Location = new System.Drawing.Point(99, 31);
            this.dtaDal.Name = "dtaDal";
            this.dtaDal.Size = new System.Drawing.Size(117, 26);
            this.dtaDal.TabIndex = 7;
            this.dtaDal.ValueChanged += new System.EventHandler(this.DtaDalValueChanged);
            // 
            // tabSettori
            // 
            this.tabSettori.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabSettori.Controls.Add(this.tabPage1);
            this.tabSettori.Controls.Add(this.tabPage2);
            this.tabSettori.Location = new System.Drawing.Point(12, 124);
            this.tabSettori.Name = "tabSettori";
            this.tabSettori.SelectedIndex = 0;
            this.tabSettori.Size = new System.Drawing.Size(1108, 383);
            this.tabSettori.TabIndex = 12;
            // 
            // tabPage1
            // 
            this.tabPage1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1100, 357);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.tabPage1.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1100, 357);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnOggi
            // 
            this.btnOggi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOggi.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOggi.ImageIndex = 1;
            this.btnOggi.ImageList = this.imageList1;
            this.btnOggi.Location = new System.Drawing.Point(12, 27);
            this.btnOggi.Name = "btnOggi";
            this.btnOggi.Size = new System.Drawing.Size(81, 35);
            this.btnOggi.TabIndex = 14;
            this.btnOggi.Text = "Oggi";
            this.btnOggi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnOggi.UseVisualStyleBackColor = true;
            this.btnOggi.Click += new System.EventHandler(this.BtnGiornoClick);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "Search.ico");
            this.imageList1.Images.SetKeyName(1, "Calendar.ico");
            // 
            // cboListino
            // 
            this.cboListino.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cboListino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboListino.FormattingEnabled = true;
            this.cboListino.Location = new System.Drawing.Point(174, 514);
            this.cboListino.Name = "cboListino";
            this.cboListino.Size = new System.Drawing.Size(148, 21);
            this.cboListino.TabIndex = 16;
            this.cboListino.SelectedIndexChanged += new System.EventHandler(this.CboListinoSelectedIndexChanged);
            // 
            // btnBasso
            // 
            this.btnBasso.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBasso.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBasso.Location = new System.Drawing.Point(964, 513);
            this.btnBasso.Name = "btnBasso";
            this.btnBasso.Size = new System.Drawing.Size(75, 26);
            this.btnBasso.TabIndex = 34;
            this.btnBasso.Text = "Giù";
            this.btnBasso.UseVisualStyleBackColor = true;
            this.btnBasso.Click += new System.EventHandler(this.btnBasso_Click);
            // 
            // btnAlto
            // 
            this.btnAlto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAlto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlto.Location = new System.Drawing.Point(93, 513);
            this.btnAlto.Name = "btnAlto";
            this.btnAlto.Size = new System.Drawing.Size(75, 26);
            this.btnAlto.TabIndex = 33;
            this.btnAlto.Text = "Su";
            this.btnAlto.UseVisualStyleBackColor = true;
            this.btnAlto.Click += new System.EventHandler(this.btnAlto_Click);
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(1045, 513);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 26);
            this.button3.TabIndex = 31;
            this.button3.Text = ">>";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.BtnRight_Click);
            // 
            // btnLeft
            // 
            this.btnLeft.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLeft.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLeft.Location = new System.Drawing.Point(12, 513);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(75, 26);
            this.btnLeft.TabIndex = 30;
            this.btnLeft.Text = "<<";
            this.btnLeft.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnLeft.UseVisualStyleBackColor = true;
            this.btnLeft.Click += new System.EventHandler(this.BtnLeft_Click);
            // 
            // btnPeriodo
            // 
            this.btnPeriodo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPeriodo.Location = new System.Drawing.Point(502, 26);
            this.btnPeriodo.Name = "btnPeriodo";
            this.btnPeriodo.Size = new System.Drawing.Size(76, 35);
            this.btnPeriodo.TabIndex = 43;
            this.btnPeriodo.Text = "Periodo";
            this.btnPeriodo.UseVisualStyleBackColor = true;
            this.btnPeriodo.Click += new System.EventHandler(this.btnPeriodo_Click);
            // 
            // lblDataFinePeriodo
            // 
            this.lblDataFinePeriodo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataFinePeriodo.Location = new System.Drawing.Point(322, 35);
            this.lblDataFinePeriodo.Name = "lblDataFinePeriodo";
            this.lblDataFinePeriodo.Size = new System.Drawing.Size(96, 20);
            this.lblDataFinePeriodo.TabIndex = 49;
            this.lblDataFinePeriodo.Text = "55/55/2021";
            this.lblDataFinePeriodo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDataFinePeriodo.TextChanged += new System.EventHandler(this.lblDataFinePeriodo_TextChanged);
            this.lblDataFinePeriodo.Click += new System.EventHandler(this.lblDataFinePeriodo_Click);
            // 
            // lblGiorni
            // 
            this.lblGiorni.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiorni.Location = new System.Drawing.Point(285, 35);
            this.lblGiorni.Name = "lblGiorni";
            this.lblGiorni.Size = new System.Drawing.Size(31, 20);
            this.lblGiorni.TabIndex = 50;
            this.lblGiorni.Text = "...";
            // 
            // lblOrario
            // 
            this.lblOrario.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrario.Location = new System.Drawing.Point(424, 34);
            this.lblOrario.Name = "lblOrario";
            this.lblOrario.Size = new System.Drawing.Size(72, 23);
            this.lblOrario.TabIndex = 51;
            this.lblOrario.Text = "---";
            // 
            // timer1
            // 
            this.timer1.Interval = 30000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btnStagionale
            // 
            this.btnStagionale.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStagionale.Location = new System.Drawing.Point(738, 27);
            this.btnStagionale.Name = "btnStagionale";
            this.btnStagionale.Size = new System.Drawing.Size(95, 35);
            this.btnStagionale.TabIndex = 52;
            this.btnStagionale.Text = "Stagionale";
            this.btnStagionale.UseVisualStyleBackColor = true;
            this.btnStagionale.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // lblPostoX
            // 
            this.lblPostoX.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPostoX.Location = new System.Drawing.Point(12, 86);
            this.lblPostoX.Name = "lblPostoX";
            this.lblPostoX.Size = new System.Drawing.Size(519, 17);
            this.lblPostoX.TabIndex = 53;
            this.lblPostoX.Text = "...";
            this.lblPostoX.Click += new System.EventHandler(this.lblPostoX_Click);
            // 
            // lblVenditaX
            // 
            this.lblVenditaX.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVenditaX.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVenditaX.Location = new System.Drawing.Point(12, 103);
            this.lblVenditaX.Name = "lblVenditaX";
            this.lblVenditaX.Size = new System.Drawing.Size(1104, 18);
            this.lblVenditaX.TabIndex = 54;
            this.lblVenditaX.Text = "...";
            this.lblVenditaX.Click += new System.EventHandler(this.lblVenditaX_Click_1);
            // 
            // btnLg
            // 
            this.btnLg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLg.Location = new System.Drawing.Point(836, 27);
            this.btnLg.Margin = new System.Windows.Forms.Padding(0);
            this.btnLg.Name = "btnLg";
            this.btnLg.Size = new System.Drawing.Size(79, 35);
            this.btnLg.TabIndex = 44;
            this.btnLg.Text = "Vendita";
            this.btnLg.UseVisualStyleBackColor = true;
            this.btnLg.Click += new System.EventHandler(this.btnLg_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stampeToolStripMenuItem,
            this.cHIUSURAToolStripMenuItem,
            this.operazioniToolStripMenuItem,
            this.convenzioniToolStripMenuItem,
            this.zoomToolStripMenuItem,
            this.rTToolStripMenuItem,
            this.graficaToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1132, 24);
            this.menuStrip1.TabIndex = 55;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // stampeToolStripMenuItem
            // 
            this.stampeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.presenzeToolStripMenuItem1,
            this.pianoToolStripMenuItem1,
            this.arriviInternetToolStripMenuItem1,
            this.presenzeConNomiToolStripMenuItem1,
            this.toolStripMenuItem2,
            this.rendicontoParzialeToolStripMenuItem1,
            this.mostraNascondoListinoToolStripMenuItem,
            this.odsToolStripMenuItem,
            this.controlloContabileToolStripMenuItem});
            this.stampeToolStripMenuItem.Name = "stampeToolStripMenuItem";
            this.stampeToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.stampeToolStripMenuItem.Text = "Stampe";
            // 
            // presenzeToolStripMenuItem1
            // 
            this.presenzeToolStripMenuItem1.Name = "presenzeToolStripMenuItem1";
            this.presenzeToolStripMenuItem1.Size = new System.Drawing.Size(211, 22);
            this.presenzeToolStripMenuItem1.Text = "Presenze";
            this.presenzeToolStripMenuItem1.Visible = false;
            this.presenzeToolStripMenuItem1.Click += new System.EventHandler(this.presenzeToolStripMenuItem1_Click);
            // 
            // pianoToolStripMenuItem1
            // 
            this.pianoToolStripMenuItem1.Name = "pianoToolStripMenuItem1";
            this.pianoToolStripMenuItem1.Size = new System.Drawing.Size(211, 22);
            this.pianoToolStripMenuItem1.Text = "Piano";
            this.pianoToolStripMenuItem1.Visible = false;
            this.pianoToolStripMenuItem1.Click += new System.EventHandler(this.pianoToolStripMenuItem1_Click);
            // 
            // arriviInternetToolStripMenuItem1
            // 
            this.arriviInternetToolStripMenuItem1.Name = "arriviInternetToolStripMenuItem1";
            this.arriviInternetToolStripMenuItem1.Size = new System.Drawing.Size(211, 22);
            this.arriviInternetToolStripMenuItem1.Text = "Arrivi Internet";
            this.arriviInternetToolStripMenuItem1.Visible = false;
            // 
            // presenzeConNomiToolStripMenuItem1
            // 
            this.presenzeConNomiToolStripMenuItem1.Name = "presenzeConNomiToolStripMenuItem1";
            this.presenzeConNomiToolStripMenuItem1.Size = new System.Drawing.Size(211, 22);
            this.presenzeConNomiToolStripMenuItem1.Text = "Presenze con nomi";
            this.presenzeConNomiToolStripMenuItem1.Click += new System.EventHandler(this.presenzeConNomiToolStripMenuItem1_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(208, 6);
            // 
            // rendicontoParzialeToolStripMenuItem1
            // 
            this.rendicontoParzialeToolStripMenuItem1.Name = "rendicontoParzialeToolStripMenuItem1";
            this.rendicontoParzialeToolStripMenuItem1.Size = new System.Drawing.Size(211, 22);
            this.rendicontoParzialeToolStripMenuItem1.Text = "Rendiconto parziale ECR";
            // 
            // mostraNascondoListinoToolStripMenuItem
            // 
            this.mostraNascondoListinoToolStripMenuItem.Name = "mostraNascondoListinoToolStripMenuItem";
            this.mostraNascondoListinoToolStripMenuItem.Size = new System.Drawing.Size(211, 22);
            this.mostraNascondoListinoToolStripMenuItem.Text = "Mostra / Nascondo listino";
            this.mostraNascondoListinoToolStripMenuItem.Click += new System.EventHandler(this.mostraNascondoListinoToolStripMenuItem_Click);
            // 
            // odsToolStripMenuItem
            // 
            this.odsToolStripMenuItem.Name = "odsToolStripMenuItem";
            this.odsToolStripMenuItem.Size = new System.Drawing.Size(211, 22);
            this.odsToolStripMenuItem.Text = "Ods";
            this.odsToolStripMenuItem.Click += new System.EventHandler(this.odsToolStripMenuItem_Click);
            // 
            // controlloContabileToolStripMenuItem
            // 
            this.controlloContabileToolStripMenuItem.Name = "controlloContabileToolStripMenuItem";
            this.controlloContabileToolStripMenuItem.Size = new System.Drawing.Size(211, 22);
            this.controlloContabileToolStripMenuItem.Text = "Controllo contabile";
            this.controlloContabileToolStripMenuItem.Click += new System.EventHandler(this.controlloContabileToolStripMenuItem_Click);
            // 
            // cHIUSURAToolStripMenuItem
            // 
            this.cHIUSURAToolStripMenuItem.Name = "cHIUSURAToolStripMenuItem";
            this.cHIUSURAToolStripMenuItem.Size = new System.Drawing.Size(66, 20);
            this.cHIUSURAToolStripMenuItem.Text = "Chiusura";
            this.cHIUSURAToolStripMenuItem.Click += new System.EventHandler(this.cHIUSURAToolStripMenuItem_Click);
            // 
            // operazioniToolStripMenuItem
            // 
            this.operazioniToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cercaToolStripMenuItem,
            this.pianoOmbrelloniToolStripMenuItem,
            this.unioneDiDueVenditeToolStripMenuItem,
            this.statisticheToolStripMenuItem,
            this.peekColorToolStripMenuItem,
            this.fatturazioneToolStripMenuItem,
            this.archivioFattureToolStripMenuItem});
            this.operazioniToolStripMenuItem.Name = "operazioniToolStripMenuItem";
            this.operazioniToolStripMenuItem.Size = new System.Drawing.Size(76, 20);
            this.operazioniToolStripMenuItem.Text = "Operazioni";
            // 
            // cercaToolStripMenuItem
            // 
            this.cercaToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("cercaToolStripMenuItem.Image")));
            this.cercaToolStripMenuItem.Name = "cercaToolStripMenuItem";
            this.cercaToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F3;
            this.cercaToolStripMenuItem.Size = new System.Drawing.Size(240, 22);
            this.cercaToolStripMenuItem.Text = "Cerca";
            this.cercaToolStripMenuItem.Click += new System.EventHandler(this.cercaToolStripMenuItem_Click);
            // 
            // pianoOmbrelloniToolStripMenuItem
            // 
            this.pianoOmbrelloniToolStripMenuItem.Name = "pianoOmbrelloniToolStripMenuItem";
            this.pianoOmbrelloniToolStripMenuItem.Size = new System.Drawing.Size(240, 22);
            this.pianoOmbrelloniToolStripMenuItem.Text = "Piano ombrelloni";
            this.pianoOmbrelloniToolStripMenuItem.Click += new System.EventHandler(this.pianoOmbrelloniToolStripMenuItem_Click);
            // 
            // unioneDiDueVenditeToolStripMenuItem
            // 
            this.unioneDiDueVenditeToolStripMenuItem.Name = "unioneDiDueVenditeToolStripMenuItem";
            this.unioneDiDueVenditeToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.U)));
            this.unioneDiDueVenditeToolStripMenuItem.Size = new System.Drawing.Size(240, 22);
            this.unioneDiDueVenditeToolStripMenuItem.Text = "Unione di due vendite";
            this.unioneDiDueVenditeToolStripMenuItem.Click += new System.EventHandler(this.unioneDiDueVenditeToolStripMenuItem_Click);
            // 
            // statisticheToolStripMenuItem
            // 
            this.statisticheToolStripMenuItem.Name = "statisticheToolStripMenuItem";
            this.statisticheToolStripMenuItem.Size = new System.Drawing.Size(240, 22);
            this.statisticheToolStripMenuItem.Text = "Statistiche";
            this.statisticheToolStripMenuItem.Click += new System.EventHandler(this.statisticheToolStripMenuItem_Click);
            // 
            // peekColorToolStripMenuItem
            // 
            this.peekColorToolStripMenuItem.Name = "peekColorToolStripMenuItem";
            this.peekColorToolStripMenuItem.Size = new System.Drawing.Size(240, 22);
            this.peekColorToolStripMenuItem.Text = "Peek Color";
            this.peekColorToolStripMenuItem.Click += new System.EventHandler(this.peekColorToolStripMenuItem_Click);
            // 
            // fatturazioneToolStripMenuItem
            // 
            this.fatturazioneToolStripMenuItem.Name = "fatturazioneToolStripMenuItem";
            this.fatturazioneToolStripMenuItem.Size = new System.Drawing.Size(240, 22);
            this.fatturazioneToolStripMenuItem.Text = "Fatturazione";
            this.fatturazioneToolStripMenuItem.Click += new System.EventHandler(this.fatturazioneToolStripMenuItem_Click);
            // 
            // archivioFattureToolStripMenuItem
            // 
            this.archivioFattureToolStripMenuItem.Name = "archivioFattureToolStripMenuItem";
            this.archivioFattureToolStripMenuItem.Size = new System.Drawing.Size(240, 22);
            this.archivioFattureToolStripMenuItem.Text = "Archivio Fatture";
            this.archivioFattureToolStripMenuItem.Click += new System.EventHandler(this.archivioFattureToolStripMenuItem_Click);
            // 
            // convenzioniToolStripMenuItem
            // 
            this.convenzioniToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.convenzioniToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.convenzioneStagionaleToolStripMenuItem,
            this.modalitàNormaleToolStripMenuItem,
            this.sceltaConvenzioneOperativaToolStripMenuItem1,
            this.nonDisponibileToolStripMenuItem});
            this.convenzioniToolStripMenuItem.Name = "convenzioniToolStripMenuItem";
            this.convenzioniToolStripMenuItem.Size = new System.Drawing.Size(85, 20);
            this.convenzioniToolStripMenuItem.Text = "Convenzioni";
            // 
            // convenzioneStagionaleToolStripMenuItem
            // 
            this.convenzioneStagionaleToolStripMenuItem.Name = "convenzioneStagionaleToolStripMenuItem";
            this.convenzioneStagionaleToolStripMenuItem.Size = new System.Drawing.Size(227, 22);
            this.convenzioneStagionaleToolStripMenuItem.Text = "Convenzione stagionale";
            this.convenzioneStagionaleToolStripMenuItem.Click += new System.EventHandler(this.convenzioneStagionaleToolStripMenuItem_Click);
            // 
            // modalitàNormaleToolStripMenuItem
            // 
            this.modalitàNormaleToolStripMenuItem.Name = "modalitàNormaleToolStripMenuItem";
            this.modalitàNormaleToolStripMenuItem.Size = new System.Drawing.Size(227, 22);
            this.modalitàNormaleToolStripMenuItem.Text = "Modalità normale";
            this.modalitàNormaleToolStripMenuItem.Click += new System.EventHandler(this.modalitàNormaleToolStripMenuItem_Click);
            // 
            // sceltaConvenzioneOperativaToolStripMenuItem1
            // 
            this.sceltaConvenzioneOperativaToolStripMenuItem1.Name = "sceltaConvenzioneOperativaToolStripMenuItem1";
            this.sceltaConvenzioneOperativaToolStripMenuItem1.Size = new System.Drawing.Size(227, 22);
            this.sceltaConvenzioneOperativaToolStripMenuItem1.Text = "Scelta convenzione operativa";
            this.sceltaConvenzioneOperativaToolStripMenuItem1.Click += new System.EventHandler(this.sceltaConvenzioneOperativaToolStripMenuItem1_Click);
            // 
            // nonDisponibileToolStripMenuItem
            // 
            this.nonDisponibileToolStripMenuItem.Name = "nonDisponibileToolStripMenuItem";
            this.nonDisponibileToolStripMenuItem.Size = new System.Drawing.Size(227, 22);
            this.nonDisponibileToolStripMenuItem.Text = "Non disponibile";
            this.nonDisponibileToolStripMenuItem.Click += new System.EventHandler(this.nonDisponibileToolStripMenuItem_Click);
            // 
            // zoomToolStripMenuItem
            // 
            this.zoomToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.zoomToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.xToolStripMenuItem,
            this.toolStripMenuItem3,
            this.toolStripMenuItem4,
            this.toolStripMenuItem5,
            this.toolStripMenuItem6,
            this.toolStripMenuItem7,
            this.toolStripMenuItem8,
            this.toolStripMenuItem9,
            this.toolStripMenuItem10});
            this.zoomToolStripMenuItem.Name = "zoomToolStripMenuItem";
            this.zoomToolStripMenuItem.Size = new System.Drawing.Size(51, 20);
            this.zoomToolStripMenuItem.Text = "Zoom";
            // 
            // xToolStripMenuItem
            // 
            this.xToolStripMenuItem.Name = "xToolStripMenuItem";
            this.xToolStripMenuItem.Size = new System.Drawing.Size(89, 22);
            this.xToolStripMenuItem.Text = "1x";
            this.xToolStripMenuItem.Click += new System.EventHandler(this.xToolStripMenuItem_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(89, 22);
            this.toolStripMenuItem3.Text = "0.5";
            this.toolStripMenuItem3.Click += new System.EventHandler(this.toolStripMenuItem3_Click);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(89, 22);
            this.toolStripMenuItem4.Text = "0.7";
            this.toolStripMenuItem4.Click += new System.EventHandler(this.toolStripMenuItem4_Click);
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(89, 22);
            this.toolStripMenuItem5.Text = "0.9";
            this.toolStripMenuItem5.Click += new System.EventHandler(this.toolStripMenuItem5_Click);
            // 
            // toolStripMenuItem6
            // 
            this.toolStripMenuItem6.Name = "toolStripMenuItem6";
            this.toolStripMenuItem6.Size = new System.Drawing.Size(89, 22);
            this.toolStripMenuItem6.Text = "1.1";
            this.toolStripMenuItem6.Click += new System.EventHandler(this.toolStripMenuItem6_Click);
            // 
            // toolStripMenuItem7
            // 
            this.toolStripMenuItem7.Name = "toolStripMenuItem7";
            this.toolStripMenuItem7.Size = new System.Drawing.Size(89, 22);
            this.toolStripMenuItem7.Text = "1.3";
            this.toolStripMenuItem7.Click += new System.EventHandler(this.toolStripMenuItem7_Click);
            // 
            // toolStripMenuItem8
            // 
            this.toolStripMenuItem8.Name = "toolStripMenuItem8";
            this.toolStripMenuItem8.Size = new System.Drawing.Size(89, 22);
            this.toolStripMenuItem8.Text = "1.5";
            this.toolStripMenuItem8.Click += new System.EventHandler(this.toolStripMenuItem8_Click);
            // 
            // toolStripMenuItem9
            // 
            this.toolStripMenuItem9.Name = "toolStripMenuItem9";
            this.toolStripMenuItem9.Size = new System.Drawing.Size(89, 22);
            this.toolStripMenuItem9.Text = "1.7";
            this.toolStripMenuItem9.Click += new System.EventHandler(this.toolStripMenuItem9_Click);
            // 
            // toolStripMenuItem10
            // 
            this.toolStripMenuItem10.Name = "toolStripMenuItem10";
            this.toolStripMenuItem10.Size = new System.Drawing.Size(89, 22);
            this.toolStripMenuItem10.Text = "2";
            this.toolStripMenuItem10.Click += new System.EventHandler(this.toolStripMenuItem10_Click);
            // 
            // rTToolStripMenuItem
            // 
            this.rTToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stampaVenditeDaInternetToolStripMenuItem,
            this.scontrinoLiberoToolStripMenuItem,
            this.letturaRepartiToolStripMenuItem,
            this.chiusuraFiscaleToolStripMenuItem});
            this.rTToolStripMenuItem.Name = "rTToolStripMenuItem";
            this.rTToolStripMenuItem.Size = new System.Drawing.Size(38, 20);
            this.rTToolStripMenuItem.Text = "R.T.";
            // 
            // stampaVenditeDaInternetToolStripMenuItem
            // 
            this.stampaVenditeDaInternetToolStripMenuItem.Name = "stampaVenditeDaInternetToolStripMenuItem";
            this.stampaVenditeDaInternetToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.stampaVenditeDaInternetToolStripMenuItem.Text = "Stampa vendite da Internet";
            this.stampaVenditeDaInternetToolStripMenuItem.Click += new System.EventHandler(this.stampaVenditeDaInternetToolStripMenuItem_Click);
            // 
            // scontrinoLiberoToolStripMenuItem
            // 
            this.scontrinoLiberoToolStripMenuItem.Name = "scontrinoLiberoToolStripMenuItem";
            this.scontrinoLiberoToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.scontrinoLiberoToolStripMenuItem.Text = "Scontrino Libero";
            this.scontrinoLiberoToolStripMenuItem.Click += new System.EventHandler(this.scontrinoLiberoToolStripMenuItem_Click);
            // 
            // graficaToolStripMenuItem
            // 
            this.graficaToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.graficaToolStripMenuItem.Name = "graficaToolStripMenuItem";
            this.graficaToolStripMenuItem.Size = new System.Drawing.Size(56, 20);
            this.graficaToolStripMenuItem.Text = "Grafica";
            this.graficaToolStripMenuItem.Click += new System.EventHandler(this.graficaToolStripMenuItem_Click);
            // 
            // button2
            // 
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.ImageIndex = 0;
            this.button2.ImageList = this.imageList1;
            this.button2.Location = new System.Drawing.Point(915, 27);
            this.button2.Margin = new System.Windows.Forms.Padding(0);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(77, 34);
            this.button2.TabIndex = 56;
            this.button2.Text = "Cerca";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.UseCompatibleTextRendering = true;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // lblDensita
            // 
            this.lblDensita.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDensita.Location = new System.Drawing.Point(995, 31);
            this.lblDensita.Name = "lblDensita";
            this.lblDensita.Size = new System.Drawing.Size(72, 23);
            this.lblDensita.TabIndex = 57;
            this.lblDensita.Text = "---";
            // 
            // btnGetVoucher
            // 
            this.btnGetVoucher.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetVoucher.Location = new System.Drawing.Point(584, 26);
            this.btnGetVoucher.Name = "btnGetVoucher";
            this.btnGetVoucher.Size = new System.Drawing.Size(80, 35);
            this.btnGetVoucher.TabIndex = 58;
            this.btnGetVoucher.Text = "Voucher";
            this.btnGetVoucher.UseVisualStyleBackColor = true;
            this.btnGetVoucher.Click += new System.EventHandler(this.btnGetVoucher_Click);
            // 
            // lblVoucherAttivo
            // 
            this.lblVoucherAttivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVoucherAttivo.Location = new System.Drawing.Point(539, 84);
            this.lblVoucherAttivo.Name = "lblVoucherAttivo";
            this.lblVoucherAttivo.Size = new System.Drawing.Size(158, 19);
            this.lblVoucherAttivo.TabIndex = 59;
            this.lblVoucherAttivo.Text = "...";
            this.lblVoucherAttivo.TextChanged += new System.EventHandler(this.lblVoucherAttivo_TextChanged);
            this.lblVoucherAttivo.Click += new System.EventHandler(this.lblVoucherAttivo_Click);
            // 
            // btnPack
            // 
            this.btnPack.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPack.Location = new System.Drawing.Point(670, 26);
            this.btnPack.Name = "btnPack";
            this.btnPack.Size = new System.Drawing.Size(62, 35);
            this.btnPack.TabIndex = 60;
            this.btnPack.Text = "Pack";
            this.btnPack.UseVisualStyleBackColor = true;
            this.btnPack.Click += new System.EventHandler(this.btnPack_Click);
            // 
            // chkLockData
            // 
            this.chkLockData.AutoSize = true;
            this.chkLockData.Location = new System.Drawing.Point(227, 37);
            this.chkLockData.Name = "chkLockData";
            this.chkLockData.Size = new System.Drawing.Size(50, 17);
            this.chkLockData.TabIndex = 61;
            this.chkLockData.Text = "Lock";
            this.chkLockData.UseVisualStyleBackColor = true;
            // 
            // lblGiornoDal
            // 
            this.lblGiornoDal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiornoDal.Location = new System.Drawing.Point(99, 60);
            this.lblGiornoDal.Name = "lblGiornoDal";
            this.lblGiornoDal.Size = new System.Drawing.Size(117, 21);
            this.lblGiornoDal.TabIndex = 62;
            this.lblGiornoDal.Text = "...";
            this.lblGiornoDal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGiornoAl
            // 
            this.lblGiornoAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiornoAl.Location = new System.Drawing.Point(322, 60);
            this.lblGiornoAl.Name = "lblGiornoAl";
            this.lblGiornoAl.Size = new System.Drawing.Size(96, 21);
            this.lblGiornoAl.TabIndex = 63;
            this.lblGiornoAl.Text = "...";
            this.lblGiornoAl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gridPostoImg1
            // 
            this.gridPostoImg1.AbbinamentiPostoConvenzione = null;
            this.gridPostoImg1.ColoreOperatore = System.Drawing.Color.Empty;
            this.gridPostoImg1.DataDaVisualizzare = new System.DateTime(((long)(0)));
            this.gridPostoImg1.ElementiGrafici = null;
            this.gridPostoImg1.ListaPosti = null;
            this.gridPostoImg1.Location = new System.Drawing.Point(0, 0);
            this.gridPostoImg1.Name = "gridPostoImg1";
            this.gridPostoImg1.OperatoreEsterno = false;
            this.gridPostoImg1.OrigineDisegnoPosti = new System.Drawing.Point(0, 0);
            this.gridPostoImg1.Size = new System.Drawing.Size(150, 150);
            this.gridPostoImg1.TabIndex = 0;
            this.gridPostoImg1.TipoInformazione = null;
            this.gridPostoImg1.VenditaDaEvidenziare = null;
            // 
            // gridPostoImg2
            // 
            this.gridPostoImg2.AbbinamentiPostoConvenzione = null;
            this.gridPostoImg2.ColoreOperatore = System.Drawing.Color.Empty;
            this.gridPostoImg2.DataDaVisualizzare = new System.DateTime(((long)(0)));
            this.gridPostoImg2.ElementiGrafici = null;
            this.gridPostoImg2.ListaPosti = null;
            this.gridPostoImg2.Location = new System.Drawing.Point(0, 0);
            this.gridPostoImg2.Name = "gridPostoImg2";
            this.gridPostoImg2.OperatoreEsterno = false;
            this.gridPostoImg2.OrigineDisegnoPosti = new System.Drawing.Point(0, 0);
            this.gridPostoImg2.Size = new System.Drawing.Size(150, 150);
            this.gridPostoImg2.TabIndex = 0;
            this.gridPostoImg2.TipoInformazione = null;
            this.gridPostoImg2.VenditaDaEvidenziare = null;
            // 
            // letturaRepartiToolStripMenuItem
            // 
            this.letturaRepartiToolStripMenuItem.Name = "letturaRepartiToolStripMenuItem";
            this.letturaRepartiToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.letturaRepartiToolStripMenuItem.Text = "Lettura Reparti";
            this.letturaRepartiToolStripMenuItem.Click += new System.EventHandler(this.letturaRepartiToolStripMenuItem_Click);
            // 
            // chiusuraFiscaleToolStripMenuItem
            // 
            this.chiusuraFiscaleToolStripMenuItem.Name = "chiusuraFiscaleToolStripMenuItem";
            this.chiusuraFiscaleToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.chiusuraFiscaleToolStripMenuItem.Text = "Chiusura fiscale";
            this.chiusuraFiscaleToolStripMenuItem.Click += new System.EventHandler(this.chiusuraFiscaleToolStripMenuItem_Click);
            // 
            // ViewMappaGiornaliera
            // 
            this.ClientSize = new System.Drawing.Size(1132, 539);
            this.Controls.Add(this.lblGiornoAl);
            this.Controls.Add(this.lblGiornoDal);
            this.Controls.Add(this.chkLockData);
            this.Controls.Add(this.btnPack);
            this.Controls.Add(this.lblVoucherAttivo);
            this.Controls.Add(this.btnGetVoucher);
            this.Controls.Add(this.lblDensita);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.lblVenditaX);
            this.Controls.Add(this.lblPostoX);
            this.Controls.Add(this.btnBasso);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnStagionale);
            this.Controls.Add(this.btnAlto);
            this.Controls.Add(this.lblOrario);
            this.Controls.Add(this.lblGiorni);
            this.Controls.Add(this.lblDataFinePeriodo);
            this.Controls.Add(this.btnLeft);
            this.Controls.Add(this.tabSettori);
            this.Controls.Add(this.btnLg);
            this.Controls.Add(this.btnPeriodo);
            this.Controls.Add(this.cboListino);
            this.Controls.Add(this.btnOggi);
            this.Controls.Add(this.dtaDal);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(700, 400);
            this.Name = "ViewMappaGiornaliera";
            this.Text = "Vendite alla cassa";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ViewMappaGiornaliera_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabSettori.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtaDal;
        private System.Windows.Forms.TabControl tabSettori;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnOggi;
        private System.Windows.Forms.ComboBox cboListino;
        private GridPostoImg gridPostoImg1;
        private GridPostoImg gridPostoImg2;
        private System.Windows.Forms.Button btnLeft;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnPeriodo;
        private System.Windows.Forms.Label lblDataFinePeriodo;
        private System.Windows.Forms.Label lblGiorni;
        private System.Windows.Forms.Label lblOrario;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnStagionale;
        private System.Windows.Forms.Button btnBasso;
        private System.Windows.Forms.Button btnAlto;
        private System.Windows.Forms.Label lblPostoX;
        private System.Windows.Forms.Label lblVenditaX;
        private System.Windows.Forms.Button btnLg;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem stampeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem presenzeToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem pianoToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem arriviInternetToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem presenzeConNomiToolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem rendicontoParzialeToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem mostraNascondoListinoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cHIUSURAToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem operazioniToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem statisticheToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cercaToolStripMenuItem;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ToolStripMenuItem convenzioniToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem convenzioneStagionaleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modalitàNormaleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sceltaConvenzioneOperativaToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem pianoOmbrelloniToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem unioneDiDueVenditeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem odsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem controlloContabileToolStripMenuItem;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ToolStripMenuItem peekColorToolStripMenuItem;
        private System.Windows.Forms.Label lblDensita;
        private System.Windows.Forms.ToolStripMenuItem zoomToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem9;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem10;
        private System.Windows.Forms.ToolStripMenuItem nonDisponibileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem stampaVenditeDaInternetToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scontrinoLiberoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fatturazioneToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem archivioFattureToolStripMenuItem;
        private System.Windows.Forms.Button btnGetVoucher;
        private System.Windows.Forms.Label lblVoucherAttivo;
        private System.Windows.Forms.Button btnPack;
        private System.Windows.Forms.CheckBox chkLockData;
        private System.Windows.Forms.Label lblGiornoDal;
        private System.Windows.Forms.Label lblGiornoAl;
        private System.Windows.Forms.ToolStripMenuItem graficaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem letturaRepartiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem chiusuraFiscaleToolStripMenuItem;
    }
}

