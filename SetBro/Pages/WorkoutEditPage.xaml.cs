namespace SetBro
{
    public partial class WorkoutEditPage : ContentPage
    {
        public WorkoutEditPage(WorkoutEditPageViewModel VM)
        {
            InitializeComponent();
            BindingContext = VM;
        }
    }
}
