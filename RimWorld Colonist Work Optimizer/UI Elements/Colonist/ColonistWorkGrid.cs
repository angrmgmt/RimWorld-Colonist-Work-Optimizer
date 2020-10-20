using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace RimWorld_Colonist_Work_Optimizer {
    /// <summary>
    ///     Displays information contained in a <see cref="ColonistClass.ColonistWorkClass" />.
    /// </summary>
    public partial class ColonistWorkGrid : UserControl {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ColonistWorkGrid" /> class with the designer values.
        /// </summary>
        public ColonistWorkGrid() {
            InitializeComponent();
        }

        /// <summary>
        ///     Binds work data from a <see cref="ColonistClass.ColonistWorkClass" /> to the control by its self-generated
        ///     <see cref="BindingList{T}" /> containing all <see cref="ColonistClass.WorkClass" /> items and a
        ///     <see cref="BindingList{T}" /> containing its <see cref="ColonistClass.AverageWorkClass" />.
        /// </summary>
        /// <param name="bindingWorkList">
        ///     The list of <see cref="ColonistClass.WorkClass" /> items to bind to the control.
        /// </param>
        /// <param name="averageWorkList">
        ///     The <see cref="ColonistClass.AverageWorkClass" /> item to bind to the control.
        /// </param>
        /// <remarks>
        ///     Since the <see cref="ColonistClass.AverageWorkClass" /> has no currency manager, it must be placed in a
        ///     <see cref="BindingList{T}" /> or <see cref="BindingSource" />.
        /// </remarks>
        public void BindData(ref BindingList<ColonistClass.WorkClass> bindingWorkList,
                             ref BindingList<ColonistClass.AverageWorkClass> averageWorkList) {
            DGVColonistWork.AutoGenerateColumns = false;
            DGVColonistWork.DataSource = bindingWorkList;
            DGVColonistWork.Columns[0].DataPropertyName = nameof(ColonistClass.WorkClass.CanDo);
            DGVColonistWork.Columns[1].DataPropertyName = nameof(ColonistClass.WorkClass.DisplayName);
            DGVColonistWork.Columns[2].DataPropertyName = nameof(ColonistClass.WorkClass.SkillValue);
            DGVColonistWork.Columns[3].DataPropertyName = nameof(ColonistClass.WorkClass.Passion);
            DGVColonistWork.Columns[4].DataPropertyName = nameof(ColonistClass.WorkClass.Modifier);
            DGVColonistWork.Columns[5].DataPropertyName = nameof(ColonistClass.WorkClass.AdjustedSkillValue);
            DGVColonistWork.Columns[6].DataPropertyName = nameof(ColonistClass.WorkClass.PercentValue);
            DGVColonistWork.Columns[7].DataPropertyName = nameof(ColonistClass.WorkClass.ConditionalValue);

            DGVColonistWork.CellBeginEdit += GateEditing;
            DGVColonistWork.CurrentCellDirtyStateChanged += UpdateCanDo;

            DGVColonistAverages.AutoGenerateColumns = false;
            DGVColonistAverages.DataSource = averageWorkList;
            DGVColonistAverages.Columns[1].DataPropertyName = nameof(ColonistClass.AverageWorkClass.AverageValue);
            DGVColonistAverages.Columns[2].DataPropertyName = nameof(ColonistClass.AverageWorkClass.AveragePassion);
            DGVColonistAverages.Columns[3].DataPropertyName = nameof(ColonistClass.AverageWorkClass.AverageModifier);
            DGVColonistAverages.Columns[4].DataPropertyName =
                nameof(ColonistClass.AverageWorkClass.AverageAdjustedValue);
            DGVColonistAverages.Columns[5].DataPropertyName =
                nameof(ColonistClass.AverageWorkClass.AveragePercentValue);
            DGVColonistAverages.Columns[6].DataPropertyName =
                nameof(ColonistClass.AverageWorkClass.AverageConditionalValue);

            DGVColonistAverages.RowsAdded += LabelAverageRow;
        }

        /// <summary>
        ///     Prevents editing <see cref="ColonistClass.WorkClass.CanDo" /> and <see cref="ColonistClass.WorkClass.Modifier" />
        ///     for Patient, Bedrest, and Basic, and <see cref="ColonistClass.WorkClass.Modifier" /> for Firefight.
        /// </summary>
        /// <param name="sender">
        ///     Generic object sender (should be the <see cref="DataGridView" /> whose cell is being edited).
        /// </param>
        /// <param name="e">
        ///     The <see cref="DataGridViewCellCancelEventArgs" /> for the editing event.
        /// </param>
        /// <remarks>
        ///     Using <see cref="DataGridView.CancelEdit" /> has no effect; only setting
        ///     <see cref="DataGridViewCellCancelEventArgs.Cancel" /> to <c>true</c> works.
        /// </remarks>
        private static void GateEditing(object sender, DataGridViewCellCancelEventArgs e) {
            if (!new[] {1, 3, 4}.Contains(e.RowIndex) && (e.RowIndex != 0 || e.ColumnIndex != 4)) return;

            e.Cancel = true;
        }

        /// <summary>
        ///     Sets the [0, 0] element of <see cref="DGVColonistAverages" /> to the constant <see cref="string" /> "Averages".
        /// </summary>
        /// <param name="sender">
        ///     Generic object sender (should be the <see cref="DataGridView" /> to which the row was added.
        /// </param>
        /// <param name="e">
        ///     The <see cref="DataGridViewCellCancelEventArgs" /> for the row adding event.
        /// </param>
        private void LabelAverageRow(object sender, DataGridViewRowsAddedEventArgs e) {
            DGVColonistAverages.Rows[e.RowIndex].Cells[0].Value = "Averages";
        }

        /// <summary>
        ///     Manages the data commit of the check boxes without the need to change the current cell.
        /// </summary>
        /// <param name="sender">
        ///     Generic object sender.
        /// </param>
        /// <param name="e">
        ///     Generic event arguments.
        /// </param>
        private void UpdateCanDo(object sender, EventArgs e) {
            if (DGVColonistWork.CurrentCell.GetType() != typeof(DataGridViewCheckBoxCell)) return;

            if (!DGVColonistWork.IsCurrentCellDirty) return;

            DGVColonistWork.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        /// <summary>
        ///     Forces filling <see cref="ColonistClass.WorkClass.CanDo" /> and <see cref="ColonistClass.WorkClass.Modifier" />
        ///     columns in <see cref="DGVColonistWork" /> when copying a colonist during addition to the colony.
        /// </summary>
        /// <param name="workCollection">
        ///     The <see cref="ColonistClass.ColonistWorkClass" />-generated list of <see cref="ColonistClass.WorkClass" /> items.
        /// </param>
        public void ForcePush(IEnumerable<ColonistClass.WorkClass> workCollection) {
            var workList = workCollection.ToList();
            var workCanDoDict = workList.ToDictionary(x => x.Name, x => x.CanDo);
            var workModifierDict = workList.ToDictionary(x => x.Name, x => x.Modifier);

            foreach (DataGridViewRow workRow in DGVColonistWork.Rows) {
                var workRowWork = (ColonistClass.WorkClass) workRow.DataBoundItem;

                workRow.Cells["ColCanDo"].Value = workCanDoDict[workRowWork.Name];
                workRow.Cells["ColModifier"].Value = workModifierDict[workRowWork.Name];
            }
        }
    }
}