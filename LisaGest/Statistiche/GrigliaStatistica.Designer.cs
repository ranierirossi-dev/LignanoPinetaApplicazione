namespace DrBeachAdmin.Statistiche
{
    partial class GrigliaStatistica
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
            this.griglia = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnOccGenerale = new System.Windows.Forms.Button();
            this.dtaDal = new System.Windows.Forms.DateTimePicker();
            this.dtaAL = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.btnOccZone = new System.Windows.Forms.Button();
            this.btnOccSettori = new System.Windows.Forms.Button();
            this.btnOccGenPosizioni = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.griglia)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // griglia
            // 
            this.griglia.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.griglia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.griglia.ContextMenuStrip = this.contextMenuStrip1;
            this.griglia.Location = new System.Drawing.Point(15, 128);
            this.griglia.Name = "griglia";
            this.griglia.Size = new System.Drawing.Size(877, 435);
            this.griglia.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(148, 26);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(147, 22);
            this.copyToolStripMenuItem.Text = "&Copia";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.copyToolStripMenuItem_Click);
            // 
            // btnOccGenerale
            // 
            this.btnOccGenerale.Location = new System.Drawing.Point(15, 41);
            this.btnOccGenerale.Name = "btnOccGenerale";
            this.btnOccGenerale.Size = new System.Drawing.Size(139, 23);
            this.btnOccGenerale.TabIndex = 1;
            this.btnOccGenerale.Text = "Occupazione Generale";
            this.btnOccGenerale.UseVisualStyleBackColor = true;
            this.btnOccGenerale.Click += new System.EventHandler(this.btnOccGenerale_Click);
            // 
            // dtaDal
            // 
            this.dtaDal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaDal.Location = new System.Drawing.Point(126, 12);
            this.dtaDal.Name = "dtaDal";
            this.dtaDal.Size = new System.Drawing.Size(103, 20);
            this.dtaDal.TabIndex = 2;
            this.dtaDal.ValueChanged += new System.EventHandler(this.dtaDal_ValueChanged);
            // 
            // dtaAL
            // 
            this.dtaAL.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaAL.Location = new System.Drawing.Point(235, 12);
            this.dtaAL.Name = "dtaAL";
            this.dtaAL.Size = new System.Drawing.Size(99, 20);
            this.dtaAL.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Periodo di riferimento:";
            // 
            // btnOccZone
            // 
            this.btnOccZone.Location = new System.Drawing.Point(160, 41);
            this.btnOccZone.Name = "btnOccZone";
            this.btnOccZone.Size = new System.Drawing.Size(139, 23);
            this.btnOccZone.TabIndex = 5;
            this.btnOccZone.Text = "Occupazione Zone";
            this.btnOccZone.UseVisualStyleBackColor = true;
            this.btnOccZone.Click += new System.EventHandler(this.btnOccZone_Click);
            // 
            // btnOccSettori
            // 
            this.btnOccSettori.Location = new System.Drawing.Point(305, 41);
            this.btnOccSettori.Name = "btnOccSettori";
            this.btnOccSettori.Size = new System.Drawing.Size(139, 23);
            this.btnOccSettori.TabIndex = 6;
            this.btnOccSettori.Text = "Occupazione Settori";
            this.btnOccSettori.UseVisualStyleBackColor = true;
            // 
            // btnOccGenPosizioni
            // 
            this.btnOccGenPosizioni.Location = new System.Drawing.Point(15, 70);
            this.btnOccGenPosizioni.Name = "btnOccGenPosizioni";
            this.btnOccGenPosizioni.Size = new System.Drawing.Size(139, 23);
            this.btnOccGenPosizioni.TabIndex = 7;
            this.btnOccGenPosizioni.Text = "Occ. Generale Posizioni";
            this.btnOccGenPosizioni.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(160, 70);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(139, 23);
            this.button1.TabIndex = 8;
            this.button1.Text = "Occ. Zone Posizioni";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(305, 70);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(139, 23);
            this.button2.TabIndex = 9;
            this.button2.Text = "Occ. Settori Posizioni";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(305, 99);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(139, 23);
            this.button3.TabIndex = 12;
            this.button3.Text = "Occ. Settori Prodotto";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(160, 99);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(139, 23);
            this.button4.TabIndex = 11;
            this.button4.Text = "Occ. Zone Prodotto";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(15, 99);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(139, 23);
            this.button5.TabIndex = 10;
            this.button5.Text = "Occ. Generale Prodotto";
            this.button5.UseVisualStyleBackColor = true;
            // 
            // GrigliaStatistica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(904, 575);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnOccGenPosizioni);
            this.Controls.Add(this.btnOccSettori);
            this.Controls.Add(this.btnOccZone);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtaAL);
            this.Controls.Add(this.dtaDal);
            this.Controls.Add(this.btnOccGenerale);
            this.Controls.Add(this.griglia);
            this.Name = "GrigliaStatistica";
            this.Text = "GrigliaStatistica";
            ((System.ComponentModel.ISupportInitialize)(this.griglia)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView griglia;
        private System.Windows.Forms.Button btnOccGenerale;
        private System.Windows.Forms.DateTimePicker dtaDal;
        private System.Windows.Forms.DateTimePicker dtaAL;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnOccZone;
        private System.Windows.Forms.Button btnOccSettori;
        private System.Windows.Forms.Button btnOccGenPosizioni;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
    }
}