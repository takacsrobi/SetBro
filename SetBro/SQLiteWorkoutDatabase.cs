using SQLite;

namespace SetBro
{
    public class SQLiteWorkoutDatabase : IWorkoutDatabase
    {
        static string path = Path.Combine(FileSystem.Current.AppDataDirectory, "setbro.db3");

        static SQLiteOpenFlags flags =
            SQLiteOpenFlags.ReadWrite |
            SQLiteOpenFlags.Create |
            SQLiteOpenFlags.SharedCache;

        SQLiteAsyncConnection connection;

        async Task Init()
        {
            if (connection != null) return;
            var conn = new SQLiteAsyncConnection(path, flags);
            await conn.CreateTableAsync<Workout>();
            await conn.CreateTableAsync<ExerciseEntry>();
            connection = conn;
        }

        public async Task<List<Workout>> GetWorkoutsAsync()
        {
            await Init();
            var list = await connection.Table<Workout>().ToListAsync();
            return list.OrderByDescending(w => w.Date)
                       .ThenByDescending(w => w.Id)
                       .ToList();
        }

        public async Task<Workout> GetWorkoutAsync(int id)
        {
            await Init();
            return await connection.FindAsync<Workout>(id);
        }

        public async Task SaveWorkoutAsync(Workout workout)
        {
            await Init();
            if (workout.Id != 0)
            {
                await connection.UpdateAsync(workout);
            }
            else
            {
                await connection.InsertAsync(workout);
            }
        }

        public async Task DeleteWorkoutAsync(Workout workout)
        {
            await Init();
            var exercises = await GetExercisesAsync(workout.Id);
            foreach (var exercise in exercises)
            {
                DeletePhotoFile(exercise.PhotoPath);
                await connection.DeleteAsync(exercise);
            }
            await connection.DeleteAsync(workout);
        }

        public async Task<List<ExerciseEntry>> GetExercisesAsync(int workoutId)
        {
            await Init();
            return await connection.Table<ExerciseEntry>()
                .Where(e => e.WorkoutId == workoutId)
                .ToListAsync();
        }

        public async Task SaveExerciseAsync(ExerciseEntry exercise)
        {
            await Init();
            if (exercise.Id != 0)
            {
                await connection.UpdateAsync(exercise);
            }
            else
            {
                await connection.InsertAsync(exercise);
            }
        }

        public async Task DeleteExerciseAsync(ExerciseEntry exercise)
        {
            await Init();
            DeletePhotoFile(exercise.PhotoPath);
            await connection.DeleteAsync(exercise);
        }

        // Korábban használt gyakorlatnevek ismétlődés nélkül, ABC sorrendben
        public async Task<List<string>> GetExerciseNamesAsync()
        {
            await Init();
            var all = await connection.Table<ExerciseEntry>().ToListAsync();
            return all.Where(e => !string.IsNullOrWhiteSpace(e.Name))
                      .Select(e => e.Name.Trim())
                      .Distinct(StringComparer.CurrentCultureIgnoreCase)
                      .OrderBy(n => n)
                      .ToList();
        }

        // Az adott nevű gyakorlat legutóbbi bejegyzése
        public async Task<ExerciseEntry> GetLastExerciseAsync(string name)
        {
            await Init();
            if (string.IsNullOrWhiteSpace(name)) return null;
            var all = await connection.Table<ExerciseEntry>().ToListAsync();
            return all.Where(e => !string.IsNullOrWhiteSpace(e.Name) &&
                                  string.Equals(e.Name.Trim(), name.Trim(), StringComparison.CurrentCultureIgnoreCase))
                      .OrderByDescending(e => e.Id)
                      .FirstOrDefault();
        }

        public static void DeletePhotoFile(string photoPath)
        {
            try
            {
                if (!string.IsNullOrEmpty(photoPath) && File.Exists(photoPath))
                {
                    File.Delete(photoPath);
                }
            }
            catch
            {
            }
        }
    }
}
