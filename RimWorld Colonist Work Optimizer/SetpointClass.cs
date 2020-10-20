using System.ComponentModel;
using RimWorld_Colonist_Work_Optimizer.Properties;

namespace RimWorld_Colonist_Work_Optimizer {
    /// <summary>
    ///     Represents a colonist's work priority setpoints.  Designed for use with
    ///     <see cref="System.Windows.Forms.DataGridView" />.
    /// </summary>
    public class SetpointClass : BindableObject {
        private int _art;
        private int _basic;
        private int _bedrest;
        private int _clean;
        private string _colonist;
        private int _construct;
        private int _cook;
        private int _craft;
        private int _doctor;
        private int _firefight;
        private int _fish;
        private int _grow;
        private int _handle;
        private int _haul;
        private int _hunt;
        private int _managing;
        private int _mine;
        private int _patient;
        private int _plantCut;
        private int _research;
        private int _smith;
        private int _tailor;
        private int _warden;
        private int _writing;

        public SetpointClass() {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SetpointClass" /> class, using a <see cref="ColonistClass" /> to
        ///     populate values.
        /// </summary>
        /// <param name="colonist">
        ///     The colonist for which the setpoint is to be created.
        /// </param>
        public SetpointClass(ref ColonistClass colonist) {
            _colonist = colonist.Name;
            _art = colonist.Work.Art.Setpoint;
            _basic = 1;
            _bedrest = 1;
            _clean = colonist.Work.Clean.Setpoint;
            _construct = colonist.Work.Construct.Setpoint;
            _cook = colonist.Work.Cook.Setpoint;
            _craft = colonist.Work.Craft.Setpoint;
            _doctor = colonist.Work.Doctor.Setpoint;
            _firefight = 1;
            _fish = colonist.Work.Fish.Setpoint;
            _grow = colonist.Work.Grow.Setpoint;
            _handle = colonist.Work.Handle.Setpoint;
            _haul = colonist.Work.Haul.Setpoint;
            _hunt = colonist.Work.Hunt.Setpoint;
            _managing = colonist.Work.Managing.Setpoint;
            _mine = colonist.Work.Mine.Setpoint;
            _patient = 1;
            _plantCut = colonist.Work.PlantCut.Setpoint;
            _research = colonist.Work.Research.Setpoint;
            _smith = colonist.Work.Smith.Setpoint;
            _tailor = colonist.Work.Tailor.Setpoint;
            _warden = colonist.Work.Warden.Setpoint;
            _writing = colonist.Work.Writing.Setpoint;

            colonist.PropertyChanged += UpdateName;
        }

        /// <summary>
        ///     The colonist's name.
        /// </summary>
        public string Colonist {
            get => _colonist;
            private set {
                if (value == _colonist) return;
                _colonist = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for creating art.
        /// </summary>
        [UsedImplicitly]
        public int Art {
            get => _art;
            set {
                if (value == _art) return;
                _art = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for basic tasks.
        /// </summary>
        [UsedImplicitly]
        public int Basic {
            get => _basic;
            set {
                if (value == _basic) return;
                _basic = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for recovering from non-life-threatening health conditions.
        /// </summary>
        [UsedImplicitly]
        public int Bedrest {
            get => _bedrest;
            set {
                if (value == _bedrest) return;
                _bedrest = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for cleaning.
        /// </summary>
        [UsedImplicitly]
        public int Clean {
            get => _clean;
            set {
                if (value == _clean) return;
                _clean = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for constructing structures and furniture.
        /// </summary>
        [UsedImplicitly]
        public int Construct {
            get => _construct;
            set {
                if (value == _construct) return;
                _construct = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for cooking.
        /// </summary>
        [UsedImplicitly]
        public int Cook {
            get => _cook;
            set {
                if (value == _cook) return;
                _cook = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for crafting items.
        /// </summary>
        [UsedImplicitly]
        public int Craft {
            get => _craft;
            set {
                if (value == _craft) return;
                _craft = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for tending to others' health conditions.
        /// </summary>
        [UsedImplicitly]
        public int Doctor {
            get => _doctor;
            set {
                if (value == _doctor) return;
                _doctor = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for fighting fires.
        /// </summary>
        [UsedImplicitly]
        public int Firefight {
            get => _firefight;
            set {
                if (value == _firefight) return;
                _firefight = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for fishing.
        /// </summary>
        [UsedImplicitly]
        public int Fish {
            get => _fish;
            set {
                if (value == _fish) return;
                _fish = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for growing and harvesting plants.
        /// </summary>
        [UsedImplicitly]
        public int Grow {
            get => _grow;
            set {
                if (value == _grow) return;
                _grow = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for taming and training animals.
        /// </summary>
        [UsedImplicitly]
        public int Handle {
            get => _handle;
            set {
                if (value == _handle) return;
                _handle = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for hauling goods.
        /// </summary>
        [UsedImplicitly]
        public int Haul {
            get => _haul;
            set {
                if (value == _haul) return;
                _haul = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for hunting.
        /// </summary>
        [UsedImplicitly]
        public int Hunt {
            get => _hunt;
            set {
                if (value == _hunt) return;
                _hunt = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for managing the colony.
        /// </summary>
        [UsedImplicitly]
        public int Managing {
            get => _managing;
            set {
                if (value == _managing) return;
                _managing = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for mining.
        /// </summary>
        [UsedImplicitly]
        public int Mine {
            get => _mine;
            set {
                if (value == _mine) return;
                _mine = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for having life-threatening health conditions tended.
        /// </summary>
        [UsedImplicitly]
        public int Patient {
            get => _patient;
            set {
                if (value == _patient) return;
                _patient = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for chopping down trees and removing other plants.
        /// </summary>
        [UsedImplicitly]
        public int PlantCut {
            get => _plantCut;
            set {
                if (value == _plantCut) return;
                _plantCut = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for researching new technologies.
        /// </summary>
        [UsedImplicitly]
        public int Research {
            get => _research;
            set {
                if (value == _research) return;
                _research = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for crafting armor and weapons.
        /// </summary>
        [UsedImplicitly]
        public int Smith {
            get => _smith;
            set {
                if (value == _smith) return;
                _smith = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for crafting apparel.
        /// </summary>
        [UsedImplicitly]
        public int Tailor {
            get => _tailor;
            set {
                if (value == _tailor) return;
                _tailor = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for working with prisoners and arresting guilty people.
        /// </summary>
        [UsedImplicitly]
        public int Warden {
            get => _warden;
            set {
                if (value == _warden) return;
                _warden = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     The colonist's priority setpoint for writing.
        /// </summary>
        [UsedImplicitly]
        public int Writing {
            get => _writing;
            set {
                if (value == _writing) return;
                _writing = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     Updates the <see cref="Colonist" /> when properties in its associated <see cref="ColonistClass" /> change.
        /// </summary>
        /// <param name="sender">
        ///     Generic object sender (should be the <see cref="ColonistClass" /> to whom the setpoint belongs.)
        /// </param>
        /// <param name="e">
        ///     Contains the name of the property that changed.
        /// </param>
        private void UpdateName(object sender, PropertyChangedEventArgs e) {
            if (((ColonistClass) sender).Name != Colonist) Colonist = ((ColonistClass) sender).Name;
        }

        /// <summary>
        ///     Sets a given <see cref="SetpointClass" /> property value by its name.
        /// </summary>
        /// <param name="name">
        ///     The name of the priority setpoint property to set.
        /// </param>
        /// <param name="value">
        ///     The value to which the priority setpoint property should be set.
        /// </param>
        public void SetValue(string name, int value) {
            GetType().GetProperty(name)?.SetValue(this, value);
        }
    }
}