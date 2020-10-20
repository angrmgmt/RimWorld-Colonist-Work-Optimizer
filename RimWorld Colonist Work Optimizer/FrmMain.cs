using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace RimWorld_Colonist_Work_Optimizer {
    /// <summary>
    ///     The main form for the application.
    /// </summary>
    public partial class FrmMain : Form {
        /// <summary>
        ///     Initializes a new instance of <see cref="FrmMain" /> to host all subordinate controls.
        /// </summary>
        public FrmMain() {
            InitializeComponent();
            InitializeNames();

            ColonyClass.Colony.PropertyChanged += CheckNameAndFaction;
            CIPTestAdd.AddRemoveColonistEvent += AddRemoveColonistTab;
            colonyInfoPanel1.ColonistClicked += SetSelectedTab;
        }

        private void CheckNameAndFaction(object sender, PropertyChangedEventArgs e) {
            if (e.PropertyName != "Name" && e.PropertyName != "Faction") return;

            TxtColonyName.Text = ColonyClass.Colony.Name;
            TxtColonyFaction.Text = ColonyClass.Colony.Faction;
        }

        /// <summary>
        ///     Selects the tab with the <see cref="ColonistInfoPanel" /> containing the colonist's name provide by the argument.
        /// </summary>
        /// <param name="e">
        ///     The <see cref="ColonistClickedEventHandlerArgs" /> containing the clicked colonist's name.
        /// </param>
        private void SetSelectedTab(ColonistClickedEventHandlerArgs e) {
            TCColonists.SelectedTab = TCColonists.TabPages[e.ColonistName];
        }

        /// <summary>
        ///     Initializes the colony name and faction <see cref="TextBox" /> bindings.
        /// </summary>
        private void InitializeNames() {
            TxtColonyName.DataBindings.Add(new Binding(nameof(TextBox.Text), ColonyClass.Colony, "Name") {
                ControlUpdateMode = ControlUpdateMode.Never,
                DataSourceUpdateMode = DataSourceUpdateMode.OnPropertyChanged
            });
            TxtColonyFaction.DataBindings.Add(new Binding(nameof(TextBox.Text), ColonyClass.Colony, "Faction") {
                ControlUpdateMode = ControlUpdateMode.Never,
                DataSourceUpdateMode = DataSourceUpdateMode.OnPropertyChanged
            });
        }

        /// <summary>
        ///     Handles adding or removing a <see cref="ColonistInfoPanel" /> and its associated <see cref="ColonistClass" />.
        /// </summary>
        /// <param name="e">
        ///     The <see cref="AddRemoveColonistEventArgs" /> containing the action to take and the name of the colonist to be
        ///     added or removed.
        /// </param>
        private void AddRemoveColonistTab(AddRemoveColonistEventArgs e) {
            if (e == null) return;

            if (e.AddingColonist) {
                var tempCIP = new ColonistInfoPanel();
                tempCIP.CopyColonist(CIPTestAdd.Colonist);
                var tempTab = new TabPage(e.ColonistName) {Name = e.ColonistName};

                CIPTestAdd.Dispose();
                TCColonists.TabPages[0].Controls.Clear();
                CIPTestAdd = new ColonistInfoPanel {Name = "CIPTestAdd"};
                TCColonists.TabPages[0].Controls.Add(CIPTestAdd);
                CIPTestAdd.AddRemoveColonistEvent += AddRemoveColonistTab;

                tempCIP.colonistHeaderPanel1.BtnAddRemoveColonist.Text = @"Remove Colonist";
                tempCIP.colonistHeaderPanel1.TxtColonistName.Text = e.ColonistName;
                tempCIP.AddRemoveColonistEvent += AddRemoveColonistTab;
                tempCIP.Name = $"CIP{e.ColonistName}";

                tempTab.DataBindings.Add(nameof(Name), tempCIP.Colonist, "Name");
                tempTab.DataBindings.Add(nameof(TabPage.Text), tempCIP.Colonist, "Name");
                tempTab.Controls.Add(tempCIP);

                TCColonists.TabPages.Add(tempTab);
                ColonyClass.Colony.Colonists.Add(tempCIP.Colonist);
                TCColonists.SelectedTab = tempTab;
            } else {
                var tempTab = TCColonists.TabPages[TCColonists.TabPages.IndexOfKey(e.ColonistName)];
                var tempCIP = (ColonistInfoPanel) tempTab.Controls[0];
                var tempColonist = tempCIP.Colonist;

                ColonyClass.Colony.Colonists.Remove(tempColonist);
                ColonyClass.Colony.ColonistSetpoints.Remove(ColonyClass.Colony.ColonistSetpoints
                                                                       .FirstOrDefault(x => x.Colonist
                                                                                            == e.ColonistName));
                TCColonists.TabPages.RemoveByKey(e.ColonistName);
            }
        }

        /// <summary>
        ///     Distributes colonists loaded by <see cref="LoadColony" /> to individual <see cref="ColonistInfoPanel" /> instances
        ///     and embeds them in distinct <see cref="TabPage" />s.
        /// </summary>
        /// <param name="colonists">
        ///     The list of <see cref="ColonistClass" /> objects to deal out.
        /// </param>
        public void DealColonists(IEnumerable<ColonistClass> colonists) {
            foreach (var colonist in colonists) {
                var tempCIP = new ColonistInfoPanel();
                tempCIP.CopyColonist(colonist);
                var tempTab = new TabPage(tempCIP.Colonist.Name) {Name = tempCIP.Colonist.Name};

                CIPTestAdd.Dispose();
                TCColonists.TabPages[0].Controls.Clear();
                CIPTestAdd = new ColonistInfoPanel {Name = "CIPTestAdd"};
                TCColonists.TabPages[0].Controls.Add(CIPTestAdd);
                CIPTestAdd.AddRemoveColonistEvent += AddRemoveColonistTab;

                tempCIP.colonistHeaderPanel1.BtnAddRemoveColonist.Text = @"Remove Colonist";
                tempCIP.colonistHeaderPanel1.TxtColonistName.Text = tempCIP.Colonist.Name;
                tempCIP.AddRemoveColonistEvent += AddRemoveColonistTab;
                tempCIP.Name = $"CIP{tempCIP.Colonist.Name}";

                tempTab.DataBindings.Add(nameof(Name), tempCIP.Colonist, "Name");
                tempTab.DataBindings.Add(nameof(TabPage.Text), tempCIP.Colonist, "Name");
                tempTab.Controls.Add(tempCIP);

                TCColonists.TabPages.Add(tempTab);
                ColonyClass.Colony.Colonists.Add(tempCIP.Colonist);
                TCColonists.SelectedTab = tempTab;
            }
        }

        /// <summary>
        ///     Clears all colonist tabs in <see cref="TCColonists" />.
        /// </summary>
        public void ClearTabs() {
            foreach (TabPage t in TCColonists.TabPages)
                if (t.Name != "TabTestAdd")
                    TCColonists.TabPages.Remove(t);
        }

        /// <summary>
        ///     Closes the program when the <see cref="exitToolStripMenuItem" /> is clicked.
        /// </summary>
        /// <param name="sender">
        ///     Generic object sender (should be the <see cref="exitToolStripMenuItem" />).
        /// </param>
        /// <param name="e">
        ///     Generic event arguments.
        /// </param>
        private void ExitProgram(object sender, EventArgs e) {
            Close();
        }

        /// <summary>
        ///     Calls <see cref="ColonyClass.SaveColony" /> when the <see cref="saveColonyToolStripMenuItem" /> is clicked.
        /// </summary>
        /// <param name="sender">
        ///     Generic object sender (should be the <see cref="saveColonyToolStripMenuItem" />).
        /// </param>
        /// <param name="e">
        ///     Generic event arguments.
        /// </param>
        private void SaveColony(object sender, EventArgs e) {
            ColonyClass.SaveColony();
        }

        /// <summary>
        ///     Calls <see cref="ColonyClass.LoadColony" /> when the <see cref="saveColonyToolStripMenuItem" /> is clicked.
        /// </summary>
        /// <param name="sender">
        ///     Generic object sender (should be the <see cref="loadColonyToolStripMenuItem" />).
        /// </param>
        /// <param name="e">
        ///     Generic event arguments.
        /// </param>
        private void LoadColony(object sender, EventArgs e) {
            ColonyClass.LoadColony(this);
        }
    }
}