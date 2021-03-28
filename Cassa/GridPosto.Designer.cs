namespace Cassa
{
    partial class GridPosto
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
            this.lblItem4 = new System.Windows.Forms.Label();
            this.lblItem1 = new System.Windows.Forms.Label();
            this.lblItem2 = new System.Windows.Forms.Label();
            this.lblItem3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblItem4
            // 
            this.lblItem4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblItem4.Location = new System.Drawing.Point(0, 10);
            this.lblItem4.Margin = new System.Windows.Forms.Padding(0);
            this.lblItem4.Name = "lblItem4";
            this.lblItem4.Size = new System.Drawing.Size(30, 20);
            this.lblItem4.TabIndex = 3;
            this.lblItem4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblItem4.Click += new System.EventHandler(this.LblItemClick);
            this.lblItem4.MouseMove += new System.Windows.Forms.MouseEventHandler(this.LblItemMouseMove);
            // 
            // lblItem1
            // 
            this.lblItem1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblItem1.Location = new System.Drawing.Point(0, 0);
            this.lblItem1.Margin = new System.Windows.Forms.Padding(0);
            this.lblItem1.Name = "lblItem1";
            this.lblItem1.Size = new System.Drawing.Size(10, 10);
            this.lblItem1.TabIndex = 0;
            this.lblItem1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblItem1.Click += new System.EventHandler(this.LblItemClick);
            // 
            // lblItem2
            // 
            this.lblItem2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblItem2.Location = new System.Drawing.Point(10, 0);
            this.lblItem2.Margin = new System.Windows.Forms.Padding(0);
            this.lblItem2.Name = "lblItem2";
            this.lblItem2.Size = new System.Drawing.Size(10, 10);
            this.lblItem2.TabIndex = 1;
            this.lblItem2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblItem2.Click += new System.EventHandler(this.LblItemClick);
            // 
            // lblItem3
            // 
            this.lblItem3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblItem3.Location = new System.Drawing.Point(20, 0);
            this.lblItem3.Margin = new System.Windows.Forms.Padding(0);
            this.lblItem3.Name = "lblItem3";
            this.lblItem3.Size = new System.Drawing.Size(10, 10);
            this.lblItem3.TabIndex = 2;
            this.lblItem3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblItem3.Click += new System.EventHandler(this.LblItemClick);
            // 
            // GridPosto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblItem3);
            this.Controls.Add(this.lblItem2);
            this.Controls.Add(this.lblItem1);
            this.Controls.Add(this.lblItem4);
            this.Name = "GridPosto";
            this.Size = new System.Drawing.Size(30, 30);
            this.Load += new System.EventHandler(this.UserControl1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblItem4;
        private System.Windows.Forms.Label lblItem1;
        private System.Windows.Forms.Label lblItem2;
        private System.Windows.Forms.Label lblItem3;

    }
}
