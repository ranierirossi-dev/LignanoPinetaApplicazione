namespace Cassa.Forms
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
            this.txtCodiceLotteria = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.numVoucher = new System.Windows.Forms.NumericUpDown();
            this.btnVoucher = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtVoucher = new System.Windows.Forms.TextBox();
            this.btnPack = new System.Windows.Forms.Button();
            this.txtPack = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.numPack = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numTotale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBonifico)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numContanti)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAssegni)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIncasso)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVoucher)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPack)).BeginInit();
            this.SuspendLayout();
            // 
            // btnConferma
            // 
            this.btnConferma.Location = new System.Drawing.Point(222, 491);
            this.btnConferma.Name = "btnConferma";
            this.btnConferma.Size = new System.Drawing.Size(142, 50);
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
            this.numTotale.Size = new System.Drawing.Size(142, 29);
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
            // numBonifico
            // 
            this.numBonifico.DecimalPlaces = 2;
            this.numBonifico.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numBonifico.Location = new System.Drawing.Point(222, 273);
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
            this.numBonifico.Size = new System.Drawing.Size(142, 29);
            this.numBonifico.TabIndex = 3;
            this.numBonifico.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numBonifico.ValueChanged += new System.EventHandler(this.CalcoloQuadratura);
            // 
            // numContanti
            // 
            this.numContanti.DecimalPlaces = 2;
            this.numContanti.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numContanti.Location = new System.Drawing.Point(222, 111);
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
            this.numContanti.Size = new System.Drawing.Size(142, 29);
            this.numContanti.TabIndex = 0;
            this.numContanti.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numContanti.ValueChanged += new System.EventHandler(this.CalcoloQuadratura);
            // 
            // numAssegni
            // 
            this.numAssegni.DecimalPlaces = 2;
            this.numAssegni.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numAssegni.Location = new System.Drawing.Point(222, 165);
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
            this.numAssegni.Size = new System.Drawing.Size(142, 29);
            this.numAssegni.TabIndex = 1;
            this.numAssegni.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numAssegni.ValueChanged += new System.EventHandler(this.CalcoloQuadratura);
            // 
            // numPos
            // 
            this.numPos.DecimalPlaces = 2;
            this.numPos.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numPos.Location = new System.Drawing.Point(222, 219);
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
            this.numPos.Size = new System.Drawing.Size(142, 29);
            this.numPos.TabIndex = 2;
            this.numPos.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numPos.ValueChanged += new System.EventHandler(this.CalcoloQuadratura);
            // 
            // btnContanti
            // 
            this.btnContanti.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContanti.Image = ((System.Drawing.Image)(resources.GetObject("btnContanti.Image")));
            this.btnContanti.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnContanti.Location = new System.Drawing.Point(12, 101);
            this.btnContanti.Name = "btnContanti";
            this.btnContanti.Size = new System.Drawing.Size(189, 52);
            this.btnContanti.TabIndex = 13;
            this.btnContanti.Text = "Contanti";
            this.btnContanti.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnContanti.UseVisualStyleBackColor = true;
            this.btnContanti.Click += new System.EventHandler(this.BtnContantiClick);
            // 
            // btnAssegni
            // 
            this.btnAssegni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAssegni.Image = ((System.Drawing.Image)(resources.GetObject("btnAssegni.Image")));
            this.btnAssegni.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAssegni.Location = new System.Drawing.Point(12, 155);
            this.btnAssegni.Name = "btnAssegni";
            this.btnAssegni.Size = new System.Drawing.Size(189, 52);
            this.btnAssegni.TabIndex = 14;
            this.btnAssegni.Text = "Assegni";
            this.btnAssegni.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAssegni.UseVisualStyleBackColor = true;
            this.btnAssegni.Click += new System.EventHandler(this.BtnAssegniClick);
            // 
            // btnPos
            // 
            this.btnPos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPos.Image = ((System.Drawing.Image)(resources.GetObject("btnPos.Image")));
            this.btnPos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPos.Location = new System.Drawing.Point(12, 209);
            this.btnPos.Name = "btnPos";
            this.btnPos.Size = new System.Drawing.Size(189, 52);
            this.btnPos.TabIndex = 15;
            this.btnPos.Text = "Pos";
            this.btnPos.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPos.UseVisualStyleBackColor = true;
            this.btnPos.Click += new System.EventHandler(this.BtnPosClick);
            // 
            // btnBonifico
            // 
            this.btnBonifico.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBonifico.Image = ((System.Drawing.Image)(resources.GetObject("btnBonifico.Image")));
            this.btnBonifico.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBonifico.Location = new System.Drawing.Point(12, 263);
            this.btnBonifico.Name = "btnBonifico";
            this.btnBonifico.Size = new System.Drawing.Size(189, 52);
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
            this.numIncasso.Size = new System.Drawing.Size(142, 29);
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
            // txtCodiceLotteria
            // 
            this.txtCodiceLotteria.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCodiceLotteria.Location = new System.Drawing.Point(370, 219);
            this.txtCodiceLotteria.Name = "txtCodiceLotteria";
            this.txtCodiceLotteria.Size = new System.Drawing.Size(170, 29);
            this.txtCodiceLotteria.TabIndex = 17;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(371, 200);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 13);
            this.label3.TabIndex = 18;
            this.label3.Text = "Lotteria degli scontrini";
            // 
            // numVoucher
            // 
            this.numVoucher.DecimalPlaces = 2;
            this.numVoucher.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numVoucher.Location = new System.Drawing.Point(222, 331);
            this.numVoucher.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numVoucher.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.numVoucher.Name = "numVoucher";
            this.numVoucher.Size = new System.Drawing.Size(142, 29);
            this.numVoucher.TabIndex = 19;
            this.numVoucher.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numVoucher.ValueChanged += new System.EventHandler(this.CalcoloQuadratura);
            // 
            // btnVoucher
            // 
            this.btnVoucher.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnVoucher.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVoucher.Image = ((System.Drawing.Image)(resources.GetObject("btnVoucher.Image")));
            this.btnVoucher.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnVoucher.Location = new System.Drawing.Point(12, 321);
            this.btnVoucher.Name = "btnVoucher";
            this.btnVoucher.Size = new System.Drawing.Size(189, 52);
            this.btnVoucher.TabIndex = 20;
            this.btnVoucher.Text = "Voucher";
            this.btnVoucher.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnVoucher.UseVisualStyleBackColor = true;
            this.btnVoucher.Click += new System.EventHandler(this.btnVoucher_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(371, 311);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 13);
            this.label4.TabIndex = 22;
            this.label4.Text = "Lista vouchers";
            // 
            // txtVoucher
            // 
            this.txtVoucher.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVoucher.Location = new System.Drawing.Point(370, 330);
            this.txtVoucher.Name = "txtVoucher";
            this.txtVoucher.Size = new System.Drawing.Size(170, 29);
            this.txtVoucher.TabIndex = 21;
            // 
            // btnPack
            // 
            this.btnPack.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPack.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPack.Image = ((System.Drawing.Image)(resources.GetObject("btnPack.Image")));
            this.btnPack.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPack.Location = new System.Drawing.Point(12, 379);
            this.btnPack.Name = "btnPack";
            this.btnPack.Size = new System.Drawing.Size(189, 52);
            this.btnPack.TabIndex = 23;
            this.btnPack.Text = "Ingressi";
            this.btnPack.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPack.UseVisualStyleBackColor = true;
            this.btnPack.Click += new System.EventHandler(this.btnPack_Click);
            // 
            // txtPack
            // 
            this.txtPack.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPack.Location = new System.Drawing.Point(370, 389);
            this.txtPack.Name = "txtPack";
            this.txtPack.Size = new System.Drawing.Size(170, 29);
            this.txtPack.TabIndex = 24;
            this.txtPack.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(367, 373);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 13);
            this.label5.TabIndex = 25;
            this.label5.Text = "Codice plafond";
            // 
            // numPack
            // 
            this.numPack.DecimalPlaces = 2;
            this.numPack.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numPack.Location = new System.Drawing.Point(222, 390);
            this.numPack.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numPack.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.numPack.Name = "numPack";
            this.numPack.Size = new System.Drawing.Size(142, 29);
            this.numPack.TabIndex = 26;
            this.numPack.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numPack.ValueChanged += new System.EventHandler(this.CalcoloQuadratura);
            // 
            // ModalitaIncassoDenaro
            // 
            this.AcceptButton = this.btnConferma;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(581, 553);
            this.Controls.Add(this.numPack);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtPack);
            this.Controls.Add(this.btnPack);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtVoucher);
            this.Controls.Add(this.numVoucher);
            this.Controls.Add(this.btnVoucher);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtCodiceLotteria);
            this.Controls.Add(this.numBonifico);
            this.Controls.Add(this.numContanti);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numAssegni);
            this.Controls.Add(this.numTotale);
            this.Controls.Add(this.numPos);
            this.Controls.Add(this.btnConferma);
            this.Controls.Add(this.btnContanti);
            this.Controls.Add(this.btnAssegni);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnPos);
            this.Controls.Add(this.numIncasso);
            this.Controls.Add(this.btnBonifico);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "ModalitaIncassoDenaro";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Modalita Incasso Denaro";
            this.Load += new System.EventHandler(this.ModalitaIncassoDenaro_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numTotale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBonifico)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numContanti)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAssegni)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIncasso)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVoucher)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPack)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConferma;
        private System.Windows.Forms.NumericUpDown numTotale;
        private System.Windows.Forms.Label label1;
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
        private System.Windows.Forms.TextBox txtCodiceLotteria;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numVoucher;
        private System.Windows.Forms.Button btnVoucher;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtVoucher;
        private System.Windows.Forms.Button btnPack;
        private System.Windows.Forms.TextBox txtPack;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numPack;
    }
}