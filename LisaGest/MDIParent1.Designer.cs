namespace DrBeachAdmin
{
    partial class MDIParent1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MDIParent1));
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAnagrafiche = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuListini = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMappa = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuServer = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statisticheToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.testDllEurosystemToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.chiusuraSingoloUfficioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statisticheToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.btnAnagrafiche = new System.Windows.Forms.ToolStripButton();
            this.btnListini = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnMappa = new System.Windows.Forms.ToolStripButton();
            this.btnServer = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip.SuspendLayout();
            this.toolStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileMenu,
            this.statisticheToolStripMenuItem,
            this.statisticheToolStripMenuItem1});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(837, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "MenuStrip";
            // 
            // fileMenu
            // 
            this.fileMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAnagrafiche,
            this.mnuListini,
            this.mnuMappa,
            this.mnuServer,
            this.toolStripSeparator3,
            this.exitToolStripMenuItem});
            this.fileMenu.ImageTransparentColor = System.Drawing.SystemColors.ActiveBorder;
            this.fileMenu.Name = "fileMenu";
            this.fileMenu.Size = new System.Drawing.Size(109, 20);
            this.fileMenu.Text = "Amministrazione";
            // 
            // mnuAnagrafiche
            // 
            this.mnuAnagrafiche.Image = ((System.Drawing.Image)(resources.GetObject("mnuAnagrafiche.Image")));
            this.mnuAnagrafiche.ImageTransparentColor = System.Drawing.Color.Black;
            this.mnuAnagrafiche.Name = "mnuAnagrafiche";
            this.mnuAnagrafiche.Size = new System.Drawing.Size(152, 22);
            this.mnuAnagrafiche.Text = "Anagrafiche";
            this.mnuAnagrafiche.Click += new System.EventHandler(this.ShowNewForm);
            // 
            // mnuListini
            // 
            this.mnuListini.Image = ((System.Drawing.Image)(resources.GetObject("mnuListini.Image")));
            this.mnuListini.ImageTransparentColor = System.Drawing.Color.Black;
            this.mnuListini.Name = "mnuListini";
            this.mnuListini.Size = new System.Drawing.Size(152, 22);
            this.mnuListini.Text = "Listini";
            this.mnuListini.Click += new System.EventHandler(this.ShowListini);
            // 
            // mnuMappa
            // 
            this.mnuMappa.Image = ((System.Drawing.Image)(resources.GetObject("mnuMappa.Image")));
            this.mnuMappa.ImageTransparentColor = System.Drawing.Color.Black;
            this.mnuMappa.Name = "mnuMappa";
            this.mnuMappa.Size = new System.Drawing.Size(152, 22);
            this.mnuMappa.Text = "Mappa";
            this.mnuMappa.Click += new System.EventHandler(this.ShowMappa);
            // 
            // mnuServer
            // 
            this.mnuServer.Image = ((System.Drawing.Image)(resources.GetObject("mnuServer.Image")));
            this.mnuServer.ImageTransparentColor = System.Drawing.Color.Black;
            this.mnuServer.Name = "mnuServer";
            this.mnuServer.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.mnuServer.Size = new System.Drawing.Size(152, 22);
            this.mnuServer.Text = "Server";
            this.mnuServer.Click += new System.EventHandler(this.ShowServer);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(149, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.ExitToolsStripMenuItem_Click);
            // 
            // statisticheToolStripMenuItem
            // 
            this.statisticheToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.testDllEurosystemToolStripMenuItem,
            this.chiusuraSingoloUfficioToolStripMenuItem});
            this.statisticheToolStripMenuItem.Name = "statisticheToolStripMenuItem";
            this.statisticheToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.statisticheToolStripMenuItem.Text = "Stampe";
            // 
            // testDllEurosystemToolStripMenuItem
            // 
            this.testDllEurosystemToolStripMenuItem.Name = "testDllEurosystemToolStripMenuItem";
            this.testDllEurosystemToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.testDllEurosystemToolStripMenuItem.Text = "Chiusura globale uffici";
            this.testDllEurosystemToolStripMenuItem.Click += new System.EventHandler(this.testDllEurosystemToolStripMenuItem_Click);
            // 
            // chiusuraSingoloUfficioToolStripMenuItem
            // 
            this.chiusuraSingoloUfficioToolStripMenuItem.Name = "chiusuraSingoloUfficioToolStripMenuItem";
            this.chiusuraSingoloUfficioToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.chiusuraSingoloUfficioToolStripMenuItem.Text = "Chiusura singolo ufficio";
            this.chiusuraSingoloUfficioToolStripMenuItem.Click += new System.EventHandler(this.chiusuraSingoloUfficioToolStripMenuItem_Click);
            // 
            // statisticheToolStripMenuItem1
            // 
            this.statisticheToolStripMenuItem1.Name = "statisticheToolStripMenuItem1";
            this.statisticheToolStripMenuItem1.Size = new System.Drawing.Size(73, 20);
            this.statisticheToolStripMenuItem1.Text = "Statistiche";
            this.statisticheToolStripMenuItem1.Click += new System.EventHandler(this.statisticheToolStripMenuItem1_Click);
            // 
            // toolStrip
            // 
            this.toolStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnAnagrafiche,
            this.btnListini,
            this.toolStripSeparator1,
            this.btnMappa,
            this.btnServer,
            this.toolStripSeparator2});
            this.toolStrip.Location = new System.Drawing.Point(0, 24);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(837, 39);
            this.toolStrip.TabIndex = 1;
            this.toolStrip.Text = "ToolStrip";
            // 
            // btnAnagrafiche
            // 
            this.btnAnagrafiche.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnAnagrafiche.Image = ((System.Drawing.Image)(resources.GetObject("btnAnagrafiche.Image")));
            this.btnAnagrafiche.ImageTransparentColor = System.Drawing.Color.Black;
            this.btnAnagrafiche.Name = "btnAnagrafiche";
            this.btnAnagrafiche.Size = new System.Drawing.Size(36, 36);
            this.btnAnagrafiche.Text = "Anagrafiche";
            this.btnAnagrafiche.ToolTipText = "Anagrafiche";
            this.btnAnagrafiche.Click += new System.EventHandler(this.ShowNewForm);
            // 
            // btnListini
            // 
            this.btnListini.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnListini.Image = ((System.Drawing.Image)(resources.GetObject("btnListini.Image")));
            this.btnListini.ImageTransparentColor = System.Drawing.Color.Black;
            this.btnListini.Name = "btnListini";
            this.btnListini.Size = new System.Drawing.Size(36, 36);
            this.btnListini.Text = "Tariffe";
            this.btnListini.ToolTipText = "Tariffe";
            this.btnListini.Click += new System.EventHandler(this.ShowListini);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 39);
            // 
            // btnMappa
            // 
            this.btnMappa.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnMappa.Image = ((System.Drawing.Image)(resources.GetObject("btnMappa.Image")));
            this.btnMappa.ImageTransparentColor = System.Drawing.Color.Black;
            this.btnMappa.Name = "btnMappa";
            this.btnMappa.Size = new System.Drawing.Size(36, 36);
            this.btnMappa.Text = "Mappa";
            this.btnMappa.ToolTipText = "Mappa";
            this.btnMappa.Click += new System.EventHandler(this.ShowMappa);
            // 
            // btnServer
            // 
            this.btnServer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnServer.Image = ((System.Drawing.Image)(resources.GetObject("btnServer.Image")));
            this.btnServer.ImageTransparentColor = System.Drawing.Color.Black;
            this.btnServer.Name = "btnServer";
            this.btnServer.Size = new System.Drawing.Size(36, 36);
            this.btnServer.Text = "Server";
            this.btnServer.Click += new System.EventHandler(this.ShowServer);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 39);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 433);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(837, 22);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "StatusStrip";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(39, 17);
            this.toolStripStatusLabel.Text = "Status";
            // 
            // MDIParent1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(837, 455);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.toolStrip);
            this.Controls.Add(this.menuStrip);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.Name = "MDIParent1";
            this.Text = "Amministrazione Programma";
            this.Load += new System.EventHandler(this.MDIParent1_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion


        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.ToolStripMenuItem fileMenu;
        private System.Windows.Forms.ToolStripMenuItem mnuAnagrafiche;
        private System.Windows.Forms.ToolStripMenuItem mnuServer;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton btnAnagrafiche;
        private System.Windows.Forms.ToolStripButton btnListini;
        private System.Windows.Forms.ToolStripButton btnMappa;
        private System.Windows.Forms.ToolStripButton btnServer;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ToolStripMenuItem mnuMappa;
        private System.Windows.Forms.ToolStripMenuItem mnuListini;
        private System.Windows.Forms.ToolStripMenuItem statisticheToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem testDllEurosystemToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem chiusuraSingoloUfficioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem statisticheToolStripMenuItem1;
    }
}



