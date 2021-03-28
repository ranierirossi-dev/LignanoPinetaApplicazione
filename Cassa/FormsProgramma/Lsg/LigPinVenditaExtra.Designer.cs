namespace Cassa.FormsProgramma.Lsg
{
    partial class LigPinVenditaExtra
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
            this.dtaAl = new System.Windows.Forms.DateTimePicker();
            this.dtaDal = new System.Windows.Forms.DateTimePicker();
            this.lblGiorni = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.dataRepeater1 = new Microsoft.VisualBasic.PowerPacks.DataRepeater();
            this.infoDettaglio = new Cassa.InfoDettaglioOccupazione();
            this.dataRepeater1.ItemTemplate.SuspendLayout();
            this.dataRepeater1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtaAl
            // 
            this.dtaAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaAl.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaAl.Location = new System.Drawing.Point(130, 12);
            this.dtaAl.Name = "dtaAl";
            this.dtaAl.Size = new System.Drawing.Size(112, 22);
            this.dtaAl.TabIndex = 112;
            this.dtaAl.Value = new System.DateTime(2014, 12, 15, 0, 0, 0, 0);
            // 
            // dtaDal
            // 
            this.dtaDal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaDal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaDal.Location = new System.Drawing.Point(12, 12);
            this.dtaDal.Name = "dtaDal";
            this.dtaDal.Size = new System.Drawing.Size(112, 22);
            this.dtaDal.TabIndex = 111;
            this.dtaDal.Value = new System.DateTime(2014, 12, 15, 0, 0, 0, 0);
            // 
            // lblGiorni
            // 
            this.lblGiorni.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGiorni.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiorni.Location = new System.Drawing.Point(248, 12);
            this.lblGiorni.Name = "lblGiorni";
            this.lblGiorni.Size = new System.Drawing.Size(62, 18);
            this.lblGiorni.TabIndex = 142;
            this.lblGiorni.Text = "...";
            this.lblGiorni.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblID
            // 
            this.lblID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.Location = new System.Drawing.Point(316, 12);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(91, 18);
            this.lblID.TabIndex = 141;
            this.lblID.Text = "...";
            this.lblID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dataRepeater1
            // 
            // 
            // dataRepeater1.ItemTemplate
            // 
            this.dataRepeater1.ItemTemplate.Controls.Add(this.infoDettaglio);
            this.dataRepeater1.ItemTemplate.Size = new System.Drawing.Size(473, 54);
            this.dataRepeater1.Location = new System.Drawing.Point(12, 40);
            this.dataRepeater1.Name = "dataRepeater1";
            this.dataRepeater1.Size = new System.Drawing.Size(481, 343);
            this.dataRepeater1.TabIndex = 143;
            this.dataRepeater1.Text = "dataRepeater1";
            // 
            // infoDettaglio
            // 
            this.infoDettaglio.CanEdit = false;
            this.infoDettaglio.Dettaglio = null;
            this.infoDettaglio.Location = new System.Drawing.Point(4, 4);
            this.infoDettaglio.Name = "infoDettaglio";
            this.infoDettaglio.Size = new System.Drawing.Size(360, 48);
            this.infoDettaglio.TabIndex = 0;
            // 
            // LigPinVenditaExtra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(812, 395);
            this.Controls.Add(this.dataRepeater1);
            this.Controls.Add(this.lblGiorni);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.dtaAl);
            this.Controls.Add(this.dtaDal);
            this.Name = "LigPinVenditaExtra";
            this.Text = "LigPinVenditaExtra";
            this.dataRepeater1.ItemTemplate.ResumeLayout(false);
            this.dataRepeater1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtaAl;
        private System.Windows.Forms.DateTimePicker dtaDal;
        private System.Windows.Forms.Label lblGiorni;
        private System.Windows.Forms.Label lblID;
        private Microsoft.VisualBasic.PowerPacks.DataRepeater dataRepeater1;
        private InfoDettaglioOccupazione infoDettaglio;
    }
}