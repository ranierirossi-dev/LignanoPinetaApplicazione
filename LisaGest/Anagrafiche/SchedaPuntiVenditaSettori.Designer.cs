namespace DrBeachAdmin.Anagrafiche
{
    partial class SchedaPuntiVenditaSettori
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
            this.lvSettori = new System.Windows.Forms.ListView();
            this.lblDescrizioneFinestra = new System.Windows.Forms.Label();
            this.lblPuntoVendita = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lvSettori
            // 
            this.lvSettori.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvSettori.CheckBoxes = true;
            this.lvSettori.Location = new System.Drawing.Point(12, 79);
            this.lvSettori.Margin = new System.Windows.Forms.Padding(3, 20, 3, 3);
            this.lvSettori.Name = "lvSettori";
            this.lvSettori.Size = new System.Drawing.Size(433, 293);
            this.lvSettori.TabIndex = 0;
            this.lvSettori.UseCompatibleStateImageBehavior = false;
            // 
            // lblDescrizioneFinestra
            // 
            this.lblDescrizioneFinestra.AutoSize = true;
            this.lblDescrizioneFinestra.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescrizioneFinestra.ForeColor = System.Drawing.Color.CadetBlue;
            this.lblDescrizioneFinestra.Location = new System.Drawing.Point(7, 9);
            this.lblDescrizioneFinestra.Name = "lblDescrizioneFinestra";
            this.lblDescrizioneFinestra.Size = new System.Drawing.Size(341, 25);
            this.lblDescrizioneFinestra.TabIndex = 16;
            this.lblDescrizioneFinestra.Text = "Settori gestiti dal punto vendita";
            // 
            // lblPuntoVendita
            // 
            this.lblPuntoVendita.AutoSize = true;
            this.lblPuntoVendita.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPuntoVendita.ForeColor = System.Drawing.Color.CadetBlue;
            this.lblPuntoVendita.Location = new System.Drawing.Point(12, 34);
            this.lblPuntoVendita.Name = "lblPuntoVendita";
            this.lblPuntoVendita.Size = new System.Drawing.Size(149, 25);
            this.lblPuntoVendita.TabIndex = 20;
            this.lblPuntoVendita.Text = "Convenzione";
            // 
            // SchedaPuntiVenditaSettori
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(457, 384);
            this.Controls.Add(this.lblPuntoVendita);
            this.Controls.Add(this.lblDescrizioneFinestra);
            this.Controls.Add(this.lvSettori);
            this.Name = "SchedaPuntiVenditaSettori";
            this.Text = "SchedaPuntiVenditaSettori";
            this.Load += new System.EventHandler(this.SchedaPuntiVenditaSettori_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvSettori;
        private System.Windows.Forms.Label lblDescrizioneFinestra;
        private System.Windows.Forms.Label lblPuntoVendita;
    }
}