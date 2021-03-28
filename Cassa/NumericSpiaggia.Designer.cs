namespace Cassa
{
    partial class NumericSpiaggia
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblNumeroGiorni = new System.Windows.Forms.Label();
            this.btnGiorniUp = new System.Windows.Forms.Button();
            this.btnGiorniDown = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn14 = new System.Windows.Forms.Button();
            this.btnMax = new System.Windows.Forms.Button();
            this.btnMin = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblNumeroGiorni
            // 
            this.lblNumeroGiorni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeroGiorni.Location = new System.Drawing.Point(63, 0);
            this.lblNumeroGiorni.Margin = new System.Windows.Forms.Padding(0);
            this.lblNumeroGiorni.Name = "lblNumeroGiorni";
            this.lblNumeroGiorni.Size = new System.Drawing.Size(52, 27);
            this.lblNumeroGiorni.TabIndex = 44;
            this.lblNumeroGiorni.Text = "...";
            this.lblNumeroGiorni.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnGiorniUp
            // 
            this.btnGiorniUp.Location = new System.Drawing.Point(115, 0);
            this.btnGiorniUp.Margin = new System.Windows.Forms.Padding(0);
            this.btnGiorniUp.Name = "btnGiorniUp";
            this.btnGiorniUp.Size = new System.Drawing.Size(35, 29);
            this.btnGiorniUp.TabIndex = 43;
            this.btnGiorniUp.Text = ">";
            this.btnGiorniUp.UseVisualStyleBackColor = true;
            this.btnGiorniUp.Click += new System.EventHandler(this.BtnGiorniUpClick);
            // 
            // btnGiorniDown
            // 
            this.btnGiorniDown.Location = new System.Drawing.Point(28, 0);
            this.btnGiorniDown.Margin = new System.Windows.Forms.Padding(0);
            this.btnGiorniDown.Name = "btnGiorniDown";
            this.btnGiorniDown.Size = new System.Drawing.Size(35, 29);
            this.btnGiorniDown.TabIndex = 42;
            this.btnGiorniDown.Text = "<";
            this.btnGiorniDown.UseVisualStyleBackColor = true;
            this.btnGiorniDown.Click += new System.EventHandler(this.btnGiorniDown_Click);
            // 
            // btn1
            // 
            this.btn1.Location = new System.Drawing.Point(0, 29);
            this.btn1.Margin = new System.Windows.Forms.Padding(0);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(42, 21);
            this.btn1.TabIndex = 45;
            this.btn1.Text = "1";
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.Btn1Click);
            // 
            // btn7
            // 
            this.btn7.Location = new System.Drawing.Point(42, 29);
            this.btn7.Margin = new System.Windows.Forms.Padding(0);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(42, 21);
            this.btn7.TabIndex = 46;
            this.btn7.Text = "7";
            this.btn7.UseVisualStyleBackColor = true;
            this.btn7.Click += new System.EventHandler(this.Btn7Click);
            // 
            // btn14
            // 
            this.btn14.Location = new System.Drawing.Point(84, 29);
            this.btn14.Margin = new System.Windows.Forms.Padding(0);
            this.btn14.Name = "btn14";
            this.btn14.Size = new System.Drawing.Size(42, 21);
            this.btn14.TabIndex = 47;
            this.btn14.Text = "14";
            this.btn14.UseVisualStyleBackColor = true;
            this.btn14.Click += new System.EventHandler(this.Btn14Click);
            // 
            // btnMax
            // 
            this.btnMax.Location = new System.Drawing.Point(150, 0);
            this.btnMax.Margin = new System.Windows.Forms.Padding(0);
            this.btnMax.Name = "btnMax";
            this.btnMax.Size = new System.Drawing.Size(28, 29);
            this.btnMax.TabIndex = 48;
            this.btnMax.Text = ">>";
            this.btnMax.UseVisualStyleBackColor = true;
            this.btnMax.Click += new System.EventHandler(this.BtnMaxClick);
            // 
            // btnMin
            // 
            this.btnMin.Location = new System.Drawing.Point(0, 0);
            this.btnMin.Margin = new System.Windows.Forms.Padding(0);
            this.btnMin.Name = "btnMin";
            this.btnMin.Size = new System.Drawing.Size(28, 29);
            this.btnMin.TabIndex = 49;
            this.btnMin.Text = "<<";
            this.btnMin.UseVisualStyleBackColor = true;
            this.btnMin.Click += new System.EventHandler(this.BtnMinClick);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(126, 29);
            this.button1.Margin = new System.Windows.Forms.Padding(0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(52, 21);
            this.button1.TabIndex = 50;
            this.button1.Text = "Max";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1Click);
            // 
            // NumericSpiaggia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnMin);
            this.Controls.Add(this.btnMax);
            this.Controls.Add(this.btn14);
            this.Controls.Add(this.btn7);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.lblNumeroGiorni);
            this.Controls.Add(this.btnGiorniUp);
            this.Controls.Add(this.btnGiorniDown);
            this.Name = "NumericSpiaggia";
            this.Size = new System.Drawing.Size(330, 70);
            this.Load += new System.EventHandler(this.NumericSpiaggia_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblNumeroGiorni;
        private System.Windows.Forms.Button btnGiorniUp;
        private System.Windows.Forms.Button btnGiorniDown;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn14;
        private System.Windows.Forms.Button btnMax;
        private System.Windows.Forms.Button btnMin;
        private System.Windows.Forms.Button button1;
    }
}
