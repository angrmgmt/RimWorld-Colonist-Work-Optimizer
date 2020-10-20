using System;

namespace RimWorld_Colonist_Work_Optimizer {
    public partial class ColonistClass {
        /// <summary>
        ///     Represents an individual colonist skill.
        /// </summary>
        [Serializable]
        public class SkillClass : BindableObject {
            private bool _canDo;
            private string _name;
            private int _passion;
            private int _skillValue;

            public SkillClass() {
            }

            /// <summary>
            ///     Initializes a new instance of the <see cref="SkillClass" /> class with the given name and default values for value,
            ///     passion, and capability.
            /// </summary>
            /// <param name="name">
            ///     The name of the skill to create.
            /// </param>
            public SkillClass(string name) {
                _name = name;
                _skillValue = 0;
                _passion = 0;
                _canDo = true;
            }

            /// <summary>
            ///     The skill's name.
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
            ///     The colonist's skill value.
            /// </summary>
            public int SkillValue {
                get => _skillValue;
                set {
                    if (value == _skillValue) return;
                    _skillValue = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The colonist's passion for the skill.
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
            ///     True if the colonist can perform tasks related to the skill, false otherwise.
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
            ///     True if the colonist's passion-adjusted skill value is greater than or equal to 10.
            /// </summary>
            public bool IsSkilled => SkillValue * GetPassionMultiplier() >= 10;

            /// <summary>
            ///     Gets the binary representation (as <see cref="float" />) of this skill's <see cref="CanDo" /> value.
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
        }
    }
}