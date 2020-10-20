using System;
using System.ComponentModel;
using RimWorld_Colonist_Work_Optimizer.Properties;

namespace RimWorld_Colonist_Work_Optimizer {
    /// <summary>
    ///     Represents an average value for a colonist skill or work type.
    /// </summary>
    /// <remarks>
    ///     Implements <see cref="INotifyPropertyChanged" /> by deriving from <see cref="BindableObject" />.
    /// </remarks>
    public class AverageClass : BindableObject {
        private string _name;
        private string _topColonist;
        private float _value;

        /// <summary>
        ///     Initializes a new instance of the <see cref="AverageClass" /> class with the given <paramref name="name" />,
        ///     <paramref name="value" />, and <paramref name="topColonist" />.
        /// </summary>
        /// <param name="name">
        ///     The name of the skill or work type.
        /// </param>
        /// <param name="value">
        ///     The average value of the skill or work type.
        /// </param>
        /// <param name="topColonist">
        ///     The name of the colonist with the highest skill contribution to the average value.
        /// </param>
        public AverageClass(string name, float value, string topColonist) {
            _name = name;
            _value = value;
            _topColonist = topColonist;
        }

        /// <summary>
        ///     The name of the skill or work type.
        /// </summary>
        public string Name {
            get => _name;
            [UsedImplicitly]
            set {
                if (value == _name) return;
                _name = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The average value of the skill or work type.
        /// </summary>
        public float Value {
            [UsedImplicitly] get => _value;
            set {
                if (Math.Abs(value - _value) < 1e-5) return;
                _value = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The name of the colonist with the highest skill contribution to the average value.
        /// </summary>
        public string TopColonist {
            [UsedImplicitly] get => _topColonist;
            set {
                if (value == _topColonist) return;
                _topColonist = value;
                OnPropertyChanged();
            }
        }
    }
}