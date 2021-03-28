namespace DrBeachAdmin.Anagrafiche
{
    partial class SchedaOperatorePuntiVendita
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
            this.lblOperatore = new System.Windows.Forms.Label();
            this.lblDescrizioneFinestra = new System.Windows.Forms.Label();
            this.lvPuntiVendita = new System.Windows.Forms.ListView();
            this.SuspendLayout();
            // 
            // lblOperatore
            // 
            this.lblOperatore.AutoSize = true;
            this.lblOperatore.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOperatore.ForeColor = System.Drawing.Color.CadetBlue;
            this.lblOperatore.Location = new System.Drawing.Point(17, 34);
            this.lblOperatore.Name = "lblOperatore";
            this.lblOperatore.Size = new System.Drawing.Size(117, 25);
            this.lblOperatore.TabIndex = 23;
            this.lblOperatore.Text = "Operatore";
            // 
            // lblDescrizioneFinestra
            // 
            this.lblDescrizioneFinestra.AutoSize = true;
            this.lblDescrizioneFinestra.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescrizioneFinestra.ForeColor = System.Drawing.Color.CadetBlue;
            this.lblDescrizioneFinestra.Location = new System.Drawing.Point(12, 9);
            this.lblDescrizioneFinestra.Name = "lblDescrizioneFinestra";
            this.lblDescrizioneFinestra.Size = new System.Drawing.Size(394, 25);
            this.lblDescrizioneFinestra.TabIndex = 22;
            this.lblDescrizioneFinestra.Text = "Punti vendita abilitati per l\'operatore";
            // 
            // lvPuntiVendita
            // 
            this.lvPuntiVendita.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvPuntiVendita.CheckBoxes = true;
            this.lvPuntiVendita.Location = new System.Drawing.Point(12, 79);
            this.lvPuntiVendita.Margin = new System.Windows.Forms.Padding(3, 20, 3, 3);
            this.lvPuntiVendita.Name = "lvPuntiVendita";
            this.lvPuntiVendita.Size = new System.Drawing.Size(463, 282);
            this.lvPuntiVendita.TabIndex = 21;
            this.lvPuntiVendita.UseCompatibleStateImageBehavior = false;
            // 
            // SchedaOperatorePuntiVendita
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(487, 373);
            this.Controls.Add(this.lblOperatore);
            this.Controls.Add(this.lblDescrizioneFinestra);
            this.Controls.Add(this.lvPuntiVendita);
            this.Name = "SchedaOperatorePuntiVendita";
            this.Text = "SchedaOperatorePuntiVendita";
            this.Load += new System.EventHandler(this.SchedaOperatorePuntiVendita_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblOperatore;
        private System.Windows.Forms.Label lblDescrizioneFinestra;
        private System.Windows.Forms.ListView lvPuntiVendita;
    }
}