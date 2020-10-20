namespace RimWorld_Colonist_Work_Optimizer
{
    partial class ColonistHeaderPanel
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
            this.LblColonistName = new System.Windows.Forms.Label();
            this.TxtColonistName = new System.Windows.Forms.TextBox();
            this.LblSpecialistOpportunities = new System.Windows.Forms.Label();
            this.BtnAddRemoveColonist = new System.Windows.Forms.Button();
            this.LstSpecialistOpportunities = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // LblColonistName
            // 
            this.LblColonistName.AutoSize = true;
            this.LblColonistName.Location = new System.Drawing.Point(3, 6);
            this.LblColonistName.Name = "LblColonistName";
            this.LblColonistName.Size = new System.Drawing.Size(35, 13);
            this.LblColonistName.TabIndex = 0;
            this.LblColonistName.Text = "Name";
            // 
            // TxtColonistName
            // 
            this.TxtColonistName.Location = new System.Drawing.Point(44, 3);
            this.TxtColonistName.Name = "TxtColonistName";
            this.TxtColonistName.Size = new System.Drawing.Size(100, 20);
            this.TxtColonistName.TabIndex = 1;
            this.TxtColonistName.Text = "Test";
            // 
            // LblSpecialistOpportunities
            // 
            this.LblSpecialistOpportunities.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.LblSpecialistOpportunities.AutoSize = true;
            this.LblSpecialistOpportunities.Location = new System.Drawing.Point(3, 37);
            this.LblSpecialistOpportunities.Name = "LblSpecialistOpportunities";
            this.LblSpecialistOpportunities.Size = new System.Drawing.Size(117, 13);
            this.LblSpecialistOpportunities.TabIndex = 2;
            this.LblSpecialistOpportunities.Text = "Specialist Opportunities";
            // 
            // BtnAddRemoveColonist
            // 
            this.BtnAddRemoveColonist.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnAddRemoveColonist.Location = new System.Drawing.Point(191, 3);
            this.BtnAddRemoveColonist.Name = "BtnAddRemoveColonist";
            this.BtnAddRemoveColonist.Size = new System.Drawing.Size(93, 53);
            this.BtnAddRemoveColonist.TabIndex = 4;
            this.BtnAddRemoveColonist.Text = "Add Colonist";
            this.BtnAddRemoveColonist.UseVisualStyleBackColor = true;
            // 
            // LstSpecialistOpportunities
            // 
            this.LstSpecialistOpportunities.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.LstSpecialistOpportunities.ColumnWidth = 60;
            this.LstSpecialistOpportunities.Location = new System.Drawing.Point(3, 50);
            this.LstSpecialistOpportunities.MultiColumn = true;
            this.LstSpecialistOpportunities.Name = "LstSpecialistOpportunities";
            this.LstSpecialistOpportunities.Size = new System.Drawing.Size(120, 56);
            this.LstSpecialistOpportunities.TabIndex = 5;
            this.LstSpecialistOpportunities.TabStop = false;
            // 
            // ColonistHeaderPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.LstSpecialistOpportunities);
            this.Controls.Add(this.BtnAddRemoveColonist);
            this.Controls.Add(this.LblSpecialistOpportunities);
            this.Controls.Add(this.TxtColonistName);
            this.Controls.Add(this.LblColonistName);
            this.Name = "ColonistHeaderPanel";
            this.Size = new System.Drawing.Size(287, 109);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblColonistName;
        private System.Windows.Forms.Label LblSpecialistOpportunities;
        internal System.Windows.Forms.Button BtnAddRemoveColonist;
        internal System.Windows.Forms.TextBox TxtColonistName;
        internal System.Windows.Forms.ListBox LstSpecialistOpportunities;
    }
}
