namespace RimWorld_Colonist_Work_Optimizer
{
    partial class ColonistInfoPanel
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
            this.colonistWorkGrid1 = new RimWorld_Colonist_Work_Optimizer.ColonistWorkGrid();
            this.colonistHeaderPanel1 = new RimWorld_Colonist_Work_Optimizer.ColonistHeaderPanel();
            this.colonistSkillGrid1 = new RimWorld_Colonist_Work_Optimizer.ColonistSkillGrid();
            this.colonistOverviewPanel1 = new RimWorld_Colonist_Work_Optimizer.ColonistOverviewPanel();
            this.SuspendLayout();
            // 
            // colonistWorkGrid1
            // 
            this.colonistWorkGrid1.Location = new System.Drawing.Point(191, 115);
            this.colonistWorkGrid1.Name = "colonistWorkGrid1";
            this.colonistWorkGrid1.Size = new System.Drawing.Size(421, 497);
            this.colonistWorkGrid1.TabIndex = 4;
            // 
            // colonistHeaderPanel1
            // 
            this.colonistHeaderPanel1.Location = new System.Drawing.Point(0, 0);
            this.colonistHeaderPanel1.Name = "colonistHeaderPanel1";
            this.colonistHeaderPanel1.Size = new System.Drawing.Size(613, 109);
            this.colonistHeaderPanel1.TabIndex = 0;
            // 
            // colonistSkillGrid1
            // 
            this.colonistSkillGrid1.Location = new System.Drawing.Point(3, 115);
            this.colonistSkillGrid1.Name = "colonistSkillGrid1";
            this.colonistSkillGrid1.Size = new System.Drawing.Size(183, 330);
            this.colonistSkillGrid1.TabIndex = 1;
            // 
            // colonistOverviewPanel1
            // 
            this.colonistOverviewPanel1.Location = new System.Drawing.Point(3, 522);
            this.colonistOverviewPanel1.Name = "colonistOverviewPanel1";
            this.colonistOverviewPanel1.Size = new System.Drawing.Size(170, 90);
            this.colonistOverviewPanel1.TabIndex = 3;
            // 
            // ColonistInfoPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.colonistWorkGrid1);
            this.Controls.Add(this.colonistHeaderPanel1);
            this.Controls.Add(this.colonistSkillGrid1);
            this.Controls.Add(this.colonistOverviewPanel1);
            this.MinimumSize = new System.Drawing.Size(615, 615);
            this.Name = "ColonistInfoPanel";
            this.Size = new System.Drawing.Size(768, 768);
            this.ResumeLayout(false);

        }

        #endregion

        internal ColonistHeaderPanel colonistHeaderPanel1;
        private ColonistSkillGrid colonistSkillGrid1;
        private ColonistOverviewPanel colonistOverviewPanel1;
        private ColonistWorkGrid colonistWorkGrid1;
    }
}
