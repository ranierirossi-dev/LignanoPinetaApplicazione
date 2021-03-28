namespace DrBeachAdmin.Mappa
{
    partial class MappaExcelStyle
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
            this.Griglia = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteCtrlVToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblNomeSettore = new System.Windows.Forms.Label();
            this.lblDescrizioneFinestra = new System.Windows.Forms.Label();
            this.cboPacchetti = new System.Windows.Forms.ComboBox();
            this.btnApplicaPacchettiPredefiniti = new System.Windows.Forms.Button();
            this.lblPacchettiPredefiniti = new System.Windows.Forms.Label();
            this.lblPosizioniDeiPosti = new System.Windows.Forms.Label();
            this.cboPosizioni = new System.Windows.Forms.ComboBox();
            this.btnApplicaPosizioni = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnPasserelleOrizzontale = new System.Windows.Forms.Button();
            this.btnPasserellaVerticale = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnMisurePosti = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cboBagnini = new System.Windows.Forms.ComboBox();
            this.btnApplicaBagnino = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Griglia)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Griglia
            // 
            this.Griglia.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Griglia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Griglia.ContextMenuStrip = this.contextMenuStrip1;
            this.Griglia.Location = new System.Drawing.Point(12, 198);
            this.Griglia.Name = "Griglia";
            this.Griglia.Size = new System.Drawing.Size(769, 251);
            this.Griglia.TabIndex = 1;
            this.Griglia.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Griglia_CellContentClick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyToolStripMenuItem,
            this.pasteCtrlVToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(160, 48);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.copyToolStripMenuItem.Text = "&Copia";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.copyToolStripMenuItem_Click);
            // 
            // pasteCtrlVToolStripMenuItem
            // 
            this.pasteCtrlVToolStripMenuItem.Name = "pasteCtrlVToolStripMenuItem";
            this.pasteCtrlVToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
            this.pasteCtrlVToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.pasteCtrlVToolStripMenuItem.Text = "Incolla";
            this.pasteCtrlVToolStripMenuItem.Click += new System.EventHandler(this.pasteCtrlVToolStripMenuItem_Click);
            // 
            // lblNomeSettore
            // 
            this.lblNomeSettore.AutoSize = true;
            this.lblNomeSettore.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeSettore.ForeColor = System.Drawing.Color.CadetBlue;
            this.lblNomeSettore.Location = new System.Drawing.Point(12, 42);
            this.lblNomeSettore.Name = "lblNomeSettore";
            this.lblNomeSettore.Size = new System.Drawing.Size(88, 25);
            this.lblNomeSettore.TabIndex = 14;
            this.lblNomeSettore.Text = "Settore";
            // 
            // lblDescrizioneFinestra
            // 
            this.lblDescrizioneFinestra.AutoSize = true;
            this.lblDescrizioneFinestra.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescrizioneFinestra.ForeColor = System.Drawing.Color.CadetBlue;
            this.lblDescrizioneFinestra.Location = new System.Drawing.Point(12, 9);
            this.lblDescrizioneFinestra.Name = "lblDescrizioneFinestra";
            this.lblDescrizioneFinestra.Size = new System.Drawing.Size(299, 25);
            this.lblDescrizioneFinestra.TabIndex = 13;
            this.lblDescrizioneFinestra.Text = "Mappa dei posti del settore";
            // 
            // cboPacchetti
            // 
            this.cboPacchetti.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPacchetti.FormattingEnabled = true;
            this.cboPacchetti.Location = new System.Drawing.Point(17, 169);
            this.cboPacchetti.Name = "cboPacchetti";
            this.cboPacchetti.Size = new System.Drawing.Size(156, 21);
            this.cboPacchetti.TabIndex = 22;
            // 
            // btnApplicaPacchettiPredefiniti
            // 
            this.btnApplicaPacchettiPredefiniti.Location = new System.Drawing.Point(179, 167);
            this.btnApplicaPacchettiPredefiniti.Name = "btnApplicaPacchettiPredefiniti";
            this.btnApplicaPacchettiPredefiniti.Size = new System.Drawing.Size(55, 23);
            this.btnApplicaPacchettiPredefiniti.TabIndex = 23;
            this.btnApplicaPacchettiPredefiniti.Text = "Applica";
            this.btnApplicaPacchettiPredefiniti.UseVisualStyleBackColor = true;
            this.btnApplicaPacchettiPredefiniti.Click += new System.EventHandler(this.BtnApplicaPacchettiPredefinitiClick);
            // 
            // lblPacchettiPredefiniti
            // 
            this.lblPacchettiPredefiniti.AutoSize = true;
            this.lblPacchettiPredefiniti.Location = new System.Drawing.Point(14, 148);
            this.lblPacchettiPredefiniti.Margin = new System.Windows.Forms.Padding(5);
            this.lblPacchettiPredefiniti.Name = "lblPacchettiPredefiniti";
            this.lblPacchettiPredefiniti.Size = new System.Drawing.Size(205, 13);
            this.lblPacchettiPredefiniti.TabIndex = 24;
            this.lblPacchettiPredefiniti.Text = "Pacchetti predefiniti (seleziona ed applica)";
            // 
            // lblPosizioniDeiPosti
            // 
            this.lblPosizioniDeiPosti.AutoSize = true;
            this.lblPosizioniDeiPosti.Location = new System.Drawing.Point(237, 148);
            this.lblPosizioniDeiPosti.Margin = new System.Windows.Forms.Padding(5);
            this.lblPosizioniDeiPosti.Name = "lblPosizioniDeiPosti";
            this.lblPosizioniDeiPosti.Size = new System.Drawing.Size(201, 13);
            this.lblPosizioniDeiPosti.TabIndex = 26;
            this.lblPosizioniDeiPosti.Text = "Posizioni disponibili (seleziona ed applica)";
            // 
            // cboPosizioni
            // 
            this.cboPosizioni.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPosizioni.FormattingEnabled = true;
            this.cboPosizioni.Location = new System.Drawing.Point(240, 169);
            this.cboPosizioni.Name = "cboPosizioni";
            this.cboPosizioni.Size = new System.Drawing.Size(133, 21);
            this.cboPosizioni.TabIndex = 25;
            // 
            // btnApplicaPosizioni
            // 
            this.btnApplicaPosizioni.Location = new System.Drawing.Point(379, 169);
            this.btnApplicaPosizioni.Name = "btnApplicaPosizioni";
            this.btnApplicaPosizioni.Size = new System.Drawing.Size(59, 23);
            this.btnApplicaPosizioni.TabIndex = 27;
            this.btnApplicaPosizioni.Text = "Applica";
            this.btnApplicaPosizioni.UseVisualStyleBackColor = true;
            this.btnApplicaPosizioni.Click += new System.EventHandler(this.BtnApplicaPosizioniClick);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 70);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(144, 23);
            this.button1.TabIndex = 30;
            this.button1.Text = "Elimina posti selezionati";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(163, 70);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 31;
            this.btnSave.Text = "Salva";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.BtnSaveClick);
            // 
            // btnPasserelleOrizzontale
            // 
            this.btnPasserelleOrizzontale.Location = new System.Drawing.Point(320, 70);
            this.btnPasserelleOrizzontale.Name = "btnPasserelleOrizzontale";
            this.btnPasserelleOrizzontale.Size = new System.Drawing.Size(83, 23);
            this.btnPasserelleOrizzontale.TabIndex = 32;
            this.btnPasserelleOrizzontale.Text = "+ Pass.orizz.";
            this.btnPasserelleOrizzontale.UseVisualStyleBackColor = true;
            this.btnPasserelleOrizzontale.Click += new System.EventHandler(this.BtnPasserelleOrizzontaleClick);
            // 
            // btnPasserellaVerticale
            // 
            this.btnPasserellaVerticale.Location = new System.Drawing.Point(409, 70);
            this.btnPasserellaVerticale.Name = "btnPasserellaVerticale";
            this.btnPasserellaVerticale.Size = new System.Drawing.Size(83, 23);
            this.btnPasserellaVerticale.TabIndex = 33;
            this.btnPasserellaVerticale.Text = "+ Pass.vert.";
            this.btnPasserellaVerticale.UseVisualStyleBackColor = true;
            this.btnPasserellaVerticale.Click += new System.EventHandler(this.BtnPasserellaVerticaleClick);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(320, 99);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(83, 23);
            this.button2.TabIndex = 34;
            this.button2.Text = "- Pass.orizz.";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(409, 99);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(83, 23);
            this.button3.TabIndex = 35;
            this.button3.Text = "- Pass.vert.";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnMisurePosti
            // 
            this.btnMisurePosti.Location = new System.Drawing.Point(498, 70);
            this.btnMisurePosti.Name = "btnMisurePosti";
            this.btnMisurePosti.Size = new System.Drawing.Size(112, 23);
            this.btnMisurePosti.TabIndex = 36;
            this.btnMisurePosti.Text = "ImpostaMisurePosti";
            this.btnMisurePosti.UseVisualStyleBackColor = true;
            this.btnMisurePosti.Click += new System.EventHandler(this.btnMisurePosti_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(441, 148);
            this.label1.Margin = new System.Windows.Forms.Padding(5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(195, 13);
            this.label1.TabIndex = 38;
            this.label1.Text = "Bagnini disponibili (seleziona ed applica)";
            // 
            // cboBagnini
            // 
            this.cboBagnini.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBagnini.FormattingEnabled = true;
            this.cboBagnini.Location = new System.Drawing.Point(444, 169);
            this.cboBagnini.Name = "cboBagnini";
            this.cboBagnini.Size = new System.Drawing.Size(133, 21);
            this.cboBagnini.TabIndex = 37;
            // 
            // btnApplicaBagnino
            // 
            this.btnApplicaBagnino.Location = new System.Drawing.Point(583, 169);
            this.btnApplicaBagnino.Name = "btnApplicaBagnino";
            this.btnApplicaBagnino.Size = new System.Drawing.Size(59, 23);
            this.btnApplicaBagnino.TabIndex = 39;
            this.btnApplicaBagnino.Text = "Applica";
            this.btnApplicaBagnino.UseVisualStyleBackColor = true;
            this.btnApplicaBagnino.Click += new System.EventHandler(this.btnApplicaBagnino_Click);
            // 
            // MappaExcelStyle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(793, 461);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboBagnini);
            this.Controls.Add(this.btnApplicaBagnino);
            this.Controls.Add(this.btnMisurePosti);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnPasserellaVerticale);
            this.Controls.Add(this.btnPasserelleOrizzontale);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblPosizioniDeiPosti);
            this.Controls.Add(this.cboPosizioni);
            this.Controls.Add(this.btnApplicaPosizioni);
            this.Controls.Add(this.lblPacchettiPredefiniti);
            this.Controls.Add(this.cboPacchetti);
            this.Controls.Add(this.btnApplicaPacchettiPredefiniti);
            this.Controls.Add(this.lblNomeSettore);
            this.Controls.Add(this.lblDescrizioneFinestra);
            this.Controls.Add(this.Griglia);
            this.Name = "MappaExcelStyle";
            this.Text = "MappaExcelStyle";
            this.Load += new System.EventHandler(this.MappaExcelStyle_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Griglia)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView Griglia;
        private System.Windows.Forms.Label lblNomeSettore;
        private System.Windows.Forms.Label lblDescrizioneFinestra;
        private System.Windows.Forms.ComboBox cboPacchetti;
        private System.Windows.Forms.Button btnApplicaPacchettiPredefiniti;
        private System.Windows.Forms.Label lblPacchettiPredefiniti;
        private System.Windows.Forms.Label lblPosizioniDeiPosti;
        private System.Windows.Forms.ComboBox cboPosizioni;
        private System.Windows.Forms.Button btnApplicaPosizioni;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pasteCtrlVToolStripMenuItem;
        private System.Windows.Forms.Button btnPasserelleOrizzontale;
        private System.Windows.Forms.Button btnPasserellaVerticale;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnMisurePosti;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboBagnini;
        private System.Windows.Forms.Button btnApplicaBagnino;
    }
}