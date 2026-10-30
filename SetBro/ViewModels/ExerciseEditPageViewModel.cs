using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System.Collections.ObjectModel;
using System.Globalization;

namespace SetBro
{
    [QueryProperty(nameof(Exercise), "Exercise")]
    public partial class ExerciseEditPageViewModel : ObservableObject
    {
        IWorkoutDatabase database;

        [ObservableProperty]
        ExerciseEntry exercise;

        [ObservableProperty]
        string setsText;

        [ObservableProperty]
        string repsText;

        [ObservableProperty]
        string weightText;

        public ObservableCollection<string> PreviousExerciseNames { get; set; }

        [ObservableProperty]
        string selectedPreviousName;

        [ObservableProperty]
        bool hasPreviousExercises;

        [ObservableProperty]
        string lastUsedInfo;

        string originalPhotoPath;
        bool namesLoaded;

        public ExerciseEditPageViewModel(IWorkoutDatabase database)
        {
            this.database = database;
            PreviousExerciseNames = new ObservableCollection<string>();
        }

        partial void OnExerciseChanged(ExerciseEntry value)
        {
            if (value == null) return;
            SetsText = value.Sets.ToString();
            RepsText = value.Reps.ToString();
            WeightText = value.Weight.ToString(CultureInfo.CurrentCulture);
            originalPhotoPath = value.PhotoPath;
        }

        public async Task InitPreviousNamesAsync()
        {
            if (namesLoaded) return;
            namesLoaded = true;

            var names = await database.GetExerciseNamesAsync();
            PreviousExerciseNames.Clear();
            names.ForEach(n => PreviousExerciseNames.Add(n));
            HasPreviousExercises = PreviousExerciseNames.Count > 0;

            if (Exercise != null && !string.IsNullOrWhiteSpace(Exercise.Name))
            {
                var last = await database.GetLastExerciseAsync(Exercise.Name);
                if (last != null)
                {
                    LastUsedInfo = $"Legutóbbi terhelés ({last.Name}): {last.Summary}";
                }
            }
        }

        async partial void OnSelectedPreviousNameChanged(string value)
        {
            if (string.IsNullOrEmpty(value) || Exercise == null) return;

            Exercise.Name = value;
            var last = await database.GetLastExerciseAsync(value);
            if (last != null)
            {
                LastUsedInfo = $"Legutóbbi terhelés ({last.Name}): {last.Summary}";
                if (Exercise.Id == 0)
                {
                    SetsText = last.Sets.ToString();
                    RepsText = last.Reps.ToString();
                    WeightText = last.Weight.ToString(CultureInfo.CurrentCulture);
                }
            }
        }

        [RelayCommand]
        public async Task SaveAsync()
        {
            if (Exercise == null || string.IsNullOrWhiteSpace(Exercise.Name))
            {
                SendError("Add meg a gyakorlat nevét!");
                return;
            }
            if (!int.TryParse(SetsText, out int sets) || sets < 1 || sets > 100)
            {
                SendError("A sorozatszám 1 és 100 közötti egész szám legyen!");
                return;
            }
            if (!int.TryParse(RepsText, out int reps) || reps < 1 || reps > 1000)
            {
                SendError("Az ismétlésszám 1 és 1000 közötti egész szám legyen!");
                return;
            }

            string normalizedWeight = (WeightText ?? "").Trim().Replace(',', '.');
            if (!double.TryParse(normalizedWeight, NumberStyles.Float, CultureInfo.InvariantCulture, out double weight) ||
                !double.IsFinite(weight) || weight < 0 || weight > 1000)
            {
                SendError("A súly 0 és 1000 kg közötti szám legyen! (saját testsúlynál 0)");
                return;
            }

            Exercise.Name = Exercise.Name.Trim();
            Exercise.Sets = sets;
            Exercise.Reps = reps;
            Exercise.Weight = weight;

            try
            {
                await database.SaveExerciseAsync(Exercise);
            }
            catch (Exception ex)
            {
                SendError("Nem sikerült menteni a gyakorlatot: " + ex.Message);
                return;
            }

            if (originalPhotoPath != Exercise.PhotoPath)
            {
                SQLiteWorkoutDatabase.DeletePhotoFile(originalPhotoPath);
            }

            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        public async Task CancelAsync()
        {
            if (Exercise != null && Exercise.PhotoPath != originalPhotoPath)
            {
                SQLiteWorkoutDatabase.DeletePhotoFile(Exercise.PhotoPath);
            }
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        public async Task TakePhotoAsync()
        {
            try
            {
                if (!MediaPicker.Default.IsCaptureSupported)
                {
                    SendError("Ezen az eszközön nem érhető el a kamera. Használd a Kép kiválasztása gombot!");
                    return;
                }

                var status = await Permissions.RequestAsync<Permissions.Camera>();
                if (status != PermissionStatus.Granted)
                {
                    SendError("A fotó készítéséhez engedélyezni kell a kamera használatát!");
                    return;
                }

                var photo = await MediaPicker.Default.CapturePhotoAsync();
                await SavePhotoToAppDataAsync(photo);
            }
            catch (Exception ex)
            {
                SendError("Nem sikerült a fotó készítése: " + ex.Message);
            }
        }

        [RelayCommand]
        public async Task PickPhotoAsync()
        {
            try
            {
                var photo = await MediaPicker.Default.PickPhotoAsync();
                await SavePhotoToAppDataAsync(photo);
            }
            catch (Exception ex)
            {
                SendError("Nem sikerült a kép kiválasztása: " + ex.Message);
            }
        }

        [RelayCommand]
        public void RemovePhoto()
        {
            if (Exercise == null) return;
            if (Exercise.PhotoPath != originalPhotoPath)
            {
                SQLiteWorkoutDatabase.DeletePhotoFile(Exercise.PhotoPath);
            }
            Exercise.PhotoPath = null;
        }

        async Task SavePhotoToAppDataAsync(FileResult photo)
        {
            if (photo == null || Exercise == null) return;

            string ext = Path.GetExtension(photo.FileName);
            if (string.IsNullOrEmpty(ext)) ext = ".jpg";
            string localPath = Path.Combine(FileSystem.Current.AppDataDirectory, Guid.NewGuid() + ext);

            using (Stream stream = await photo.OpenReadAsync())
            using (FileStream fs = File.OpenWrite(localPath))
            {
                await stream.CopyToAsync(fs);
            }

            if (Exercise.PhotoPath != originalPhotoPath)
            {
                SQLiteWorkoutDatabase.DeletePhotoFile(Exercise.PhotoPath);
            }
            Exercise.PhotoPath = localPath;
        }

        void SendError(string text)
        {
            WeakReferenceMessenger.Default.Send(new CustomMessage
            {
                Title = "Figyelem",
                Text = text
            });
        }
    }
}
