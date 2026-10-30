using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace SetBro
{
    public partial class MainPageViewModel : ObservableObject
    {
        IWorkoutDatabase database;
        List<Workout> allWorkouts = new List<Workout>();
        bool isNavigating;

        public ObservableCollection<Workout> Workouts { get; set; }

        [ObservableProperty]
        string searchText;

        [ObservableProperty]
        Workout selectedWorkout;

        public MainPageViewModel(IWorkoutDatabase database)
        {
            this.database = database;
            Workouts = new ObservableCollection<Workout>();
        }

        public async Task LoadAsync()
        {
            allWorkouts = await database.GetWorkoutsAsync();
            Filter();
        }

        partial void OnSearchTextChanged(string value)
        {
            Filter();
        }

        void Filter()
        {
            SelectedWorkout = null;
            Workouts.Clear();
            foreach (var workout in allWorkouts)
            {
                if (string.IsNullOrWhiteSpace(SearchText) ||
                    (workout.Name != null && workout.Name.Contains(SearchText.Trim(), StringComparison.CurrentCultureIgnoreCase)))
                {
                    Workouts.Add(workout);
                }
            }
        }

        async partial void OnSelectedWorkoutChanged(Workout value)
        {
            if (value == null || isNavigating)
            {
                return;
            }

            isNavigating = true;
            try
            {
                var param = new ShellNavigationQueryParameters
                {
                    { "Workout", value }
                };
                await Shell.Current.GoToAsync("workoutdetails", param);
                SelectedWorkout = null;
            }
            finally
            {
                isNavigating = false;
            }
        }

        [RelayCommand]
        public async Task NewWorkoutAsync()
        {
            SelectedWorkout = null;
            var param = new ShellNavigationQueryParameters
            {
                { "Workout", new Workout() { Date = DateTime.Today } }
            };
            await Shell.Current.GoToAsync("workoutedit", param);
        }
    }
}
