using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System.Collections.ObjectModel;
using System.Text;

namespace SetBro
{
    [QueryProperty(nameof(Workout), "Workout")]
    public partial class WorkoutDetailsPageViewModel : ObservableObject
    {
        IWorkoutDatabase database;

        [ObservableProperty]
        Workout workout;

        [ObservableProperty]
        string pageTitle = "Edzés gyakorlatai:";

        public ObservableCollection<ExerciseEntry> Exercises { get; set; }

        [ObservableProperty]
        ExerciseEntry selectedExercise;

        // Korábban használt gyakorlat típusok listája
        public ObservableCollection<string> PreviousExerciseNames { get; set; }

        [ObservableProperty]
        string selectedPreviousName;

        [ObservableProperty]
        bool hasPreviousExercises;

        public WorkoutDetailsPageViewModel(IWorkoutDatabase database)
        {
            this.database = database;
            Exercises = new ObservableCollection<ExerciseEntry>();
            PreviousExerciseNames = new ObservableCollection<string>();
        }

        partial void OnWorkoutChanged(Workout value)
        {
            UpdatePageTitle();
        }

        void UpdatePageTitle()
        {
            if (Workout == null || string.IsNullOrWhiteSpace(Workout.Name))
            {
                PageTitle = "Edzés gyakorlatai:";
                return;
            }

            string name = Workout.Name.Trim();
            name = char.ToUpper(name[0]) + name.Substring(1);

            if (name.EndsWith("edzés", StringComparison.CurrentCultureIgnoreCase))
            {
                PageTitle = $"{name} gyakorlatai:";
            }
            else
            {
                PageTitle = $"{name} edzés gyakorlatai:";
            }
        }

        public async Task LoadAsync()
        {
            if (Workout == null) return;

            var fresh = await database.GetWorkoutAsync(Workout.Id);
            if (fresh == null)
            {
                await Shell.Current.GoToAsync("..");
                return;
            }
            Workout = fresh;

            var list = await database.GetExercisesAsync(Workout.Id);
            SelectedExercise = null;
            Exercises.Clear();
            list.ForEach(e => Exercises.Add(e));

            await RefreshPreviousNamesAsync();
        }

        async Task RefreshPreviousNamesAsync()
        {
            var names = await database.GetExerciseNamesAsync();
            SelectedPreviousName = null;
            PreviousExerciseNames.Clear();
            names.ForEach(n => PreviousExerciseNames.Add(n));
            HasPreviousExercises = PreviousExerciseNames.Count > 0;
        }

        [RelayCommand]
        public async Task AddExerciseAsync()
        {
            if (Workout == null) return;

            var newEntry = new ExerciseEntry()
            {
                WorkoutId = Workout.Id,
                Sets = 3,
                Reps = 10
            };
            await OpenExerciseEditorAsync(newEntry);
        }

        [RelayCommand]
        public async Task AddPreviousExerciseAsync()
        {
            if (Workout == null) return;

            if (string.IsNullOrEmpty(SelectedPreviousName))
            {
                WeakReferenceMessenger.Default.Send(new CustomMessage
                {
                    Title = "Figyelem",
                    Text = "Válassz ki egy gyakorlatot a korábban használtak listájából!"
                });
                return;
            }

            var newEntry = new ExerciseEntry()
            {
                WorkoutId = Workout.Id,
                Name = SelectedPreviousName,
                Sets = 3,
                Reps = 10
            };

            var last = await database.GetLastExerciseAsync(SelectedPreviousName);
            if (last != null)
            {
                newEntry.Sets = last.Sets;
                newEntry.Reps = last.Reps;
                newEntry.Weight = last.Weight;
            }

            await OpenExerciseEditorAsync(newEntry);
        }

        [RelayCommand]
        public async Task EditExerciseAsync()
        {
            if (SelectedExercise == null)
            {
                WeakReferenceMessenger.Default.Send(new CustomMessage
                {
                    Title = "Figyelem",
                    Text = "Válassz ki egy gyakorlatot a szerkesztéshez!"
                });
                return;
            }

            await OpenExerciseEditorAsync(SelectedExercise.GetCopy());
        }

        [RelayCommand]
        public void DeleteExercise()
        {
            if (SelectedExercise == null)
            {
                WeakReferenceMessenger.Default.Send(new CustomMessage
                {
                    Title = "Figyelem",
                    Text = "Válassz ki egy gyakorlatot a törléshez!"
                });
                return;
            }

            var itemToDelete = SelectedExercise;
            WeakReferenceMessenger.Default.Send(new ConfirmMessage
            {
                Title = "Törlés",
                Text = $"Biztosan törlöd ezt a gyakorlatot: {itemToDelete.Name}?",
                OnConfirmAsync = async () =>
                {
                    await database.DeleteExerciseAsync(itemToDelete);
                    Exercises.Remove(itemToDelete);
                    SelectedExercise = null;
                    await RefreshPreviousNamesAsync();
                }
            });
        }

        async Task OpenExerciseEditorAsync(ExerciseEntry entry)
        {
            var param = new ShellNavigationQueryParameters
            {
                { "Exercise", entry }
            };
            await Shell.Current.GoToAsync("exerciseedit", param);
        }

        [RelayCommand]
        public async Task BackAsync()
        {
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        public async Task EditWorkoutAsync()
        {
            if (Workout == null) return;

            var param = new ShellNavigationQueryParameters
            {
                { "Workout", Workout.GetCopy() }
            };
            await Shell.Current.GoToAsync("workoutedit", param);
        }

        [RelayCommand]
        public void DeleteWorkout()
        {
            if (Workout == null) return;

            WeakReferenceMessenger.Default.Send(new ConfirmMessage
            {
                Title = "Edzés törlése",
                Text = $"Biztosan törlöd a(z) \"{Workout.Name}\" edzést az összes gyakorlatával együtt?",
                OnConfirmAsync = async () =>
                {
                    await database.DeleteWorkoutAsync(Workout);
                    await Shell.Current.GoToAsync("..");
                }
            });
        }

        [RelayCommand]
        public async Task ShareAsync()
        {
            if (Workout == null) return;

            var text = new StringBuilder();
            text.AppendLine($"{Workout.Name} ({Workout.Date:yyyy.MM.dd.})");
            text.AppendLine();

            if (Exercises.Count == 0)
            {
                text.AppendLine("Még nincs rögzített gyakorlat.");
            }
            else
            {
                foreach (var e in Exercises)
                {
                    text.AppendLine($"- {e.Name}: {e.Summary}");
                    if (!string.IsNullOrWhiteSpace(e.Notes))
                    {
                        text.AppendLine($"  Megjegyzés: {e.Notes}");
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(Workout.Notes))
            {
                text.AppendLine();
                text.AppendLine("Edzés megjegyzés: " + Workout.Notes);
            }

            try
            {
                await Share.Default.RequestAsync(new ShareTextRequest
                {
                    Title = "Edzés megosztása",
                    Text = text.ToString().Trim()
                });
            }
            catch (Exception ex)
            {
                WeakReferenceMessenger.Default.Send(new CustomMessage
                {
                    Title = "Megosztás hiba",
                    Text = ex.Message
                });
            }
        }
    }
}
