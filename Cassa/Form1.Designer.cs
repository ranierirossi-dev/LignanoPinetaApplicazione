namespace Cassa
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.dtaDal = new System.Windows.Forms.DateTimePicker();
            this.dtaAl = new System.Windows.Forms.DateTimePicker();
            this.numGiorni = new System.Windows.Forms.NumericUpDown();
            this.tabSettori = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnOggi = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlblListino = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlblPacchetto = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlblPosizione = new System.Windows.Forms.ToolStripStatusLabel();
            this.stsfiller = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlblIntervallo = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel4 = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlblImporto = new System.Windows.Forms.ToolStripStatusLabel();
            this.cboListino = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cboPuntoVendita = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cboOperatori = new System.Windows.Forms.ComboBox();
            this.panelPacchetti = new System.Windows.Forms.TableLayoutPanel();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numGiorni)).BeginInit();
            this.tabSettori.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtaDal
            // 
            this.dtaDal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaDal.Location = new System.Drawing.Point(83, 12);
            this.dtaDal.Name = "dtaDal";
            this.dtaDal.Size = new System.Drawing.Size(101, 20);
            this.dtaDal.TabIndex = 7;
            this.dtaDal.ValueChanged += new System.EventHandler(this.DtaDalValueChanged);
            // 
            // dtaAl
            // 
            this.dtaAl.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaAl.Location = new System.Drawing.Point(238, 12);
            this.dtaAl.Name = "dtaAl";
            this.dtaAl.Size = new System.Drawing.Size(101, 20);
            this.dtaAl.TabIndex = 8;
            // 
            // numGiorni
            // 
            this.numGiorni.Location = new System.Drawing.Point(191, 12);
            this.numGiorni.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numGiorni.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numGiorni.Name = "numGiorni";
            this.numGiorni.Size = new System.Drawing.Size(41, 20);
            this.numGiorni.TabIndex = 10;
            this.numGiorni.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numGiorni.ValueChanged += new System.EventHandler(this.NumGiorniValueChanged);
            // 
            // tabSettori
            // 
            this.tabSettori.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabSettori.Controls.Add(this.tabPage1);
            this.tabSettori.Controls.Add(this.tabPage2);
            this.tabSettori.Location = new System.Drawing.Point(96, 95);
            this.tabSettori.Name = "tabSettori";
            this.tabSettori.SelectedIndex = 0;
            this.tabSettori.Size = new System.Drawing.Size(662, 441);
            this.tabSettori.TabIndex = 12;
            // 
            // tabPage1
            // 
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(654, 415);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(654, 415);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnOggi
            // 
            this.btnOggi.Location = new System.Drawing.Point(12, 12);
            this.btnOggi.Name = "btnOggi";
            this.btnOggi.Size = new System.Drawing.Size(65, 24);
            this.btnOggi.TabIndex = 14;
            this.btnOggi.Text = "Oggi";
            this.btnOggi.UseVisualStyleBackColor = true;
            this.btnOggi.Click += new System.EventHandler(this.BtnGiornoClick);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel3,
            this.stlblListino,
            this.toolStripStatusLabel1,
            this.stlblPacchetto,
            this.toolStripStatusLabel2,
            this.stlblPosizione,
            this.stsfiller,
            this.stlblIntervallo,
            this.toolStripStatusLabel4,
            this.stlblImporto});
            this.statusStrip1.Location = new System.Drawing.Point(0, 539);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(770, 22);
            this.statusStrip1.TabIndex = 15;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(45, 17);
            this.toolStripStatusLabel3.Text = "Listino:";
            // 
            // stlblListino
            // 
            this.stlblListino.Name = "stlblListino";
            this.stlblListino.Size = new System.Drawing.Size(16, 17);
            this.stlblListino.Text = "...";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(63, 17);
            this.toolStripStatusLabel1.Text = "Pacchetto:";
            // 
            // stlblPacchetto
            // 
            this.stlblPacchetto.Name = "stlblPacchetto";
            this.stlblPacchetto.Size = new System.Drawing.Size(16, 17);
            this.stlblPacchetto.Text = "...";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(60, 17);
            this.toolStripStatusLabel2.Text = "Posizione:";
            // 
            // stlblPosizione
            // 
            this.stlblPosizione.Name = "stlblPosizione";
            this.stlblPosizione.Size = new System.Drawing.Size(16, 17);
            this.stlblPosizione.Text = "...";
            // 
            // stsfiller
            // 
            this.stsfiller.Name = "stsfiller";
            this.stsfiller.Size = new System.Drawing.Size(56, 17);
            this.stsfiller.Text = "Intervallo";
            // 
            // stlblIntervallo
            // 
            this.stlblIntervallo.Name = "stlblIntervallo";
            this.stlblIntervallo.Size = new System.Drawing.Size(16, 17);
            this.stlblIntervallo.Text = "...";
            // 
            // toolStripStatusLabel4
            // 
            this.toolStripStatusLabel4.Name = "toolStripStatusLabel4";
            this.toolStripStatusLabel4.Size = new System.Drawing.Size(53, 17);
            this.toolStripStatusLabel4.Text = "Importo:";
            // 
            // stlblImporto
            // 
            this.stlblImporto.Name = "stlblImporto";
            this.stlblImporto.Size = new System.Drawing.Size(16, 17);
            this.stlblImporto.Text = "...";
            // 
            // cboListino
            // 
            this.cboListino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboListino.FormattingEnabled = true;
            this.cboListino.Location = new System.Drawing.Point(668, 9);
            this.cboListino.Name = "cboListino";
            this.cboListino.Size = new System.Drawing.Size(101, 21);
            this.cboListino.TabIndex = 16;
            this.cboListino.SelectedIndexChanged += new System.EventHandler(this.CboListinoSelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(625, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 13);
            this.label1.TabIndex = 17;
            this.label1.Text = "Listino";
            // 
            // cboPuntoVendita
            // 
            this.cboPuntoVendita.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPuntoVendita.FormattingEnabled = true;
            this.cboPuntoVendita.Location = new System.Drawing.Point(170, 58);
            this.cboPuntoVendita.Name = "cboPuntoVendita";
            this.cboPuntoVendita.Size = new System.Drawing.Size(149, 21);
            this.cboPuntoVendita.TabIndex = 19;
            this.cboPuntoVendita.SelectedIndexChanged += new System.EventHandler(this.CboPuntoVenditaSelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(167, 39);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 20;
            this.label3.Text = "Punto vendita";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 13);
            this.label2.TabIndex = 22;
            this.label2.Text = "Operatore";
            // 
            // cboOperatori
            // 
            this.cboOperatori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOperatori.FormattingEnabled = true;
            this.cboOperatori.Location = new System.Drawing.Point(15, 58);
            this.cboOperatori.Name = "cboOperatori";
            this.cboOperatori.Size = new System.Drawing.Size(149, 21);
            this.cboOperatori.TabIndex = 21;
            this.cboOperatori.SelectedIndexChanged += new System.EventHandler(this.CboOperatoriSelectedIndexChanged);
            // 
            // panelPacchetti
            // 
            this.panelPacchetti.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panelPacchetti.ColumnCount = 1;
            this.panelPacchetti.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelPacchetti.Location = new System.Drawing.Point(12, 95);
            this.panelPacchetti.Name = "panelPacchetti";
            this.panelPacchetti.RowCount = 1;
            this.panelPacchetti.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelPacchetti.Size = new System.Drawing.Size(82, 441);
            this.panelPacchetti.TabIndex = 23;
            this.panelPacchetti.Paint += new System.Windows.Forms.PaintEventHandler(this.panelPacchetti_Paint);
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button1.Location = new System.Drawing.Point(638, 39);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(120, 43);
            this.button1.TabIndex = 25;
            this.button1.Text = "Carrello";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.button1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(770, 561);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panelPacchetti);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cboOperatori);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cboPuntoVendita);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboListino);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btnOggi);
            this.Controls.Add(this.tabSettori);
            this.Controls.Add(this.numGiorni);
            this.Controls.Add(this.dtaAl);
            this.Controls.Add(this.dtaDal);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numGiorni)).EndInit();
            this.tabSettori.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtaDal;
        private System.Windows.Forms.DateTimePicker dtaAl;
        private System.Windows.Forms.NumericUpDown numGiorni;
        private System.Windows.Forms.TabControl tabSettori;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnOggi;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripStatusLabel stlblListino;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel stlblPacchetto;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel stlblPosizione;
        private System.Windows.Forms.ToolStripStatusLabel stsfiller;
        private System.Windows.Forms.ToolStripStatusLabel stlblIntervallo;
        private System.Windows.Forms.ComboBox cboListino;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel4;
        private System.Windows.Forms.ToolStripStatusLabel stlblImporto;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboPuntoVendita;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboOperatori;
        private System.Windows.Forms.TableLayoutPanel panelPacchetti;
        private System.Windows.Forms.Button button1;

    }
}

