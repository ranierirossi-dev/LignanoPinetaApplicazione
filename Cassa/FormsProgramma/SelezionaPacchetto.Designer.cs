namespace Cassa.FormsProgramma
{
    partial class SelezionaPacchetto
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
            this.lstPacchetti = new System.Windows.Forms.ListView();
            this.SuspendLayout();
            // 
            // lstPacchetti
            // 
            this.lstPacchetti.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstPacchetti.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstPacchetti.Location = new System.Drawing.Point(12, 12);
            this.lstPacchetti.Name = "lstPacchetti";
            this.lstPacchetti.Size = new System.Drawing.Size(347, 222);
            this.lstPacchetti.TabIndex = 115;
            this.lstPacchetti.UseCompatibleStateImageBehavior = false;
            this.lstPacchetti.SelectedIndexChanged += new System.EventHandler(this.lstPacchetti_SelectedIndexChanged);
            this.lstPacchetti.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstPacchetti_MouseDoubleClick);
            // 
            // SelezionaPacchetto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(371, 246);
            this.Controls.Add(this.lstPacchetti);
            this.Name = "SelezionaPacchetto";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SelezionaPacchetto";
            this.Load += new System.EventHandler(this.SelezionaPacchetto_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lstPacchetti;
    }
}