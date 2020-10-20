using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace RimWorld_Colonist_Work_Optimizer {
    /// <summary>
    ///     Panel to display/accept all colonist skill and work information.
    /// </summary>
    [Serializable]
    public partial class ColonistInfoPanel : UserControl {
        /// <summary>
        ///     Event delegate for <see cref="AddRemoveColonistEvent" />.
        /// </summary>
        /// <param name="e">
        ///     The <see cref="AddRemoveColonistEventArgs" /> associated with the event.
        /// </param>
        public delegate void AddRemoveColonistHandler(AddRemoveColonistEventArgs e);

        private ColonistClass _colonist = new ColonistClass();

        /// <summary>
        ///     Initializes a new instance of the <see cref="ColonistInfoPanel" />, complete with new <see cref="ColonistClass" />.
        /// </summary>
        public ColonistInfoPanel() {
            InitializeComponent();
            InitializePanel();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ColonistInfoPanel" />, created with a given
        ///     <see cref="ColonistClass" />.
        /// </summary>
        /// <param name="colonist">
        ///     The <see cref="ColonistClass" /> instance to use as for the <see cref="Colonist" />.
        /// </param>
        public ColonistInfoPanel(ColonistClass colonist) {
            InitializeComponent();
            Colonist = colonist;
            InitializePanel();
        }

        /// <summary>
        ///     The <see cref="ColonistClass" /> for which information is displayed.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ColonistClass Colonist {
            get => _colonist;
            set {
                if (value == null || value == _colonist) return;

                _colonist = value;
            }
        }

        /// <summary>
        ///     Occurs when a colonist is added to or removed from the colony.
        /// </summary>
        [Browsable(true)]
        public event AddRemoveColonistHandler AddRemoveColonistEvent;

        /// <summary>
        ///     Initializes the four <see cref="UserControl" />-derived controls on the form with colonist data.
        /// </summary>
        internal void InitializePanel() {
            InitializeHeaderPanel();
            InitializeSkillGrid();
            InitializeWorkGrid();
            InitializeOverviewPanel();
        }

        /// <summary>
        ///     Initializes the <see cref="ColonistWorkGrid" /> by binding the colonist's work and average work lists to
        ///     <see cref="ColonistWorkGrid.DGVColonistWork" /> and <see cref="ColonistWorkGrid.DGVColonistAverages" />,
        ///     respectively.
        /// </summary>
        private void InitializeWorkGrid() {
            var bindingWorkList = Colonist.Work.GetBindingWorkList();
            var averageWorkList = new BindingList<ColonistClass.AverageWorkClass> {Colonist.Work.AverageWork};
            colonistWorkGrid1.BindData(ref bindingWorkList, ref averageWorkList);
        }

        /// <summary>
        ///     Initializes the <see cref="ColonistHeaderPanel" /> by binding the colonist's name to the provided
        ///     <see cref="TextBox" />.
        /// </summary>
        /// <remarks>
        ///     Will also display selectable role specializations.
        /// </remarks>
        private void InitializeHeaderPanel() {
            if (colonistHeaderPanel1.TxtColonistName.DataBindings.Count > 0)
                colonistHeaderPanel1.TxtColonistName.DataBindings.Clear();
            colonistHeaderPanel1.TxtColonistName.DataBindings.Add(new Binding(nameof(TextBox.Text),
                                                                              Colonist,
                                                                              "Name",
                                                                              false,
                                                                              DataSourceUpdateMode.OnPropertyChanged,
                                                                              "Test"));
            colonistHeaderPanel1.BtnAddRemoveColonist.Click += AddRemoveColonist;
            colonistHeaderPanel1.LstSpecialistOpportunities.DataSource = Colonist.Specializations;
        }

        /// <summary>
        ///     Initializes the <see cref="ColonistSkillGrid" /> by binding relevant <see cref="ColonistClass.SkillClass" />
        ///     properties to controls.
        /// </summary>
        private void InitializeSkillGrid() {
            foreach (var skill in Colonist.Skills.GetSkillList()) {
                var tempChbCanDo = (CheckBox) colonistSkillGrid1.Controls.Find($"Chb{skill.Name}", true)[0];
                var tempNudValue = (NumericUpDown) colonistSkillGrid1.Controls.Find($"Nud{skill.Name}Value", true)[0];
                var tempNudPassion =
                    (NumericUpDown) colonistSkillGrid1.Controls.Find($"Nud{skill.Name}Passion", true)[0];

                if (tempChbCanDo.DataBindings.Count > 0) tempChbCanDo.DataBindings.Clear();
                if (tempNudValue.DataBindings.Count > 0) tempNudValue.DataBindings.Clear();
                if (tempNudPassion.DataBindings.Count > 0) tempNudPassion.DataBindings.Clear();

                tempChbCanDo.DataBindings.Add(Colonist.GenerateBinding(tempChbCanDo.Name, skill));
                tempNudValue.DataBindings.Add(Colonist.GenerateBinding(tempNudValue.Name, skill));
                tempNudPassion.DataBindings.Add(Colonist.GenerateBinding(tempNudPassion.Name, skill));
            }
        }

        /// <summary>
        ///     Initializes the <see cref="ColonistOverviewPanel" /> by binding the colonist's overview values to
        ///     <see cref="ColonistOverviewPanel.DGVOverview" />.
        /// </summary>
        private void InitializeOverviewPanel() {
            var overview = Colonist.Overview;
            colonistOverviewPanel1.BindData(ref overview);
        }

        /// <summary>
        ///     Manages addition or removal of colonist to colony by propagating event chain.
        /// </summary>
        /// <param name="sender">
        ///     Generic object sender (should be the Add/Remove Colonist <see cref="Button" />).
        /// </param>
        /// <param name="e">
        ///     Generic event arguments.
        /// </param>
        public void AddRemoveColonist(object sender, EventArgs e) {
            if (Colonist == null) return;

            AddRemoveColonistEvent?.Invoke(new AddRemoveColonistEventArgs {
                AddingColonist = !Colonist.IsInColony, ColonistName = Colonist.Name
            });
        }

        /// <summary>
        ///     Copies the requisite values from a given <see cref="ColonistClass" /> to the <see cref="Colonist" /> represented by
        ///     the control.
        /// </summary>
        /// <param name="colonist">
        ///     The <see cref="ColonistClass" /> instance from which to copy values.
        /// </param>
        internal void CopyColonist(ColonistClass colonist) {
            colonistHeaderPanel1.TxtColonistName.Text = colonist.Name;
            Colonist.Name = colonist.Name;

            foreach (var skill in colonist.Skills.GetSkillList()) {
                var tempChbCanDo = (CheckBox) colonistSkillGrid1.Controls.Find($"Chb{skill.Name}", true)[0];
                var tempNudValue = (NumericUpDown) colonistSkillGrid1.Controls.Find($"Nud{skill.Name}Value", true)[0];
                var tempNudPassion =
                    (NumericUpDown) colonistSkillGrid1.Controls.Find($"Nud{skill.Name}Passion", true)[0];
                var tempSkill = colonist.Skills.GetSkillList().First(x => x.Name == skill.Name);

                tempChbCanDo.Checked = tempSkill.CanDo;
                tempNudValue.Value = tempSkill.SkillValue;
                tempNudPassion.Value = tempSkill.Passion;
            }

            foreach (var work in colonist.Work.GetWorkList()) {
                var tempWork = Colonist.Work.GetWorkList().FirstOrDefault(x => x.Name == work.Name);

                if (tempWork == null) continue;

                tempWork.CanDo = work.CanDo;
                tempWork.Modifier = work.Modifier;
            }

            colonistWorkGrid1.ForcePush(Colonist.Work.GetWorkList());
        }
    }

    /// <summary>
    ///     Provides data for the <see cref="ColonistInfoPanel.AddRemoveColonistEvent" />.
    /// </summary>
    public class AddRemoveColonistEventArgs : EventArgs {
        /// <summary>
        ///     True if the colonist is being added to the colony, false otherwise.
        /// </summary>
        public bool AddingColonist { get; set; }

        /// <summary>
        ///     The name of the colonist for which the event was raised.
        /// </summary>
        public string ColonistName { get; set; }
    }
}