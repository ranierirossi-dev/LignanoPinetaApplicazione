namespace DrBeachAdmin.Mappa
{
    partial class DispoInternet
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
            this.lblDescrizioneFinestra = new System.Windows.Forms.Label();
            this.lblNomeSettore = new System.Windows.Forms.Label();
            this.btnSalva = new System.Windows.Forms.Button();
            this.cboPosizioni = new System.Windows.Forms.ComboBox();
            this.lblPosizioniDeiPosti = new System.Windows.Forms.Label();
            this.btnApplicaPosizioni = new System.Windows.Forms.Button();
            this.btnApplicaPacchettiPredefiniti = new System.Windows.Forms.Button();
            this.cboPacchetti = new System.Windows.Forms.ComboBox();
            this.lblPacchettiPredefiniti = new System.Windows.Forms.Label();
            this.panelPosizioni = new System.Windows.Forms.Panel();
            this.panelPacchetti = new System.Windows.Forms.Panel();
            this.radioInsegne = new System.Windows.Forms.RadioButton();
            this.radioPosizioni = new System.Windows.Forms.RadioButton();
            this.radioPacchetti = new System.Windows.Forms.RadioButton();
            this.panelInsegne = new System.Windows.Forms.Panel();
            this.btnApplicaSerie = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.radioBagnini = new System.Windows.Forms.RadioButton();
            this.panelBagnini = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.cboBagnini = new System.Windows.Forms.ComboBox();
            this.btnApplicaBagnini = new System.Windows.Forms.Button();
            this.radioInternetDispo = new System.Windows.Forms.RadioButton();
            this.panelDispo = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.cboConvenzioni = new System.Windows.Forms.ComboBox();
            this.btnApplicaConvenzione = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Griglia)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.panelPosizioni.SuspendLayout();
            this.panelPacchetti.SuspendLayout();
            this.panelInsegne.SuspendLayout();
            this.panelBagnini.SuspendLayout();
            this.panelDispo.SuspendLayout();
            this.SuspendLayout();
            // 
            // Griglia
            // 
            this.Griglia.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Griglia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Griglia.ContextMenuStrip = this.contextMenuStrip1;
            this.Griglia.Location = new System.Drawing.Point(12, 170);
            this.Griglia.Name = "Griglia";
            this.Griglia.Size = new System.Drawing.Size(869, 435);
            this.Griglia.TabIndex = 0;
            this.Griglia.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Griglia_CellContentClick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyToolStripMenuItem,
            this.pasteCtrlVToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(159, 48);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.copyToolStripMenuItem.Text = "&Copia";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.copyToolStripMenuItem_Click);
            // 
            // pasteCtrlVToolStripMenuItem
            // 
            this.pasteCtrlVToolStripMenuItem.Name = "pasteCtrlVToolStripMenuItem";
            this.pasteCtrlVToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
            this.pasteCtrlVToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.pasteCtrlVToolStripMenuItem.Text = "Incolla";
            this.pasteCtrlVToolStripMenuItem.Click += new System.EventHandler(this.pasteCtrlVToolStripMenuItem_Click);
            // 
            // lblDescrizioneFinestra
            // 
            this.lblDescrizioneFinestra.AutoSize = true;
            this.lblDescrizioneFinestra.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescrizioneFinestra.ForeColor = System.Drawing.Color.CadetBlue;
            this.lblDescrizioneFinestra.Location = new System.Drawing.Point(12, 9);
            this.lblDescrizioneFinestra.Name = "lblDescrizioneFinestra";
            this.lblDescrizioneFinestra.Size = new System.Drawing.Size(88, 25);
            this.lblDescrizioneFinestra.TabIndex = 11;
            this.lblDescrizioneFinestra.Text = "Settore";
            // 
            // lblNomeSettore
            // 
            this.lblNomeSettore.AutoSize = true;
            this.lblNomeSettore.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeSettore.ForeColor = System.Drawing.Color.CadetBlue;
            this.lblNomeSettore.Location = new System.Drawing.Point(12, 42);
            this.lblNomeSettore.Name = "lblNomeSettore";
            this.lblNomeSettore.Size = new System.Drawing.Size(88, 25);
            this.lblNomeSettore.TabIndex = 12;
            this.lblNomeSettore.Text = "Settore";
            // 
            // btnSalva
            // 
            this.btnSalva.Location = new System.Drawing.Point(521, 88);
            this.btnSalva.Name = "btnSalva";
            this.btnSalva.Size = new System.Drawing.Size(172, 23);
            this.btnSalva.TabIndex = 13;
            this.btnSalva.Text = "Salva modifiche";
            this.btnSalva.UseVisualStyleBackColor = true;
            this.btnSalva.Click += new System.EventHandler(this.BtnSalvaClick);
            // 
            // cboPosizioni
            // 
            this.cboPosizioni.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPosizioni.FormattingEnabled = true;
            this.cboPosizioni.Location = new System.Drawing.Point(8, 26);
            this.cboPosizioni.Name = "cboPosizioni";
            this.cboPosizioni.Size = new System.Drawing.Size(209, 21);
            this.cboPosizioni.TabIndex = 15;
            // 
            // lblPosizioniDeiPosti
            // 
            this.lblPosizioniDeiPosti.AutoSize = true;
            this.lblPosizioniDeiPosti.Location = new System.Drawing.Point(5, 5);
            this.lblPosizioniDeiPosti.Margin = new System.Windows.Forms.Padding(5);
            this.lblPosizioniDeiPosti.Name = "lblPosizioniDeiPosti";
            this.lblPosizioniDeiPosti.Size = new System.Drawing.Size(289, 13);
            this.lblPosizioniDeiPosti.TabIndex = 16;
            this.lblPosizioniDeiPosti.Text = "Posizioni disponibili (seleziona i posti ed applica la posizione)";
            // 
            // btnApplicaPosizioni
            // 
            this.btnApplicaPosizioni.Location = new System.Drawing.Point(223, 26);
            this.btnApplicaPosizioni.Name = "btnApplicaPosizioni";
            this.btnApplicaPosizioni.Size = new System.Drawing.Size(75, 23);
            this.btnApplicaPosizioni.TabIndex = 19;
            this.btnApplicaPosizioni.Text = "Applica";
            this.btnApplicaPosizioni.UseVisualStyleBackColor = true;
            this.btnApplicaPosizioni.Click += new System.EventHandler(this.BtnApplicaPosizioniClick);
            // 
            // btnApplicaPacchettiPredefiniti
            // 
            this.btnApplicaPacchettiPredefiniti.Location = new System.Drawing.Point(223, 26);
            this.btnApplicaPacchettiPredefiniti.Name = "btnApplicaPacchettiPredefiniti";
            this.btnApplicaPacchettiPredefiniti.Size = new System.Drawing.Size(75, 23);
            this.btnApplicaPacchettiPredefiniti.TabIndex = 21;
            this.btnApplicaPacchettiPredefiniti.Text = "Applica";
            this.btnApplicaPacchettiPredefiniti.UseVisualStyleBackColor = true;
            this.btnApplicaPacchettiPredefiniti.Click += new System.EventHandler(this.BtnApplicaPacchettiPredefinitiClick);
            // 
            // cboPacchetti
            // 
            this.cboPacchetti.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPacchetti.FormattingEnabled = true;
            this.cboPacchetti.Location = new System.Drawing.Point(8, 26);
            this.cboPacchetti.Name = "cboPacchetti";
            this.cboPacchetti.Size = new System.Drawing.Size(209, 21);
            this.cboPacchetti.TabIndex = 20;
            // 
            // lblPacchettiPredefiniti
            // 
            this.lblPacchettiPredefiniti.AutoSize = true;
            this.lblPacchettiPredefiniti.Location = new System.Drawing.Point(5, 5);
            this.lblPacchettiPredefiniti.Margin = new System.Windows.Forms.Padding(5);
            this.lblPacchettiPredefiniti.Name = "lblPacchettiPredefiniti";
            this.lblPacchettiPredefiniti.Size = new System.Drawing.Size(293, 13);
            this.lblPacchettiPredefiniti.TabIndex = 22;
            this.lblPacchettiPredefiniti.Text = "Pacchetti predefiniti (seleziona i posti ed applica il pacchetto)";
            // 
            // panelPosizioni
            // 
            this.panelPosizioni.Controls.Add(this.lblPosizioniDeiPosti);
            this.panelPosizioni.Controls.Add(this.cboPosizioni);
            this.panelPosizioni.Controls.Add(this.btnApplicaPosizioni);
            this.panelPosizioni.Location = new System.Drawing.Point(162, 90);
            this.panelPosizioni.Name = "panelPosizioni";
            this.panelPosizioni.Size = new System.Drawing.Size(313, 62);
            this.panelPosizioni.TabIndex = 23;
            // 
            // panelPacchetti
            // 
            this.panelPacchetti.Controls.Add(this.lblPacchettiPredefiniti);
            this.panelPacchetti.Controls.Add(this.cboPacchetti);
            this.panelPacchetti.Controls.Add(this.btnApplicaPacchettiPredefiniti);
            this.panelPacchetti.Location = new System.Drawing.Point(159, 90);
            this.panelPacchetti.Name = "panelPacchetti";
            this.panelPacchetti.Size = new System.Drawing.Size(313, 65);
            this.panelPacchetti.TabIndex = 24;
            this.panelPacchetti.Visible = false;
            // 
            // radioInsegne
            // 
            this.radioInsegne.AutoSize = true;
            this.radioInsegne.Location = new System.Drawing.Point(12, 88);
            this.radioInsegne.Name = "radioInsegne";
            this.radioInsegne.Size = new System.Drawing.Size(63, 17);
            this.radioInsegne.TabIndex = 25;
            this.radioInsegne.TabStop = true;
            this.radioInsegne.Text = "Insegne";
            this.radioInsegne.UseVisualStyleBackColor = true;
            this.radioInsegne.CheckedChanged += new System.EventHandler(this.SelezioneVisualizzazione);
            // 
            // radioPosizioni
            // 
            this.radioPosizioni.AutoSize = true;
            this.radioPosizioni.Location = new System.Drawing.Point(11, 115);
            this.radioPosizioni.Name = "radioPosizioni";
            this.radioPosizioni.Size = new System.Drawing.Size(66, 17);
            this.radioPosizioni.TabIndex = 26;
            this.radioPosizioni.TabStop = true;
            this.radioPosizioni.Text = "Posizioni";
            this.radioPosizioni.UseVisualStyleBackColor = true;
            this.radioPosizioni.CheckedChanged += new System.EventHandler(this.SelezioneVisualizzazione);
            // 
            // radioPacchetti
            // 
            this.radioPacchetti.AutoSize = true;
            this.radioPacchetti.Location = new System.Drawing.Point(83, 88);
            this.radioPacchetti.Name = "radioPacchetti";
            this.radioPacchetti.Size = new System.Drawing.Size(70, 17);
            this.radioPacchetti.TabIndex = 27;
            this.radioPacchetti.TabStop = true;
            this.radioPacchetti.Text = "Pacchetti";
            this.radioPacchetti.UseVisualStyleBackColor = true;
            this.radioPacchetti.CheckedChanged += new System.EventHandler(this.SelezioneVisualizzazione);
            // 
            // panelInsegne
            // 
            this.panelInsegne.Controls.Add(this.btnApplicaSerie);
            this.panelInsegne.Location = new System.Drawing.Point(162, 88);
            this.panelInsegne.Name = "panelInsegne";
            this.panelInsegne.Size = new System.Drawing.Size(176, 65);
            this.panelInsegne.TabIndex = 28;
            // 
            // btnApplicaSerie
            // 
            this.btnApplicaSerie.Location = new System.Drawing.Point(5, 5);
            this.btnApplicaSerie.Margin = new System.Windows.Forms.Padding(5);
            this.btnApplicaSerie.Name = "btnApplicaSerie";
            this.btnApplicaSerie.Size = new System.Drawing.Size(166, 23);
            this.btnApplicaSerie.TabIndex = 0;
            this.btnApplicaSerie.Text = "Applica serie progressiva";
            this.btnApplicaSerie.UseVisualStyleBackColor = true;
            this.btnApplicaSerie.Click += new System.EventHandler(this.BtnApplicaSerieClick);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(521, 130);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(172, 23);
            this.button1.TabIndex = 29;
            this.button1.Text = "Elimina posti selezionati";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1Click);
            // 
            // radioBagnini
            // 
            this.radioBagnini.AutoSize = true;
            this.radioBagnini.Location = new System.Drawing.Point(83, 114);
            this.radioBagnini.Name = "radioBagnini";
            this.radioBagnini.Size = new System.Drawing.Size(60, 17);
            this.radioBagnini.TabIndex = 30;
            this.radioBagnini.TabStop = true;
            this.radioBagnini.Text = "Bagnini";
            this.radioBagnini.UseVisualStyleBackColor = true;
            this.radioBagnini.CheckedChanged += new System.EventHandler(this.SelezioneVisualizzazione);
            // 
            // panelBagnini
            // 
            this.panelBagnini.Controls.Add(this.label1);
            this.panelBagnini.Controls.Add(this.cboBagnini);
            this.panelBagnini.Controls.Add(this.btnApplicaBagnini);
            this.panelBagnini.Location = new System.Drawing.Point(159, 88);
            this.panelBagnini.Name = "panelBagnini";
            this.panelBagnini.Size = new System.Drawing.Size(313, 65);
            this.panelBagnini.TabIndex = 31;
            this.panelBagnini.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(5, 5);
            this.label1.Margin = new System.Windows.Forms.Padding(5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(284, 13);
            this.label1.TabIndex = 22;
            this.label1.Text = "Bagnini (seleziona i posti ed applica il bagnino competente)";
            // 
            // cboBagnini
            // 
            this.cboBagnini.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBagnini.FormattingEnabled = true;
            this.cboBagnini.Location = new System.Drawing.Point(8, 26);
            this.cboBagnini.Name = "cboBagnini";
            this.cboBagnini.Size = new System.Drawing.Size(209, 21);
            this.cboBagnini.TabIndex = 20;
            // 
            // btnApplicaBagnini
            // 
            this.btnApplicaBagnini.Location = new System.Drawing.Point(223, 26);
            this.btnApplicaBagnini.Name = "btnApplicaBagnini";
            this.btnApplicaBagnini.Size = new System.Drawing.Size(75, 23);
            this.btnApplicaBagnini.TabIndex = 21;
            this.btnApplicaBagnini.Text = "Applica";
            this.btnApplicaBagnini.UseVisualStyleBackColor = true;
            this.btnApplicaBagnini.Click += new System.EventHandler(this.btnApplicaBagnini_Click);
            // 
            // radioInternetDispo
            // 
            this.radioInternetDispo.AutoSize = true;
            this.radioInternetDispo.Location = new System.Drawing.Point(11, 138);
            this.radioInternetDispo.Name = "radioInternetDispo";
            this.radioInternetDispo.Size = new System.Drawing.Size(90, 17);
            this.radioInternetDispo.TabIndex = 32;
            this.radioInternetDispo.TabStop = true;
            this.radioInternetDispo.Text = "Dispo internet";
            this.radioInternetDispo.UseVisualStyleBackColor = true;
            this.radioInternetDispo.CheckedChanged += new System.EventHandler(this.SelezioneVisualizzazione);
            // 
            // panelDispo
            // 
            this.panelDispo.Controls.Add(this.label2);
            this.panelDispo.Controls.Add(this.cboConvenzioni);
            this.panelDispo.Controls.Add(this.btnApplicaConvenzione);
            this.panelDispo.Location = new System.Drawing.Point(159, 88);
            this.panelDispo.Name = "panelDispo";
            this.panelDispo.Size = new System.Drawing.Size(313, 65);
            this.panelDispo.TabIndex = 33;
            this.panelDispo.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 5);
            this.label2.Margin = new System.Windows.Forms.Padding(5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(323, 13);
            this.label2.TabIndex = 22;
            this.label2.Text = "Convenzioni (seleziona i posti ed applica convenzione da abbinare)";
            // 
            // cboConvenzioni
            // 
            this.cboConvenzioni.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboConvenzioni.FormattingEnabled = true;
            this.cboConvenzioni.Location = new System.Drawing.Point(8, 26);
            this.cboConvenzioni.Name = "cboConvenzioni";
            this.cboConvenzioni.Size = new System.Drawing.Size(209, 21);
            this.cboConvenzioni.TabIndex = 20;
            // 
            // btnApplicaConvenzione
            // 
            this.btnApplicaConvenzione.Location = new System.Drawing.Point(223, 26);
            this.btnApplicaConvenzione.Name = "btnApplicaConvenzione";
            this.btnApplicaConvenzione.Size = new System.Drawing.Size(75, 23);
            this.btnApplicaConvenzione.TabIndex = 21;
            this.btnApplicaConvenzione.Text = "Applica";
            this.btnApplicaConvenzione.UseVisualStyleBackColor = true;
            this.btnApplicaConvenzione.Click += new System.EventHandler(this.btnApplicaConvenzione_Click);
            // 
            // DispoInternet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(893, 617);
            this.Controls.Add(this.radioInternetDispo);
            this.Controls.Add(this.radioBagnini);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.radioPacchetti);
            this.Controls.Add(this.radioPosizioni);
            this.Controls.Add(this.radioInsegne);
            this.Controls.Add(this.btnSalva);
            this.Controls.Add(this.lblNomeSettore);
            this.Controls.Add(this.lblDescrizioneFinestra);
            this.Controls.Add(this.Griglia);
            this.Controls.Add(this.panelBagnini);
            this.Controls.Add(this.panelPacchetti);
            this.Controls.Add(this.panelPosizioni);
            this.Controls.Add(this.panelDispo);
            this.Controls.Add(this.panelInsegne);
            this.Name = "DispoInternet";
            this.Text = "Posti Settore";
            this.Load += new System.EventHandler(this.PostiSettore_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Griglia)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.panelPosizioni.ResumeLayout(false);
            this.panelPosizioni.PerformLayout();
            this.panelPacchetti.ResumeLayout(false);
            this.panelPacchetti.PerformLayout();
            this.panelInsegne.ResumeLayout(false);
            this.panelBagnini.ResumeLayout(false);
            this.panelBagnini.PerformLayout();
            this.panelDispo.ResumeLayout(false);
            this.panelDispo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView Griglia;
        private System.Windows.Forms.Label lblDescrizioneFinestra;
        private System.Windows.Forms.Label lblNomeSettore;
        private System.Windows.Forms.Button btnSalva;
        private System.Windows.Forms.ComboBox cboPosizioni;
        private System.Windows.Forms.Label lblPosizioniDeiPosti;
        private System.Windows.Forms.Button btnApplicaPosizioni;
        private System.Windows.Forms.Button btnApplicaPacchettiPredefiniti;
        private System.Windows.Forms.ComboBox cboPacchetti;
        private System.Windows.Forms.Label lblPacchettiPredefiniti;
        private System.Windows.Forms.Panel panelPosizioni;
        private System.Windows.Forms.Panel panelPacchetti;
        private System.Windows.Forms.RadioButton radioInsegne;
        private System.Windows.Forms.RadioButton radioPosizioni;
        private System.Windows.Forms.RadioButton radioPacchetti;
        private System.Windows.Forms.Panel panelInsegne;
        private System.Windows.Forms.Button btnApplicaSerie;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pasteCtrlVToolStripMenuItem;
        private System.Windows.Forms.RadioButton radioBagnini;
        private System.Windows.Forms.Panel panelBagnini;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboBagnini;
        private System.Windows.Forms.Button btnApplicaBagnini;
        private System.Windows.Forms.RadioButton radioInternetDispo;
        private System.Windows.Forms.Panel panelDispo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboConvenzioni;
        private System.Windows.Forms.Button btnApplicaConvenzione;
    }
}