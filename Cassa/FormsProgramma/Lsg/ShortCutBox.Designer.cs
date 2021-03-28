namespace Cassa.FormsProgramma.Lsg
{
    partial class ShortCutBox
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
            this.btnLR = new System.Windows.Forms.Button();
            this.btnLVIP = new System.Windows.Forms.Button();
            this.btnL = new System.Windows.Forms.Button();
            this.btnS = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnLR
            // 
            this.btnLR.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLR.Location = new System.Drawing.Point(88, 50);
            this.btnLR.Name = "btnLR";
            this.btnLR.Size = new System.Drawing.Size(70, 32);
            this.btnLR.TabIndex = 8;
            this.btnLR.Text = "LRiva";
            this.btnLR.UseVisualStyleBackColor = true;
            // 
            // btnLVIP
            // 
            this.btnLVIP.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLVIP.Location = new System.Drawing.Point(12, 50);
            this.btnLVIP.Name = "btnLVIP";
            this.btnLVIP.Size = new System.Drawing.Size(70, 32);
            this.btnLVIP.TabIndex = 9;
            this.btnLVIP.Text = "LVip";
            this.btnLVIP.UseVisualStyleBackColor = true;
            // 
            // btnL
            // 
            this.btnL.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnL.Location = new System.Drawing.Point(12, 12);
            this.btnL.Name = "btnL";
            this.btnL.Size = new System.Drawing.Size(70, 32);
            this.btnL.TabIndex = 6;
            this.btnL.Text = "+ L";
            this.btnL.UseVisualStyleBackColor = true;
            // 
            // btnS
            // 
            this.btnS.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnS.Location = new System.Drawing.Point(88, 12);
            this.btnS.Name = "btnS";
            this.btnS.Size = new System.Drawing.Size(70, 32);
            this.btnS.TabIndex = 7;
            this.btnS.Text = "+ S";
            this.btnS.UseVisualStyleBackColor = true;
            // 
            // ShortCutBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(173, 98);
            this.Controls.Add(this.btnLR);
            this.Controls.Add(this.btnLVIP);
            this.Controls.Add(this.btnL);
            this.Controls.Add(this.btnS);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "ShortCutBox";
            this.Text = "ShortCutBox";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnLR;
        private System.Windows.Forms.Button btnLVIP;
        private System.Windows.Forms.Button btnL;
        private System.Windows.Forms.Button btnS;
    }
}