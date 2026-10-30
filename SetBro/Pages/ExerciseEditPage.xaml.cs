namespace SetBro
{
    public partial class ExerciseEditPage : ContentPage
    {
        ExerciseEditPageViewModel VM;

        public ExerciseEditPage(ExerciseEditPageViewModel VM)
        {
            InitializeComponent();
            this.VM = VM;
            BindingContext = VM;
        }

        protected override async void OnNavigatedTo(NavigatedToEventArgs args)
        {
            base.OnNavigatedTo(args);
            await VM.InitPreviousNamesAsync();
        }
    }
}
