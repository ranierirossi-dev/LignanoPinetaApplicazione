namespace Cassa.Forms
{
    partial class InputDataSingola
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InputDataSingola));
            this.dtaData = new System.Windows.Forms.DateTimePicker();
            this.lblCaption = new System.Windows.Forms.Label();
            this.btnConferma = new System.Windows.Forms.Button();
            this.btnAnnulla = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnOggi = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.SuspendLayout();
            // 
            // dtaData
            // 
            this.dtaData.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaData.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaData.Location = new System.Drawing.Point(59, 143);
            this.dtaData.Name = "dtaData";
            this.dtaData.Size = new System.Drawing.Size(200, 29);
            this.dtaData.TabIndex = 0;
            // 
            // lblCaption
            // 
            this.lblCaption.AutoEllipsis = true;
            this.lblCaption.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCaption.Location = new System.Drawing.Point(13, 13);
            this.lblCaption.Name = "lblCaption";
            this.lblCaption.Size = new System.Drawing.Size(297, 52);
            this.lblCaption.TabIndex = 1;
            this.lblCaption.Text = "...";
            this.lblCaption.Click += new System.EventHandler(this.lblCaption_Click);
            // 
            // btnConferma
            // 
            this.btnConferma.Location = new System.Drawing.Point(59, 182);
            this.btnConferma.Name = "btnConferma";
            this.btnConferma.Size = new System.Drawing.Size(87, 35);
            this.btnConferma.TabIndex = 2;
            this.btnConferma.Text = "Conferma";
            this.btnConferma.UseVisualStyleBackColor = true;
            this.btnConferma.Click += new System.EventHandler(this.BtnConfermaClick);
            // 
            // btnAnnulla
            // 
            this.btnAnnulla.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAnnulla.Location = new System.Drawing.Point(172, 182);
            this.btnAnnulla.Name = "btnAnnulla";
            this.btnAnnulla.Size = new System.Drawing.Size(87, 35);
            this.btnAnnulla.TabIndex = 3;
            this.btnAnnulla.Text = "Annulla";
            this.btnAnnulla.UseVisualStyleBackColor = true;
            this.btnAnnulla.Click += new System.EventHandler(this.BtnAnnullaClick);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.ImageIndex = 1;
            this.button1.ImageList = this.imageList1;
            this.button1.Location = new System.Drawing.Point(157, 68);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(106, 35);
            this.button1.TabIndex = 154;
            this.button1.Text = "Domani";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnOggi
            // 
            this.btnOggi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOggi.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOggi.ImageIndex = 1;
            this.btnOggi.ImageList = this.imageList1;
            this.btnOggi.Location = new System.Drawing.Point(44, 68);
            this.btnOggi.Name = "btnOggi";
            this.btnOggi.Size = new System.Drawing.Size(87, 35);
            this.btnOggi.TabIndex = 153;
            this.btnOggi.Text = "Oggi";
            this.btnOggi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnOggi.UseVisualStyleBackColor = true;
            this.btnOggi.Click += new System.EventHandler(this.btnOggi_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "Search.ico");
            this.imageList1.Images.SetKeyName(1, "Calendar.ico");
            // 
            // InputDataSingola
            // 
            this.AcceptButton = this.btnConferma;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.CancelButton = this.btnAnnulla;
            this.ClientSize = new System.Drawing.Size(322, 258);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnOggi);
            this.Controls.Add(this.btnAnnulla);
            this.Controls.Add(this.btnConferma);
            this.Controls.Add(this.lblCaption);
            this.Controls.Add(this.dtaData);
            this.Name = "InputDataSingola";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Input Data";
            this.Load += new System.EventHandler(this.InputDataSingola_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtaData;
        private System.Windows.Forms.Label lblCaption;
        private System.Windows.Forms.Button btnConferma;
        private System.Windows.Forms.Button btnAnnulla;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnOggi;
        private System.Windows.Forms.ImageList imageList1;
    }
}