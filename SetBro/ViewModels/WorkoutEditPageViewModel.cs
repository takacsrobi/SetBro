using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;

namespace SetBro
{
    [QueryProperty(nameof(Workout), "Workout")]
    public partial class WorkoutEditPageViewModel : ObservableObject
    {
        IWorkoutDatabase database;

        [ObservableProperty]
        Workout workout;

        public WorkoutEditPageViewModel(IWorkoutDatabase database)
        {
            this.database = database;
        }

        [RelayCommand]
        public async Task SaveAsync()
        {
            if (Workout == null || string.IsNullOrWhiteSpace(Workout.Name))
            {
                WeakReferenceMessenger.Default.Send(new CustomMessage
                {
                    Title = "Hiba",
                    Text = "Adj nevet az edzésnek!"
                });
                return;
            }

            Workout.Name = Workout.Name.Trim();
            bool isNew = Workout.Id == 0;

            try
            {
                await database.SaveWorkoutAsync(Workout);
            }
            catch (Exception ex)
            {
                WeakReferenceMessenger.Default.Send(new CustomMessage
                {
                    Title = "Mentési hiba",
                    Text = "Nem sikerült menteni az edzést: " + ex.Message
                });
                return;
            }

            await Shell.Current.GoToAsync("..");

            if (isNew)
            {
                var param = new ShellNavigationQueryParameters
                {
                    { "Workout", Workout }
                };
                await Shell.Current.GoToAsync("workoutdetails", param);
            }
        }

        [RelayCommand]
        public async Task CancelAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
