namespace DrBeachAdmin.Anagrafiche
{
    partial class AbbinamentiExcelStyle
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
            this.cboSettori = new System.Windows.Forms.ComboBox();
            this.aggiungi100RigheToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.Griglia)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(423, 68);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 47;
            this.btnSave.Text = "Salva";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.BtnSaveClick);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(504, 68);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(177, 23);
            this.button1.TabIndex = 46;
            this.button1.Text = "Elimina abbinamenti selezionati";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1Click);
            // 
            // lblNomeSettore
            // 
            this.lblNomeSettore.AutoSize = true;
            this.lblNomeSettore.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeSettore.ForeColor = System.Drawing.Color.CadetBlue;
            this.lblNomeSettore.Location = new System.Drawing.Point(12, 42);
            this.lblNomeSettore.Name = "lblNomeSettore";
            this.lblNomeSettore.Size = new System.Drawing.Size(149, 25);
            this.lblNomeSettore.TabIndex = 45;
            this.lblNomeSettore.Text = "Convenzione";
            // 
            // lblDescrizioneFinestra
            // 
            this.lblDescrizioneFinestra.AutoSize = true;
            this.lblDescrizioneFinestra.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescrizioneFinestra.ForeColor = System.Drawing.Color.CadetBlue;
            this.lblDescrizioneFinestra.Location = new System.Drawing.Point(12, 9);
            this.lblDescrizioneFinestra.Name = "lblDescrizioneFinestra";
            this.lblDescrizioneFinestra.Size = new System.Drawing.Size(368, 25);
            this.lblDescrizioneFinestra.TabIndex = 44;
            this.lblDescrizioneFinestra.Text = "Abbinamenti posti -> convenzione";
            // 
            // Griglia
            // 
            this.Griglia.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Griglia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Griglia.ContextMenuStrip = this.contextMenuStrip1;
            this.Griglia.Location = new System.Drawing.Point(12, 99);
            this.Griglia.Name = "Griglia";
            this.Griglia.Size = new System.Drawing.Size(808, 451);
            this.Griglia.TabIndex = 43;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyToolStripMenuItem,
            this.pasteCtrlVToolStripMenuItem,
            this.aggiungi100RigheToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(175, 92);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(150, 22);
            this.copyToolStripMenuItem.Text = "&Copia";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.CopyToolStripMenuItemClick1);
            // 
            // pasteCtrlVToolStripMenuItem
            // 
            this.pasteCtrlVToolStripMenuItem.Name = "pasteCtrlVToolStripMenuItem";
            this.pasteCtrlVToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
            this.pasteCtrlVToolStripMenuItem.Size = new System.Drawing.Size(150, 22);
            this.pasteCtrlVToolStripMenuItem.Text = "Incolla";
            this.pasteCtrlVToolStripMenuItem.Click += new System.EventHandler(this.PasteCtrlVToolStripMenuItemClick1);
            // 
            // cboSettori
            // 
            this.cboSettori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSettori.FormattingEnabled = true;
            this.cboSettori.Location = new System.Drawing.Point(17, 70);
            this.cboSettori.Name = "cboSettori";
            this.cboSettori.Size = new System.Drawing.Size(400, 21);
            this.cboSettori.TabIndex = 48;
            this.cboSettori.SelectedIndexChanged += new System.EventHandler(this.CboSettoriSelectedIndexChanged);
            // 
            // aggiungi100RigheToolStripMenuItem
            // 
            this.aggiungi100RigheToolStripMenuItem.Name = "aggiungi100RigheToolStripMenuItem";
            this.aggiungi100RigheToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.aggiungi100RigheToolStripMenuItem.Text = "Aggiungi 100 righe";
            this.aggiungi100RigheToolStripMenuItem.Click += new System.EventHandler(this.Aggiungi100RigheToolStripMenuItemClick);
            // 
            // AbbinamentiExcelStyle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(832, 562);
            this.Controls.Add(this.cboSettori);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblNomeSettore);
            this.Controls.Add(this.lblDescrizioneFinestra);
            this.Controls.Add(this.Griglia);
            this.Name = "AbbinamentiExcelStyle";
            this.Text = "AbbinamentiExcelStyle";
            this.Load += new System.EventHandler(this.AbbinamentiExcelStyle_Load);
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
        private System.Windows.Forms.ComboBox cboSettori;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pasteCtrlVToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aggiungi100RigheToolStripMenuItem;
    }
}