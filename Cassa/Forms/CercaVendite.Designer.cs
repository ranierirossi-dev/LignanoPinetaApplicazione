namespace Cassa.Forms
{
    partial class CercaVendite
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CercaVendite));
            this.btnCerca = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btnConferma = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtRicerca = new System.Windows.Forms.TextBox();
            this.lvNomi = new System.Windows.Forms.ListView();
            this.button1 = new System.Windows.Forms.Button();
            this.btnEsci = new System.Windows.Forms.Button();
            this.chkAnnoCorrente = new System.Windows.Forms.CheckBox();
            this.chkHideConvenzioni = new System.Windows.Forms.CheckBox();
            this.chkCercaNelFuturo = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // btnCerca
            // 
            this.btnCerca.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerca.ImageIndex = 0;
            this.btnCerca.ImageList = this.imageList1;
            this.btnCerca.Location = new System.Drawing.Point(786, 9);
            this.btnCerca.Name = "btnCerca";
            this.btnCerca.Size = new System.Drawing.Size(48, 48);
            this.btnCerca.TabIndex = 5;
            this.btnCerca.UseVisualStyleBackColor = true;
            this.btnCerca.Click += new System.EventHandler(this.btnCerca_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "Search.ico");
            // 
            // btnConferma
            // 
            this.btnConferma.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConferma.Location = new System.Drawing.Point(759, 421);
            this.btnConferma.Name = "btnConferma";
            this.btnConferma.Size = new System.Drawing.Size(75, 23);
            this.btnConferma.TabIndex = 8;
            this.btnConferma.Text = "Conferma";
            this.btnConferma.UseVisualStyleBackColor = true;
            this.btnConferma.Click += new System.EventHandler(this.btnConferma_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "Ricerca:";
            // 
            // txtRicerca
            // 
            this.txtRicerca.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRicerca.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRicerca.Location = new System.Drawing.Point(85, 19);
            this.txtRicerca.Name = "txtRicerca";
            this.txtRicerca.Size = new System.Drawing.Size(695, 26);
            this.txtRicerca.TabIndex = 4;
            // 
            // lvNomi
            // 
            this.lvNomi.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvNomi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvNomi.Location = new System.Drawing.Point(12, 74);
            this.lvNomi.Name = "lvNomi";
            this.lvNomi.Size = new System.Drawing.Size(822, 341);
            this.lvNomi.TabIndex = 7;
            this.lvNomi.UseCompatibleStateImageBehavior = false;
            this.lvNomi.SelectedIndexChanged += new System.EventHandler(this.lvNomi_SelectedIndexChanged);
            this.lvNomi.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lvNomi_MouseDoubleClick);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Location = new System.Drawing.Point(678, 421);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 9;
            this.button1.Text = "Copia";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnEsci
            // 
            this.btnEsci.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnEsci.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnEsci.Location = new System.Drawing.Point(12, 421);
            this.btnEsci.Name = "btnEsci";
            this.btnEsci.Size = new System.Drawing.Size(75, 23);
            this.btnEsci.TabIndex = 10;
            this.btnEsci.Text = "Esci";
            this.btnEsci.UseVisualStyleBackColor = true;
            this.btnEsci.Click += new System.EventHandler(this.btnEsci_Click);
            // 
            // chkAnnoCorrente
            // 
            this.chkAnnoCorrente.AutoSize = true;
            this.chkAnnoCorrente.Checked = true;
            this.chkAnnoCorrente.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAnnoCorrente.Location = new System.Drawing.Point(85, 51);
            this.chkAnnoCorrente.Name = "chkAnnoCorrente";
            this.chkAnnoCorrente.Size = new System.Drawing.Size(116, 17);
            this.chkAnnoCorrente.TabIndex = 11;
            this.chkAnnoCorrente.Text = "Solo anno corrente";
            this.chkAnnoCorrente.UseVisualStyleBackColor = true;
            // 
            // chkHideConvenzioni
            // 
            this.chkHideConvenzioni.AutoSize = true;
            this.chkHideConvenzioni.Checked = true;
            this.chkHideConvenzioni.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHideConvenzioni.Location = new System.Drawing.Point(207, 51);
            this.chkHideConvenzioni.Name = "chkHideConvenzioni";
            this.chkHideConvenzioni.Size = new System.Drawing.Size(131, 17);
            this.chkHideConvenzioni.TabIndex = 12;
            this.chkHideConvenzioni.Text = "Nascondi convenzioni";
            this.chkHideConvenzioni.UseVisualStyleBackColor = true;
            // 
            // chkCercaNelFuturo
            // 
            this.chkCercaNelFuturo.AutoSize = true;
            this.chkCercaNelFuturo.Location = new System.Drawing.Point(344, 51);
            this.chkCercaNelFuturo.Name = "chkCercaNelFuturo";
            this.chkCercaNelFuturo.Size = new System.Drawing.Size(123, 17);
            this.chkCercaNelFuturo.TabIndex = 13;
            this.chkCercaNelFuturo.Text = "Cerca solo nel futuro";
            this.chkCercaNelFuturo.UseVisualStyleBackColor = true;
            // 
            // CercaVendite
            // 
            this.AcceptButton = this.btnCerca;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnEsci;
            this.ClientSize = new System.Drawing.Size(846, 456);
            this.Controls.Add(this.chkCercaNelFuturo);
            this.Controls.Add(this.chkHideConvenzioni);
            this.Controls.Add(this.chkAnnoCorrente);
            this.Controls.Add(this.btnEsci);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnCerca);
            this.Controls.Add(this.btnConferma);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtRicerca);
            this.Controls.Add(this.lvNomi);
            this.Name = "CercaVendite";
            this.Text = "CercaVendite";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CercaVendite_FormClosing);
            this.Load += new System.EventHandler(this.CercaVendite_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCerca;
        private System.Windows.Forms.Button btnConferma;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRicerca;
        private System.Windows.Forms.ListView lvNomi;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnEsci;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.CheckBox chkAnnoCorrente;
        private System.Windows.Forms.CheckBox chkHideConvenzioni;
        private System.Windows.Forms.CheckBox chkCercaNelFuturo;
    }
}