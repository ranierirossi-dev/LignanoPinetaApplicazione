namespace DrBeachAdmin.Listini
{
    partial class SchedaTariffa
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
            this.btnSave = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.cboListino = new System.Windows.Forms.ComboBox();
            this.lblListino = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.numDivisore = new System.Windows.Forms.NumericUpDown();
            this.lblDivisore = new System.Windows.Forms.Label();
            this.lblImporto = new System.Windows.Forms.Label();
            this.numImporto = new System.Windows.Forms.NumericUpDown();
            this.lblStagionalita = new System.Windows.Forms.Label();
            this.cboStagionalita = new System.Windows.Forms.ComboBox();
            this.lblIntervallo = new System.Windows.Forms.Label();
            this.cboIntervallo = new System.Windows.Forms.ComboBox();
            this.lblPosizione = new System.Windows.Forms.Label();
            this.cboPosizione = new System.Windows.Forms.ComboBox();
            this.lblPacchetto = new System.Windows.Forms.Label();
            this.cboPacchetto = new System.Windows.Forms.ComboBox();
            this.lblTitolo = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDivisore)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numImporto)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(277, 271);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Salva";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.BtnSaveClick);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.cboListino, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblListino, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtId, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblId, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.numDivisore, 1, 7);
            this.tableLayoutPanel1.Controls.Add(this.lblDivisore, 0, 7);
            this.tableLayoutPanel1.Controls.Add(this.lblImporto, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.numImporto, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.lblStagionalita, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.cboStagionalita, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.lblIntervallo, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.cboIntervallo, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.lblPosizione, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.cboPosizione, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.lblPacchetto, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.cboPacchetto, 1, 2);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(11, 54);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 20, 3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 8;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(341, 209);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // cboListino
            // 
            this.cboListino.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboListino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboListino.FormattingEnabled = true;
            this.cboListino.Location = new System.Drawing.Point(123, 29);
            this.cboListino.Name = "cboListino";
            this.cboListino.Size = new System.Drawing.Size(215, 21);
            this.cboListino.TabIndex = 1;
            // 
            // lblListino
            // 
            this.lblListino.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblListino.AutoSize = true;
            this.lblListino.Location = new System.Drawing.Point(3, 29);
            this.lblListino.Margin = new System.Windows.Forms.Padding(3);
            this.lblListino.Name = "lblListino";
            this.lblListino.Size = new System.Drawing.Size(114, 20);
            this.lblListino.TabIndex = 17;
            this.lblListino.Text = "Listino";
            // 
            // txtId
            // 
            this.txtId.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtId.Location = new System.Drawing.Point(123, 3);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new System.Drawing.Size(215, 20);
            this.txtId.TabIndex = 0;
            this.txtId.TabStop = false;
            // 
            // lblId
            // 
            this.lblId.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(3, 3);
            this.lblId.Margin = new System.Windows.Forms.Padding(3);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(114, 20);
            this.lblId.TabIndex = 7;
            this.lblId.Text = "ID";
            // 
            // numDivisore
            // 
            this.numDivisore.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numDivisore.Location = new System.Drawing.Point(123, 185);
            this.numDivisore.Name = "numDivisore";
            this.numDivisore.Size = new System.Drawing.Size(215, 20);
            this.numDivisore.TabIndex = 7;
            // 
            // lblDivisore
            // 
            this.lblDivisore.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDivisore.AutoSize = true;
            this.lblDivisore.Location = new System.Drawing.Point(3, 185);
            this.lblDivisore.Margin = new System.Windows.Forms.Padding(3);
            this.lblDivisore.Name = "lblDivisore";
            this.lblDivisore.Size = new System.Drawing.Size(114, 21);
            this.lblDivisore.TabIndex = 9;
            this.lblDivisore.Text = "Divisore";
            // 
            // lblImporto
            // 
            this.lblImporto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblImporto.AutoSize = true;
            this.lblImporto.Location = new System.Drawing.Point(3, 159);
            this.lblImporto.Margin = new System.Windows.Forms.Padding(3);
            this.lblImporto.Name = "lblImporto";
            this.lblImporto.Size = new System.Drawing.Size(114, 20);
            this.lblImporto.TabIndex = 21;
            this.lblImporto.Text = "Importo";
            // 
            // numImporto
            // 
            this.numImporto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numImporto.DecimalPlaces = 4;
            this.numImporto.Location = new System.Drawing.Point(123, 159);
            this.numImporto.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numImporto.Name = "numImporto";
            this.numImporto.Size = new System.Drawing.Size(215, 20);
            this.numImporto.TabIndex = 6;
            // 
            // lblStagionalita
            // 
            this.lblStagionalita.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStagionalita.AutoSize = true;
            this.lblStagionalita.Location = new System.Drawing.Point(3, 133);
            this.lblStagionalita.Margin = new System.Windows.Forms.Padding(3);
            this.lblStagionalita.Name = "lblStagionalita";
            this.lblStagionalita.Size = new System.Drawing.Size(114, 20);
            this.lblStagionalita.TabIndex = 17;
            this.lblStagionalita.Text = "Stagionalita";
            // 
            // cboStagionalita
            // 
            this.cboStagionalita.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboStagionalita.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStagionalita.FormattingEnabled = true;
            this.cboStagionalita.Location = new System.Drawing.Point(123, 133);
            this.cboStagionalita.Name = "cboStagionalita";
            this.cboStagionalita.Size = new System.Drawing.Size(215, 21);
            this.cboStagionalita.TabIndex = 5;
            // 
            // lblIntervallo
            // 
            this.lblIntervallo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIntervallo.AutoSize = true;
            this.lblIntervallo.Location = new System.Drawing.Point(3, 107);
            this.lblIntervallo.Margin = new System.Windows.Forms.Padding(3);
            this.lblIntervallo.Name = "lblIntervallo";
            this.lblIntervallo.Size = new System.Drawing.Size(114, 20);
            this.lblIntervallo.TabIndex = 19;
            this.lblIntervallo.Text = "Intervallo giorni";
            // 
            // cboIntervallo
            // 
            this.cboIntervallo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboIntervallo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboIntervallo.FormattingEnabled = true;
            this.cboIntervallo.Location = new System.Drawing.Point(123, 107);
            this.cboIntervallo.Name = "cboIntervallo";
            this.cboIntervallo.Size = new System.Drawing.Size(215, 21);
            this.cboIntervallo.TabIndex = 4;
            // 
            // lblPosizione
            // 
            this.lblPosizione.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPosizione.AutoSize = true;
            this.lblPosizione.Location = new System.Drawing.Point(3, 81);
            this.lblPosizione.Margin = new System.Windows.Forms.Padding(3);
            this.lblPosizione.Name = "lblPosizione";
            this.lblPosizione.Size = new System.Drawing.Size(114, 20);
            this.lblPosizione.TabIndex = 24;
            this.lblPosizione.Text = "Posizione";
            // 
            // cboPosizione
            // 
            this.cboPosizione.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboPosizione.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPosizione.FormattingEnabled = true;
            this.cboPosizione.Location = new System.Drawing.Point(123, 81);
            this.cboPosizione.Name = "cboPosizione";
            this.cboPosizione.Size = new System.Drawing.Size(215, 21);
            this.cboPosizione.TabIndex = 3;
            // 
            // lblPacchetto
            // 
            this.lblPacchetto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPacchetto.AutoSize = true;
            this.lblPacchetto.Location = new System.Drawing.Point(3, 55);
            this.lblPacchetto.Margin = new System.Windows.Forms.Padding(3);
            this.lblPacchetto.Name = "lblPacchetto";
            this.lblPacchetto.Size = new System.Drawing.Size(114, 20);
            this.lblPacchetto.TabIndex = 8;
            this.lblPacchetto.Text = "Pacchetto";
            // 
            // cboPacchetto
            // 
            this.cboPacchetto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboPacchetto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPacchetto.FormattingEnabled = true;
            this.cboPacchetto.Location = new System.Drawing.Point(123, 55);
            this.cboPacchetto.Name = "cboPacchetto";
            this.cboPacchetto.Size = new System.Drawing.Size(215, 21);
            this.cboPacchetto.TabIndex = 2;
            // 
            // lblTitolo
            // 
            this.lblTitolo.AutoSize = true;
            this.lblTitolo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitolo.ForeColor = System.Drawing.Color.CadetBlue;
            this.lblTitolo.Location = new System.Drawing.Point(12, 9);
            this.lblTitolo.Name = "lblTitolo";
            this.lblTitolo.Size = new System.Drawing.Size(80, 25);
            this.lblTitolo.TabIndex = 16;
            this.lblTitolo.Text = "Tariffa";
            // 
            // SchedaTariffa
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(364, 306);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.lblTitolo);
            this.MinimumSize = new System.Drawing.Size(345, 345);
            this.Name = "SchedaTariffa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SchedaTariffa";
            this.Load += new System.EventHandler(this.SchedaTariffa_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDivisore)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numImporto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblPacchetto;
        private System.Windows.Forms.ComboBox cboPacchetto;
        private System.Windows.Forms.Label lblDivisore;
        private System.Windows.Forms.Label lblTitolo;
        private System.Windows.Forms.Label lblImporto;
        private System.Windows.Forms.ComboBox cboIntervallo;
        private System.Windows.Forms.Label lblIntervallo;
        private System.Windows.Forms.ComboBox cboStagionalita;
        private System.Windows.Forms.Label lblStagionalita;
        private System.Windows.Forms.ComboBox cboPosizione;
        private System.Windows.Forms.Label lblPosizione;
        private System.Windows.Forms.NumericUpDown numDivisore;
        private System.Windows.Forms.NumericUpDown numImporto;
        private System.Windows.Forms.ComboBox cboListino;
        private System.Windows.Forms.Label lblListino;
    }
}