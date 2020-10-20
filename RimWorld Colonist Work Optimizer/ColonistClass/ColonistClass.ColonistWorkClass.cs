using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace RimWorld_Colonist_Work_Optimizer {
    public partial class ColonistClass {
        /// <summary>
        ///     A container for colonist <see cref="WorkClass" /> instances.
        /// </summary>
        [Serializable]
        public class ColonistWorkClass : BindableObject {
            private WorkClass _art;
            private AverageWorkClass _averageWork = new AverageWorkClass();
            private WorkClass _basic;
            private WorkClass _bedrest;
            private WorkClass _clean;
            private WorkClass _construct;
            private WorkClass _cook;
            private WorkClass _craft;
            private WorkClass _doctor;
            private WorkClass _firefight;
            private WorkClass _fish;
            private WorkClass _grow;
            private WorkClass _handle;
            private WorkClass _haul;
            private WorkClass _hunt;
            private WorkClass _managing;
            private WorkClass _mine;
            private WorkClass _patient;
            private WorkClass _plantCut;
            private WorkClass _research;
            private WorkClass _smith;
            private WorkClass _tailor;
            private WorkClass _warden;
            private WorkClass _writing;

            public ColonistWorkClass() {
            }

            /// <summary>
            ///     Initializes a new instance of the <see cref="ColonistWorkClass" /> class with default values.
            /// </summary>
            /// <param name="colonistSkills">
            ///     The colonist's base skills.
            /// </param>
            public ColonistWorkClass(ColonistSkillsClass colonistSkills) {
                _firefight = new WorkClass("Firefight");
                _patient = new WorkClass("Patient");
                _doctor = new WorkClass("Doctor") {WorkLocation = WorkClass.WorkLocationType.Inside};
                _bedrest = new WorkClass("Bedrest");
                _basic = new WorkClass("Basic");
                _warden = new WorkClass("Warden") {WorkLocation = WorkClass.WorkLocationType.Inside};
                _handle = new WorkClass("Handle") {WorkLocation = WorkClass.WorkLocationType.Hybrid};
                _cook = new WorkClass("Cook") {WorkLocation = WorkClass.WorkLocationType.Inside};
                _hunt = new WorkClass("Hunt") {WorkLocation = WorkClass.WorkLocationType.Outside};
                _fish = new WorkClass("Fish") {WorkLocation = WorkClass.WorkLocationType.Outside};
                _construct = new WorkClass("Construct") {WorkLocation = WorkClass.WorkLocationType.Hybrid};
                _grow = new WorkClass("Grow") {WorkLocation = WorkClass.WorkLocationType.Outside};
                _mine = new WorkClass("Mine") {WorkLocation = WorkClass.WorkLocationType.Outside};
                _plantCut = new WorkClass("PlantCut") {WorkLocation = WorkClass.WorkLocationType.Outside};
                _smith = new WorkClass("Smith") {WorkLocation = WorkClass.WorkLocationType.Inside};
                _tailor = new WorkClass("Tailor") {WorkLocation = WorkClass.WorkLocationType.Inside};
                _art = new WorkClass("Art") {WorkLocation = WorkClass.WorkLocationType.Inside};
                _craft = new WorkClass("Craft") {WorkLocation = WorkClass.WorkLocationType.Inside};
                _haul = new WorkClass("Haul") {WorkLocation = WorkClass.WorkLocationType.Hybrid};
                _clean = new WorkClass("Clean") {WorkLocation = WorkClass.WorkLocationType.Hybrid};
                _research = new WorkClass("Research") {WorkLocation = WorkClass.WorkLocationType.Inside};
                _managing = new WorkClass("Managing") {WorkLocation = WorkClass.WorkLocationType.Inside};
                _writing = new WorkClass("Writing") {WorkLocation = WorkClass.WorkLocationType.Inside};

                _doctor.RootSkills.Add(colonistSkills.Medical);
                _warden.RootSkills.Add(colonistSkills.Social);
                _handle.RootSkills.Add(colonistSkills.Animals);
                _cook.RootSkills.Add(colonistSkills.Cooking);
                _hunt.RootSkills.Add(colonistSkills.Shooting);
                _hunt.RootSkills.Add(colonistSkills.Animals);
                _fish.RootSkills.Add(colonistSkills.Animals);
                _construct.RootSkills.Add(colonistSkills.Construction);
                _grow.RootSkills.Add(colonistSkills.Plants);
                _mine.RootSkills.Add(colonistSkills.Mining);
                _plantCut.RootSkills.Add(colonistSkills.Plants);
                _smith.RootSkills.Add(colonistSkills.Crafting);
                _tailor.RootSkills.Add(colonistSkills.Crafting);
                _art.RootSkills.Add(colonistSkills.Artistic);
                _craft.RootSkills.Add(colonistSkills.Crafting);
                _research.RootSkills.Add(colonistSkills.Intellectual);
                _managing.RootSkills.Add(colonistSkills.Social);
                _managing.RootSkills.Add(colonistSkills.Intellectual);
                _writing.RootSkills.Add(colonistSkills.Intellectual);

                HookEvents();
            }

            /// <summary>
            ///     The colonist works to put out fires.
            /// </summary>
            public WorkClass Firefight {
                get => _firefight;
                set {
                    if (value == _firefight) return;
                    _firefight = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to have life-threatening medical needs tended.
            /// </summary>
            public WorkClass Patient {
                get => _patient;
                set {
                    if (value == _patient) return;
                    _patient = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to tend to the medical needs of others.
            /// </summary>
            public WorkClass Doctor {
                get => _doctor;
                set {
                    if (value == _doctor) return;
                    _doctor = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to recover from non-life-threatening medical problems.
            /// </summary>
            public WorkClass Bedrest {
                get => _bedrest;
                set {
                    if (value == _bedrest) return;
                    _bedrest = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to handle basic tasks like flipping switches.
            /// </summary>
            public WorkClass Basic {
                get => _basic;
                set {
                    if (value == _basic) return;
                    _basic = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works with prisoners or to arrest unlawful people.
            /// </summary>
            public WorkClass Warden {
                get => _warden;
                set {
                    if (value == _warden) return;
                    _warden = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to tame and train animals.
            /// </summary>
            public WorkClass Handle {
                get => _handle;
                set {
                    if (value == _handle) return;
                    _handle = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to prepare meals.
            /// </summary>
            public WorkClass Cook {
                get => _cook;
                set {
                    if (value == _cook) return;
                    _cook = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to hunt animals.
            /// </summary>
            public WorkClass Hunt {
                get => _hunt;
                set {
                    if (value == _hunt) return;
                    _hunt = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to catch fish.
            /// </summary>
            public WorkClass Fish {
                get => _fish;
                set {
                    if (value == _fish) return;
                    _fish = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to produce structural elements and furniture.
            /// </summary>
            public WorkClass Construct {
                get => _construct;
                set {
                    if (value == _construct) return;
                    _construct = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to grow crops.
            /// </summary>
            public WorkClass Grow {
                get => _grow;
                set {
                    if (value == _grow) return;
                    _grow = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to mine stone and metal.
            /// </summary>
            public WorkClass Mine {
                get => _mine;
                set {
                    if (value == _mine) return;
                    _mine = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to chop trees and cut bushes.
            /// </summary>
            public WorkClass PlantCut {
                get => _plantCut;
                set {
                    if (value == _plantCut) return;
                    _plantCut = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to produce weapons and armor.
            /// </summary>
            public WorkClass Smith {
                get => _smith;
                set {
                    if (value == _smith) return;
                    _smith = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to produce apparel.
            /// </summary>
            public WorkClass Tailor {
                get => _tailor;
                set {
                    if (value == _tailor) return;
                    _tailor = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to produce art.
            /// </summary>
            public WorkClass Art {
                get => _art;
                set {
                    if (value == _art) return;
                    _art = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to combine raw materials into useful items.
            /// </summary>
            public WorkClass Craft {
                get => _craft;
                set {
                    if (value == _craft) return;
                    _craft = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to haul goods to specified locations.
            /// </summary>
            public WorkClass Haul {
                get => _haul;
                set {
                    if (value == _haul) return;
                    _haul = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to clean floors in the home area.
            /// </summary>
            public WorkClass Clean {
                get => _clean;
                set {
                    if (value == _clean) return;
                    _clean = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to discover new technologies.
            /// </summary>
            public WorkClass Research {
                get => _research;
                set {
                    if (value == _research) return;
                    _research = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to manage the day-to-day operations of the colony.
            /// </summary>
            public WorkClass Managing {
                get => _managing;
                set {
                    if (value == _managing) return;
                    _managing = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist works to produce books and other writings.
            /// </summary>
            public WorkClass Writing {
                get => _writing;
                set {
                    if (value == _writing) return;
                    _writing = value;
                    OnPropertyChanged();
                }
            }

            public AverageWorkClass AverageWork {
                get => _averageWork;
                set {
                    if (value == _averageWork) return;
                    _averageWork = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     Connects <see cref="INotifyPropertyChanged" /> events to <see cref="ComputeAverages" /> and
            ///     <see cref="ComputeDerivedValues" />.
            /// </summary>
            private void HookEvents() {
                foreach (var work in GetWorkList()) {
                    work.PropertyChanged += ComputeAverages;
                    work.PropertyChanged += ComputeDerivedValues;
                }
            }

            /// <summary>
            ///     Propagates direct changes to <see cref="WorkClass" /> properties to derived values computed in base.
            /// </summary>
            /// <param name="sender">
            ///     Generic object sender (should be the <see cref="WorkClass" /> whose property was changed).
            /// </param>
            /// <param name="e">
            ///     The original <see cref="PropertyChangedEventArgs" /> for the changed property to forward.
            /// </param>
            /// <remarks>
            ///     Required to immediately process changes in <see cref="DataGridView" />.
            /// </remarks>
            private void ComputeDerivedValues(object sender, PropertyChangedEventArgs e) {
                ((WorkClass) sender).UpdateWorkValues(sender, e);
            }

            /// <summary>
            ///     Handles <see cref="INotifyPropertyChanged" /> events by computing the average values across all work types.
            /// </summary>
            /// <param name="sender">
            ///     The <see cref="WorkClass" /> for which the property change notification was generated.
            /// </param>
            /// <param name="e">
            ///     The <see cref="PropertyChangedEventArgs" /> containing the property name.
            /// </param>
            private void ComputeAverages(object sender, PropertyChangedEventArgs e) {
                AverageWork.AverageValue = GetWorkList().Average(x => x.SkillValue);
                AverageWork.AveragePassion = (float) GetWorkList().Average(x => x.Passion);
                AverageWork.AverageModifier = GetWorkList().Average(x => x.Modifier);
                AverageWork.AverageAdjustedValue = GetWorkList().Average(x => x.AdjustedSkillValue);
                AverageWork.AveragePercentValue = GetWorkList().Average(x => x.PercentValue);
                AverageWork.AverageConditionalValue = GetWorkList().Average(x => x.ConditionalValue);
            }

            /// <summary>
            ///     Transforms the output of <see cref="GetWorkList()" /> into a <see cref="BindingList{T}" />.
            /// </summary>
            /// <returns>
            ///     A <see cref="BindingList{T}" /> of <see cref="WorkClass" /> objects.
            /// </returns>
            public BindingList<WorkClass> GetBindingWorkList() {
                return new BindingList<WorkClass>(GetWorkList().ToList());
            }

            /// <summary>
            ///     Aggregates all <see cref="WorkClass" /> properties into an enumerable.
            /// </summary>
            /// <returns>
            ///     A <see cref="List{WorkClass}" />, generalized to <see cref="IEnumerable{WorkClass}" /> containing
            ///     all <see cref="WorkClass" /> instance properties.
            /// </returns>
            public IEnumerable<WorkClass> GetWorkList() {
                return new List<WorkClass> {
                    Firefight,
                    Patient,
                    Doctor,
                    Bedrest,
                    Basic,
                    Warden,
                    Handle,
                    Cook,
                    Hunt,
                    Fish,
                    Construct,
                    Grow,
                    Mine,
                    PlantCut,
                    Smith,
                    Tailor,
                    Art,
                    Craft,
                    Haul,
                    Clean,
                    Research,
                    Managing,
                    Writing
                };
            }

            /// <summary>
            ///     Aggregates all <see cref="WorkClass" /> properties with the specified <see cref="WorkClass.WorkLocationType" />
            ///     into an enumerable.
            /// </summary>
            /// <param name="workLocationType">
            ///     The <see cref="WorkClass.WorkLocationType" /> by which to filter the results.
            /// </param>
            /// <returns>
            ///     A <see cref="List{WorkClass}" />, generalized to <see cref="IEnumerable{WorkClass}" /> containing
            ///     all <see cref="WorkClass" /> instance properties with the specified <see cref="WorkClass.WorkLocationType" />.
            /// </returns>
            public IEnumerable<WorkClass> GetWorkList(WorkClass.WorkLocationType workLocationType) {
                return from work in GetWorkList() where work.WorkLocation == workLocationType select work;
            }

            /// <summary>
            ///     Aggregates all <see cref="WorkClass" /> properties with the specified <see cref="WorkClass.WorkLocationType" />s
            ///     into an enumerable.
            /// </summary>
            /// <param name="workLocationType">
            ///     The <see cref="IEnumerable{T}" /> of <see cref="WorkClass.WorkLocationType" />s by which to filter the results.
            /// </param>
            /// <returns>
            ///     A <see cref="List{WorkClass}" />, generalized to <see cref="IEnumerable{WorkClass}" /> containing
            ///     all <see cref="WorkClass" /> instance properties with the specified <see cref="WorkClass.WorkLocationType" />s.
            /// </returns>
            public IEnumerable<WorkClass> GetWorkList(IEnumerable<WorkClass.WorkLocationType> workLocationType) {
                return from work in GetWorkList() where workLocationType.Contains(work.WorkLocation) select work;
            }

            /// <summary>
            ///     Creates a data binding for the named <see cref="Control" /> and given <see cref="ColonistClass" /> for average
            ///     values.
            /// </summary>
            /// <param name="controlName">
            ///     The name of the <see cref="Control" /> to which data should be bound.
            /// </param>
            /// <param name="colonist">
            ///     The <see cref="ColonistClass" /> instance to serve as the <see cref="Binding.DataSource" />.
            /// </param>
            /// <returns>
            ///     A bespoke <see cref="Binding" /> for the arguments.
            /// </returns>
            public Binding GetAverageBinding(string controlName, ColonistClass colonist) {
                var propString = controlName.Remove(0, 3);

                return new Binding(nameof(TextBox.Text), colonist, $"Work.{propString}") {
                    DataSourceUpdateMode = DataSourceUpdateMode.Never,
                    ControlUpdateMode = ControlUpdateMode.OnPropertyChanged
                };
            }
        }
    }
}