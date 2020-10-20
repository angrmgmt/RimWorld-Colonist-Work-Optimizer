using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace RimWorld_Colonist_Work_Optimizer {
    /// <summary>
    ///     Represents a single colonist.
    /// </summary>
    [Serializable]
    public partial class ColonistClass : BindableObject {
        private bool _isInColony;
        private string _name;
        private ColonistOverviewClass _overview;
        private ColonistSkillsClass _skills;
        private ColonistWorkClass _work;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ColonistClass" /> class, with name "Test" and 0-valued skills.
        /// </summary>
        public ColonistClass() {
            _name = "Test";
            _isInColony = false;
            _skills = new ColonistSkillsClass();
            _work = new ColonistWorkClass(_skills);
            _overview = new ColonistOverviewClass();
            MakeLocationalWorkLists(_work.GetWorkList().ToList());
            Work.PropertyChanged += UpdateWorkValues;

            _skills.PropertyChanged += ChangeNotification;
            _work.PropertyChanged += ChangeNotification;
            _overview.PropertyChanged += ChangeNotification;
        }

        /// <summary>
        ///     The colonist's name.
        /// </summary>
        public string Name {
            get => _name;
            set {
                if (value == _name) return;
                _name = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's skills represented by instances of <see cref="SkillClass" />.
        /// </summary>
        public ColonistSkillsClass Skills {
            get => _skills;
            set {
                if (value == _skills) return;
                _skills = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's work types represented by instances of <see cref="ColonistWorkClass" />.
        /// </summary>
        public ColonistWorkClass Work {
            get => _work;
            set {
                if (value == _work) return;
                _work = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's overview stats.
        /// </summary>
        public ColonistOverviewClass Overview {
            get => _overview;
            set {
                if (value == _overview) return;
                _overview = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     True if the colonist has joined the colony, false otherwise.
        /// </summary>
        public bool IsInColony {
            get => _isInColony;
            set {
                if (value == _isInColony) return;
                _isInColony = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     Collection of work done primarily inside.
        /// </summary>
        public ObservableCollection<WorkClass> InsideWork { get; set; }

        /// <summary>
        ///     Collection of work done either inside or outside, but likely at base.
        /// </summary>
        public ObservableCollection<WorkClass> HybridWork { get; set; }

        /// <summary>
        ///     Collection of work done primarily outside.
        /// </summary>
        public ObservableCollection<WorkClass> OutsideWork { get; set; }

        /// <summary>
        ///     Collection of specializations available to colonist.
        /// </summary>
        /// <remarks>
        ///     List contains different items depending on whether colonist is in colony or not.
        /// </remarks>
        public BindingList<string> Specializations { get; set; } = new BindingList<string>();

        /// <summary>
        ///     Rudimentary specializations for skilled colonists.
        /// </summary>
        [XmlIgnore]
        public Dictionary<string, string> SpecializationsT1 { get; } = new Dictionary<string, string> {
            {"Construct", "Worker"},
            {"Mine", "Worker"},
            {"Smith", "Worker"},
            {"Tailor", "Worker"},
            {"Craft", "Worker"},
            {"Grow", "Worker"},
            {"PlantCut", "Worker"},
            {"Handle", "Worker"},
            {"Hunt", "Worker"},
            {"Cook", "Worker"},
            {"Doctor", "Doctor"},
            {"Research", "Researcher"},
            {"Art", "Artist"},
            {"Social", "Socialite"},
            {"Melee", "Soldier"},
            {"Shooting", "Soldier"}
        };

        /// <summary>
        ///     Specializations for skilled colonists who are in the top 10% within the colony.
        /// </summary>
        [XmlIgnore]
        public Dictionary<string, string> SpecializationsT2 { get; } = new Dictionary<string, string> {
            {"Construct", "Builder"},
            {"Mine", "Miner"},
            {"Smith", "Crafter"},
            {"Tailor", "Crafter"},
            {"Craft", "Crafter"},
            {"Grow", "Farmer"},
            {"PlantCut", "Logger"},
            {"Handle", "Tamer"},
            {"Hunt", "Hunter"},
            {"Cook", "Chef"},
            {"Doctor", "Doctor"},
            {"Research", "Researcher"},
            {"Art", "Artist"},
            {"Managing", "Manager"},
            {"Warden", "Warden"},
            {"Social", "Trader"},
            {"Melee", "Bruiser"},
            {"Shooting", "Gunner"},
            {"Animals", "Fisher"}
        };

        /// <summary>
        ///     Re-raises property change notification for visibility in <see cref="ColonyClass.Colonists" /> list.
        /// </summary>
        /// <param name="sender">
        ///     Generic object sender (should be one of the change-notifying subclasses of <see cref="ColonistClass" />).
        /// </param>
        /// <param name="e">
        ///     Contains the name of the property that changed.
        /// </param>
        /// <remarks>
        ///     For some reason, colonists do not report property changes to the list without this.
        /// </remarks>
        private void ChangeNotification(object sender, PropertyChangedEventArgs e) {
            OnPropertyChanged(e.PropertyName);
        }

        /// <summary>
        ///     Computes the necessary properties for colonist work value analysis.
        /// </summary>
        /// <param name="sender">
        ///     The <see cref="WorkClass" /> from one of the work location lists whose property changed.
        /// </param>
        /// <param name="e">
        ///     The changed property name.
        /// </param>
        private void UpdateWorkValues(object sender, PropertyChangedEventArgs e) {
            var homeVals = (from work in InsideWork select work.PercentValue).ToList();
            var awayVals = (from work in OutsideWork select work.PercentValue).ToList();
            var allVals =
                from work in Work.GetWorkList()
                where work.Name != "Haul" && work.Name != "Clean"
                select work.PercentValue;

            foreach (var work in HybridWork) {
                if (work.Name == "Haul" || work.Name == "Clean") continue;

                homeVals.Add(work.PercentValue);
                awayVals.Add(work.PercentValue);
            }

            Overview.HomeValue = homeVals.Average();
            Overview.AwayValue = awayVals.Average();
            Overview.AverageValue = allVals.Average();

            if (IsInColony) return;

            var skipList = new List<string> {
                "Firefight",
                "Patient",
                "Bedrest",
                "Basic",
                "Haul",
                "Clean"
            };

            foreach (var work in Work.GetWorkList())
                if (!skipList.Contains(work.Name))
                    work.ConditionalValue = work.PercentValue - ColonyClass.Colony.AverageWorkVals[work.Name];
            FindSpecializations();
        }

        /// <summary>
        ///     Checks for colonist specializations available to the colonist.
        /// </summary>
        public void FindSpecializations() {
            Specializations.Clear();

            foreach (var role in GetWorkSpecializations()) Specializations.Add(role);
            foreach (var role in GetSkillSpecializations()) Specializations.Add(role);

            if (Specializations.Count == 0) Specializations.Add("Janitor");
        }

        /// <summary>
        ///     Retrieves specializations based on <see cref="SkillClass" />es.
        /// </summary>
        /// <returns>
        ///     A <see cref="List{T}" /> containing the names of skill-based specializations.
        /// </returns>
        public List<string> GetSkillSpecializations() {
            var relevantT1Skills = Skills.GetSkillList()
                                         .Where(skill => SpecializationsT1.ContainsKey(skill.Name) && skill.IsSkilled)
                                         .Distinct()
                                         .ToList();
            var specializations = relevantT1Skills.Select(x => SpecializationsT1[x.Name]).Distinct().ToList();

            if (!IsInColony) return specializations;

            var relevantT2Skills = Skills.GetSkillList()
                                         .Where(skill => SpecializationsT2.ContainsKey(skill.Name)
                                                         && skill.IsSkilled
                                                         && skill.SkillValue
                                                         * skill.GetPassionMultiplier()
                                                         / ColonyClass.Colony.GetMaxSkillValue(skill.Name)
                                                         >= 0.9)
                                         .Distinct()
                                         .ToList();

            specializations = relevantT2Skills.Select(x => SpecializationsT2[x.Name])
                                              .Concat(relevantT1Skills.Except(relevantT2Skills)
                                                                      .Select(x => SpecializationsT1[x.Name]))
                                              .Distinct()
                                              .ToList();

            return specializations;
        }

        /// <summary>
        ///     Retrieves specializations based on <see cref="WorkClass" />es.
        /// </summary>
        /// <returns>
        ///     A <see cref="List{T}" /> containing the names of work-based specializations.
        /// </returns>
        public List<string> GetWorkSpecializations() {
            var relevantT1Work = Work.GetWorkList()
                                     .Where(work => SpecializationsT1.ContainsKey(work.Name)
                                                    && work.AdjustedSkillValue >= 10)
                                     .Distinct()
                                     .ToList();
            var specializations = relevantT1Work.Select(x => SpecializationsT1[x.Name]).Distinct().ToList();

            if (!IsInColony) return specializations;

            var relevantT2Work = Work.GetWorkList()
                                     .Where(work => SpecializationsT2.ContainsKey(work.Name)
                                                    && work.AdjustedSkillValue >= 10
                                                    && work.ConditionalValue >= 0.9)
                                     .Distinct()
                                     .ToList();
            specializations = relevantT2Work.Select(x => SpecializationsT2[x.Name])
                                            .Concat(relevantT1Work.Except(relevantT2Work)
                                                                  .Select(x => SpecializationsT1[x.Name]))
                                            .Distinct()
                                            .ToList();

            return specializations;
        }

        /// <summary>
        ///     Creates lists of work based on the location at which they are primarily done.
        /// </summary>
        /// <param name="workList">
        ///     An <see cref="IReadOnlyCollection{T}" /> containing the <see cref="WorkClass" /> objects from which to create the
        ///     list.
        /// </param>
        private void MakeLocationalWorkLists(IReadOnlyCollection<WorkClass> workList) {
            InsideWork = new ObservableCollection<WorkClass>(
                                                             from workClass in workList
                                                             where Equals(workClass.WorkLocation,
                                                                          WorkClass.WorkLocationType.Inside)
                                                             select workClass);
            foreach (var work in InsideWork) work.PropertyChanged += UpdateWorkValues;
            HybridWork = new ObservableCollection<WorkClass>(
                                                             from workClass in workList
                                                             where Equals(workClass.WorkLocation,
                                                                          WorkClass.WorkLocationType.Hybrid)
                                                             select workClass);
            foreach (var work in HybridWork) work.PropertyChanged += UpdateWorkValues;
            OutsideWork = new ObservableCollection<WorkClass>(
                                                              from workClass in workList
                                                              where Equals(workClass.WorkLocation,
                                                                           WorkClass.WorkLocationType.Outside)
                                                              select workClass);
            foreach (var work in OutsideWork) work.PropertyChanged += UpdateWorkValues;
        }


        /// <summary>
        ///     Creates a data binding for the named <see cref="Control" /> and given <see cref="BindableObject" /> instance.  To
        ///     be used on <see cref="SkillClass" /> and <see cref="WorkClass" /> instances.
        /// </summary>
        /// <param name="controlName">
        ///     The name of the <see cref="Control" /> to which data should be bound.
        /// </param>
        /// <param name="skill">
        ///     An object derived from  <see cref="BindableObject" />, having either <see cref="SkillClass" /> or
        ///     <see cref="WorkClass" /> type.
        /// </param>
        /// <returns>
        ///     A bespoke <see cref="Binding" /> for the arguments.
        /// </returns>
        public Binding GenerateBinding(string controlName, SkillClass skill) {
            var tempBinding = Skills.GetSkillBinding(controlName, this, skill);

            tempBinding.ControlUpdateMode = ControlUpdateMode.Never;
            tempBinding.DataSourceUpdateMode = DataSourceUpdateMode.OnPropertyChanged;

            tempBinding.NullValue = "";
            tempBinding.DataSourceNullValue = "";

            return tempBinding;
        }

        /// <summary>
        ///     Creates a data binding for the named <see cref="Control" />.
        /// </summary>
        /// <param name="controlName">
        ///     The name of the <see cref="Control" /> to which data should be bound.
        /// </param>
        /// <returns>
        ///     A bespoke <see cref="Binding" /> for the arguments.
        /// </returns>
        public Binding GenerateBinding(string controlName) {
            var tempBinding = Work.GetAverageBinding(controlName, this);

            tempBinding.FormattingEnabled = true;

            var bindingField = tempBinding.BindingMemberInfo.BindingField;

            if (bindingField.Contains("ConditionalValue") || bindingField.Contains("PercentValue"))
                tempBinding.FormatString = "P2";
            else
                tempBinding.FormatString = "F2";

            tempBinding.NullValue = "";
            tempBinding.DataSourceNullValue = "";

            return tempBinding;
        }
    }
}