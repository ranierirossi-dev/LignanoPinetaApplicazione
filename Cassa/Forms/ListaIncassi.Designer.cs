namespace Cassa.Forms
{
    partial class ListaIncassi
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
            this.button1 = new System.Windows.Forms.Button();
            this.cboPuntovendita = new System.Windows.Forms.ComboBox();
            this.dtaDal = new System.Windows.Forms.DateTimePicker();
            this.dgIncassi = new System.Windows.Forms.DataGridView();
            this.dgModalita = new System.Windows.Forms.DataGridView();
            this.cboOperatori = new System.Windows.Forms.ComboBox();
            this.radioElencoCompleto = new System.Windows.Forms.RadioButton();
            this.radioCassa = new System.Windows.Forms.RadioButton();
            this.radioTipoOperazione = new System.Windows.Forms.RadioButton();
            this.dgTipoOperazione = new System.Windows.Forms.DataGridView();
            this.button2 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgIncassi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgModalita)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgTipoOperazione)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Location = new System.Drawing.Point(691, 521);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 32;
            this.button1.Text = "Export";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cboPuntovendita
            // 
            this.cboPuntovendita.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPuntovendita.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPuntovendita.FormattingEnabled = true;
            this.cboPuntovendita.Location = new System.Drawing.Point(12, 66);
            this.cboPuntovendita.Name = "cboPuntovendita";
            this.cboPuntovendita.Size = new System.Drawing.Size(190, 28);
            this.cboPuntovendita.TabIndex = 31;
            // 
            // dtaDal
            // 
            this.dtaDal.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaDal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaDal.Location = new System.Drawing.Point(12, 12);
            this.dtaDal.Name = "dtaDal";
            this.dtaDal.Size = new System.Drawing.Size(152, 29);
            this.dtaDal.TabIndex = 23;
            this.dtaDal.ValueChanged += new System.EventHandler(this.dtaDal_ValueChanged_1);
            // 
            // dgIncassi
            // 
            this.dgIncassi.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgIncassi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgIncassi.Location = new System.Drawing.Point(12, 100);
            this.dgIncassi.Name = "dgIncassi";
            this.dgIncassi.Size = new System.Drawing.Size(754, 415);
            this.dgIncassi.TabIndex = 21;
            // 
            // dgModalita
            // 
            this.dgModalita.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgModalita.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgModalita.Location = new System.Drawing.Point(12, 100);
            this.dgModalita.Name = "dgModalita";
            this.dgModalita.Size = new System.Drawing.Size(754, 415);
            this.dgModalita.TabIndex = 33;
            // 
            // cboOperatori
            // 
            this.cboOperatori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOperatori.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboOperatori.FormattingEnabled = true;
            this.cboOperatori.Location = new System.Drawing.Point(208, 66);
            this.cboOperatori.Name = "cboOperatori";
            this.cboOperatori.Size = new System.Drawing.Size(190, 28);
            this.cboOperatori.TabIndex = 35;
            this.cboOperatori.SelectedIndexChanged += new System.EventHandler(this.cboOperatori_SelectedIndexChanged_1);
            // 
            // radioElencoCompleto
            // 
            this.radioElencoCompleto.AutoSize = true;
            this.radioElencoCompleto.Location = new System.Drawing.Point(404, 66);
            this.radioElencoCompleto.Name = "radioElencoCompleto";
            this.radioElencoCompleto.Size = new System.Drawing.Size(58, 17);
            this.radioElencoCompleto.TabIndex = 22;
            this.radioElencoCompleto.Text = "Elenco";
            this.radioElencoCompleto.UseVisualStyleBackColor = true;
            // 
            // radioCassa
            // 
            this.radioCassa.AutoSize = true;
            this.radioCassa.Checked = true;
            this.radioCassa.Location = new System.Drawing.Point(468, 66);
            this.radioCassa.Name = "radioCassa";
            this.radioCassa.Size = new System.Drawing.Size(54, 17);
            this.radioCassa.TabIndex = 36;
            this.radioCassa.TabStop = true;
            this.radioCassa.Text = "Cassa";
            this.radioCassa.UseVisualStyleBackColor = true;
            // 
            // radioTipoOperazione
            // 
            this.radioTipoOperazione.AutoSize = true;
            this.radioTipoOperazione.Location = new System.Drawing.Point(528, 66);
            this.radioTipoOperazione.Name = "radioTipoOperazione";
            this.radioTipoOperazione.Size = new System.Drawing.Size(103, 17);
            this.radioTipoOperazione.TabIndex = 37;
            this.radioTipoOperazione.Text = "Tipo Operazione";
            this.radioTipoOperazione.UseVisualStyleBackColor = true;
            // 
            // dgTipoOperazione
            // 
            this.dgTipoOperazione.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgTipoOperazione.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgTipoOperazione.Location = new System.Drawing.Point(12, 100);
            this.dgTipoOperazione.Name = "dgTipoOperazione";
            this.dgTipoOperazione.Size = new System.Drawing.Size(754, 415);
            this.dgTipoOperazione.TabIndex = 34;
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.Location = new System.Drawing.Point(599, 521);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 38;
            this.button2.Text = "Print";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 13);
            this.label1.TabIndex = 39;
            this.label1.Text = "Punto vendita";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(211, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 13);
            this.label2.TabIndex = 40;
            this.label2.Text = "Operatori";
            // 
            // ListaIncassi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(778, 556);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.dgModalita);
            this.Controls.Add(this.radioTipoOperazione);
            this.Controls.Add(this.radioCassa);
            this.Controls.Add(this.radioElencoCompleto);
            this.Controls.Add(this.cboOperatori);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cboPuntovendita);
            this.Controls.Add(this.dtaDal);
            this.Controls.Add(this.dgIncassi);
            this.Controls.Add(this.dgTipoOperazione);
            this.Name = "ListaIncassi";
            this.Text = "ListaIncassi";
            this.Load += new System.EventHandler(this.ListaIncassi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgIncassi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgModalita)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgTipoOperazione)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cboPuntovendita;
        private System.Windows.Forms.DateTimePicker dtaDal;
        private System.Windows.Forms.DataGridView dgIncassi;
        private System.Windows.Forms.DataGridView dgModalita;
        private System.Windows.Forms.ComboBox cboOperatori;
        private System.Windows.Forms.DataGridView dgTipoOperazione;
        private System.Windows.Forms.RadioButton radioElencoCompleto;
        private System.Windows.Forms.RadioButton radioCassa;
        private System.Windows.Forms.RadioButton radioTipoOperazione;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}