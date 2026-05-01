namespace Cassa.Forms
{
    partial class InputCauzione
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        private void InitializeComponent()
        {
            this.lblTitolo = new System.Windows.Forms.Label();
            this.numImporto = new System.Windows.Forms.NumericUpDown();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnAnnulla = new System.Windows.Forms.Button();
            this.lblEuro = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numImporto)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitolo
            //
            this.lblTitolo.AutoSize = true;
            this.lblTitolo.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblTitolo.Location = new System.Drawing.Point(18, 22);
            this.lblTitolo.Name = "lblTitolo";
            this.lblTitolo.Size = new System.Drawing.Size(146, 18);
            this.lblTitolo.TabIndex = 0;
            this.lblTitolo.Text = "Importo cauzione (€):";
            //
            // numImporto
            //
            this.numImporto.DecimalPlaces = 2;
            this.numImporto.Font = new System.Drawing.Font("Calibri", 14.25F);
            this.numImporto.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            this.numImporto.Location = new System.Drawing.Point(21, 51);
            this.numImporto.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numImporto.Name = "numImporto";
            this.numImporto.Size = new System.Drawing.Size(190, 30);
            this.numImporto.TabIndex = 1;
            this.numImporto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numImporto.ThousandsSeparator = true;
            //
            // lblEuro
            //
            this.lblEuro.AutoSize = true;
            this.lblEuro.Font = new System.Drawing.Font("Calibri", 14.25F);
            this.lblEuro.Location = new System.Drawing.Point(217, 55);
            this.lblEuro.Name = "lblEuro";
            this.lblEuro.Size = new System.Drawing.Size(20, 23);
            this.lblEuro.TabIndex = 4;
            this.lblEuro.Text = "€";
            //
            // btnOk
            //
            this.btnOk.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnOk.Location = new System.Drawing.Point(21, 100);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(100, 35);
            this.btnOk.TabIndex = 2;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            //
            // btnAnnulla
            //
            this.btnAnnulla.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAnnulla.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.btnAnnulla.Location = new System.Drawing.Point(137, 100);
            this.btnAnnulla.Name = "btnAnnulla";
            this.btnAnnulla.Size = new System.Drawing.Size(100, 35);
            this.btnAnnulla.TabIndex = 3;
            this.btnAnnulla.Text = "Annulla";
            this.btnAnnulla.UseVisualStyleBackColor = true;
            //
            // InputCauzione
            //
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnAnnulla;
            this.ClientSize = new System.Drawing.Size(263, 158);
            this.Controls.Add(this.btnAnnulla);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.lblEuro);
            this.Controls.Add(this.numImporto);
            this.Controls.Add(this.lblTitolo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InputCauzione";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Registra cauzione";
            this.Shown += new System.EventHandler(this.InputCauzione_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.numImporto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitolo;
        private System.Windows.Forms.NumericUpDown numImporto;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnAnnulla;
        private System.Windows.Forms.Label lblEuro;
    }
}
