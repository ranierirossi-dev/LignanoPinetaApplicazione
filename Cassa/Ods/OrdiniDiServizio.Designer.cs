namespace Cassa.Ods
{
    partial class OrdiniDiServizio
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
            this.dgOds = new System.Windows.Forms.DataGridView();
            this.btnArrivi = new System.Windows.Forms.Button();
            this.dtaData = new System.Windows.Forms.DateTimePicker();
            this.btnPresenti = new System.Windows.Forms.Button();
            this.btnPartenze = new System.Windows.Forms.Button();
            this.cboSettori = new System.Windows.Forms.ComboBox();
            this.cboBagnini = new System.Windows.Forms.ComboBox();
            this.cboConvenzioni = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.lblTipoStampa = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgOds)).BeginInit();
            this.SuspendLayout();
            // 
            // dgOds
            // 
            this.dgOds.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgOds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgOds.Location = new System.Drawing.Point(12, 83);
            this.dgOds.Name = "dgOds";
            this.dgOds.Size = new System.Drawing.Size(762, 336);
            this.dgOds.TabIndex = 0;
            // 
            // btnArrivi
            // 
            this.btnArrivi.Location = new System.Drawing.Point(287, 14);
            this.btnArrivi.Name = "btnArrivi";
            this.btnArrivi.Size = new System.Drawing.Size(80, 29);
            this.btnArrivi.TabIndex = 1;
            this.btnArrivi.Text = "Arrivi";
            this.btnArrivi.UseVisualStyleBackColor = true;
            this.btnArrivi.Click += new System.EventHandler(this.button1_Click);
            // 
            // dtaData
            // 
            this.dtaData.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaData.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaData.Location = new System.Drawing.Point(12, 14);
            this.dtaData.Name = "dtaData";
            this.dtaData.Size = new System.Drawing.Size(152, 29);
            this.dtaData.TabIndex = 2;
            this.dtaData.ValueChanged += new System.EventHandler(this.dtaData_ValueChanged);
            // 
            // btnPresenti
            // 
            this.btnPresenti.Location = new System.Drawing.Point(373, 14);
            this.btnPresenti.Name = "btnPresenti";
            this.btnPresenti.Size = new System.Drawing.Size(80, 29);
            this.btnPresenti.TabIndex = 3;
            this.btnPresenti.Text = "Presenti";
            this.btnPresenti.UseVisualStyleBackColor = true;
            this.btnPresenti.Click += new System.EventHandler(this.btnPresenti_Click);
            // 
            // btnPartenze
            // 
            this.btnPartenze.Location = new System.Drawing.Point(459, 14);
            this.btnPartenze.Name = "btnPartenze";
            this.btnPartenze.Size = new System.Drawing.Size(80, 29);
            this.btnPartenze.TabIndex = 4;
            this.btnPartenze.Text = "Partenze";
            this.btnPartenze.UseVisualStyleBackColor = true;
            this.btnPartenze.Click += new System.EventHandler(this.btnPartenze_Click);
            // 
            // cboSettori
            // 
            this.cboSettori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSettori.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSettori.FormattingEnabled = true;
            this.cboSettori.Location = new System.Drawing.Point(12, 49);
            this.cboSettori.Name = "cboSettori";
            this.cboSettori.Size = new System.Drawing.Size(238, 28);
            this.cboSettori.TabIndex = 5;
            this.cboSettori.SelectedIndexChanged += new System.EventHandler(this.cboSettori_SelectedIndexChanged);
            // 
            // cboBagnini
            // 
            this.cboBagnini.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBagnini.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBagnini.FormattingEnabled = true;
            this.cboBagnini.Location = new System.Drawing.Point(256, 49);
            this.cboBagnini.Name = "cboBagnini";
            this.cboBagnini.Size = new System.Drawing.Size(228, 28);
            this.cboBagnini.TabIndex = 6;
            this.cboBagnini.SelectedIndexChanged += new System.EventHandler(this.cboBagnini_SelectedIndexChanged);
            // 
            // cboConvenzioni
            // 
            this.cboConvenzioni.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboConvenzioni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboConvenzioni.FormattingEnabled = true;
            this.cboConvenzioni.Location = new System.Drawing.Point(490, 49);
            this.cboConvenzioni.Name = "cboConvenzioni";
            this.cboConvenzioni.Size = new System.Drawing.Size(228, 28);
            this.cboConvenzioni.TabIndex = 7;
            this.cboConvenzioni.SelectedIndexChanged += new System.EventHandler(this.cboConvenzioni_SelectedIndexChanged);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Location = new System.Drawing.Point(699, 425);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 21;
            this.button1.Text = "Export";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.Location = new System.Drawing.Point(618, 426);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 22;
            this.button2.Text = "Print";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // lblTipoStampa
            // 
            this.lblTipoStampa.AutoSize = true;
            this.lblTipoStampa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoStampa.Location = new System.Drawing.Point(170, 14);
            this.lblTipoStampa.Name = "lblTipoStampa";
            this.lblTipoStampa.Size = new System.Drawing.Size(21, 20);
            this.lblTipoStampa.TabIndex = 23;
            this.lblTipoStampa.Text = "...";
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(545, 14);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(80, 29);
            this.button3.TabIndex = 24;
            this.button3.Text = "Scadenze";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // OrdiniDiServizio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(786, 460);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.lblTipoStampa);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cboConvenzioni);
            this.Controls.Add(this.cboBagnini);
            this.Controls.Add(this.cboSettori);
            this.Controls.Add(this.btnPartenze);
            this.Controls.Add(this.btnPresenti);
            this.Controls.Add(this.dtaData);
            this.Controls.Add(this.btnArrivi);
            this.Controls.Add(this.dgOds);
            this.Name = "OrdiniDiServizio";
            this.Text = "OrdiniDiServizio";
            this.Load += new System.EventHandler(this.OrdiniDiServizio_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgOds)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgOds;
        private System.Windows.Forms.Button btnArrivi;
        private System.Windows.Forms.DateTimePicker dtaData;
        private System.Windows.Forms.Button btnPresenti;
        private System.Windows.Forms.Button btnPartenze;
        private System.Windows.Forms.ComboBox cboSettori;
        private System.Windows.Forms.ComboBox cboBagnini;
        private System.Windows.Forms.ComboBox cboConvenzioni;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label lblTipoStampa;
        private System.Windows.Forms.Button button3;
    }
}