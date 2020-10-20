using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;
using RimWorld_Colonist_Work_Optimizer.Properties;

namespace RimWorld_Colonist_Work_Optimizer {
    /// <summary>
    ///     Represents a colony of colonists, each represented by a <see cref="ColonistClass" /> instance.
    /// </summary>
    [Serializable]
    public sealed class ColonyClass : BindableObject {
        private float _averageArt;
        private float _averageAway;
        private float _averageCleaning;
        private float _averageCombat;
        private float _averageConstruct;
        private float _averageCook;
        private float _averageCraft;
        private float _averageDoctor;
        private float _averageFish;
        private float _averageGeneral;
        private float _averageGrow;
        private float _averageHandle;
        private float _averageHauling;
        private float _averageHome;
        private float _averageHunt;
        private float _averageManaging;
        private float _averageMine;
        private float _averagePlantCut;
        private float _averageResearch;
        private float _averageSmith;
        private float _averageSocial;
        private float _averageTailor;
        private float _averageWarden;
        private float _averageWriting;
        private string _faction;
        private string _name;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ColonyClass" /> class with no colonists.
        /// </summary>
        public ColonyClass() {
            Colonists.ListChanged += ColonyUpdate;
            InitializeDictionaries();
        }

        /// <summary>
        ///     Singleton instance of the <see cref="ColonyClass" /> class.
        /// </summary>
        public static ColonyClass Colony { get; } = new ColonyClass();

        /// <summary>
        ///     A list of <see cref="SetpointClass" /> objects to be bound to <see cref="ColonyPriorityGrid.DGVPriorities" />.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BindingList<SetpointClass> ColonistSetpoints { get; } = new BindingList<SetpointClass>();

        /// <summary>
        ///     A list of <see cref="AverageClass" /> objects to be bound to <see cref="ColonyInfoPanel.DGVColonyInfo" />.
        /// </summary>
        public BindingList<AverageClass> ColonyAverages { get; } = new BindingList<AverageClass>();

        /// <summary>
        ///     A collection of <see cref="ColonistClass" /> members of the colony.
        /// </summary>
        public BindingList<ColonistClass> Colonists { get; } = new BindingList<ColonistClass>();

        /// <summary>
        ///     Maps work names to their average values across the colonists in the colony.
        /// </summary>
        public Dictionary<string, float> AverageWorkVals { get; set; }

        /// <summary>
        ///     Maps work names to their maximum values across the colonists in the colony.
        /// </summary>
        public Dictionary<string, float> MaxWorkVals { get; set; }

        /// <summary>
        ///     Maps skill names to their average values across the colonists in the colony.
        /// </summary>
        public Dictionary<string, float> AverageSkillVals { get; set; }

        /// <summary>
        ///     The name of the colony.
        /// </summary>
        [UsedImplicitly]
        public string Name {
            get => _name;
            set {
                if (value == _name) return;
                _name = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The faction of the colony.
        /// </summary>
        [UsedImplicitly]
        public string Faction {
            get => _faction;
            set {
                if (value == _faction) return;
                _faction = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The general average work value of the colony across all work/skill types.
        /// </summary>
        public float AverageGeneral {
            get => _averageGeneral;
            set {
                if (Math.Abs(value - _averageGeneral) < 1e-5) return;
                _averageGeneral = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Doctor skill.
        /// </summary>
        public float AverageDoctor {
            get => _averageDoctor;
            set {
                if (Math.Abs(value - _averageDoctor) < 1e-5) return;
                _averageDoctor = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Warden skill.
        /// </summary>
        public float AverageWarden {
            get => _averageWarden;
            set {
                if (Math.Abs(value - _averageWarden) < 1e-5) return;
                _averageWarden = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Handle skill.
        /// </summary>
        public float AverageHandle {
            get => _averageHandle;
            set {
                if (Math.Abs(value - _averageHandle) < 1e-5) return;
                _averageHandle = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Cook skill.
        /// </summary>
        public float AverageCook {
            get => _averageCook;
            set {
                if (Math.Abs(value - _averageCook) < 1e-5) return;
                _averageCook = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Hunt skill.
        /// </summary>
        public float AverageHunt {
            get => _averageHunt;
            set {
                if (Math.Abs(value - _averageHunt) < 1e-5) return;
                _averageHunt = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Fish skill.
        /// </summary>
        public float AverageFish {
            get => _averageFish;
            set {
                if (Math.Abs(value - _averageFish) < 1e-5) return;
                _averageFish = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Construct skill.
        /// </summary>
        public float AverageConstruct {
            get => _averageConstruct;
            set {
                if (Math.Abs(value - _averageConstruct) < 1e-5) return;
                _averageConstruct = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Grow skill.
        /// </summary>
        public float AverageGrow {
            get => _averageGrow;
            set {
                if (Math.Abs(value - _averageGrow) < 1e-5) return;
                _averageGrow = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Mine skill.
        /// </summary>
        public float AverageMine {
            get => _averageMine;
            set {
                if (Math.Abs(value - _averageMine) < 1e-5) return;
                _averageMine = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average PlantCut skill.
        /// </summary>
        public float AveragePlantCut {
            get => _averagePlantCut;
            set {
                if (Math.Abs(value - _averagePlantCut) < 1e-5) return;
                _averagePlantCut = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Smith skill.
        /// </summary>
        public float AverageSmith {
            get => _averageSmith;
            set {
                if (Math.Abs(value - _averageSmith) < 1e-5) return;
                _averageSmith = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Tailor skill.
        /// </summary>
        public float AverageTailor {
            get => _averageTailor;
            set {
                if (Math.Abs(value - _averageTailor) < 1e-5) return;
                _averageTailor = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Art skill.
        /// </summary>
        public float AverageArt {
            get => _averageArt;
            set {
                if (Math.Abs(value - _averageArt) < 1e-5) return;
                _averageArt = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Craft skill.
        /// </summary>
        public float AverageCraft {
            get => _averageCraft;
            set {
                if (Math.Abs(value - _averageCraft) < 1e-5) return;
                _averageCraft = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Research skill.
        /// </summary>
        public float AverageResearch {
            get => _averageResearch;
            set {
                if (Math.Abs(value - _averageResearch) < 1e-5) return;
                _averageResearch = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Managing skill.
        /// </summary>
        public float AverageManaging {
            get => _averageManaging;
            set {
                if (Math.Abs(value - _averageManaging) < 1e-5) return;
                _averageManaging = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Writing skill.
        /// </summary>
        public float AverageWriting {
            get => _averageWriting;
            set {
                if (Math.Abs(value - _averageWriting) < 1e-5) return;
                _averageWriting = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Hauling skill.
        /// </summary>
        public float AverageHauling {
            get => _averageHauling;
            set {
                if (Math.Abs(value - _averageHauling) < 1e-5) return;
                _averageHauling = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Cleaning skill.
        /// </summary>
        public float AverageCleaning {
            get => _averageCleaning;
            set {
                if (Math.Abs(value - _averageCleaning) < 1e-5) return;
                _averageCleaning = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Combat skill.
        /// </summary>
        public float AverageCombat {
            get => _averageCombat;
            set {
                if (Math.Abs(value - _averageCombat) < 1e-5) return;
                _averageCombat = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average Social skill.
        /// </summary>
        public float AverageSocial {
            get => _averageSocial;
            set {
                if (Math.Abs(value - _averageSocial) < 1e-5) return;
                _averageSocial = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average work skill on duties in the interior of the base.
        /// </summary>
        public float AverageHome {
            get => _averageHome;
            set {
                if (Math.Abs(value - _averageHome) < 1e-5) return;
                _averageHome = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colony's average work skill on duties away from the interior of the base.
        /// </summary>
        public float AverageAway {
            get => _averageAway;
            set {
                if (Math.Abs(value - _averageAway) < 1e-5) return;
                _averageAway = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     Gets a fresh <see cref="ColonistClass" /> instance to use as a template.
        /// </summary>
        /// <returns>
        ///     An instance of the <see cref="ColonistClass" /> initialized to default values.
        /// </returns>
        private ColonistClass GetDummyColonist() {
            return new ColonistClass();
        }

        /// <summary>
        ///     Initializes the <see cref="AverageWorkVals" />, <see cref="MaxWorkVals" />, and <see cref="AverageSkillVals" />
        ///     dictionaries with zero-valued mappings.
        /// </summary>
        /// <param name="isNew">
        ///     True if the dictionaries are being created for the first time, false if being re-initialized.
        /// </param>
        private void InitializeDictionaries(bool isNew = true) {
            var skillNames = from skill in GetDummyColonist().Skills.GetSkillList() select skill.Name;
            var workNames = from work in GetDummyColonist().Work.GetWorkList() select work.Name;

            if (isNew) {
                AverageWorkVals = new Dictionary<string, float>();
                MaxWorkVals = new Dictionary<string, float>();
                AverageSkillVals = new Dictionary<string, float>();

                foreach (var workName in workNames.Where(x => !new[] {"Haul", "Clean"}.Contains(x)))
                    AverageWorkVals.Add(workName, 0f);

                AverageWorkVals.Add("Haul", 0f);
                AverageWorkVals.Add("Clean", 0f);
                AverageWorkVals.Add("Combat", 0f);
                AverageWorkVals.Add("Social", 0f);
                AverageWorkVals.Add("Home", 0f);
                AverageWorkVals.Add("Away", 0f);
                AverageWorkVals.Add("General", 0f);

                MaxWorkVals = AverageWorkVals.ToDictionary(x => x.Key, x => 0f);

                foreach (var skillName in skillNames) AverageSkillVals.Add(skillName, 0f);
            } else {
                AverageWorkVals = AverageWorkVals.ToDictionary(x => x.Key, x => 0f);
                MaxWorkVals = MaxWorkVals.ToDictionary(x => x.Key, x => 0f);
                AverageSkillVals = AverageSkillVals.ToDictionary(x => x.Key, x => 0f);
            }
        }

        /// <summary>
        ///     Handles the addition to or removal from <see cref="Colonists" /> for colonists.
        /// </summary>
        /// <param name="sender">
        ///     Generic <see cref="object" /> sender (should be the <see cref="BindingList{T}" /> of
        ///     <see cref="ColonistClass" />, <see cref="Colonists" />).
        /// </param>
        /// <param name="e">
        ///     The <see cref="ListChangedEventArgs" /> containing list change information.
        /// </param>
        private void ColonyUpdate(object sender, ListChangedEventArgs e) {
            ColonistClass colonist;

            // ReSharper disable once SwitchStatementHandlesSomeKnownEnumValuesWithDefault
            switch (e.ListChangedType) {
                case ListChangedType.ItemAdded:
                    colonist = Colonists[e.NewIndex];
                    colonist.PropertyChanged -= ColonyWorkUpdate;
                    colonist.PropertyChanged += ColonyWorkUpdate;
                    colonist.IsInColony = true;
                    ColonistSetpoints.Add(new SetpointClass(ref colonist));

                    break;
                case ListChangedType.ItemDeleted:
                    if (Colonists.Count == 0) ResetColony();

                    break;
                case ListChangedType.ItemChanged:
                    colonist = Colonists[e.NewIndex];

                    ColonyWorkUpdate(colonist, new PropertyChangedEventArgs(e.PropertyDescriptor?.Name));
                    break;
                case ListChangedType.Reset:
                    if (Colonists.Count == 0) ResetColony();

                    break;
                default: return;
            }
        }

        /// <summary>
        ///     Sets all Average* properties to zero and re-initializes the dictionary properties.
        /// </summary>
        private void ResetColony() {
            AverageGeneral = 0f;
            AverageDoctor = 0f;
            AverageWarden = 0f;
            AverageHandle = 0f;
            AverageCook = 0f;
            AverageHunt = 0f;
            AverageFish = 0f;
            AverageConstruct = 0f;
            AverageGrow = 0f;
            AverageMine = 0f;
            AveragePlantCut = 0f;
            AverageSmith = 0f;
            AverageTailor = 0f;
            AverageArt = 0f;
            AverageCraft = 0f;
            AverageResearch = 0f;
            AverageManaging = 0f;
            AverageWriting = 0f;
            AverageHauling = 0f;
            AverageCleaning = 0f;
            AverageCombat = 0f;
            AverageSocial = 0f;
            AverageHome = 0f;
            AverageAway = 0f;

            ColonistSetpoints.Clear();
            InitializeDictionaries(false);
            AssignValues();
        }

        /// <summary>
        ///     Updates the computed values for the colony when <see cref="ColonistClass" /> properties change.
        /// </summary>
        /// <param name="sender">
        ///     Generic <see cref="object" /> sender.
        /// </param>
        /// <param name="e">
        ///     The <see cref="PropertyChangedEventArgs" /> containing the name of the changed property.
        /// </param>
        private void ColonyWorkUpdate(object sender, PropertyChangedEventArgs e) {
            if (Colonists.Count == 0) {
                ResetColony();
            } else {
                foreach (var work in GetDummyColonist().Work.GetWorkList())
                    AverageWorkVals[work.Name] = SliceListOnWork(work.Name).Average(x => x.PercentValue);

                foreach (var skill in GetDummyColonist().Skills.GetSkillList())
                    AverageSkillVals[skill.Name] = SliceListOnSkills(skill.Name)
                        .Average(x => x.SkillValue * x.GetPassionMultiplier());

                AverageWorkVals["Home"] = Colonists.Average(x => x.Overview.HomeValue);
                AverageWorkVals["Away"] = Colonists.Average(x => x.Overview.AwayValue);

                ComputeMaxVals();
                ComputeConditionalValues();
                ComputeSupportValues();
                ComputeSetpoints();
                FindSpecialists();
                AssignValues();
            }
        }

        /// <summary>
        ///     Finds specialists amongst colonists to preferentially assign to certain tasks by calling
        ///     <see cref="ColonistClass.FindSpecializations" /> for each.
        /// </summary>
        private void FindSpecialists() {
            foreach (var colonist in Colonists) colonist.FindSpecializations();
        }

        /// <summary>
        ///     Gets the maximum skill value among all colonists for a given skill.
        /// </summary>
        /// <param name="name">
        ///     The name of the <see cref="ColonistClass.SkillClass" /> for which the colony's maximum should be retrieved.
        /// </param>
        /// <returns>
        ///     The maximum skill value as a <see cref="float" />.
        /// </returns>
        public float GetMaxSkillValue(string name) {
            return SliceListOnSkills(name).Max(x => x.SkillValue * x.GetPassionMultiplier());
        }

        /// <summary>
        ///     Gets the maximum adjusted skill value among all colonists for a given work type.
        /// </summary>
        /// <param name="name">
        ///     The name of the <see cref="ColonistClass.WorkClass" /> for which the colony's maximum should be retrieved.
        /// </param>
        /// <returns>
        ///     The maximum adjusted skill value as a <see cref="float" />.
        /// </returns>
        public float GetMaxAdjustedWorkValue(string name) {
            return SliceListOnWork(name).Max(x => x.AdjustedSkillValue);
        }

        /// <summary>
        ///     Gets the adjusted percent value for a specific colonist, considering the maximum adjusted skill value among all
        ///     colonists.
        /// </summary>
        /// <param name="name">
        ///     The name of the <see cref="ColonistClass.WorkClass" /> for which the adjusted percent value should be computed.
        /// </param>
        /// <param name="colonist">
        ///     The <see cref="ColonistClass" /> for which the adjusted percent value should be computed.
        /// </param>
        /// <returns>
        ///     The adjusted percent value as a <see cref="float" />.
        /// </returns>
        public float GetAdjustedPercentValue(string name, ColonistClass colonist) {
            return GetMaxAdjustedWorkValue(name) == 0
                       ? 0
                       : colonist.Work.GetWorkList().First(x => x.Name == name).PercentValue
                         * 20
                         / GetMaxAdjustedWorkValue(name);
        }

        /// <summary>
        ///     Gets the maximum adjusted percent value among all colonists for a given work type.
        /// </summary>
        /// <param name="name">
        ///     The name of the <see cref="ColonistClass.WorkClass" /> for which the colony's maximum should be retrieved.
        /// </param>
        /// <returns>
        ///     The maximum adjusted percent value as a <see cref="float" />.
        /// </returns>
        public float GetMaxAdjustedPercentValue(string name) {
            return GetMaxAdjustedWorkValue(name) == 0
                       ? 0
                       : SliceListOnWork(name).Max(x => x.PercentValue * 20 / GetMaxAdjustedWorkValue(name));
        }

        /// <summary>
        ///     Computes maximum work and skill values among colonists and stores them in <see cref="MaxWorkVals" />.
        /// </summary>
        private void ComputeMaxVals() {
            foreach (var work in GetDummyColonist().Work.GetWorkList())
                MaxWorkVals[work.Name] = SliceListOnWork(work.Name).Max(x => x.PercentValue);

            MaxWorkVals["Home"] = Colonists.Select(colonist => colonist.Overview.HomeValue).Prepend(0f).Max();
            MaxWorkVals["Away"] = Colonists.Select(colonist => colonist.Overview.AwayValue).Prepend(0f).Max();
            MaxWorkVals["Combat"] = Colonists.Select(colonist => colonist.Overview.CombatValue).Prepend(0f).Max();
            MaxWorkVals["Social"] = Colonists
                                    .Select(colonist => colonist.Skills.Social.SkillValue
                                                        * colonist.Skills.Social.GetPassionMultiplier()
                                                        / 20)
                                    .Prepend(0f)
                                    .Max();
            MaxWorkVals["General"] = Colonists.Select(colonist => colonist.Overview.AverageValue).Prepend(0f).Max();
        }

        /// <summary>
        ///     Computes the work value for colonists in the colony shifted such that the maximum skill is 1 (100%).
        /// </summary>
        private void ComputeConditionalValues() {
            foreach (var colonist in Colonists)
                foreach (var work in colonist.Work.GetWorkList())
                    work.ConditionalValue = work.GetBinaryCanDo() * (1f - MaxWorkVals[work.Name] + work.PercentValue);
        }

        /// <summary>
        ///     Computes the necessary values for determining hauling and cleaning setpoints, as well as combat and social values
        ///     and general average work values for all colonists.
        /// </summary>
        /// <remarks>
        ///     Uses "old" formulas from spreadsheet via transformations to obtain more satisfying clean/haul values.
        /// </remarks>
        private void ComputeSupportValues() {
            var combatSkills = new[] {"Shooting", "Melee"};
            var hybridExcludes = new[] {"Haul", "Clean"};

            foreach (var colonist in Colonists) {
                var colonistHybrid = colonist.HybridWork.Where(work => !hybridExcludes.Contains(work.Name)).ToList();
                var adjustedHomeValue = colonist.InsideWork.Union(colonistHybrid)
                                                .Select(work => 1
                                                                - GetMaxAdjustedPercentValue(work.Name)
                                                                + GetAdjustedPercentValue(work.Name, colonist))
                                                .Average();
                var adjustedAwayValue = colonist.OutsideWork.Union(colonistHybrid)
                                                .Select(work => 1
                                                                - GetMaxAdjustedPercentValue(work.Name)
                                                                + GetAdjustedPercentValue(work.Name, colonist))
                                                .Average();

                colonist.Work.Haul.ConditionalValue = adjustedAwayValue - AverageWorkVals["Away"];
                colonist.Work.Clean.ConditionalValue = adjustedHomeValue - AverageWorkVals["Home"];
                colonist.Overview.CombatValue =
                    (float) (from skill in colonist.Skills.GetSkillList(combatSkills) select skill.SkillValue).Average()
                    / 20;
            }

            AverageWorkVals["Haul"] = (from colonist in Colonists select colonist.Work.Haul.ConditionalValue).Average();
            AverageWorkVals["Clean"] =
                (from colonist in Colonists select colonist.Work.Clean.ConditionalValue).Average();
            AverageWorkVals["Combat"] = (from colonist in Colonists select colonist.Overview.CombatValue).Average();
            AverageWorkVals["Social"] =
                (float) (from colonist in Colonists select colonist.Skills.Social.SkillValue).Average() / 20;
            AverageWorkVals["General"] = (from colonist in Colonists select colonist.Overview.AverageValue).Average();
        }

        /// <summary>
        ///     Computes colonist priority setpoints for all colonists.
        /// </summary>
        private void ComputeSetpoints() {
            foreach (var colonist in Colonists)
                foreach (var work in colonist.Work.GetWorkList()) {
                    if (work.Name == "Haul" || work.Name == "Clean") {
                        var temp1 = (int) Math.Floor(1 + 8 * colonist.Overview.AverageValue);
                        var temp2 = (int) (Math.Sign(work.ConditionalValue)
                                           * Math.Ceiling(8 * Math.Abs(work.ConditionalValue)));

                        work.Setpoint = temp1 + temp2 < 0
                                            ? 0
                                            : temp1 + temp2 > 9
                                                ? 9
                                                : temp1 + temp2;
                    } else if (new[] {"Firefight", "Patient", "Bedrest", "Basic"}.Contains(work.Name)) {
                        work.Setpoint = (int) work.GetBinaryCanDo();
                    } else {
                        var temp = (int) Math.Round(9 - 8 * GetAdjustedPercentValue(work.Name, colonist),
                                                    0,
                                                    MidpointRounding.AwayFromZero);

                        work.Setpoint = temp < 0
                                            ? 0
                                            : temp > 9
                                                ? 9
                                                : temp;
                    }

                    var setpointItem = ColonistSetpoints.FirstOrDefault(x => x.Colonist == colonist.Name);

                    setpointItem?.SetValue(work.Name, (int) (work.Setpoint * work.GetBinaryCanDo()));
                }
        }

        /// <summary>
        ///     Assigns all computed average values to their respective properties and creates an <see cref="AverageClass" />
        ///     instance for each.
        /// </summary>
        private void AssignValues() {
            AverageDoctor = AverageWorkVals["Doctor"];
            AverageWarden = AverageWorkVals["Warden"];
            AverageHandle = AverageWorkVals["Handle"];
            AverageCook = AverageWorkVals["Cook"];
            AverageHunt = AverageWorkVals["Hunt"];
            AverageFish = AverageWorkVals["Fish"];
            AverageConstruct = AverageWorkVals["Construct"];
            AverageGrow = AverageWorkVals["Grow"];
            AverageMine = AverageWorkVals["Mine"];
            AveragePlantCut = AverageWorkVals["PlantCut"];
            AverageSmith = AverageWorkVals["Smith"];
            AverageTailor = AverageWorkVals["Tailor"];
            AverageArt = AverageWorkVals["Art"];
            AverageCraft = AverageWorkVals["Craft"];
            AverageResearch = AverageWorkVals["Research"];
            AverageManaging = AverageWorkVals["Managing"];
            AverageWriting = AverageWorkVals["Writing"];
            AverageHauling = AverageWorkVals["Haul"];
            AverageCleaning = AverageWorkVals["Clean"];
            AverageCombat = AverageWorkVals["Combat"];
            AverageSocial = AverageWorkVals["Social"];
            AverageHome = AverageWorkVals["Home"];
            AverageAway = AverageWorkVals["Away"];
            AverageGeneral = AverageWorkVals["General"];

            foreach (var workVal in AverageWorkVals.Where(x => !new[] {"Firefight", "Patient", "Bedrest", "Basic"}
                                                                   .Contains(x.Key))) {
                var tempName = IdentifyTopColonist(workVal);

                string name;

                switch (workVal.Key) {
                    case "Haul": {
                        name = "Hauling";
                        break;
                    }
                    case "Clean": {
                        name = "Cleaning";
                        break;
                    }
                    case "PlantCut": {
                        name = "Plant Cut";
                        break;
                    }
                    default: {
                        name = workVal.Key;
                        break;
                    }
                }

                if (ColonyAverages.Any(x => x.Name == name)) {
                    var tempVal = ColonyAverages.First(x => x.Name == name);

                    tempVal.Value = workVal.Value;
                    tempVal.TopColonist = tempName;
                } else {
                    ColonyAverages.Add(new AverageClass(name, workVal.Value, tempName));
                }
            }
        }

        /// <summary>
        ///     Identifies the colonist with the top average work value among all colonists in the colony.
        /// </summary>
        /// <param name="workVal">
        ///     The <see cref="AverageWorkVals" /> entry for which the top colonist should be identified.
        /// </param>
        /// <returns>
        ///     A <see cref="string" /> containing the name of the top colonist for the given work value.
        /// </returns>
        private string IdentifyTopColonist(KeyValuePair<string, float> workVal) {
            var tempName = "";

            foreach (var colonist in Colonists) {
                float tempMax;

                switch (workVal.Key) {
                    case "Combat": {
                        tempMax = colonist.Overview.CombatValue;
                        break;
                    }
                    case "Home": {
                        tempMax = colonist.Overview.HomeValue;
                        break;
                    }
                    case "Away": {
                        tempMax = colonist.Overview.AwayValue;
                        break;
                    }
                    case "General": {
                        tempMax = colonist.Overview.AverageValue;
                        break;
                    }
                    case "Social": {
                        tempMax = colonist.Skills.Social.SkillValue
                                  * colonist.Skills.Social.GetPassionMultiplier()
                                  / 20;
                        break;
                    }
                    default: {
                        tempMax = colonist.Work.GetWorkList().First(x => x.Name == workVal.Key).PercentValue;
                        break;
                    }
                }

                if (Math.Abs(tempMax - MaxWorkVals[workVal.Key]) > 1e-5) continue;

                tempName = colonist.Name;
                break;
            }

            return tempName;
        }

        /// <summary>
        ///     Gets a slice of the global work list of the <see cref="ColonistClass.WorkClass" />es for each colonist by
        ///     <see cref="ColonistClass.WorkClass.Name" />.
        /// </summary>
        /// <param name="workName">
        ///     The name of the work type to slice by.
        /// </param>
        /// <returns>
        ///     An <see cref="IEnumerable{T}" /> of <see cref="ColonistClass.WorkClass" /> objects.
        /// </returns>
        private IEnumerable<ColonistClass.WorkClass> SliceListOnWork(string workName) {
            return (
                       from colonist in Colonists
                       select colonist.Work.GetWorkList().FirstOrDefault(x => Equals(x.Name, workName))).ToList();
        }

        /// <summary>
        ///     Gets a slice of the global skills list of the <see cref="ColonistClass.SkillClass" />es for each colonist by
        ///     <see cref="ColonistClass.SkillClass.Name" />.
        /// </summary>
        /// <param name="skillName">
        ///     The name of the skill to slice by.
        /// </param>
        /// <returns>
        ///     An <see cref="IEnumerable{T}" /> of <see cref="ColonistClass.SkillClass" /> objects.
        /// </returns>
        private IEnumerable<ColonistClass.SkillClass> SliceListOnSkills(string skillName) {
            return (
                       from colonist in Colonists
                       select colonist.Skills.GetSkillList().FirstOrDefault(x => Equals(x.Name, skillName))).ToList();
        }

        /// <summary>
        ///     XML serialization implementation for saving <see cref="ColonyClass" /> to file.
        /// </summary>
        public static void SaveColony() {
            var colonySerializer = new XmlSerializer(typeof(ColonySaveClass));
            var colonySaver = new SaveFileDialog {
                Filter = @"xml files (*.xml)|*.xml", InitialDirectory = Application.LocalUserAppDataPath
            };
            var colonySaveClass = new ColonySaveClass {
                Name = Colony.Name, Faction = Colony.Faction, Colonists = Colony.Colonists
            };

            if (colonySaver.ShowDialog() != DialogResult.OK || colonySaver.FileName == "") return;

            using (var fs = colonySaver.OpenFile()) {
                colonySerializer.Serialize(fs, colonySaveClass);
            }
        }

        /// <summary>
        ///     XML deserialization implementation for loading <see cref="ColonyClass" /> from file.
        /// </summary>
        /// <param name="mainForm">
        ///     The <see cref="FrmMain" /> instance for the current application.
        /// </param>
        public static void LoadColony(FrmMain mainForm) {
            var colonySerializer = new XmlSerializer(typeof(ColonySaveClass));
            var colonyLoader = new OpenFileDialog {
                Filter = @"xml files (*.xml)|*.xml", InitialDirectory = Application.LocalUserAppDataPath
            };

            ColonySaveClass colonySaveClass;

            if (colonyLoader.ShowDialog() != DialogResult.OK || colonyLoader.FileName == "") return;

            Colony.Colonists.Clear();
            Colony.ResetColony();

            using (var fs = colonyLoader.OpenFile()) {
                colonySaveClass = (ColonySaveClass) colonySerializer.Deserialize(fs);
            }

            Colony.Name = colonySaveClass.Name;
            Colony.Faction = colonySaveClass.Faction;

            mainForm.ClearTabs();
            mainForm.DealColonists(colonySaveClass.Colonists);
        }
    }

    /// <summary>
    ///     Middleman object used to save/load <see cref="ColonyClass" />.
    /// </summary>
    /// <remarks>
    ///     Avoids clashing with singleton <see cref="ColonyClass" />
    /// </remarks>
    [Serializable]
    public class ColonySaveClass {
        /// <summary>
        ///     The name of the colony.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///     The Faction to which the colony belongs.
        /// </summary>
        public string Faction { get; set; }

        /// <summary>
        ///     The collection of <see cref="ColonistClass" /> members of the colony.
        /// </summary>
        public BindingList<ColonistClass> Colonists { get; set; }
    }
}