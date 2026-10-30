namespace SetBro
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("workoutedit", typeof(WorkoutEditPage));
            Routing.RegisterRoute("workoutdetails", typeof(WorkoutDetailsPage));
            Routing.RegisterRoute("exerciseedit", typeof(ExerciseEditPage));
        }
    }
}
