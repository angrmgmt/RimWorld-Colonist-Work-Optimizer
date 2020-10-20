using System;
using System.ComponentModel;
using System.Linq;
using RimWorld_Colonist_Work_Optimizer.Properties;

namespace RimWorld_Colonist_Work_Optimizer {
    public partial class ColonistClass {
        /// <summary>
        ///     Represents a set of overview values for a colonist for quick assessment.
        /// </summary>
        public class ColonistOverviewClass : BindableObject {
            private float _averageValue;
            private float _awayValue;
            private float _combatValue;
            private float _homeValue;

            /// <summary>
            ///     Initializes a new instance of the <see cref="ColonistOverviewClass" /> with zero values.
            /// </summary>
            public ColonistOverviewClass() {
                _combatValue = 0f;
                _homeValue = 0f;
                _awayValue = 0f;
                _averageValue = 0f;
                OverviewList = new BindingList<OverviewItem> {
                    new OverviewItem {Name = "Combat", Value = CombatValue},
                    new OverviewItem {Name = "Home", Value = HomeValue},
                    new OverviewItem {Name = "Away", Value = CombatValue},
                    new OverviewItem {Name = "General", Value = AverageValue}
                };
            }

            /// <summary>
            ///     The <see cref="BindingList{T}" /> necessary for data binding the set of overview items.
            /// </summary>
            // ReSharper disable once MemberCanBePrivate.Global
            public BindingList<OverviewItem> OverviewList { [UsedImplicitly] get; }

            /// <summary>
            ///     The colonist's average combat value, considering shooting and melee skills.
            /// </summary>
            public float CombatValue {
                get => _combatValue;
                set {
                    if (Math.Abs(value - _combatValue) < 1e-5) return;
                    _combatValue = value;
                    OverviewList.First(x => x.Name == "Combat").Value = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's average value over all work done either inside or outside, but likely around base.
            /// </summary>
            public float HomeValue {
                get => _homeValue;
                set {
                    if (Math.Abs(value - _homeValue) < 1e-5) return;
                    _homeValue = value;
                    OverviewList.First(x => x.Name == "Home").Value = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's average value over all work done primarily outside.
            /// </summary>
            public float AwayValue {
                get => _awayValue;
                set {
                    if (Math.Abs(value - _awayValue) < 1e-5) return;
                    _awayValue = value;
                    OverviewList.First(x => x.Name == "Away").Value = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's average percent value over all work values relative to the maximums.
            /// </summary>
            public float AverageValue {
                get => _averageValue;
                set {
                    if (Math.Abs(value - _averageValue) < 1e-5) return;
                    _averageValue = value;
                    OverviewList.First(x => x.Name == "General").Value = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        ///     Represents one of the four overview items by its name and value.
        /// </summary>
        public class OverviewItem : BindableObject {
            private string _name;
            private float _value;

            /// <summary>
            ///     The name of the overview item.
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
            ///     The value of the overview item.
            /// </summary>
            public float Value {
                [UsedImplicitly] get => _value;
                set {
                    if (Math.Abs(value - _value) < 1e-5) return;
                    _value = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}