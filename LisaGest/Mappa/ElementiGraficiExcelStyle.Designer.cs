namespace DrBeachAdmin.Mappa
{
    partial class ElementiGraficiExcelStyle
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
            this.btnSave = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.lblNomeSettore = new System.Windows.Forms.Label();
            this.lblDescrizioneFinestra = new System.Windows.Forms.Label();
            this.Griglia = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteCtrlVToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btnPasserellaVerticale = new System.Windows.Forms.Button();
            this.btnPasserelleOrizzontale = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Griglia)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(163, 70);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 42;
            this.btnSave.Text = "Salva";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 70);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(144, 23);
            this.button1.TabIndex = 41;
            this.button1.Text = "Elimina elementi selezionati";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblNomeSettore
            // 
            this.lblNomeSettore.AutoSize = true;
            this.lblNomeSettore.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeSettore.ForeColor = System.Drawing.Color.CadetBlue;
            this.lblNomeSettore.Location = new System.Drawing.Point(12, 42);
            this.lblNomeSettore.Name = "lblNomeSettore";
            this.lblNomeSettore.Size = new System.Drawing.Size(88, 25);
            this.lblNomeSettore.TabIndex = 34;
            this.lblNomeSettore.Text = "Settore";
            // 
            // lblDescrizioneFinestra
            // 
            this.lblDescrizioneFinestra.AutoSize = true;
            this.lblDescrizioneFinestra.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescrizioneFinestra.ForeColor = System.Drawing.Color.CadetBlue;
            this.lblDescrizioneFinestra.Location = new System.Drawing.Point(12, 9);
            this.lblDescrizioneFinestra.Name = "lblDescrizioneFinestra";
            this.lblDescrizioneFinestra.Size = new System.Drawing.Size(437, 25);
            this.lblDescrizioneFinestra.TabIndex = 33;
            this.lblDescrizioneFinestra.Text = "Elementi di grafica all\'interno del settore";
            // 
            // Griglia
            // 
            this.Griglia.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Griglia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Griglia.ContextMenuStrip = this.contextMenuStrip1;
            this.Griglia.Location = new System.Drawing.Point(12, 148);
            this.Griglia.Name = "Griglia";
            this.Griglia.Size = new System.Drawing.Size(1160, 483);
            this.Griglia.TabIndex = 32;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyToolStripMenuItem,
            this.pasteCtrlVToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(151, 48);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(150, 22);
            this.copyToolStripMenuItem.Text = "&Copia";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.CopyToolStripMenuItemClick);
            // 
            // pasteCtrlVToolStripMenuItem
            // 
            this.pasteCtrlVToolStripMenuItem.Name = "pasteCtrlVToolStripMenuItem";
            this.pasteCtrlVToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
            this.pasteCtrlVToolStripMenuItem.Size = new System.Drawing.Size(150, 22);
            this.pasteCtrlVToolStripMenuItem.Text = "Incolla";
            this.pasteCtrlVToolStripMenuItem.Click += new System.EventHandler(this.PasteCtrlVToolStripMenuItemClick);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(390, 99);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(83, 23);
            this.button3.TabIndex = 46;
            this.button3.Text = "- Spazio.vert.";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(301, 99);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(83, 23);
            this.button2.TabIndex = 45;
            this.button2.Text = "- Spazio.orizz.";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnPasserellaVerticale
            // 
            this.btnPasserellaVerticale.Location = new System.Drawing.Point(390, 70);
            this.btnPasserellaVerticale.Name = "btnPasserellaVerticale";
            this.btnPasserellaVerticale.Size = new System.Drawing.Size(83, 23);
            this.btnPasserellaVerticale.TabIndex = 44;
            this.btnPasserellaVerticale.Text = "+ Spazio.vert.";
            this.btnPasserellaVerticale.UseVisualStyleBackColor = true;
            this.btnPasserellaVerticale.Click += new System.EventHandler(this.btnPasserellaVerticale_Click);
            // 
            // btnPasserelleOrizzontale
            // 
            this.btnPasserelleOrizzontale.Location = new System.Drawing.Point(301, 70);
            this.btnPasserelleOrizzontale.Name = "btnPasserelleOrizzontale";
            this.btnPasserelleOrizzontale.Size = new System.Drawing.Size(83, 23);
            this.btnPasserelleOrizzontale.TabIndex = 43;
            this.btnPasserelleOrizzontale.Text = "+ Spazio.orizz.";
            this.btnPasserelleOrizzontale.UseVisualStyleBackColor = true;
            this.btnPasserelleOrizzontale.Click += new System.EventHandler(this.btnPasserelleOrizzontale_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(479, 70);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(135, 23);
            this.button5.TabIndex = 49;
            this.button5.Text = "Ricrea riga impianti";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(479, 99);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(135, 23);
            this.button6.TabIndex = 50;
            this.button6.Text = "Ricrea colonna righe";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // ElementiGraficiExcelStyle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 643);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnPasserellaVerticale);
            this.Controls.Add(this.btnPasserelleOrizzontale);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblNomeSettore);
            this.Controls.Add(this.lblDescrizioneFinestra);
            this.Controls.Add(this.Griglia);
            this.Name = "ElementiGraficiExcelStyle";
            this.Text = "ElementiGraficiExcelStyle";
            this.Load += new System.EventHandler(this.ElementiGraficiExcelStyle_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Griglia)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblNomeSettore;
        private System.Windows.Forms.Label lblDescrizioneFinestra;
        private System.Windows.Forms.DataGridView Griglia;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pasteCtrlVToolStripMenuItem;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnPasserellaVerticale;
        private System.Windows.Forms.Button btnPasserelleOrizzontale;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
    }
}