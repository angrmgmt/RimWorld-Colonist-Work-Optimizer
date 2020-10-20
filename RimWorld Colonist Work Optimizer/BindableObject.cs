using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using RimWorld_Colonist_Work_Optimizer.Properties;

namespace RimWorld_Colonist_Work_Optimizer {
    /// <summary>
    ///     Represents a basic bindable object implementing <see cref="INotifyPropertyChanged" />, which invokes the
    ///     <see cref="PropertyChangedEventHandler" />.
    /// </summary>
    [Serializable]
    public abstract class BindableObject : INotifyPropertyChanged {
        /// <summary>
        ///     Occurs when a property is changed.
        /// </summary>
        [field: NonSerialized]
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        ///     Invokes the raise of the <see cref="PropertyChanged" /> event for the named property.
        /// </summary>
        /// <param name="propertyName">
        ///     Optional property name; by default the caller's member name is used.
        /// </param>
        [NotifyPropertyChangedInvocator]
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}