namespace Cassa
{
    partial class InfoSingoloPagamento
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
            this.lblBuono = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblDataOra
            // 
            this.lblDataOra.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDataOra.Location = new System.Drawing.Point(3, 0);
            this.lblDataOra.Name = "lblDataOra";
            this.lblDataOra.Size = new System.Drawing.Size(92, 22);
            this.lblDataOra.TabIndex = 0;
            this.lblDataOra.Text = "01/01/2015";
            this.lblDataOra.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblImporto
            // 
            this.lblImporto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblImporto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporto.Location = new System.Drawing.Point(101, 0);
            this.lblImporto.Name = "lblImporto";
            this.lblImporto.Size = new System.Drawing.Size(92, 22);
            this.lblImporto.TabIndex = 1;
            this.lblImporto.Text = "1.0000,00";
            this.lblImporto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOperatore
            // 
            this.lblOperatore.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOperatore.Location = new System.Drawing.Point(199, 0);
            this.lblOperatore.Name = "lblOperatore";
            this.lblOperatore.Size = new System.Drawing.Size(92, 22);
            this.lblOperatore.TabIndex = 2;
            this.lblOperatore.Text = "Ranieri Rossi";
            this.lblOperatore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTipo
            // 
            this.lblTipo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTipo.Location = new System.Drawing.Point(3, 22);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(92, 22);
            this.lblTipo.TabIndex = 3;
            this.lblTipo.Text = "Cassa";
            this.lblTipo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblModalita
            // 
            this.lblModalita.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblModalita.Location = new System.Drawing.Point(101, 22);
            this.lblModalita.Name = "lblModalita";
            this.lblModalita.Size = new System.Drawing.Size(92, 22);
            this.lblModalita.TabIndex = 4;
            this.lblModalita.Text = "Contanti";
            this.lblModalita.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBuono
            // 
            this.lblBuono.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBuono.Location = new System.Drawing.Point(199, 22);
            this.lblBuono.Name = "lblBuono";
            this.lblBuono.Size = new System.Drawing.Size(92, 22);
            this.lblBuono.TabIndex = 5;
            this.lblBuono.Text = "XAB";
            this.lblBuono.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Controls.Add(this.lblDataOra, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblBuono, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblImporto, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblModalita, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblOperatore, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblTipo, 0, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(294, 44);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // InfoSingoloPagamento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "InfoSingoloPagamento";
            this.Size = new System.Drawing.Size(300, 50);
            this.Load += new System.EventHandler(this.InfoSingoloPagamento_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblDataOra;
        private System.Windows.Forms.Label lblImporto;
        private System.Windows.Forms.Label lblOperatore;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblModalita;
        private System.Windows.Forms.Label lblBuono;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}
