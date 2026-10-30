using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;

namespace SetBro
{
    public partial class ExerciseEntry : ObservableObject
    {
        [ObservableProperty]
        [property: PrimaryKey]
        [property: AutoIncrement]
        int id;

        [ObservableProperty]
        int workoutId;

        [ObservableProperty]
        string name;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Summary))]
        int sets;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Summary))]
        int reps;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Summary))]
        double weight;

        [ObservableProperty]
        string notes;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasPhoto))]
        string photoPath;

        [Ignore]
        public string Summary => $"{Sets} × {Reps}, {Weight} kg";

        [Ignore]
        public bool HasPhoto => !string.IsNullOrEmpty(PhotoPath) && File.Exists(PhotoPath);

        public ExerciseEntry GetCopy()
        {
            return (ExerciseEntry)this.MemberwiseClone();
        }
    }
}
