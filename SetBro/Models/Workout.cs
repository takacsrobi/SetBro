using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;

namespace SetBro
{
    public partial class Workout : ObservableObject
    {
        [ObservableProperty]
        [property: PrimaryKey]
        [property: AutoIncrement]
        int id;

        [ObservableProperty]
        string name;

        [ObservableProperty]
        DateTime date = DateTime.Today;

        [ObservableProperty]
        string notes;

        public Workout GetCopy()
        {
            return (Workout)this.MemberwiseClone();
        }
    }
}
