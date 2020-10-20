namespace RimWorld_Colonist_Work_Optimizer
{
    partial class ColonyInfoPanel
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.DGVColonyInfo = new System.Windows.Forms.DataGridView();
            this.colonyClassBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ColWorkType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColAverageValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTopColonist = new System.Windows.Forms.DataGridViewLinkColumn();
            ((System.ComponentModel.ISupportInitialize)(this.DGVColonyInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.colonyClassBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // DGVColonyInfo
            // 
            this.DGVColonyInfo.AllowUserToAddRows = false;
            this.DGVColonyInfo.AllowUserToDeleteRows = false;
            this.DGVColonyInfo.AllowUserToResizeColumns = false;
            this.DGVColonyInfo.AllowUserToResizeRows = false;
            this.DGVColonyInfo.AutoGenerateColumns = false;
            this.DGVColonyInfo.BackgroundColor = System.Drawing.SystemColors.Control;
            this.DGVColonyInfo.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGVColonyInfo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DGVColonyInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVColonyInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColWorkType,
            this.ColAverageValue,
            this.ColTopColonist});
            this.DGVColonyInfo.DataSource = this.colonyClassBindingSource;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGVColonyInfo.DefaultCellStyle = dataGridViewCellStyle5;
            this.DGVColonyInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DGVColonyInfo.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.DGVColonyInfo.Location = new System.Drawing.Point(0, 0);
            this.DGVColonyInfo.Name = "DGVColonyInfo";
            this.DGVColonyInfo.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGVColonyInfo.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.DGVColonyInfo.RowHeadersVisible = false;
            this.DGVColonyInfo.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGVColonyInfo.RowsDefaultCellStyle = dataGridViewCellStyle7;
            this.DGVColonyInfo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.DGVColonyInfo.ShowEditingIcon = false;
            this.DGVColonyInfo.Size = new System.Drawing.Size(400, 567);
            this.DGVColonyInfo.TabIndex = 0;
            this.DGVColonyInfo.TabStop = false;
            // 
            // colonyClassBindingSource
            // 
            this.colonyClassBindingSource.DataMember = "ColonyAverages";
            this.colonyClassBindingSource.DataSource = typeof(RimWorld_Colonist_Work_Optimizer.ColonyClass);
            // 
            // ColWorkType
            // 
            this.ColWorkType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.ColWorkType.DataPropertyName = "Name";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ColWorkType.DefaultCellStyle = dataGridViewCellStyle2;
            this.ColWorkType.HeaderText = "Work Type";
            this.ColWorkType.Name = "ColWorkType";
            this.ColWorkType.ReadOnly = true;
            this.ColWorkType.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColWorkType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColWorkType.Width = 66;
            // 
            // ColAverageValue
            // 
            this.ColAverageValue.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColAverageValue.DataPropertyName = "Value";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            dataGridViewCellStyle3.Format = "P2";
            dataGridViewCellStyle3.NullValue = "0";
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ColAverageValue.DefaultCellStyle = dataGridViewCellStyle3;
            this.ColAverageValue.HeaderText = "Average Value";
            this.ColAverageValue.Name = "ColAverageValue";
            this.ColAverageValue.ReadOnly = true;
            this.ColAverageValue.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColAverageValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColTopColonist
            // 
            this.ColTopColonist.ActiveLinkColor = System.Drawing.Color.Black;
            this.ColTopColonist.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColTopColonist.DataPropertyName = "TopColonist";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ColTopColonist.DefaultCellStyle = dataGridViewCellStyle4;
            this.ColTopColonist.HeaderText = "Top Colonist";
            this.ColTopColonist.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.ColTopColonist.LinkColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ColTopColonist.Name = "ColTopColonist";
            this.ColTopColonist.ReadOnly = true;
            this.ColTopColonist.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColTopColonist.TrackVisitedState = false;
            this.ColTopColonist.VisitedLinkColor = System.Drawing.SystemColors.ActiveCaptionText;
            // 
            // ColonyInfoPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.DGVColonyInfo);
            this.Name = "ColonyInfoPanel";
            this.Size = new System.Drawing.Size(400, 567);
            ((System.ComponentModel.ISupportInitialize)(this.DGVColonyInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.colonyClassBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        internal System.Windows.Forms.DataGridView DGVColonyInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColWorkType;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColAverageValue;
        private System.Windows.Forms.DataGridViewLinkColumn ColTopColonist;
        internal System.Windows.Forms.BindingSource colonyClassBindingSource;
    }
}
