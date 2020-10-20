using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace RimWorld_Colonist_Work_Optimizer {
    /// <summary>
    ///     Displays a list of <see cref="ColonistClass" /> colonists in the <see cref="ColonyClass" /> and their
    ///     <see cref="SetpointClass" /> priority setpoints.
    /// </summary>
    public partial class ColonyPriorityGrid : UserControl {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ColonyPriorityGrid" /> with no rows, but with proper header
        ///     information.  Hooks list events for addition/removal of colonists and changes to setpoints.
        /// </summary>
        public ColonyPriorityGrid() {
            InitializeComponent();
            ColonyClass.Colony.Colonists.ListChanged += ManageColonists;
            ColonyClass.Colony.ColonistSetpoints.ListChanged += ManageHeaders;

            DGVPriorities.AutoGenerateColumns = false;

            SetDGVHeaderProperties();
            FixDGVHeaders();
        }

        /// <summary>
        ///     Sets the <see cref="DataGridViewColumn.DataPropertyName" /> for each column, and the widths of row headers, hooking
        ///     the <see cref="DataGridView.RowPostPaint" /> event for future use.
        /// </summary>
        private void SetDGVHeaderProperties() {
            foreach (DataGridViewColumn column in DGVPriorities.Columns)
                column.DataPropertyName = column.Name == "ColColonist" ? "Colonist" : column.Name.Replace("Col", "");
        }

        /// <summary>
        ///     Handles addition and removal of colonists.
        /// </summary>
        /// <param name="sender">
        ///     Generic object sender (should be the <see cref="ColonyClass.Colonists" /> list).
        /// </param>
        /// <param name="e">
        ///     The <see cref="ListChangedEventArgs" /> containing information about the list change.
        /// </param>
        private void ManageColonists(object sender, ListChangedEventArgs e) {
            FixDGVHeaders();
        }

        /// <summary>
        ///     Adjusts the width of all columns to be tight to the <see cref="DataGridViewColumn.HeaderText" /> by using
        ///     <see cref="TextRenderer" /> to measure the <see cref="string" /> length.
        /// </summary>
        private void FixDGVHeaders() {
            foreach (DataGridViewColumn column in DGVPriorities.Columns) {
                if (column.Index == 0) {
                    var minWidth = TextRenderer.MeasureText(column.HeaderText, DGVPriorities.Font).Width + 8;
                    var properWidth = DGVPriorities.RowCount > 0
                                          ? Math.Max(DGVPriorities.Rows.Cast<DataGridViewRow>()
                                                                  .Select(x => x.Cells[0])
                                                                  .Max(x => TextRenderer.MeasureText(x.Value.ToString(),
                                                                                                     DGVPriorities.Font)
                                                                                        .Width),
                                                     minWidth)
                                            + 8
                                          : minWidth;
                    column.Width = properWidth;
                    continue;
                }


                var textWidth = TextRenderer.MeasureText(column.HeaderText, DGVPriorities.Font).Width;

                column.Width = textWidth + 6;
            }
        }

        /// <summary>
        ///     When items in the list of colonists change, calls <see cref="FixDGVHeaders" />.
        /// </summary>
        /// <param name="sender">
        ///     Generic object sender (should be the <see cref="ColonyClass.ColonistSetpoints" /> list.)
        /// </param>
        /// <param name="e">
        ///     The <see cref="ListChangedEventArgs" /> containing the item change information.
        /// </param>
        private void ManageHeaders(object sender, ListChangedEventArgs e) {
            if (e.OldIndex != -1) FixDGVHeaders();
        }
    }
}