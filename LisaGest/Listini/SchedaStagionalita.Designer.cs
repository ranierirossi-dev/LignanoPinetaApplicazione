namespace DrBeachAdmin.Listini
{
    partial class SchedaStagionalita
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
            this.chkStagionale = new System.Windows.Forms.CheckBox();
            this.numAnno = new System.Windows.Forms.NumericUpDown();
            this.lblAnno = new System.Windows.Forms.Label();
            this.lblStagionale = new System.Windows.Forms.Label();
            this.lblPriorita = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.lblDescrizione = new System.Windows.Forms.Label();
            this.txtDescrizione = new System.Windows.Forms.TextBox();
            this.numPriorita = new System.Windows.Forms.NumericUpDown();
            this.lblTitolo = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAnno)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPriorita)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(277, 189);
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
            this.tableLayoutPanel1.Controls.Add(this.chkStagionale, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.numAnno, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.lblAnno, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.lblStagionale, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.lblPriorita, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.txtId, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblId, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblDescrizione, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtDescrizione, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.numPriorita, 1, 2);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 54);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 20, 3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(340, 126);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // chkStagionale
            // 
            this.chkStagionale.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chkStagionale.AutoSize = true;
            this.chkStagionale.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkStagionale.Location = new System.Drawing.Point(123, 78);
            this.chkStagionale.Name = "chkStagionale";
            this.chkStagionale.Size = new System.Drawing.Size(214, 19);
            this.chkStagionale.TabIndex = 3;
            this.chkStagionale.UseVisualStyleBackColor = true;
            // 
            // numAnno
            // 
            this.numAnno.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numAnno.Location = new System.Drawing.Point(123, 103);
            this.numAnno.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.numAnno.Minimum = new decimal(new int[] {
            2010,
            0,
            0,
            0});
            this.numAnno.Name = "numAnno";
            this.numAnno.Size = new System.Drawing.Size(214, 20);
            this.numAnno.TabIndex = 4;
            this.numAnno.Value = new decimal(new int[] {
            2010,
            0,
            0,
            0});
            // 
            // lblAnno
            // 
            this.lblAnno.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAnno.AutoSize = true;
            this.lblAnno.Location = new System.Drawing.Point(3, 103);
            this.lblAnno.Margin = new System.Windows.Forms.Padding(3);
            this.lblAnno.Name = "lblAnno";
            this.lblAnno.Size = new System.Drawing.Size(114, 20);
            this.lblAnno.TabIndex = 14;
            this.lblAnno.Text = "Anno";
            // 
            // lblStagionale
            // 
            this.lblStagionale.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStagionale.AutoSize = true;
            this.lblStagionale.Location = new System.Drawing.Point(3, 78);
            this.lblStagionale.Margin = new System.Windows.Forms.Padding(3);
            this.lblStagionale.Name = "lblStagionale";
            this.lblStagionale.Size = new System.Drawing.Size(114, 19);
            this.lblStagionale.TabIndex = 14;
            this.lblStagionale.Text = "Stagionale";
            // 
            // lblPriorita
            // 
            this.lblPriorita.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPriorita.AutoSize = true;
            this.lblPriorita.Location = new System.Drawing.Point(3, 53);
            this.lblPriorita.Margin = new System.Windows.Forms.Padding(3);
            this.lblPriorita.Name = "lblPriorita";
            this.lblPriorita.Size = new System.Drawing.Size(114, 19);
            this.lblPriorita.TabIndex = 8;
            this.lblPriorita.Text = "Priorità";
            // 
            // txtId
            // 
            this.txtId.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtId.Location = new System.Drawing.Point(123, 3);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new System.Drawing.Size(214, 20);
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
            // lblDescrizione
            // 
            this.lblDescrizione.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDescrizione.AutoSize = true;
            this.lblDescrizione.Location = new System.Drawing.Point(3, 28);
            this.lblDescrizione.Margin = new System.Windows.Forms.Padding(3);
            this.lblDescrizione.Name = "lblDescrizione";
            this.lblDescrizione.Size = new System.Drawing.Size(114, 19);
            this.lblDescrizione.TabIndex = 2;
            this.lblDescrizione.Text = "Descrizione";
            // 
            // txtDescrizione
            // 
            this.txtDescrizione.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDescrizione.Location = new System.Drawing.Point(123, 28);
            this.txtDescrizione.Name = "txtDescrizione";
            this.txtDescrizione.Size = new System.Drawing.Size(214, 20);
            this.txtDescrizione.TabIndex = 1;
            // 
            // numPriorita
            // 
            this.numPriorita.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numPriorita.Location = new System.Drawing.Point(123, 53);
            this.numPriorita.Name = "numPriorita";
            this.numPriorita.Size = new System.Drawing.Size(214, 20);
            this.numPriorita.TabIndex = 2;
            // 
            // lblTitolo
            // 
            this.lblTitolo.AutoSize = true;
            this.lblTitolo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitolo.ForeColor = System.Drawing.Color.CadetBlue;
            this.lblTitolo.Location = new System.Drawing.Point(12, 9);
            this.lblTitolo.Name = "lblTitolo";
            this.lblTitolo.Size = new System.Drawing.Size(137, 25);
            this.lblTitolo.TabIndex = 13;
            this.lblTitolo.Text = "Stagionalita";
            // 
            // SchedaStagionalita
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(364, 224);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.lblTitolo);
            this.MinimumSize = new System.Drawing.Size(235, 215);
            this.Name = "SchedaStagionalita";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SchedaStagionalita";
            this.Load += new System.EventHandler(this.SchedaStagionalita_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAnno)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPriorita)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblPriorita;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblDescrizione;
        private System.Windows.Forms.TextBox txtDescrizione;
        private System.Windows.Forms.NumericUpDown numPriorita;
        private System.Windows.Forms.Label lblTitolo;
        private System.Windows.Forms.CheckBox chkStagionale;
        private System.Windows.Forms.NumericUpDown numAnno;
        private System.Windows.Forms.Label lblAnno;
        private System.Windows.Forms.Label lblStagionale;
    }
}