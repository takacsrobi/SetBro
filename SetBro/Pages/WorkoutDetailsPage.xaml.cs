namespace SetBro
{
    public partial class WorkoutDetailsPage : ContentPage
    {
        WorkoutDetailsPageViewModel VM;

        public WorkoutDetailsPage(WorkoutDetailsPageViewModel VM)
        {
            InitializeComponent();
            this.VM = VM;
            BindingContext = VM;
        }

        protected override async void OnNavigatedTo(NavigatedToEventArgs args)
        {
            base.OnNavigatedTo(args);
            await VM.LoadAsync();
        }
    }
}
