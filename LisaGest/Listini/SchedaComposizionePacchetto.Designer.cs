namespace DrBeachAdmin.Listini
{
    partial class SchedaComposizionePacchetto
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
            this.lblMateriale = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.lblQta = new System.Windows.Forms.Label();
            this.lblPacchetto = new System.Windows.Forms.Label();
            this.txtPacchetto = new System.Windows.Forms.TextBox();
            this.cboMateriale = new System.Windows.Forms.ComboBox();
            this.numQta = new System.Windows.Forms.NumericUpDown();
            this.lblTitolo = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQta)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(277, 166);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 15;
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
            this.tableLayoutPanel1.Controls.Add(this.lblMateriale, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.txtId, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblId, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblQta, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.lblPacchetto, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtPacchetto, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.cboMateriale, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.numQta, 1, 3);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(11, 54);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 20, 3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(341, 101);
            this.tableLayoutPanel1.TabIndex = 14;
            // 
            // lblMateriale
            // 
            this.lblMateriale.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMateriale.AutoSize = true;
            this.lblMateriale.Location = new System.Drawing.Point(3, 53);
            this.lblMateriale.Margin = new System.Windows.Forms.Padding(3);
            this.lblMateriale.Name = "lblMateriale";
            this.lblMateriale.Size = new System.Drawing.Size(114, 19);
            this.lblMateriale.TabIndex = 11;
            this.lblMateriale.Text = "Materiale";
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
            this.lblId.Size = new System.Drawing.Size(114, 19);
            this.lblId.TabIndex = 7;
            this.lblId.Text = "ID";
            // 
            // lblQta
            // 
            this.lblQta.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblQta.AutoSize = true;
            this.lblQta.Location = new System.Drawing.Point(3, 78);
            this.lblQta.Margin = new System.Windows.Forms.Padding(3);
            this.lblQta.Name = "lblQta";
            this.lblQta.Size = new System.Drawing.Size(114, 20);
            this.lblQta.TabIndex = 10;
            this.lblQta.Text = "Qta";
            // 
            // lblPacchetto
            // 
            this.lblPacchetto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPacchetto.AutoSize = true;
            this.lblPacchetto.Location = new System.Drawing.Point(3, 28);
            this.lblPacchetto.Margin = new System.Windows.Forms.Padding(3);
            this.lblPacchetto.Name = "lblPacchetto";
            this.lblPacchetto.Size = new System.Drawing.Size(114, 19);
            this.lblPacchetto.TabIndex = 8;
            this.lblPacchetto.Text = "Pacchetto";
            // 
            // txtPacchetto
            // 
            this.txtPacchetto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPacchetto.Location = new System.Drawing.Point(123, 28);
            this.txtPacchetto.Name = "txtPacchetto";
            this.txtPacchetto.ReadOnly = true;
            this.txtPacchetto.Size = new System.Drawing.Size(215, 20);
            this.txtPacchetto.TabIndex = 12;
            // 
            // cboMateriale
            // 
            this.cboMateriale.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboMateriale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMateriale.FormattingEnabled = true;
            this.cboMateriale.Location = new System.Drawing.Point(123, 53);
            this.cboMateriale.Name = "cboMateriale";
            this.cboMateriale.Size = new System.Drawing.Size(215, 21);
            this.cboMateriale.TabIndex = 0;
            // 
            // numQta
            // 
            this.numQta.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numQta.Location = new System.Drawing.Point(123, 78);
            this.numQta.Name = "numQta";
            this.numQta.Size = new System.Drawing.Size(215, 20);
            this.numQta.TabIndex = 13;
            // 
            // lblTitolo
            // 
            this.lblTitolo.AutoSize = true;
            this.lblTitolo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitolo.ForeColor = System.Drawing.Color.CadetBlue;
            this.lblTitolo.Location = new System.Drawing.Point(12, 9);
            this.lblTitolo.Name = "lblTitolo";
            this.lblTitolo.Size = new System.Drawing.Size(270, 25);
            this.lblTitolo.TabIndex = 16;
            this.lblTitolo.Text = "Composizione pacchetto";
            // 
            // SchedaComposizionePacchetto
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(364, 201);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.lblTitolo);
            this.MinimumSize = new System.Drawing.Size(280, 240);
            this.Name = "SchedaComposizionePacchetto";
            this.Text = "SchedaComposizionePacchetto";
            this.Load += new System.EventHandler(this.SchedaComposizionePacchetto_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQta)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblMateriale;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblQta;
        private System.Windows.Forms.Label lblPacchetto;
        private System.Windows.Forms.TextBox txtPacchetto;
        private System.Windows.Forms.ComboBox cboMateriale;
        private System.Windows.Forms.NumericUpDown numQta;
        private System.Windows.Forms.Label lblTitolo;
    }
}