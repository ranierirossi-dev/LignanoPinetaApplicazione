namespace Cassa.Forms
{
    partial class ListaDaFatturare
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
            this.cboCliente = new System.Windows.Forms.ComboBox();
            this.dgLista = new System.Windows.Forms.DataGridView();
            this.button2 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtaDataFattura = new System.Windows.Forms.DateTimePicker();
            this.txtNumeroFattura = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmdSortRegistrazione = new System.Windows.Forms.Button();
            this.cmdSortArrivo = new System.Windows.Forms.Button();
            this.dtaData = new System.Windows.Forms.DateTimePicker();
            this.chkFiltraData = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgLista)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Location = new System.Drawing.Point(702, 433);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(105, 23);
            this.button1.TabIndex = 32;
            this.button1.Text = "Genera fattura";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cboCliente
            // 
            this.cboCliente.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboCliente.FormattingEnabled = true;
            this.cboCliente.Location = new System.Drawing.Point(164, 84);
            this.cboCliente.Name = "cboCliente";
            this.cboCliente.Size = new System.Drawing.Size(465, 28);
            this.cboCliente.TabIndex = 31;
            this.cboCliente.SelectedIndexChanged += new System.EventHandler(this.cboCliente_SelectedIndexChanged_1);
            // 
            // dgLista
            // 
            this.dgLista.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgLista.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgLista.Location = new System.Drawing.Point(12, 118);
            this.dgLista.Name = "dgLista";
            this.dgLista.Size = new System.Drawing.Size(795, 270);
            this.dgLista.TabIndex = 34;
            this.dgLista.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgLista_CellContentClick);
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.Location = new System.Drawing.Point(608, 432);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 38;
            this.button2.Text = "Print";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(15, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 16);
            this.label1.TabIndex = 39;
            this.label1.Text = "Cliente";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(8, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(371, 20);
            this.label2.TabIndex = 40;
            this.label2.Text = "Elenco delle prenotazioni ancora da fatturare";
            // 
            // dtaDataFattura
            // 
            this.dtaDataFattura.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.dtaDataFattura.Location = new System.Drawing.Point(12, 432);
            this.dtaDataFattura.Name = "dtaDataFattura";
            this.dtaDataFattura.Size = new System.Drawing.Size(200, 20);
            this.dtaDataFattura.TabIndex = 41;
            // 
            // txtNumeroFattura
            // 
            this.txtNumeroFattura.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtNumeroFattura.Location = new System.Drawing.Point(236, 433);
            this.txtNumeroFattura.Name = "txtNumeroFattura";
            this.txtNumeroFattura.Size = new System.Drawing.Size(92, 20);
            this.txtNumeroFattura.TabIndex = 42;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(15, 403);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(186, 16);
            this.label3.TabIndex = 43;
            this.label3.Text = "Data della fattura da generare";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(233, 403);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 16);
            this.label4.TabIndex = 44;
            this.label4.Text = "Numero fattura";
            // 
            // cmdSortRegistrazione
            // 
            this.cmdSortRegistrazione.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdSortRegistrazione.Location = new System.Drawing.Point(635, 84);
            this.cmdSortRegistrazione.Name = "cmdSortRegistrazione";
            this.cmdSortRegistrazione.Size = new System.Drawing.Size(91, 28);
            this.cmdSortRegistrazione.TabIndex = 45;
            this.cmdSortRegistrazione.Text = "Registrazione";
            this.cmdSortRegistrazione.UseVisualStyleBackColor = true;
            // 
            // cmdSortArrivo
            // 
            this.cmdSortArrivo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdSortArrivo.Location = new System.Drawing.Point(732, 84);
            this.cmdSortArrivo.Name = "cmdSortArrivo";
            this.cmdSortArrivo.Size = new System.Drawing.Size(75, 28);
            this.cmdSortArrivo.TabIndex = 46;
            this.cmdSortArrivo.Text = "Arrivo";
            this.cmdSortArrivo.UseVisualStyleBackColor = true;
            // 
            // dtaData
            // 
            this.dtaData.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtaData.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaData.Location = new System.Drawing.Point(12, 84);
            this.dtaData.Name = "dtaData";
            this.dtaData.Size = new System.Drawing.Size(124, 26);
            this.dtaData.TabIndex = 47;
            // 
            // chkFiltraData
            // 
            this.chkFiltraData.AutoSize = true;
            this.chkFiltraData.Location = new System.Drawing.Point(143, 92);
            this.chkFiltraData.Name = "chkFiltraData";
            this.chkFiltraData.Size = new System.Drawing.Size(15, 14);
            this.chkFiltraData.TabIndex = 48;
            this.chkFiltraData.UseVisualStyleBackColor = true;
            // 
            // ListaDaFatturare
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(819, 468);
            this.Controls.Add(this.chkFiltraData);
            this.Controls.Add(this.dtaData);
            this.Controls.Add(this.cmdSortArrivo);
            this.Controls.Add(this.cmdSortRegistrazione);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtNumeroFattura);
            this.Controls.Add(this.dtaDataFattura);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cboCliente);
            this.Controls.Add(this.dgLista);
            this.Name = "ListaDaFatturare";
            this.Text = "ListaIncassi";
            this.Load += new System.EventHandler(this.ListaIncassi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgLista)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cboCliente;
        private System.Windows.Forms.DataGridView dgLista;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtaDataFattura;
        private System.Windows.Forms.TextBox txtNumeroFattura;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button cmdSortRegistrazione;
        private System.Windows.Forms.Button cmdSortArrivo;
        private System.Windows.Forms.DateTimePicker dtaData;
        private System.Windows.Forms.CheckBox chkFiltraData;
    }
}