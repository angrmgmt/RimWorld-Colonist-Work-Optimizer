using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace RimWorld_Colonist_Work_Optimizer {
    public partial class ColonistClass {
        /// <summary>
        ///     A container for colonist <see cref="SkillClass" /> instances.
        /// </summary>
        [Serializable]
        public class ColonistSkillsClass : BindableObject {
            private SkillClass _animals;
            private SkillClass _artistic;
            private SkillClass _construction;
            private SkillClass _cooking;
            private SkillClass _crafting;
            private SkillClass _intellectual;
            private SkillClass _medical;
            private SkillClass _melee;
            private SkillClass _mining;
            private SkillClass _plants;
            private SkillClass _shooting;
            private SkillClass _social;

            /// <summary>
            ///     Initializes a new instance of the <see cref="ColonistSkillsClass" /> class with default values for each skill.
            /// </summary>
            public ColonistSkillsClass() {
                _shooting = new SkillClass("Shooting");
                _melee = new SkillClass("Melee");
                _construction = new SkillClass("Construction");
                _mining = new SkillClass("Mining");
                _cooking = new SkillClass("Cooking");
                _plants = new SkillClass("Plants");
                _animals = new SkillClass("Animals");
                _crafting = new SkillClass("Crafting");
                _artistic = new SkillClass("Artistic");
                _medical = new SkillClass("Medical");
                _social = new SkillClass("Social");
                _intellectual = new SkillClass("Intellectual");
            }

            /// <summary>
            ///     The colonist's Shooting skill.
            /// </summary>
            public SkillClass Shooting {
                get => _shooting;
                set {
                    if (value == _shooting) return;
                    _shooting = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's Melee skill.
            /// </summary>
            public SkillClass Melee {
                get => _melee;
                set {
                    if (value == _melee) return;
                    _melee = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's Construction skill.
            /// </summary>
            public SkillClass Construction {
                get => _construction;
                set {
                    if (value == _construction) return;
                    _construction = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's Mining skill.
            /// </summary>
            public SkillClass Mining {
                get => _mining;
                set {
                    if (value == _mining) return;
                    _mining = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's Cooking skill.
            /// </summary>
            public SkillClass Cooking {
                get => _cooking;
                set {
                    if (value == _cooking) return;
                    _cooking = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's Plants skill.
            /// </summary>
            public SkillClass Plants {
                get => _plants;
                set {
                    if (value == _plants) return;
                    _plants = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's Animals skill.
            /// </summary>
            public SkillClass Animals {
                get => _animals;
                set {
                    if (value == _animals) return;
                    _animals = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's Crafting skill.
            /// </summary>
            public SkillClass Crafting {
                get => _crafting;
                set {
                    if (value == _crafting) return;
                    _crafting = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's Artistic skill.
            /// </summary>
            public SkillClass Artistic {
                get => _artistic;
                set {
                    if (value == _artistic) return;
                    _artistic = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's Medical skill.
            /// </summary>
            public SkillClass Medical {
                get => _medical;
                set {
                    if (value == _medical) return;
                    _medical = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's Social skill.
            /// </summary>
            public SkillClass Social {
                get => _social;
                set {
                    if (value == _social) return;
                    _social = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's Intellectual skill.
            /// </summary>
            public SkillClass Intellectual {
                get => _intellectual;
                set {
                    if (value == _intellectual) return;
                    _intellectual = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     Aggregates all <see cref="SkillClass" /> properties into an enumerable.
            /// </summary>
            /// <returns>
            ///     A <see cref="List{SkillClass}" />, generalized to <see cref="IEnumerable{SkillClass}" /> containing
            ///     all <see cref="SkillClass" /> instance properties.
            /// </returns>
            public IEnumerable<SkillClass> GetSkillList() {
                return new List<SkillClass> {
                    Shooting,
                    Melee,
                    Construction,
                    Mining,
                    Cooking,
                    Plants,
                    Animals,
                    Crafting,
                    Artistic,
                    Medical,
                    Social,
                    Intellectual
                };
            }

            /// <summary>
            ///     Aggregates all <see cref="SkillClass" /> properties with the specified name into an enumerable.
            /// </summary>
            /// <param name="name">
            ///     The name of the skills to get.
            /// </param>
            /// <returns>
            ///     A <see cref="List{SkillClass}" />, generalized to <see cref="IEnumerable{SkillClass}" /> containing
            ///     all <see cref="SkillClass" /> instance properties with the specified name.
            /// </returns>
            public IEnumerable<SkillClass> GetSkillList(string name) {
                return from skill in GetSkillList() where skill.Name == name select skill;
            }

            /// <summary>
            ///     Aggregates all <see cref="SkillClass" /> properties with the specified names into an enumerable.
            /// </summary>
            /// <param name="names">
            ///     The <see cref="IEnumerable{T}" /> of <see cref="string" /> of the names of the skills to get.
            /// </param>
            /// <returns>
            ///     A <see cref="List{SkillClass}" />, generalized to <see cref="IEnumerable{SkillClass}" /> containing
            ///     all <see cref="SkillClass" /> instance properties with the specified names.
            /// </returns>
            public IEnumerable<SkillClass> GetSkillList(IEnumerable<string> names) {
                return from skill in GetSkillList() where names.Contains(skill.Name) select skill;
            }

            /// <summary>
            ///     Creates a data binding for the named <see cref="Control" /> and given <see cref="ColonistClass" /> and
            ///     <see cref="SkillClass" /> instances.
            /// </summary>
            /// <param name="controlName">
            ///     The name of the <see cref="Control" /> to which data should be bound.
            /// </param>
            /// <param name="colonist">
            ///     The <see cref="ColonistClass" /> instance to serve as the <see cref="Binding.DataSource" />.
            /// </param>
            /// <param name="skill">
            ///     The <see cref="SkillClass" /> instance whose data will be bound to the <see cref="Control" />.
            /// </param>
            /// <returns>
            ///     A bespoke <see cref="Binding" /> for the arguments.
            /// </returns>
            public Binding GetSkillBinding(string controlName, ColonistClass colonist, SkillClass skill) {
                var controlString = controlName.Contains("Chb")
                                        ? nameof(CheckBox.Checked)
                                        : nameof(NumericUpDown.Value);
                var propString = controlName.Substring(0, 3) == "Chb"
                                     ? "CanDo"
                                     : controlName.Substring(3).Substring(skill.Name.Length);

                propString = propString == "Value" ? $"Skill{propString}" : propString;

                return new Binding(controlString, colonist, $"Skills.{skill.Name}.{propString}");
            }
        }
    }
}