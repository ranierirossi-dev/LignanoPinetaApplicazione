namespace Cassa.Forms.Lsg
{
    partial class PianoOmbrelloni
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
            this.cboSettori = new System.Windows.Forms.ComboBox();
            this.picPiano = new System.Windows.Forms.PictureBox();
            this.picPosti = new System.Windows.Forms.PictureBox();
            this.dtaDal = new System.Windows.Forms.DateTimePicker();
            this.btnGiu = new System.Windows.Forms.Button();
            this.btnSu = new System.Windows.Forms.Button();
            this.btnLeft = new System.Windows.Forms.Button();
            this.btnRight = new System.Windows.Forms.Button();
            this.picGiorni = new System.Windows.Forms.PictureBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.btnAggiorna = new System.Windows.Forms.Button();
            this.splitContainerPiano = new System.Windows.Forms.SplitContainer();
            this.button1 = new System.Windows.Forms.Button();
            this.dtaAl = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.chkNascondiOccupati = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.picPiano)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPosti)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGiorni)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerPiano)).BeginInit();
            this.splitContainerPiano.Panel1.SuspendLayout();
            this.splitContainerPiano.Panel2.SuspendLayout();
            this.splitContainerPiano.SuspendLayout();
            this.SuspendLayout();
            // 
            // cboSettori
            // 
            this.cboSettori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSettori.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSettori.FormattingEnabled = true;
            this.cboSettori.Location = new System.Drawing.Point(19, 12);
            this.cboSettori.Name = "cboSettori";
            this.cboSettori.Size = new System.Drawing.Size(422, 28);
            this.cboSettori.TabIndex = 0;
            this.cboSettori.SelectedIndexChanged += new System.EventHandler(this.CboSettoriSelectedIndexChanged);
            // 
            // picPiano
            // 
            this.picPiano.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picPiano.Location = new System.Drawing.Point(3, 3);
            this.picPiano.Name = "picPiano";
            this.picPiano.Size = new System.Drawing.Size(732, 346);
            this.picPiano.TabIndex = 2;
            this.picPiano.TabStop = false;
            // 
            // picPosti
            // 
            this.picPosti.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picPosti.Location = new System.Drawing.Point(3, 3);
            this.picPosti.Name = "picPosti";
            this.picPosti.Size = new System.Drawing.Size(174, 346);
            this.picPosti.TabIndex = 3;
            this.picPosti.TabStop = false;
            // 
            // dtaDal
            // 
            this.dtaDal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaDal.Location = new System.Drawing.Point(203, 46);
            this.dtaDal.Name = "dtaDal";
            this.dtaDal.Size = new System.Drawing.Size(105, 20);
            this.dtaDal.TabIndex = 4;
            this.dtaDal.Value = new System.DateTime(2100, 6, 7, 0, 0, 0, 0);
            this.dtaDal.ValueChanged += new System.EventHandler(this.dtaDal_ValueChanged);
            // 
            // btnGiu
            // 
            this.btnGiu.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGiu.Location = new System.Drawing.Point(577, 12);
            this.btnGiu.Name = "btnGiu";
            this.btnGiu.Size = new System.Drawing.Size(48, 57);
            this.btnGiu.TabIndex = 5;
            this.btnGiu.Text = "Giù";
            this.btnGiu.UseVisualStyleBackColor = true;
            this.btnGiu.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnSu
            // 
            this.btnSu.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSu.Location = new System.Drawing.Point(631, 12);
            this.btnSu.Name = "btnSu";
            this.btnSu.Size = new System.Drawing.Size(48, 57);
            this.btnSu.TabIndex = 6;
            this.btnSu.Text = "Su";
            this.btnSu.UseVisualStyleBackColor = true;
            this.btnSu.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnLeft
            // 
            this.btnLeft.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLeft.Location = new System.Drawing.Point(685, 12);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(48, 57);
            this.btnLeft.TabIndex = 7;
            this.btnLeft.Text = "<";
            this.btnLeft.UseVisualStyleBackColor = true;
            this.btnLeft.Click += new System.EventHandler(this.btnLeft_Click);
            // 
            // btnRight
            // 
            this.btnRight.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRight.Location = new System.Drawing.Point(739, 12);
            this.btnRight.Name = "btnRight";
            this.btnRight.Size = new System.Drawing.Size(48, 57);
            this.btnRight.TabIndex = 8;
            this.btnRight.Text = ">";
            this.btnRight.UseVisualStyleBackColor = true;
            this.btnRight.Click += new System.EventHandler(this.BtnRightClick);
            // 
            // picGiorni
            // 
            this.picGiorni.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picGiorni.Location = new System.Drawing.Point(3, 3);
            this.picGiorni.Name = "picGiorni";
            this.picGiorni.Size = new System.Drawing.Size(732, 34);
            this.picGiorni.TabIndex = 10;
            this.picGiorni.TabStop = false;
            this.picGiorni.Click += new System.EventHandler(this.PicGiorniClick);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(19, 71);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer3);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainerPiano);
            this.splitContainer1.Size = new System.Drawing.Size(922, 396);
            this.splitContainer1.SplitterDistance = 180;
            this.splitContainer1.TabIndex = 10;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer3.IsSplitterFixed = true;
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.btnAggiorna);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.picPosti);
            this.splitContainer3.Size = new System.Drawing.Size(180, 396);
            this.splitContainer3.SplitterDistance = 40;
            this.splitContainer3.TabIndex = 0;
            // 
            // btnAggiorna
            // 
            this.btnAggiorna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAggiorna.Location = new System.Drawing.Point(0, 0);
            this.btnAggiorna.Name = "btnAggiorna";
            this.btnAggiorna.Size = new System.Drawing.Size(180, 40);
            this.btnAggiorna.TabIndex = 0;
            this.btnAggiorna.Text = "Aggiorna";
            this.btnAggiorna.UseVisualStyleBackColor = true;
            this.btnAggiorna.Click += new System.EventHandler(this.BtnAggiornaClick);
            // 
            // splitContainerPiano
            // 
            this.splitContainerPiano.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerPiano.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainerPiano.IsSplitterFixed = true;
            this.splitContainerPiano.Location = new System.Drawing.Point(0, 0);
            this.splitContainerPiano.Name = "splitContainerPiano";
            this.splitContainerPiano.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerPiano.Panel1
            // 
            this.splitContainerPiano.Panel1.Controls.Add(this.picGiorni);
            // 
            // splitContainerPiano.Panel2
            // 
            this.splitContainerPiano.Panel2.Controls.Add(this.picPiano);
            this.splitContainerPiano.Size = new System.Drawing.Size(738, 396);
            this.splitContainerPiano.SplitterDistance = 40;
            this.splitContainerPiano.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(793, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(109, 57);
            this.button1.TabIndex = 11;
            this.button1.Text = "pulisci piano";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1Click1);
            // 
            // dtaAl
            // 
            this.dtaAl.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtaAl.Location = new System.Drawing.Point(336, 46);
            this.dtaAl.Name = "dtaAl";
            this.dtaAl.Size = new System.Drawing.Size(105, 20);
            this.dtaAl.TabIndex = 12;
            this.dtaAl.Value = new System.DateTime(2100, 6, 7, 0, 0, 0, 0);
            this.dtaAl.ValueChanged += new System.EventHandler(this.dtaAl_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(314, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(16, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "->";
            // 
            // chkNascondiOccupati
            // 
            this.chkNascondiOccupati.AutoSize = true;
            this.chkNascondiOccupati.Checked = true;
            this.chkNascondiOccupati.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkNascondiOccupati.Location = new System.Drawing.Point(447, 19);
            this.chkNascondiOccupati.Name = "chkNascondiOccupati";
            this.chkNascondiOccupati.Size = new System.Drawing.Size(113, 17);
            this.chkNascondiOccupati.TabIndex = 13;
            this.chkNascondiOccupati.Text = "nascondi occupati";
            this.chkNascondiOccupati.UseVisualStyleBackColor = true;
            this.chkNascondiOccupati.CheckedChanged += new System.EventHandler(this.chkNascondiOccupati_CheckedChanged);
            // 
            // PianoOmbrelloni
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(953, 479);
            this.Controls.Add(this.chkNascondiOccupati);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtaAl);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.btnRight);
            this.Controls.Add(this.btnLeft);
            this.Controls.Add(this.btnSu);
            this.Controls.Add(this.btnGiu);
            this.Controls.Add(this.dtaDal);
            this.Controls.Add(this.cboSettori);
            this.Name = "PianoOmbrelloni";
            this.Text = "PianoOmbrelloni";
            this.Load += new System.EventHandler(this.PianoOmbrelloni_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picPiano)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPosti)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGiorni)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.splitContainerPiano.Panel1.ResumeLayout(false);
            this.splitContainerPiano.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerPiano)).EndInit();
            this.splitContainerPiano.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboSettori;
        private System.Windows.Forms.PictureBox picPiano;
        private System.Windows.Forms.PictureBox picPosti;
        private System.Windows.Forms.DateTimePicker dtaDal;
        private System.Windows.Forms.Button btnGiu;
        private System.Windows.Forms.Button btnSu;
        private System.Windows.Forms.Button btnLeft;
        private System.Windows.Forms.Button btnRight;
        private System.Windows.Forms.PictureBox picGiorni;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.SplitContainer splitContainerPiano;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnAggiorna;
        private System.Windows.Forms.DateTimePicker dtaAl;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkNascondiOccupati;
    }
}