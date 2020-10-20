using System.Windows.Forms;

namespace RimWorld_Colonist_Work_Optimizer {
    /// <summary>
    ///     Displays overview information for a <see cref="ColonistClass" /> including value both while at home and away from
    ///     home, combat and social skills, and overall value.
    /// </summary>
    public partial class ColonistOverviewPanel : UserControl {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ColonistOverviewPanel" /> with designer-provided values.
        /// </summary>
        public ColonistOverviewPanel() {
            InitializeComponent();
        }

        /// <summary>
        ///     Binds data in <see cref="ColonistClass.ColonistOverviewClass" /> to <see cref="DGVOverview" />.
        /// </summary>
        /// <param name="overview">
        ///     The <see cref="ColonistClass.ColonistOverviewClass" /> to bind to <see cref="DGVOverview" />.
        /// </param>
        public void BindData(ref ColonistClass.ColonistOverviewClass overview) {
            DGVOverview.AutoGenerateColumns = false;
            BSOverview.DataSource = overview;
            BSOverview.DataMember = "OverviewList";
            DGVOverview.DataSource = BSOverview;
            DGVOverview.Columns[0].DataPropertyName = "Name";
            DGVOverview.Columns[1].DataPropertyName = "Value";
        }
    }
}