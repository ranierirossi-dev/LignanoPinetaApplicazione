namespace Cassa
{
    partial class InfoIncasso
    {
        /// <summary> 
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione componenti

        /// <summary> 
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare 
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblDataOra = new System.Windows.Forms.Label();
            this.lblImporto = new System.Windows.Forms.Label();
            this.lblOperatore = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblModalita = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblDataOra
            // 
            this.lblDataOra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDataOra.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataOra.Location = new System.Drawing.Point(167, 0);
            this.lblDataOra.Margin = new System.Windows.Forms.Padding(0);
            this.lblDataOra.Name = "lblDataOra";
            this.lblDataOra.Size = new System.Drawing.Size(132, 20);
            this.lblDataOra.TabIndex = 0;
            this.lblDataOra.Text = "01/01/2015 12:99:00";
            this.lblDataOra.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblImporto
            // 
            this.lblImporto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporto.Location = new System.Drawing.Point(441, 0);
            this.lblImporto.Margin = new System.Windows.Forms.Padding(0);
            this.lblImporto.Name = "lblImporto";
            this.lblImporto.Size = new System.Drawing.Size(94, 20);
            this.lblImporto.TabIndex = 1;
            this.lblImporto.Text = "1.000,00";
            this.lblImporto.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblImporto.Click += new System.EventHandler(this.lblImporto_Click);
            // 
            // lblOperatore
            // 
            this.lblOperatore.AutoEllipsis = true;
            this.lblOperatore.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblOperatore.Location = new System.Drawing.Point(361, 0);
            this.lblOperatore.Margin = new System.Windows.Forms.Padding(0);
            this.lblOperatore.Name = "lblOperatore";
            this.lblOperatore.Size = new System.Drawing.Size(81, 20);
            this.lblOperatore.TabIndex = 2;
            this.lblOperatore.Text = "Ranieri Rossi";
            this.lblOperatore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblOperatore.Click += new System.EventHandler(this.lblOperatore_Click);
            // 
            // lblTipo
            // 
            this.lblTipo.AutoEllipsis = true;
            this.lblTipo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTipo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipo.Location = new System.Drawing.Point(0, 0);
            this.lblTipo.Margin = new System.Windows.Forms.Padding(0);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(167, 20);
            this.lblTipo.TabIndex = 3;
            this.lblTipo.Text = "Cassa";
            this.lblTipo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTipo.Click += new System.EventHandler(this.lblTipo_Click);
            // 
            // lblModalita
            // 
            this.lblModalita.AutoEllipsis = true;
            this.lblModalita.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblModalita.Location = new System.Drawing.Point(299, 0);
            this.lblModalita.Margin = new System.Windows.Forms.Padding(0);
            this.lblModalita.Name = "lblModalita";
            this.lblModalita.Size = new System.Drawing.Size(62, 20);
            this.lblModalita.TabIndex = 4;
            this.lblModalita.Text = "Contanti";
            this.lblModalita.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // InfoIncasso
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.lblOperatore);
            this.Controls.Add(this.lblModalita);
            this.Controls.Add(this.lblImporto);
            this.Controls.Add(this.lblDataOra);
            this.Controls.Add(this.lblTipo);
            this.Name = "InfoIncasso";
            this.Size = new System.Drawing.Size(535, 20);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblDataOra;
        private System.Windows.Forms.Label lblImporto;
        private System.Windows.Forms.Label lblOperatore;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblModalita;
    }
}
