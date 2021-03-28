namespace Cassa.FormsProgramma
{
    partial class SelezionaConvenzione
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
            this.txtRicerca = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lvConvenzione = new System.Windows.Forms.ListView();
            this.SuspendLayout();
            // 
            // txtRicerca
            // 
            this.txtRicerca.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRicerca.Location = new System.Drawing.Point(62, 12);
            this.txtRicerca.Name = "txtRicerca";
            this.txtRicerca.Size = new System.Drawing.Size(442, 20);
            this.txtRicerca.TabIndex = 0;
            this.txtRicerca.TextChanged += new System.EventHandler(this.txtRicerca_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Ricerca";
            // 
            // lvConvenzione
            // 
            this.lvConvenzione.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvConvenzione.Location = new System.Drawing.Point(12, 38);
            this.lvConvenzione.Name = "lvConvenzione";
            this.lvConvenzione.Size = new System.Drawing.Size(492, 227);
            this.lvConvenzione.TabIndex = 2;
            this.lvConvenzione.UseCompatibleStateImageBehavior = false;
            this.lvConvenzione.SelectedIndexChanged += new System.EventHandler(this.lvConvenzione_SelectedIndexChanged);
            // 
            // SelezionaConvenzione
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(516, 277);
            this.Controls.Add(this.lvConvenzione);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtRicerca);
            this.Name = "SelezionaConvenzione";
            this.Text = "SelezionaConvenzione";
            this.Load += new System.EventHandler(this.SelezionaConvenzione_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtRicerca;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListView lvConvenzione;
    }
}