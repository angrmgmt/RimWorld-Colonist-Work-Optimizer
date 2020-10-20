using System.Windows.Forms;

namespace RimWorld_Colonist_Work_Optimizer
{
    partial class FrmMain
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
            this.MenMain = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveColonyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadColonyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SpcMain = new System.Windows.Forms.SplitContainer();
            this.SpcEntryAndStats = new System.Windows.Forms.SplitContainer();
            this.TCColonists = new System.Windows.Forms.TabControl();
            this.TabTestAdd = new System.Windows.Forms.TabPage();
            this.TxtColonyName = new System.Windows.Forms.TextBox();
            this.TxtColonyFaction = new System.Windows.Forms.TextBox();
            this.LblColonyName = new System.Windows.Forms.Label();
            this.LblColonyFaction = new System.Windows.Forms.Label();
            this.CIPTestAdd = new RimWorld_Colonist_Work_Optimizer.ColonistInfoPanel();
            this.colonyInfoPanel1 = new RimWorld_Colonist_Work_Optimizer.ColonyInfoPanel();
            this.colonyPriorityGrid1 = new RimWorld_Colonist_Work_Optimizer.ColonyPriorityGrid();
            this.MenMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SpcMain)).BeginInit();
            this.SpcMain.Panel1.SuspendLayout();
            this.SpcMain.Panel2.SuspendLayout();
            this.SpcMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SpcEntryAndStats)).BeginInit();
            this.SpcEntryAndStats.Panel1.SuspendLayout();
            this.SpcEntryAndStats.Panel2.SuspendLayout();
            this.SpcEntryAndStats.SuspendLayout();
            this.TCColonists.SuspendLayout();
            this.TabTestAdd.SuspendLayout();
            this.SuspendLayout();
            // 
            // MenMain
            // 
            this.MenMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.MenMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.MenMain.Location = new System.Drawing.Point(0, 0);
            this.MenMain.Name = "MenMain";
            this.MenMain.Size = new System.Drawing.Size(1088, 24);
            this.MenMain.TabIndex = 1;
            this.MenMain.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.saveColonyToolStripMenuItem,
            this.loadColonyToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // saveColonyToolStripMenuItem
            // 
            this.saveColonyToolStripMenuItem.Name = "saveColonyToolStripMenuItem";
            this.saveColonyToolStripMenuItem.Size = new System.Drawing.Size(141, 22);
            this.saveColonyToolStripMenuItem.Text = "Save Colony";
            this.saveColonyToolStripMenuItem.Click += new System.EventHandler(this.SaveColony);
            // 
            // loadColonyToolStripMenuItem
            // 
            this.loadColonyToolStripMenuItem.Name = "loadColonyToolStripMenuItem";
            this.loadColonyToolStripMenuItem.Size = new System.Drawing.Size(141, 22);
            this.loadColonyToolStripMenuItem.Text = "Load Colony";
            this.loadColonyToolStripMenuItem.Click += new System.EventHandler(this.LoadColony);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(141, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.ExitProgram);
            // 
            // SpcMain
            // 
            this.SpcMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SpcMain.Location = new System.Drawing.Point(0, 24);
            this.SpcMain.Name = "SpcMain";
            this.SpcMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // SpcMain.Panel1
            // 
            this.SpcMain.Panel1.Controls.Add(this.SpcEntryAndStats);
            // 
            // SpcMain.Panel2
            // 
            this.SpcMain.Panel2.Controls.Add(this.colonyPriorityGrid1);
            this.SpcMain.Size = new System.Drawing.Size(1088, 859);
            this.SpcMain.SplitterDistance = 664;
            this.SpcMain.TabIndex = 2;
            // 
            // SpcEntryAndStats
            // 
            this.SpcEntryAndStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SpcEntryAndStats.Location = new System.Drawing.Point(0, 0);
            this.SpcEntryAndStats.Name = "SpcEntryAndStats";
            // 
            // SpcEntryAndStats.Panel1
            // 
            this.SpcEntryAndStats.Panel1.Controls.Add(this.TCColonists);
            this.SpcEntryAndStats.Panel1MinSize = 626;
            // 
            // SpcEntryAndStats.Panel2
            // 
            this.SpcEntryAndStats.Panel2.Controls.Add(this.TxtColonyName);
            this.SpcEntryAndStats.Panel2.Controls.Add(this.TxtColonyFaction);
            this.SpcEntryAndStats.Panel2.Controls.Add(this.LblColonyName);
            this.SpcEntryAndStats.Panel2.Controls.Add(this.LblColonyFaction);
            this.SpcEntryAndStats.Panel2.Controls.Add(this.colonyInfoPanel1);
            this.SpcEntryAndStats.Size = new System.Drawing.Size(1088, 664);
            this.SpcEntryAndStats.SplitterDistance = 641;
            this.SpcEntryAndStats.TabIndex = 0;
            // 
            // TCColonists
            // 
            this.TCColonists.Controls.Add(this.TabTestAdd);
            this.TCColonists.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TCColonists.Location = new System.Drawing.Point(0, 0);
            this.TCColonists.Multiline = true;
            this.TCColonists.Name = "TCColonists";
            this.TCColonists.SelectedIndex = 0;
            this.TCColonists.Size = new System.Drawing.Size(641, 664);
            this.TCColonists.TabIndex = 0;
            // 
            // TabTestAdd
            // 
            this.TabTestAdd.Controls.Add(this.CIPTestAdd);
            this.TabTestAdd.Location = new System.Drawing.Point(4, 22);
            this.TabTestAdd.Name = "TabTestAdd";
            this.TabTestAdd.Padding = new System.Windows.Forms.Padding(3);
            this.TabTestAdd.Size = new System.Drawing.Size(633, 638);
            this.TabTestAdd.TabIndex = 0;
            this.TabTestAdd.Text = "Test/Add";
            this.TabTestAdd.UseVisualStyleBackColor = true;
            // 
            // TxtColonyName
            // 
            this.TxtColonyName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TxtColonyName.Location = new System.Drawing.Point(99, 10);
            this.TxtColonyName.Name = "TxtColonyName";
            this.TxtColonyName.Size = new System.Drawing.Size(332, 20);
            this.TxtColonyName.TabIndex = 3;
            this.TxtColonyName.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // TxtColonyFaction
            // 
            this.TxtColonyFaction.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TxtColonyFaction.Location = new System.Drawing.Point(99, 36);
            this.TxtColonyFaction.Name = "TxtColonyFaction";
            this.TxtColonyFaction.Size = new System.Drawing.Size(332, 20);
            this.TxtColonyFaction.TabIndex = 4;
            this.TxtColonyFaction.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // LblColonyName
            // 
            this.LblColonyName.AutoSize = true;
            this.LblColonyName.Location = new System.Drawing.Point(17, 13);
            this.LblColonyName.Name = "LblColonyName";
            this.LblColonyName.Size = new System.Drawing.Size(73, 13);
            this.LblColonyName.TabIndex = 1;
            this.LblColonyName.Text = "Colony Name:";
            // 
            // LblColonyFaction
            // 
            this.LblColonyFaction.AutoSize = true;
            this.LblColonyFaction.Location = new System.Drawing.Point(17, 39);
            this.LblColonyFaction.Name = "LblColonyFaction";
            this.LblColonyFaction.Size = new System.Drawing.Size(76, 13);
            this.LblColonyFaction.TabIndex = 2;
            this.LblColonyFaction.Text = "Faction Name:";
            // 
            // CIPTestAdd
            // 
            this.CIPTestAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CIPTestAdd.Location = new System.Drawing.Point(3, 3);
            this.CIPTestAdd.MinimumSize = new System.Drawing.Size(615, 615);
            this.CIPTestAdd.Name = "CIPTestAdd";
            this.CIPTestAdd.Padding = new System.Windows.Forms.Padding(3);
            this.CIPTestAdd.Size = new System.Drawing.Size(627, 632);
            this.CIPTestAdd.TabIndex = 0;
            // 
            // colonyInfoPanel1
            // 
            this.colonyInfoPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.colonyInfoPanel1.Location = new System.Drawing.Point(3, 94);
            this.colonyInfoPanel1.Name = "colonyInfoPanel1";
            this.colonyInfoPanel1.Size = new System.Drawing.Size(428, 567);
            this.colonyInfoPanel1.TabIndex = 0;
            // 
            // colonyPriorityGrid1
            // 
            this.colonyPriorityGrid1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.colonyPriorityGrid1.Location = new System.Drawing.Point(4, 11);
            this.colonyPriorityGrid1.Name = "colonyPriorityGrid1";
            this.colonyPriorityGrid1.Size = new System.Drawing.Size(1072, 177);
            this.colonyPriorityGrid1.TabIndex = 0;
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1088, 883);
            this.Controls.Add(this.SpcMain);
            this.Controls.Add(this.MenMain);
            this.MainMenuStrip = this.MenMain;
            this.Name = "FrmMain";
            this.Text = "Colonist Work Optimizer";
            this.MenMain.ResumeLayout(false);
            this.MenMain.PerformLayout();
            this.SpcMain.Panel1.ResumeLayout(false);
            this.SpcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.SpcMain)).EndInit();
            this.SpcMain.ResumeLayout(false);
            this.SpcEntryAndStats.Panel1.ResumeLayout(false);
            this.SpcEntryAndStats.Panel2.ResumeLayout(false);
            this.SpcEntryAndStats.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SpcEntryAndStats)).EndInit();
            this.SpcEntryAndStats.ResumeLayout(false);
            this.TCColonists.ResumeLayout(false);
            this.TabTestAdd.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip MenMain;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.SplitContainer SpcMain;
        private System.Windows.Forms.SplitContainer SpcEntryAndStats;
        private System.Windows.Forms.TabPage TabTestAdd;
        private ColonistInfoPanel CIPTestAdd;
        private System.Windows.Forms.TextBox TxtColonyFaction;
        private System.Windows.Forms.TextBox TxtColonyName;
        private System.Windows.Forms.Label LblColonyFaction;
        private System.Windows.Forms.Label LblColonyName;
        internal System.Windows.Forms.TabControl TCColonists;
        private ColonyPriorityGrid colonyPriorityGrid1;
        private ColonyInfoPanel colonyInfoPanel1;
        private ToolStripMenuItem saveColonyToolStripMenuItem;
        private ToolStripMenuItem loadColonyToolStripMenuItem;
    }
}

