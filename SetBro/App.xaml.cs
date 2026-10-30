namespace SetBro
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            // Sötét színvilág mindig
            UserAppTheme = AppTheme.Dark;
        }

        protected override Window CreateWindow(IActivationState activationState)
        {
            return new Window(new AppShell()) { Title = "SetBro" };
        }
    }
}
