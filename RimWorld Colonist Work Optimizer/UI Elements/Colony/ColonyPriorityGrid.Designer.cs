namespace RimWorld_Colonist_Work_Optimizer
{
    partial class ColonyPriorityGrid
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.DGVPriorities = new System.Windows.Forms.DataGridView();
            this.colonyClassBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ColColonist = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColFirefight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDoctor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColBedrest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColBasic = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColWarden = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColHandle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColCook = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColHunt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColFish = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColConstruct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColGrow = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColMine = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPlantCut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColSmith = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTailor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColArt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColCraft = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColHaul = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColClean = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColResearch = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColManaging = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColWriting = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.DGVPriorities)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.colonyClassBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // DGVPriorities
            // 
            this.DGVPriorities.AllowDrop = true;
            this.DGVPriorities.AllowUserToAddRows = false;
            this.DGVPriorities.AllowUserToDeleteRows = false;
            this.DGVPriorities.AllowUserToResizeColumns = false;
            this.DGVPriorities.AllowUserToResizeRows = false;
            this.DGVPriorities.AutoGenerateColumns = false;
            this.DGVPriorities.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.DGVPriorities.BackgroundColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGVPriorities.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DGVPriorities.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVPriorities.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColColonist,
            this.ColFirefight,
            this.ColPatient,
            this.ColDoctor,
            this.ColBedrest,
            this.ColBasic,
            this.ColWarden,
            this.ColHandle,
            this.ColCook,
            this.ColHunt,
            this.ColFish,
            this.ColConstruct,
            this.ColGrow,
            this.ColMine,
            this.ColPlantCut,
            this.ColSmith,
            this.ColTailor,
            this.ColArt,
            this.ColCraft,
            this.ColHaul,
            this.ColClean,
            this.ColResearch,
            this.ColManaging,
            this.ColWriting});
            this.DGVPriorities.DataSource = this.colonyClassBindingSource;
            this.DGVPriorities.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DGVPriorities.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.DGVPriorities.Location = new System.Drawing.Point(0, 0);
            this.DGVPriorities.Name = "DGVPriorities";
            this.DGVPriorities.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGVPriorities.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DGVPriorities.RowHeadersVisible = false;
            this.DGVPriorities.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.DGVPriorities.ShowEditingIcon = false;
            this.DGVPriorities.Size = new System.Drawing.Size(1051, 177);
            this.DGVPriorities.TabIndex = 0;
            // 
            // colonyClassBindingSource
            // 
            this.colonyClassBindingSource.AllowNew = false;
            this.colonyClassBindingSource.DataMember = "ColonistSetpoints";
            this.colonyClassBindingSource.DataSource = RimWorld_Colonist_Work_Optimizer.ColonyClass.Colony;
            // 
            // ColColonist
            // 
            this.ColColonist.DataPropertyName = "Colonist";
            this.ColColonist.HeaderText = "Colonist";
            this.ColColonist.MinimumWidth = 44;
            this.ColColonist.Name = "ColColonist";
            this.ColColonist.ReadOnly = true;
            this.ColColonist.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColColonist.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColFirefight
            // 
            this.ColFirefight.DataPropertyName = "Firefight";
            this.ColFirefight.HeaderText = "Firefight";
            this.ColFirefight.Name = "ColFirefight";
            this.ColFirefight.ReadOnly = true;
            this.ColFirefight.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColFirefight.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColPatient
            // 
            this.ColPatient.DataPropertyName = "Patient";
            this.ColPatient.HeaderText = "Patient";
            this.ColPatient.Name = "ColPatient";
            this.ColPatient.ReadOnly = true;
            this.ColPatient.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColPatient.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColDoctor
            // 
            this.ColDoctor.DataPropertyName = "Doctor";
            this.ColDoctor.HeaderText = "Doctor";
            this.ColDoctor.Name = "ColDoctor";
            this.ColDoctor.ReadOnly = true;
            this.ColDoctor.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColDoctor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColBedrest
            // 
            this.ColBedrest.DataPropertyName = "Bedrest";
            this.ColBedrest.HeaderText = "Bedrest";
            this.ColBedrest.Name = "ColBedrest";
            this.ColBedrest.ReadOnly = true;
            this.ColBedrest.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColBedrest.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColBasic
            // 
            this.ColBasic.DataPropertyName = "Basic";
            this.ColBasic.HeaderText = "Basic";
            this.ColBasic.Name = "ColBasic";
            this.ColBasic.ReadOnly = true;
            this.ColBasic.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColBasic.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColWarden
            // 
            this.ColWarden.DataPropertyName = "Warden";
            this.ColWarden.HeaderText = "Warden";
            this.ColWarden.Name = "ColWarden";
            this.ColWarden.ReadOnly = true;
            this.ColWarden.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColWarden.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColHandle
            // 
            this.ColHandle.DataPropertyName = "Handle";
            this.ColHandle.HeaderText = "Handle";
            this.ColHandle.Name = "ColHandle";
            this.ColHandle.ReadOnly = true;
            this.ColHandle.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColHandle.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColCook
            // 
            this.ColCook.DataPropertyName = "Cook";
            this.ColCook.HeaderText = "Cook";
            this.ColCook.Name = "ColCook";
            this.ColCook.ReadOnly = true;
            this.ColCook.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColCook.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColHunt
            // 
            this.ColHunt.DataPropertyName = "Hunt";
            this.ColHunt.HeaderText = "Hunt";
            this.ColHunt.Name = "ColHunt";
            this.ColHunt.ReadOnly = true;
            this.ColHunt.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColHunt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColFish
            // 
            this.ColFish.DataPropertyName = "Fish";
            this.ColFish.HeaderText = "Fish";
            this.ColFish.Name = "ColFish";
            this.ColFish.ReadOnly = true;
            this.ColFish.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColFish.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColConstruct
            // 
            this.ColConstruct.DataPropertyName = "Construct";
            this.ColConstruct.HeaderText = "Construct";
            this.ColConstruct.Name = "ColConstruct";
            this.ColConstruct.ReadOnly = true;
            this.ColConstruct.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColConstruct.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColGrow
            // 
            this.ColGrow.DataPropertyName = "Grow";
            this.ColGrow.HeaderText = "Grow";
            this.ColGrow.Name = "ColGrow";
            this.ColGrow.ReadOnly = true;
            this.ColGrow.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColGrow.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColMine
            // 
            this.ColMine.DataPropertyName = "Mine";
            this.ColMine.HeaderText = "Mine";
            this.ColMine.Name = "ColMine";
            this.ColMine.ReadOnly = true;
            this.ColMine.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColMine.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColPlantCut
            // 
            this.ColPlantCut.DataPropertyName = "PlantCut";
            this.ColPlantCut.HeaderText = "Plant Cut";
            this.ColPlantCut.Name = "ColPlantCut";
            this.ColPlantCut.ReadOnly = true;
            this.ColPlantCut.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColPlantCut.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColSmith
            // 
            this.ColSmith.DataPropertyName = "Smith";
            this.ColSmith.HeaderText = "Smith";
            this.ColSmith.Name = "ColSmith";
            this.ColSmith.ReadOnly = true;
            this.ColSmith.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColSmith.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColTailor
            // 
            this.ColTailor.DataPropertyName = "Tailor";
            this.ColTailor.HeaderText = "Tailor";
            this.ColTailor.Name = "ColTailor";
            this.ColTailor.ReadOnly = true;
            this.ColTailor.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColTailor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColArt
            // 
            this.ColArt.DataPropertyName = "Art";
            this.ColArt.HeaderText = "Art";
            this.ColArt.Name = "ColArt";
            this.ColArt.ReadOnly = true;
            this.ColArt.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColArt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColCraft
            // 
            this.ColCraft.DataPropertyName = "Craft";
            this.ColCraft.HeaderText = "Craft";
            this.ColCraft.Name = "ColCraft";
            this.ColCraft.ReadOnly = true;
            this.ColCraft.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColCraft.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColHaul
            // 
            this.ColHaul.DataPropertyName = "Haul";
            this.ColHaul.HeaderText = "Haul";
            this.ColHaul.Name = "ColHaul";
            this.ColHaul.ReadOnly = true;
            this.ColHaul.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColHaul.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColClean
            // 
            this.ColClean.DataPropertyName = "Clean";
            this.ColClean.HeaderText = "Clean";
            this.ColClean.Name = "ColClean";
            this.ColClean.ReadOnly = true;
            this.ColClean.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColClean.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColResearch
            // 
            this.ColResearch.DataPropertyName = "Research";
            this.ColResearch.HeaderText = "Research";
            this.ColResearch.Name = "ColResearch";
            this.ColResearch.ReadOnly = true;
            this.ColResearch.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColResearch.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColManaging
            // 
            this.ColManaging.DataPropertyName = "Managing";
            this.ColManaging.HeaderText = "Managing";
            this.ColManaging.Name = "ColManaging";
            this.ColManaging.ReadOnly = true;
            this.ColManaging.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColManaging.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColWriting
            // 
            this.ColWriting.DataPropertyName = "Writing";
            this.ColWriting.HeaderText = "Writing";
            this.ColWriting.Name = "ColWriting";
            this.ColWriting.ReadOnly = true;
            this.ColWriting.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColWriting.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColonyPriorityGrid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.DGVPriorities);
            this.Name = "ColonyPriorityGrid";
            this.Size = new System.Drawing.Size(1051, 177);
            ((System.ComponentModel.ISupportInitialize)(this.DGVPriorities)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.colonyClassBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DGVPriorities;
        private System.Windows.Forms.BindingSource colonyClassBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColColonist;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColFirefight;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPatient;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDoctor;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColBedrest;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColBasic;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColWarden;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColHandle;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCook;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColHunt;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColFish;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColConstruct;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColGrow;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColMine;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPlantCut;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColSmith;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTailor;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColArt;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCraft;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColHaul;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColClean;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColResearch;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColManaging;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColWriting;
    }
}
