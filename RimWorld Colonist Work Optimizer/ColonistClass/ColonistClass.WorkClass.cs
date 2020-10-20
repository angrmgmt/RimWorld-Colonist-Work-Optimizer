using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using RimWorld_Colonist_Work_Optimizer.Properties;

namespace RimWorld_Colonist_Work_Optimizer {
    public partial class ColonistClass {
        /// <summary>
        ///     Represents a work type to which colonists can be assigned.
        /// </summary>
        [Serializable]
        public class WorkClass : BindableObject {
            /// <summary>
            ///     Simple enumeration for easy reference when dealing with work locations.
            /// </summary>
            /// <remarks>
            ///     Explicitly defines <see cref="Unspecified" /> for default assignment.
            /// </remarks>
            public enum WorkLocationType {
                [UsedImplicitly] Unspecified,
                Inside,
                Hybrid,
                Outside
            }

            private float _adjustedSkillValue;
            private bool _canDo;
            private float _conditionalValue;
            private string _displayName;
            private float _modifier;
            private string _name;
            private int _passion;
            private float _percentValue;
            private int _setpoint;
            private float _skillValue;

            public WorkClass() {
            }

            /// <summary>
            ///     Initializes a new instance of the <see cref="WorkClass" /> class with given name and default values.
            /// </summary>
            /// <param name="name">
            ///     The name of the type of work to be initialized.
            /// </param>
            public WorkClass(string name) {
                _name = name;
                _displayName = _name == "PlantCut" ? "Plant Cut" : _name;
                _skillValue = 0f;
                _passion = 0;
                _modifier = 1f;
                _canDo = true;
                _adjustedSkillValue = 0f;
                _percentValue = 0f;
                _conditionalValue = 0f;
                _setpoint = 9;

                RootSkills = new ObservableCollection<SkillClass>();
                RootSkills.CollectionChanged += UpdatePropertyChanges;
            }

            /// <summary>
            ///     The name of the type of work.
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
            ///     The name of the type of work used for display.
            /// </summary>
            public string DisplayName {
                get => _displayName;
                set => _displayName = value;
            }

            /// <summary>
            ///     The colonist's skill value for the work type.
            /// </summary>
            public float SkillValue {
                get => _skillValue;
                set {
                    if (Math.Abs(value - _skillValue) < 0.25) return;
                    _skillValue = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's passion for the work type.
            /// </summary>
            public int Passion {
                get => _passion;
                set {
                    if (value == _passion) return;
                    _passion = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     True if the colonist can perform this type of work, false otherwise.
            /// </summary>
            public bool CanDo {
                get => _canDo;
                set {
                    if (value == _canDo) return;
                    _canDo = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     Additional scaling for work speed, quality, or other factors.
            /// </summary>
            public float Modifier {
                get => _modifier;
                set {
                    if (Math.Abs(value - _modifier) < 1e-5) return;
                    _modifier = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's resulting work value after all factors are accounted for.
            /// </summary>
            public float AdjustedSkillValue {
                get => _adjustedSkillValue;
                set {
                    if (Math.Abs(value - _adjustedSkillValue) < 1e-5) return;
                    _adjustedSkillValue = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's work value with respect to the maximum.
            /// </summary>
            public float PercentValue {
                get => _percentValue;
                set {
                    if (Math.Abs(value - _percentValue) < 1e-5) return;
                    _percentValue = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     If <see cref="IsInColony" /> is true, this represents the colonist's work value with respect to the
            ///     maximum within the colony, shifted such that the maximum is at 100%.  Otherwise, it is the value this
            ///     colonist would add (or subtract) when joining the colony.
            /// </summary>
            public float ConditionalValue {
                get => _conditionalValue;
                set {
                    if (Math.Abs(value - _conditionalValue) < 1e-5) return;
                    _conditionalValue = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's priority setpoint for this work type.
            /// </summary>
            public int Setpoint {
                get => _setpoint;
                set {
                    if (value == _setpoint) return;
                    _setpoint = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The location at which this type of work is most often performed.
            /// </summary>
            public WorkLocationType WorkLocation { get; set; }

            /// <summary>
            ///     Collection of skills from which this work type derives its values.
            /// </summary>
            public ObservableCollection<SkillClass> RootSkills { get; set; }

            /// <summary>
            ///     Gets the binary representation (as <see cref="float" />) of this work type's <see cref="CanDo" /> value.
            /// </summary>
            /// <returns>
            ///     A <see cref="float" /> binary capability multiplier.
            /// </returns>
            public float GetBinaryCanDo() {
                return _canDo ? 1f : 0f;
            }

            /// <summary>
            ///     Gets the multiplier to be applied to the colonist's skill value based on passion due to learning speed.
            /// </summary>
            /// <returns>
            ///     A <see cref="float" /> passion multiplier value.
            /// </returns>
            public float GetPassionMultiplier() {
                return Passion > 1
                           ? 1.5f
                           : Passion > 0
                               ? 1.0f
                               : 0.35f;
            }

            /// <summary>
            ///     Manages adding or removing <see cref="PropertyChangedEventHandler" /> for items added to or removed from the
            ///     collection.
            /// </summary>
            /// <param name="sender">
            ///     The <see cref="SkillClass" /> that was changed.
            /// </param>
            /// <param name="e">
            ///     The <see cref="NotifyCollectionChangedEventArgs" /> containing the old and new <see cref="SkillClass" /> items in
            ///     the collection.
            /// </param>
            private void UpdatePropertyChanges(object sender, NotifyCollectionChangedEventArgs e) {
                if (e.OldItems != null)
                    foreach (SkillClass skill in e.OldItems)
                        skill.PropertyChanged -= UpdateWorkValues;

                if (e.NewItems == null) return;

                foreach (SkillClass skill in e.NewItems) skill.PropertyChanged += UpdateWorkValues;
            }

            /// <summary>
            ///     Computes the necessary properties for colonist work value analysis.  Aware of work depending on no skills, as well
            ///     as the colonist's (in)ability to perform skills on which this work type depends.
            /// </summary>
            /// <param name="sender">
            ///     The <see cref="SkillClass" /> from <see cref="RootSkills" /> whose property changed.
            /// </param>
            /// <param name="e">
            ///     The changed property name.
            /// </param>
            public void UpdateWorkValues(object sender, PropertyChangedEventArgs e) {
                if (RootSkills.Count == 0) return;

                if (RootSkills.Any(x => !x.CanDo)) CanDo = false;

                SkillValue = GetBinaryCanDo() * RootSkills.Sum(skill => (float) skill.SkillValue) / RootSkills.Count;
                Passion = (int) (GetBinaryCanDo() * RootSkills.Max(skill => skill.Passion));
                AdjustedSkillValue = GetBinaryCanDo() * _skillValue * GetPassionMultiplier() * _modifier;
                PercentValue = GetBinaryCanDo() * _adjustedSkillValue / 20;
            }
        }
    }
}