namespace Cassa.FormsProgramma.Lsg
{
    partial class ListaStorniPossibili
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
            this.lstStorni = new System.Windows.Forms.ListView();
            this.btnStorna = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lstStorni
            // 
            this.lstStorni.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstStorni.Location = new System.Drawing.Point(12, 53);
            this.lstStorni.Name = "lstStorni";
            this.lstStorni.Size = new System.Drawing.Size(485, 178);
            this.lstStorni.TabIndex = 0;
            this.lstStorni.UseCompatibleStateImageBehavior = false;
            // 
            // btnStorna
            // 
            this.btnStorna.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStorna.Location = new System.Drawing.Point(422, 243);
            this.btnStorna.Name = "btnStorna";
            this.btnStorna.Size = new System.Drawing.Size(75, 23);
            this.btnStorna.TabIndex = 1;
            this.btnStorna.Text = "Storna";
            this.btnStorna.UseVisualStyleBackColor = true;
            this.btnStorna.Click += new System.EventHandler(this.btnStorna_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.CadetBlue;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(327, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Lista storni possibili per la prenotazione";
            // 
            // ListaStorniPossibili
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(509, 278);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnStorna);
            this.Controls.Add(this.lstStorni);
            this.Name = "ListaStorniPossibili";
            this.Text = "ListaStorniPossibili";
            this.Load += new System.EventHandler(this.ListaStorniPossibili_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lstStorni;
        private System.Windows.Forms.Button btnStorna;
        private System.Windows.Forms.Label label1;
    }
}