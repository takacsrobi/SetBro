using Microsoft.Extensions.Logging;

namespace SetBro
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<IWorkoutDatabase, SQLiteWorkoutDatabase>();

            builder.Services.AddSingleton<MainPageViewModel>();
            builder.Services.AddSingleton<MainPage>();

            builder.Services.AddTransient<WorkoutEditPageViewModel>();
            builder.Services.AddTransient<WorkoutEditPage>();

            builder.Services.AddTransient<WorkoutDetailsPageViewModel>();
            builder.Services.AddTransient<WorkoutDetailsPage>();

            builder.Services.AddTransient<ExerciseEditPageViewModel>();
            builder.Services.AddTransient<ExerciseEditPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
