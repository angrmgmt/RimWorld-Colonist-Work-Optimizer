using System;
using System.Drawing;
using System.Windows.Forms;

namespace RimWorld_Colonist_Work_Optimizer {
    /// <summary>
    ///     Displays aggregate information about a <see cref="ColonyClass" /> and its <see cref="ColonistClass" /> members.
    /// </summary>
    public partial class ColonyInfoPanel : UserControl {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ColonyInfoPanel" /> class to show aggregate data for a
        ///     <see cref="ColonyClass" /> class instance.
        /// </summary>
        public ColonyInfoPanel() {
            InitializeComponent();

            colonyClassBindingSource.DataSource = ColonyClass.Colony;
            DGVColonyInfo.CellPainting += PaintRowBorders;
            DGVColonyInfo.CellValueChanged += RefreshGridDisplay;
            DGVColonyInfo.CellContentClick += NotifyColonistClicked;
        }

        /// <summary>
        ///     Occurs when a top colonist's name is clicked in <see cref="DGVColonyInfo" />.
        /// </summary>
        public event ColonistClickedEventHandler ColonistClicked;

        /// <summary>
        ///     Raises the <see cref="ColonistClicked" /> event when the <see cref="DataGridView.CellContentClick" /> event is
        ///     fired.
        /// </summary>
        /// <param name="sender">
        ///     Generic object sender (should be the <see cref="DGVColonyInfo" /> instance.
        /// </param>
        /// <param name="e">
        ///     The <see cref="DataGridViewCellEventArgs" /> associated with the click event.
        /// </param>
        private void NotifyColonistClicked(object sender, DataGridViewCellEventArgs e) {
            var handler = ColonistClicked;

            handler?.Invoke(new ColonistClickedEventHandlerArgs {
                ColonistName = (string) DGVColonyInfo[e.ColumnIndex, e.RowIndex].Value
            });
        }

        /// <summary>
        ///     Manages painting row borders to provide separators at desired locations.
        /// </summary>
        /// <param name="sender">
        ///     Generic object sender;
        /// </param>
        /// <param name="e">
        ///     The <see cref="DataGridViewCellPaintingEventArgs" /> associated with the painted cell.
        /// </param>
        private static void PaintRowBorders(object sender, DataGridViewCellPaintingEventArgs e) {
            if (e.RowIndex != 16 && e.RowIndex != 20) return;

            e.Paint(e.ClipBounds, DataGridViewPaintParts.All);

            var divider = new Rectangle(e.CellBounds.X,
                                        e.CellBounds.Y + e.CellBounds.Height - 2,
                                        e.CellBounds.Width,
                                        5);

            e.Graphics.FillRectangle(Brushes.Black, divider);
            e.Handled = true;
        }

        /// <summary>
        ///     Refreshes the grid's display when cell changes occur.
        /// </summary>
        /// <param name="sender">
        ///     Generic object sender.
        ///     The <see cref="DataGridViewCellEventArgs" />
        /// </param>
        /// <param name="e"></param>
        private void RefreshGridDisplay(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex != 16 && e.RowIndex != 20) return;

            DGVColonyInfo.InvalidateRow(e.RowIndex);
            DGVColonyInfo.InvalidateRow(e.RowIndex + 1);
        }
    }

    /// <summary>
    ///     The handler for the <see cref="ColonistClickedEventHandlerArgs" />.
    /// </summary>
    /// <param name="e">
    ///     The <see cref="ColonistClickedEventHandlerArgs" /> containing the clicked colonist's name.
    /// </param>
    public delegate void ColonistClickedEventHandler(ColonistClickedEventHandlerArgs e);

    /// <summary>
    ///     Provides data for <see cref="DataGridView" />"/> cell click events.
    /// </summary>
    public class ColonistClickedEventHandlerArgs : EventArgs {
        public string ColonistName { get; set; }
    }
}