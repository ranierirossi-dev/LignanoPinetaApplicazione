namespace Cassa.Ods
{
    partial class ListaPrenotazioni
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
            this.cboConvenzioni = new System.Windows.Forms.ComboBox();
            this.cboSettori = new System.Windows.Forms.ComboBox();
            this.btnCaparreInScadenza = new System.Windows.Forms.Button();
            this.btnPreventivi = new System.Windows.Forms.Button();
            this.dtaDal = new System.Windows.Forms.DateTimePicker();
            this.btnTutto = new System.Windows.Forms.Button();
            this.dgOds = new System.Windows.Forms.DataGridView();
            this.dtaAl = new System.Windows.Forms.DateTimePicker();
            this.btnPreventiviInScadenza = new System.Windows.Forms.Button();
            this.btnSaldate = new System.Windows.Forms.Button();
            this.cboZone = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgOds)).BeginInit();
            this.SuspendLayout();
            // 
            // cboConvenzioni
            // 
            this.cboConvenzioni.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboConvenzioni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboConvenzioni.FormattingEnabled = true;
            this.cboConvenzioni.Location = new System.Drawing.Point(414, 47);
            this.cboConvenzioni.Name = "cboConvenzioni";
            this.cboConvenzioni.Size = new System.Drawing.Size(223, 28);
            this.cboConvenzioni.TabIndex = 15;
            // 
            // cboSettori
            // 
            this.cboSettori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSettori.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSettori.FormattingEnabled = true;
            this.cboSettori.Location = new System.Drawing.Point(208, 47);
            this.cboSettori.Name = "cboSettori";
            this.cboSettori.Size = new System.Drawing.Size(200, 28);
            this.cboSettori.TabIndex = 13;
            this.cboSettori.SelectedIndexChanged += new System.EventHandler(this.cboSettori_SelectedIndexChanged);
            // 
            // btnCaparreInScadenza
            // 
            this.btnCaparreInScadenza.Location = new System.Drawing.Point(643, 12);
            this.btnCaparreInScadenza.Name = "btnCaparreInScadenza";
            this.btnCaparreInScadenza.Size = new System.Drawing.Size(124, 29);
            this.btnCaparreInScadenza.TabIndex = 12;
            this.btnCaparreInScadenza.Text = "Caparre in scadenza";
            this.btnCaparreInScadenza.UseVisualStyleBackColor = true;
            this.btnCaparreInScadenza.Click += new System.EventHandler(this.btnCaparreInScadenza_Click);
            // 
            // btnPreventivi
            // 
            this.btnPreventivi.Location = new System.Drawing.Point(414, 12);
            this.btnPreventivi.Name = "btnPreventivi";
            this.btnPreventivi.Size = new System.Drawing.Size(80, 29);
            this.btnPreventivi.TabIndex = 11;
            this.btnPreventivi.Text = "Preventivi";
            this.btnPreventivi.UseVisualStyleBackColor = true;
            this.btnPreventivi.Click += new System.EventHandler(this.btnPreventivi_Click);
            // 
            // dtaDal
            // 
            this.dtaDal.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaDal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaDal.Location = new System.Drawing.Point(12, 12);
            this.dtaDal.Name = "dtaDal";
            this.dtaDal.Size = new System.Drawing.Size(152, 29);
            this.dtaDal.TabIndex = 10;
            this.dtaDal.ValueChanged += new System.EventHandler(this.dtaDal_ValueChanged);
            // 
            // btnTutto
            // 
            this.btnTutto.Location = new System.Drawing.Point(328, 12);
            this.btnTutto.Name = "btnTutto";
            this.btnTutto.Size = new System.Drawing.Size(80, 29);
            this.btnTutto.TabIndex = 9;
            this.btnTutto.Text = "Tutto";
            this.btnTutto.UseVisualStyleBackColor = true;
            this.btnTutto.Click += new System.EventHandler(this.btnTutto_Click);
            // 
            // dgOds
            // 
            this.dgOds.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgOds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgOds.Location = new System.Drawing.Point(12, 81);
            this.dgOds.Name = "dgOds";
            this.dgOds.Size = new System.Drawing.Size(840, 357);
            this.dgOds.TabIndex = 8;
            // 
            // dtaAl
            // 
            this.dtaAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaAl.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaAl.Location = new System.Drawing.Point(170, 12);
            this.dtaAl.Name = "dtaAl";
            this.dtaAl.Size = new System.Drawing.Size(152, 29);
            this.dtaAl.TabIndex = 16;
            // 
            // btnPreventiviInScadenza
            // 
            this.btnPreventiviInScadenza.Location = new System.Drawing.Point(500, 12);
            this.btnPreventiviInScadenza.Name = "btnPreventiviInScadenza";
            this.btnPreventiviInScadenza.Size = new System.Drawing.Size(137, 29);
            this.btnPreventiviInScadenza.TabIndex = 17;
            this.btnPreventiviInScadenza.Text = "Preventivi in scadenza";
            this.btnPreventiviInScadenza.UseVisualStyleBackColor = true;
            this.btnPreventiviInScadenza.Click += new System.EventHandler(this.btnPreventiviInScadenza_Click);
            // 
            // btnSaldate
            // 
            this.btnSaldate.Location = new System.Drawing.Point(773, 12);
            this.btnSaldate.Name = "btnSaldate";
            this.btnSaldate.Size = new System.Drawing.Size(79, 29);
            this.btnSaldate.TabIndex = 18;
            this.btnSaldate.Text = "Saldate";
            this.btnSaldate.UseVisualStyleBackColor = true;
            this.btnSaldate.Click += new System.EventHandler(this.btnSaldate_Click);
            // 
            // cboZone
            // 
            this.cboZone.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboZone.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboZone.FormattingEnabled = true;
            this.cboZone.Location = new System.Drawing.Point(12, 47);
            this.cboZone.Name = "cboZone";
            this.cboZone.Size = new System.Drawing.Size(190, 28);
            this.cboZone.TabIndex = 19;
            this.cboZone.SelectedIndexChanged += new System.EventHandler(this.cboZone_SelectedIndexChanged);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Location = new System.Drawing.Point(777, 444);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 20;
            this.button1.Text = "Export";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.Location = new System.Drawing.Point(696, 444);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 23;
            this.button2.Text = "Print";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // ListaPrenotazioni
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(864, 479);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cboZone);
            this.Controls.Add(this.btnSaldate);
            this.Controls.Add(this.btnPreventiviInScadenza);
            this.Controls.Add(this.dtaAl);
            this.Controls.Add(this.cboConvenzioni);
            this.Controls.Add(this.cboSettori);
            this.Controls.Add(this.btnCaparreInScadenza);
            this.Controls.Add(this.btnPreventivi);
            this.Controls.Add(this.dtaDal);
            this.Controls.Add(this.btnTutto);
            this.Controls.Add(this.dgOds);
            this.MinimumSize = new System.Drawing.Size(880, 39);
            this.Name = "ListaPrenotazioni";
            this.Text = "Lista Prenotazioni";
            this.Load += new System.EventHandler(this.ListaPrenotazioni_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgOds)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cboConvenzioni;
        private System.Windows.Forms.ComboBox cboSettori;
        private System.Windows.Forms.Button btnCaparreInScadenza;
        private System.Windows.Forms.Button btnPreventivi;
        private System.Windows.Forms.DateTimePicker dtaDal;
        private System.Windows.Forms.Button btnTutto;
        private System.Windows.Forms.DataGridView dgOds;
        private System.Windows.Forms.DateTimePicker dtaAl;
        private System.Windows.Forms.Button btnPreventiviInScadenza;
        private System.Windows.Forms.Button btnSaldate;
        private System.Windows.Forms.ComboBox cboZone;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}