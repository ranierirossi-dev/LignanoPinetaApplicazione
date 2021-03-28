namespace Cassa.FormsProgramma
{
    partial class RicercaNominativi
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
            this.lvNomi = new System.Windows.Forms.ListView();
            this.txtRicerca = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnConferma = new System.Windows.Forms.Button();
            this.btnCerca = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lvNomi
            // 
            this.lvNomi.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvNomi.Location = new System.Drawing.Point(16, 38);
            this.lvNomi.Name = "lvNomi";
            this.lvNomi.Size = new System.Drawing.Size(530, 219);
            this.lvNomi.TabIndex = 2;
            this.lvNomi.UseCompatibleStateImageBehavior = false;
            this.lvNomi.SelectedIndexChanged += new System.EventHandler(this.lvNomi_SelectedIndexChanged);
            this.lvNomi.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lvNomi_MouseDoubleClick);
            // 
            // txtRicerca
            // 
            this.txtRicerca.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRicerca.Location = new System.Drawing.Point(74, 12);
            this.txtRicerca.Name = "txtRicerca";
            this.txtRicerca.Size = new System.Drawing.Size(429, 20);
            this.txtRicerca.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Ricerca:";
            // 
            // btnConferma
            // 
            this.btnConferma.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConferma.Location = new System.Drawing.Point(471, 263);
            this.btnConferma.Name = "btnConferma";
            this.btnConferma.Size = new System.Drawing.Size(75, 23);
            this.btnConferma.TabIndex = 3;
            this.btnConferma.Text = "Conferma";
            this.btnConferma.UseVisualStyleBackColor = true;
            this.btnConferma.Click += new System.EventHandler(this.BtnConfermaClick);
            // 
            // btnCerca
            // 
            this.btnCerca.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerca.Location = new System.Drawing.Point(509, 12);
            this.btnCerca.Name = "btnCerca";
            this.btnCerca.Size = new System.Drawing.Size(37, 23);
            this.btnCerca.TabIndex = 1;
            this.btnCerca.Text = "...";
            this.btnCerca.UseVisualStyleBackColor = true;
            this.btnCerca.Click += new System.EventHandler(this.BtnCercaClick);
            // 
            // RicercaNominativi
            // 
            this.AcceptButton = this.btnCerca;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(558, 296);
            this.Controls.Add(this.btnCerca);
            this.Controls.Add(this.btnConferma);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtRicerca);
            this.Controls.Add(this.lvNomi);
            this.Name = "RicercaNominativi";
            this.Text = "Ricerca Nominativi";
            this.Load += new System.EventHandler(this.RicercaNominativi_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvNomi;
        private System.Windows.Forms.TextBox txtRicerca;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnConferma;
        private System.Windows.Forms.Button btnCerca;
    }
}