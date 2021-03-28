namespace Cassa
{
    partial class InfoDettaglioOccupazione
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblPacchetto = new System.Windows.Forms.Label();
            this.lblImporto = new System.Windows.Forms.Label();
            this.lblDal = new System.Windows.Forms.Label();
            this.lblPosto = new System.Windows.Forms.Label();
            this.lblAl = new System.Windows.Forms.Label();
            this.lblSettore = new System.Windows.Forms.Label();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.Controls.Add(this.lblPacchetto, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblImporto, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblDal, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblPosto, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblAl, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblSettore, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnEdit, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnDelete, 3, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(308, 48);
            this.tableLayoutPanel1.TabIndex = 7;
            // 
            // lblPacchetto
            // 
            this.lblPacchetto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPacchetto.AutoEllipsis = true;
            this.lblPacchetto.AutoSize = true;
            this.lblPacchetto.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPacchetto.ForeColor = System.Drawing.Color.DarkRed;
            this.lblPacchetto.Location = new System.Drawing.Point(0, 0);
            this.lblPacchetto.Margin = new System.Windows.Forms.Padding(0);
            this.lblPacchetto.Name = "lblPacchetto";
            this.lblPacchetto.Size = new System.Drawing.Size(100, 24);
            this.lblPacchetto.TabIndex = 0;
            this.lblPacchetto.Text = "OLL";
            this.lblPacchetto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblImporto
            // 
            this.lblImporto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblImporto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporto.Location = new System.Drawing.Point(180, 24);
            this.lblImporto.Margin = new System.Windows.Forms.Padding(0);
            this.lblImporto.Name = "lblImporto";
            this.lblImporto.Size = new System.Drawing.Size(103, 24);
            this.lblImporto.TabIndex = 5;
            this.lblImporto.Text = "€ uro";
            this.lblImporto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblImporto.Click += new System.EventHandler(this.lblImporto_Click);
            // 
            // lblDal
            // 
            this.lblDal.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDal.Location = new System.Drawing.Point(100, 0);
            this.lblDal.Margin = new System.Windows.Forms.Padding(0);
            this.lblDal.Name = "lblDal";
            this.lblDal.Size = new System.Drawing.Size(80, 24);
            this.lblDal.TabIndex = 1;
            this.lblDal.Text = "01/07";
            this.lblDal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPosto
            // 
            this.lblPosto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPosto.AutoSize = true;
            this.lblPosto.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPosto.ForeColor = System.Drawing.Color.Green;
            this.lblPosto.Location = new System.Drawing.Point(0, 24);
            this.lblPosto.Margin = new System.Windows.Forms.Padding(0);
            this.lblPosto.Name = "lblPosto";
            this.lblPosto.Size = new System.Drawing.Size(100, 24);
            this.lblPosto.TabIndex = 4;
            this.lblPosto.Text = "posto";
            this.lblPosto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPosto.Click += new System.EventHandler(this.lblPosto_Click);
            // 
            // lblAl
            // 
            this.lblAl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAl.Location = new System.Drawing.Point(100, 24);
            this.lblAl.Margin = new System.Windows.Forms.Padding(0);
            this.lblAl.Name = "lblAl";
            this.lblAl.Size = new System.Drawing.Size(80, 24);
            this.lblAl.TabIndex = 2;
            this.lblAl.Text = "09/08";
            this.lblAl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSettore
            // 
            this.lblSettore.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSettore.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSettore.Location = new System.Drawing.Point(180, 0);
            this.lblSettore.Margin = new System.Windows.Forms.Padding(0);
            this.lblSettore.Name = "lblSettore";
            this.lblSettore.Size = new System.Drawing.Size(103, 24);
            this.lblSettore.TabIndex = 3;
            this.lblSettore.Text = "settore";
            this.lblSettore.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSettore.Click += new System.EventHandler(this.lblSettore_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(283, 0);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(0);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(25, 23);
            this.btnEdit.TabIndex = 6;
            this.btnEdit.Text = "...";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.BtnEditClick);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(283, 24);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(25, 23);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "x";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // InfoDettaglioOccupazione
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "InfoDettaglioOccupazione";
            this.Size = new System.Drawing.Size(308, 48);
            this.Load += new System.EventHandler(this.InfoDettaglioOccupazione_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblPacchetto;
        private System.Windows.Forms.Label lblImporto;
        private System.Windows.Forms.Label lblDal;
        private System.Windows.Forms.Label lblPosto;
        private System.Windows.Forms.Label lblAl;
        private System.Windows.Forms.Label lblSettore;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
    }
}
