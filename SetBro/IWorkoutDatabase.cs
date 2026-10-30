namespace SetBro
{
    public interface IWorkoutDatabase
    {
        Task<List<Workout>> GetWorkoutsAsync();
        Task<Workout> GetWorkoutAsync(int id);
        Task SaveWorkoutAsync(Workout workout);
        Task DeleteWorkoutAsync(Workout workout);

        Task<List<ExerciseEntry>> GetExercisesAsync(int workoutId);
        Task SaveExerciseAsync(ExerciseEntry exercise);
        Task DeleteExerciseAsync(ExerciseEntry exercise);

        Task<List<string>> GetExerciseNamesAsync();
        Task<ExerciseEntry> GetLastExerciseAsync(string name);
    }
}
