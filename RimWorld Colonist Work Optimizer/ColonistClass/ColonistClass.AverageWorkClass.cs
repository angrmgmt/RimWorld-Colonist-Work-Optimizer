using System;

namespace RimWorld_Colonist_Work_Optimizer {
    public partial class ColonistClass {
        /// <summary>
        ///     Represents the average work properties of an individual <see cref="ColonistClass" />.
        /// </summary>
        public class AverageWorkClass : BindableObject {
            private float _averageAdjustedValue;
            private float _averageConditionalValue;
            private float _averageModifier;
            private float _averagePassion;
            private float _averagePercentValue;
            private float _averageValue;

            /// <summary>
            ///     Initializes a new instance of the <see cref="AverageWorkClass" /> class with zero values.
            /// </summary>
            public AverageWorkClass() {
                _averageValue = 0;
                _averagePassion = 0;
                _averageModifier = 0;
                _averageAdjustedValue = 0;
                _averagePercentValue = 0;
                _averageConditionalValue = 0;
            }

            /// <summary>
            ///     The average value of all work skills.
            /// </summary>
            public float AverageValue {
                get => _averageValue;
                set {
                    if (Math.Abs(value - _averageValue) < 1e-5) return;
                    _averageValue = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The average value of all work passion levels.
            /// </summary>
            public float AveragePassion {
                get => _averagePassion;
                set {
                    if (Math.Abs(value - _averagePassion) < 1e-5) return;
                    _averagePassion = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The average value of all work skill modifiers.
            /// </summary>
            public float AverageModifier {
                get => _averageModifier;
                set {
                    if (Math.Abs(value - _averageModifier) < 1e-5) return;
                    _averageModifier = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The average adjusted value of all work skills, inclusive of work passion values and work skill modifiers.
            /// </summary>
            public float AverageAdjustedValue {
                get => _averageAdjustedValue;
                set {
                    if (Math.Abs(value - _averageAdjustedValue) < 1e-5) return;
                    _averageAdjustedValue = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The average value of all adjusted work skills relative to the maximum value (20).
            /// </summary>
            public float AveragePercentValue {
                get => _averagePercentValue;
                set {
                    if (Math.Abs(value - _averagePercentValue) < 1e-5) return;
                    _averagePercentValue = value;
                    OnPropertyChanged();
                }
            }

            /// <summary>
            ///     The average value of all work relative to the colony as a whole (if the colonist is not in the colony) or to the
            ///     maximum within the colony (if the colonist is in the colony).
            /// </summary>
            public float AverageConditionalValue {
                get => _averageConditionalValue;
                set {
                    if (Math.Abs(value - _averageConditionalValue) < 1e-5) return;
                    _averageConditionalValue = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}