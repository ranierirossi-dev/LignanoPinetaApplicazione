namespace Cassa.Forms
{
    partial class ScontrinoLibero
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
            this.Label2 = new System.Windows.Forms.Label();
            this.numReparto = new System.Windows.Forms.NumericUpDown();
            this.btnStampa = new System.Windows.Forms.Button();
            this.Label1 = new System.Windows.Forms.Label();
            this.txtImporto = new System.Windows.Forms.TextBox();
            this.txtDescrizione = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numReparto)).BeginInit();
            this.SuspendLayout();
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Location = new System.Drawing.Point(224, 120);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(45, 13);
            this.Label2.TabIndex = 10;
            this.Label2.Text = "Reparto";
            // 
            // numReparto
            // 
            this.numReparto.Location = new System.Drawing.Point(285, 120);
            this.numReparto.Name = "numReparto";
            this.numReparto.Size = new System.Drawing.Size(101, 20);
            this.numReparto.TabIndex = 9;
            this.numReparto.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // btnStampa
            // 
            this.btnStampa.Location = new System.Drawing.Point(179, 210);
            this.btnStampa.Name = "btnStampa";
            this.btnStampa.Size = new System.Drawing.Size(100, 51);
            this.btnStampa.TabIndex = 7;
            this.btnStampa.Text = "Incasso Elettronico";
            this.btnStampa.UseVisualStyleBackColor = true;
            this.btnStampa.Click += new System.EventHandler(this.btnStampa_Click);
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Location = new System.Drawing.Point(237, 169);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(42, 13);
            this.Label1.TabIndex = 8;
            this.Label1.Text = "Importo";
            // 
            // txtImporto
            // 
            this.txtImporto.Location = new System.Drawing.Point(285, 166);
            this.txtImporto.Name = "txtImporto";
            this.txtImporto.Size = new System.Drawing.Size(100, 20);
            this.txtImporto.TabIndex = 6;
            // 
            // txtDescrizione
            // 
            this.txtDescrizione.Location = new System.Drawing.Point(12, 12);
            this.txtDescrizione.Multiline = true;
            this.txtDescrizione.Name = "txtDescrizione";
            this.txtDescrizione.Size = new System.Drawing.Size(374, 83);
            this.txtDescrizione.TabIndex = 5;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(285, 210);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 51);
            this.button1.TabIndex = 11;
            this.button1.Text = "Incasso per Contanti";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // ScontrinoLibero
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(407, 282);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.numReparto);
            this.Controls.Add(this.btnStampa);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.txtImporto);
            this.Controls.Add(this.txtDescrizione);
            this.Name = "ScontrinoLibero";
            this.Text = "Scontrino Libero";
            ((System.ComponentModel.ISupportInitialize)(this.numReparto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.NumericUpDown numReparto;
        internal System.Windows.Forms.Button btnStampa;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.TextBox txtImporto;
        internal System.Windows.Forms.TextBox txtDescrizione;
        internal System.Windows.Forms.Button button1;
    }
}