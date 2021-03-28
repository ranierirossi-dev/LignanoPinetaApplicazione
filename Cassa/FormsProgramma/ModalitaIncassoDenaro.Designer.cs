namespace Cassa.FormsProgramma
{
    partial class ModalitaIncassoDenaro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ModalitaIncassoDenaro));
            this.btnConferma = new System.Windows.Forms.Button();
            this.numTotale = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.numBonifico = new System.Windows.Forms.NumericUpDown();
            this.numContanti = new System.Windows.Forms.NumericUpDown();
            this.numAssegni = new System.Windows.Forms.NumericUpDown();
            this.numPos = new System.Windows.Forms.NumericUpDown();
            this.btnContanti = new System.Windows.Forms.Button();
            this.btnAssegni = new System.Windows.Forms.Button();
            this.btnPos = new System.Windows.Forms.Button();
            this.btnBonifico = new System.Windows.Forms.Button();
            this.numIncasso = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numTotale)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBonifico)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numContanti)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAssegni)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIncasso)).BeginInit();
            this.SuspendLayout();
            // 
            // btnConferma
            // 
            this.btnConferma.Location = new System.Drawing.Point(222, 340);
            this.btnConferma.Name = "btnConferma";
            this.btnConferma.Size = new System.Drawing.Size(169, 37);
            this.btnConferma.TabIndex = 2;
            this.btnConferma.Text = "Conferma";
            this.btnConferma.UseVisualStyleBackColor = true;
            this.btnConferma.Click += new System.EventHandler(this.BtnConfermaClick);
            // 
            // numTotale
            // 
            this.numTotale.DecimalPlaces = 2;
            this.numTotale.Enabled = false;
            this.numTotale.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numTotale.Location = new System.Drawing.Point(222, 12);
            this.numTotale.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numTotale.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.numTotale.Name = "numTotale";
            this.numTotale.Size = new System.Drawing.Size(169, 29);
            this.numTotale.TabIndex = 0;
            this.numTotale.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(198, 24);
            this.label1.TabIndex = 3;
            this.label1.Text = "Totale da incassare:";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tableLayoutPanel1.Controls.Add(this.numBonifico, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.numContanti, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.numAssegni, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.numPos, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.btnContanti, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnAssegni, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnPos, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.btnBonifico, 0, 3);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(16, 102);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(375, 218);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // numBonifico
            // 
            this.numBonifico.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numBonifico.DecimalPlaces = 2;
            this.numBonifico.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numBonifico.Location = new System.Drawing.Point(198, 165);
            this.numBonifico.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numBonifico.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.numBonifico.Name = "numBonifico";
            this.numBonifico.Size = new System.Drawing.Size(174, 29);
            this.numBonifico.TabIndex = 3;
            this.numBonifico.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numBonifico.ValueChanged += new System.EventHandler(this.CalcoloQuadratura);
            // 
            // numContanti
            // 
            this.numContanti.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numContanti.DecimalPlaces = 2;
            this.numContanti.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numContanti.Location = new System.Drawing.Point(198, 3);
            this.numContanti.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numContanti.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.numContanti.Name = "numContanti";
            this.numContanti.Size = new System.Drawing.Size(174, 29);
            this.numContanti.TabIndex = 0;
            this.numContanti.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numContanti.ValueChanged += new System.EventHandler(this.CalcoloQuadratura);
            // 
            // numAssegni
            // 
            this.numAssegni.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numAssegni.DecimalPlaces = 2;
            this.numAssegni.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numAssegni.Location = new System.Drawing.Point(198, 57);
            this.numAssegni.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numAssegni.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.numAssegni.Name = "numAssegni";
            this.numAssegni.Size = new System.Drawing.Size(174, 29);
            this.numAssegni.TabIndex = 1;
            this.numAssegni.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numAssegni.ValueChanged += new System.EventHandler(this.CalcoloQuadratura);
            // 
            // numPos
            // 
            this.numPos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numPos.DecimalPlaces = 2;
            this.numPos.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numPos.Location = new System.Drawing.Point(198, 111);
            this.numPos.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numPos.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.numPos.Name = "numPos";
            this.numPos.Size = new System.Drawing.Size(174, 29);
            this.numPos.TabIndex = 2;
            this.numPos.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numPos.ValueChanged += new System.EventHandler(this.CalcoloQuadratura);
            // 
            // btnContanti
            // 
            this.btnContanti.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnContanti.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContanti.Image = ((System.Drawing.Image)(resources.GetObject("btnContanti.Image")));
            this.btnContanti.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnContanti.Location = new System.Drawing.Point(3, 3);
            this.btnContanti.Name = "btnContanti";
            this.btnContanti.Size = new System.Drawing.Size(189, 48);
            this.btnContanti.TabIndex = 13;
            this.btnContanti.Text = "Contanti";
            this.btnContanti.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnContanti.UseVisualStyleBackColor = true;
            this.btnContanti.Click += new System.EventHandler(this.BtnContantiClick);
            // 
            // btnAssegni
            // 
            this.btnAssegni.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAssegni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAssegni.Image = ((System.Drawing.Image)(resources.GetObject("btnAssegni.Image")));
            this.btnAssegni.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAssegni.Location = new System.Drawing.Point(3, 57);
            this.btnAssegni.Name = "btnAssegni";
            this.btnAssegni.Size = new System.Drawing.Size(189, 48);
            this.btnAssegni.TabIndex = 14;
            this.btnAssegni.Text = "Assegni";
            this.btnAssegni.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAssegni.UseVisualStyleBackColor = true;
            this.btnAssegni.Click += new System.EventHandler(this.BtnAssegniClick);
            // 
            // btnPos
            // 
            this.btnPos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPos.Image = ((System.Drawing.Image)(resources.GetObject("btnPos.Image")));
            this.btnPos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPos.Location = new System.Drawing.Point(3, 111);
            this.btnPos.Name = "btnPos";
            this.btnPos.Size = new System.Drawing.Size(189, 48);
            this.btnPos.TabIndex = 15;
            this.btnPos.Text = "Pos";
            this.btnPos.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPos.UseVisualStyleBackColor = true;
            this.btnPos.Click += new System.EventHandler(this.BtnPosClick);
            // 
            // btnBonifico
            // 
            this.btnBonifico.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBonifico.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBonifico.Image = ((System.Drawing.Image)(resources.GetObject("btnBonifico.Image")));
            this.btnBonifico.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBonifico.Location = new System.Drawing.Point(3, 165);
            this.btnBonifico.Name = "btnBonifico";
            this.btnBonifico.Size = new System.Drawing.Size(189, 50);
            this.btnBonifico.TabIndex = 16;
            this.btnBonifico.Text = "Bonifico";
            this.btnBonifico.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnBonifico.UseVisualStyleBackColor = true;
            this.btnBonifico.Click += new System.EventHandler(this.btnBonifico_Click);
            // 
            // numIncasso
            // 
            this.numIncasso.DecimalPlaces = 2;
            this.numIncasso.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numIncasso.Location = new System.Drawing.Point(222, 46);
            this.numIncasso.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numIncasso.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.numIncasso.Name = "numIncasso";
            this.numIncasso.Size = new System.Drawing.Size(169, 29);
            this.numIncasso.TabIndex = 1;
            this.numIncasso.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 24);
            this.label2.TabIndex = 5;
            this.label2.Text = "Incasso:";
            // 
            // ModalitaIncassoDenaro
            // 
            this.AcceptButton = this.btnConferma;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(406, 389);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numTotale);
            this.Controls.Add(this.btnConferma);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numIncasso);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "ModalitaIncassoDenaro";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Modalita Incasso Denaro";
            this.Load += new System.EventHandler(this.ModalitaIncassoDenaro_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numTotale)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numBonifico)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numContanti)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAssegni)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIncasso)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConferma;
        private System.Windows.Forms.NumericUpDown numTotale;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.NumericUpDown numContanti;
        private System.Windows.Forms.NumericUpDown numAssegni;
        private System.Windows.Forms.NumericUpDown numPos;
        private System.Windows.Forms.NumericUpDown numIncasso;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numBonifico;
        private System.Windows.Forms.Button btnContanti;
        private System.Windows.Forms.Button btnAssegni;
        private System.Windows.Forms.Button btnPos;
        private System.Windows.Forms.Button btnBonifico;
    }
}